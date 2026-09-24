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

[Serializable]
public sealed class MaterialCatalogDocument
{
    public int schemaVersion = 1;
    public MaterialCatalogRecord[] entries;
    public int[] rewardOrder;
}

[Serializable]
public sealed class MaterialCatalogRecord
{
    public string id, nameKey, name;
    public int legacyKind, rank, modifier;
    public bool attributeStone;
}

[Serializable]
public sealed class EquipmentTaxonomyDocument
{
    public int schemaVersion = 1;
    public WeaponCatalogRecord[] weapons;
    public ArmorCatalogRecord[] armors;
}

[Serializable]
public sealed class WeaponCatalogRecord
{
    public string id, nameKey, name;
    public int legacyWeapon, family, handedness, visualRepresentative;
    public bool canStore;
}

[Serializable]
public sealed class ArmorCatalogRecord
{
    public string id, nameKey, name;
    public int legacyArmor, family, defense;
    public float speedPenalty;
}

[Serializable]
public sealed class LocalizedContentLabel { public string key, text; }

[Serializable]
public sealed class HeroClassCatalogDocument
{
    public int schemaVersion = 1;
    public LocalizedContentLabel novice, apprentice;
    public LocalizedContentLabel[] roles, magic, families;
    public LocalizedContentLabel swordDefender, daggerScout, polearmSpecial, impactDefender, staffWithoutMagic;
    public LocalizedContentLabel intelligenceController, intelligenceOther, resistanceDefender, resistanceOther;
    public LocalizedContentLabel agilityScout, agilityOther, strengthStriker, strengthOther;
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
