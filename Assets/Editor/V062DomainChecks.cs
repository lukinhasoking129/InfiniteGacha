using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V062DomainChecks
{
    static int checks;
    static void Check(bool condition, string message) { checks++; if (!condition) throw new InvalidOperationException(message); }
    static HeroInstance Hero(string id) => new HeroInstance
    {
        instanceId = id, displayName = id, profession = "Guarda", isAlive = true,
        skillGenerationVersion = HeroSkillRules.CurrentVersion, starGrade = 7,
        strength = 60, intelligence = 60, willpower = 60, visualSeed = 765,
        weapon = HeroWeapon.Sword, offHandWeapon = HeroWeapon.Shield,
        maxHealth = 100, currentHealth = 100
    };
    static GameSaveData Save(HeroInstance hero) => new GameSaveData
    { featRulesVersion = 1, mortalityRulesVersion = 1, worldSeed = 97,
        gems = 3000, gold = 7500, randomState = 12345,
        heroes = new List<HeroInstance> { hero } };

    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation flag required");
            checks = 0; V062ContentBuildGate.Validate(); CatalogAndEffects(); MissionHandoff(); Awakenings(); Books(); Migration(); Determinism();
            Directory.CreateDirectory("Docs/0.62.0");
            File.WriteAllText("Docs/0.62.0/domain-checks.txt", "PASS " + checks +
                "\n30 feats: count/unlock/equip/effect; mission handoff; 15 awakenings: trigger/effect; books; migration; deterministic title replay/RNG.\n");
            Debug.Log("V062_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void MissionHandoff()
    {
        var hero = Hero("mission-handoff"); var save = Save(hero);
        var unit = new CombatUnit { id = hero.instanceId, hp = 80, maxHp = 100,
            feat = new CombatFeatSnapshot { enteredNearDeath = true } };
        var enemy = new CombatUnit { enemy = true, enemyArchetype = WorldEnemyArchetype.Goblins };
        for (int i = 0; i < 5; i++) FeatRules.RecordDefeat(unit, enemy);
        var run = new MissionRun { featRulesVersion = 1, floor = 3,
            objectiveType = MissionObjectiveType.Defense, seed = 120 };
        FeatRules.SettleHero(save, hero, unit, run, true);
        Check(FeatRules.Unlocked(save, hero, "goblin_hunter"), "Combat defeat did not reach hero feat");
        Check(FeatRules.Unlocked(save, hero, "near_death"), "Near-death flag did not reach hero feat");
        Check(FeatRules.Progress(save, hero, FeatRules.Find("defense_veteran"))?.count == 1,
            "Mission objective did not reach hero feat");
    }

    static void CatalogAndEffects()
    {
        Check(FeatRules.All.Count >= 30, "Missing feats");
        foreach (FeatDefinition feat in FeatRules.All)
        {
            var hero = Hero("feat-" + feat.id); var save = Save(hero);
            int oldRng = save.randomState;
            FeatRules.Record(save, hero, feat.eventKey, feat.target - 1, 9);
            Check(feat.target == 1 || !FeatRules.Unlocked(save, hero, feat.id), feat.id + " unlocked early");
            FeatRules.Record(save, hero, feat.eventKey, 1, 10);
            FeatProgress progress = FeatRules.Progress(save, hero, feat);
            Check(progress != null && progress.count >= feat.target && progress.unlocked, feat.id + " counter/unlock");
            Check(FeatRules.EquipTitle(save, hero, feat.id, out _), feat.id + " equip");
            var unit = new CombatUnit { attack = 10, defense = 10, focus = 10, speed = 2, morale = 50,
                energy = 50, maxEnergy = 50 };
            FeatRules.PrepareUnit(save, hero, unit);
            var target = new CombatUnit { enemy = true, race = HeroRace.Draconid };
            if (Enum.TryParse(feat.category, out WorldEnemyArchetype category)) target.enemyArchetype = category;
            switch (feat.effect)
            {
                case "attackCategory": Check(FeatRules.OutgoingPower(unit, target, 100) > 100, feat.id + " damage"); break;
                case "attack": Check(unit.attack > 10, feat.id + " attack"); break;
                case "defense": Check(unit.defense > 10, feat.id + " defense"); break;
                case "focus": Check(unit.focus > 10, feat.id + " focus"); break;
                case "speed": Check(unit.speed > 2, feat.id + " speed"); break;
                case "morale": Check(unit.morale > 50, feat.id + " morale"); break;
                case "maxEnergy": Check(unit.maxEnergy > 50, feat.id + " energy"); break;
                case "social":
                    int approval = hero.masterApproval;
                    FeatRules.SettleHero(save, hero, unit, new MissionRun { featRulesVersion = 1 }, false);
                    Check(hero.masterApproval > approval, feat.id + " social"); break;
                default: throw new InvalidOperationException("Untested title effect " + feat.effect);
            }
            Check(save.randomState == oldRng, feat.id + " consumed campaign RNG");
            Check(FeatRules.EquipTitle(save, hero, feat.id, out _) && hero.equippedTitleIds.Count == 0, feat.id + " unequip");
        }
        var limitHero = Hero("slots"); limitHero.starGrade = 1; var limitSave = Save(limitHero);
        FeatRules.Record(limitSave, limitHero, "kill:Goblins", 5, 1);
        FeatRules.Record(limitSave, limitHero, "kill:Bandits", 5, 1);
        Check(FeatRules.EquipTitle(limitSave, limitHero, "goblin_hunter", out _), "First title slot");
        Check(!FeatRules.EquipTitle(limitSave, limitHero, "bandit_hunter", out _), "One-star title cap");
        int[] expectedSlots = { 1, 1, 2, 2, 3, 3, 4 };
        for (int grade = 1; grade <= expectedSlots.Length; grade++)
        {
            limitHero.starGrade = grade;
            Check(FeatRules.TitleSlots(limitHero) == expectedSlots[grade - 1], "Title slots at star " + grade);
        }
        var accountHero = Hero("account"); var accountSave = Save(accountHero);
        var accountRun = new MissionRun { featRulesVersion = 1, seed = 44, towerMode = false };
        FeatRules.SettleAccount(accountSave, accountRun, true, false, accountHero);
        Check(accountSave.accountFeats.Count == 0, "Daily/non-Tower victory counted as Tower feat");
        accountRun.towerMode = true;
        FeatRules.SettleAccount(accountSave, accountRun, true, true, accountHero);
        Check(FeatRules.Unlocked(accountSave, accountHero, "first_clear") &&
            FeatRules.Progress(accountSave, accountHero, FeatRules.Find("five_clears"))?.count == 1,
            "Tower victory did not advance account feats");
    }

    static void Awakenings()
    {
        Check(FeatRules.Awakenings.Count >= 15, "Missing awakenings");
        foreach (AwakeningDefinition skill in FeatRules.Awakenings)
        {
            var hero = Hero("skill-" + skill.id); var save = Save(hero);
            hero.weapon = skill.weaponFamily == "Bow" ? HeroWeapon.Bow : HeroWeapon.Sword;
            string eventKey = skill.trigger == "feat:dragon_slayer" ? "kill:Draconid" :
                skill.trigger == "feat:first_clear" ? "account:firstClear" : skill.trigger;
            int oldRng = save.randomState;
            for (int i = 0; i < 600 && !HeroSkillRules.HasLearnedAbility(hero, skill.name); i++)
                FeatRules.Record(save, hero, eventKey, 1, 200 + i);
            HeroSkillInstance acquired = hero.abilities.Find(item => item != null && item.displayName == skill.name);
            Check(acquired != null && acquired.skillId == skill.id, skill.id + " failed to awaken");
            Check(acquired.description == skill.description && acquired.level >= 1, skill.id + " description/level");
            Check(!string.IsNullOrWhiteSpace(acquired.developmentTendency) &&
                !acquired.developmentTendency.Contains(":"), skill.id + " exposes raw trigger in hero description");
            Check(save.randomState == oldRng, skill.id + " consumed campaign RNG");
            var unit = new CombatUnit { attack = 10, defense = 10, focus = 10, speed = 2, morale = 50,
                energy = 50, maxEnergy = 50 };
            FeatRules.PrepareUnit(save, hero, unit);
            var target = new CombatUnit { enemy = true, race = HeroRace.Draconid };
            int effect = skill.effect == "attackCategory" ? FeatRules.OutgoingPower(unit, target, 100) :
                skill.effect == "attack" ? unit.attack : skill.effect == "defense" ? unit.defense :
                skill.effect == "focus" ? unit.focus : skill.effect == "speed" ? (int)(unit.speed * 100) : unit.morale;
            Check(effect > (skill.effect == "attackCategory" || skill.effect == "speed" ? 100 : skill.effect == "morale" ? 50 : 10),
                skill.id + " mechanical effect");
        }
    }

    static void Books()
    {
        var hero = Hero("reader"); var save = Save(hero);
        foreach (string id in new[] { "riding_1", "composure_1", "pain_resistance_1", "hunting_1", "gathering_1" })
        {
            CombatShopBook book = null;
            foreach (CombatShopBook entry in CombatShopRules.All) if (entry.id == id) book = entry;
            Check(book != null, id + " absent from shop");
            int before = save.gems;
            Check(CombatShopRules.Buy(save, hero, book, out _), id + " purchase");
            Check(save.gems == before - book.gemCost && HeroSkillRules.HasLearnedAbility(hero, book.skillName), id + " charge/skill");
            Check(!CombatShopRules.Buy(save, hero, book, out _), id + " duplicate purchase");
        }
        var unit = new CombatUnit(); FeatRules.PrepareUnit(save, hero, unit);
        Check(unit.feat.trainedHunter && unit.feat.trainedGatherer, "Field books lack combat snapshot");
        Check(hero.abilities.Exists(skill => skill.displayName == "Compostura") &&
            hero.abilities.Exists(skill => skill.displayName == "Resistência à Dor"), "Mental books absent");
    }

    static void Migration()
    {
        var hero = Hero("old"); var old = Save(hero); old.featRulesVersion = 0; old.saveVersion = 45;
        old.gems = 721; old.gold = 834; old.randomState = 12; old.highestTowerFloor = 19;
        old.missionInProgress = true;
        old.activeMission = new MissionRun { featRulesVersion = 0, seed = 42, isTutorial = true,
            heroes = new List<CombatUnit> { new CombatUnit { id = hero.instanceId, hp = 100, maxHp = 100 } } };
        string json = JsonUtility.ToJson(old);
        var migrated = JsonUtility.FromJson<GameSaveData>(json); migrated.Upgrade();
        Check(migrated.saveVersion == 46 && migrated.featRulesVersion == 1, "v45 feat migration");
        Check(migrated.gems == 721 && migrated.gold == 834 && migrated.randomState == 12 &&
            migrated.heroes.Count == 1 && migrated.highestTowerFloor == 19, "Migration lost progress");
        Check(migrated.activeMission.featRulesVersion == 0, "In-flight legacy mission changed");
        string once = JsonUtility.ToJson(migrated); migrated.Upgrade();
        Check(once == JsonUtility.ToJson(migrated), "Migration not idempotent");
    }

    static void Determinism()
    {
        var a = Hero("same"); var b = Hero("same"); var first = Save(a); var second = Save(b);
        for (int i = 0; i < 50; i++)
        { FeatRules.Record(first, a, "situation:nearDeath", 1, i); FeatRules.Record(second, b, "situation:nearDeath", 1, i); }
        Check(JsonUtility.ToJson(a) == JsonUtility.ToJson(b) &&
            JsonUtility.ToJson(first.accountFeats) == JsonUtility.ToJson(second.accountFeats), "Seed replay diverged");
        var campaignA = V061DomainChecks.Fixture(6); var campaignB = V061DomainChecks.Fixture(6);
        campaignA.featRulesVersion = campaignB.featRulesVersion = 1;
        FeatRules.Record(campaignA, campaignA.heroes[0], "kill:Goblins", 5, 27);
        FeatRules.Record(campaignB, campaignB.heroes[0], "kill:Goblins", 5, 27);
        Check(FeatRules.EquipTitle(campaignA, campaignA.heroes[0], "goblin_hunter", out _) &&
            FeatRules.EquipTitle(campaignB, campaignB.heroes[0], "goblin_hunter", out _), "Title setup for replay");
        int randomA = campaignA.randomState, randomB = campaignB.randomState;
        var runA = MissionSimulation.Create(new[] { campaignA.heroes[0] }, 919, 2, campaignA);
        var runB = MissionSimulation.Create(new[] { campaignB.heroes[0] }, 919, 2, campaignB);
        Check(runA.heroes[0].feat.modifiers.Count == 1 && runB.heroes[0].feat.modifiers.Count == 1,
            "Equipped title did not enter mission snapshot");
        runA.briefingAcknowledged = runB.briefingAcknowledged = true;
        for (int i = 0; i < 120; i++)
        {
            MissionSimulation.Step(runA, .1f, 0, 0, false, false, true);
            MissionSimulation.Step(runB, .1f, 0, 0, false, false, true);
        }
        Check(MissionReplayRules.Checksum(runA) == MissionReplayRules.Checksum(runB) &&
            campaignA.randomState == randomA && campaignB.randomState == randomB,
            "Equipped-title mission diverged or consumed campaign RNG");
    }
}
