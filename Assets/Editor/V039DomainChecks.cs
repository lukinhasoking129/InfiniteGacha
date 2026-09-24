using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Focused checks for v0.39 waiting-room layout, advancement and gifts.</summary>
public static class V039DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.39.0")]
    public static void RunMenu() { Debug.Log("[v0.39] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.39] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        NexusBuildingDefinition hallDefinition = NexusBuildingCatalog.Get(NexusBuildingType.AdvancementHall);
        Check(hallDefinition != null && hallDefinition.name == "Salão do Avanço" && NexusBaseRules.IsAnnex(hallDefinition.type),
            "Salão do Avanço não foi registrado como anexo.", ref checks);

        var layout = new GameSaveData { nexusBuildings = new List<NexusBuildingState>() };
        NexusBaseRules.InitializeNewLayout(layout);
        bool plazaClear = true;
        foreach (NexusBuildingState building in layout.nexusBuildings)
            if (building != null && building.type != NexusBuildingType.TowerGate &&
                Math.Abs(building.gridX) <= 1 && Math.Abs(building.gridZ) <= 1) plazaClear = false;
        Check(plazaClear && NexusBaseRules.FindFirst(layout, NexusBuildingType.Temple).gridX < 0 &&
            NexusBaseRules.FindFirst(layout, NexusBuildingType.Altar).gridX > 0,
            "Layout inicial não preserva a praça central e o anel funcional.", ref checks);

        var oldStarter = new GameSaveData { nexusLayoutVersion = 12, nexusBuildings = new List<NexusBuildingState>
        {
            B("core-old", NexusBuildingType.NexusCore, 0, 0), B("altar-old", NexusBuildingType.Altar, 3, 2),
            B("temple-old", NexusBuildingType.Temple, -3, 2), B("training-old", NexusBuildingType.TrainingGround, 3, -2),
            B("gate-old", NexusBuildingType.TowerGate, 0, 9), B("inn-old", NexusBuildingType.Inn, -3, -2),
            B("forge-old", NexusBuildingType.Forge, 0, -4)
        }};
        NexusBaseRules.EnsureLayout(oldStarter);
        Check(NexusBaseRules.FindFirst(oldStarter, NexusBuildingType.NexusCore).gridX == -4 &&
            NexusBaseRules.FindFirst(oldStarter, NexusBuildingType.Temple).gridZ == 3,
            "Layout inicial antigo intacto não migrou para o anel da praça.", ref checks);

        var save = SaveForAdvancement();
        string message;
        Check(NexusBaseRules.CanStartBuild(save, NexusBuildingType.AdvancementHall, out message),
            "Salão não pode ser iniciado junto à Câmara Nível 2: " + message, ref checks);
        NexusBuildingState placed;
        Check(NexusBaseRules.TryPlace(save, NexusBuildingType.AdvancementHall, 1, 0, 0, out placed, out message),
            "Salão não foi posicionado encostado à Câmara: " + message, ref checks);
        Check(!NexusBaseRules.CanPlaceAt(save, NexusBuildingType.AdvancementHall, 4, 4, 0, null, out message),
            "Salão foi aceito longe da Câmara de Síntese.", ref checks);

        RankedMaterialRules.Add(save, RankedMaterialKind.LowWindAttributeStone, EquipmentRank.D, 1, "Teste");
        RankedMaterialRules.Add(save, RankedMaterialKind.LowFireAttributeStone, EquipmentRank.D, 1, "Teste");
        RankedMaterialRules.Add(save, RankedMaterialKind.LowWaterAttributeStone, EquipmentRank.D, 1, "Teste");
        Check(AdvancementRules.TrySynthesizeLowStone(save, out message) &&
            RankedMaterialRules.Count(save, RankedMaterialKind.AdvancementStoneLow, EquipmentRank.D) == 1 &&
            RankedMaterialRules.Count(save, RankedMaterialKind.LowWindAttributeStone, EquipmentRank.F) == 0 &&
            RankedMaterialRules.Count(save, RankedMaterialKind.LowFireAttributeStone, EquipmentRank.F) == 0 &&
            RankedMaterialRules.Count(save, RankedMaterialKind.LowWaterAttributeStone, EquipmentRank.F) == 0,
            "Receita Vento + Fogo + Água não produziu exatamente uma Pedra de Avanço Menor: " + message, ref checks);
        Check(NexusRules.Promote(save, save.heroes[0].instanceId, out message) && save.heroes[0].starGrade == 2 &&
            RankedMaterialRules.Count(save, RankedMaterialKind.AdvancementStoneLow, EquipmentRank.D) == 0,
            "Promoção não consumiu o catalisador no Salão: " + message, ref checks);

        var withoutHall = SaveForAdvancement();
        RankedMaterialRules.Add(withoutHall, RankedMaterialKind.AdvancementStoneLow, EquipmentRank.D, 1, "Teste");
        Check(!NexusRules.Promote(withoutHall, withoutHall.heroes[0].instanceId, out message) && message.Contains("Salão do Avanço"),
            "Atalho de promoção contornou a construção obrigatória.", ref checks);

        var giftSave = SaveForAdvancement();
        HeroInstance recipient = giftSave.heroes[0];
        giftSave.gold = 1000000;
        int strength = recipient.strength, intelligence = recipient.intelligence, resistance = recipient.resistance,
            agility = recipient.agility, experience = recipient.experience;
        bool resolved = CombatShopRules.BuyGift(giftSave, recipient, CombatShopRules.Gifts[0], out message);
        Check(resolved && giftSave.gold == 999400 && recipient.strength == strength && recipient.intelligence == intelligence &&
            recipient.resistance == resistance && recipient.agility == agility && recipient.experience == experience,
            "Presente abaixo de 10 mil alterou progressão de combate ou não consumiu ouro.", ref checks);

        bool rejectionFound = message.Contains("recusou");
        recipient.masterApproval = recipient.summoningAcceptance = 0;
        recipient.temperament = HeroTemperament.Ruthless;
        for (int i = 0; i < 64 && !rejectionFound; i++)
        {
            CombatShopRules.BuyGift(giftSave, recipient, CombatShopRules.Gifts[0], out message);
            rejectionFound = message.Contains("recusou");
        }
        Check(rejectionFound, "Preferências pessoais nunca permitiram rejeitar um presente.", ref checks);
        return checks;
    }

    static GameSaveData SaveForAdvancement()
    {
        var hero = new HeroInstance
        {
            instanceId = "v039-hero", displayName = "Mira Dorn", isAlive = true,
            level = 10, starGrade = 1, potential = 100, maxHealth = 80, currentHealth = 80,
            strength = 20, intelligence = 12, resistance = 18, agility = 17,
            attack = 20, defense = 18, focus = 12, willpower = 25,
            masterApproval = 50, summoningAcceptance = 50, visualSeed = 390039,
            skills = new List<string>(), abilities = new List<HeroSkillInstance>(), traits = new List<HeroTraitInstance>(),
            bonds = new List<HeroBond>(), aptitudes = new List<HeroAptitudeInstance>(),
            weaponAffinities = new List<HeroWeaponAffinity>(), weaponPractice = new List<HeroWeaponPractice>(),
            missionHistory = new List<HeroMissionRecord>()
        };
        var save = new GameSaveData
        {
            tutorialCompleted = true, introductionCleared = true, nexusMaterials = 500, heroEssence = 50, gems = 100,
            heroes = new List<HeroInstance> { hero }, partyHeroIds = new List<string>(),
            nexusBuildings = new List<NexusBuildingState>
            {
                new NexusBuildingState { instanceId = "core", type = NexusBuildingType.NexusCore, level = 10, gridX = -4, gridZ = 0 },
                new NexusBuildingState { instanceId = "temple", type = NexusBuildingType.Temple, level = 2, gridX = 0, gridZ = 0 }
            }
        };
        NexusBaseRules.EnsureLayout(save);
        return save;
    }

    static NexusBuildingState B(string id, NexusBuildingType type, int x, int z) =>
        new NexusBuildingState { instanceId = id, type = type, gridX = x, gridZ = z, level = 1 };

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
