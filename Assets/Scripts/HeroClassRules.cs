using System;

/// <summary>
/// Classes are generated from the life and fighting style of the hero at the
/// moment they cross the three-star threshold. They are not squad duties.
/// </summary>
public static class HeroClassRules
{
    public const int CurrentVersion = 1;
    public static string NoviceName => catalog.novice.text;
    static readonly HeroClassCatalogDocument catalog = ContentCatalogLoader.Load<HeroClassCatalogDocument>(
        "Content/v1/hero-classes", 1);

    static string Label(LocalizedContentLabel[] labels, int index, string fallback)
    {
        return labels != null && index >= 0 && index < labels.Length && labels[index] != null ?
            labels[index].text : fallback;
    }

    public static void Ensure(HeroInstance hero)
    {
        if (hero == null) return;
        // A classe é cunhada no avanço, usando o histórico existente naquele
        // instante. Trocar equipamento ou função depois disso não rerrola a
        // identidade; um avanço futuro pode chamar Refresh explicitamente.
        if (hero.heroClassVersion >= CurrentVersion && !string.IsNullOrWhiteSpace(hero.heroClassName)) return;
        Refresh(hero);
    }

    public static void Refresh(HeroInstance hero)
    {
        if (hero == null) return;
        hero.heroClassName = Generate(hero);
        hero.heroClassSignature = Signature(hero);
        hero.heroClassVersion = CurrentVersion;
    }

    public static string DisplayClass(HeroInstance hero)
    {
        Ensure(hero);
        return hero == null || string.IsNullOrWhiteSpace(hero.heroClassName) ? catalog.novice.text : hero.heroClassName;
    }

    static string Generate(HeroInstance hero)
    {
        if (hero.starGrade <= 2)
        {
            if (!hero.isCombatant && !string.IsNullOrWhiteSpace(hero.profession)) return hero.profession;
            return hero.starGrade <= 1 ? catalog.novice.text : catalog.apprentice.text;
        }

        HeroWeapon weapon = hero.weapon == HeroWeapon.None ? PreferredAffinityWeapon(hero) : hero.weapon;
        string foundation;
        WeaponFamily family = EquipmentTaxonomyRules.Family(weapon);
        switch (family)
        {
            case WeaponFamily.Sword: foundation = hero.squadDuty == HeroSquadDuty.Defender ?
                catalog.swordDefender.text : Label(catalog.families, (int)family, "Espadachim"); break;
            case WeaponFamily.Dagger: foundation = hero.squadDuty == HeroSquadDuty.Scout ?
                catalog.daggerScout.text : Label(catalog.families, (int)family, "Combatente de Adaga"); break;
            case WeaponFamily.Polearm: foundation = weapon == HeroWeapon.Naginata || weapon == HeroWeapon.Guandao ?
                catalog.polearmSpecial.text : Label(catalog.families, (int)family, "Lanceiro"); break;
            case WeaponFamily.Impact: foundation = hero.squadDuty == HeroSquadDuty.Defender ?
                catalog.impactDefender.text : Label(catalog.families, (int)family, "Combatente de Impacto"); break;
            case WeaponFamily.Staff: foundation = hero.magicAffinity == MagicAffinity.None ?
                catalog.staffWithoutMagic.text : MagicFoundation(hero.magicAffinity); break;
            case WeaponFamily.Axe: case WeaponFamily.Bow: case WeaponFamily.Crossbow:
            case WeaponFamily.Firearm: case WeaponFamily.Shield: case WeaponFamily.Thrown:
                foundation = Label(catalog.families, (int)family, "Combatente"); break;
            default: foundation = RoleFoundation(hero.role); break;
        }

        if (hero.summonCoherenceVersion == SummonCoherenceRules.Version && hero.role == HeroRole.Support)
            foundation = RoleFoundation(hero.role); // First aid is not a staff/magic combat class.

        string discipline = DisciplineQualifier(hero);
        if (hero.summonCoherenceVersion == SummonCoherenceRules.Version && hero.role == HeroRole.Support && DominantStat(hero) == "INT")
            discipline = catalog.intelligenceController.text;
        string signature = AbilityQualifier(hero);
        if (!string.IsNullOrWhiteSpace(signature)) return foundation + " " + discipline + " • " + signature;
        return foundation + " " + discipline;
    }

