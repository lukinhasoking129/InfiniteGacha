using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V0452PlayModeChecks
{
    const string Key = "V0452.Performance.Active";
    static double deadline;
    static V0452PlayModeChecks() { if (SessionState.GetBool(Key, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new System.InvalidOperationException("Isolated session required");
        SessionState.SetBool(Key, true);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe() { deadline = EditorApplication.timeSinceStartup + 600; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
    static void Tick()
    {
        if (GameplayPerformanceProbe.Finished)
        {
            int code = GameplayPerformanceProbe.Passed ? 0 : 1;
            SessionState.EraseBool(Key); EditorApplication.update -= Tick;
            EditorApplication.Exit(code); return;
        }
        if (EditorApplication.timeSinceStartup > deadline)
        {
            SessionState.EraseBool(Key); Debug.LogError("V0452 performance timeout"); EditorApplication.Exit(2);
        }
    }
}
