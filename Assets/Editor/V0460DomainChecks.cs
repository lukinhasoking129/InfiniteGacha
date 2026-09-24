using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Isolated data-only addition and legacy-save compatibility fixtures.</summary>
public static class V0460DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            int checks = RunAll();
            Debug.Log("[V0460 Domain] PASSOU: " + checks + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    public static int RunAll()
    {
        int checks = V046ContentValidation.ValidateAll();
        NexusBuildingDefinition legacy = NexusBuildingCatalog.Get(NexusBuildingType.Inn);
        Check(legacy != null && legacy.id == "Inn" && legacy.heroCapacityPerLevel == 10 &&
            legacy.buildCost == 8, "Definição legada do Dormitório mudou.", ref checks);
        NexusBuildingDefinition observatory = NexusBuildingCatalog.Get("route-observatory");
        Check(observatory != null && observatory.type == NexusBuildingType.Custom &&
            observatory.materialsPerHour == 2 && observatory.localMaterialsCapacity == 24 &&
            ContainsCatalog(observatory), "Construção adicional não foi carregada apenas do JSON.", ref checks);

        var save = new GameSaveData { tutorialCompleted = true, worldSeed = 4600,
            gems = 30, nexusMaterials = 100, gold = 1000 };
        NexusBaseRules.InitializeNewLayout(save);
        int x = 0, z = 0;
        string message;
        bool found = false;
        for (int row = -5; row <= 5 && !found; row++)
            for (int column = -5; column <= 5 && !found; column++)
                if (NexusBaseRules.CanPlaceAt(save, observatory.id, column, row, 0, null, out message))
                { x = column; z = row; found = true; }
        Check(found, "Não existe posição livre para a construção por dados.", ref checks);
        int beforeMaterials = save.nexusMaterials, beforeGems = save.gems;
        Check(NexusBaseRules.TryPlace(save, observatory.id, x, z, 0, out NexusBuildingState placed, out message) &&
            placed.contentId == observatory.id && save.nexusMaterials == beforeMaterials - observatory.buildCost &&
            save.gems == beforeGems - observatory.buildGemCost,
            "Construção por dados não gastou custo/gravou ID.", ref checks);
        Check(!NexusBaseRules.CanPlaceAt(save, observatory.id, x, z, 0, null, out message),
            "Construção por dados aceitou sobreposição.", ref checks);
        NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore).level = 2;
        Check(NexusBaseRules.TryUpgrade(save, placed.instanceId, out message) && placed.level == 2,
            "Melhoria da construção por dados falhou.", ref checks);
        placed.lastProductionUtcTicks = TimeSpan.TicksPerHour;
        NexusEconomyRules.Accrue(save, TimeSpan.TicksPerHour * 2);
        Check(placed.storedMaterials >= 4f, "Produção por dados não alterou recursos.", ref checks);
        string serialized = JsonUtility.ToJson(save);
        GameSaveData loaded = JsonUtility.FromJson<GameSaveData>(serialized);
        NexusBaseRules.EnsureLayout(loaded);
        NexusBuildingState restored = NexusBaseRules.Find(loaded, placed.instanceId);
        Check(restored != null && restored.contentId == observatory.id && restored.level == 2 &&
            NexusBuildingCatalog.Get(restored) == observatory,
            "Save não preservou ID, posição e nível da construção por dados.", ref checks);
        var oldSave = new GameSaveData { nexusLayoutVersion = NexusBaseRules.CurrentLayoutVersion,
            nexusBuildings = new List<NexusBuildingState> { new NexusBuildingState
            { instanceId = "old_inn", type = NexusBuildingType.Inn, level = 2, gridX = 2, gridZ = 2 } } };
        NexusBaseRules.EnsureLayout(oldSave);
        Check(NexusBuildingCatalog.Get(oldSave.nexusBuildings[0]) == legacy &&
            oldSave.nexusBuildings[0].contentId == null,
            "Save antigo sem contentId perdeu a associação pelo enum numérico.", ref checks);

        var hero = new HeroInstance { instanceId = "v0460-skill", displayName = "Fixture", starGrade = 2,
            abilities = new List<HeroSkillInstance>
            {
                new HeroSkillInstance { skillId = "field_aid", displayName = "Primeiros socorros", level = 2,
                    category = "Conhecimento", activeCombat = false },
                new HeroSkillInstance { skillId = "pain_control", displayName = "Resistência à Dor", level = 2,
                    category = "Disciplina", activeCombat = false }
            } };
        Check(HeroSkillRules.TryCombineCompatibleSkills(hero, out message) &&
            HeroSkillRules.HasAbility(hero, "Guarda de socorro sob dor básica") &&
            !HeroSkillRules.HasAbility(hero, "Primeiros socorros"),
            "Nova receita JSON não combinou e assimilou as habilidades-matéria.", ref checks);
        var combat = new HeroCombatStats { attack = 10, defense = 5, focus = 5, range = 2,
            speed = 3, attackInterval = 1 };
        HeroSkillRules.ApplyPassiveCombatEffects(hero, ref combat);
        Check(combat.defense > 5, "Nova habilidade não teve efeito mecânico testável.", ref checks);
        return checks;
    }

    static bool ContainsCatalog(NexusBuildingDefinition target)
    {
        foreach (NexusBuildingDefinition definition in NexusBuildingCatalog.All)
            if (definition == target) return true;
        return false;
    }

    static void Check(bool condition, string message, ref int count)
    {
        if (!condition) throw new InvalidOperationException(message);
        count++;
    }
}