    public static string GenerateCandidate(HeroInstance hero, HeroWeapon weapon, HeroSquadDuty duty, int axis)
    {
        int best = Math.Max(hero.strength, Math.Max(hero.intelligence, Math.Max(hero.resistance, hero.agility))) + 1;
        var profile = new HeroInstance { starGrade = 3, role = hero.role, weapon = weapon, squadDuty = duty,
            magicAffinity = hero.magicAffinity, strength = axis == 0 ? best : hero.strength,
            intelligence = axis == 1 ? best : hero.intelligence, resistance = axis == 2 ? best : hero.resistance,
            agility = axis == 3 ? best : hero.agility, abilities = hero.abilities };
        return Generate(profile);
    }

    static HeroWeapon PreferredAffinityWeapon(HeroInstance hero)
    {
        if (hero.weaponAffinities != null)
        {
            HeroWeapon best = HeroWeapon.None; int score = int.MinValue;
            foreach (HeroWeaponAffinity affinity in hero.weaponAffinities)
                if (affinity != null && affinity.affinity > score) { score = affinity.affinity; best = affinity.weapon; }
            if (best != HeroWeapon.None) return best;
        }
        switch (hero.role)
        {
            case HeroRole.Guardian: return HeroWeapon.Shield;
            case HeroRole.Ranger: return HeroWeapon.Bow;
            case HeroRole.Arcanist: case HeroRole.Support: return HeroWeapon.Staff;
            case HeroRole.Duelist: return HeroWeapon.Rapier;
            default: return HeroWeapon.Sword;
        }
    }

    static string RoleFoundation(HeroRole role)
    {
        return Label(catalog.roles, (int)role, "Combatente");
    }

    static string MagicFoundation(MagicAffinity affinity)
    {
        return Label(catalog.magic, (int)affinity, "Manipulador Arcano");
    }

    static string DisciplineQualifier(HeroInstance hero)
    {
        int max = Math.Max(hero.strength, Math.Max(hero.intelligence, Math.Max(hero.resistance, hero.agility)));
        if (max == hero.intelligence) return hero.squadDuty == HeroSquadDuty.Controller ?
            catalog.intelligenceController.text : catalog.intelligenceOther.text;
        if (max == hero.resistance) return hero.squadDuty == HeroSquadDuty.Defender ?
            catalog.resistanceDefender.text : catalog.resistanceOther.text;
        if (max == hero.agility) return hero.squadDuty == HeroSquadDuty.Scout ?
            catalog.agilityScout.text : catalog.agilityOther.text;
        return hero.squadDuty == HeroSquadDuty.Striker ? catalog.strengthStriker.text : catalog.strengthOther.text;
    }

    static string AbilityQualifier(HeroInstance hero)
    {
        if (hero.abilities == null || hero.abilities.Count == 0) return "";
        HeroSkillInstance best = null;
        foreach (HeroSkillInstance skill in hero.abilities)
            if (skill != null && !string.IsNullOrWhiteSpace(skill.displayName) &&
                (best == null || skill.level > best.level || skill.level == best.level && skill.fusionDepth > best.fusionDepth)) best = skill;
        if (best == null) return "";
        string name = best.displayName.Replace(" básica", "").Replace(" básico", "").Trim();
        return name.Length > 30 ? name.Substring(0, 30).Trim() : name;
    }

    static string Signature(HeroInstance hero) => hero.starGrade + "|" + hero.role + "|" + hero.squadDuty + "|" +
        EquipmentTaxonomyRules.Family(hero.weapon) + "|" + hero.magicAffinity + "|" + DominantStat(hero) + "|" + AbilityQualifier(hero);

