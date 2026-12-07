using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Isolated pre-remake evidence. This runner never loads the personal campaign.
[InitializeOnLoad]
public static class V101BaselineChecks
{
    const string Flag = "V101.Baseline";
    static bool started, done;
    static double deadline;
    static V101BaselineChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch()
    {
        throw new InvalidOperationException("Baseline retired: original evidence is in Docs/0.101.0/Before. Do not label the remake as before.");
    }
    // Retained provenance, not an executable baseline for the remade UI.
    static void OriginalRun()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation session required");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Flag + ".Done", false);
        SessionState.SetString(Flag + ".Stamp", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = false; done = SessionState.GetBool(Flag + ".Done", false); deadline = EditorApplication.timeSinceStartup + 240;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }
    static void Tick()
    {
        if (done && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(SessionState.GetInt(Flag + ".Exit", 0)); return; }
        if (done) return;
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "Timeout"); return; }
        var owner = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (started || !EditorApplication.isPlaying || owner?.StartupUI == null || owner.NavigationUI == null || HeroPreviewPanel.Instance == null) return;
        started = true; owner.StartCoroutine(Capture(owner));
    }
    static IEnumerator Capture(GachaUI owner)
    {
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.activeMission = null;
        owner.StartupUI.DismissForAutomatedTest(); owner.NavigationUI.Show(NexusPage.Heroes);
        yield return null;
        V1002Capture.Folder = "Docs/0.101.0/Before/" + SessionState.GetString(Flag + ".Stamp", "");
        var hero = new HeroInstance { instanceId = "baseline_only", displayName = "Ari — diagnóstico isolado", starGrade = 3, level = 17,
            strength = 44, intelligence = 18, resistance = 32, agility = 34, maxHealth = 150, currentHealth = 121,
            stress = 24, fatigue = 19, trauma = 8, potential = 59, isAlive = true };
        save.heroes.Add(hero);
        foreach (var state in new[] { "Simples", "Desenvolvido", "Recusa", "Somente-leitura" })
        {
            if (state == "Desenvolvido") { HeroSkillRules.Ensure(hero); hero.potentialRevealed = true; hero.growthRevealed = true; }
            if (state == "Recusa") { hero.deploymentRefusalActive = true; hero.deploymentDemandType = "Rest"; hero.deploymentDemandTarget = 10; }
            var timer = System.Diagnostics.Stopwatch.StartNew();
            if (state == "Somente-leitura") HeroPreviewPanel.Instance.ShowReadOnly(hero); else HeroPreviewPanel.Instance.Show(hero);
            timer.Stop(); yield return null; yield return null;
            try { V1002Capture.Save(owner, state, 1366, 768, () => { }); }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            Directory.CreateDirectory("Docs/0.101.0");
            File.AppendAllText("Docs/0.101.0/baseline.txt", state + " open ms=" + timer.Elapsed.TotalMilliseconds + " cameras=" + UnityEngine.Object.FindObjectsOfType<Camera>().Length + "\n");
            HeroPreviewPanel.Instance.Hide(); yield return null;
        }
        Finish(true, "Four isolated states captured; no equipment fixture or personal save used.");
    }
    static void Finish(bool pass, string message)
    {
        done = true; SessionState.SetBool(Flag + ".Done", true); SessionState.SetInt(Flag + ".Exit", pass ? 0 : 1);
        Directory.CreateDirectory("Docs/0.101.0"); File.WriteAllText("Docs/0.101.0/baseline-result.txt", (pass ? "PASS " : "FAIL ") + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
