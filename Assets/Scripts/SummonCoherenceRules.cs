using System;
using System.Collections.Generic;

[Serializable] public sealed class SummonCoherenceDocument
{
    public int schemaVersion, generatorVersion;
    public SummonArchetypeDefinition[] archetypes;
    public NamedSummonWeaponDefinition[] namedRoles;
}
[Serializable] public sealed class NamedSummonWeaponDefinition
{
    public string roleId;
    public HeroWeapon[] weapons;
}
[Serializable] public sealed class SummonArchetypeDefinition
{
    public string id;
    public int role;
    public HeroWeapon[] weapons;
    public WeaponFamily[] families;
    public HeroArmor armor;
    // Core axes: strength=0, intelligence=1, resistance=2, agility=3.
    public int[] attributeOrder;
}

/// <summary>
/// Birth-only coherence, after banner resolution and before starting equipment.
/// Never installed by save migration, training or an equipment change. All
/// additional choices use a local channel, not the campaign random stream.
/// </summary>
public static class SummonCoherenceRules
{
    public const int Version = 1;
    public static readonly SummonCoherenceDocument Data = ContentCatalogLoader.Load<SummonCoherenceDocument>(
        "Content/v1/summon-coherence", 1);

    public static SummonArchetypeDefinition Profile(HeroInstance hero)
        => hero == null ? null : Array.Find(Data.archetypes, x => x.role == (int)hero.role);

    public static bool CompatibleWeapon(HeroInstance hero, HeroWeapon weapon)
    {
        var p = Profile(hero);
        if (weapon == HeroWeapon.None) return true;
        if (p == null || Array.IndexOf(p.families, EquipmentTaxonomyRules.Family(weapon)) < 0) return false;
        var named = Array.Find(Data.namedRoles, x => x.roleId == hero.namedRoleId);
        // Named signature classes can narrow a general style (a named swordsman
        // is not a dagger class merely because both can fill the striker duty).
        return named == null || Array.Exists(named.weapons, w => EquipmentTaxonomyRules.Family(w) == EquipmentTaxonomyRules.Family(weapon));
    }

    public static void Prepare(HeroInstance hero, SummonTier tier, int seed)
    {
        if (hero == null || hero.summonCoherenceVersion != 0) return;
        var p = Profile(hero);
        if (p == null) throw new InvalidOperationException("Missing summon archetype: " + hero.role);
        // A named mundane role may replace an originally arcane roll. Do not
        // leak that roll's magic into the new identity, or create extra mages.
        if (hero.role != HeroRole.Arcanist)
            hero.magicAffinity = hero.secondaryMagicAffinity = MagicAffinity.None;
        else if (tier == SummonTier.Standard || hero.magicAffinity == MagicAffinity.None)
            throw new InvalidOperationException("Arcane summon without an advanced altar/school");

        var rng = new DeterministicRandom(unchecked(seed ^ hero.visualSeed ^ 0x075C041));
        int best = int.MinValue;
        var candidates = new List<HeroWeapon>();
        var named = Array.Find(Data.namedRoles, x => x.roleId == hero.namedRoleId);
        foreach (HeroWeapon weapon in named == null ? p.weapons : named.weapons)
        {
            int affinity = 0;
            if (hero.weaponAffinities != null) foreach (var a in hero.weaponAffinities)
                if (a != null && EquipmentTaxonomyRules.Family(a.weapon) == EquipmentTaxonomyRules.Family(weapon))
                    affinity = Math.Max(affinity, a.affinity);
            if (affinity > best) { best = affinity; candidates.Clear(); }
            if (affinity == best) candidates.Add(weapon);
        }
        hero.summonArchetypeWeapon = candidates[rng.Range(0, candidates.Count)];
        hero.squadDuty = HeroIdentityRules.DefaultDuty(hero.role);
        // Permute the existing rolled budget, not extra points. Civilians keep
        // their profession-driven profile; they remain trainable combatants.
        if (hero.isCombatant) AlignAttributes(hero, p.attributeOrder);
        hero.summonCoherenceVersion = Version;
        HeroSkillRules.RealignSummonSkills(hero, hero.summonArchetypeWeapon);
    }

    static void AlignAttributes(HeroInstance h, int[] order)
    {
        int attackOffset = h.attack - h.strength, defenseOffset = h.defense - h.resistance, focusOffset = h.focus - h.intelligence;
        int[] values = { h.strength, h.intelligence, h.resistance, h.agility };
        Array.Sort(values);
        int[] aligned = new int[4];
        for (int i = 0; i < 4; i++) aligned[order[i]] = values[3 - i];
        h.strength = aligned[0]; h.intelligence = aligned[1]; h.resistance = aligned[2]; h.agility = aligned[3];
        h.attack = Math.Max(1, h.strength + attackOffset);
        h.defense = Math.Max(0, h.resistance + defenseOffset);
        h.focus = Math.Max(1, h.intelligence + focusOffset);
    }

