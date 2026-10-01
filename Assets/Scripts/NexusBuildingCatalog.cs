using System;
using System.Collections.Generic;

/// <summary>
/// Immutable, data-oriented definitions for every Nexus structure. Gameplay
/// rules and presentation consume this catalog so balance values live in one place.
/// </summary>
[Serializable]
public sealed class NexusBuildingDefinition
{
    public readonly string id, nameKey, shortNameKey, descriptionKey, functionKey;
    public readonly bool retired, catalogHidden;
    public readonly NexusBuildingType type;
    public readonly string name;
    public readonly string shortName;
    public readonly string description;
    public readonly string function;
    public readonly int buildCost;
    public readonly int upgradeBaseCost;
    public readonly int maxLevel;
    public readonly int requiredCoreLevel;
    public readonly int maxCount;
    public readonly int footprintWidth;
    public readonly int footprintDepth;
    public readonly bool mandatory;
    public readonly int goldPerHour;
    public readonly int materialsPerHour;
    public readonly int localGoldCapacity;
    public readonly int localMaterialsCapacity;
    public readonly int globalGoldCapacityPerLevel;
    public readonly int globalMaterialsCapacityPerLevel;
    public readonly int heroCapacityPerLevel;
    public readonly int buildGemCost;
    public readonly int upgradeGemBaseCost;

    public NexusBuildingDefinition(NexusBuildingType type, string name, string shortName, string description,
        string function, int buildCost, int upgradeBaseCost, int maxLevel, int requiredCoreLevel, int maxCount,
        int footprintWidth = 1, int footprintDepth = 1, bool mandatory = false,
        int goldPerHour = 0, int materialsPerHour = 0, int localGoldCapacity = 0,
        int localMaterialsCapacity = 0, int globalGoldCapacityPerLevel = 0,
        int globalMaterialsCapacityPerLevel = 0, int heroCapacityPerLevel = 0,
        int buildGemCost = 0, int upgradeGemBaseCost = 1)
    {
        id = type.ToString();
        nameKey = "building." + id + ".name";
        shortNameKey = "building." + id + ".short";
        descriptionKey = "building." + id + ".description";
        functionKey = "building." + id + ".function";
        this.type = type;
        this.name = name;
        this.shortName = shortName;
        this.description = description;
        this.function = function;
        this.buildCost = buildCost;
        this.upgradeBaseCost = upgradeBaseCost;
        this.maxLevel = maxLevel;
        this.requiredCoreLevel = requiredCoreLevel;
        this.maxCount = maxCount;
        this.footprintWidth = footprintWidth;
        this.footprintDepth = footprintDepth;
        this.mandatory = mandatory;
        this.goldPerHour = goldPerHour;
        this.materialsPerHour = materialsPerHour;
        this.localGoldCapacity = localGoldCapacity;
        this.localMaterialsCapacity = localMaterialsCapacity;
        this.globalGoldCapacityPerLevel = globalGoldCapacityPerLevel;
        this.globalMaterialsCapacityPerLevel = globalMaterialsCapacityPerLevel;
        this.heroCapacityPerLevel = heroCapacityPerLevel;
        this.buildGemCost = Math.Max(0, buildGemCost);
        this.upgradeGemBaseCost = Math.Max(0, upgradeGemBaseCost);
    }

    public NexusBuildingDefinition(BuildingCatalogRecord record) : this(
        (NexusBuildingType)record.legacyType, record.name, record.shortName, record.description,
        record.function, record.buildCost, record.upgradeBaseCost, record.maxLevel,
        record.requiredCoreLevel, record.maxCount, record.footprintWidth, record.footprintDepth,
        record.mandatory, record.goldPerHour, record.materialsPerHour, record.localGoldCapacity,
        record.localMaterialsCapacity, record.globalGoldCapacityPerLevel,
        record.globalMaterialsCapacityPerLevel, record.heroCapacityPerLevel,
        record.buildGemCost, record.upgradeGemBaseCost)
    {
        id = record.id;
        nameKey = record.nameKey;
        shortNameKey = record.shortNameKey;
        descriptionKey = record.descriptionKey;
        functionKey = record.functionKey;
        retired = record.retired;
        catalogHidden = record.catalogHidden;
    }

    public int UpgradeCost(int currentLevel)
    {
        if (currentLevel < 1 || currentLevel >= maxLevel) return 0;
        return upgradeBaseCost + currentLevel * upgradeBaseCost;
    }

    public int UpgradeGemCost(int currentLevel)
    {
        if (currentLevel < 1 || currentLevel >= maxLevel || upgradeGemBaseCost <= 0) return 0;
        return upgradeGemBaseCost + Math.Max(0, currentLevel - 1) / 2;
    }

