using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V089PlayModeChecks
{
    const string Flag = "V089.Active", Graphics = "V089.Graphics", Baseline = "V089.Baseline";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static string Folder => "Docs/0.89.0/" + (SessionState.GetBool(Baseline, false) ? "Baseline" : "After");
    static V089PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunHeadlessBatch() => Begin(false, false);
    public static void RunBatch() => Begin(true, false);
    public static void RunBaselineBatch() => Begin(true, true);
    static void Begin(bool graphics, bool baseline)
    {
        if (baseline && GachaUI.UiVersion != "0.88.0")
            throw new InvalidOperationException("Baseline reproduction belongs to pre-v089 source; never overwrite its evidence with fixed code");
        if (!GameSaveService.IsValidationSession || PresentationPerformance.ResidentDisplayLimit < 20)
            throw new InvalidOperationException("Isolated resident stress flag required");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Graphics, graphics); SessionState.SetBool(Baseline, baseline);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = code = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 240;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception)) failure = message; }
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag); SessionState.EraseBool(Graphics); SessionState.EraseBool(Baseline);
            EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return;
        }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.StartupUI == null || ui.NavigationUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Real Nexus traffic, adversarial shared/occupied destination and ordinary routines"); yield break; }
            yield return next;
        }
    }
    static object Field(object r, string name) => r.GetType().GetField(name).GetValue(r);
    static void Set(object r, string name, object value) => r.GetType().GetField(name).SetValue(r, value);
    static Transform Root(object r) => ((GameObject)Field(r, "root")).transform;
    static void Route(object r, Vector3 start, Vector3 goal, float wait = 0)
    {
        Root(r).localPosition = start; Root(r).localRotation = Quaternion.identity;
        var path = (Queue<Vector3>)Field(r, "path"); path.Clear(); path.Enqueue(goal);
        Set(r, "destination", goal); Set(r, "wait", wait); Set(r, "blockedTime", 0f);
        Set(r, "insideBuilding", false); Set(r, "enteringBuilding", false);
        Set(r, "exitBuildingId", null); Set(r, "doorLeaseBuildingId", null);
        Set(r, "state", NexusResidentActivityState.Walking);
        var motion = (CombatUnit)Field(r, "motionState"); motion.x = start.x; motion.z = start.z;
        foreach (var renderer in Root(r).GetComponentsInChildren<Renderer>(true)) renderer.enabled = true;
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s = GameSaveService.Current;
        s.tutorialCompleted = true; s.ftue = null; s.story = null; s.returnLoop = null; s.missionReturnSummaries = null;
        s.activeMission = null; s.missionInProgress = false;
        s.heroes.Clear(); s.partyHeroIds.Clear(); foreach (var party in s.partyPresets) party.heroIds.Clear();
        for (int i = 0; i < 50; i++)
        {
            var h = CharacterSliceStage.Sample(i % 2 != 0);
            h.instanceId = "traffic89-" + i; h.displayName = "Residente " + (i + 1); h.visualSeed += i * 103;
            s.heroes.Add(h);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null; yield return null;
        var world = UnityEngine.Object.FindObjectOfType<NexusWorldView>();
        Check(world != null && world.ResidentCount == 48, "48 resident setup");
        var residents = (IList)typeof(NexusWorldView).GetField("residents", Private).GetValue(world);
        var walkable = typeof(NexusWorldView).GetMethod("WalkableCell", Private);
        var free = new List<Vector3>(); int radius = NexusBaseRules.BuildRadius(s);
        for (int z = -radius + 2; z < radius - 2; z++) for (int x = -radius + 2; x < radius - 2; x++)
        {
            bool room = true;
            foreach (var d in new[] { Vector2Int.zero, Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                room &= (bool)walkable.Invoke(world, new object[] { new Vector2Int(x, z) + d, radius });
            if (room) free.Add(new Vector3(x * 2.05f, .12f, z * 2.05f));
        }
        Check(free.Count > 0, "No open patch for the adversarial fixture");
        // Leave all other actors at their real, spaced spawn positions. Select
        // a vacant patch for the two approaches to one stationary resident.
        Vector3 centre = free[free.Count / 2]; float best = -1;
        foreach (var p in free)
        {
            float nearest = float.MaxValue;
            for (int i = 3; i < residents.Count; i++) nearest = Mathf.Min(nearest, (p - Root(residents[i]).localPosition).sqrMagnitude);
            if (nearest > best) { best = nearest; centre = p; }
        }
        Check(best > 4, "No vacant patch for the adversarial fixture");
        Route(residents[0], centre, centre, 60);
        Route(residents[1], centre + Vector3.left, centre);
        Route(residents[2], centre + Vector3.right, centre);
        int rng = s.randomState;
        var csv = new StringBuilder("seconds,index,x,z,goalDistance,yaw,absoluteTurn\n");
        var turn = new float[residents.Count]; var earlyTurn = new float[residents.Count]; var yaw = new float[residents.Count]; var previous = new Vector3[residents.Count];
        var didMove = new bool[residents.Count]; var claimedGoals = new HashSet<Vector2Int>();
        for (int i = 0; i < residents.Count; i++) { previous[i] = Root(residents[i]).localPosition; yaw[i] = Root(residents[i]).localEulerAngles.y; }
        int moved = 0, captures = 0; float min = float.MaxValue, elapsed = 0, start = Time.unscaledTime, captureAt = start;
        Directory.CreateDirectory(Folder + "/Captures");
        while (Time.unscaledTime - start < 12)
        {
            yield return null; elapsed = Time.unscaledTime - start;
            claimedGoals.Clear();
            for (int i = 0; i < residents.Count; i++)
            {
                var p = Root(residents[i]).localPosition; float angle = Root(residents[i]).localEulerAngles.y;
                if (!SessionState.GetBool(Baseline, false))
                    Check(Mathf.Abs(Mathf.DeltaAngle(yaw[i], angle)) <= 12.1f, "Instantaneous movement rotation " + i);
                turn[i] += Mathf.Abs(Mathf.DeltaAngle(yaw[i], angle)); yaw[i] = angle;
                if (elapsed <= 5) earlyTurn[i] = turn[i];
                if ((p - previous[i]).sqrMagnitude > .000001f) { moved++; didMove[i] = true; }
                Check((p - previous[i]).magnitude <= .061f, "Traffic teleport " + i); previous[i] = p;
                if (i < 3) csv.AppendFormat(CultureInfo.InvariantCulture, "{0:F4},{1},{2:F4},{3:F4},{4:F4},{5:F2},{6:F2}\n",
                    elapsed, i, p.x, p.z, (p - centre).magnitude, angle, turn[i]);
                if ((bool)Field(residents[i], "insideBuilding")) continue;
                if (!SessionState.GetBool(Baseline, false) && (bool)Field(residents[i], "hasActivityGoal"))
                    Check(claimedGoals.Add((Vector2Int)Field(residents[i], "activityGoal")), "Duplicate outdoor activity goal " + i);
                for (int j = i + 1; j < residents.Count; j++)
                    if (!(bool)Field(residents[j], "insideBuilding"))
                    {
                        float distance = (p - Root(residents[j]).localPosition).magnitude;
                        min = Mathf.Min(min, distance);
                        Check(distance >= ResidentLocalAvoidance.Clearance - .001f, "Body overlap " + i + "/" + j);
                    }
            }
            if (Time.unscaledTime >= captureAt && world.VisibleResidentCount >= 20 && captures < 8)
            {
                captureAt = Time.unscaledTime + 1.4f; captures++;
                if (SessionState.GetBool(Graphics, false)) Check(world.CaptureFrame(Folder + "/Captures/Nexus-" + captures.ToString("D2") + ".png"), "Empty capture");
            }
        }
        int uniqueMoved = 0; foreach (bool movedOnce in didMove) if (movedOnce) uniqueMoved++;
        string suffix = SessionState.GetBool(Graphics, false) ? "-graphics" : "-headless";
        File.WriteAllText(Folder + "/nexus-trajectory" + suffix + ".csv", csv.ToString());
        File.WriteAllText(Folder + "/nexus-metrics" + suffix + ".txt", "minimum distance=" + min.ToString("F4") + "; moved samples=" + moved +
            "; agent 1 turn=" + turn[1].ToString("F1") + "; agent 2 turn=" + turn[2].ToString("F1") +
            "; first five seconds turn=" + earlyTurn[1].ToString("F1") + "/" + earlyTurn[2].ToString("F1") + "; unique moving residents=" + uniqueMoved);
        Check(moved > 100 && captures >= 5, "No ordinary traffic observed");
        Check(uniqueMoved >= 20, "Fewer than twenty actual moving residents");
        Check(s.randomState == rng, "Resident presentation consumed campaign RNG");
        if (!SessionState.GetBool(Baseline, false))
        {
            Check(earlyTurn[1] < 180 && earlyTurn[2] < 180, "Occupied-destination cirandinha still present before routine timeout");
        }
        // Quiet P03 recorder interval: no reflection/trajectory assertions or
        // PNG encoding inside measurement. Editor, real Nexus RT 1024x640.
        using (var metrics = new GameplayPerformanceMetrics("nexus-48-resident-traffic"))
        {
            float perfStart = Time.unscaledTime;
            while (Time.unscaledTime - perfStart < 8) { yield return null; metrics.Sample(); }
            File.WriteAllText(Folder + "/p03-nexus-editor" + suffix + ".json", JsonUtility.ToJson(metrics.Finish(0, 0), true));
        }
    }
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1; Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder + "/playmode-" + (SessionState.GetBool(Graphics, false) ? "graphics" : "headless") + ".txt",
            (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V089_PLAYMODE_" + (success ? "PASS " : "FAIL ") + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
