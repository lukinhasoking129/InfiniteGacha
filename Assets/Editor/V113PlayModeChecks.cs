using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static partial class V113PlayModeChecks
{
    const string Active = "V113.Active", Report = "V113.Report", Arena = "V113.Arena";
    static IEnumerator work; static IDisposable store; static bool ended; static int checks, code;
    static double deadline; static string error;
    static string Folder => SessionState.GetString(Report, "Docs/0.113.0/Captures");
    static V113PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch() => Start(false);
    public static void RunArenaBatch() => Start(true);
    static void Start(bool arena)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Report, "Docs/0.113.0/" + (arena ? "Arena" : "Captures") + "/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active, true); SessionState.SetBool(Arena, arena); Subscribe();
        if (arena) EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        work = null; ended = false; checks = code = 0; error = null; deadline = EditorApplication.timeSinceStartup + 240;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string text, string trace, LogType type)
    { if (!ended && (type == LogType.Error || type == LogType.Exception)) error = text; }
    static void Tick()
    {
        if (ended && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Active); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return; }
        if (ended) return;
        if (error != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, error ?? "Fixture timeout"); return; }
        if (!EditorApplication.isPlaying) return;
        try
        {
            if (work == null)
            {
                bool arena = SessionState.GetBool(Arena, false); var ui = arena ? UnityEngine.Object.FindObjectOfType<GachaUI>() : null;
                if (arena && (ui?.StartupUI == null || ui.Expedition == null)) return;
                store = GameSaveService.OpenIsolatedValidationStore(); work = arena ? RunArena(ui) : RunGallery();
            }
            if (!work.MoveNext()) Finish(true, "Windows Editor, actual original meshes/URP/runtime adapter; not mobile/device certification.");
        }
        catch (Exception e) { Finish(false, e.ToString()); }
    }
    static void Check(bool condition, string reason) { checks++; if (!condition) throw new InvalidOperationException(reason); }
    static void Finish(bool success, string reason)
    {
        if (ended) return; ended = true; code = success ? 0 : 1;
        (work as IDisposable)?.Dispose(); work = null; store?.Dispose(); store = null;
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "/result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static IEnumerator Frame() { int frame = Time.frameCount; while (Time.frameCount == frame) yield return null; }
    static void Capture(Camera camera, string name, int width = 1280, int height = 720, bool jpeg = false)
    {
        var rt = WorldRenderTarget.Create(width, height, "Goblin113Capture"); var old = camera.targetTexture;
        var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
        try
        {
            camera.targetTexture = rt; camera.aspect = (float)width / height; camera.Render(); WorldTextureReadback.Into(rt, image);
            File.WriteAllBytes(Folder + "/" + name + (jpeg ? ".jpg" : ".png"), jpeg ? image.EncodeToJPG(90) : image.EncodeToPNG());
        }
        finally { camera.targetTexture = old; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(image); }
    }
    static IEnumerator RunGallery()
    {
        Directory.CreateDirectory(Folder); Directory.CreateDirectory(Folder + "/Frames");
        string unchanged = JsonUtility.ToJson(GameSaveService.Current); int cameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        int registry = GameRenderPipeline.RegisteredCameraCount; var quality = GameQualityProfile.Current;
        var root = new GameObject("V113DisposableGallery"); var metrics = new StringBuilder(); Material groundMaterial = null, gridMaterial = null; Mesh gridMesh = null;
        try
        {
            V105DomainChecks.Quality(GameQualityTier.Medium);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube); ground.layer = 29; ground.transform.SetParent(root.transform, false);
            ground.transform.localPosition = Vector3.down * .065f; ground.transform.localScale = new Vector3(60, .1f, 60);
            groundMaterial = new Material(GameRenderPipeline.Ground); groundMaterial.color = new Color(.32f, .35f, .38f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial; UnityEngine.Object.Destroy(ground.GetComponent<Collider>());
            CreateReferenceGrid(root.transform, out gridMesh, out gridMaterial);
            var cameraObject = new GameObject("V113Camera"); cameraObject.transform.SetParent(root.transform, false);
            var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false; camera.cullingMask = 1 << 29;
            camera.nearClipPlane = .03f; camera.farClipPlane = 100; camera.fieldOfView = 38;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.10f, .12f, .15f);
            GameRenderPipeline.ConfigureWorldCamera(camera, true); GameLightingRig.Attach(camera, root.transform, WorldLightPreset.Preview);
            var unit = V113DomainChecks.Sample(); var actorRoot = new GameObject("MovingActor"); actorRoot.transform.SetParent(root.transform, false);
            var watch = System.Diagnostics.Stopwatch.StartNew(); var avatar = ProceduralAvatarFactory.Build(unit, actorRoot.transform, 29); watch.Stop();
            metrics.AppendLine("Build CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3"));
            var motion = avatar.GetComponent<ProceduralAvatarMotion>(); motion.enabled = false;
            var view = avatar.GetComponentInChildren<MeshyCreatureView>(); var set = view.ApprovedSet;
            foreach (var lod in avatar.GetComponentsInChildren<LODGroup>(true)) lod.ForceLOD(0);
            Check(view != null && set != null && set.Ready, "Approved goblin unavailable");
            metrics.AppendLine(SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName);
            metrics.AppendLine("Original V106 mesh and shared materials, isolated scene, Medium URP. Not arena FPS or device performance.");
            yield return null;
            // Bake all clips/LODs on the actual runtime mesh; preserve prior LOD defects.
            var baked = new Mesh(); int evaluated = 0; float minY = float.PositiveInfinity, maxLowY = float.NegativeInfinity;
            try
            {
                foreach (var clip in new[] { set.idle, set.walk, set.run, set.swordSlash, set.hit, set.collapse })
                    for (int f = 0; f <= Mathf.RoundToInt(clip.length * 30); f++)
                    {
                        clip.SampleAnimation(view.gameObject, f / 30f);
                        float lowest = float.PositiveInfinity;
                        foreach (var renderer in view.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                        {
                            renderer.BakeMesh(baked); evaluated++;
                            foreach (var vertex in baked.vertices)
                            {
                                Check(!float.IsNaN(vertex.x) && !float.IsInfinity(vertex.y), "Nonfinite baked vertex");
                                lowest = Mathf.Min(lowest, renderer.transform.TransformPoint(vertex).y);
                            }
                        }
                        minY = Mathf.Min(minY, lowest); maxLowY = Mathf.Max(maxLowY, lowest);
                    }
            }
            finally { UnityEngine.Object.DestroyImmediate(baked); }
            metrics.AppendLine("Baked LOD poses=" + evaluated + "; minimum ground y=" + minY + "; highest per-pose lowest y=" + maxLowY);
            Check(minY > -.03f && maxLowY < .06f, "Ground contact differs from approved flat reference");
            motion.Apply(unit, 0); float clock = 0; int frameNumber = 0, nodes = avatar.GetComponentsInChildren<Transform>(true).Length;
            var timeline = new StringBuilder("frame,clock,segment,motion,clipTime\n");
            string[] segments = { "Idle", "Walk", "Run", "Idle", "SwordSlash", "Hit", "Collapse", "Hand", "SideWalk" };
            int[] frames = { 48, 80, 44, 12, 32, 22, 56, 40, 80 };
            var renderWatch = System.Diagnostics.Stopwatch.StartNew();
            for (int segment = 0; segment < segments.Length; segment++)
            {
                string label = segments[segment]; unit.hp = 100; unit.attackEffect = unit.flash = unit.windup = 0; unit.pendingTargetId = null;
                for (int f = 0; f < frames[segment]; f++)
                {
                    clock += 1f / 24;
                    // Original kit faces local -Z, as RotationForMovement documents.
                    // No facing rotation is applied in this fixed-camera gallery.
                    if (label == "Walk" || label == "SideWalk") actorRoot.transform.position += Vector3.back * (set.walkCycleDistance / set.walk.length / 24);
                    if (label == "Run") actorRoot.transform.position += Vector3.back * (set.runCycleDistance / set.run.length / 24);
                    if (label == "SwordSlash")
                    {
                        if (f < 11) { unit.pendingTargetId = "isolated-target"; unit.windup = .45f - f / 24f; }
                        else { unit.pendingTargetId = null; unit.windup = 0; unit.attackEffect = f == 11 ? .18f : 0; }
                    }
                    if (label == "Hit") unit.flash = f == 0 ? .16f : 0;
                    if (label == "Collapse") unit.hp = 0;
                    string before = JsonUtility.ToJson(unit); motion.Apply(unit, clock);
                    Check(before == JsonUtility.ToJson(unit), "Capture sampling modifies combat unit");
                    Vector3 origin = actorRoot.transform.position;
                    if (label == "Hand")
                    {
                        Vector3 hand = view.Bone("Bone_017").position;
                        camera.transform.position = hand + new Vector3(-.50f, .35f, -.85f); camera.transform.LookAt(hand + Vector3.up * .03f); camera.fieldOfView = 34;
                    }
                    else
                    {
                        camera.fieldOfView = 38; bool side = label == "SideWalk";
                        camera.transform.position = origin + (side ? new Vector3(3.4f, 1.7f, 0) : new Vector3(-2.5f, 2.0f, -3.5f));
                        camera.transform.LookAt(origin + Vector3.up * .65f);
                    }
                    Capture(camera, "Frames/" + frameNumber.ToString("00000"), jpeg: true);
                    timeline.AppendLine(frameNumber + "," + clock.ToString("F4", System.Globalization.CultureInfo.InvariantCulture) + "," + label + "," + view.CurrentMotion + "," + view.AnimationTime.ToString("F4", System.Globalization.CultureInfo.InvariantCulture));
                    if (f == frames[segment] / 2) Capture(camera, label + "-Unity", 1920, 1080);
                    frameNumber++;
                    var next = Frame(); while (next.MoveNext()) yield return null;
                }
            }
            renderWatch.Stop(); metrics.AppendLine("Captured actual frames=" + frameNumber + "; render/readback wall ms=" + renderWatch.Elapsed.TotalMilliseconds + "; intended fps=24; NOT real-time playback FPS");
            Check(nodes == avatar.GetComponentsInChildren<Transform>(true).Length, "Playback hierarchy growth");
            foreach (int lodIndex in new[] { 0, 1, 2 })
            {
                foreach (var lod in avatar.GetComponentsInChildren<LODGroup>(true)) lod.ForceLOD(lodIndex);
                Capture(camera, "Original-LOD" + lodIndex, 1280, 720);
            }
            File.WriteAllText(Folder + "/timeline.csv", timeline.ToString());
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
            Check(unchanged == JsonUtility.ToJson(GameSaveService.Current), "Gallery changes campaign/RNG");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
            if (groundMaterial != null) UnityEngine.Object.DestroyImmediate(groundMaterial);
            if (gridMaterial != null) UnityEngine.Object.DestroyImmediate(gridMaterial);
            if (gridMesh != null) UnityEngine.Object.DestroyImmediate(gridMesh);
            V105DomainChecks.Quality(quality);
        }
        yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras, "Camera leak");
        Check(GameRenderPipeline.RegisteredCameraCount == registry, "Camera registry leak");
    }
    static void CreateReferenceGrid(Transform parent, out Mesh mesh, out Material material)
    {
        var vertices = new System.Collections.Generic.List<Vector3>(); var triangles = new System.Collections.Generic.List<int>();
        for (int i = -30; i <= 30; i++)
            for (int direction = 0; direction < 2; direction++)
            {
                int n = vertices.Count;
                var quad = new[] { new Vector3(i - .004f, -.013f, -30), new Vector3(i + .004f, -.013f, -30),
                    new Vector3(i + .004f, -.013f, 30), new Vector3(i - .004f, -.013f, 30) };
                foreach (var p in quad) vertices.Add(direction == 0 ? p : new Vector3(p.z, p.y, p.x));
                triangles.AddRange(new[] { n, n + 2, n + 1, n, n + 3, n + 2 });
            }
        mesh = new Mesh { name = "V113DisposableReferenceGrid" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateBounds();
        material = new Material(Shader.Find("Universal Render Pipeline/Unlit")); material.SetColor("_BaseColor", new Color(.18f, .20f, .22f)); material.SetFloat("_Cull", 0);
        var grid = new GameObject("ReferenceGrid", typeof(MeshFilter), typeof(MeshRenderer)); grid.layer = 29; grid.transform.SetParent(parent, false);
        grid.GetComponent<MeshFilter>().sharedMesh = mesh; grid.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
