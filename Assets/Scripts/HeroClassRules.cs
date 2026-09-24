using System;

/// <summary>
/// Classes are generated from the life and fighting style of the hero at the
/// moment they cross the three-star threshold. They are not squad duties.
/// </summary>
public static class HeroClassRules
{
    public const int CurrentVersion = 1;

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
        return hero == null || string.IsNullOrWhiteSpace(hero.heroClassName) ? "Novato" : hero.heroClassName;
    }

    static string Generate(HeroInstance hero)
    {
        if (hero.starGrade <= 2)
        {
            if (!hero.isCombatant && !string.IsNullOrWhiteSpace(hero.profession)) return hero.profession;
            return hero.starGrade <= 1 ? "Novato" : "Aprendiz";
        }

        HeroWeapon weapon = hero.weapon == HeroWeapon.None ? PreferredAffinityWeapon(hero) : hero.weapon;
        string foundation;
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Sword: foundation = hero.squadDuty == HeroSquadDuty.Defender ? "Guardião de Lâmina" : "Espadachim"; break;
            case WeaponFamily.Dagger: foundation = hero.squadDuty == HeroSquadDuty.Scout ? "Infiltrador" : "Combatente de Adaga"; break;
            case WeaponFamily.Axe: foundation = "Guerreiro do Machado"; break;
            case WeaponFamily.Polearm: foundation = weapon == HeroWeapon.Naginata || weapon == HeroWeapon.Guandao ? "Guardião de Haste" : "Lanceiro"; break;
            case WeaponFamily.Bow: foundation = "Arqueiro"; break;
            case WeaponFamily.Crossbow: foundation = "Besteiro"; break;
            case WeaponFamily.Firearm: foundation = "Atirador"; break;
            case WeaponFamily.Impact: foundation = hero.squadDuty == HeroSquadDuty.Defender ? "Quebra-Linhas" : "Combatente de Impacto"; break;
            case WeaponFamily.Staff: foundation = hero.magicAffinity == MagicAffinity.None ? "Monge do Cajado" : MagicFoundation(hero.magicAffinity); break;
            case WeaponFamily.Shield: foundation = "Guardião de Escudo"; break;
            case WeaponFamily.Thrown: foundation = "Arremessador"; break;
            default: foundation = RoleFoundation(hero.role); break;
        }

        string discipline = DisciplineQualifier(hero);
        string signature = AbilityQualifier(hero);
        if (!string.IsNullOrWhiteSpace(signature)) return foundation + " " + discipline + " • " + signature;
        return foundation + " " + discipline;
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
        switch (role)
        {
            case HeroRole.Guardian: return "Vanguardeiro";
            case HeroRole.Duelist: return "Duelista";
            case HeroRole.Ranger: return "Batedor";
            case HeroRole.Arcanist: return "Arcanista";
            case HeroRole.Support: return "Apoiador";
            default: return "Combatente";
        }
    }

    static string MagicFoundation(MagicAffinity affinity)
    {
        switch (affinity)
        {
            case MagicAffinity.Fire: return "Mago do Fogo";
            case MagicAffinity.Water: return "Mago das Marés";
            case MagicAffinity.Wind: return "Mago dos Ventos";
            case MagicAffinity.Earth: return "Mago da Terra";
            case MagicAffinity.Space: return "Mago Espacial";
            case MagicAffinity.Shadow: return "Mago das Sombras";
            case MagicAffinity.Light: return "Mago da Luz";
            case MagicAffinity.Support: return "Tecelão de Suporte";
            default: return "Manipulador Arcano";
        }
    }

    static string DisciplineQualifier(HeroInstance hero)
    {
        int max = Math.Max(hero.strength, Math.Max(hero.intelligence, Math.Max(hero.resistance, hero.agility)));
        if (max == hero.intelligence) return hero.squadDuty == HeroSquadDuty.Controller ? "Tático" : "Rúnico";
        if (max == hero.resistance) return hero.squadDuty == HeroSquadDuty.Defender ? "Inabalável" : "Resiliente";
        if (max == hero.agility) return hero.squadDuty == HeroSquadDuty.Scout ? "Errante" : "Ágil";
        return hero.squadDuty == HeroSquadDuty.Striker ? "de Ruptura" : "de Assalto";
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
        Ensure(hero);
        string value = (hero.heroClassName ?? "").ToLowerInvariant();
        if (value.Contains("guardião") || value.Contains("vanguard") || value.Contains("bastião") || value.Contains("resiliente")) hero.resistance++;
        else if (value.Contains("arqueiro") || value.Contains("besteiro") || value.Contains("atirador") || value.Contains("infiltrador") || value.Contains("ágil")) hero.agility++;
        else if (value.Contains("mago") || value.Contains("arcano") || value.Contains("rúnico") || value.Contains("tecelão")) hero.intelligence++;
        else hero.strength++;
    }
}
