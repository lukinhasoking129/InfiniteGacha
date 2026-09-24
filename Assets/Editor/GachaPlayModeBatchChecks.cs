using System;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GachaPlayModeBatchChecks
{
    const string ActiveKey = "InfiniteGacha.BatchSmoke.Active";
    const string StartedKey = "InfiniteGacha.BatchSmoke.Started";
    const string FinishingKey = "InfiniteGacha.BatchSmoke.Finishing";
    const string ExitCodeKey = "InfiniteGacha.BatchSmoke.ExitCode";
    const string DeadlineKey = "InfiniteGacha.BatchSmoke.Deadline";

    static GachaPlayModeBatchChecks()
    {
        if (SessionState.GetBool(ActiveKey, false)) Subscribe();
    }

    public static void Run()
    {
        SessionState.SetBool(ActiveKey, true);
        SessionState.SetBool(StartedKey, false);
        SessionState.SetBool(FinishingKey, false);
        SessionState.SetInt(ExitCodeKey, 2);
        SessionState.SetString(DeadlineKey, (EditorApplication.timeSinceStartup + 120d).ToString("R", CultureInfo.InvariantCulture));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!SessionState.GetBool(ActiveKey, false))
        {
            EditorApplication.update -= Tick;
            return;
        }

        double deadline;
        if (double.TryParse(SessionState.GetString(DeadlineKey, "0"), NumberStyles.Float, CultureInfo.InvariantCulture, out deadline) &&
            deadline > 0 && EditorApplication.timeSinceStartup > deadline)
        {
            Debug.LogError("[Batch PlayMode] tempo limite excedido.");
            Finish(3);
            return;
        }

        if (SessionState.GetBool(FinishingKey, false))
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            int code = SessionState.GetInt(ExitCodeKey, 2);
            Clear();
            EditorApplication.Exit(code);
            return;
        }

        if (!EditorApplication.isPlaying) return;
        if (!SessionState.GetBool(StartedKey, false))
        {
            GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
            if (ui == null || ui.NavigationUI == null || ui.StartupUI == null) return;
            SessionState.SetBool(StartedKey, true);
            GachaUiSmokeChecks.RunNavigationForBatch(ui);
            return;
        }

        if (!GachaUiSmokeChecks.BatchFinished) return;
        Debug.Log(GachaUiSmokeChecks.BatchPassed ?
            "[Batch PlayMode] PASSOU: " + GachaUiSmokeChecks.BatchSummary :
            "[Batch PlayMode] FALHOU: " + GachaUiSmokeChecks.BatchSummary);
        Finish(GachaUiSmokeChecks.BatchPassed ? 0 : 1);
    }

    static void Finish(int exitCode)
    {
        SessionState.SetInt(ExitCodeKey, exitCode);
        SessionState.SetBool(FinishingKey, true);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        else
        {
            Clear();
            EditorApplication.Exit(exitCode);
        }
    }

    static void Clear()
    {
        SessionState.EraseBool(ActiveKey);
        SessionState.EraseBool(StartedKey);
        SessionState.EraseBool(FinishingKey);
        SessionState.EraseInt(ExitCodeKey);
        SessionState.EraseString(DeadlineKey);
        EditorApplication.update -= Tick;
    }
}
