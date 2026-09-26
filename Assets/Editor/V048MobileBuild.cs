using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// Explicit, repeatable mobile exports. No external package or signing secret is required.
public static class V048MobileBuild
{
    static readonly string[] Scenes = { "Assets/Scenes/GachaDemo.unity", "Assets/Scenes/CharacterVisualSlice.unity" };

    public static void BuildAndroidApkBatch() => BuildAndroid(false);
    public static void BuildAndroidAabBatch() => BuildAndroid(true);

    static void BuildAndroid(bool bundle)
    {
        try
        {
            AudioBuildPreparation.Prepare();
            V048MobileChecks.ValidateAll();
            PlayerSettings.bundleVersion = GachaUI.UiVersion;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            EditorUserBuildSettings.buildAppBundle = bundle;
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string output = Path.Combine(root, "Builds", "InfiniteGacha-v" + GachaUI.UiVersion +
                (bundle ? "-Android.aab" : "-Android.apk"));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes, locationPathName = output, target = BuildTarget.Android, options = BuildOptions.None
            });
            Finish(report, bundle ? "android-aab-result.txt" : "android-apk-result.txt", output);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    public static void ExportIosXcodeBatch()
    {
        try
        {
            AudioBuildPreparation.Prepare();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
                throw new InvalidOperationException("iOS Build Support não instalado neste Unity; exportação Xcode indisponível no host atual.");
            V048MobileChecks.ValidateAll();
            PlayerSettings.bundleVersion = GachaUI.UiVersion;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string output = Path.Combine(root, "Builds", "InfiniteGacha-v" + GachaUI.UiVersion + "-iOS-Xcode");
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes, locationPathName = output, target = BuildTarget.iOS, options = BuildOptions.None
            });
            Finish(report, "ios-export-result.txt", output);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void Finish(BuildReport report, string filename, string output)
    {
        BuildSummary summary = report.summary;
        string folder = Path.Combine(Path.GetFullPath(Path.Combine(Application.dataPath, "..")), "Docs", GachaUI.UiVersion);
        Directory.CreateDirectory(folder);
        var warnings = new System.Text.StringBuilder();
        foreach (BuildStep step in report.steps)
            foreach (BuildStepMessage message in step.messages)
                if (message.type == LogType.Warning || message.type == LogType.Error || message.type == LogType.Exception)
                    warnings.AppendLine(message.type + " • " + step.name + " • " + message.content);
        File.WriteAllText(Path.Combine(folder, filename), summary.result + "\nErrors: " + summary.totalErrors +
            "\nWarnings: " + summary.totalWarnings + "\nBytes: " + summary.totalSize + "\nOutput: " + output +
            "\nMessages:\n" + warnings);
        Debug.Log("[Mobile v" + GachaUI.UiVersion + "] " + summary.result + " • " + summary.totalErrors +
            " erro(s) • " + summary.totalWarnings + " aviso(s) • " + output);
        EditorApplication.Exit(summary.result == BuildResult.Succeeded && summary.totalErrors == 0 &&
            summary.totalWarnings == 0 ? 0 : 1);
    }
}