    public static void Complete(HeroInstance hero)
    {
        if (hero == null || hero.summonCoherenceVersion != Version) return;
        // Unarmed at home does not erase the chosen class/discipline. ★1 still
        // receives only the mission's temporary rusty sword, not an owned item.
        HeroWeapon actual = hero.weapon;
        hero.weapon = hero.summonArchetypeWeapon;
        if (string.IsNullOrEmpty(hero.namedRoleId)) HeroClassRules.Refresh(hero);
        hero.weapon = actual;
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
    }

    /// <summary>Read-only birth-package audit, also works on the old cohort.</summary>
    public static List<string> Violations(HeroInstance h, SummonTier tier, GameSaveData save)
    {
        var errors = new List<string>();
        var p = Profile(h);
        if (p == null) { errors.Add("archetype"); return errors; }
        HeroWeapon discipline = h.summonCoherenceVersion == Version ? h.summonArchetypeWeapon :
            h.weapon != HeroWeapon.None ? h.weapon : h.role == HeroRole.Arcanist ? HeroWeapon.Staff : HeroWeapon.Sword;
        if (h.role == HeroRole.Arcanist && (tier == SummonTier.Standard || h.magicAffinity == MagicAffinity.None)) errors.Add("magic-altar-school");
        if (h.role != HeroRole.Arcanist && h.magicAffinity != MagicAffinity.None) errors.Add("magic-leak");
        if (!CompatibleWeapon(h, h.weapon)) errors.Add("weapon-family");
        if (h.armor != HeroArmor.None && EquipmentTaxonomyRules.Family(h.armor) != EquipmentTaxonomyRules.Family(p.armor)) errors.Add("armor-family");
        if (h.starGrade <= 1 && (h.weapon != HeroWeapon.None || !string.IsNullOrEmpty(h.equippedMainHandId))) errors.Add("one-star-owned-weapon");
        if (h.isCombatant)
        {
            int[] stats = { h.strength, h.intelligence, h.resistance, h.agility };
            for (int i = 0; i < 3; i++) if (stats[p.attributeOrder[i]] < stats[p.attributeOrder[i + 1]]) { errors.Add("attribute-order"); break; }
        }
        string expectedClass = ExpectedClass(h, discipline);
        if (h.heroClassName != expectedClass) errors.Add("class-identity");
        if (h.abilities != null) for (int i = 0; i < h.abilities.Count; i++)
            if (!HeroSkillRules.SummonSkillCompatible(h, discipline, i, h.abilities[i])) errors.Add("skill-" + i);
        if (save != null)
        {
            if (!string.IsNullOrEmpty(h.equippedMainHandId))
            {
                var item = save.equipmentInventory.Find(x => x.instanceId == h.equippedMainHandId);
                if (item == null || item.kind != EquipmentKind.Weapon || item.weapon != h.weapon || !CompatibleWeapon(h, item.weapon)) errors.Add("owned-weapon");
            }
            if (!string.IsNullOrEmpty(h.equippedArmorId))
            {
                var item = save.equipmentInventory.Find(x => x.instanceId == h.equippedArmorId);
                if (item == null || item.kind != EquipmentKind.Armor || item.armor != h.armor) errors.Add("owned-armor");
            }
        }
        return errors;
    }

    static string ExpectedClass(HeroInstance h, HeroWeapon discipline)
    {
        if (!string.IsNullOrEmpty(h.namedRoleId))
        {
            var named = Array.Find(WorldContent.Named.roles, x => x.id == h.namedRoleId);
            return named == null ? "" : GameText.GetSource(named.classKey);
        }
        // Audit a copy; never change the hero, class, RNG or save while inspecting.
        var copy = new HeroInstance { starGrade = h.starGrade, role = h.role, isCombatant = h.isCombatant,
            profession = h.profession, weapon = discipline, squadDuty = h.squadDuty, magicAffinity = h.magicAffinity,
            strength = h.strength, intelligence = h.intelligence, resistance = h.resistance, agility = h.agility,
            abilities = h.abilities, weaponAffinities = h.weaponAffinities };
        copy.summonCoherenceVersion = h.summonCoherenceVersion;
        HeroClassRules.Refresh(copy);
        return copy.heroClassName;
    }
}
