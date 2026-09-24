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

[Serializable]
public sealed class MissionContentDocument
{
    public int schemaVersion = 1;
    public BiomeContentRecord[] biomes;
    public MissionObjectiveContentRecord[] objectives;
    public NarrativeArcContentRecord[] arcs;
    public SpecialFloorContentRecord[] specialFloors;
    public string[] optionalObjectives, traps;
}

[Serializable]
public sealed class BiomeContentRecord
{
    public string id, nameKey, name, effectKey, effect, textureResourcePath;
    public int legacyType, visibilityPercent, rangedAttackPercent, magicAttackPercent, defenseBonus;
    public float speedMultiplier, rangedRangeMultiplier;
}

[Serializable]
public sealed class MissionObjectiveContentRecord
{
    public string id, nameKey, name, briefingKey, briefing, failureKey, failure;
    public int legacyType;
    public bool continuousPressure;
}

[Serializable]
public sealed class NarrativeArcContentRecord
{
    public int band, enemyArchetype;
    public string id, titleKey, titlePrefix, summaryKey, summary;
}

[Serializable]
public sealed class SpecialFloorContentRecord
{
    public int floor, chapter, objectiveType, battlefield, weather, timeOfDay, mapScale, phases, enemyArchetype;
    public string arcId, titleKey, title, summaryKey, summary, clueKey, clue;
}

[Serializable]
public sealed class BalanceCatalogDocument
{
    public int schemaVersion = 1;
    public SummonRarityTable[] summonTables;
    public RarityRollBand[] equipmentRankBands, equipmentModifierBands;
    public EconomyBalanceRecord economy;
    public HeroBalanceRecord hero;
}

[Serializable]
public sealed class SummonRarityTable
{
    public string id;
    public int rollMaximum, portalShiftPerLevel;
    public RarityRollBand[] bands;
}

[Serializable]
public sealed class RarityRollBand { public int upperExclusive, value; }

[Serializable]
public sealed class EconomyBalanceRecord
{
    public int startingGold, startingGems;
    public int baseGoldCapacity, baseMaterialsCapacity, baseHeroCapacity, maximumOfflineHours;
    public int standardSummonGoldCost, advancedSummonGemCost, premiumSummonGemCost;
    public int equipmentSummonGoldCost, equipmentHighRankPity, equipmentMaxGachaRank, equipmentWeaponPercent;
    public int gemStandardBase, gemStandardFloorDivisor, gemFifthBase, gemFifthFloorDivisor;
    public int gemTenthBase, gemTenthFloorDivisor, gemSpecialBase, gemSpecialFloorDivisor;
    public int goldRewardBase, goldRewardPerFloor, specialGoldNumerator, specialGoldDenominator;
    public int supplyRewardBase, supplyFloorDivisor;
    public int dailyCargoMaterialMultiplier, dailyWinMaterialBonus;
}

[Serializable]
public sealed class HeroBalanceRecord
{
    public int strongTwoStarLevel, strongTwoStarExperienceRequired;
    public int strongTwoStarStrength, strongTwoStarResistance, strongTwoStarIntelligence, strongTwoStarAgility;
    public int[] strongTwoStarSkillLevels;
    public int experiencePerLevelAtTwoStars, minimumExperienceRequired;
    public int[] experiencePercentOfTwoStar;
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
