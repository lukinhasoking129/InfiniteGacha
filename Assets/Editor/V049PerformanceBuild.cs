using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Builds an isolated benchmark player without overwriting release builds.</summary>
public static class V049PerformanceBuild
{
    public static void BuildWindowsBatch()
    {
        try
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-performanceBuildName");
            string name = index >= 0 && index + 1 < args.Length ? args[index + 1] : "p21-test";
            if (!Regex.IsMatch(name, "^[A-Za-z0-9-]{1,50}$"))
                throw new ArgumentException("Invalid performance build name.");
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string output = Path.Combine(root, "Builds", "Benchmarks", name, "InfiniteGacha.exe");
            if (File.Exists(output)) throw new IOException("Benchmark build already exists: " + output);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/GachaDemo.unity", "Assets/Scenes/CharacterVisualSlice.unity" },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            var summary = report.summary;
            string evidence = Path.Combine(root, "Docs", "Perf", name + "-build.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(evidence));
            var messages = new System.Text.StringBuilder();
            foreach (var step in report.steps)
                foreach (var message in step.messages)
                    if (message.type == LogType.Warning || message.type == LogType.Error || message.type == LogType.Exception)
                        messages.AppendLine(message.type + ": " + message.content);
            File.WriteAllText(evidence, summary.result + "\nErrors: " + summary.totalErrors +
                "\nWarnings: " + summary.totalWarnings + "\nBytes: " + summary.totalSize +
                "\nDuration: " + summary.totalTime + "\nExecutable: " + output + "\n" + messages);
            EditorApplication.Exit(summary.result == BuildResult.Succeeded && summary.totalErrors == 0 &&
                summary.totalWarnings == 0 ? 0 : 1);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
