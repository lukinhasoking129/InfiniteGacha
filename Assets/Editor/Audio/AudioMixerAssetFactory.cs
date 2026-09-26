using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine.Audio;

/// Editor-only bridge to Unity 2022.3's mixer authoring API. No reflection reaches IL2CPP.
public static class AudioMixerAssetFactory
{
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static Type Find(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null) ?? throw new InvalidOperationException("Mixer authoring API missing: " + name);
    static object Call(object target, string name, params object[] args)
    {
        MethodInfo method = target.GetType().GetMethods(Flags).FirstOrDefault(m => m.Name == name && m.GetParameters().Length == args.Length);
        if (method == null) throw new MissingMethodException(target.GetType().Name, name);
        return method.Invoke(target, args);
    }
    public static AudioMixer Create(string path)
    {
        AudioMixer existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(path); if (existing != null) return existing;
        Type controller = Find("UnityEditor.Audio.AudioMixerController");
        var factory = controller.GetMethod("CreateMixerControllerAtPath", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (factory == null) throw new MissingMethodException("CreateMixerControllerAtPath");
        object mixer = factory.Invoke(null, new object[] { path });
        object master = controller.GetProperty("masterGroup", Flags).GetValue(mixer);
        string[] names = { "Master", "Music", "SFX", "UI", "Voice", "Ambience" };
        string[] parameters = { "MasterVolume", "MusicVolume", "SfxVolume", "UiVolume", "VoiceVolume", "AmbienceVolume" };
        Type parameterPath = Find("UnityEditor.Audio.AudioGroupParameterPath");
        for (int i = 0; i < names.Length; i++)
        {
            object group = i == 0 ? master : Call(mixer, "CreateNewGroup", names[i], false);
            if (i > 0) Call(mixer, "AddChildToParent", group, master);
            object guid = Call(group, "GetGUIDForVolume");
            object volume = Activator.CreateInstance(parameterPath, Flags, null, new[] { group, guid }, null);
            Call(mixer, "AddExposedParameter", volume);
            PropertyInfo exposed = controller.GetProperty("exposedParameters", Flags);
            Array entries = (Array)exposed.GetValue(mixer);
            for (int j = 0; j < entries.Length; j++)
            {
                object entry = entries.GetValue(j); Type type = entry.GetType();
                if (!type.GetField("guid", Flags).GetValue(entry).Equals(guid)) continue;
                type.GetField("name", Flags).SetValue(entry, parameters[i]); entries.SetValue(entry, j);
            }
            exposed.SetValue(mixer, entries);
        }
        EditorUtility.SetDirty((AudioMixer)mixer); AssetDatabase.SaveAssets(); return (AudioMixer)mixer;
    }
}
