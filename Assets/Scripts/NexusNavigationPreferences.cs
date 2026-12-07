using System;
using System.Collections.Generic;
using UnityEngine;

/// Device-local presentation only. No campaign fields, normalization or RNG.
[Serializable]
public sealed class NexusNavigationPreferences
{
    public int version = 1;
    public bool expanded, identity = true;
    public int[] shortcuts = { 4, 0, 1, 2, 6 };
    public static readonly int[] Destinations = { 4, 0, 1, 3, 2, 5, 6, 7 };
    public static string Key(bool touch) => "InfiniteGacha.Navigation.v1." + (touch ? "touch" : "desktop");
    public static NexusNavigationPreferences Sanitize(NexusNavigationPreferences source)
    {
        var result = new NexusNavigationPreferences { expanded = source?.expanded ?? false, identity = source?.identity ?? true };
        var ids = new List<int>(8);
        if (source?.shortcuts != null) foreach (int id in source.shortcuts)
            if (id >= 0 && id < 8 && !ids.Contains(id)) ids.Add(id);
        // Base is always reachable from the dock; all other destinations remain in More.
        if (!ids.Contains(4)) ids.Insert(0,4);
        result.shortcuts = ids.ToArray(); return result;
    }
    public static NexusNavigationPreferences FromLegacy(NexusHudPreferences legacy)
    {
        if (legacy == null) return new NexusNavigationPreferences();
        int[] map = { 4, 0, -1, 1, 2, 7, 5, 6 };
        var ids = new List<int>();
        if (legacy.shortcuts != null) foreach (int id in legacy.shortcuts)
            if (id >= 0 && id < map.Length && map[id] >= 0 && !ids.Contains(map[id])) ids.Add(map[id]);
        return Sanitize(new NexusNavigationPreferences { expanded=legacy.expanded, shortcuts=ids.ToArray() });
    }
    public static NexusNavigationPreferences Read(bool touch, NexusHudPreferences legacy, bool isolated)
    {
        if (isolated || !PlayerPrefs.HasKey(Key(touch))) return FromLegacy(legacy);
        try { return Sanitize(JsonUtility.FromJson<NexusNavigationPreferences>(PlayerPrefs.GetString(Key(touch)))); }
        catch (Exception) { return FromLegacy(legacy); }
    }
    public void Write(bool touch, bool isolated)
    {
        if (isolated) return;
        PlayerPrefs.SetString(Key(touch),JsonUtility.ToJson(Sanitize(this))); PlayerPrefs.Save();
    }
    public void Toggle(int id)
    {
        if (id == 4 || id < 0 || id > 7) return;
        var ids = new List<int>(shortcuts); if (!ids.Remove(id)) ids.Add(id); shortcuts = ids.ToArray();
    }
    public void Move(int id,int direction)
    {
        int index=Array.IndexOf(shortcuts,id), next=index+direction;
        if (index<0 || next<0 || next>=shortcuts.Length) return;
        int other=shortcuts[next]; shortcuts[next]=id; shortcuts[index]=other;
    }
}
