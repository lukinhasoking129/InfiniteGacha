using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V052PlayModeChecks
{
    static void CaptureAudioSet(Canvas canvas, string folder, string locale)
    {
        int[,] sizes = { { 1280, 720 }, { 1920, 1080 }, { 2520, 1080 }, { 2340, 1080 }, { 2556, 1179 }, { 2360, 1640 } };
        for (int i = 0; i < sizes.GetLength(0); i++) CaptureAudio(canvas, folder + "/Audio-" + locale + "-" + sizes[i, 0] + "x" + sizes[i, 1] + ".png", sizes[i, 0], sizes[i, 1], true);
    }
    static void CaptureAudio(Canvas canvas, string path, int width, int height, bool audit)
    {
        var mode = canvas.renderMode; Camera prior = canvas.worldCamera; float distance = canvas.planeDistance;
        RenderTexture previous = RenderTexture.active; var go = new GameObject("P12Capture"); var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24); var frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black; camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render(); if (audit) AuditAudio(canvas, path);
            RenderTexture.active = target; frame.ReadPixels(new Rect(0, 0, width, height), 0, 0); frame.Apply(); File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally { canvas.renderMode = mode; canvas.worldCamera = prior; canvas.planeDistance = distance; RenderTexture.active = previous; target.Release(); Object.Destroy(target); Object.Destroy(frame); Object.Destroy(go); }
    }
    static void AuditAudio(Canvas canvas, string path)
    {
        Transform panel = canvas.transform.Find("StartupScreen/SettingsPanel/AudioPanel"); Assert(panel != null, "Audio panel missing");
        Assert(panel.GetComponent<Image>().color.a == 1, "Audio modal must be opaque");
        foreach (Transform sibling in panel.parent)
            if (sibling != panel && sibling.GetComponentInChildren<Selectable>(false) != null)
                Assert(!sibling.gameObject.activeInHierarchy, "Underlying settings control leaked into audio modal");
        foreach (var text in panel.GetComponentsInChildren<Text>(false))
            if (!string.IsNullOrWhiteSpace(text.text)) Assert(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Audio text truncated: " + text.name + " " + path);
        var sliders = panel.GetComponentsInChildren<Slider>();
        Vector3[] a = new Vector3[4], b = new Vector3[4];
        for (int i = 1; i < sliders.Length; i++)
        {
            ((RectTransform)sliders[i - 1].transform).GetWorldCorners(a); ((RectTransform)sliders[i].transform).GetWorldCorners(b);
            Assert(b[2].y <= a[0].y + 1, "Overlapping audio sliders");
        }
    }
    static void AuditReactions(Canvas canvas)
    {
        Canvas.ForceUpdateCanvases();
        Transform reactions = canvas.transform.Find("HeroReactions");
        Transform dock = canvas.transform.Find("ExpeditionScreen/CommandDockPanel");
        Assert(reactions != null && dock != null && dock.gameObject.activeInHierarchy, "Reaction/dock audit fixture missing");
        Assert(reactions.GetComponent<Canvas>().sortingOrder > dock.GetComponentInParent<Canvas>().sortingOrder, "Combat canvas hides reactions");
        Assert(reactions.gameObject.layer == canvas.gameObject.layer, "Reaction canvas excluded by UI camera culling mask");
        Assert(!canvas.transform.Find("ExpeditionScreen/MissionBriefingPopup").gameObject.activeSelf, "Briefing covers combat reaction capture");
        Vector3[] a = new Vector3[4], b = new Vector3[4];
        ((RectTransform)dock).GetWorldCorners(a);
        foreach (Transform reaction in reactions)
        {
            Assert(reaction.gameObject.activeInHierarchy, "Combat reaction not visible");
            ((RectTransform)reaction).GetWorldCorners(b);
            Assert(b[0].y >= a[2].y, "Reaction overlaps combat commands");
            var text = reaction.GetComponentInChildren<Text>();
            Assert(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Reaction text truncated");
        }
    }
}
