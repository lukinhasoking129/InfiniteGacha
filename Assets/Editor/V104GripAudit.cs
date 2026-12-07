using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V104GripAudit
{
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation required");
            var report = new StringBuilder("Bounded orientation audit; original tool-hand IK retained\n");
            using (GameSaveService.OpenIsolatedValidationStore())
            foreach (var weapon in MeshyWeaponsBuilder.Weapons)
            {
                var unit = V104DomainChecks.Sample(weapon); var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                try
                {
                    var view = avatar.GetComponent<ModularCharacterView>(); view.Sample("Idle", .2f);
                    var mesh = (Transform)typeof(ModularCharacterView).GetField("mainMesh", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(view);
                    report.AppendLine(weapon + " original mesh=" + mesh.name + " bounds=" + mesh.GetComponent<MeshFilter>().sharedMesh.bounds +
                        " shaft+Z=" + mesh.forward + " grip+Z=" + view.MainGrip.forward + " relativeRotation=" + (Quaternion.Inverse(view.MainGrip.rotation) * mesh.rotation).eulerAngles);
                    foreach (var node in view.MainGrip.GetComponentsInChildren<Transform>(true))
                        if (node.name.StartsWith("Meshy.")) report.AppendLine("native shaft+Z=" + node.forward);
                }
                finally { UnityEngine.Object.DestroyImmediate(avatar); }
            }
            string folder = "Docs/0.104.0/GripAudit/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            Directory.CreateDirectory(folder); File.WriteAllText(folder + "/orientation.txt", report.ToString());
            Debug.Log(report); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
