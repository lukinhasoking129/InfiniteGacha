using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runtime UI check for the tutorial navigation and separated activity menu.</summary>
[InitializeOnLoad]
public static class V038PlayModeChecks
{
    const string ActiveKey = "InfiniteGacha.V038Play.Active";
    const string StartedKey = "InfiniteGacha.V038Play.Started";
    const string ResultKey = "InfiniteGacha.V038Play.Result";
    const string DeadlineKey = "InfiniteGacha.V038Play.Deadline";

    static V038PlayModeChecks() { if (SessionState.GetBool(ActiveKey, false)) Subscribe(); }

    public static void RunBatch()
    {
        SessionState.SetBool(ActiveKey, true);
        SessionState.SetBool(StartedKey, false);
        SessionState.SetInt(ResultKey, 2);
        SessionState.SetString(DeadlineKey, (EditorApplication.timeSinceStartup + 90d).ToString("R", CultureInfo.InvariantCulture));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe() { EditorApplication.update -= Tick; EditorApplication.update += Tick; }

    static void Tick()
    {
        if (!SessionState.GetBool(ActiveKey, false)) { EditorApplication.update -= Tick; return; }
        if (double.TryParse(SessionState.GetString(DeadlineKey, "0"), NumberStyles.Float, CultureInfo.InvariantCulture,
            out double deadline) && deadline > 0 && EditorApplication.timeSinceStartup > deadline)
        { Debug.LogError("[v0.38 PlayMode] tempo limite excedido."); Finish(3); return; }
        int result = SessionState.GetInt(ResultKey, 2);
        if (result != 2)
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            Clear(); EditorApplication.Exit(result); return;
        }
        if (!EditorApplication.isPlaying || SessionState.GetBool(StartedKey, false)) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.NavigationUI == null || ui.StartupUI == null) return;
        SessionState.SetBool(StartedKey, true);
        ui.StartCoroutine(Validate(ui));
    }

    static IEnumerator Validate(GachaUI ui)
    {
        var issues = new List<string>();
        ui.StartupUI.DismissForAutomatedTest();
        yield return null;
        GameSaveData save = GameSaveService.Current;
        save.activeMission = null; save.missionInProgress = false; save.tutorialCompleted = false;
        Transform canvas = ui.gemsText.GetComponentInParent<Canvas>().transform;

        save.tutorialStage = (int)TutorialStage.AdvancedSummon;
        ui.NavigationUI.Show(NexusPage.Mission); yield return null;
        ClickTutorialDestination(ui, canvas, "ABRIR INVOCAR", NexusPage.Altar, issues); yield return null;
        save.tutorialStage = (int)TutorialStage.PartyFormation;
        ui.NavigationUI.Show(NexusPage.Mission); yield return null;
        ClickTutorialDestination(ui, canvas, "ABRIR EQUIPE", NexusPage.Party, issues); yield return null;
        save.tutorialStage = (int)TutorialStage.Synthesis;
        ui.NavigationUI.Show(NexusPage.Mission); yield return null;
        ClickTutorialDestination(ui, canvas, "ABRIR NEXUS", NexusPage.Nexus, issues); yield return null;

        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        save.highestTowerFloor = 10;
        save.selectedTowerFloor = 11;
        NexusNamingRules.EnsureName(save);
        ui.NavigationUI.Show(NexusPage.Mission);
        yield return null;
        Transform rows = canvas.Find("MissionPanel/TowerRoutes/Viewport/Content");
        if (rows == null || rows.Find("DailyMission") == null || rows.Find("DailyDungeon") == null ||
            rows.Find("ExplorationDungeon_10") == null)
            issues.Add("Missão diária, dungeon diária e exploração não aparecem como atividades distintas.");
        ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null;
        Text title = canvas.Find("SummonTitle")?.GetComponent<Text>();
        if (title == null || !title.text.Contains(save.waitingRoomName))
            issues.Add("O nome verdadeiro da Sala de Espera não apareceu na interface após o andar 10.");
        if (issues.Count == 0)
        {
            Debug.Log("[v0.38 PlayMode] PASSOU: tutorial navega para Invocar/Equipe/Base e as três atividades aparecem separadas.");
            Finish(0);
        }
        else
        {
            Debug.LogError("[v0.38 PlayMode] FALHOU: " + string.Join(" | ", issues));
            Finish(1);
        }
    }

    static void ClickTutorialDestination(GachaUI ui, Transform canvas, string expectedCaption,
        NexusPage expectedPage, List<string> issues)
    {
        Button button = canvas.Find("MissionPanel/ReviewOrAbandon")?.GetComponent<Button>();
        Text caption = button == null ? null : button.GetComponentInChildren<Text>();
        if (button == null || !button.interactable || caption == null || !caption.text.Contains(expectedCaption))
        { issues.Add("Botão tutorial indisponível: " + expectedCaption + "."); return; }
        button.onClick.Invoke();
        if (ui.NavigationUI.CurrentPage != expectedPage)
            issues.Add(expectedCaption + " abriu " + ui.NavigationUI.CurrentPage + " em vez de " + expectedPage + ".");
    }

    static void Finish(int result)
    {
        SessionState.SetInt(ResultKey, result);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        else { Clear(); EditorApplication.Exit(result); }
    }

    static void Clear()
    {
        SessionState.EraseBool(ActiveKey); SessionState.EraseBool(StartedKey);
        SessionState.EraseInt(ResultKey); SessionState.EraseString(DeadlineKey);
        EditorApplication.update -= Tick;
    }
}
