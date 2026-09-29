using System;

public static partial class FeatRules
{
    static string TryAwaken(HeroInstance hero, string trigger, int seed)
    {
        if (hero == null || !hero.isAlive) return "";
        string notice = "";
        foreach (AwakeningDefinition awakening in catalog.awakenings)
        {
            if (awakening.trigger != trigger || !MeetsConditions(hero, awakening)) continue;
            HeroSkillRules.Ensure(hero);
            HeroSkillInstance existing = hero.abilities.Find(skill => skill != null &&
                (skill.skillId == awakening.id || skill.displayName == awakening.name));
            if (existing == null && !HeroSkillRules.CanLearn(hero)) continue;
            int progress = existing == null ? 0 : existing.level;
            var random = new DeterministicRandom(unchecked(seed ^ hero.visualSeed * 7919 ^ StableHash(awakening.id) ^ progress * 48611));
            int chance = Math.Max(0, Math.Min(1000, awakening.chance));
            if (existing != null) chance = Math.Max(1, chance / 4);
            if (random.Range(0, 1000) >= chance) continue;
            if (existing != null)
            {
                if (!trigger.StartsWith("situation:", StringComparison.Ordinal) || existing.level >= 10) continue;
                existing.level++;
                GameEventBus.Publish(new SkillAwakened(hero.instanceId, existing.skillId));
                notice += " " + awakening.name + " alcançou nível " + existing.level + ".";
                continue;
            }
            HeroSkillRules.AddDevelopedAbility(hero, awakening.name, "Feito despertado", awakening.rarity, awakening.description);
            HeroSkillInstance created = hero.abilities.Find(skill => skill != null && skill.displayName == awakening.name);
            if (created == null) continue;
            created.skillId = awakening.id;
            created.description = awakening.description;
            created.developmentTendency = TriggerDescription(awakening.trigger);
            notice += " " + hero.displayName + " despertou " + awakening.name + " (" + RarityName(awakening.rarity) + ").";
        }
        return notice;
    }

    static bool MeetsConditions(HeroInstance hero, AwakeningDefinition awakening)
    {
        if (hero.strength < awakening.minStrength || hero.intelligence < awakening.minIntelligence ||
            hero.willpower < awakening.minWillpower) return false;
        if (string.IsNullOrEmpty(awakening.weaponFamily)) return true;
        if (awakening.weaponFamily == "Shield") return hero.offHandWeapon == HeroWeapon.Shield ||
            hero.weapon == HeroWeapon.Shield;
        return string.Equals(EquipmentTaxonomyRules.Family(hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon).ToString(),
            awakening.weaponFamily, StringComparison.Ordinal);
    }

    static int StableHash(string value)
    {
        unchecked { uint hash = 2166136261; foreach (char c in value) { hash ^= c; hash *= 16777619; } return (int)hash; }
    }

    static string RarityName(string rarity)
    {
        switch (rarity)
        {
            case "common": return "comum";
            case "uncommon": return "incomum";
            case "rare": return "rara";
            case "legendary": return "lendária";
            default: return rarity;
        }
    }

    static string TriggerDescription(string trigger)
    {
        switch (trigger)
        {
            case "situation:nearDeath": return "Pode amadurecer após sobreviver à quase-morte.";
            case "situation:bleeding": return "Pode amadurecer após resistir a uma hemorragia.";
            case "situation:critical": return "Pode amadurecer com golpes em pontos vitais.";
            case "situation:mounted": return "Pode amadurecer ao lutar montado.";
            case "kill:Wolves": return "Desperta da experiência contra alcateias.";
            case "kill:Automatons": return "Desperta da experiência contra autômatos.";
            case "kill:GiantInsects": return "Desperta da experiência contra enxames.";
            case "mission:Defense": return "Desperta ao defender posições com escudo.";
            case "mission:Reconnaissance": return "Desperta durante missões de reconhecimento.";
            case "feat:dragon_slayer": return "Marca permanente de um feito contra draconídeos.";
            case "feat:first_clear": return "Marca da primeira vitória registrada pela conta.";
            default: return "Evolui conforme experiências compatíveis com sua origem.";
        }
    }

    public static string SettleHero(GameSaveData save, HeroInstance hero, CombatUnit unit, MissionRun run, bool won)
    {
        if (save == null || save.featRulesVersion <= 0 || run?.featRulesVersion <= 0 || hero == null || unit == null) return "";
        string notice = "";
        int seed = unchecked(run.seed ^ hero.visualSeed ^ run.floor * 104729);
        if (unit.feat?.kills != null) foreach (CombatFeatCounter kill in unit.feat.kills)
            notice += " " + Record(save, hero, kill.key, kill.count, seed);
        if (won) notice += " " + Record(save, hero, "mission:" + run.objectiveType, 1, seed);
        if (unit.feat?.enteredNearDeath == true || unit.nearDeath) notice += " " + Record(save, hero, "situation:nearDeath", 1, seed);
        if (unit.feat?.bled == true || unit.bleeding || unit.combatInjury == CombatInjury.InternalBleeding)
            notice += " " + Record(save, hero, "situation:bleeding", 1, seed);
        if (unit.feat != null && unit.feat.criticalHits > 0) notice += " " + Record(save, hero, "situation:critical", unit.feat.criticalHits, seed);
        if (unit.mounted) notice += " " + Record(save, hero, "situation:mounted", 1, seed);
        if (hero.equippedTitleIds != null) foreach (string id in hero.equippedTitleIds)
        {
            FeatDefinition title = Find(id);
            if (title != null && title.effect == "social" && Unlocked(save, hero, id))
                hero.masterApproval = Math.Min(100, hero.masterApproval + title.value);
        }
        return notice.Trim();
    }

    public static string SettleAccount(GameSaveData save, MissionRun run, bool won, bool firstClear, HeroInstance witness)
    {
        if (save == null || save.featRulesVersion <= 0 || run?.featRulesVersion <= 0 || !won ||
            !run.towerMode || run.isTutorialReplay) return "";
        string notice = Record(save, witness, "account:floorClear", 1, run.seed);
        if (firstClear) notice += " " + Record(save, witness, "account:firstClear", 1, run.seed);
        return notice.Trim();
    }
}
