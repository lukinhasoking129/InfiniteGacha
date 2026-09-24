using System.Collections;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Focused runtime validation for the v0.37 Nexus architecture. This is kept
/// separate from the broad legacy navigation suite so unrelated old assertions
/// cannot hide a regression in the requested visual pass.
[InitializeOnLoad]
public static class V037PlayModeChecks
{
    const string ActiveKey = "InfiniteGacha.V037Play.Active";
    const string StartedKey = "InfiniteGacha.V037Play.Started";
    const string ResultKey = "InfiniteGacha.V037Play.Result";
    const string DeadlineKey = "InfiniteGacha.V037Play.Deadline";

    static V037PlayModeChecks()
    {
        if (SessionState.GetBool(ActiveKey, false)) Subscribe();
    }

    public static void RunBatch()
    {
        SessionState.SetBool(ActiveKey, true);
        SessionState.SetBool(StartedKey, false);
        SessionState.SetInt(ResultKey, 2);
        SessionState.SetString(DeadlineKey,
            (EditorApplication.timeSinceStartup + 90d).ToString("R", CultureInfo.InvariantCulture));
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
        if (!SessionState.GetBool(ActiveKey, false)) { EditorApplication.update -= Tick; return; }
        if (double.TryParse(SessionState.GetString(DeadlineKey, "0"), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double deadline) && deadline > 0 && EditorApplication.timeSinceStartup > deadline)
        {
            Debug.LogError("[v0.37 PlayMode] tempo limite excedido.");
            Finish(3);
            return;
        }
        int result = SessionState.GetInt(ResultKey, 2);
        if (result != 2)
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            Clear();
            EditorApplication.Exit(result);
            return;
        }
        if (!EditorApplication.isPlaying || SessionState.GetBool(StartedKey, false)) return;
        GachaUI ui = Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.NavigationUI == null || ui.StartupUI == null) return;
        SessionState.SetBool(StartedKey, true);
        ui.StartCoroutine(Validate(ui));
    }

    static IEnumerator Validate(GachaUI ui)
    {
        ui.StartupUI.DismissForAutomatedTest();
        ui.NavigationUI.Show(NexusPage.Nexus);
        for (int i = 0; i < 12; i++) yield return null;
        NexusWorldView view = Object.FindObjectOfType<NexusWorldView>();
        bool structureReady = view != null && view.TextureReady && view.ModernArchitectureReady &&
            view.StylizedBuildingCount >= 7;
        string capture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v037-nexus-architecture.png"));
        bool visualReady = view != null && view.CaptureFrame(capture);
        int result = structureReady && visualReady ? 0 : 1;
        if (result == 0)
            Debug.Log("[v0.37 PlayMode] PASSOU: " + view.StylizedBuildingCount +
                " construções estilizadas; faixa visual " + view.LastCaptureVisualRange.ToString("0.000") + ".");
        else
            Debug.LogError("[v0.37 PlayMode] FALHOU: arquitetura=" + structureReady + ", captura=" + visualReady +
                ", edifícios=" + (view == null ? 0 : view.StylizedBuildingCount) +
                ", faixa=" + (view == null ? 0f : view.LastCaptureVisualRange).ToString("0.000") + ".");
        Finish(result);
    }

    static void Finish(int result)
    {
        SessionState.SetInt(ResultKey, result);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        else { Clear(); EditorApplication.Exit(result); }
    }

    static void Clear()
    {
        SessionState.EraseBool(ActiveKey);
        SessionState.EraseBool(StartedKey);
        SessionState.EraseInt(ResultKey);
        SessionState.EraseString(DeadlineKey);
        EditorApplication.update -= Tick;
    }
}
