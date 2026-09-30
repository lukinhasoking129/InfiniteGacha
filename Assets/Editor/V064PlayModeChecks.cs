using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Isolated real uGUI slice: no crowd, world generation or benchmark load.
[InitializeOnLoad]
public static class V064PlayModeChecks
{
    const string Flag = "V064.Play.Active";
    static bool started, finished;
    static int code, checks;
    static double deadline;
    static string failure;
    static V064PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation required");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool(Flag, true); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; failure = null; checks = 0; deadline = EditorApplication.timeSinceStartup + 180;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) failure = message; }
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (!finished && (failure != null || EditorApplication.timeSinceStartup > deadline))
        { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        started = true;
        new GameObject("IsolatedFeatRunner").AddComponent<V064CoroutineHost>().StartCoroutine(Safe(Run()));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Permanent feats / mouse and touch / isolated UI captures"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run()
    {
        var save = V061DomainChecks.Fixture(6); save.featRulesVersion = 2;
        HeroInstance hero = save.heroes[0]; hero.displayName = "Veterana de teste";
        hero.feats.Clear(); hero.equippedTitleIds.Clear(); save.accountFeats.Clear();
        hero.feats.Add(new FeatProgress { id = "goblin_hunter", count = 5, unlocked = true });
        hero.feats.Add(new FeatProgress { id = "dragon_slayer", count = 1, unlocked = true });
        hero.feats.Add(new FeatProgress { id = "bandit_hunter", count = 2 });
        GameText.SetLocale("pt-BR", false);
        var canvas = new GameObject("FeatCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
        var modal = new GameObject("Modal", typeof(RectTransform)).GetComponent<RectTransform>(); modal.SetParent(canvas.transform, false);
        modal.anchorMin = Vector2.zero; modal.anchorMax = Vector2.one; modal.offsetMin = modal.offsetMax = Vector2.zero;
        var underlying = new GameObject("UnderlyingDetail", typeof(RectTransform)); underlying.transform.SetParent(modal, false);
        if (EventSystem.current == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        foreach (string locale in new[] { "pt-BR", "en", "qps-ploc" })
        {
            GameText.SetLocale(locale, false);
            HeroFeatsPanel.Show(hero, save, modal, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            yield return null;
            Transform root = modal.Find("HeroFeatsPanel");
            Check(root != null && !underlying.activeSelf, "Underlying modal leaked through");
            Check(root.GetComponentsInChildren<Button>().Length == 1, "Equip/unequip actions remain");
            Check(root.Find("Viewport/Entries").childCount == 30, "Catalog missing");
            Check(root.Find("Viewport/Entries/Feat_dragon_slayer/Status").GetComponent<Text>().text == GameText.Get("feats.active"), "Permanent status missing");
            foreach (Vector2Int size in new[] { new Vector2Int(1366, 768), new Vector2Int(1920, 1080), new Vector2Int(2340, 1080) })
            { yield return Capture(canvas, root, locale, size); }
            Button close = root.Find("Heading/Close").GetComponent<Button>();
            foreach (int pointerId in new[] { -1, 0 })
            {
                if (!root.gameObject.activeSelf) HeroFeatsPanel.Show(hero, save, modal, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
                yield return null;
                root = modal.Find("HeroFeatsPanel"); close = root.Find("Heading/Close").GetComponent<Button>();
                Canvas.ForceUpdateCanvases();
                Vector2 point = RectTransformUtility.WorldToScreenPoint(null, close.transform.TransformPoint(((RectTransform)close.transform).rect.center));
                var pointer = new PointerEventData(EventSystem.current) { position = point, pointerId = pointerId, button = PointerEventData.InputButton.Left };
                var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
                Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == close.gameObject, "Back button occluded");
                ExecuteEvents.Execute(close.gameObject, pointer, ExecuteEvents.pointerClickHandler);
                Check(!root.gameObject.activeSelf && underlying.activeSelf, "Back did not restore detail modal");
            }
        }
        GameText.SetLocale("pt-BR", false);
        File.WriteAllText("Docs/0.64.0/ui-checks.txt", "PASS " + checks + "\nIsolated real uGUI; 3 locales x 3 resolutions; mouse/touch pointer simulation. Not mobile-device certification.\n");
    }
    static IEnumerator Capture(Canvas canvas, Transform root, string locale, Vector2Int size)
    {
        Directory.CreateDirectory("Docs/0.64.0/Captures/Verified");
        var cameraRoot = new GameObject("UICaptureCamera"); var camera = cameraRoot.AddComponent<Camera>();
        var target = new RenderTexture(size.x, size.y, 24); var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        RenderTexture previous = RenderTexture.active;
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            // Allow the dynamic font atlas/mesh rebuild to settle at the new
            // render-target size before sampling pixels (not just text bounds).
            yield return null;
            foreach (Text text in root.GetComponentsInChildren<Text>()) text.SetAllDirty();
            Canvas.ForceUpdateCanvases();
            yield return null;
            Canvas.ForceUpdateCanvases(); camera.Render();
            foreach (Text text in root.GetComponentsInChildren<Text>())
            {
                RectTransform rect = text.rectTransform;
                Check(rect.rect.width > 0 && rect.rect.height > 0, "Empty label " + text.name);
                var settings = text.GetGenerationSettings(rect.rect.size);
                float preferred = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, settings) / text.pixelsPerUnit;
                Check(preferred <= rect.rect.height + 2, "Label truncated: " + text.transform.parent.name + "/" + text.name);
            }
            Button close = root.Find("Heading/Close").GetComponent<Button>();
            Check(((RectTransform)close.transform).rect.height >= 48 && ((RectTransform)close.transform).rect.width >= 48, "Touch target below 48");
            RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0); image.Apply();
            File.WriteAllBytes("Docs/0.64.0/Captures/Verified/Feitos-" + locale + "-" + size.x + "x" + size.y + ".png", image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.worldCamera = null; RenderTexture.active = previous;
            target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(cameraRoot);
        }
    }
    static void Finish(bool pass, string reason)
    { if (finished) return; finished = true; code = pass ? 0 : 1; Debug.Log("V064_UI_" + (pass ? "PASS " : "FAIL ") + reason); EditorApplication.isPlaying = false; }
}
public sealed class V064CoroutineHost : MonoBehaviour { }