    public string BenefitAt(int level)
    {
        level = Math.Max(1, level);
        switch (type)
        {
            case NexusBuildingType.NexusCore:
                return "Área de construção " + NexusBaseRules.BuildRadiusForCore(level) + " • limite de edifícios Nível " + level;
            case NexusBuildingType.Altar:
                return "Invocações • bônus de raridade do portal Nível " + level;
            case NexusBuildingType.Temple:
                return "Síntese • transferência e chances melhoradas no Nível " + level;
            case NexusBuildingType.MemoryHall:
                return GameText.Get("building.MemoryHall.function");
            case NexusBuildingType.AdvancementHall:
                return "Avanço estelar • prepara catalisadores e heróis até ★" + Math.Min(7, level + 1);
            case NexusBuildingType.TowerGate:
                return "Acesso à preparação e à Torre";
            case NexusBuildingType.Storage:
                return "+" + (globalGoldCapacityPerLevel * level) + " ouro • +" + (globalMaterialsCapacityPerLevel * level) + " materiais";
            case NexusBuildingType.Forge:
                return GameText.Get("items70.arsenalBenefit", GameText.Arg("level", level),
                    GameText.Arg("gold", globalGoldCapacityPerLevel * level), GameText.Arg("materials", globalMaterialsCapacityPerLevel * level));
            case NexusBuildingType.Smithy:
                return "Ferraria Nível " + level + " • reduz penalidade em armas e armaduras metálicas";
            case NexusBuildingType.Carpentry:
                return "Carpintaria Nível " + level + " • melhora arcos, bestas, cajados e componentes de madeira";
            case NexusBuildingType.ReinforcementFacility:
                return "Reforço Nível " + level + " • sustenta equipamentos de rank elevado";
            case NexusBuildingType.EquipmentWorkshop:
                return GameText.Get("items70.workshopBenefit", GameText.Arg("level", level),
                    GameText.Arg("gold", globalGoldCapacityPerLevel * level), GameText.Arg("materials", globalMaterialsCapacityPerLevel * level));
            case NexusBuildingType.MagicResearchLaboratory:
                return "Pesquisa mágica Nível " + level + " • novas linhas de estudo e aprendizado";
            case NexusBuildingType.AlchemyLaboratory:
                return "Alquimia Nível " + level + " • síntese de reagentes e poções";
            case NexusBuildingType.Library:
                return "Biblioteca Nível " + level + " • aprendizado e refinamento arcano";
            case NexusBuildingType.MagicHall:
                return "Salão integrado Nível " + level + " • pesquisa, biblioteca e alquimia no mesmo complexo";
            case NexusBuildingType.TacticsRoom:
                return "Doutrina Nível " + level + " • formações e comandos pesquisáveis";
            case NexusBuildingType.CombatShop:
                return "Catálogo Nível " + level + " • livros suplementares comprados com gemas";
            case NexusBuildingType.TrainingGround:
                return "Treinamento com eficiência x" + level;
            case NexusBuildingType.Inn:
            case NexusBuildingType.Residence:
                return "Espaço para " + (heroCapacityPerLevel * level) + " heróis";
            case NexusBuildingType.Refectory:
                return "Cafeteria Nível " + level + " • alimentação melhora moral e recuperação mental";
            case NexusBuildingType.Garden:
                return "Conforto e decoração da base";
            case NexusBuildingType.Custom:
                return "Nível " + level + " • " + (goldPerHour * level) + " ouro/h • " +
                    (materialsPerHour * level) + " materiais/h • +" +
                    (globalMaterialsCapacityPerLevel * level) + " de capacidade de materiais";
            default:
                return "Defesa e observação do perímetro Nível " + level;
        }
    }

    public string StageAt(int level)
    {
        level = Math.Max(1, Math.Min(maxLevel, level));
        if (level == 1) return "Estrutura simples equipada somente com o necessário.";
        if (level == 2) return "Estrutura expandida; libera a instalação de anexos compatíveis.";
        if (level == 3) return "Segundo andar liberado e setores de trabalho aprimorados.";
        if (level <= 5) return "Setores especializados e capacidade operacional ampliados.";
        if (level <= 7) return "Complexo avançado com processos integrados e melhor eficiência.";
        if (level <= 9) return "Instalação de elite, preparada para projetos de alto rank.";
        return "Nível máximo: referência tecnológica e artesanal da cidade.";
    }
}

public static class NexusBuildingCatalog
{
    static readonly NexusBuildingDefinition[] definitions = LoadDefinitions();

    static NexusBuildingDefinition[] LoadDefinitions()
    {
        BuildingCatalogDocument document = ContentCatalogLoader.Load<BuildingCatalogDocument>(
            "Content/v1/buildings", 1);
        if (document.entries == null || document.entries.Length == 0)
            throw new InvalidOperationException("Catálogo de construções vazio.");
        var result = new NexusBuildingDefinition[document.entries.Length];
        for (int i = 0; i < result.Length; i++) result[i] = new NexusBuildingDefinition(document.entries[i]);
        return result;
    }

    static readonly NexusBuildingDefinition[] activeDefinitions = Array.FindAll(definitions,
        value => !value.retired && !value.catalogHidden);

    public static IReadOnlyList<NexusBuildingDefinition> All => activeDefinitions;

    public static bool IsRetired(NexusBuildingType type)
    {
        NexusBuildingDefinition definition = Get(type);
        return definition != null && definition.retired;
    }

    public static NexusBuildingDefinition Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        for (int i = 0; i < definitions.Length; i++)
            if (string.Equals(definitions[i].id, id, StringComparison.Ordinal)) return definitions[i];
        return null;
    }

    public static NexusBuildingDefinition Get(NexusBuildingState building)
    {
        if (building == null) return null;
        return string.IsNullOrEmpty(building.contentId) ? Get(building.type) : Get(building.contentId);
    }

    public static NexusBuildingDefinition Get(NexusBuildingType type)
    {
        if (type == NexusBuildingType.Custom) return null;
        for (int i = 0; i < definitions.Length; i++)
            if (definitions[i].type == type) return definitions[i];
        return null;
    }
}
