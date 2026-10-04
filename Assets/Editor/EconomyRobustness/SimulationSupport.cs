using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

[Serializable]
public sealed class EconomyTestBudgets
{
    public int schemaVersion, summonsPerAltar, summonSigmaLimit, maxMissionTicks, maxCampaignAttempts;
    public int preparationSecondsPerMission, maxHeadlessSeconds, saveFuzzCases, teamSamples;
    public int soakSeconds, soakWarmupSeconds, soakSampleSeconds, soakMaxManagedGrowthBytes, soakMaxNativeGrowthBytes, soakMaxObjectGrowth;
    public int[] campaignSeeds;
    public int minimumCampaignFloor;
    public int[] knownCampaignBlockedFloors;
    public string[] registeredRisks;
    public static EconomyTestBudgets Load() => JsonUtility.FromJson<EconomyTestBudgets>(Resources.Load<TextAsset>("Validation/economy-budgets").text);
}

public sealed class SimulationCsv : IDisposable
{
    readonly StreamWriter writer;
    public SimulationCsv(string path, params object[] columns) { writer = new StreamWriter(path, false, new UTF8Encoding(true)); Row(columns); }
    public void Row(params object[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) writer.Write(',');
            string value = Convert.ToString(values[i], CultureInfo.InvariantCulture) ?? "";
            writer.Write('"'); writer.Write(value.Replace("\"", "\"\"")); writer.Write('"');
        }
        writer.WriteLine();
    }
    public void Dispose() => writer.Dispose();
}

public sealed class SimulationContext : IDisposable
{
    static readonly FieldInfo Current = typeof(GameSaveService).GetField("current", BindingFlags.Static | BindingFlags.NonPublic);
    readonly GameSaveData previous = GameSaveService.Current;
    readonly GameObject owner;
    public GachaSystem Gacha { get; private set; }
    public SimulationContext() { owner = new GameObject("IsolatedEconomySimulation"); }
    public void Use(GameSaveData save, bool composeNewContent = false, bool coherentNewContent = false)
    {
        Current.SetValue(null, save);
        if (Gacha != null) UnityEngine.Object.DestroyImmediate(Gacha);
        Gacha = owner.AddComponent<GachaSystem>();
        Gacha.composeNewContent = composeNewContent; // Freeze P21 v056 names/skill cohort; v074 explicitly tests the new generator.
        Gacha.coherentNewContent = coherentNewContent; // P21/P02 historical rolls are not new-game defaults.
        Gacha.pool = AssetDatabase.LoadAssetAtPath<GachaPool>("Assets/Data/GachaPool.asset");
        typeof(GachaSystem).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(Gacha, null);
    }
    public void Dispose() { UnityEngine.Object.DestroyImmediate(owner); Current.SetValue(null, previous); }
    public static GameSaveData Fresh(int seed)
    {
        var save = new GameSaveData { randomState = seed, worldSeed = seed, tutorialCompleted = true, gold = 1000, gems = 0 };
        WorldGenerationRules.UpgradeSave(save); NexusBaseRules.InitializeNewLayout(save); save.Upgrade();
        // Preserve the P19/v056 reference cohort, not a new-game default. V057 checks exercise mortality v1 separately.
        save.mortalityRulesVersion=0;
        save.towerChallenges=new TowerChallengeSave { rulesVersion=0 }; // Frozen v056 cohort; V058 uses its own versioned fixtures.
        return save;
    }
    public static int Simulate(MissionRun run, int maxTicks, bool replay = false, GameSaveData save = null)
    {
        run.briefingAcknowledged = true;
        if (replay) MissionReplayRules.Begin(save, run);
        int ticks = 0;
        while (run.phase == MissionPhase.Active && ticks < maxTicks)
        {
            if (run.choosingRoute)
            {
                var nodes = TowerRules.AvailableNodes(run);
                if (nodes.Count == 0) break;
                if (!TowerRules.EnterNode(run, nodes[0].id, out _)) break;
            }
            if (run.awaitingRoomChoice) TowerRules.ResolveChoice(run, 0, out _);
            if (replay) MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true);
            MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
            ticks++;
        }
        if (replay && run.phase != MissionPhase.Active) MissionReplayRules.Complete(save, run);
        return ticks;
    }
}

public sealed class SimulationAssertions
{
    public int Count { get; private set; }
    public void Require(bool value, string message) { Count++; if (!value) throw new InvalidOperationException(message); }
}
