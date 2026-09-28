using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Confere os contratos de versionamento que acompanham a entrega.</summary>
public static class V0453RepositoryChecks
{
    public static void RunBatch()
    {
        var report = new StringBuilder();
        int failed = 0;
        try
        {
            string root = Directory.GetParent(Application.dataPath).FullName;
            string ignore = File.ReadAllText(Path.Combine(root, ".gitignore"));
            string attributes = File.ReadAllText(Path.Combine(root, ".gitattributes"));
            foreach (string pattern in new[] { "[Ll]ibrary/", "[Tt]emp/", "[Oo]bj/", "[Bb]uilds/",
                "[Ll]ogs/", "UserSettings/", "*.csproj", "*.sln", "InfiniteGacha-v*-VisualSlice.zip",
                "Docs/Source/Mecanicas_a_gerar.docx" })
                Require(ignore.Contains(pattern), "Missing ignore rule: " + pattern);
            foreach (string extension in new[] { "blend", "fbx", "png", "jpg", "jpeg", "psd", "webp" })
                Require(attributes.Contains("*." + extension + " filter=lfs"), "Missing LFS rule: " + extension);
            Require(PlayerSettings.bundleVersion == GachaUI.UiVersion, "Build and UI versions differ");
            Require(GameSaveService.CurrentSaveVersion == GameSaveData.LatestVersion, "Repository/save format mismatch");
            report.AppendLine("V0453: PASS ignore rules, LFS mapping, build version, matching save format contract");
        }
        catch (Exception error)
        {
            failed++;
            report.AppendLine("V0453: FAIL " + error);
        }
        string evidence = Path.Combine("Docs", GachaUI.UiVersion);
        Directory.CreateDirectory(evidence);
        File.WriteAllText(Path.Combine(evidence, "repository-checks.txt"), report.ToString());
        Debug.Log(report.ToString());
        EditorApplication.Exit(failed == 0 ? 0 : 1);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
