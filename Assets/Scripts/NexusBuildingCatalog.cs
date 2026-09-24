using System;
using System.Collections.Generic;

/// <summary>
/// Immutable, data-oriented definitions for every Nexus structure. Gameplay
/// rules and presentation consume this catalog so balance values live in one place.
/// </summary>
[Serializable]
public sealed class NexusBuildingDefinition
{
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
            case NexusBuildingType.AdvancementHall:
                return "Avanço estelar • prepara catalisadores e heróis até ★" + Math.Min(7, level + 1);
            case NexusBuildingType.TowerGate:
                return "Acesso à preparação e à Torre";
            case NexusBuildingType.Storage:
                return "+" + (globalGoldCapacityPerLevel * level) + " ouro • +" + (globalMaterialsCapacityPerLevel * level) + " materiais";
            case NexusBuildingType.Forge:
                return "Arsenal Nível " + level + " • +" + (globalMaterialsCapacityPerLevel * level) +
                    " de capacidade • suporta anexos a partir do Nível 2";
            case NexusBuildingType.Smithy:
                return "Ferraria Nível " + level + " • reduz penalidade em armas e armaduras metálicas";
            case NexusBuildingType.Carpentry:
                return "Carpintaria Nível " + level + " • melhora arcos, bestas, cajados e componentes de madeira";
            case NexusBuildingType.ReinforcementFacility:
                return "Reforço Nível " + level + " • sustenta equipamentos de rank elevado";
            case NexusBuildingType.EquipmentWorkshop:
                return "Oficina integrada Nível " + level + " • +" + (globalMaterialsCapacityPerLevel * level) +
                    " de capacidade • todos os anexos trabalham como uma instalação";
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
    static readonly NexusBuildingDefinition[] definitions =
    {
        new NexusBuildingDefinition(NexusBuildingType.NexusCore, "Centro da Cidade", "CENTRO",
            "Sede administrativa da cidade. Controla a expansão e o nível máximo das instalações, sem produzir ouro.",
            "Progressão da cidade", 0, 8, 10, 1, 1, 2, 2, true, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Altar, "Sala de Invocação", "INVOCAÇÃO",
            "Canaliza gemas para convocar novas pessoas para a cidade.",
            "Abre Invocação", 40, 14, 10, 1, 1, buildGemCost: 4, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.Temple, "Câmara de Síntese", "SÍNTESE",
            "Transfere atributos e, raramente, habilidades ou traços entre heróis.",
            "Abre Síntese", 35, 14, 10, 1, 1, buildGemCost: 4, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.AdvancementHall, "Salão do Avanço", "AVANÇO",
            "Anexo ritual da Câmara de Síntese. Combina pedras elementais e torna possível elevar o grau estelar dos heróis.",
            "Avançar herói", 20, 11, 10, 2, 1, 2, 1, buildGemCost: 4, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.TowerGate, "Portão do Espaço-Tempo", "PORTÃO",
            "Estabiliza a passagem para os andares já alcançados da Torre Infinita.",
            "Abre Preparação e Torre", 0, 0, 1, 1, 1, 2, 1, true, buildGemCost: 0, upgradeGemBaseCost: 0),
        new NexusBuildingDefinition(NexusBuildingType.Inn, "Dormitório", "DORMITÓRIO",
            "Abriga heróis, permite descanso e serve como ponto de convivência.",
            "Abre Heróis e Equipe", 8, 6, 10, 1, 5, heroCapacityPerLevel: 10, buildGemCost: 2, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Storage, "Armazém", "ARMAZÉM",
            "Protege ouro e materiais. Produção para quando a capacidade está cheia.",
            "Armazenamento e inventário", 10, 4, 10, 1, 3,
            globalGoldCapacityPerLevel: 1500, globalMaterialsCapacityPerLevel: 80, buildGemCost: 2, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Forge, "Arsenal", "ARSENAL",
            "Mantém o arsenal e concentra melhorias de armas e armaduras.",
            "Abre Itens, fabricação e equipamentos", 16, 9, 10, 1, 1,
            globalMaterialsCapacityPerLevel: 100, buildGemCost: 4, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.TrainingGround, "Campo de Treino", "TREINO",
            "Prepara tendências de crescimento e permite desenvolver técnicas pelo uso; não concede EXP.",
            "Abre Preparação", 12, 8, 10, 1, 2, 2, 1, buildGemCost: 3, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Refectory, "Cafeteria", "CAFETERIA",
            "Anexo do Dormitório. Melhora a qualidade das refeições, a moral e a recuperação mental.",
            "Alimentação e recuperação", 9, 7, 10, 1, 5, buildGemCost: 2, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Residence, "Residência", "RESIDÊNCIA",
            "Amplia o espaço para habitantes sem ocupar os alojamentos principais.",
            "Capacidade de heróis", 7, 6, 10, 2, 4, heroCapacityPerLevel: 2, buildGemCost: 2, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Garden, "Jardim de Éter", "JARDIM",
            "Uma área tranquila que humaniza a ilha e recebe heróis ociosos.",
            "Decoração e convivência", 4, 4, 10, 1, 6, buildGemCost: 1, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Watchtower, "Torre de Vigia", "VIGIA",
            "Observa o vazio ao redor da ilha e prepara futuras funções defensivas.",
            "Defesa futura", 14, 8, 10, 2, 4, buildGemCost: 3, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.Smithy, "Forja", "FORJA",
            "Anexo metálico do Arsenal. Abriga fornos, bigornas e ferramentas de ferraria.",
            "Fabricação metálica", 18, 10, 10, 2, 2, buildGemCost: 4, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.Carpentry, "Carpintaria", "CARPINTARIA",
            "Anexo do Arsenal para cabos, arcos, bestas, cajados e estruturas de madeira.",
            "Componentes de madeira", 14, 8, 10, 2, 2, buildGemCost: 3, upgradeGemBaseCost: 1),
        new NexusBuildingDefinition(NexusBuildingType.ReinforcementFacility, "Instalação de Reforço", "REFORÇO",
            "Anexo do Arsenal que tempera, estabiliza e reforça equipamentos de rank elevado.",
            "Reforço de equipamentos", 22, 12, 10, 2, 2, buildGemCost: 5, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.EquipmentWorkshop, "Oficina de Equipamentos", "OFICINA",
            "Complexo formado pela fusão do Arsenal, Forja, Carpintaria e Instalação de Reforço.",
            "Fabricação integrada", 0, 18, 10, 2, 1, 3, 3,
            globalMaterialsCapacityPerLevel: 200, buildGemCost: 0, upgradeGemBaseCost: 3),
        new NexusBuildingDefinition(NexusBuildingType.MagicResearchLaboratory, "Laboratório de Pesquisa Mágica", "PESQUISA MÁGICA",
            "Investiga fenômenos arcanos e prepara magos para descobrir novas linhas de habilidade.",
            "Pesquisa mágica", 28, 14, 10, 2, 1, 2, 2, buildGemCost: 7, upgradeGemBaseCost: 3),
        new NexusBuildingDefinition(NexusBuildingType.AlchemyLaboratory, "Laboratório de Alquimia", "ALQUIMIA",
            "Anexo arcano que combina materiais em reagentes, pedras e poções consumíveis.",
            "Criar poções", 24, 12, 10, 2, 1, 2, 1, buildGemCost: 6, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.Library, "Biblioteca", "BIBLIOTECA",
            "Anexo de estudo onde magos aprendem, documentam e refinam seu conhecimento.",
            "Estudo arcano", 20, 10, 10, 2, 1, 2, 1, buildGemCost: 5, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.MagicHall, "Salão Mágico", "SALÃO MÁGICO",
            "Superestrutura formada pela Pesquisa Mágica, Alquimia e Biblioteca interligadas.",
            "Pesquisa e alquimia integradas", 0, 20, 10, 2, 1, 3, 3, buildGemCost: 0, upgradeGemBaseCost: 4),
        new NexusBuildingDefinition(NexusBuildingType.TacticsRoom, "Sala de Táticas", "TÁTICAS",
            "Analisa expedições e permite pesquisar novas formações e comandos para os líderes.",
            "Pesquisar táticas", 22, 11, 10, 2, 1, 2, 2, buildGemCost: 5, upgradeGemBaseCost: 2),
        new NexusBuildingDefinition(NexusBuildingType.CombatShop, "Loja de Combate", "LOJA",
            "Comercializa livros de técnicas suplementares, utilitárias e civis por gemas.",
            "Comprar livros de habilidade", 26, 12, 10, 2, 1, 2, 2, buildGemCost: 6, upgradeGemBaseCost: 2)
    };

    static readonly NexusBuildingDefinition[] activeDefinitions = Array.FindAll(definitions,
        value => !IsRetired(value.type) && value.type != NexusBuildingType.TowerGate);

    public static IReadOnlyList<NexusBuildingDefinition> All => activeDefinitions;

    public static bool IsRetired(NexusBuildingType type)
    {
        // Kept only as serialization aliases for old campaigns. Their roles
        // are now covered by the newer structured facilities.
        return type == NexusBuildingType.Storage || type == NexusBuildingType.Residence ||
            type == NexusBuildingType.Garden || type == NexusBuildingType.Watchtower ||
            type == NexusBuildingType.CombatShop;
    }

    public static NexusBuildingDefinition Get(NexusBuildingType type)
    {
        for (int i = 0; i < definitions.Length; i++)
            if (definitions[i].type == type) return definitions[i];
        return null;
    }
}
