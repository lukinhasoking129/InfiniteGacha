using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    static void Timers(MissionRun run, CombatUnit unit, float dt)
    {
        if (unit == null || unit.dead) return;
        if (MortalityRules.Enabled(run))
        {
            MortalityRules.EnforceInjury(run, unit);
            MissionMentalRules.UpdateState(run, unit);
        }
        unit.attackCooldown = Math.Max(0, unit.attackCooldown - dt);
        unit.skillCooldown = Math.Max(0, unit.skillCooldown - dt);
        unit.guardTime = Math.Max(0, unit.guardTime - dt);
        unit.flash = Math.Max(0, unit.flash - dt);
        unit.attackEffect = Math.Max(0, unit.attackEffect - dt);
        unit.refusalTime = Math.Max(0, unit.refusalTime - dt);
        if (unit.furyRemaining > 0)
        {
            unit.furyRemaining = Math.Max(0, unit.furyRemaining - dt);
            if (unit.furyRemaining <= 0 && unit.mentalState == MentalState.Fury)
                unit.mentalState = unit.preFuryMentalState;
        }
        if (unit.berserkActive)
        {
            unit.berserkRemaining = Math.Max(0, unit.berserkRemaining - dt);
            if (unit.berserkRemaining <= 0)
            {
                unit.berserkActive = false;
                unit.berserkCrashRemaining = Math.Max(1f, unit.berserkCrashSeconds);
                run.lastEvent = CampaignEventText.Source("berserkCrash", null, null, GameText.Arg("hero", unit.name));
            }
        }
        else unit.berserkCrashRemaining = Math.Max(0, unit.berserkCrashRemaining - dt);
        if (!unit.enemy && unit.maxMana > 0) unit.mana = Math.Min(unit.maxMana, unit.mana + dt * (1.5f + unit.focus * 0.025f));
        if (!unit.enemy && unit.maxEnergy > 0 && !unit.nearDeath)
            unit.energy = Math.Min(unit.maxEnergy, unit.energy + dt * 3.2f);
        if (!unit.enemy && !string.IsNullOrWhiteSpace(unit.consumableId))
            TryUseEquippedConsumable(run, unit);
        if (!unit.enemy && unit.armorSpecialEffectId == "regeneration" && unit.hp > 0 && unit.hp < unit.maxHp)
        {
            unit.specialEffectPulse += dt;
            if (unit.specialEffectPulse >= 4f)
            { unit.specialEffectPulse -= 4f; unit.hp = Math.Min(unit.maxHp, unit.hp + Math.Max(1, unit.armorSpecialEffectPower)); }
        }
        if (unit.nearDeath)
        {
            unit.bleedOutTime = Math.Max(0, unit.bleedOutTime - dt);
            if (unit.bleedOutTime <= 0)
            {
                if (MortalityRules.Enabled(run))
                {
                    MortalityRules.MarkDead(run, unit, unit.fatalCause == HeroDeathCause.Hemorrhage || unit.fatalCause == HeroDeathCause.FriendlyFire ?
                        unit.fatalCause : HeroDeathCause.BleedOut);
                    run.lastEvent = GameText.GetSource("mortality.died", GameText.Arg("name", unit.name));
                    return;
                }
                unit.dead = true;
                unit.nearDeath = false;
                unit.bleeding = false;
                run.lastEvent = CampaignEventText.Source("bleedOut", null, null, GameText.Arg("hero", unit.name));
                if (!unit.enemy) GameEventBus.Publish(new HeroDied(run.floor, unit.id));
            }
            return;
        }
        if (unit.bleeding && unit.hp > 0)
        {
            unit.bleedPulse += dt;
            if (unit.bleedPulse >= 1f)
            {
                unit.bleedPulse -= 1f;
                int bleedingDamage = Math.Max(1, unit.maxHp / 100);
                unit.hp = Math.Max(0, unit.hp - bleedingDamage);
                if (!unit.enemy) GameEventBus.Publish(new HeroDamaged(run.floor, unit.id, bleedingDamage, unit.hp));
                if (unit.hp <= 0)
                {
                    if (unit.enemy) { unit.dead = true; run.lastEvent = CampaignEventText.Source("hemorrhage", null, null, GameText.Arg("hero", unit.name)); }
                    else
                    {
                        if (MortalityRules.Enabled(run)) unit.fatalCause = HeroDeathCause.Hemorrhage;
                        EnterNearDeath(run, unit, 0);
                    }
                }
            }
        }
        if (!unit.enemy && unit.hasBerserk && !unit.berserkActive && unit.berserkCrashRemaining <= 0 &&
            unit.berserkActivations == 0 && unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 35 && unit.sanity > 8)
        {
            unit.berserkActive = true;
            unit.berserkActivations++;
            unit.berserkRemaining = Math.Max(3f, unit.berserkDurationSeconds);
            run.lastEvent = CampaignEventText.Source("berserkStart", null, null, GameText.Arg("hero", unit.name), GameText.Arg("seconds", unit.berserkRemaining.ToString("0")));
        }
    }

    static void TryUseEquippedConsumable(MissionRun run, CombatUnit unit)
    {
        MissionConsumableState carried = CargoItemRules.ActiveConsumable(unit);
        if (carried != null && !ShouldUseConsumable(unit, carried.type) && unit.carriedConsumables != null)
        {
            carried = unit.carriedConsumables.Find(item => item != null && !item.used && !item.broken && ShouldUseConsumable(unit, item.type));
            if (carried != null) CargoItemRules.ActivateConsumable(unit, carried);
        }
        if (carried == null || !ShouldUseConsumable(unit, carried.type)) return;
        if (carried != null && CargoItemRules.BreaksDuringHandling(run, unit, carried))
        {
            carried.broken = true;
            run.lastEvent = CampaignEventText.Source("consumableBroken", null, null, GameText.Arg("hero", unit.name), GameText.Arg("item", carried.displayName));
            CargoItemRules.SyncActiveConsumable(unit);
            return;
        }
        unit.consumableUsed = true;
        if (carried != null) carried.used = true;
        int potency = Math.Max(1, unit.consumablePotency);
        switch (unit.consumableType)
        {
            case PotionType.PoisonCoating: ApplyPoisonCoating(run, unit, potency, unit.consumableDuration); break;
            case PotionType.Healing: unit.hp = Math.Min(unit.maxHp, unit.hp + potency); break;
            case PotionType.Mana: unit.mana = Math.Min(unit.maxMana, unit.mana + potency); break;
            case PotionType.Energy: unit.energy = Math.Min(unit.maxEnergy, unit.energy + potency); break;
            case PotionType.Composure: unit.sanity = Math.Min(unit.maxSanity, unit.sanity + potency); break;
            case PotionType.FireResistance:
            case PotionType.PainResistance: unit.guardTime = Math.Max(unit.guardTime, Math.Max(4f, unit.consumableDuration)); break;
        }
        run.lastEvent = CampaignEventText.Source("consumableUsed", null, null, GameText.Arg("hero", unit.name), GameText.Arg("item", MagicFacilityRules.PotionName(unit.consumableType)));
        CargoItemRules.SyncActiveConsumable(unit);
    }

    static bool ShouldUseConsumable(CombatUnit unit, PotionType type)
    {
        if (type == PotionType.PoisonCoating) return unit.hp > 0 && !unit.nearDeath && !unit.weaponBroken && !unit.fightingUnarmed && unit.weapon != HeroWeapon.None;
        return type == PotionType.Healing ? unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 42 :
            type == PotionType.Mana ? unit.maxMana > 0 && unit.mana / unit.maxMana <= 0.28f :
            type == PotionType.Energy ? unit.maxEnergy > 0 && unit.energy / unit.maxEnergy <= 0.25f :
            type == PotionType.Composure ? unit.sanity <= 45f : unit.damageTaken > 0;
    }

    static void BasicAttack(MissionRun run, CombatUnit attacker, CombatUnit target)
    {
        if (target == null || target.hp <= 0 || attacker.attackCooldown > 0 || Distance(attacker, target) > EffectiveRange(run, attacker) ||
            !attacker.enemy && attacker.energy < 4f) return;
        if (!MissionMentalRules.BeforeStrike(run, attacker, target)) return;
        if (!attacker.enemy) attacker.energy = Math.Max(0, attacker.energy - 4f);
        Hit(run, attacker, target, attacker.attack);
        if (!attacker.enemy)
        {
            attacker.weaponPracticeActions++;
            if (attacker.berserkActive) attacker.sanity = Math.Max(0, attacker.sanity - 3f);
            WearWeapon(run, attacker);
        }
        attacker.attackCooldown = attacker.attackInterval;
    }

    static void ExecuteSkill(MissionRun run, CombatUnit caster, CombatUnit target)
    {
        float manaCost = caster.abilityResource == SkillResourceType.Mana ? Math.Max(1, caster.abilityManaCost) : 0f;
        if (caster.skillCooldown > 0 || !caster.hasAbility || caster.mana < manaCost || !caster.enemy && caster.energy < 10f) return;
        if (caster.role == HeroRole.Support)
        {
            CombatUnit patient = null;
            foreach (CombatUnit hero in run.heroes)
                if (hero.hp > 0 && hero.hp < hero.maxHp && Distance(caster, hero) <= 6 + (caster.composedAbility?.version>0?caster.composedAbility.range:0) &&
                    (patient == null || (float)hero.hp / hero.maxHp < (float)patient.hp / patient.maxHp)) patient = hero;
            if (patient == null) return;
            int healing = 15 + caster.focus;
            int before = patient.hp;
            patient.hp = Math.Min(patient.maxHp, patient.hp + healing);
            caster.healingDone += patient.hp - before;
            caster.lastTargetId = patient.id;
            caster.attackEffect = 0.3f;
            run.lastEvent = CampaignEventText.Source("aid", null, null, GameText.Arg("hero", caster.name), GameText.Arg("target", patient.name));
        }
        else if (caster.role == HeroRole.Guardian)
        {
            float guardRange=4+(caster.composedAbility?.version>0?caster.composedAbility.range:0);
            if (target == null || Distance(caster, target) > guardRange) return;
            foreach (CombatUnit hero in run.heroes) if (hero.hp > 0 && Distance(caster, hero) <= guardRange) hero.guardTime = 4+
                (caster.composedAbility != null && caster.composedAbility.version > 0 ? Math.Min(2,caster.composedAbility.defense*.25f) : 0);
            run.lastEvent = CampaignEventText.Source("guardSkill", null, null, GameText.Arg("hero", caster.name));
        }
        else
        {
            float range = caster.role == HeroRole.Ranger || caster.role == HeroRole.Arcanist ? 7 : 2.8f;
            if (caster.composedAbility != null && caster.composedAbility.version > 0) range += caster.composedAbility.range;
            if (target == null || target.hp <= 0 || Distance(caster, target) > range) return;
            int damage = caster.attack * 2 + caster.focus / 2;
            if (caster.role == HeroRole.Arcanist || caster.role == HeroRole.Vanguard)
            {
                foreach (CombatUnit enemy in run.enemies)
                    if (enemy.hp > 0 && Distance(target, enemy) <= 2.7f) Hit(run, caster, enemy, damage);
            }
            else Hit(run, caster, target, damage);
            run.lastEvent = CampaignEventText.Source("skillUsed", null, null, GameText.Arg("hero", caster.name), GameText.Arg("skill", (string.IsNullOrWhiteSpace(caster.abilityName) ? SkillName(caster.role) : caster.abilityName)));
        }
        caster.skillCooldown = Math.Max(2f, caster.abilityCooldownSeconds > 0 ? caster.abilityCooldownSeconds :
            run.order == SquadOrder.UseSkills ? 6 : 8);
        caster.mana = Math.Max(0, caster.mana - manaCost);
        if (!caster.enemy) caster.energy = Math.Max(0, caster.energy - 10f);
        GameEventBus.Publish(new SkillCast(run.floor, caster.id, caster.abilityName));
    }

    static void Hit(MissionRun run, CombatUnit attacker, CombatUnit victim, int power)
    {
        if (victim.hp <= 0) return;
        if (MortalityRules.Enabled(run) && (attacker.dead || attacker.nearDeath ||
            !MissionMentalRules.BeforeStrike(run, attacker, victim))) return;
        if (TowerChallengeRules.IsImmune(run, victim.id, TowerChallengeRules.DamageMask(run, attacker)))
        {
            TowerChallengeRules.Damage(run, attacker, victim, 1); // Count the blocked hit, without vital-point damage.
            attacker.lastTargetId = victim.id; attacker.attackEffect = .18f;
            GameEventBus.Publish(new HeroHit(run.floor, attacker.id, victim.id, 0));
            return;
        }
        if (attacker.specialEffectId == "flame" || attacker.specialEffectId == "frost" || attacker.specialEffectId == "lightning")
            power += Math.Max(1, attacker.specialEffectPower);
        power = ModifiedPower(run, attacker, power);
        if (run.featRulesVersion > 0) power = FeatRules.OutgoingPower(attacker, victim, power);
        int defense = (int)Math.Round(victim.defense * MissionMentalRules.WorseningFactor(run, victim)) + BattlefieldRules.DefenseBonus(run.battlefield);
        if (attacker.elevation > victim.elevation + 0.55f) power = power * 115 / 100;
        else if (victim.elevation > attacker.elevation + 0.55f) power = power * 88 / 100;
        // A damaged/old checkpoint could temporarily restore defense before the
        // derived attack values, reducing every hit to one until a reload. Keep a
        // proportional floor so both sides always deal meaningful damage while
        // armor and guarding continue to matter.
        int minimumDamage = Math.Max(2, power / 6);
        int damage = Math.Max(minimumDamage, power - defense * 3 / 5);
        ResolveVitalPoint(run, attacker, victim, ref damage);
        if (victim.guardTime > 0) damage = Math.Max(1, damage / 2);
        if (run.featRulesVersion > 0) damage = FeatRules.IncomingDamage(victim, attacker, damage);
        damage = TowerChallengeRules.Damage(run, attacker, victim, damage);
        if (damage == 0)
        {
            attacker.lastTargetId = victim.id; attacker.attackEffect = .18f;
            GameEventBus.Publish(new HeroHit(run.floor, attacker.id, victim.id, 0));
            return;
        }
        int before = victim.hp;
        victim.hp = Math.Max(0, victim.hp - damage);
        GameEventBus.Publish(new HeroHit(run.floor, attacker.id, victim.id, before - victim.hp));
        if (!victim.enemy) GameEventBus.Publish(new HeroDamaged(run.floor, victim.id, before - victim.hp, victim.hp));
        if (victim.vitalStrike) GameEventBus.Publish(new CriticalHit(run.floor, attacker.id, victim.id, before - victim.hp));
        if (run.featRulesVersion > 0 && victim.vitalStrike && attacker.feat != null && victim.enemy) attacker.feat.criticalHits++;
        attacker.damageDealt += damage;
        victim.damageTaken += damage;
        ApplyEncounterPoison(run, attacker, victim, before - victim.hp);
        if (!victim.enemy)
        {
            float sanityLoss = Math.Max(1f, damage * 8f / Math.Max(1, victim.maxHp));
            if (victim.hasComposure) sanityLoss *= 0.52f;
            if (victim.hasColdBlood) sanityLoss *= 0.72f;
            victim.sanity = Math.Max(victim.hasMentalAnchor && victim.hp > 0 ? 12f : 0f, victim.sanity - sanityLoss);
            if (MortalityRules.Enabled(run))
            {
                if (damage >= victim.maxHp / 3) victim.crisisMoments++;
                MissionMentalRules.UpdateState(run, victim);
            }
        }
        victim.injuryHitCount++;
        MissionConsumableState shattered = CargoItemRules.TryBreakFromImpact(run, victim, damage);
        if (shattered != null) run.lastEvent = CampaignEventText.Source("cargoBroken", null, null, GameText.Arg("hero", victim.name), GameText.Arg("item", shattered.displayName));
        victim.flash = 0.16f;
        attacker.attackEffect = 0.18f;
        attacker.lastTargetId = victim.id;
        if (attacker.specialEffectId == "vampiric" && !attacker.enemy)
            attacker.hp = Math.Min(attacker.maxHp, attacker.hp + Math.Max(1, damage / 5));
        if (attacker.specialEffectId == "lightning" && !attacker.enemy)
        {
            CombatUnit chained = null;
            foreach (CombatUnit candidate in run.enemies)
                if (candidate != null && candidate != victim && candidate.hp > 0 && Distance(candidate, victim) <= 3.2f)
                { chained = candidate; break; }
            if (chained != null)
            {
                int chainDamage = Math.Max(2, attacker.specialEffectPower);
                chainDamage = TowerChallengeRules.Damage(run, attacker, chained, chainDamage);
                chained.hp = Math.Max(0, chained.hp - chainDamage);
                attacker.damageDealt += chainDamage;
                if (chained.hp == 0)
                {
                    attacker.kills++;
                    if (run.featRulesVersion > 0) FeatRules.RecordDefeat(attacker, chained);
                }
            }
        }
        if (victim.hp > 0)
        {
            TryApplyCombatInjury(run, victim, damage);
            TryApplyBleeding(run, victim, damage);
        }
        if (victim.hp == 0)
        {
            attacker.kills++;
            if (victim.enemy)
            {
                if (run.featRulesVersion > 0) FeatRules.RecordDefeat(attacker, victim);
                DropMount(run, victim);
                run.lastEvent = CampaignEventText.Source("unitDefeated", null, null, GameText.Arg("hero", victim.name));
                if (DailyDungeonRules.IsGathering(run) && !attacker.enemy)
                {
                    attacker.huntingActions++;
                    run.meatCollected += 1;
                    if (attacker.feat != null && attacker.feat.trainedHunter && attacker.huntingActions % 2 == 0)
                        run.meatCollected++;
                }
            }
            else
            {
                if (MortalityRules.Enabled(run)) victim.fatalCause = attacker.enemy ? HeroDeathCause.FatalWound : HeroDeathCause.FriendlyFire;
                EnterNearDeath(run, victim, Math.Max(0, damage - before));
            }
        }
    }

    static void ResolveVitalPoint(MissionRun run, CombatUnit attacker, CombatUnit victim, ref int damage)
    {
        int seed = unchecked(run.seed ^ attacker.visualSeed * 31 ^ victim.visualSeed * 131 ^ victim.injuryHitCount * 8191);
        var random = new DeterministicRandom(seed);
        int region = random.Range(0, 100);
        victim.lastVitalPoint = region < 9 ? VitalPoint.Head : region < 54 ? VitalPoint.Torso : region < 66 ? VitalPoint.LeftArm :
            region < 78 ? VitalPoint.RightArm : region < 89 ? VitalPoint.LeftLeg : VitalPoint.RightLeg;
        int criticalChance = Math.Min(26, 5 + Math.Max(0, attacker.level - victim.level) + attacker.tacticsLevel * 2);
        victim.vitalStrike = damage >= Math.Max(4, victim.maxHp / 18) && random.Range(0, 100) < criticalChance;
        if (victim.vitalStrike)
        {
            damage = damage * (victim.lastVitalPoint == VitalPoint.Head ? 160 :
                victim.lastVitalPoint == VitalPoint.Torso ? 140 : 122) / 100;
            victim.vitalDamage += damage;
        }
    }

    public static float Distance(CombatUnit a, CombatUnit b)
    { float x = a.x - b.x, z = a.z - b.z; return (float)Math.Sqrt(x * x + z * z); }

    static CombatUnit Nearest(CombatUnit origin, List<CombatUnit> candidates)
    {
        CombatUnit result = null;
        float closest = float.MaxValue;
        foreach (CombatUnit unit in candidates)
        {
            if (unit.hp <= 0) continue;
            float distance = Distance(origin, unit);
            if (distance < closest) { closest = distance; result = unit; }
        }
        return result;
    }

}
