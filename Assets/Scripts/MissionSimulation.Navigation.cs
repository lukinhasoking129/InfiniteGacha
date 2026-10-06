using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    static void Move(MissionRun run, CombatUnit unit, float x, float z, float dt)
    {
        if (unit == null || unit.dead || unit.nearDeath || !unit.enemy && unit.energy <= 0.5f) return;
        float steeringX, steeringZ;
        if (!DeterministicNavigation.Steer(run, unit.x, unit.z, x, z, out steeringX, out steeringZ)) return;
        if (DeterministicNavigation.Enabled(run))
        {
            x = steeringX;
            z = steeringZ;
        }
        DungeonGatheringMovement.AvoidCollector(run, unit, ref x, ref z);
        float dx = x - unit.x, dz = z - unit.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        if (distance < 0.03f) return;
        float injurySpeed = unit.combatInjury == CombatInjury.SeveredLeg ? 0.45f : unit.combatInjury == CombatInjury.InternalBleeding ? 0.8f : 1f;
        int missionFatigue = Math.Min(95, unit.fatigue + (int)(run.elapsed / 4f));
        float fatigueSpeed = missionFatigue >= 80 ? 0.72f : missionFatigue >= 55 ? 0.87f : 1f;
        float energySpeed = unit.enemy || unit.maxEnergy <= 0 ? 1f : unit.energy < 20f ? 0.58f : unit.energy < 45f ? 0.82f : 1f;
        float mountSpeed = !unit.mounted ? 1f : unit.trainedRider || unit.enemy ? 1.42f : 0.82f;
        float step = Math.Min(distance, FeatRules.MovementSpeed(unit) * injurySpeed * fatigueSpeed * energySpeed * mountSpeed * MissionMentalRules.WorseningFactor(run, unit) * BattlefieldRules.SpeedMultiplier(run.battlefield) * dt);
        float nextX = Clamp(unit.x + dx / distance * step, -MapHalfWidth(run), MapHalfWidth(run));
        float nextZ = Clamp(unit.z + dz / distance * step, -MapHalfDepth(run), MapHalfDepth(run));
        if (!DeterministicNavigation.CanStep(run, unit.x, unit.z, nextX, nextZ)) return;
        unit.x = nextX; unit.z = nextZ;
        UpdateElevation(run, unit);
        if (!unit.enemy) unit.energy = Math.Max(0, unit.energy - dt * (unit.mounted && !unit.trainedRider ? 3.4f : 2.4f));
    }

    static void UpdateElevation(MissionRun run, CombatUnit unit)
    {
        unit.elevation = 0;
        if (run == null || run.tacticalObstacles == null) return;
        foreach (TacticalObstacleState obstacle in run.tacticalObstacles)
        {
            if (obstacle == null || obstacle.kind != 4) continue;
            if (Math.Abs(unit.x - obstacle.x) <= obstacle.width * 0.43f &&
                Math.Abs(unit.z - obstacle.z) <= obstacle.depth * 0.43f)
            { unit.elevation = Math.Max(unit.elevation, obstacle.height); }
        }
    }

    static void MoveToCombatRange(MissionRun run, CombatUnit unit, CombatUnit target, float desiredRange, float dt)
    {
        if (unit == null || target == null) return;
        float dx = unit.x - target.x, dz = unit.z - target.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        if (distance < 0.01f) { dx = unit.enemy ? -1f : 1f; dz = 0; distance = 1f; }
        // Cautious/support AI may prefer distance, but must still stop inside
        // its actual attack reach. Visibility and injuries affect that reach.
        desiredRange = Math.Min(desiredRange, EffectiveRange(run, unit) * 0.95f);
        float standOff = Math.Max(1.05f, desiredRange * 0.82f);
        float destinationX = target.x + dx / distance * standOff;
        float destinationZ = target.z + dz / distance * standOff;
        if (distance > desiredRange * 0.95f || desiredRange > 2.5f && distance < standOff * 0.68f)
            Move(run, unit, destinationX, destinationZ, dt);
    }

    static void FormationPosition(SquadFormation formation, CombatUnit unit, int index, int count, out float x, out float z)
    {
        DutyFormationOffset(formation, unit, index, count, out x, out z);
        z -= 4f;
    }

    static void DutyFormationOffset(SquadFormation formation, CombatUnit unit, int index, int count, out float x, out float z)
    {
        FormationOffset(formation, index, count, out x, out z);
        if (unit == null) return;
        switch (unit.squadDuty)
        {
            case HeroSquadDuty.Vanguard: z += 1.15f; break;
            case HeroSquadDuty.Defender: z += 0.70f; x *= 0.72f; break;
            case HeroSquadDuty.Striker: z += 0.20f; x *= 1.15f; break;
            case HeroSquadDuty.Ranged: z -= 2.10f; x *= 1.25f; break;
            case HeroSquadDuty.Controller: z -= 1.70f; break;
            case HeroSquadDuty.Support: z -= 2.35f; x *= 0.82f; break;
            case HeroSquadDuty.Scout: z -= 0.55f; x = x == 0 ? (index % 2 == 0 ? -3.4f : 3.4f) : x * 1.55f; break;
        }
    }

    static void FormationOffset(SquadFormation formation, int index, int count, out float x, out float z)
    {
        float center = index - (count - 1) * 0.5f;
        x = center * 2.45f;
        z = 0;
        if (formation == SquadFormation.Wedge) z = -Math.Abs(center) * 1.15f;
        else if (formation == SquadFormation.Defensive) { x = center * 1.35f; z = index == 0 ? 0.8f : -0.6f; }
        else if (formation == SquadFormation.Split) { x = index % 2 == 0 ? -3.6f - index * 0.35f : 3.6f + index * 0.35f; z = index % 3 * -0.55f; }
    }

    static float Clamp(float value, float min, float max) => Math.Max(min, Math.Min(max, value));

    public static float MapHalfWidth(MissionRun run) => run != null && run.openWorld && run.mapHalfWidth > 0 ? run.mapHalfWidth : 10f;
    public static float MapHalfDepth(MissionRun run) => run != null && run.openWorld && run.mapHalfDepth > 0 ? run.mapHalfDepth : 7f;
    static float ExtractionX(MissionRun run) => run != null && run.openWorld ? run.extractionX : 0f;
    static float ExtractionZ(MissionRun run) => run != null && run.openWorld ? run.extractionZ : -6.2f;

    static float EffectiveRange(MissionRun run, CombatUnit unit)
    {
        if (MortalityRules.Enabled(run) && unit.fightingUnarmed) return 1.10f;
        float reach = unit.weaponBroken && unit.fightingUnarmed ? 1.10f :
            unit.weaponBroken ? Math.Min(1.25f, unit.range) : unit.range;
        // Smoke limits aiming at distant targets, not the length of a blade.
        // The former 66% tutorial multiplier made a 1.5m sword reach 0.99m,
        // while collision separation kept opponents at least 1.05m apart.
        if (reach > 2.8f)
            reach *= (unit.combatInjury == CombatInjury.LostEye ? 0.72f : 1f) *
                Math.Max(0.5f, Math.Min(1f, run.visibilityPercent <= 0 ? 1f : run.visibilityPercent / 100f));
        return Math.Max(1.10f, reach * BattlefieldRules.RangeMultiplier(run.battlefield, unit) *
            (unit.elevation > 0.5f ? 1.12f : 1f));
    }

    static void MoveDailyCollector(MissionRun run, CombatUnit unit, float dt)
    {
        if (run == null || unit == null || unit.hp <= 0) return;
        if (unit.dailyMaterialCarry > 0)
        {
            Move(run, unit, run.extractionX, run.extractionZ, dt);
            return;
        }
        DailyResourceState resource = DailyDungeonRules.NearestAvailable(run, unit);
        if (resource != null) Move(run, unit, resource.x, resource.z, dt);
    }

    static int ModifiedPower(MissionRun run, CombatUnit unit, int power)
    {
        int injuryPercent = unit.combatInjury == CombatInjury.SeveredArm ? 55 :
            unit.combatInjury == CombatInjury.CrushedHand ? 70 : unit.combatInjury == CombatInjury.InternalBleeding ? 80 : 100;
        if (unit.hasPainResistance && injuryPercent < 100) injuryPercent = Math.Min(100, injuryPercent +
            (MortalityRules.Enabled(run) ? 14 + Math.Min(10, unit.painResistanceLevel) : 14));
        int missionFatigue = Math.Min(95, unit.fatigue + (int)(run.elapsed / 4f));
        int fatiguePercent = missionFatigue >= 80 ? 72 : missionFatigue >= 55 ? 88 : 100;
        int moralePercent = unit.enemy ? 100 : Math.Max(75, Math.Min(110, 80 + unit.morale / 3));
        int compatibilityPercent = unit.enemy ? 100 : Math.Max(90, Math.Min(105, 90 + unit.compatibility / 7));
        int energyPercent = unit.enemy || unit.maxEnergy <= 0 ? 100 : unit.energy < 15f ? 55 : unit.energy < 40f ? 78 : 100;
        int conditionPercent = unit.enemy ? 100 : unit.weaponBroken ? (unit.fightingUnarmed ? 48 : 61) :
            Math.Max(58, 70 + unit.weaponSharpness / 4 - unit.weaponRust / 5);
        if (MortalityRules.Enabled(run) && unit.fightingUnarmed) conditionPercent = 48;
        int sanityPercent = unit.enemy || unit.maxSanity <= 0 ? 100 : unit.sanity < 20 ? 78 : 100;
        int berserkPercent = unit.berserkActive ? 135 : unit.mentalState == MentalState.Fury ? 125 : 100;
        int crashPercent = unit.berserkCrashRemaining > 0 ? Math.Max(35, 100 - Math.Max(1, unit.berserkCrashPenaltyPercent)) : 100;
        int crisisPercent = !unit.enemy && unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 35 ?
            (unit.hasPainFocus ? 116 : unit.hasSurvivalInstinct ? 110 : unit.hasDetermination ? 106 : 100) : 100;
        int mountPercent = !unit.mounted ? 100 : unit.enemy || unit.trainedRider ? 112 :
            Math.Max(45, 100 - Math.Max(1, unit.mountControlPenaltyPercent));
        // Round once. Integer division at every modifier disproportionately
        // erased the small attacks of starting heroes and enemies.
        double scaled = power * (injuryPercent / 100d) * (fatiguePercent / 100d) * (moralePercent / 100d) *
            (compatibilityPercent / 100d) * (energyPercent / 100d) * (conditionPercent / 100d) * (sanityPercent / 100d) *
            (berserkPercent / 100d) * (crashPercent / 100d) * (crisisPercent / 100d) * (mountPercent / 100d) *
            (BattlefieldRules.AttackPercent(run.battlefield, unit) / 100d) * MissionMentalRules.WorseningFactor(run, unit);
        return Math.Max(1, (int)Math.Round(scaled, MidpointRounding.AwayFromZero));
    }

    static void ApplySquadDuty(CombatUnit unit)
    {
        if (unit == null) return;
        switch (unit.squadDuty)
        {
            case HeroSquadDuty.Defender: unit.defense += 2; unit.maxHp += 5; unit.hp += 5; break;
            case HeroSquadDuty.Striker: unit.attack += 2; break;
            case HeroSquadDuty.Support: unit.focus += 2; unit.maxMana += 8; unit.mana += 8; break;
            case HeroSquadDuty.Scout: unit.speed += 0.25f; unit.range += 0.35f; break;
            case HeroSquadDuty.Ranged: unit.range += 1.15f; unit.focus += 1; break;
            case HeroSquadDuty.Controller: unit.focus += 3; unit.maxMana += 5; unit.mana += 5; break;
            default: unit.attack++; unit.maxHp += 3; unit.hp += 3; break;
        }
    }

    static void WearWeapon(MissionRun run, CombatUnit unit)
    {
        if (unit == null || unit.enemy || unit.weaponBroken || MortalityRules.Enabled(run) && unit.fightingUnarmed) return;
        int rankProtection = Math.Max(0, Math.Min(6, (int)unit.equipmentRank));
        int interval = 4 + rankProtection;
        if (unit.weaponPracticeActions % interval == 0) unit.weaponDurability = Math.Max(0, unit.weaponDurability - 1);
        if (unit.weaponPracticeActions % 7 == 0 && unit.weapon != HeroWeapon.Staff)
            unit.weaponSharpness = Math.Max(0, unit.weaponSharpness - 1);
        if ((run.battlefield == BattlefieldType.FrozenPass || run.battlefield == BattlefieldType.BurningVillage) &&
            unit.weaponPracticeActions % 11 == 0) unit.weaponRust = Math.Min(100, unit.weaponRust + 1);
        if (unit.weaponDurability > 0) return;
        unit.weaponBroken = true;
        if (!string.IsNullOrWhiteSpace(unit.storedSecondaryEquipmentId) && unit.storedSecondaryWeapon != HeroWeapon.None &&
            unit.storedSecondaryDurability > 0)
        {
            unit.brokenPrimaryEquipmentId = unit.mainEquipmentId;
            unit.mainEquipmentId = unit.storedSecondaryEquipmentId;
            unit.weapon = unit.storedSecondaryWeapon;
            unit.equipmentRank = unit.storedSecondaryRank;
            unit.weaponDurability = unit.storedSecondaryDurability;
            unit.weaponMaxDurability = unit.storedSecondaryMaxDurability;
            unit.weaponSharpness = unit.storedSecondarySharpness;
            unit.weaponRust = unit.storedSecondaryRust;
            unit.range = WeaponRange(unit.weapon);
            unit.weaponBroken = false;
            unit.fightingUnarmed = false;
            unit.secondaryWeaponDrawn = true;
            run.lastEvent = CampaignEventText.Source("reserveDrawn", null, null, GameText.Arg("hero", unit.name), GameText.Arg("weapon", CampaignRules.WeaponName(unit.weapon)));
            return;
        }
        var random = new DeterministicRandom(unchecked(run.seed ^ unit.visualSeed ^ unit.weaponPracticeActions * 48611));
        unit.fightingUnarmed = random.Range(0, 100) < 48;
        run.lastEvent = CampaignEventText.Source("brokenWeapon", null, null, GameText.Arg("hero", unit.name), GameText.Arg("response", (unit.fightingUnarmed ?
            "passou a lutar desarmado provisoriamente." : "continua usando os restos da arma com alcance e eficiência reduzidos.")));
    }

    static float WeaponRange(HeroWeapon weapon)
    {
        HeroWeapon visual = EquipmentTaxonomyRules.VisualRepresentative(weapon);
        if (weapon == HeroWeapon.Longbow) return 9f;
        if (weapon == HeroWeapon.Musket || weapon == HeroWeapon.Rifle) return 10.5f;
        if (weapon == HeroWeapon.Pistol || weapon == HeroWeapon.Chakram || weapon == HeroWeapon.Wand) return 5.8f;
        if (weapon == HeroWeapon.Pike) return 3.5f;
        weapon = visual;
        switch (weapon)
        {
            case HeroWeapon.Bow: return 7.2f;
            case HeroWeapon.Crossbow: return 8.0f;
            case HeroWeapon.Staff: return 6.4f;
            case HeroWeapon.Spear: return 2.5f;
            case HeroWeapon.ShortSpear: return 2.05f;
            case HeroWeapon.Dagger:
            case HeroWeapon.ShortSword: return 1.35f;
            default: return 1.75f;
        }
    }

}
