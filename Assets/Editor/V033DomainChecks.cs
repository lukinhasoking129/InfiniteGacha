using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Regression checks for the v0.33 Nexus, magic facilities and special missions.</summary>
public static class V033DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.33.0")]
    public static void RunMenu() { Debug.Log("[v0.33] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.33] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        GameSaveData baseSave = Save(7331);
        baseSave.nexusBuildings = new List<NexusBuildingState>
        {
            Building("core", NexusBuildingType.NexusCore, 0, -5, 10),
            Building("research", NexusBuildingType.MagicResearchLaboratory, 3, 0, 2),
            Building("alchemy", NexusBuildingType.AlchemyLaboratory, 5, 0, 2),
            Building("library", NexusBuildingType.Library, 5, 1, 2),
            Building("tactics", NexusBuildingType.TacticsRoom, -4, 0, 2)
        };
        Check(NexusBaseRules.CanFuseMagicHall(baseSave, "research", out string message) &&
            NexusBaseRules.TryFuseMagicHall(baseSave, "research", out message) &&
            NexusBaseRules.FindFirst(baseSave, NexusBuildingType.MagicHall) != null &&
            NexusBaseRules.FindFirst(baseSave, NexusBuildingType.AlchemyLaboratory) == null,
            "A rede mágica não formou o Salão Mágico.", ref checks);

        HeroInstance mage = Hero("mage", "Iria Venn", HeroRole.Arcanist);
        mage.magicAffinity = MagicAffinity.Fire;
        baseSave.heroes.Add(mage);
        NexusBuildingState hall = NexusBaseRules.FindFirst(baseSave, NexusBuildingType.MagicHall);
        hall.chiefWorkerId = mage.instanceId;
        baseSave.gold = 99999;
        RankedMaterialRules.Add(baseSave, RankedMaterialKind.LowFireAttributeStone, EquipmentRank.F, 20, "Teste");
        RankedMaterialRules.Add(baseSave, RankedMaterialKind.ArcaneFiber, EquipmentRank.F, 20, "Teste");
        var potionRequest = new PotionCraftingRequest
        {
            type = PotionType.FireResistance,
            primaryMaterial = RankedMaterialKind.LowFireAttributeStone,
            catalyst = RankedMaterialKind.ArcaneFiber,
            mode = CraftingMode.Manual,
            difficulty = CraftingDifficulty.Normal
        };
        var games = new HashSet<CraftingMinigameType>();
        for (int i = 0; i < 4; i++)
        {
            Check(MagicFacilityRules.TryBeginManual(baseSave, potionRequest, out PotionManualSession session, out message),
                "A síntese manual de poção não iniciou: " + message, ref checks);
            games.Add(session.minigame);
        }
        Check(games.Count == 4 && games.Contains(CraftingMinigameType.RhythmTrial),
            "Os quatro minijogos alquímicos não alternaram ou Ritmo ficou ausente.", ref checks);

        baseSave.nexusMaterials = 999;
        baseSave.trainingSupplies = 99;
        Check(TacticsResearchRules.TryResearch(baseSave, NexusBaseRules.FindFirst(baseSave, NexusBuildingType.TacticsRoom), out message) &&
            TacticsResearchRules.IsOrderUnlocked(baseSave, SquadOrder.Retreat),
            "A Sala de Táticas não liberou sua primeira doutrina.", ref checks);

        GameSaveData towerSave = Save(99173);
        var party = new List<HeroInstance>();
        for (int i = 0; i < 10; i++) { HeroInstance hero = Hero("special-" + i, "Herói " + (i + 1), HeroRole.Vanguard); party.Add(hero); towerSave.heroes.Add(hero); }
        MissionRun special = MissionSimulation.Create(party, TowerRules.StableFloorSeed(towerSave, 10), 10, towerSave);
        Check(special.isSpecialMission && special.splitDeployment && special.secondTeamStartIndex == 5 && special.twinGoddessStatueMode > 0,
            "O 10º andar não foi criado como operação especial de duas equipes.", ref checks);
        Check(!string.IsNullOrWhiteSpace(special.primaryObjectiveText) && special.primaryObjectiveText.Contains("Estátua das Deusas Gêmeas"),
            "O objetivo especial foi inicializado antes do papel da estátua.", ref checks);
        Check(TowerRules.PreEntryIntel(towerSave, 10).Contains("Estátua das Deusas Gêmeas") &&
            TowerRules.PreEntryIntel(towerSave, 10).Contains("10 heróis"),
            "O dossiê do 10º andar omitiu a estátua ou a exigência das equipes.", ref checks);

        HeroInstance armed = party[0];
        EquipmentInstance dagger = EquipmentGachaRules.CreateCraftedItem(towerSave, EquipmentKind.Weapon, HeroWeapon.Dagger,
            HeroArmor.None, EquipmentRank.C, EquipmentRankModifier.Standard, 8127, "Oficina de teste", "Excelente",
            RankedMaterialKind.IronOre, RankedMaterialKind.Leather);
        armed.storedSecondaryWeaponId = dagger.instanceId;
        PotionInstance potion = new PotionInstance { instanceId = "potion-test", displayName = "Poção de Cura", type = PotionType.Healing,
            rank = EquipmentRank.D, potency = 50, quantity = 2 };
        towerSave.potions.Add(potion);
        Check(CargoItemRules.TryCycleConsumable(towerSave, armed, out message),
            "O consumível não pôde ser equipado pelo sistema de carga: " + message, ref checks);
        MissionRun equipped = MissionSimulation.Create(new List<HeroInstance> { armed }, TowerRules.StableFloorSeed(towerSave, 3), 3, towerSave);
        Check(equipped.heroes[0].storedSecondaryEquipmentId == dagger.instanceId && equipped.heroes[0].consumableId == potion.instanceId,
            "Arma guardada ou consumível não chegou à missão.", ref checks);

        HeroSkillRules.AddDevelopedAbility(armed, "Berserk", "Mental", "Sobrevivência", "Fúria temporária.");
        HeroSkillRules.Ensure(armed);
        MissionRun berserkRun = MissionSimulation.Create(new List<HeroInstance> { armed }, TowerRules.StableFloorSeed(towerSave, 4), 4, towerSave);
        CombatUnit unit = berserkRun.heroes[0];
        Check(unit.hasBerserk && unit.berserkDurationSeconds > 0 && unit.berserkCrashSeconds > 0 && unit.berserkCrashPenaltyPercent > 0,
            "Berserk não possui duração e exaustão posterior.", ref checks);
        return checks;
    }

    static GameSaveData Save(int seed)
    {
        var save = new GameSaveData { worldSeed = seed, tutorialCompleted = true, tutorialStage = (int)TutorialStage.Completed };
        WorldGenerationRules.UpgradeSave(save);
        return save;
    }

    static NexusBuildingState Building(string id, NexusBuildingType type, int x, int z, int level) => new NexusBuildingState
    { instanceId = id, type = type, gridX = x, gridZ = z, level = level };

    static HeroInstance Hero(string id, string name, HeroRole role)
    {
        var hero = new HeroInstance
        {
            instanceId = id, displayName = name, profession = "Aventureiro", role = role, starGrade = 3, level = 8,
            potential = 62, maxHealth = 120, currentHealth = 120, strength = 22, intelligence = 24, resistance = 20,
            agility = 19, attack = 26, defense = 12, focus = 20, willpower = 18, morale = 75, trust = 55,
            courage = 65, teamwork = 62, isAlive = true
        };
        HeroIdentityRules.UpgradeHero(hero);
        return hero;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
