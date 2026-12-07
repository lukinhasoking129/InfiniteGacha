using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Deterministic Windows build entry point used by release validation.</summary>
public static class InfiniteGachaBuild
{
    public static void BuildWindowsBatch() { BuildWindows(false); }
    public static void BuildDemoWindowsBatch() { BuildWindows(true); }
    static void BuildWindows(bool demo)
    {
        try
        {
            PlayerSettings.bundleVersion=GachaUI.UiVersion;
            if(GachaUI.UiVersion=="0.105.0"||GachaUI.UiVersion=="0.106.0"||GachaUI.UiVersion=="0.107.0"||GachaUI.UiVersion=="0.108.0"||GachaUI.UiVersion=="0.109.0"||GachaUI.UiVersion=="0.110.0"||GachaUI.UiVersion.StartsWith("0.111.")||GachaUI.UiVersion=="0.113.0"||GachaUI.UiVersion=="0.114.0"||GachaUI.UiVersion.StartsWith("0.115.")) V105RenderSetup.EnsureRuntimeShaders();
            AudioBuildPreparation.Prepare();
            V047LocalizationChecks.ValidateAll();
            WorldContentValidator.ValidateAll();
            V058ContentBuildGate.Validate();
            V059ContentBuildGate.Validate();
            V060ContentBuildGate.Validate();
            V062ContentBuildGate.Validate();
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string output = Path.Combine(root, "Builds", "InfiniteGacha-v" + GachaUI.UiVersion + (demo ? "-DEMO-Windows" : "-Windows"));
            // A long soak may still be using these mapped assets; never overwrite its running player.
            string plannedExecutable = Path.GetFullPath(Path.Combine(output, "InfiniteGacha.exe"));
            foreach (var process in System.Diagnostics.Process.GetProcessesByName("InfiniteGacha"))
                using (process)
                    if (!process.HasExited && string.Equals(process.MainModule.FileName, plannedExecutable, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Build Windows em uso por uma sessão ativa (PID " + process.Id + "). Aguarde o teste/sessão terminar e repita o build; nenhum arquivo foi sobrescrito.");
            Directory.CreateDirectory(output);
            string executable = Path.Combine(output, "InfiniteGacha.exe");
            string[] scenes = { "Assets/Scenes/GachaDemo.unity", "Assets/Scenes/CharacterVisualSlice.unity" };

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = demo ? new[] { "INFINITE_GACHA_DEMO" } : new string[0],
                options = BuildOptions.CleanBuildCache | BuildOptions.CompressWithLz4HC
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            foreach (var step in report.steps)
                foreach (var message in step.messages)
                    if (message.type == LogType.Warning || message.type == LogType.Error || message.type == LogType.Exception)
                        Debug.Log("[Build diagnostic] " + step.name + " • " + message.type + " • " + message.content);
            if (GachaUI.UiVersion.StartsWith("0.74.") || GachaUI.UiVersion.StartsWith("0.73.") || GachaUI.UiVersion.StartsWith("0.72.") || GachaUI.UiVersion.StartsWith("0.71.") || GachaUI.UiVersion.StartsWith("0.68.") || GachaUI.UiVersion.StartsWith("0.67.") || GachaUI.UiVersion.StartsWith("0.66.") || GachaUI.UiVersion.StartsWith("0.44.") || GachaUI.UiVersion.StartsWith("0.45.") ||
                GachaUI.UiVersion.StartsWith("0.46.") || GachaUI.UiVersion.StartsWith("0.47.") ||
                GachaUI.UiVersion.StartsWith("0.48.") || GachaUI.UiVersion.StartsWith("0.49.") ||
                GachaUI.UiVersion.StartsWith("0.50.") || GachaUI.UiVersion.StartsWith("0.51.") || GachaUI.UiVersion.StartsWith("0.52.") || GachaUI.UiVersion.StartsWith("0.53.") || GachaUI.UiVersion.StartsWith("0.54.") || GachaUI.UiVersion.StartsWith("0.55.") || GachaUI.UiVersion.StartsWith("0.56.") || GachaUI.UiVersion.StartsWith("0.57.") || GachaUI.UiVersion.StartsWith("0.58.") || GachaUI.UiVersion.StartsWith("0.59.") || GachaUI.UiVersion.StartsWith("0.60.") || GachaUI.UiVersion.StartsWith("0.61.") || GachaUI.UiVersion.StartsWith("0.62.") || GachaUI.UiVersion.StartsWith("0.63.") || GachaUI.UiVersion.StartsWith("0.64.") || GachaUI.UiVersion.StartsWith("0.65."))
            {
                string evidence = Path.Combine(root, "Docs",
                    GachaUI.UiVersion.StartsWith("0.74.") || GachaUI.UiVersion.StartsWith("0.73.") || GachaUI.UiVersion.StartsWith("0.72.") || GachaUI.UiVersion.StartsWith("0.71.") || GachaUI.UiVersion.StartsWith("0.68.") || GachaUI.UiVersion.StartsWith("0.67.") || GachaUI.UiVersion.StartsWith("0.66.") || GachaUI.UiVersion.StartsWith("0.45.") || GachaUI.UiVersion.StartsWith("0.46.") ||
                    GachaUI.UiVersion.StartsWith("0.47.") || GachaUI.UiVersion.StartsWith("0.48.") ||
                    GachaUI.UiVersion.StartsWith("0.49.") || GachaUI.UiVersion.StartsWith("0.50.") || GachaUI.UiVersion.StartsWith("0.51.") || GachaUI.UiVersion.StartsWith("0.52.") || GachaUI.UiVersion.StartsWith("0.53.") || GachaUI.UiVersion.StartsWith("0.54.") || GachaUI.UiVersion.StartsWith("0.55.") || GachaUI.UiVersion.StartsWith("0.56.") || GachaUI.UiVersion.StartsWith("0.57.") || GachaUI.UiVersion.StartsWith("0.58.") || GachaUI.UiVersion.StartsWith("0.59.") || GachaUI.UiVersion.StartsWith("0.60.") || GachaUI.UiVersion.StartsWith("0.61.") || GachaUI.UiVersion.StartsWith("0.62.") || GachaUI.UiVersion.StartsWith("0.63.") || GachaUI.UiVersion.StartsWith("0.64.") || GachaUI.UiVersion.StartsWith("0.65.") ?
                    GachaUI.UiVersion : "Visual-v044");
                Directory.CreateDirectory(evidence);
                File.WriteAllText(Path.Combine(evidence,demo ? "demo-build-result.txt" : "build-result.txt"),
                    summary.result + "\nErrors: " + summary.totalErrors + "\nWarnings: " + summary.totalWarnings +
                    "\nBytes: " + summary.totalSize + "\nDuration: " + summary.totalTime + "\nExecutable: " + executable);
            }
            if (GachaUI.UiVersion.StartsWith("0.75.") || GachaUI.UiVersion == "0.103.1" || GachaUI.UiVersion == "0.104.0" || GachaUI.UiVersion == "0.105.0" || GachaUI.UiVersion == "0.106.0" || GachaUI.UiVersion == "0.107.0" || GachaUI.UiVersion == "0.108.0" || GachaUI.UiVersion == "0.109.0" || GachaUI.UiVersion == "0.110.0" || GachaUI.UiVersion.StartsWith("0.111.") || GachaUI.UiVersion == "0.113.0" || GachaUI.UiVersion == "0.114.0" || GachaUI.UiVersion.StartsWith("0.115."))
            {
                string evidence = Path.Combine(root, "Docs", GachaUI.UiVersion);
                Directory.CreateDirectory(evidence);
                File.WriteAllText(Path.Combine(evidence, demo ? "demo-build-result.txt" : "build-result.txt"),
                    summary.result + "\nErrors: " + summary.totalErrors + "\nWarnings: " + summary.totalWarnings +
                    "\nBytes: " + summary.totalSize + "\nDuration: " + summary.totalTime + "\nExecutable: " + executable);
            }
            Debug.Log("[Build v" + GachaUI.UiVersion + "] " + summary.result +
                " • " + summary.totalErrors + " erro(s) • " + summary.totalWarnings +
                " aviso(s) • " + summary.totalSize + " bytes • " + executable);
            EditorApplication.Exit(summary.result == BuildResult.Succeeded &&
                summary.totalErrors == 0 && summary.totalWarnings == 0 ? 0 : 1);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }
}
