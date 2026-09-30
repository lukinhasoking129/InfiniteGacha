using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V062PlayModeChecks
{
    const string Flag = "V062.Play.Active";
    static bool started, finished;
    static int checks, code;
    static string error;
    static double deadline;
    static Canvas canvas;
    static V062PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }

    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation flag required");
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        SessionState.SetBool(Flag, true); Subscribe(); EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        started = finished = false; checks = 0; error = null; deadline = EditorApplication.timeSinceStartup + 300;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) error = message; }
    static void Check(bool condition, string message) { checks++; if (!condition) throw new InvalidOperationException(message); }

    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (!finished && (error != null || EditorApplication.timeSinceStartup > deadline))
        { Finish(false, error ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }

    static IEnumerator Safe(IEnumerator work)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception exception) { Debug.LogException(exception); Finish(false, exception.Message); yield break; }
            if (!more) { Finish(true, "Feitos permanentes, toque e capturas"); yield break; }
            yield return next;
        }
    }

    static IEnumerator Run(GachaUI ui)
    {
        var save = V061DomainChecks.Fixture(6);
        save.featRulesVersion = FeatRules.CurrentVersion;
        HeroInstance hero = save.heroes[0];
        hero.feats = new System.Collections.Generic.List<FeatProgress>();
        hero.equippedTitleIds = new System.Collections.Generic.List<string>();
        FeatRules.Record(save, hero, "kill:Goblins", 5, 100);
        V058ManualScene.Inject(ui, save);
        canvas = ui.gemsText.GetComponentInParent<Canvas>();
        ui.NavigationUI.Show(NexusPage.Heroes);
        yield return null;
        HeroPreviewPanel preview = HeroPreviewPanel.Instance;
        Check(preview != null, "Hero detail modal missing");
        preview.Show(hero);
        yield return new WaitForSecondsRealtime(.2f);
        Click(preview.panelRoot.transform.Find("OpenFeats").GetComponent<Button>());
        yield return null;
        Transform root = preview.panelRoot.transform.Find("HeroFeatsPanel");
        Check(root != null && root.gameObject.activeSelf, "Feats tab did not open");
        Check(!preview.panelRoot.transform.Find("OpenFeats").gameObject.activeSelf &&
            !preview.panelRoot.transform.Find("RarityAccent").gameObject.activeSelf,
            "Underlying hero detail controls remain visible above the feats tab");
        Transform entries = root.Find("Viewport/Entries");
        Check(entries != null && entries.childCount >= 30, "Catalog not visible in hero tab");
        Check(entries.Find("Feat_goblin_hunter/Equip") == null, "Obsolete equip action remains");
        Check(entries.Find("Feat_goblin_hunter/Status").GetComponent<Text>().text == "ATIVO PERMANENTEMENTE",
            "Unlocked passive status missing");
        Check(entries.Find("Feat_bandit_hunter/Status").GetComponent<Text>().text.Contains("BLOQUEADO"),
            "Locked/progress status missing");
        Check(hero.equippedTitleIds.Count == 0 && FeatRules.ActiveTitleCount(save, hero) == 1,
            "Passive title requires manual selection");
        foreach (Vector2Int resolution in new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080),
            new Vector2Int(2340, 1080) })
        {
            Capture("HeroFeats-" + (GameInput.TouchMode ? "TouchSim" : "PC"), resolution.x, resolution.y, root);
            yield return null;
        }
        Click(root.Find("Heading/Close").GetComponent<Button>());
        Check(!root.gameObject.activeSelf, "Back button did not close feats tab");
        Check(preview.panelRoot.transform.Find("OpenFeats").gameObject.activeSelf,
            "Hero detail controls did not return after closing feats");
        HeroSkillNoticeView notice = ui.GetComponent<HeroSkillNoticeView>();
        Check(notice != null, "Skill awakening notice presenter missing");
        int noticesBefore = notice.NoticesShown;
        for (int seed = 1; seed <= 600 && notice.NoticesShown == noticesBefore; seed++)
            FeatRules.Record(save, hero, "situation:nearDeath", 1, seed);
        Check(notice.NoticesShown > noticesBefore && notice.LastNotice.Contains(hero.displayName),
            "Feat awakening did not reach the on-screen notice");
        Capture("AwakeningNotice-" + (GameInput.TouchMode ? "TouchSim" : "PC"), 1920, 1080, null);
        Directory.CreateDirectory("Docs/" + GachaUI.UiVersion);
        File.WriteAllText("Docs/" + GachaUI.UiVersion + "/playmode-" + (GameInput.TouchMode ? "touch" : "pc") + ".txt",
            "PASS " + checks + "\nHero detail > permanent feats > close. Touch mode is simulated, not device validation.\n");
    }

    static void Click(Button button)
    {
        Check(button != null && button.interactable, "Missing interactive button");
        Canvas.ForceUpdateCanvases();
        Canvas owner = button.GetComponentInParent<Canvas>().rootCanvas;
        Vector2 position = RectTransformUtility.WorldToScreenPoint(owner.worldCamera,
            button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
        var pointer = new PointerEventData(EventSystem.current) { position = position,
            pointerId = GameInput.TouchMode ? 0 : -1, button = PointerEventData.InputButton.Left };
        var hits = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject,
            "Button blocked by overlay: " + button.name);
        ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
    }

    static void Capture(string name, int width, int height, Transform panel)
    {
        string folder = "Docs/" + GachaUI.UiVersion + "/Captures"; Directory.CreateDirectory(folder);
        RenderMode mode = canvas.renderMode; Camera oldCamera = canvas.worldCamera; float distance = canvas.planeDistance;
        RenderTexture previous = RenderTexture.active;
        GameObject objectRoot = new GameObject("FeatCaptureCamera"); Camera camera = objectRoot.AddComponent<Camera>();
        RenderTexture target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            foreach (Button button in panel == null ? Array.Empty<Button>() : panel.GetComponentsInChildren<Button>())
            {
                Rect rect = ((RectTransform)button.transform).rect;
                Check(rect.width >= 48 && rect.height >= 48, "Touch target below 48: " + button.name);
            }
            RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
            File.WriteAllBytes(folder + "/" + name + "-" + width + "x" + height + ".png", image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = oldCamera; canvas.planeDistance = distance;
            Canvas.ForceUpdateCanvases(); RenderTexture.active = previous; target.Release();
            UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(objectRoot);
        }
    }

    static void Finish(bool success, string reason)
    { if (finished) return; finished = true; code = success ? 0 : 1;
        Debug.Log("V062_PLAYMODE_" + (success ? "PASS " : "FAIL ") + reason); EditorApplication.isPlaying = false; }
}
