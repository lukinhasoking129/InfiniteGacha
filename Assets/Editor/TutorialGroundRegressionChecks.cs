using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Uses only temporary campaign data; never loads or writes the player's save.
[InitializeOnLoad]
public static class TutorialGroundRegressionChecks
{
    const string Key = "InfiniteGacha.TutorialGroundCheck";
    static ExpeditionArenaView arena;
    static GameObject host;
    static MissionRun liveRun;
    static int stage;
    static double deadline;
    static TutorialGroundRegressionChecks()
    {
        if (SessionState.GetBool(Key, false))
        { deadline = EditorApplication.timeSinceStartup + 150; EditorApplication.update += Tick; }
    }

    public static void RunBaseline() { Run(true); }
    public static void RunBatch() { Run(false); }
    static void Run(bool baseline)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required.");
        SessionState.SetBool(Key + ".Baseline", baseline);
        try { CheckCombat(baseline); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        SessionState.SetBool(Key, true);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        deadline = EditorApplication.timeSinceStartup + 150;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
        EditorApplication.EnterPlaymode();
    }

    static void CheckCombat(bool baseline)
    {
        int victories = 0;
        for (int seed = 1; seed <= 32; seed++)
        {
            var save = new GameSaveData { worldSeed = seed * 7919 };
            TutorialRules.InitializeNewSave(save);
            MissionRun run = TutorialRules.CreateMission(save);
            for (int tick = 0; tick < 2400 && run.phase == MissionPhase.Active; tick++)
                MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
            if (run.phase == MissionPhase.Victory) victories++;
            Debug.Log($"[Tutorial regression] seed={seed} phase={run.phase} time={run.elapsed:F1} damage={run.heroes[0].damageDealt} taken={run.heroes[0].damageTaken} hp={run.heroes[0].hp}");
            if (!baseline && (run.heroes[0].damageDealt <= 0 || run.phase == MissionPhase.Active))
                throw new Exception("Tutorial did not resolve or hero never dealt damage, seed " + seed);
        }
        Debug.Log($"[Tutorial regression] victories={victories}/32");
        if (!baseline && victories < 30) throw new Exception("Starting tutorial is not reliably winnable.");
        if (baseline) return;
        // A manual sword strike must connect despite tutorial smoke. A fresh
        // run and its serialized checkpoint must produce the same result.
        var manualSave = new GameSaveData { worldSeed = 7919 };
        TutorialRules.InitializeNewSave(manualSave);
        MissionRun manual = TutorialRules.CreateMission(manualSave);
        var hero = manual.heroes[0];
        hero.x = hero.z = 0;
        manual.enemies.RemoveRange(1, manual.enemies.Count - 1);
        var enemy = manual.enemies[0];
        enemy.x = 1.15f; enemy.z = 0; enemy.attackCooldown = 2;
        var restored = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(manual));
        int before = enemy.hp;
        MissionSimulation.Step(manual, .05f, 0, 0, true, false, false);
        MissionSimulation.Step(restored, .05f, 0, 0, true, false, false);
        if (before - enemy.hp < 2 || enemy.hp != restored.enemies[0].hp)
            throw new Exception("Manual tutorial attack/checkpoint regression.");
        // Broken/unarmed attacks also remain outside the body separation
        // radius. Their lower damage must not turn into an unreachable target.
        hero.weaponBroken = hero.fightingUnarmed = true;
        hero.attackCooldown = 0; enemy.x = 1.06f; before = enemy.hp;
        MissionSimulation.Step(manual, .05f, 0, 0, true, false, false);
        if (enemy.hp >= before) throw new Exception("Broken-weapon reach fell inside body separation.");
        Debug.Log("[Tutorial regression] manual + serialized checkpoint + broken weapon PASSOU.");
    }

    static void Tick()
    {
        if (!SessionState.GetBool(Key, false)) return;
        if (EditorApplication.timeSinceStartup > deadline) { Finish(2); return; }
        if (!EditorApplication.isPlaying) return;
        try
        {
            if (arena == null)
            {
                host = new GameObject("RegressionHost");
                var controller = host.AddComponent<ExpeditionController>();
                controller.enabled = false;
                var canvas = new GameObject("RegressionCanvas").AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                arena = host.AddComponent<ExpeditionArenaView>();
                arena.Initialize(controller, canvas, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            }
            if (stage >= 14)
            {
                if (SessionState.GetBool(Key + ".Baseline", false)) { Finish(0); return; }
                if (liveRun == null)
                {
                    var save = new GameSaveData { worldSeed = 771 };
                    TutorialRules.InitializeNewSave(save);
                    liveRun = TutorialRules.CreateMission(save);
                    liveRun.briefingAcknowledged = true;
                    arena.Open(liveRun, false);
                    return;
                }
                for (int i = 0; i < 10 && liveRun.phase == MissionPhase.Active; i++)
                    MissionSimulation.Step(liveRun, .05f, 0, 0, false, false, true);
                arena.RenderState(liveRun, false);
                if (liveRun.phase == MissionPhase.Active && liveRun.elapsed < 90) return;
                if (liveRun.phase != MissionPhase.Victory || liveRun.heroes[0].damageDealt <= 0)
                    throw new Exception("Real NavMesh tutorial failed: " + liveRun.phase + ", damage " + liveRun.heroes[0].damageDealt);
                Debug.Log($"[Tutorial ground regression] PASSOU: 32 tutorials, manual/checkpoint, 7 GPU floors; live NavMesh victory in {liveRun.elapsed:F1}s, damage {liveRun.heroes[0].damageDealt}.");
                Finish(0); return;
            }
            BattlefieldType biome = (BattlefieldType)(stage / 2);
            if (stage % 2 == 0)
            {
                var save = new GameSaveData { worldSeed = 771 };
                TutorialRules.InitializeNewSave(save);
                var run = TutorialRules.CreateMission(save);
                run.battlefield = biome;
                run.briefingAcknowledged = true;
                arena.Open(run, true);
            }
            else
            {
                string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/ground-regression"));
                Directory.CreateDirectory(output);
                if (!arena.CaptureFrame(Path.Combine(output, biome + ".png"))) throw new Exception("Empty arena capture: " + biome);
                if (!SessionState.GetBool(Key + ".Baseline", false)) CheckRenderedTiling(output, biome);
                Debug.Log("[Ground regression] " + biome + " " + arena.Describe());
            }
            stage++;
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }

    static void CheckRenderedTiling(string output, BattlefieldType biome)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var world = (GameObject)typeof(ExpeditionArenaView).GetField("world", flags).GetValue(arena);
        var ground = (GameObject)typeof(ExpeditionArenaView).GetField("floorArtworkSurface", flags).GetValue(arena);
        var camera = (Camera)typeof(ExpeditionArenaView).GetField("arenaCamera", flags).GetValue(arena);
        var renderers = world.GetComponentsInChildren<Renderer>();
        var enabled = new bool[renderers.Length];
        Vector3 position = camera.transform.position; Quaternion rotation = camera.transform.rotation;
        bool orthographic = camera.orthographic; float size = camera.orthographicSize;
        var post = camera.GetComponent<AnimePostProcess>();
        bool postEnabled = post != null && post.enabled;
        var urp = camera.GetComponent<UniversalAdditionalCameraData>();
        bool urpPostEnabled = urp != null && urp.renderPostProcessing;
        RenderTexture previous = RenderTexture.active;
        var image = new Texture2D(1024, 640, TextureFormat.RGB24, false);
        Material material = ground.GetComponent<Renderer>().sharedMaterial;
        bool stochastic = material.HasProperty("_StochasticTiling");
        float originalTiling = stochastic ? material.GetFloat("_StochasticTiling") : 0;
        float originalMacro = stochastic ? material.GetFloat("_MacroVariation") : 0;
        try
        {
            // Keep the legacy periodic-UV regression exact. Production P22
            // deliberately varies adjacent tiles; validate that pass separately.
            if (stochastic) { material.SetFloat("_StochasticTiling", 0); material.SetFloat("_MacroVariation", 0); }
            for (int i = 0; i < renderers.Length; i++)
            { enabled[i] = renderers[i].enabled; renderers[i].enabled = renderers[i].gameObject == ground; }
            if (post != null) post.enabled = false;
            if (urp != null) urp.renderPostProcessing = false;
            camera.orthographic = true; camera.orthographicSize = 3.5f;
            camera.transform.position = world.transform.position + Vector3.up * 15;
            camera.transform.rotation = Quaternion.Euler(90, 0, 0);
            camera.Render(); RenderTexture.active = camera.targetTexture;
            image.ReadPixels(new Rect(0, 0, 1024, 640), 0, 0); image.Apply();
            float error = 0, min = 1, max = 0; int count = 0;
            for (int y = 80; y < 560; y += 7) for (int x = 80; x < 620; x += 7)
            {
                Color a = image.GetPixel(x, y), b = image.GetPixel(x + 320, y);
                error += Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                min = Mathf.Min(min, a.grayscale); max = Mathf.Max(max, a.grayscale); count++;
            }
            error /= count * 3;
            File.WriteAllBytes(Path.Combine(output, biome + "-tiles.png"), image.EncodeToPNG());
            if (error > .025f || max - min < .08f)
                throw new Exception($"Ground {biome}: repeated GPU samples mismatch {error:F4}, contrast {max-min:F3}.");
            Debug.Log($"[Ground GPU] {biome}: repeated tile error={error:F5}, contrast={max-min:F3}, depth={camera.targetTexture.depth}.");
            if (stochastic)
            {
                material.SetFloat("_StochasticTiling", originalTiling);
                material.SetFloat("_MacroVariation", originalMacro);
                camera.Render(); RenderTexture.active = camera.targetTexture;
                image.ReadPixels(new Rect(0, 0, 1024, 640), 0, 0); image.Apply();
                float variation = 0, seam = 0; int samples = 0, edges = 0;
                for (int y = 80; y < 560; y += 7)
                {
                    Color edgeA = image.GetPixel(319, y), edgeB = image.GetPixel(320, y);
                    seam += (Mathf.Abs(edgeA.r - edgeB.r) + Mathf.Abs(edgeA.g - edgeB.g) + Mathf.Abs(edgeA.b - edgeB.b)) / 3;
                    edges++;
                    for (int x = 80; x < 620; x += 7)
                    {
                        Color a = image.GetPixel(x, y), b = image.GetPixel(x + 320, y);
                        variation += (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b)) / 3;
                        samples++;
                    }
                }
                variation /= samples; seam /= edges;
                if (variation < .003f || seam > .08f)
                    throw new Exception($"Ground {biome}: stochastic variation={variation:F5}, edge gradient={seam:F5}.");
                File.WriteAllBytes(Path.Combine(output, biome + "-stochastic.png"), image.EncodeToPNG());
                Debug.Log($"[Ground GPU P22] {biome}: variation={variation:F5}, edge gradient={seam:F5} PASSOU.");
            }
        }
        finally
        {
            if (stochastic) { material.SetFloat("_StochasticTiling", originalTiling); material.SetFloat("_MacroVariation", originalMacro); }
            for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = enabled[i];
            camera.transform.SetPositionAndRotation(position, rotation);
            camera.orthographic = orthographic; camera.orthographicSize = size;
            if (post != null) post.enabled = postEnabled;
            if (urp != null) urp.renderPostProcessing = urpPostEnabled;
            RenderTexture.active = previous;
            UnityEngine.Object.Destroy(image);
        }
    }

    static void Finish(int code)
    {
        SessionState.EraseBool(Key);
        EditorApplication.update -= Tick;
        EditorApplication.Exit(code);
    }
}
