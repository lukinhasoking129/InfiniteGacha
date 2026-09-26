using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor.Build;
using UnityEngine;

/// Initialize existing ShaderGraph settings outside its recursive graph import path.
/// Editor-only; never edits PackageCache, project settings, shaders or art.
public static class AudioBuildPreparation
{
    public static void Prepare()
    {
        Type type = null;
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            type = assembly.GetType("UnityEditor.ShaderGraph.ShaderGraphProjectSettings", false);
            if (type != null) break;
        }
        if (type == null) return; // ShaderGraph is optional; do not introduce a package dependency.
        // A target/domain reload can leave the native settings object alive before its static
        // cache is reconstructed. Reuse that exact object rather than deserialize a duplicate.
        UnityEngine.Object[] loaded = Resources.FindObjectsOfTypeAll(type);
        FieldInfo cache = type.BaseType.GetField("s_Instance", BindingFlags.NonPublic | BindingFlags.Static);
        if (cache == null) throw new BuildFailedException("ShaderGraph singleton cache API unavailable.");
        if (loaded.Length > 1) throw new BuildFailedException("Multiple ShaderGraph settings objects loaded; no object is destroyed or silently selected.");
        if (loaded.Length == 1 && !ReferenceEquals(cache.GetValue(null), loaded[0])) cache.SetValue(null, loaded[0]);
        var settings = cache.GetValue(null) as UnityEngine.Object;
        if (settings == null)
        {
            // Do not invoke the lazy getter: its LoadSerializedFileAndForget path can
            // instantiate two objects during target reload on this Editor/package version.
            // Create one native object, keeping all three authored integer preferences.
            string path = "ProjectSettings/ShaderGraphSettings.asset";
            string source = File.Exists(path) ? File.ReadAllText(path) : null;
            settings = ScriptableObject.CreateInstance(type);
            settings.hideFlags = HideFlags.HideAndDontSave & ~HideFlags.NotEditable;
            foreach (string fieldName in new[] { "shaderVariantLimit", "customInterpolatorErrorThreshold", "customInterpolatorWarningThreshold" })
            {
                FieldInfo field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null || field.FieldType != typeof(int)) throw new BuildFailedException("ShaderGraph settings schema changed: " + fieldName);
                if (source == null) continue; // No existing file: native authored defaults are retained.
                Match match = Regex.Match(source, @"(?m)^\s*" + fieldName + @":\s*(\d+)\s*$");
                if (!match.Success || !int.TryParse(match.Groups[1].Value, out int value)) throw new BuildFailedException("Cannot preserve ShaderGraph preference: " + fieldName);
                field.SetValue(settings, value);
            }
            cache.SetValue(null, settings);
        }
        if (Resources.FindObjectsOfTypeAll(type).Length != 1) throw new BuildFailedException("ShaderGraph settings preparation did not produce exactly one object.");
        Debug.Log("[P12 build] ShaderGraph settings prepared; previously loaded=" + loaded.Length);
    }
}