    static string DominantStat(HeroInstance hero)
    {
        int max = Math.Max(hero.strength, Math.Max(hero.intelligence, Math.Max(hero.resistance, hero.agility)));
        return max == hero.intelligence ? "INT" : max == hero.resistance ? "VIT" : max == hero.agility ? "AGI" : "FOR";
    }

    public static HeroSquadDuty RecommendedDuty(HeroInstance hero)
    {
        if (hero == null) return HeroSquadDuty.Vanguard;
        if (hero.intelligence >= hero.strength + 5 && hero.magicAffinity != MagicAffinity.None) return HeroSquadDuty.Controller;
        if (hero.resistance >= hero.agility + 5) return HeroSquadDuty.Defender;
        WeaponFamily family = EquipmentTaxonomyRules.Family(hero.weapon);
        if (family == WeaponFamily.Bow || family == WeaponFamily.Crossbow || family == WeaponFamily.Firearm) return HeroSquadDuty.Ranged;
        if (hero.agility >= hero.strength + 4) return HeroSquadDuty.Scout;
        if (hero.role == HeroRole.Support) return HeroSquadDuty.Support;
        return hero.strength >= hero.resistance ? HeroSquadDuty.Striker : HeroSquadDuty.Vanguard;
    }

    public static string RecommendedTraining(HeroInstance hero)
    {
        if (hero == null) return "geral";
        if (hero.intelligence > hero.strength && hero.magicAffinity != MagicAffinity.None) return "uso de foco/cajado e controle";
        if (hero.resistance >= hero.strength && hero.resistance >= hero.agility) return "guarda e vitalidade";
        if (hero.agility > hero.strength) return "mobilidade e alcance";
        return "físico e uso da arma equipada";
    }

    public static void ApplyCombatClass(HeroInstance hero, ref HeroCombatStats stats)
    {
        if (hero == null || hero.starGrade < 3) return;
        if (HeroProgressionRules.ClassPending(hero)) return;
        Ensure(hero);
        int tier = Math.Max(1, hero.starGrade - 2);
        string value = (hero.heroClassName ?? "").ToLowerInvariant();
        if (value.Contains("guardião") || value.Contains("vanguard") || value.Contains("bastião") || value.Contains("inabalável"))
            stats.defense += 2 * tier;
        else if (value.Contains("arqueiro") || value.Contains("besteiro") || value.Contains("atirador") || value.Contains("arremessador"))
        { stats.range += 0.25f * tier; stats.speed += 0.08f * tier; }
        else if (value.Contains("mago") || value.Contains("arcano") || value.Contains("rúnico") || value.Contains("tecelão"))
        { stats.focus += 3 * tier; stats.range += 0.2f * tier; }
        else if (value.Contains("duel") || value.Contains("infiltrador") || value.Contains("adaga"))
        { stats.attack += tier; stats.focus += tier; stats.attackInterval *= 0.94f; }
        else
            stats.attack += 2 * tier;

        string originalDuty = "|" + hero.squadDuty + "|";
        if (!string.IsNullOrWhiteSpace(hero.heroClassSignature) && hero.heroClassSignature.Contains(originalDuty))
        {
            stats.attack += tier;
            stats.defense += tier;
            stats.focus += tier;
        }
    }

    public static void ApplyLevelGrowth(HeroInstance hero)
    {
        if (hero == null || hero.starGrade < 3) return;
        if (HeroProgressionRules.Enabled(hero)) return;
        Ensure(hero);
        string value = (hero.heroClassName ?? "").ToLowerInvariant();
        if (value.Contains("guardião") || value.Contains("vanguard") || value.Contains("bastião") || value.Contains("resiliente")) hero.resistance++;
        else if (value.Contains("arqueiro") || value.Contains("besteiro") || value.Contains("atirador") || value.Contains("infiltrador") || value.Contains("ágil")) hero.agility++;
        else if (value.Contains("mago") || value.Contains("arcano") || value.Contains("rúnico") || value.Contains("tecelão")) hero.intelligence++;
        else hero.strength++;
    }
}
