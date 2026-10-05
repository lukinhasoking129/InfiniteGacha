using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

/// Effects + equipment + cadence, not recursive display-name concatenation.
public static class ComposedSkillRules
{
    public static bool TryCombine(HeroInstance hero, out string message, Predicate<HeroSkillInstance> eligible = null,
        Func<HeroSkillInstance, HashSet<string>> trainingTags = null)
    {
        message="";
        var skills=hero.abilities.Where(s=>s!=null&&(eligible==null||eligible(s))).OrderBy(s=>s.skillId,StringComparer.Ordinal).ToArray();
        for(int i=0;i<skills.Length;i++)for(int j=i+1;j<skills.Length;j++)
        {
            var a=skills[i];var b=skills[j];var ta=trainingTags==null?SkillCombinationRules.Tags(a):trainingTags(a);var tb=trainingTags==null?SkillCombinationRules.Tags(b):trainingTags(b);
            if(a.fusionDepth>=3||b.fusionDepth>=3||!Compatible(ta,tb))continue;
            var left=Leaves(a);var right=Leaves(b);if(left.Overlaps(right))continue;
            left.UnionWith(right);string signature=string.Join("|",left);
            if(hero.abilities.Exists(s=>s!=null&&s.fusionSignature==signature))continue;
            var effect=Generate(hero.visualSeed,signature,ta.Concat(tb).Distinct().OrderBy(t=>t,StringComparer.Ordinal).ToArray(),a.activeCombat||b.activeCombat);
            if(effect==null)continue;string name=Name(effect);
            if(eligible!=null&&!eligible(new HeroSkillInstance{displayName=name,composition=effect}))continue;
            if(hero.abilities.Exists(s=>s!=null&&string.Equals(s.displayName,name,StringComparison.OrdinalIgnoreCase)))continue;
            var result=HeroSkillRules.FuseAbilities(hero,a,b,name,CompositionContent.Text("skill.combined"),
                a.displayName+" + "+b.displayName,"","",Math.Max(a.fusionDepth,b.fusionDepth)+1,signature);
            if(result==null)continue;result.composition=effect;
            var timed=a.durationSeconds>0?a:b;
            if(timed.durationSeconds>0) { result.durationSeconds=timed.durationSeconds;result.afterEffectName=timed.afterEffectName;result.afterEffectDurationSeconds=timed.afterEffectDurationSeconds;result.afterEffectPenaltyPercent=timed.afterEffectPenaltyPercent; }
            result.skillId="composed_"+unchecked((uint)WorldIdentityRules.Hash(signature+"/"+MechanicalSignature(effect))).ToString("x8");
            if(result.activeCombat){result.manaCost=result.resourceType==SkillResourceType.Mana?Math.Max(10,result.manaCost+effect.intensity-2):0;result.cooldownSeconds=Math.Max(4,result.cooldownSeconds+effect.cadence*.125f);}
            result.description=Describe(result);
            GameEventBus.Publish(new SkillCombined(hero.instanceId,result.skillId));
            message=CompositionContent.Text("skill.fused",true,GameText.Arg("first",a.displayName),GameText.Arg("second",b.displayName),GameText.Arg("result",name));return true;
        }
        return false;
    }
    public static bool Compatible(IEnumerable<string> first,IEnumerable<string> second)
    {
        var a=new HashSet<string>(first);var b=new HashSet<string>(second);
        if(SkillCombinationRules.Opposed(a,b))return false;
        var weapons=a.Concat(b).Distinct().Where(t=>CompositionContent.Data.effectTags.Any(d=>d.id==t&&d.group=="weapon")).ToArray();
        if(weapons.Length>1)return false; // Mutually exclusive hand requirements are not synergy.
        if(SkillCombinationRules.Compatible(a,b))return true;
        var ga=Groups(a);var gb=Groups(b);if(ga.Overlaps(gb))return true;
        return ga.Contains("weapon")&&(gb.Contains("technique")||gb.Contains("guard"))||gb.Contains("weapon")&&(ga.Contains("technique")||ga.Contains("guard"))||
            ga.Contains("magic")&&(gb.Contains("element")||gb.Contains("mind"))||gb.Contains("magic")&&(ga.Contains("element")||ga.Contains("mind"));
    }
    static HashSet<string> Groups(IEnumerable<string> tags)=>new HashSet<string>(CompositionContent.Data.effectTags.Where(t=>tags.Contains(t.id)).Select(t=>t.group));
    static SortedSet<string> Leaves(HeroSkillInstance s)=>new SortedSet<string>((string.IsNullOrEmpty(s.fusionSignature)?s.skillId:s.fusionSignature).Split('|'),StringComparer.Ordinal);
    public static ComposedSkillEffect Generate(int seed,string signature,string[] tags,bool active)
    {
        var known=CompositionContent.Data.effectTags.Where(t=>Array.IndexOf(tags,t.id)>=0).ToArray();if(known.Length==0)return null;
        var rng=ComposedIdentityRules.Channel(seed,"skill/"+signature);var d=CompositionContent.Data;
        var e=new ComposedSkillEffect{version=1,tags=tags,intensity=rng.Pick(d.intensities),form=rng.Range(0,d.skillForms.Length),cadence=rng.Range(0,d.skillCadences.Length)};
        int budget=1+e.intensity;e.attack=known.Any(t=>t.attack>0)?budget:0;e.defense=known.Any(t=>t.defense>0)?budget:0;e.focus=known.Any(t=>t.focus>0)?budget:0;
        e.range=known.Any(t=>t.range>0) ? .04f*(1+e.cadence) : 0;e.speed=!active&&known.Any(t=>t.speed>0) ? .01f*(1+e.form) : 0;
        e.intervalMultiplier=active?1:1-.0025f*(1+e.form+e.cadence);return e;
    }
    public static string Name(ComposedSkillEffect e,bool source=true)
    {
        string concept=string.Join(" / ",e.tags.OrderBy(t=>t=="shield"?1:Groups(new[]{t}).Contains("weapon")?0:2).Take(2).Select(t=>CompositionContent.Text("tag."+t,source)));
        return CompositionContent.Text("skill.name",source,GameText.Arg("concept",concept),GameText.Arg("form",CompositionContent.Text("form."+CompositionContent.Data.skillForms[e.form],source)),
            GameText.Arg("cadence",CompositionContent.Text("cadence."+CompositionContent.Data.skillCadences[e.cadence],source)),GameText.Arg("intensity",e.intensity));
    }
    public static string MechanicalSignature(ComposedSkillEffect e)=>string.Join("/",e.tags)+"/"+e.attack+"/"+e.defense+"/"+e.focus+"/"+e.range.ToString("F4",CultureInfo.InvariantCulture)+"/"+e.speed.ToString("F4",CultureInfo.InvariantCulture)+"/"+e.intervalMultiplier.ToString("F4",CultureInfo.InvariantCulture);
    public static bool Requirements(ComposedSkillEffect e,HeroWeapon weapon,HeroWeapon offhand,bool lendRustySword=true)
    {
        WeaponFamily f=EquipmentTaxonomyRules.Family(weapon==HeroWeapon.None&&lendRustySword?HeroWeapon.Sword:weapon);
        foreach(string t in e.tags)
        {
            if(t=="shield"&&f!=WeaponFamily.Shield&&offhand!=HeroWeapon.Shield)return false;
            if(t=="sword"&&f!=WeaponFamily.Sword||t=="spear"&&f!=WeaponFamily.Polearm||t=="dagger"&&f!=WeaponFamily.Dagger||t=="axe"&&f!=WeaponFamily.Axe||t=="impact"&&f!=WeaponFamily.Impact||t=="staff"&&f!=WeaponFamily.Staff)return false;
            if(t=="ranged"&&f!=WeaponFamily.Bow&&f!=WeaponFamily.Crossbow&&f!=WeaponFamily.Firearm&&f!=WeaponFamily.Thrown)return false;
            if(t=="firearm"&&f!=WeaponFamily.Firearm||t=="thrown"&&f!=WeaponFamily.Thrown)return false;
        }
        return true;
    }
    public static void Apply(ComposedSkillEffect e,int level,ref HeroCombatStats stats)
    {
        int scale=Math.Max(1,Math.Min(10,level));stats.attack+=e.attack>0?e.attack+scale-1:0;stats.defense+=e.defense>0?e.defense+(scale-1)/2:0;
        stats.focus+=e.focus>0?e.focus+(scale-1)/2:0;stats.range+=e.range;stats.speed+=e.speed;stats.attackInterval*=e.intervalMultiplier;
    }
    public static string Describe(HeroSkillInstance s,bool source=true)
    {
        var e=s.composition;var stats=new HeroCombatStats{attackInterval=1};Apply(e,s.level,ref stats);
        return CompositionContent.Text("skill.description",source,GameText.Arg("parents",s.lineage),GameText.Arg("level",s.level),
            GameText.Arg("equipment",CompositionContent.Text(e.tags.Any(t=>Groups(new[]{t}).Contains("weapon")||t=="shield")?"skill.equipment":"skill.none",source)),
            GameText.Arg("attack",stats.attack),GameText.Arg("defense",stats.defense),GameText.Arg("focus",stats.focus),GameText.Arg("range",stats.range.ToString("0.00",CultureInfo.InvariantCulture)),
            GameText.Arg("speed",stats.speed.ToString("0.00",CultureInfo.InvariantCulture)),GameText.Arg("interval",stats.attackInterval.ToString("0.0000",CultureInfo.InvariantCulture)),
            GameText.Arg("resource",s.activeCombat?CompositionContent.Text("skill.active",source,GameText.Arg("mana",s.manaCost),GameText.Arg("cooldown",s.cooldownSeconds)):CompositionContent.Text("skill.passive",source)));
    }
}
