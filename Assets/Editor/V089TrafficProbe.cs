using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// Replays adversarial traffic through the real controller, not copied math.
public static class V089TrafficProbe
{
    public static void RunBaselineBatch()
    {
        try
        {
            if (Application.version != "0.88.0")
                throw new InvalidOperationException("Probe is a pre-v089 reproduction; preserved baseline must not be overwritten with candidate code");
            Directory.CreateDirectory("Docs/0.89.0/Baseline");
            var text = new StringBuilder("case,frame,index,x,z,goalDistance,yaw,turnDegrees\n");
            var report = new StringBuilder();
            for (int scenario = 0; scenario < 2; scenario++)
            {
                var c = new ResidentLocalAvoidance();
                var p = new[] { Vector3.zero, new Vector3(-1, 0, 0), new Vector3(1, 0, 0) };
                var g = new[] { Vector3.zero, Vector3.zero, Vector3.zero };
                if (scenario == 1) { p[0] = new Vector3(0, 0, -4); g[0] = new Vector3(0, 0, 4); }
                var yaw = new float[3]; var turn = new float[3]; var distance = new float[3];
                float min = float.MaxValue;
                for (int frame = 0; frame < 1200; frame++)
                {
                    c.Begin(3);
                    for (int i = 0; i < 3; i++) c.Set(i, p[i], g[i], true, scenario == 1 || i != 0);
                    for (int i = 0; i < 3; i++)
                    {
                        if (c.TryStep(i, .025f, true, null, out var next))
                        {
                            var d = next - p[i];
                            if (d.sqrMagnitude > .000001f)
                            {
                                float angle = ProceduralAvatarFactory.RotationForMovement(d).eulerAngles.y;
                                if (frame > 0) turn[i] += Mathf.Abs(Mathf.DeltaAngle(yaw[i], angle));
                                yaw[i] = angle; distance[i] += d.magnitude;
                            }
                            p[i] = next;
                        }
                        if (frame % 6 == 0) text.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,
                            "{0},{1},{2},{3:F5},{4:F5},{5:F5},{6:F3},{7:F3}\n", scenario, frame, i, p[i].x, p[i].z, p[i].magnitude, yaw[i], turn[i]);
                    }
                    for (int i = 0; i < 3; i++) for (int j = i + 1; j < 3; j++) min = Mathf.Min(min, (p[i] - p[j]).magnitude);
                }
                report.AppendLine("Scenario " + scenario + ": minimum centre distance=" + min.ToString("F5"));
                for (int i = 0; i < 3; i++) report.AppendLine("Agent " + i + ": travel=" + distance[i].ToString("F3") +
                    ", final goal distance=" + (p[i] - g[i]).magnitude.ToString("F3") + ", accumulated absolute turn=" + turn[i].ToString("F1"));
            }
            File.WriteAllText("Docs/0.89.0/Baseline/solver-trajectory.csv", text.ToString());
            File.WriteAllText("Docs/0.89.0/Baseline/solver.txt", report.ToString());
            File.WriteAllText("Docs/0.89.0/Baseline/controller-perf.json", JsonUtility.ToJson(V083TrafficChecks.Run(), true));
            Debug.Log("V089_BASELINE " + report); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
