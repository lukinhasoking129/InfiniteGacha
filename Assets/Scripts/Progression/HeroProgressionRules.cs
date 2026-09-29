using System;
using System.Collections.Generic;

/// <summary>Opt-in rule cohort. Legacy mission snapshots/replays never install new progression.</summary>
public static class HeroProgressionRules
{
    public static bool Enabled(GameSaveData s) => s != null && s.progressionRulesVersion == 1;
    public static bool Enabled(HeroInstance h) => h != null && h.progressionRulesVersion == 1;
    public static void Install(GameSaveData s)
    {
        if (s == null || s.progressionRulesVersion > 1) return;
        s.progressionRulesVersion = 1;
        if (s.progression == null) s.progression = new ProgressionAccountState();
        Normalize(s);
        if (s.heroes != null) foreach (var h in s.heroes) Register(s, h);
    }
    public static void Normalize(GameSaveData s)
    {
        if (!Enabled(s)) return;
        if (s.progression == null) s.progression = new ProgressionAccountState();
        if (s.progression.physicalSessions == null) s.progression.physicalSessions = new List<PhysicalTrainingSession>();
        if (s.heroes != null) foreach (var h in s.heroes)
        {
            if (!Enabled(h)) continue;
            if (h.progression == null) h.progression = new HeroProgressionState();
            if (h.progression.options == null) h.progression.options = new List<HeroClassOption>();
            if (h.progression.dutyActions == null || h.progression.dutyActions.Length != 7) h.progression.dutyActions = new int[7];
        }
    }
    public static void Register(GameSaveData s, HeroInstance h)
    {
        if (!Enabled(s) || h == null || h.progressionRulesVersion > 1) return;
        if (!Enabled(h))
        {
            h.progressionRulesVersion = 1;
            h.progression = new HeroProgressionState();
            if(h.starGrade>=3)
            {
                var duty=HeroClassRules.RecommendedDuty(h);
                h.progression.chosenGrowthAxis=duty==HeroSquadDuty.Controller?1:duty==HeroSquadDuty.Defender?2:
                    duty==HeroSquadDuty.Scout || duty==HeroSquadDuty.Ranged?3:0;
            }
            // Existing classes and trained stats are grandfathered, never recalculated.
        }
    }
    public static bool ClassPending(HeroInstance h) => Enabled(h) && h.progression != null && h.progression.classPending;
    public static void OnPromotion(GameSaveData s, HeroInstance h)
    {
        if (!Enabled(h) || h.starGrade != 3) return;
        h.progression.classPending = true;
        h.progression.choiceDay = s.campaignDay;
        h.progression.choiceEpoch = 0;
        h.heroClassName = HeroClassRules.NoviceName; h.heroClassVersion = HeroClassRules.CurrentVersion;
        GenerateOptions(h);
    }
    public static void RecordDuty(HeroInstance h, HeroSquadDuty duty, int actions)
    {
        if (!Enabled(h) || h.progression?.dutyActions == null || (int)duty >= h.progression.dutyActions.Length) return;
        h.progression.dutyActions[(int)duty] += Math.Max(0, actions);
    }
    static HeroSquadDuty DominantDuty(HeroInstance h)
    {
        int best = (int)h.squadDuty;
        var actions = h.progression.dutyActions;
        for (int i = 0; i < actions.Length; i++) if (actions[i] > actions[best]) best = i;
        return (HeroSquadDuty)best;
    }
    static void GenerateOptions(HeroInstance h)
    {
        var state = h.progression;
        var weapons = new List<HeroWeapon>();
        if (h.weapon != HeroWeapon.None) weapons.Add(h.weapon);
        if (h.weaponPractice != null)
        {
            var practice = new List<HeroWeaponPractice>(h.weaponPractice);
            practice.Sort((a,b) => (b?.practice ?? 0).CompareTo(a?.practice ?? 0));
            foreach (var p in practice) if (p != null && p.weapon != HeroWeapon.None && !weapons.Contains(p.weapon)) weapons.Add(p.weapon);
        }
        if (h.weaponAffinities != null) foreach (var a in h.weaponAffinities)
            if (a != null && a.weapon != HeroWeapon.None && !weapons.Contains(a.weapon)) weapons.Add(a.weapon);
        if (weapons.Count == 0) weapons.Add(HeroWeapon.Sword);
        HeroSquadDuty duty = DominantDuty(h);
        HeroSquadDuty[] duties = { duty, HeroClassRules.RecommendedDuty(h), HeroSquadDuty.Scout, HeroSquadDuty.Defender, HeroSquadDuty.Striker };
        int max = Math.Max(h.strength, Math.Max(h.intelligence, Math.Max(h.resistance, h.agility)));
        int dominant = max == h.intelligence ? 1 : max == h.resistance ? 2 : max == h.agility ? 3 : 0;
        var options = new List<HeroClassOption>(); var names = new HashSet<string>(StringComparer.Ordinal);
        for (int n = 0; options.Count < 3 && n < 32; n++)
        {
            int offset = n + state.choiceEpoch;
            HeroWeapon weapon = weapons[offset % weapons.Count];
            HeroSquadDuty candidateDuty = duties[(offset / weapons.Count) % duties.Length];
            int axis = (dominant + state.choiceEpoch + offset / (weapons.Count * duties.Length)) % 4;
            string name = HeroClassRules.GenerateCandidate(h, weapon, candidateDuty, axis);
            if (!names.Add(name)) continue;
            options.Add(new HeroClassOption { id = "class-" + state.choiceEpoch + "-" + n, name = name,
                weapon = weapon, duty = candidateDuty, growthAxis = axis });
        }
        state.options = options;
    }
    public static bool Defer(GameSaveData s, HeroInstance h, out string message)
    {
        if (!CanChoose(s, h, out message)) return false;
        h.progression.deferredDay = s.campaignDay;
        message = ProgressionText.Get("deferred"); return true;
    }
    public static void RefreshDelayedOptions(GameSaveData s)
    {
        if (!Enabled(s) || s.heroes == null) return;
        foreach (var h in s.heroes)
        {
            if (!ClassPending(h) || h.progression.deferredDay < 1) continue;
            int epoch = Math.Max(0, s.campaignDay - h.progression.choiceDay) / ProgressionContent.Data.classChangeDays;
            if (epoch <= h.progression.choiceEpoch) continue;
            var roll = new DeterministicRandom(unchecked(s.worldSeed ^ h.visualSeed ^ epoch * 7919));
            h.progression.choiceEpoch = epoch;
            if (roll.Range(0,100) < ProgressionContent.Data.classChangeChance) GenerateOptions(h);
        }
    }
    static bool CanChoose(GameSaveData s, HeroInstance h, out string message)
    {
        message = ProgressionText.Get("unavailable");
        return Enabled(s) && h != null && h.isAlive && s.heroes.Contains(h) && s.activeMission == null && ClassPending(h);
    }
    public static bool Choose(GameSaveData s, HeroInstance h, string optionId, out string message)
    {
        if (!CanChoose(s,h,out message)) return false;
        var option = h.progression.options.Find(x => x != null && x.id == optionId);
        if (option == null) return false;
        h.heroClassName = option.name; h.heroClassSignature = "choice|" + option.weapon + "|" + option.duty + "|";
        h.heroClassVersion = HeroClassRules.CurrentVersion; h.progression.chosenGrowthAxis = option.growthAxis;
        h.progression.classPending = false; h.progression.options.Clear();
        message = ProgressionText.Format("chosen", GameText.Arg("hero",h.displayName),GameText.Arg("class",option.name)); return true;
    }
    public static void ApplyGrowth(HeroInstance h)
    {
        var v = ProgressionContent.Data;
        int[] numerators = h.starGrade <= 1 ? v.oneStarGrowth : v.twoStarGrowth;
        int denominator = h.starGrade <= 1 ? v.oneStarDenominator : v.twoStarDenominator;
        int[] bias = {h.growthBiasStrength,h.growthBiasIntelligence,h.growthBiasResistance,h.growthBiasAgility};
        int primary = 0; for(int i=1;i<4;i++) if(bias[i]>bias[primary]) primary=i;
        int[] gain = new int[4];
        for (int i=0;i<4;i++) gain[i] = (h.level-1)*numerators[i]/denominator - (h.level-2)*numerators[i]/denominator;
        if(bias[primary]>0)
        {
            int bonus = h.starGrade >= 2 && h.potential >= v.talentedPotential ? v.trainedBonus : 1;
            if(h.starGrade>=2 && h.potential>=v.talentedPotential) gain[primary]=2+h.level%2+bonus;
            else gain[primary]=Math.Min(3,gain[primary]+bonus);
        }
        if(h.starGrade>=3 && !ClassPending(h) && h.progression.chosenGrowthAxis>=0) gain[h.progression.chosenGrowthAxis]++;
        h.strength+=gain[0]; h.intelligence+=gain[1]; h.resistance+=gain[2]; h.agility+=gain[3];
        h.attack=Math.Max(h.attack,h.strength); h.defense=Math.Max(h.defense,h.resistance); h.focus=Math.Max(h.focus,h.intelligence);
        h.maxHealth+=4+gain[2];
        h.growthBiasStrength=Math.Max(0,bias[0]-5); h.growthBiasIntelligence=Math.Max(0,bias[1]-5);
        h.growthBiasResistance=Math.Max(0,bias[2]-5); h.growthBiasAgility=Math.Max(0,bias[3]-5);
    }
}
