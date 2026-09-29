using System;
using System.Collections.Generic;

public static partial class FeatRules
{
    public static void PrepareUnit(GameSaveData save, HeroInstance hero, CombatUnit unit)
    {
        if (save == null || save.featRulesVersion <= 0 || hero == null || unit == null) return;
        unit.feat = new CombatFeatSnapshot();
        unit.feat.trainedHunter = HeroSkillRules.HasLearnedAbility(hero, "Rastreamento de Caça");
        unit.feat.trainedGatherer = HeroSkillRules.HasLearnedAbility(hero, "Extração Criteriosa");
        if (hero.equippedTitleIds != null) foreach (string titleId in hero.equippedTitleIds)
        {
            if (!Unlocked(save, hero, titleId)) continue;
            FeatDefinition title = Find(titleId);
            if (title != null) ApplyEffect(unit, title.effect, title.category, title.value);
        }
        if (hero.abilities == null) return;
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (skill == null) continue;
            foreach (AwakeningDefinition awakening in catalog.awakenings)
                if (skill.skillId == awakening.id || skill.displayName == awakening.name)
                { ApplyEffect(unit, awakening.effect, awakening.category, awakening.value * Math.Max(1, skill.level)); break; }
        }
    }

    static void ApplyEffect(CombatUnit unit, string effect, string category, int value)
    {
        switch (effect)
        {
            case "attack": unit.attack += value; break;
            case "defense": unit.defense += value; break;
            case "focus": unit.focus += value; break;
            case "speed": unit.speed *= 1f + value / 100f; break;
            case "morale": unit.morale = Math.Min(100, unit.morale + value); break;
            case "maxEnergy": unit.maxEnergy += value; unit.energy += value; break;
            case "attackCategory":
            case "guardCategory":
                unit.feat.modifiers.Add(new CombatFeatModifier { effect = effect, category = category, value = value });
                break;
            // Social favourability is awarded on settlement, not by combat snapshots.
        }
    }

    public static int OutgoingPower(CombatUnit attacker, CombatUnit victim, int power)
    {
        if (attacker?.feat?.modifiers == null || victim == null) return power;
        foreach (CombatFeatModifier modifier in attacker.feat.modifiers)
            if (modifier.effect == "attackCategory" && Matches(victim, modifier.category))
                power = Math.Max(1, power * (100 + modifier.value) / 100);
        return power;
    }

    public static int IncomingDamage(CombatUnit victim, CombatUnit attacker, int damage)
    {
        if (victim?.feat?.modifiers == null || attacker == null) return damage;
        foreach (CombatFeatModifier modifier in victim.feat.modifiers)
            if (modifier.effect == "guardCategory" && Matches(attacker, modifier.category))
                damage = Math.Max(1, damage * Math.Max(10, 100 - modifier.value) / 100);
        return damage;
    }

    static bool Matches(CombatUnit unit, string category) => category == "Draconid" ?
        unit.race == HeroRace.Draconid : string.Equals(unit.enemyArchetype.ToString(), category, StringComparison.Ordinal);

    public static void RecordDefeat(CombatUnit attacker, CombatUnit victim)
    {
        if (attacker?.feat == null || victim == null || !victim.enemy) return;
        AddKill(attacker.feat.kills, "kill:" + victim.enemyArchetype);
        if (victim.race == HeroRace.Draconid) AddKill(attacker.feat.kills, "kill:Draconid");
    }

    static void AddKill(List<CombatFeatCounter> counters, string key)
    {
        CombatFeatCounter counter = counters.Find(item => item.key == key);
        if (counter == null) { counter = new CombatFeatCounter { key = key }; counters.Add(counter); }
        counter.count++;
    }

    public static int EffectForTest(FeatDefinition definition, CombatUnit target)
    {
        var unit = new CombatUnit { attack = 10, defense = 10, focus = 10, speed = 2, morale = 50, energy = 50, maxEnergy = 50,
            feat = new CombatFeatSnapshot() };
        ApplyEffect(unit, definition.effect, definition.category, definition.value);
        if (definition.effect == "attackCategory") return OutgoingPower(unit, target, 100);
        if (definition.effect == "guardCategory") return IncomingDamage(unit, target, 100);
        if (definition.effect == "attack") return unit.attack;
        if (definition.effect == "defense") return unit.defense;
        if (definition.effect == "focus") return unit.focus;
        if (definition.effect == "speed") return (int)Math.Round(unit.speed * 100);
        if (definition.effect == "morale") return unit.morale;
        if (definition.effect == "maxEnergy") return (int)unit.maxEnergy;
        return definition.effect == "social" ? definition.value : 0;
    }
}
