using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class V054DomainChecks
{
    static int checks;
    static void Check(bool pass, string message) { checks++; if (!pass) throw new InvalidOperationException(message); }
    public static void ValidateContent()
    {
        FtueDefinition content = FtueContent.Definition;
        if (content == null || content.schemaVersion != 1 || content.lessons == null || content.lessons.Length != 11)
            throw new InvalidOperationException("Invalid FTUE schema/steps");
        var ids = new System.Collections.Generic.HashSet<string>();
        foreach (FtueLesson lesson in content.lessons)
        {
            if (!ids.Add(lesson.id) || string.IsNullOrEmpty(lesson.bodyKey) || string.IsNullOrEmpty(lesson.titleKey) || lesson.targetSeconds < 0)
                throw new InvalidOperationException("Duplicate or invalid FTUE lesson");
            if (GameText.Get(lesson.bodyKey) == lesson.bodyKey || GameText.Get(lesson.titleKey) == lesson.titleKey)
                throw new InvalidOperationException("Missing FTUE localization");
        }
        NexusBuildingDefinition chamber = NexusBuildingCatalog.Get(NexusBuildingType.Temple);
        if (content.starterFloors == null || content.starterFloors.Length != 4) throw new InvalidOperationException("Four guided floors required");
        for (int i=0;i<content.starterFloors.Length;i++)
            if (content.starterFloors[i].floor != i+1 || content.starterFloors[i].phases < 1 || content.starterFloors[i].phases > 2 ||
                !Enum.IsDefined(typeof(MissionObjectiveType),content.starterFloors[i].objective)) throw new InvalidOperationException("Invalid guided floor definition");
        if (content.starterCompanions != 2 || content.starterGems < chamber.buildGemCost || content.starterMaterials + new GameSaveData().nexusMaterials < chamber.buildCost ||
            content.starterSupplies < 8 || content.demoMaxFloor != 10)
            throw new InvalidOperationException("Starter construction or demo cannot be completed");
        if (!string.IsNullOrEmpty(content.wishlistUrl) && (!Uri.TryCreate(content.wishlistUrl, UriKind.Absolute, out Uri url) || url.Scheme != "https"))
            throw new InvalidOperationException("Wishlist must be HTTPS or empty");
    }
    public static GameSaveData NewFixture(int seed)
    {
        var save = new GameSaveData { randomState = seed, worldSeed = seed, gold = 1000, gems = 0 };
        WorldGenerationRules.UpgradeSave(save); NexusBaseRules.InitializeNewLayout(save);
        TutorialRules.InitializeNewSave(save); FtueRules.InitializeNew(save, false); // Frozen v054 fixture; production new accounts include v077 prologue.
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            ValidateContent();
            GameSaveData legacy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(GameSaveService.Current));
            legacy.ftue = null; string before = JsonUtility.ToJson(legacy); FtueRules.Tick(legacy, 100);
            Check(before == JsonUtility.ToJson(legacy), "Existing account changed by FTUE");
            Check(GameSaveData.LatestVersion == GameSaveService.CurrentSaveVersion, "Save version contract mismatch");
            if (File.Exists(GameSaveService.SavePath))
            {
                // Read-only previous-version fixture; never serialize it back to the user's disk.
                string disk = File.ReadAllText(GameSaveService.SavePath);
                GameSaveData prior = JsonUtility.FromJson<GameSaveData>(disk);
                bool priorHasFtue = prior.ftueCreated;
                string priorFtue = priorHasFtue ? JsonUtility.ToJson(prior.ftue) : null;
                int gold=prior.gold,gems=prior.gems,rng=prior.randomState,pity=prior.advancedPullsSinceLegendary,floor=prior.highestTowerFloor;
                string heroes=JsonUtility.ToJson(new HeroList { values=prior.heroes });
                string items=JsonUtility.ToJson(new ItemList { values=prior.equipmentInventory });
                string replays=JsonUtility.ToJson(new ReplayList { values=prior.missionReplays });
                string context=JsonUtility.ToJson(Context(prior));
                prior.Upgrade();
                Check(priorHasFtue ? JsonUtility.ToJson(prior.ftue)==priorFtue : prior.ftue==null,"Migration changed existing or absent FTUE state");
                Check(prior.gold==gold && prior.gems==gems,"Previous campaign balances changed");
                Check(prior.randomState==rng,"Previous campaign RNG changed");
                Check(prior.advancedPullsSinceLegendary==pity,"Previous campaign pity changed");
                Check(prior.highestTowerFloor==floor,"Previous campaign Tower progression changed");
                Check(JsonUtility.ToJson(new HeroList { values=prior.heroes })==heroes,"Migration changed previous heroes");
                Check(JsonUtility.ToJson(new ItemList { values=prior.equipmentInventory })==items,"Migration changed previous equipment");
                Check(JsonUtility.ToJson(new ReplayList { values=prior.missionReplays })==replays,"Migration changed previous replays");
                Check(JsonUtility.ToJson(Context(prior))==context,"Migration changed previous teams, facilities, materials or floor records");
                Check(File.ReadAllText(GameSaveService.SavePath)==disk,"Migration test wrote previous save");
            }
            for (int seed = 810; seed < 830; seed++)
            {
                GameSaveData save = NewFixture(seed); FtueState state = save.ftue;
                Check(save.gems == 0 && save.gold == 1000, "Starting balances changed");
                Check(TutorialRules.Hero(save).race == HeroRace.Human, "First portrait not supported human kit");
                Check(NexusBaseRules.FindFirst(save, NexusBuildingType.Temple) == null, "Duplicate guided construction");
                Check(save.towerFloorRecords.Count == 4 && save.worldDifficulty == WorldDifficulty.Standard, "Guided floors not initialized");
                string json = JsonUtility.ToJson(save);
                Check(JsonUtility.ToJson(JsonUtility.FromJson<GameSaveData>(json)) == json, "FTUE roundtrip changes campaign");
                FtueRules.Tick(save, 30); Check(state.metrics.Count == 0 && state.activeSeconds == 0, "Metrics collected without opt-in");
                FtueRules.SetMetrics(save, true); FtueRules.Tick(save, .5f);
                Check(state.activeSeconds == .5f, "Opt-in active timer unavailable");
                int rng = save.randomState; FtueRules.Advance(save); Check(save.randomState == rng, "Guide consumed RNG");
                state.step = FtueStep.Construction;
                save.gems += FtueContent.Definition.starterGems; save.nexusMaterials += FtueContent.Definition.starterMaterials;
                Check(NexusBaseRules.TryPlace(save, NexusBuildingType.Temple, -3, 3, 0, out _, out _), "Guided chamber has no valid placement");
                FtueRules.Tick(save, 0); Check(state.step == FtueStep.Party, "Construction not observed");
                Check(!FtueRules.ConfirmParty(save), "One hero accepted as prepared team");
                state.step = FtueStep.Synthesis; state.synthesisDeclined = true; FtueRules.Tick(save, 0);
                Check(state.step == FtueStep.Skill && save.heroes.Count == 1, "Decline consumed person or deadlocked");
                HeroSkillRules.AddAbility(save.heroes[0], "Compostura", "Mental", "Compostura");
                Check(FtueRules.DiscoveredSkill(save, out _) != null, "Actual skill not discoverable");
                state.skillReviewed = true;
                FtueRules.Tick(save, 0); Check(state.step == FtueStep.Social, "Actual skill not observed");
                state.socialReviewed = true; FtueRules.Tick(save, 0); Check(state.step == FtueStep.Climb, "Social lesson stuck");
                save.highestTowerFloor = 4; FtueRules.Tick(save, 0); Check(state.step == FtueStep.Hook, "Floor 5 hook inaccessible");
                FtueRules.Advance(save); Check(!FtueRules.Active(save), "Completion did not finish guide");
                FtueRules.SetMetrics(save, false); Check(state.metrics.Count == 0, "Opt-out retained metric records");
                state.initialSkills=null; state.metrics=null; FtueRules.Upgrade(save);
                Check(state.initialSkills!=null && state.metrics!=null,"Damaged FTUE lists not recoverable");
                state.schemaVersion=2; state.skipped=false; FtueRules.Upgrade(save);
                Check(save.ftue==state && !FtueRules.Active(save),"Unsupported FTUE state lost or active");
                state.skipped=false;
                Check(!FtueRules.Active(save),"Codex resume bypasses unsupported schema guard");
            }
            Check(DemoBuildRules.AllowsFloor(10, true) && !DemoBuildRules.AllowsFloor(11, true), "Demo cap missing");
            Check(DemoBuildRules.AllowsFloor(100, false), "Release incorrectly restricted");
            Directory.CreateDirectory("Docs/0.54.0");
            File.WriteAllText("Docs/0.54.0/ftue-domain-results.txt", "Checks: " + checks + "\nPASS additive saves, content, resources, metrics consent, state transitions, demo cap\n");
            Debug.Log("V054_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    [Serializable] sealed class HeroList { public System.Collections.Generic.List<HeroInstance> values; }
    [Serializable] sealed class ItemList { public System.Collections.Generic.List<EquipmentInstance> values; }
    [Serializable] sealed class ReplayList { public System.Collections.Generic.List<MissionReplayRecord> values; }
    [Serializable] sealed class PersistentContext
    {
        public System.Collections.Generic.List<string> party;
        public System.Collections.Generic.List<PartyPresetState> presets;
        public System.Collections.Generic.List<NexusBuildingState> buildings;
        public System.Collections.Generic.List<TowerFloorRecord> floors;
        public System.Collections.Generic.List<RankedMaterialInstance> materials;
        public int supplies, stock, essence, seals, cores;
    }
    static PersistentContext Context(GameSaveData save) => new PersistentContext {
        party=save.partyHeroIds, presets=save.partyPresets, buildings=save.nexusBuildings, floors=save.towerFloorRecords,
        materials=save.rankedMaterials, supplies=save.trainingSupplies, stock=save.nexusMaterials,
        essence=save.heroEssence, seals=save.transcendenceSeals, cores=save.apexCores };
}
public sealed class FtueBuildValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 70;
    public void OnPreprocessBuild(BuildReport report) { V054DomainChecks.ValidateContent(); }
}
