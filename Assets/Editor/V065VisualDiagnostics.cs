using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Bounded baseline: the real altar and two previews, without crowd benchmarks.
[InitializeOnLoad]
public static class V065VisualDiagnostics
{
    const string Flag = "V065.Baseline";
    static bool started, done;
    static double deadline;
    static int code;
    static V065VisualDiagnostics() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBaselineBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation isolation required");
        SessionState.SetBool(Flag, true);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    { started = done = false; deadline = EditorApplication.timeSinceStartup + 160; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
    static void Tick()
    {
        if (done && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(1); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null || ui.NavigationUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (true)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(1); yield break; }
            if (!more) { Finish(0); yield break; } yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var folder = Path.GetFullPath("Docs/0.65.0/Baseline-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")); Directory.CreateDirectory(folder);
        var save = GameSaveService.Current; save.tutorialCompleted = true;
        ui.StartupUI.DismissForAutomatedTest(); ui.NavigationUI.Show(NexusPage.Altar);
        var canvas = ui.gemsText.GetComponentInParent<Canvas>();
        yield return null; yield return null;
        Capture(canvas, Path.Combine(folder, "Altar.png")); Dump(folder, "Altar");
        CaptureBackground(Path.Combine(folder, "SceneBackground.png"));
        foreach (int stars in new[] { 1, 5 })
        {
            var hero = ModularCharacterChecks.ReviewHero(stars == 5); hero.starGrade = stars; hero.instanceId = "v065-baseline-" + stars;
            ui.Ceremony.ManualClock = true; ui.Ceremony.Begin(new[] { hero }); ui.Ceremony.Evaluate(.65f);
            yield return null; yield return null;
            Capture(canvas, Path.Combine(folder, "Hero-" + stars + ".png")); Dump(folder, "Hero-" + stars); ui.Ceremony.Close();
        }
        Debug.Log("V065 baseline captured: " + folder);
    }
    static void Dump(string folder, string name)
    {
        var report = new StringBuilder("renderer_or_graphic,material,shader,supported,pipeline_tag\n");
        foreach (var r in UnityEngine.Object.FindObjectsOfType<Renderer>()) foreach (var m in r.sharedMaterials) Append(report, r.name, m);
        foreach (var g in UnityEngine.Object.FindObjectsOfType<Graphic>()) Append(report, g.name, g.materialForRendering);
        File.WriteAllText(Path.Combine(folder, name + "-materials.csv"), report.ToString());
        var cameras = new StringBuilder("URP=" + GameRenderPipeline.IsUrp + "\n");
        foreach (var c in UnityEngine.Object.FindObjectsOfType<Camera>()) cameras.AppendLine(c.name + " clear=" + c.clearFlags + " bg=" + c.backgroundColor + " target=" + c.targetTexture);
        File.WriteAllText(Path.Combine(folder, name + "-cameras.txt"), cameras.ToString());
    }
    static void Append(StringBuilder b, string owner, Material m)
    { var s = m == null ? null : m.shader; b.AppendLine(owner + "," + (m == null ? "NULL" : m.name) + "," + (s == null ? "NULL" : s.name) + "," + (s != null && s.isSupported) + "," + (m == null ? "" : m.GetTag("RenderPipeline", false))); }
    static void CaptureBackground(string path)
    {
        var camera = Camera.main; if (camera == null) return;
        var prior = camera.targetTexture; var active = RenderTexture.active;
        var target = new RenderTexture(1366, 768, 24); var image = new Texture2D(1366, 768, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target; target.Create(); camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 1366, 768), 0, 0); image.Apply(); File.WriteAllBytes(path, image.EncodeToPNG());
            int pink = 0; foreach (var p in image.GetPixels32()) if (p.r > 230 && p.b > 230 && p.g < 35) pink++;
            File.WriteAllText(path + ".txt", "Magenta pixels=" + pink + " / " + (1366 * 768));
        }
        finally { camera.targetTexture = prior; RenderTexture.active = active; target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); }
    }
    public static void Capture(Canvas canvas, string path)
    {
        var mode = canvas.renderMode; var prior = canvas.worldCamera; float distance = canvas.planeDistance; var active = RenderTexture.active;
        var node = new GameObject("V065Capture"); var camera = node.AddComponent<Camera>();
        var target = new RenderTexture(1366, 768, 24); var image = new Texture2D(1366, 768, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.targetTexture = target; camera.cullingMask = 1 << canvas.gameObject.layer; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 1366, 768), 0, 0); image.Apply(); File.WriteAllBytes(path, image.EncodeToPNG());
            int magenta = 0; foreach (var pixel in image.GetPixels32()) if (pixel.r > 230 && pixel.b > 230 && pixel.g < 35) magenta++;
            File.WriteAllText(path + ".txt", "Magenta pixels=" + magenta + " / " + (1366 * 768));
        }
        finally
        { canvas.renderMode = mode; canvas.worldCamera = prior; canvas.planeDistance = distance; RenderTexture.active = active; target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(node); }
    }
    static void Finish(int result) { if (done) return; done = true; code = result; if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode(); }
}
