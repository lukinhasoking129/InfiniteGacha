using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V083DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            var save = V057DomainChecks.Fixture(); string before = JsonUtility.ToJson(save);
            var result = V083TrafficChecks.Run();
            if (JsonUtility.ToJson(save) != before) throw new InvalidOperationException("Presentation modified campaign/save RNG");
            TerrainCache();
            Directory.CreateDirectory("Docs/0.83.0");
            File.WriteAllText("Docs/0.83.0/domain-result.json", JsonUtility.ToJson(result, true));
            Debug.Log("V083_DOMAIN_PASS " + result.checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static void TerrainCache()
    {
        var root = new GameObject("IsolatedResidentTerrain");
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        try
        {
            var view = root.AddComponent<NexusWorldView>(); var save = V057DomainChecks.Fixture(); SettlementRules.Install(save);
            typeof(NexusWorldView).GetField("currentSave", flags).SetValue(view, save);
            var cache = typeof(NexusWorldView).GetMethod("CacheResidentTerrain", flags);
            var walkable = typeof(NexusWorldView).GetMethod("WalkableCell", flags);
            for (int level = 1; level <= 3; level++) for (int rotation = 0; rotation < 4; rotation++)
            {
                save.settlement.accountLevel = level;
                foreach (var b in save.nexusBuildings) b.rotationQuarterTurns = rotation;
                typeof(NexusWorldView).GetField("residentTerrainRevision", flags).SetValue(view, -1); cache.Invoke(view, null);
                var cells = (HashSet<Vector2Int>)typeof(NexusWorldView).GetField("residentTerrainCells", flags).GetValue(view);
                int radius = NexusBaseRules.BuildRadius(save);
                for (int x = -12; x <= 28; x++) for (int z = -12; z <= 28; z++)
                {
                    var p = new Vector2Int(x, z);
                    if (cells.Contains(p) != (bool)walkable.Invoke(view, new object[] { p, radius }))
                        throw new InvalidOperationException("Terrain cache changed existing walkability " + p + "/" + level + "/" + rotation);
                }
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}
