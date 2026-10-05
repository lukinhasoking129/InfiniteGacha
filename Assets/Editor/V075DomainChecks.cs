using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V075DomainChecks
{
    static int checks;
    internal static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            checks = 0; Directory.CreateDirectory("Docs/0.75.0");
            V075ContentValidation.Validate(); Edges(); NamedRoles(); Determinism(); Persistence();
            V075SummonSurvey.Run();
            File.WriteAllText("Docs/0.75.0/domain-result.txt", "PASS " + checks + "\nBirth-package coherence; no GPU used.\n");
            Debug.Log("V075_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    internal static HeroInstance Fixture(HeroRole role, int stars)
    {
        var h = V074DomainChecks.Hero(75001 + (int)role * 137 + stars);
        h.starGrade = stars; h.role = role; h.profession = HeroSkillRules.ProfessionFor(role, stars, h.visualSeed);
        h.weapon = h.offHandWeapon = HeroWeapon.None; h.armor = HeroArmor.None;
        h.magicAffinity = role == HeroRole.Arcanist ? MagicAffinity.Fire : MagicAffinity.None;
        HeroSkillRules.GenerateInitialSkills(h, h.visualSeed);
        HeroIdentityRules.InitializeGenerated(h, h.visualSeed);
        return h;
    }

    static void Edges()
    {
        using (var csv = new SimulationCsv("Docs/0.75.0/class-edges.csv", "role", "stars", "class", "weapon", "skills", "violations"))
        foreach (HeroRole role in Enum.GetValues(typeof(HeroRole))) for (int stars = 1; stars <= 5; stars++)
        {
            var h = Fixture(role, stars);
            var save = SimulationContext.Fresh(75001); save.heroes.Clear();
            int points = h.strength + h.intelligence + h.resistance + h.agility, count = h.abilities.Count;
            // Deliberately seed a misleading affinity; it must not dictate a mage's axe.
            h.weaponAffinities.Add(new HeroWeaponAffinity { weapon = role == HeroRole.Arcanist ? HeroWeapon.GreatAxe : HeroWeapon.Staff, affinity = 100 });
            SummonCoherenceRules.Prepare(h, SummonTier.Premium, 75001);
            EquipmentGachaRules.GrantStartingEquipment(save, h, 75091); SummonCoherenceRules.Complete(h);
            var errors = SummonCoherenceRules.Violations(h, SummonTier.Premium, save);
            Check(errors.Count == 0, role + "/" + stars + ": " + string.Join(";", errors));
            Check(points == h.strength + h.intelligence + h.resistance + h.agility && count == h.abilities.Count, "Budget/count changed");
            Check(stars > 1 || h.weapon == HeroWeapon.None && save.equipmentInventory.Count == 0, "★1 owns an item");
            Check(stars > 2 || h.heroClassName == (stars == 1 ? "Novato" : "Aprendiz"), "Battle class below ★3");
            string stable = JsonUtility.ToJson(h); SummonCoherenceRules.Prepare(h, SummonTier.Premium, 89123);
            Check(stable == JsonUtility.ToJson(h), "Birth cohort reinstalled");
            csv.Row(role, stars, h.heroClassName, h.weapon, string.Join(";", h.skills), errors.Count);
        }
        var mage = Fixture(HeroRole.Arcanist, 5);
        SummonCoherenceRules.Prepare(mage, SummonTier.Advanced, 1); SummonCoherenceRules.Complete(mage);
        Check(!SummonCoherenceRules.CompatibleWeapon(mage, HeroWeapon.GreatAxe) &&
            SummonCoherenceRules.CompatibleWeapon(mage, HeroWeapon.Wand), "Mage taxonomy boundary");
        var guard = Fixture(HeroRole.Guardian, 3);
        Check(!SummonCoherenceRules.CompatibleWeapon(guard, HeroWeapon.Staff) &&
            SummonCoherenceRules.CompatibleWeapon(guard, HeroWeapon.Halberd), "Guard taxonomy boundary");
        mage.weapon = HeroWeapon.GreatAxe;
        Check(SummonCoherenceRules.Violations(mage, SummonTier.Advanced, null).Contains("weapon-family"), "Audit misses mage axe");
        mage.weapon = HeroWeapon.None;
        mage.abilities[0].displayName = "Esgrima superior";
        Check(SummonCoherenceRules.Violations(mage, SummonTier.Advanced, null).Contains("skill-0"), "Audit misses mage sword skill");
        mage.intelligence = 1;
        Check(SummonCoherenceRules.Violations(mage, SummonTier.Advanced, null).Contains("attribute-order"), "Audit misses mage attributes");
        var civilian = Fixture(HeroRole.Guardian, 1); civilian.isCombatant = false; civilian.profession = "Ferreiro";
        SummonCoherenceRules.Prepare(civilian, SummonTier.Standard, 3); SummonCoherenceRules.Complete(civilian);
        Check(civilian.heroClassName == "Ferreiro" && civilian.aptitudes.Count > 0 && civilian.weapon == HeroWeapon.None, "Civilian lost identity");
        // Simulate the named banner replacing an arcane roll with a mundane role.
        var banner = Fixture(HeroRole.Arcanist, 4); banner.role = HeroRole.Support;
        int skills = banner.abilities.Count;
        SummonCoherenceRules.Prepare(banner, SummonTier.Advanced, 4); SummonCoherenceRules.Complete(banner);
        Check(banner.magicAffinity == MagicAffinity.None && banner.secondaryMagicAffinity == MagicAffinity.None &&
            banner.abilities.Count == skills && banner.skills.All(s => !s.Contains("arcano") && !s.Contains("mágico")), "Banner leaked old magic/skills");
        bool rejected = false;
        try { SummonCoherenceRules.Prepare(Fixture(HeroRole.Arcanist, 2), SummonTier.Standard, 7); }
        catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "Common altar accepts magic");
    }

    static void Persistence()
    {
        var h = Fixture(HeroRole.Ranger, 4);
        SummonCoherenceRules.Prepare(h, SummonTier.Premium, 75123); SummonCoherenceRules.Complete(h);
        var copy = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(h));
        HeroIdentityRules.UpgradeHero(copy);
        Check(copy.summonCoherenceVersion == 1 && copy.summonArchetypeWeapon == h.summonArchetypeWeapon &&
            copy.heroClassName == h.heroClassName && copy.strength == h.strength && copy.skills.SequenceEqual(h.skills), "New cohort reload drift");
        // A player's later equipment choice is allowed, and must not reroll class.
        string name = copy.heroClassName; copy.weapon = HeroWeapon.Mace; HeroClassRules.Ensure(copy);
        Check(copy.weapon == HeroWeapon.Mace && copy.heroClassName == name, "Equipment change overwrites class");
        string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "Low/DefaultCompany/InfiniteGacha/infinite_gacha_save.json";
        if (File.Exists(path))
        {
            string bytes = File.ReadAllText(path); var old = JsonUtility.FromJson<GameSaveData>(bytes);
            var cohorts = old.heroes.Select(x => x.summonCoherenceVersion).ToArray();
            var classes = old.heroes.Select(x => x.heroClassName).ToArray();
            var stats = old.heroes.Select(x => x.strength + ":" + x.intelligence + ":" + x.resistance + ":" + x.agility).ToArray();
            var skills = old.heroes.Select(x => string.Join("|", x.skills)).ToArray();
            var items = old.equipmentInventory.Select(x => JsonUtility.ToJson(x)).ToArray();
            int gold=old.gold,gems=old.gems,rng=old.randomState,floor=old.highestTowerFloor;
            string replay=JsonUtility.ToJson(new ReplayList{items=old.missionReplays});
            old.Upgrade();
            Check(cohorts.SequenceEqual(old.heroes.Select(x => x.summonCoherenceVersion)) && classes.SequenceEqual(old.heroes.Select(x => x.heroClassName)) &&
                stats.SequenceEqual(old.heroes.Select(x => x.strength + ":" + x.intelligence + ":" + x.resistance + ":" + x.agility)) &&
                skills.SequenceEqual(old.heroes.Select(x => string.Join("|", x.skills))) && items.SequenceEqual(old.equipmentInventory.Select(x => JsonUtility.ToJson(x))), "Old save rewritten");
            Check(File.ReadAllText(path) == bytes && GameSaveData.LatestVersion == 46, "Personal file/schema changed");
            Check(old.gold==gold&&old.gems==gems&&old.randomState==rng&&old.highestTowerFloor==floor&&
                replay==JsonUtility.ToJson(new ReplayList{items=old.missionReplays}),"Migration lost resources/Tower/replays");
        }
    }

    [Serializable] sealed class ReplayList { public List<MissionReplayRecord> items; }

    static void Determinism()
    {
        var definition=ScriptableObject.CreateInstance<CharacterData>();definition.characterId="coherence-direct";
        foreach(SummonTier tier in Enum.GetValues(typeof(SummonTier)))for(int i=1;i<=60;i++)
        {
            definition.rarity=(Rarity)(i%(tier==SummonTier.Standard?3:5));
            int seed=unchecked(i*104729^int.MinValue);
            var a=new DeterministicRandom(seed);var b=new DeterministicRandom(seed);var c=new DeterministicRandom(seed);
            var first=new ProceduralHeroGenerator(a).Generate(definition,i,tier,true,true);
            var second=new ProceduralHeroGenerator(b).Generate(definition,i,tier,true,true);
            var legacy=new ProceduralHeroGenerator(c).Generate(definition,i,tier,true,false);
            Check(JsonUtility.ToJson(first)==JsonUtility.ToJson(second),"Same seed produced another package");
            Check(a.State==b.State&&a.State==c.State&&first.starGrade==legacy.starGrade&&
                first.strength+first.intelligence+first.resistance+first.agility==legacy.strength+legacy.intelligence+legacy.resistance+legacy.agility,"Direct generation changed campaign RNG/budget");
            Check(SummonCoherenceRules.Violations(first,tier,null).Count==0,"Direct generator incoherent");
        }
        UnityEngine.Object.DestroyImmediate(definition);
    }

    static void NamedRoles()
    {
        using(var csv=new SimulationCsv("Docs/0.75.0/named-edges.csv","role_id","world_seed","class","weapon","skills","violations"))
        foreach(var definition in WorldContent.Named.roles)foreach(int seed in new[]{75017,75029,75041})
        {
            var save=SimulationContext.Fresh(seed);WorldIdentityRules.InitializeNew(save,true);
            var resolved=WorldNamedHeroRules.Resolve(save,definition);
            var h=Fixture(definition.role,definition.stars);
            h.namedRoleId=definition.id;h.heroClassName=resolved.heroClassName;h.profession=resolved.profession;
            h.background=resolved.background;h.displayName=resolved.displayName;h.race=resolved.race;
            h.strength=definition.strength;h.intelligence=definition.intelligence;h.resistance=definition.resistance;h.agility=definition.agility;
            string story=h.background,name=h.displayName,cls=h.heroClassName;
            h.weaponAffinities.Add(new HeroWeaponAffinity{weapon=HeroWeapon.Dagger,affinity=100});
            SummonCoherenceRules.Prepare(h,SummonTier.Premium,seed);
            EquipmentGachaRules.GrantStartingEquipment(save,h,seed);SummonCoherenceRules.Complete(h);
            var errors=SummonCoherenceRules.Violations(h,SummonTier.Premium,save);
            Check(errors.Count==0&&h.background==story&&h.displayName==name&&h.heroClassName==cls,"Named role drift "+definition.id+": "+string.Join(";",errors));
            if(definition.id=="crownless"||definition.id=="glassblade")Check(EquipmentTaxonomyRules.Family(h.summonArchetypeWeapon)==WeaponFamily.Sword,"Signature swordsman given a dagger");
            csv.Row(definition.id,seed,cls,h.weapon,string.Join(";",h.skills),errors.Count);
        }
    }
}
