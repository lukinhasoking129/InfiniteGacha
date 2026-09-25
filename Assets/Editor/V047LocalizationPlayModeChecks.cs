using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V047LocalizationPlayModeChecks
{
    const string Active = "V047.Localization.Play.Active";
    static bool started, finished;
    static int exitCode;
    static double deadline;

    static V047LocalizationPlayModeChecks()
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
        deadline = EditorApplication.timeSinceStartup + 240;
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
        if (ui == null || ui.NavigationUI == null || ui.StartupUI == null) return;
        started = true;
        ui.StartCoroutine(Safe(CaptureAll(ui)));
    }

    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more;
            object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception exception) { Debug.LogException(exception); Finish(false, exception.Message); yield break; }
            if (!more) { Finish(true, "60 localization captures and layout diagnostics recorded"); yield break; }
            yield return next;
        }
    }

    static IEnumerator CaptureAll(GachaUI ui)
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/0.47.0/Captures"));
        Directory.CreateDirectory(root);
        layoutIssues.Length = 0;
        layoutIssues.AppendLine("capture,object,issue,detail");
        Canvas canvas = ui.gemsText.GetComponentInParent<Canvas>();
        string[] locales = { "pt-BR", "en", GameText.PseudoLocale };
        NexusPage[] pages = { NexusPage.Nexus, NexusPage.Altar, NexusPage.Heroes, NexusPage.Equipment,
            NexusPage.Party, NexusPage.Preparation, NexusPage.Mission, NexusPage.CombatShop };
        GameSaveData save = GameSaveService.Current;
        save.tutorialCompleted = true;
        save.highestTowerFloor = Math.Max(save.highestTowerFloor, 5);
        foreach (string locale in locales)
        {
            GameText.SetLocale(locale, false);
            ui.StartupUI.ShowForAutomatedTest(false);
            yield return null;
            Capture(canvas, Path.Combine(root, locale + "-title-16x9.png"), 1536, 864);
            Capture(canvas, Path.Combine(root, locale + "-title-21x9.png"), 2100, 900);
            ui.StartupUI.ShowForAutomatedTest(true);
            yield return null;
            Capture(canvas, Path.Combine(root, locale + "-settings-16x9.png"), 1536, 864);
            Capture(canvas, Path.Combine(root, locale + "-settings-21x9.png"), 2100, 900);
            ui.StartupUI.DismissForAutomatedTest();
            foreach (NexusPage page in pages)
            {
                ui.NavigationUI.Show(page);
                yield return null;
                LocalizedCanvas.Apply(canvas).Refresh(true);
                string label = locale + "-" + page.ToString().ToLowerInvariant();
                Capture(canvas, Path.Combine(root, label + "-16x9.png"), 1536, 864);
                Capture(canvas, Path.Combine(root, label + "-21x9.png"), 2100, 900);
            }
        }
        GameText.SetLocale("pt-BR", false);
        File.WriteAllText(Path.Combine(root, "layout-report.csv"), layoutIssues.ToString());
    }

    static readonly StringBuilder layoutIssues = new StringBuilder();

    static void Capture(Canvas canvas, string path, int width, int height)
    {
        RenderMode oldMode = canvas.renderMode;
        Camera oldCamera = canvas.worldCamera;
        float oldDistance = canvas.planeDistance;
        RenderTexture previous = RenderTexture.active;
        GameObject objectCamera = new GameObject("LocalizationCaptureCamera");
        Camera camera = objectCamera.AddComponent<Camera>();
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
            RecordLayout(canvas, Path.GetFileNameWithoutExtension(path));
            camera.Render();
            RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            frame.Apply(false, false);
            File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = oldMode;
            canvas.worldCamera = oldCamera;
            canvas.planeDistance = oldDistance;
            RenderTexture.active = previous;
            target.Release();
            UnityEngine.Object.Destroy(target);
            UnityEngine.Object.Destroy(frame);
            UnityEngine.Object.Destroy(objectCamera);
        }
    }

    static void RecordLayout(Canvas canvas, string capture)
    {
        var active = new List<Text>();
        bool titleCapture = capture.Contains("title");
        bool settingsCapture = capture.Contains("settings");
        Transform startup = canvas.transform.Find("StartupScreen");
        Transform settings = canvas.transform.Find("StartupScreen/SettingsPanel");
        foreach (Text label in canvas.GetComponentsInChildren<Text>(false))
        {
            if (string.IsNullOrWhiteSpace(label.text)) continue;
            if (titleCapture && (startup == null || !label.transform.IsChildOf(startup))) continue;
            if (settingsCapture && (settings == null || !label.transform.IsChildOf(settings))) continue;
            active.Add(label);
            int visible = label.cachedTextGenerator.characterCountVisible;
            if (visible < 0) continue;
            if (label.rectTransform.rect.width < 1 || label.rectTransform.rect.height < 1)
                Issue(capture, label.name, "zero_bounds", "text rectangle has no size");
            else if (visible + 1 < label.text.Length && !label.text.Contains("<"))
                Issue(capture, label.name, "possible_truncation", visible + "/" + label.text.Length);
        }
        if (!settingsCapture) return;
        for (int i = 0; i < active.Count; i++)
        {
            Text a = active[i];
            if (!a.transform.IsChildOf(settings)) continue;
            Rect ra = WorldRect(a.rectTransform);
            for (int j = i + 1; j < active.Count; j++)
            {
                Text b = active[j];
                if (!b.transform.IsChildOf(settings)) continue;
                Rect rb = WorldRect(b.rectTransform);
                float width = Mathf.Max(0, Mathf.Min(ra.xMax, rb.xMax) - Mathf.Max(ra.xMin, rb.xMin));
                float height = Mathf.Max(0, Mathf.Min(ra.yMax, rb.yMax) - Mathf.Max(ra.yMin, rb.yMin));
                if (width * height > Mathf.Min(ra.width * ra.height, rb.width * rb.height) * 0.25f)
                    Issue(capture, a.name + "/" + b.name, "possible_overlap", "label rectangles overlap");
            }
        }
    }

    static Rect WorldRect(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
    }

    static void Issue(string capture, string name, string kind, string detail)
    {
        layoutIssues.Append('"').Append(capture).Append("\",\"").Append(name.Replace("\"", "\"\""))
            .Append("\",\"").Append(kind).Append("\",\"").Append(detail).AppendLine("\"");
    }

    static void Finish(bool success, string message)
    {
        if (finished) return;
        finished = true;
        exitCode = success ? 0 : 1;
        Debug.Log("[V047 Localization PlayMode] " + (success ? "PASS" : "FAIL") + ": " + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
