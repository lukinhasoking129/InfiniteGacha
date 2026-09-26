using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V050VisualPlayModeChecks
{
    const string Active = "V050.Visual.Play.Active";
    static readonly StringBuilder issues = new StringBuilder();
    static double deadline;
    static bool started, finished;
    static int exitCode;
    static int criticalLayoutIssues;

    static V050VisualPlayModeChecks()
    {
        if (SessionState.GetBool(Active, false)) Subscribe();
    }

    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation session required.");
        SessionState.SetBool(Active, true);
        started = finished = false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        deadline = EditorApplication.timeSinceStartup + 720;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Active);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(exitCode);
            return;
        }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.NavigationUI == null || ui.StartupUI == null || ui.Expedition == null) return;
        started = true;
        ui.StartCoroutine(Safe(Run(ui)));
    }

    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more;
            object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception error) { Debug.LogException(error); Finish(false, error.Message); yield break; }
            if (!more) { Finish(true, "capturas geradas"); yield break; }
            yield return next;
        }
    }

    static IEnumerator Run(GachaUI ui)
    {
        Canvas canvas = ui.gemsText.GetComponentInParent<Canvas>();
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/0.50.0/Captures"));
        Directory.CreateDirectory(folder);
        issues.Length = 0;
        criticalLayoutIssues = 0;
        issues.AppendLine("capture,object,issue,detail");
        GameSaveData save = GameSaveService.Current;
        save.randomState = save.worldSeed = 452001;
        save.worldProfileVersion = 0;
        WorldGenerationRules.UpgradeSave(save);
        save.worldDifficulty = WorldDifficulty.Standard;
        save.towerFloorRecords.Clear();
        save.tutorialCompleted = true;
        save.highestTowerFloor = Math.Max(5, save.highestTowerFloor);
        save.heroes.Clear(); save.partyHeroIds.Clear();
        for (int i = 0; i < 3; i++)
        {
            HeroInstance hero = ModularCharacterChecks.ReviewHero(i % 2 == 1);
            hero.instanceId += "-p22-" + i;
            hero.trust = hero.morale = hero.courage = hero.teamwork = 95;
            hero.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(hero); save.partyHeroIds.Add(hero.instanceId);
        }
        save.activeMission = null; save.missionInProgress = false;
        ui.inventory.NotifyProgressChanged();
        ui.StartupUI.DismissForAutomatedTest();
        yield return null; yield return null;
        CaptureSet(canvas, folder, "Nexus");

        ui.NavigationUI.Show(NexusPage.Heroes);
        yield return null;
        CaptureSet(canvas, folder, "Cartas");

        ui.NavigationUI.Show(NexusPage.Nexus);
        MethodInfo openSynthesis = typeof(NexusNavigationUI).GetMethod("OpenSynthesisTemple",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (openSynthesis == null) throw new InvalidOperationException("Câmara de síntese não encontrada.");
        openSynthesis.Invoke(ui.NavigationUI, null);
        yield return null;
        CaptureSet(canvas, folder, "Sintese");

        ui.NavigationUI.Show(NexusPage.Nexus);
        ui.Expedition.StartOrResume();
        yield return null; yield return null;
        MissionRun run = ui.Expedition.Run;
        ExpeditionArenaView arena = UnityEngine.Object.FindObjectOfType<ExpeditionArenaView>();
        if (run == null || arena == null) throw new InvalidOperationException("Combate de teste indisponível: " + ui.Expedition.LastMessage);
        CaptureSet(canvas, folder, "PopupMissao");
        Transform enter = canvas.transform.Find("ExpeditionScreen/MissionBriefingPopup/Enter");
        if (enter != null && enter.gameObject.activeInHierarchy) enter.GetComponent<Button>().onClick.Invoke();
        else ui.Expedition.AcceptBriefing();
        run.weather = MissionWeather.Sunny; run.timeOfDay = MissionTimeOfDay.Day;
        arena.Open(run, true);
        yield return null; yield return null;
        CaptureSet(canvas, folder, "CombateDia");
        run.weather = MissionWeather.Clear; run.timeOfDay = MissionTimeOfDay.Night;
        arena.Open(run, true);
        yield return null; yield return null;
        CaptureSet(canvas, folder, "CombateNoite");
        run.weather = MissionWeather.Rain; run.timeOfDay = MissionTimeOfDay.Day;
        arena.Open(run, true);
        yield return null; yield return null;
        CaptureSet(canvas, folder, "CombateChuva");
        File.WriteAllText(Path.Combine(folder, GameInput.TouchMode ? "layout-touch.csv" : "layout-desktop.csv"), issues.ToString());
        if (criticalLayoutIssues > 0) throw new InvalidOperationException("Sobreposição em controles: " + criticalLayoutIssues);
        Debug.Log("[V050 Visual PlayMode] Capturas simuladas: " + (GameInput.TouchMode ? "toque" : "desktop") + ".");
    }

    static void CaptureSet(Canvas canvas, string folder, string screen)
    {
        bool touch = GameInput.TouchMode;
        int[,] sizes = touch ? new[,] { { 2340, 1080 }, { 2556, 1179 }, { 2360, 1640 } } :
            new[,] { { 1280, 720 }, { 1366, 768 }, { 1920, 1080 }, { 1920, 1200 },
                { 2560, 1440 }, { 2520, 1080 }, { 3840, 2160 } };
        for (int i = 0; i < sizes.GetLength(0); i++)
        {
            int width = sizes[i, 0], height = sizes[i, 1];
            string label = screen + "-" + width + "x" + height + (touch ? "-TouchSim" : "-PC");
            Capture(canvas, Path.Combine(folder, label + ".png"), width, height);
        }
    }

    static void Capture(Canvas canvas, string path, int width, int height)
    {
        RenderMode previousMode = canvas.renderMode;
        Camera previousCamera = canvas.worldCamera;
        float previousDistance = canvas.planeDistance;
        RenderTexture previousTarget = RenderTexture.active;
        GameObject cameraObject = new GameObject("P22CaptureCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        RenderTexture target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        Texture2D frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer;
            camera.targetTexture = target;
            target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RecordLayout(canvas, Path.GetFileNameWithoutExtension(path));
            RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            frame.Apply(false, false);
            File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = previousMode;
            canvas.worldCamera = previousCamera;
            canvas.planeDistance = previousDistance;
            RenderTexture.active = previousTarget;
            target.Release();
            UnityEngine.Object.Destroy(target);
            UnityEngine.Object.Destroy(frame);
            UnityEngine.Object.Destroy(cameraObject);
        }
    }

    static void RecordLayout(Canvas canvas, string label)
    {
        foreach (Text text in canvas.GetComponentsInChildren<Text>(false))
        {
            if (string.IsNullOrWhiteSpace(text.text) || text.rectTransform.rect.width < 1) continue;
            int visible = text.cachedTextGenerator.characterCountVisible;
            if (visible + 1 < text.text.Length && !text.text.Contains("<"))
                issues.Append('"').Append(label).Append("\",\"").Append(text.name).Append("\",possible_truncation,\"")
                    .Append(visible).Append('/').Append(text.text.Length).AppendLine("\"");
        }
        Transform screen = canvas.transform.Find("ExpeditionScreen");
        if (screen == null || !screen.gameObject.activeInHierarchy) return;
        RecordOverlap(screen.Find("CameraMode"), screen.Find("RotateCamera"), label);
        RecordOverlap(screen.Find("SquadHeading"), screen.Find("SquadStatusPanel"), label);
        Transform popup = screen.Find("MissionBriefingPopup");
        if (popup != null) RecordOverlap(popup.Find("More"), popup.Find("Enter"), label);
    }

    static void RecordOverlap(Transform first, Transform second, string label)
    {
        if (first == null || second == null || !first.gameObject.activeInHierarchy || !second.gameObject.activeInHierarchy) return;
        Vector3[] a = new Vector3[4], b = new Vector3[4];
        ((RectTransform)first).GetWorldCorners(a); ((RectTransform)second).GetWorldCorners(b);
        if (Mathf.Min(a[2].x, b[2].x) > Mathf.Max(a[0].x, b[0].x) &&
            Mathf.Min(a[2].y, b[2].y) > Mathf.Max(a[0].y, b[0].y))
        {
            criticalLayoutIssues++;
            issues.Append('"').Append(label).Append("\",").Append(first.name).Append('/').Append(second.name)
                .AppendLine(",overlap,\"Controles sobrepostos\"");
        }
    }

    static void Finish(bool success, string message)
    {
        if (finished) return;
        finished = true;
        exitCode = success ? 0 : 1;
        if (!success) Debug.LogError("[V050 Visual PlayMode] " + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
