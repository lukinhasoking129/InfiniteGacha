using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Editor-only fixture. The review scene is deliberately excluded from player builds.
[InitializeOnLoad]
public static class V058ManualScene
{
    const string Flag = "V058.ManualScene";
    static V058ManualScene() { EditorApplication.update += Tick; }
    public static void CreateScene()
    {
        if (!GameSaveService.IsValidationSession)
            throw new InvalidOperationException("Launch Unity with -infiniteGachaValidation; the personal save must remain isolated.");
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Tower20Review.unity");
    }
    [MenuItem("Infinite Gacha/Validation/v058/Floor 20 — isolated manual scene")]
    public static void OpenManual()
    {
        if (!GameSaveService.IsValidationSession)
        {
            EditorUtility.DisplayDialog("Save protegido", "Abra o Editor com -infiniteGachaValidation para usar esta cena sem tocar na campanha pessoal.", "OK"); return;
        }
        CreateScene(); SessionState.SetBool(Flag, true); EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if (!EditorApplication.isPlaying || !SessionState.GetBool(Flag, false)) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null || ui.Expedition == null) return;
        SessionState.EraseBool(Flag); Inject(ui, V058DomainChecks.Fixture());
        ui.NavigationUI.Show(NexusPage.Mission);
    }
    public static void Inject(GachaUI ui, GameSaveData save)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        foreach (var type in new[] { typeof(FtueController), typeof(WorldDialogueController) })
        { var component = ui.GetComponent(type) as Behaviour; if (component != null) component.enabled = false; }
        // Disabling the controller does not hide a guide created during Awake.
        // The isolated fixture must not leave a tutorial button over the dossier.
        var canvas = ui.gemsText.GetComponentInParent<Canvas>();
        var guideLayer = canvas != null ? canvas.transform.Find("FtueLayer") : null;
        if (guideLayer != null) guideLayer.gameObject.SetActive(false);
        typeof(GameSaveService).GetField("current", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, save);
        ui.inventory.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ui.inventory, null);
        ui.gacha.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ui.gacha, null);
        ui.Party.Initialize(ui.inventory); ui.currency.RefreshFromSave(); ui.StartupUI.DismissForAutomatedTest();
    }
}
