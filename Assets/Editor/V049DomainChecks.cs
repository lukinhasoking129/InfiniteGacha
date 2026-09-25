using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class V049DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            int count = ValidateAll();
            Debug.Log("[V049 Rendering] PASSOU: " + count + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    public static int ValidateAll()
    {
        int count = 0;
        Check(GraphicsSettings.renderPipelineAsset is UniversalRenderPipelineAsset, "URP global ausente.", ref count);
        string[] tiers = { "Low", "Medium", "High" };
        foreach (string tier in tiers)
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                "Assets/Settings/Rendering/GameURP-" + tier + ".asset");
            Check(pipeline != null && pipeline.useSRPBatcher, "Perfil sem SRP Batcher: " + tier, ref count);
        }
        string[] shaders = { "AnimeToonURP", "AnimeToonURPLite", "BattlefieldGroundURP", "ManhwaCharacterURP", "PreviewURP" };
        foreach (string name in shaders)
        {
            Material material = Resources.Load<Material>("Rendering/" + name);
            Check(material != null && material.shader != null && material.shader.isSupported,
                "Shader URP ausente/incompatível: " + name, ref count);
        }
        Check(GameRenderPipeline.IsUrp, "Seleção URP não ativa.", ref count);
        Check(ModularCharacterFactory.Definition != null && ModularCharacterFactory.Definition.surface != null,
            "Kit Blender original indisponível.", ref count);
        const string oldSave = "{\"saveVersion\":41,\"gems\":191,\"gold\":712,\"highestTowerFloor\":12,\"heroes\":[],\"equipmentInventory\":[],\"partyPresets\":[],\"missionReplays\":[]}";
        GameSaveData migrated = JsonUtility.FromJson<GameSaveData>(oldSave);
        migrated.Upgrade();
        Check(migrated.gems == 191 && migrated.gold == 712 && migrated.highestTowerFloor == 12,
            "Migração perdeu recursos/torre.", ref count);
        Check(migrated.saveVersion == GameSaveData.LatestVersion,
            "Versão do formato de save mudou sem migração.", ref count);
        return count;
    }

    static void Check(bool condition, string message, ref int count)
    { if (!condition) throw new InvalidOperationException(message); count++; }
}
