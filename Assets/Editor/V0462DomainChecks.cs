using System;
using UnityEditor;
using UnityEngine;

public static class V0462DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            int count = RunAll();
            Debug.Log("[V0462 Domain] PASSOU: " + count + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    public static int RunAll()
    {
        int count = V046ContentValidation.ValidateAll();
        MissionContentDocument data = ContentCatalogLoader.Load<MissionContentDocument>(
            "Content/v1/mission-content", 1);
        var bow = new CombatUnit { weapon = HeroWeapon.Bow };
        var staff = new CombatUnit { weapon = HeroWeapon.Staff };
        foreach (BiomeContentRecord entry in data.biomes)
        {
            BattlefieldType biome = (BattlefieldType)entry.legacyType;
            Check(BattlefieldRules.Name(biome) == entry.name && BattlefieldRules.Effect(biome) == entry.effect &&
                BattlefieldRules.TextureResourcePath(biome) == entry.textureResourcePath &&
                BattlefieldRules.DefenseBonus(biome) == entry.defenseBonus &&
                Math.Abs(BattlefieldRules.SpeedMultiplier(biome) - entry.speedMultiplier) < 0.0001f &&
                Math.Abs(BattlefieldRules.RangeMultiplier(biome, bow) - entry.rangedRangeMultiplier) < 0.0001f &&
                BattlefieldRules.AttackPercent(biome, bow) == entry.rangedAttackPercent &&
                BattlefieldRules.AttackPercent(biome, staff) == entry.magicAttackPercent,
                "Bioma não corresponde aos efeitos em dados: " + entry.id, ref count);
        }
        foreach (MissionObjectiveContentRecord entry in data.objectives)
        {
            MissionObjectiveType type = (MissionObjectiveType)entry.legacyType;
            Check(MissionObjectiveRules.Name(type) == entry.name &&
                MissionObjectiveRules.UsesContinuousPressure(type) == entry.continuousPressure,
                "Objetivo não corresponde ao JSON: " + entry.id, ref count);
        }
        var save = new GameSaveData { worldSeed = 460002,
            worldEnemyArchetype = WorldEnemyArchetype.Goblins };
        for (int band = 0; band < data.arcs.Length; band++)
        {
            NarrativeArcContentRecord arc = data.arcs[band];
            TowerFloorRecord record = TowerRules.Record(save, band * 10 + 1, true);
            Check(record.narrativeArcId == arc.id &&
                record.narrativeTitle == arc.titlePrefix + " • capítulo 1" &&
                record.narrativeSummary == arc.summary &&
                record.enemyArchetype == (WorldEnemyArchetype)arc.enemyArchetype,
                "Arco não corresponde ao JSON: " + arc.id, ref count);
        }
        foreach (SpecialFloorContentRecord special in data.specialFloors)
        {
            TowerFloorRecord record = TowerRules.Record(save, special.floor, true);
            Check(record.narrativeArcId == special.arcId && record.narrativeTitle == special.title &&
                record.narrativeSummary == special.summary && record.storyClue == special.clue &&
                record.objectiveType == (MissionObjectiveType)special.objectiveType &&
                record.objectivePhaseCount == special.phases &&
                record.battlefield == (BattlefieldType)special.battlefield &&
                record.mapScale == (MissionMapScale)special.mapScale,
                "Andar especial não corresponde ao JSON: " + special.floor, ref count);
        }
        string snapshot = JsonUtility.ToJson(save);
        GameSaveData restored = JsonUtility.FromJson<GameSaveData>(snapshot);
        TowerFloorRecord oldFloor = TowerRules.Record(restored, 10, false);
        Check(oldFloor != null && oldFloor.narrativeTitle == TowerRules.Record(save, 10, false).narrativeTitle &&
            oldFloor.definitionVersion == TowerRules.CurrentDefinitionVersion,
            "Definição persistida de andar foi rerrolada ao carregar.", ref count);
        return count;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
