using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class V056DomainChecks
{
    [Serializable] public sealed class Result { public string version, dateUtc, sourceHash, deterministicHash, error; public int checks; public double seconds; public bool passed; }
    public static string Folder => Path.GetFullPath("Docs/Economy/v" + GachaUI.UiVersion);
    public static string SourceHash()
    {
        var text = new StringBuilder();
        foreach (string root in new[] { "Assets/Scripts", "Assets/Resources", "Assets/Data", "Assets/Editor/EconomyRobustness" })
        {
            string[] files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.Ordinal);
            foreach (string file in files)
                if (file.EndsWith(".cs", StringComparison.Ordinal) || file.EndsWith(".json", StringComparison.Ordinal) || file.EndsWith(".asset", StringComparison.Ordinal))
                    text.Append(file.Replace('\\', '/')).Append(GameSaveDiskStore.Hash(File.ReadAllText(file)));
        }
        return GameSaveDiskStore.Hash(text.ToString());
    }
    public static void RunBatch()
    { Execute(false); }
    public static void RecordReviewedBalanceBatch()
    { Execute(true); }
    static void Execute(bool reviewedBalance)
    {
        var result = new Result { version = GachaUI.UiVersion, dateUtc = DateTime.UtcNow.ToString("O") };
        var watch = System.Diagnostics.Stopwatch.StartNew(); var assertions = new SimulationAssertions();
        var trace = new StringBuilder(); Directory.CreateDirectory(Folder);
        try
        {
            result.sourceHash = SourceHash();
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            var budget = EconomyTestBudgets.Load(); ValidateBudget(budget);
            SummonSimulation.Run(Folder, budget, assertions);
            CampaignSimulation.Run(Folder, budget, assertions, line => trace.AppendLine(line));
            TeamAndSoftlockSimulation.Run(Folder, budget, assertions, line => trace.AppendLine(line));
            TransactionSimulation.Run(Folder, assertions);
            SaveFuzzSimulation.Run(Folder, budget, assertions);
            bool newBalance = GemIncomeRules.Data.schemaVersion == 1;
            if (newBalance) GemIncomeSimulation.Run(Folder, assertions);
            result.deterministicHash = GameSaveDiskStore.Hash(trace.ToString());
            string golden = newBalance ? "Docs/0.71.0/economy-golden.txt" : "Docs/0.56.0/economy-golden.txt";
            if (reviewedBalance && (GachaUI.UiVersion != "0.71.0" || File.Exists(golden))) throw new InvalidOperationException("Reviewed recording requires v071 and a new, non-overwritten checkpoint.");
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-economyRecord") >= 0)
            {
                if (File.Exists(golden)) throw new InvalidOperationException("Golden cannot be overwritten. Explicitly review changed rules first.");
                File.WriteAllText(golden, result.deterministicHash);
            }
            else if (!reviewedBalance) assertions.Require(File.Exists(golden) && File.ReadAllText(golden) == result.deterministicHash, "Economy/progression/teams golden changed");
            string timingGolden = "Docs/0.56.0/time-to-floor-golden.txt";
            string timingHash = GameSaveDiskStore.Hash(File.ReadAllText(Folder + "/time-to-floor.csv"));
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-economyTimingRecord") >= 0)
            {
                if (File.Exists(timingGolden)) throw new InvalidOperationException("Timing baseline cannot be overwritten");
                File.WriteAllText(timingGolden, timingHash);
            }
            else assertions.Require(File.Exists(timingGolden) && File.ReadAllText(timingGolden) == timingHash, "Time-to-floor metric changed; inspect the censored/observed results");
            assertions.Require(watch.Elapsed.TotalSeconds < budget.maxHeadlessSeconds, "Headless suite time budget exceeded (host-dependent gate)");
            assertions.Require(result.sourceHash == SourceHash(), "Sources/content changed during the run; evidence is not fresh");
            if (reviewedBalance) File.WriteAllText(golden, result.deterministicHash);
            result.passed = true;
        }
        catch (Exception error) { result.error = error.ToString(); Debug.LogException(error); }
        result.checks = assertions.Count; result.seconds = watch.Elapsed.TotalSeconds;
        File.WriteAllText(Folder + "/result.json", JsonUtility.ToJson(result, true));
        File.WriteAllText(Folder + "/deterministic-trace.txt", trace.ToString());
        Debug.Log("V056_ECONOMY " + (result.passed ? "PASS " : "FAIL ") + result.checks + " checks / " + result.seconds + "s");
        EditorApplication.Exit(result.passed ? 0 : 1);
    }
    public static void ValidateBudget(EconomyTestBudgets b)
    {
        if (b == null || b.schemaVersion != 1 || b.summonsPerAltar < 1000 || b.maxMissionTicks <= 0 || b.teamSamples < 12 ||
            b.saveFuzzCases < 90 || b.campaignSeeds == null || b.campaignSeeds.Length < 3 || b.soakSeconds < 3600 ||
            b.soakWarmupSeconds < 60 || b.soakWarmupSeconds >= b.soakSeconds || b.soakSampleSeconds < 10 || b.registeredRisks == null ||
            b.minimumCampaignFloor < 1 || b.minimumCampaignFloor > 100 || b.knownCampaignBlockedFloors == null)
            throw new InvalidOperationException("Invalid economy/robustness budget");
    }
}

/// Builds require fresh, passing evidence for the exact rule/content/test sources.
public sealed class EconomyRobustnessBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 100;
    public void OnPreprocessBuild(BuildReport report)
    {
        V056DomainChecks.ValidateBudget(EconomyTestBudgets.Load());
        string path = V056DomainChecks.Folder + "/result.json";
        if (!File.Exists(path)) throw new BuildFailedException("Execute Tools/ValidateEconomy.ps1 before building: economy evidence missing.");
        var result = JsonUtility.FromJson<V056DomainChecks.Result>(File.ReadAllText(path));
        if (!result.passed || result.sourceHash != V056DomainChecks.SourceHash() || result.version != GachaUI.UiVersion)
            throw new BuildFailedException("Economy gate failed or stale: rerun Tools/ValidateEconomy.ps1.");
    }
}
