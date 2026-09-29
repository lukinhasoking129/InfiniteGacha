using System;
using System.Text.RegularExpressions;

/// Pure combat consequences. No presentation, campaign RNG, wall clock or subscribers are consulted.
public static class MortalityRules
{
    public const int CurrentVersion = 1;
    static readonly Regex NewReplayFields = new Regex(
        @",""(?:mortalityRulesVersion|mortalitySettled|fatalCause|injuredRegion|killingAversion|crisisTolerance|crisisMoments|witnessedDeaths|killingRefusals|refusesTarget|refusedTargetId|nextKillingRefusalNotice|composureLevel|painResistanceLevel)"":(?:""(?:[^""\\]|\\.)*""|null|true|false|-?[0-9]+(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?)",
        RegexOptions.CultureInvariant);

    public static bool Enabled(MissionRun run) => run != null && run.mortalityRulesVersion >= CurrentVersion;
    public static string LegacyChecksumJson(string json) => NewReplayFields.Replace(json.Replace("\"mortalityRulesVersion\":0,", "").Replace("\"mortalitySettled\":false,", ""), "");

    public static void MarkDead(MissionRun run, CombatUnit unit, HeroDeathCause cause)
    {
        if (unit == null || unit.dead) return;
        unit.dead = true; unit.hp = 0; unit.nearDeath = false; unit.bleeding = false;
        unit.fatalCause = cause;
        if (!unit.enemy)
        {
            if (Enabled(run) && !DungeonActivityRules.SafeGathering(run)) MissionMentalRules.WitnessDeath(run, unit);
            GameEventBus.Publish(new HeroDied(run.floor, unit.id));
        }
    }

    public static void EnforceInjury(MissionRun run, CombatUnit unit)
    {
        if (!Enabled(run) || unit == null || unit.dead) return;
        bool damagedArm = unit.combatInjury == CombatInjury.SeveredArm || unit.combatInjury == CombatInjury.CrushedHand;
        if (!damagedArm) return;
        // Left arm loss prevents a shield/two-handed bow; right arm loss removes the dominant grip.
        bool right = unit.injuredRegion != VitalPoint.LeftArm;
        if (!right) unit.offHandWeapon = HeroWeapon.None;
        bool twoHanded = EquipmentTaxonomyRules.Handedness(unit.weapon) == WeaponHandedness.TwoHanded;
        if (right || twoHanded)
        {
            unit.fightingUnarmed = true;
            unit.offHandWeapon = HeroWeapon.None;
        }
    }

    public static string CauseKey(HeroDeathCause cause)
    {
        switch (cause)
        {
            case HeroDeathCause.Hemorrhage: return "mortality.cause.hemorrhage";
            case HeroDeathCause.BleedOut: return "mortality.cause.bleedOut";
            case HeroDeathCause.FriendlyFire: return "mortality.cause.friendlyFire";
            case HeroDeathCause.SpecialMissionFailure: return "mortality.cause.special";
            case HeroDeathCause.TotalAnnihilation: return "mortality.cause.annihilation";
            case HeroDeathCause.FatalWound: return "mortality.cause.fatal";
            default: return "mortality.cause.unknown";
        }
    }
}
