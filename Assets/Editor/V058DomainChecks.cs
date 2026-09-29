using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static partial class V058DomainChecks
{
    static int checks;
    static readonly List<string> results = new List<string>();
    static void Check(bool value, string label) { checks++; if (!value) throw new InvalidOperationException(label); }
    public static GameSaveData Fixture(int seed = 58001)
    {
        var save = V057DomainChecks.Fixture(15);
        save.worldSeed = seed; save.highestTowerFloor = 19; save.selectedTowerFloor = 20;
        save.towerChallenges = new TowerChallengeSave { rulesVersion = 1 }; save.specialMissionSecondaryPartyIndex = 1; save.specialMissionThirdPartyIndex = 2;
        foreach (var building in save.nexusBuildings) if (building.type == NexusBuildingType.NexusCore) building.level = 2;
        foreach (var preset in save.partyPresets) preset.heroIds.Clear();
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        for (int i = 0; i < 15; i++)
        {
            var hero = save.heroes[i]; hero.displayName = "Vigília " + (i + 1); hero.starGrade = 3; hero.level = 20;
            hero.strength = hero.attack = 58; hero.resistance = hero.defense = 52;
            hero.intelligence = 28; hero.agility = 40; hero.maxHealth = hero.currentHealth = 400;
            hero.morale = 90; hero.fatigue = hero.trauma = hero.stress = 0; hero.masterApproval = hero.summoningAcceptance = hero.leaderTrust = 95;
            hero.missionsCompleted = 19; hero.weapon = HeroWeapon.LongSword;
            save.partyPresets[i / 5].heroIds.Add(hero.instanceId);
            if (i % 5 == 4)
            {
                hero.role = HeroRole.Support;
                hero.abilities = new List<HeroSkillInstance> { new HeroSkillInstance { displayName = "Socorro", description = "Recupera um aliado próximo.",
                    activeCombat = true, resourceType = SkillResourceType.Cooldown, level = 2, cooldownSeconds = 5 } };
            }
        }
        return save;
    }
    public static MissionRun Begin(GameSaveData save)
    {
        if (!CampaignRules.StartMission(save, out string message)) throw new InvalidOperationException(message);
        var run = save.activeMission; run.briefingAcknowledged = true; MissionReplayRules.Begin(save, run); return run;
    }
    public static int Bot(GameSaveData save, Action<int> onTick = null)
    {
        MissionRun run = save.activeMission; int ticks = 0;
        while (run.phase == MissionPhase.Active && ticks < 6200)
        {
            for (int team = 1; team <= 2; team++)
                if (TowerChallengeRules.CanDeploy(run, team))
                { TowerChallengeRules.Deploy(run, team); MissionReplayRules.RecordDeploy(save, run, team); }
            if (TowerChallengeRules.BlessingAvailable(run))
                foreach (int node in run.encounter.blessingPattern)
                { MissionReplayRules.RecordBlessingNode(save, run, node); TowerChallengeRules.TraceNode(run, node); }
            MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true);
            MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
            onTick?.Invoke(ticks); ticks++;
        }
        return ticks;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            TowerChallengeContent.Validate(TowerChallengeContent.Data);
            Generation(); Battle(); Immunity(); Regeneration(); Migration(); MissionDetails(); PoisonCrafting(); RequestAndRewardChecks();
            Directory.CreateDirectory("Docs/0.58.0");
            File.WriteAllText("Docs/0.58.0/domain-checks.txt", "PASS " + checks + "\n" + string.Join("\n", results));
            Debug.Log("V058_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Generation()
    {
        var identities = new HashSet<string>();
        var forms = new HashSet<string>(); var skills = new HashSet<string>(); var weaknesses = new HashSet<string>();
        for (int seed = 100; seed < 150; seed++)
        {
            var a = TowerChallengeRules.GenerateBoss(seed); var b = TowerChallengeRules.GenerateBoss(seed);
            Check(JsonUtility.ToJson(a) == JsonUtility.ToJson(b), "Same seed boss mismatch"); identities.Add(JsonUtility.ToJson(a));
            forms.Add(a.formId); skills.Add(a.skillId); weaknesses.Add(a.weaknessId);
        }
        Check(identities.Count == 50, "Bosses repeated across saves");
        Check(forms.Count >= 3 && skills.Count >= 3 && weaknesses.Count >= 3, "Seed changes only the identity field, not guardian properties");
        Check(TowerChallengeRules.AccountGrade(19) != TowerChallengeRules.AccountGrade(20), "Account grade threshold missing");
        var fresh = Fixture();
        var reloaded = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(fresh)); reloaded.Upgrade();
        Check(JsonUtility.ToJson(TowerChallengeRules.Boss(reloaded)) == JsonUtility.ToJson(TowerChallengeRules.GenerateBoss(fresh.worldSeed)),
            "Undiscovered boss became a zero-HP inline class on reload");
    }
    static void Battle()
    {
        foreach (int seed in new[] { 58001, 58002, 58003 })
        {
            var save = Fixture(seed); var run = Begin(save);
            Check(run.heroes.Count == 15 && run.encounter.teams.Count == 3, "Missing three squads");
            Check(!TowerChallengeRules.Deploy(run, 1) && !TowerChallengeRules.Deploy(run, 2), "Early deploy accepted");
            float reserve = run.heroes[7].energy; int reserveHealth = run.heroes[7].hp;
            for (int tick = 0; tick < 20; tick++)
            { MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true); MissionSimulation.Step(run, .05f, 0, 0, false, false, true); }
            Check(run.heroes[7].energy == reserve && run.heroes[7].hp == reserveHealth, "Reserve lost energy/health");
            int ticks = Bot(save, tick =>
            {
                if (tick != 300) return;
                var loaded = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); loaded.Upgrade();
                Check(MissionReplayRules.Checksum(loaded.activeMission) == MissionReplayRules.Checksum(run), "Mid-battle checkpoint changed");
            });
            Debug.Log("V058_BOT seed=" + seed + " outcome=" + run.phase + " time=" + run.elapsed + " bossHP=" + run.enemies[0].hp + " teams=" + run.heroes.FindAll(h => h.hp > 0).Count);
            Check(run.phase == MissionPhase.Victory, "Floor20 bot failed seed " + seed);
            Check(run.encounter.phase == 3 && run.encounter.spawnSequence > 0 && run.encounter.blessingsUsed > 0, "Missing phases/minions/blessing");
            var replay = MissionReplayRules.Complete(save, run);
            var playback = MissionReplayRules.CreatePlayback(replay, out var cursor, out _);
            int guard = 0; while (MissionReplayRules.StepPlayback(playback, cursor) && guard++ < 6500) { }
            Check(cursor.finished && cursor.checksumMatches && MissionReplayRules.Checksum(run) == MissionReplayRules.Checksum(playback), "Floor20 replay mismatch");
            results.Add("seed=" + seed + ", ticks=" + ticks + ", seconds=" + run.elapsed + ", living=" + run.heroes.FindAll(h => h.hp > 0).Count + ", checksum=" + replay.finalChecksum);
            Check(CampaignRules.SettleMission(save, out _), "Floor20 settlement failed");
            Check(save.highestTowerFloor == 20 && save.towerChallenges.regenerationStones == 2, "Milestone/stone reward missing");
        }
        var failed = Fixture(); var failure = Begin(failed);
        for (int i = 0; i < 5; i++) failure.heroes[i].hp = 0;
        MissionSimulation.Step(failure, .05f, 0, 0, false, false, true);
        Check(failure.phase == MissionPhase.Defeat && failure.heroes.TrueForAll(h => h.dead), "Failure spared reserves");
        CampaignRules.SettleMission(failed, out _);
        Check(failed.heroes.TrueForAll(h => !h.isAlive), "Special failure resurrected roster");
    }
    static void Immunity()
    {
        var save = Fixture(); var run = Begin(save); var hero = run.heroes[0]; var boss = run.enemies[0];
        Check(TowerChallengeRules.Damage(run, hero, boss, 100) == 0, "Boss immunity bypass");
        int vital = boss.vitalDamage, hits = boss.injuryHitCount, hp = boss.hp;
        Private("Hit", run, hero, boss, 5000);
        Check(boss.hp == hp && boss.vitalDamage == vital && boss.injuryHitCount == hits, "Immune boss received vital-point/injury damage");
        TowerChallengeRules.Point(run, "immunity").captured = true;
        Check(TowerChallengeRules.Damage(run, hero, boss, 100) >= 100, "Objective did not remove immunity");
        TowerChallengeRules.Point(run, "immunity").captured = false;
        Check(TowerChallengeRules.Damage(run, hero, boss, 100) == 0, "Recapture did not restore immunity");
        TowerChallengeRules.Point(run, "immunity").captured = true; TowerChallengeRules.Point(run, "divine").captured = true;
        int plain = TowerChallengeRules.Damage(run, hero, boss, 100);
        int bad = (run.encounter.blessingPattern[0] + 1) % 9;
        Check(!TowerChallengeRules.TraceNode(run, bad) && run.encounter.patternIndex == 0, "Wrong pattern granted buff");
        foreach (int node in run.encounter.blessingPattern) Check(TowerChallengeRules.TraceNode(run, node), "Correct pattern rejected");
        Check(run.encounter.blessingRemaining == 18 && TowerChallengeRules.Damage(run, hero, boss, 100) > plain, "Blessing descriptive only");
        for (int tick = 0; tick < 362; tick++) MissionSimulation.Step(run, .05f, 0, 0, false, false, false);
        Check(run.encounter.blessingRemaining == 0, "Blessing never expired");
        Check(!TowerChallengeRules.BlessingAvailable(run), "Blessing cooldown starts from global origin");
    }
    static void Regeneration()
    {
        var save = Fixture(); save.highestTowerFloor = 20;
        Check(!CampaignRules.StartMission(save, out _), "Boss replay allowed without stone");
        save.towerChallenges.regenerationStones = 2;
        var run = Begin(save); Check(save.towerChallenges.regenerationStones == 1 && run.replayingFloor, "Stone consumption not atomic");
        var fresh = TowerChallengeRules.Boss(save); Check(JsonUtility.ToJson(fresh) == JsonUtility.ToJson(run.encounter.boss), "Replayed boss rerolled");
        var clone = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        Check(clone.towerChallenges.regenerationStones == 1, "Stone duplicated on save/load");
        var common = Fixture(); common.highestTowerFloor = 20; common.selectedTowerFloor = 2;
        Check(CampaignRules.StartMission(common, out _), "Nonboss replay requires a stone");
    }
    static void Migration()
    {
        var save = Fixture(); var run = Begin(save);
        save.saveVersion = 42; save.gems = 123; save.gold = 456;
        var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); copy.Upgrade();
        Check(copy.saveVersion == GameSaveData.LatestVersion && copy.gems == 123 && copy.gold == 456 && copy.heroes.Count == 15, "Migration lost resources/roster");
        if (MissionReplayRules.Checksum(copy.activeMission) != MissionReplayRules.Checksum(run))
        {
            System.IO.File.WriteAllText("Logs/v058-load-before.json", JsonUtility.ToJson(run, true));
            System.IO.File.WriteAllText("Logs/v058-load-after.json", JsonUtility.ToJson(copy.activeMission, true));
        }
        Check(MissionReplayRules.Checksum(copy.activeMission) == MissionReplayRules.Checksum(run), "Active encounter changed during migration");
        copy.towerChallenges = null; copy.activeMission.encounter = null; copy.saveVersion = 42;
        int legacyHash = MissionReplayRules.Checksum(copy.activeMission); copy.Upgrade();
        Check(copy.activeMission.encounter == null && legacyHash == MissionReplayRules.Checksum(copy.activeMission), "Legacy active mission retrofitted");
    }
    static object Private(string method, params object[] arguments) => typeof(MissionSimulation).GetMethod(method, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, arguments);
    static void MissionDetails()
    {
        var save = Fixture(); var party = save.heroes.GetRange(0, 5);
        var run = MissionSimulation.Create(party, 582345, 8, save);
        run.encounter = new TowerEncounterState { version = 1 }; run.objectiveType = MissionObjectiveType.Escort;
        MissionSimulation.InitializeEncounterEffects(run);
        Check(run.encounter.hiddenTarget && !run.encounter.targetFound && run.objectiveType == MissionObjectiveType.Reconnaissance, "Hidden target leaked");
        var npc = run.encounter.protectedNpc; run.heroes[0].x = npc.x; run.heroes[0].z = npc.z;
        Private("StepHiddenTarget", run, .05f);
        Check(run.encounter.targetJoined && run.heroes.Exists(h => h.id == npc.id) && run.objectiveType == MissionObjectiveType.ProtectStructure, "NPC not in party/HUD");
        var clone = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run));
        Check((clone.encounter.protectedNpc == null || string.IsNullOrEmpty(clone.encounter.protectedNpc.id)) &&
            clone.heroes.Find(h => h.id == npc.id) != null && MissionReplayRules.Checksum(clone) == MissionReplayRules.Checksum(run), "Joined NPC aliases a second checkpoint object");
        var enemy = run.enemies[0]; enemy.tacticsLevel = 3;
        Check(ReferenceEquals(Private("ChooseEnemyTarget", run, enemy), npc), "Enemy does not bypass heroes");
        enemy.specialEffectId = "poison"; enemy.specialEffectPower = 3;
        Private("ApplyEncounterPoison", run, enemy, run.heroes[0], 10);
        int hp = run.heroes[0].hp; Private("StepEncounterPoison", run, 1f);
        Check(run.heroes[0].hp == hp - 3, "Poison weapon has no DOT");
        run.objectiveElapsed = 14.99f; run.objectiveProgress = 14.99f;
        foreach (var opponent in run.enemies) opponent.hp = 0;
        MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
        Check(run.objectiveType == MissionObjectiveType.Escape, "Protected target never transitions to extraction");
        npc.x = run.extractionX; npc.z = run.extractionZ; Private("StepHiddenTarget", run, .05f);
        Check(!run.encounter.hiddenTarget, "NPC extraction never concludes");
        var high = MissionSimulation.Create(party, 58330, 30, save);
        high.enemyArchetype = WorldEnemyArchetype.Orcs; high.currentRoomType = TowerRoomType.Boss; high.wave = high.totalWaves = 1; high.isSpecialMission = true;
        Private("SpawnWave", high);
        Check(high.enemies.Exists(e => e.enemyCommander && e.level >= 30 && e.tacticsLevel > 0), "High-floor leader missing");
        Check(high.enemies.Exists(e => e.mounted && e.trainedRider && !string.IsNullOrEmpty(e.mountType)), "High-floor mounts missing");
        int baseline = high.enemies[0].maxHp; high.floor = 5; Private("SpawnWave", high);
        Check(high.enemies[0].maxHp != baseline && high.encounter != null, "Versioned opposition not generated");
        foreach (var difficulty in new[] { WorldDifficulty.Hostile, WorldDifficulty.Calamity })
        { save.worldIdentity = null; save.worldDifficulty = difficulty; Check(TowerRules.IsSpecialMissionFloor(save, 15), "Hard world cadence missing"); }
        Check(TowerRules.IsSpecialMissionFloor(save, 5), "Floor5 barrier not special");
    }
    static void PoisonCrafting()
    {
        var save = Fixture(); save.gold = 10000;
        var request = new PotionCraftingRequest { type = PotionType.PoisonCoating,
            primaryMaterial = RankedMaterialKind.ArcaneFiber, catalyst = RankedMaterialKind.Wood };
        Check(!MagicFacilityRules.CanBegin(save, request, out _, out _), "Poison crafted without alchemy facility");
        save.nexusBuildings.Add(new NexusBuildingState { instanceId = "poison-lab", type = NexusBuildingType.AlchemyLaboratory, level = 1 });
        RankedMaterialRules.Add(save, RankedMaterialKind.ArcaneFiber, EquipmentRank.F, 8, "fixture");
        RankedMaterialRules.Add(save, RankedMaterialKind.Wood, EquipmentRank.F, 8, "fixture");
        Check(MagicFacilityRules.TryBeginManual(save, request, out var session, out _), "Poison formula unavailable");
        MagicFacilityRules.CompleteManual(save, session, session.targetSteps, true, false);
        var dose = save.potions.Find(p => p.type == PotionType.PoisonCoating);
        Check(dose != null && dose.potency > 0, "Alchemy didn't produce poison");
        dose.fragilityPercent = 0; // Handling RNG is covered by the cargo suite, not this coating assertion.
        var hero = save.heroes[0]; Check(MagicFacilityRules.Equip(save, hero, dose.instanceId, out _), "Poison cannot equip before entry");
        var run = MissionSimulation.Create(save.heroes.GetRange(0, 5), 58506, 6, save); var unit = run.heroes[0];
        unit.specialEffectId = "flame"; unit.specialEffectPower = 3;
        Private("TryUseEquippedConsumable", run, unit);
        var coating = run.encounter.poisons.Find(p => p.weaponCoating && p.unitId == unit.id);
        Check(coating != null && coating.remaining > 0 && unit.specialEffectId == "flame", "Poison erased elemental effect");
        var target = run.enemies[0]; int before = target.hp;
        Private("ApplyEncounterPoison", run, unit, target, 10); Private("StepEncounterPoison", run, 1f);
        Check(target.hp < before, "Player-crafted poison does not hurt enemies");
        coating.remaining = .01f; Private("StepEncounterPoison", run, .05f);
        Check(coating.remaining == 0, "Coating never expires");
    }
}
