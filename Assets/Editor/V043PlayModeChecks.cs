using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V043PlayModeChecks
{
    const string ActiveKey = "InfiniteGacha.V043Play.Active";
    const string StartedKey = "InfiniteGacha.V043Play.Started";
    const string ResultKey = "InfiniteGacha.V043Play.Result";
    const string DeadlineKey = "InfiniteGacha.V043Play.Deadline";

    static V043PlayModeChecks() { if (SessionState.GetBool(ActiveKey, false)) Subscribe(); }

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
        if (double.TryParse(SessionState.GetString(DeadlineKey, "0"), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double deadline) && deadline > 0 && EditorApplication.timeSinceStartup > deadline)
        { Debug.LogError("[v0.43 PlayMode] tempo limite excedido."); Finish(3); return; }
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
        save.activeMission = null;
        save.missionInProgress = false;
        save.tutorialCompleted = true;
        save.missionReplays = new List<MissionReplayRecord>();
        save.activeMissionReplay = null;

        HeroInstance hero = save.heroes.Find(value => value != null && value.isAlive);
        if (hero == null)
        {
            hero = new HeroInstance { instanceId = "v043-replay-hero", displayName = "Cronista", profession = "Batedor",
                isAlive = true, isCombatant = true, starGrade = 2, level = 4, maxHealth = 90, currentHealth = 90,
                strength = 12, intelligence = 8, resistance = 10, agility = 13, attack = 12, defense = 10, focus = 8 };
            save.heroes.Add(hero);
        }
        int gems = save.gems, gold = save.gold, health = hero.currentHealth;
        MissionRun source = MissionSimulation.Create(new List<HeroInstance> { hero }, 430044, 2, save);
        source.briefingAcknowledged = true;
        MissionReplayRules.Begin(save, source);
        MissionReplayRules.CaptureInput(save, source, 0, 0, false, false, true);
        MissionSimulation.Step(source, MissionReplayRules.FixedDelta, 0, 0, false, false, true);
        MissionReplayRules.RecordRetreat(save, source, true);
        MissionSimulation.Retreat(source, true);
        MissionReplayRules.Complete(save, source);

        ui.NavigationUI.Show(NexusPage.Mission);
        yield return null;
        Transform canvas = ui.gemsText.GetComponentInParent<Canvas>().transform;
        Button library = canvas.Find("MissionPanel/ReplayLibrary")?.GetComponent<Button>();
        if (library == null || !library.interactable) issues.Add("A Torre não expôs o arquivo de replays gravados.");
        else library.onClick.Invoke();
        yield return null;

        Transform overlay = canvas.Find("MissionPanel/MissionReplayLibrary");
        Button watch = null;
        if (overlay != null)
            foreach (Button button in overlay.GetComponentsInChildren<Button>(true))
                if (button.name == "Watch") { watch = button; break; }
        if (overlay == null || !overlay.gameObject.activeSelf || watch == null)
            issues.Add("O arquivo não abriu uma linha assistível para a gravação.");
        else watch.onClick.Invoke();
        yield return null;

        if (!ui.Expedition.IsReplayPlayback || !ui.Expedition.ArenaOpen)
            issues.Add("ASSISTIR não abriu a arena com a cópia do replay.");
        else ui.Expedition.ReturnToNexus();
        yield return null;
        if (ui.Expedition.IsReplayPlayback || save.activeMission != null || save.gems != gems || save.gold != gold || hero.currentHealth != health)
            issues.Add("Sair do replay alterou a campanha, recursos ou o herói original.");

        if (issues.Count == 0)
            Debug.Log("[v0.43 PlayMode] PASSOU: arquivo, reprodução isolada e retorno sem recompensa.");
        else foreach (string issue in issues) Debug.LogError("[v0.43 PlayMode] " + issue);
        Finish(issues.Count == 0 ? 0 : 1);
    }

    static void Finish(int code)
    {
        SessionState.SetInt(ResultKey, code);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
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
