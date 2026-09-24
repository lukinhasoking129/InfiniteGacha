using System;
using UnityEngine;

// Versioned, bundled TextAssets work on Windows and iOS without filesystem access.
[Serializable]
public sealed class BuildingCatalogDocument
{
    public int schemaVersion = 1;
    public BuildingCatalogRecord[] entries;
}

[Serializable]
public sealed class BuildingCatalogRecord
{
    public string id;
    public string nameKey;
    public string name;
    public string shortNameKey;
    public string shortName;
    public string descriptionKey;
    public string description;
    public string functionKey;
    public string function;
    public int legacyType;
    public int buildCost, upgradeBaseCost, maxLevel, requiredCoreLevel, maxCount;
    public int footprintWidth, footprintDepth;
    public bool mandatory, retired, catalogHidden;
    public int goldPerHour, materialsPerHour, localGoldCapacity, localMaterialsCapacity;
    public int globalGoldCapacityPerLevel, globalMaterialsCapacityPerLevel, heroCapacityPerLevel;
    public int buildGemCost, upgradeGemBaseCost;
}

[Serializable]
public sealed class SkillCombinationDocument
{
    public int schemaVersion = 1;
    public SkillCombinationRecord[] recipes;
    public SkillTagPair[] synergies;
    public SkillTagPair[] oppositions;
    public SkillTagTerms[] tagTerms;
}

[Serializable]
public sealed class SkillCombinationRecord
{
    public string id, firstTag, secondTag, resultNameKey, resultName, categoryKey, category;
    public string descriptionKey, description;
}

[Serializable]
public sealed class SkillTagPair { public string first, second; }

[Serializable]
public sealed class SkillTagTerms { public string tag; public string[] terms; }

[Serializable]
public sealed class SkillTagDocument
{
    public int schemaVersion = 1;
    public SkillTagTerms[] entries;
}

public static class ContentCatalogLoader
{
    public static T Load<T>(string resourcePath, int expectedSchema) where T : class
    {
        TextAsset asset = Resources.Load<TextAsset>(resourcePath);
        if (asset == null) throw new InvalidOperationException("Catálogo obrigatório ausente: Resources/" + resourcePath);
        T document = JsonUtility.FromJson<T>(asset.text);
        if (document == null) throw new InvalidOperationException("Catálogo JSON inválido: " + resourcePath);
        var field = typeof(T).GetField("schemaVersion");
        if (field == null || (int)field.GetValue(document) != expectedSchema)
            throw new InvalidOperationException("Versão de catálogo incompatível: " + resourcePath);
        return document;
    }
}
