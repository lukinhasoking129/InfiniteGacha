using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class V032DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.32.0")]
    public static void RunMenu() { Debug.Log("[v0.32] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.32] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        var save = new GameSaveData { worldSeed = 78311, tutorialCompleted = true, tutorialStage = (int)TutorialStage.Completed };
        WorldGenerationRules.UpgradeSave(save); NexusBaseRules.InitializeNewLayout(save);
        HeroInstance hero = Hero("replay-a", "Aren Vale"); save.heroes.Add(hero); save.partyHeroIds.Add(hero.instanceId);
        int seed = TowerRules.StableFloorSeed(save, 7);
        MissionRun first = MissionSimulation.Create(new List<HeroInstance> { hero }, seed, 7, save);
        string fingerprint = Fingerprint(first);
        save.worldDifficulty = (WorldDifficulty)(((int)save.worldDifficulty + 1) % Enum.GetValues(typeof(WorldDifficulty)).Length);
        save.worldEnemyArchetype = (WorldEnemyArchetype)(((int)save.worldEnemyArchetype + 1) % Enum.GetValues(typeof(WorldEnemyArchetype)).Length);
        MissionRun replay = MissionSimulation.Create(new List<HeroInstance> { hero }, seed, 7, save);
        Check(fingerprint == Fingerprint(replay), "Replay alterou objetivo, clima ou inimigos.", ref checks);
        MissionObjectiveType fixedObjective = replay.objectiveType;
        replay.objectiveStage = Math.Min(1, replay.objectiveStageCount - 1); replay.currentDepth = replay.objectiveStage + 1;
        replay.currentNodeId = (replay.objectiveStage + 1) * 10; replay.currentRoomType = TowerRoomType.Elite;
        TowerRules.SetStagePosition(replay, replay.objectiveStage); MissionSimulation.BeginOpenWorldStage(replay);
        Check(replay.objectiveType == fixedObjective, "Uma fase trocou o objetivo único do andar.", ref checks);
        Check(replay.objectiveStageCount >= 1 && replay.objectiveStageCount <= 4, "Quantidade de fases inválida.", ref checks);
        Check(CampaignRules.GemReward(new GameSaveData { selectedTowerFloor = 1 }) >= 4 &&
            CampaignRules.GoldReward(new GameSaveData { selectedTowerFloor = 1 }) >= 350, "Recompensas não foram ampliadas.", ref checks);
        Check(SummonRarityRules.PremiumRarity(0) == Rarity.Legendary && SummonRarityRules.PremiumRarity(799) == Rarity.Epic &&
            SummonRarityRules.PremiumRarity(800) == Rarity.Rare && SummonRarityRules.PremiumRarity(7199) == Rarity.Rare &&
            SummonRarityRules.PremiumRarity(7200) == Rarity.Uncommon, "Faixas premium incorretas.", ref checks);
        int premiumTwo = 0, premiumThree = 0, premiumFour = 0, premiumFive = 0;
        for (int roll = 0; roll < 10000; roll++)
        {
            Rarity rarity = SummonRarityRules.PremiumRarity(roll);
            if (rarity == Rarity.Uncommon) premiumTwo++;
            else if (rarity == Rarity.Rare) premiumThree++;
            else if (rarity == Rarity.Epic) premiumFour++;
            else if (rarity == Rarity.Legendary) premiumFive++;
        }
        Check(premiumTwo == 2800 && premiumThree == 6400 && premiumFour == 700 && premiumFive == 100 && premiumThree > premiumTwo,
            "A Premium não corresponde a 28%/64%/7%/1% ou ★3 não supera ★2.", ref checks);
        Check(ProceduralHeroGenerator.MagicChancePerTenThousand(SummonTier.Standard) == 0 &&
            ProceduralHeroGenerator.MagicChancePerTenThousand(SummonTier.Advanced) > 0 &&
            ProceduralHeroGenerator.MagicChancePerTenThousand(SummonTier.Premium) > ProceduralHeroGenerator.MagicChancePerTenThousand(SummonTier.Advanced),
            "Magos não estão exclusivos das duas invocações de gemas ou a Premium não possui vantagem.", ref checks);
        Check(TowerRules.PhaseCountForFloor(1, MissionObjectiveType.Survival, 17) == 1 &&
            TowerRules.PhaseCountForFloor(5, MissionObjectiveType.Elimination, 17) <= 2 &&
            TowerRules.PhaseCountForFloor(12, MissionObjectiveType.Defense, 17) <= 3,
            "Andares inferiores ainda podem nascer longos demais.", ref checks);
        bool highFloorCanHaveFour = false;
        for (int sample = 1; sample <= 64; sample++)
            highFloorCanHaveFour |= TowerRules.PhaseCountForFloor(50, MissionObjectiveType.Survival, sample * 104729) == 4;
        Check(highFloorCanHaveFour, "Quatro fases deixaram de existir nos andares altos.", ref checks);
        MissionRun lowFloor = MissionSimulation.Create(new List<HeroInstance> { hero }, TowerRules.StableFloorSeed(save, 2), 2, save);
        MissionRun highFloor = MissionSimulation.Create(new List<HeroInstance> { hero }, TowerRules.StableFloorSeed(save, 40), 40, save);
        Check(lowFloor.enemies.Count < highFloor.enemies.Count && lowFloor.enemies[0].maxHp < highFloor.enemies[0].maxHp &&
            lowFloor.enemies[0].attack < highFloor.enemies[0].attack,
            "Os andares iniciais não ficaram objetivamente menores e mais fáceis.", ref checks);
        MissionRun guidedFirst = MissionSimulation.CreateGuidedFirstFloor(new List<HeroInstance> { hero }, 9137, save);
        Check(guidedFirst.enemies.Count == 3, "A prova guiada do andar 1 não possui os três inimigos do equilíbrio acessível.", ref checks);
        Check(lowFloor.enemies.Count >= 2 && lowFloor.enemies[0].maxHp >= 24 && lowFloor.enemies[0].attack >= 6,
            "Os andares inferiores continuaram frágeis demais depois do reequilíbrio.", ref checks);

        // Current group-training contract: second slot at level 4; assigning
        // does not spend resources until the player starts the group session.
        NexusBuildingState training = NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround); training.level = 4;
        HeroInstance second = Hero("training-b", "Mira Dorn"); save.heroes.Add(second); save.trainingSupplies = 4;
        string message;
        Check(NexusTrainingRules.Capacity(save) == 2 && NexusTrainingRules.Assign(save, hero.instanceId, 0, out message) &&
            NexusTrainingRules.Assign(save, second.instanceId, 0, out message) && NexusTrainingRules.AssignedHeroes(save).Count == 2 &&
            save.trainingSupplies == 4 && NexusTrainingRules.TrainAssigned(save, hero.instanceId, out message) &&
            save.trainingSupplies == 2 && hero.experience == 0 && second.experience == 0,
            "Treino de grupo não consumiu recursos corretamente ou concedeu EXP.", ref checks);

        HeroInstance fusionHero = Hero("fusion-memory", "Kael Rowan");
        fusionHero.abilities.Clear(); fusionHero.skills.Clear(); fusionHero.skillGenerationVersion = HeroSkillRules.CurrentVersion;
        HeroSkillRules.AddDevelopedAbility(fusionHero, "Proficiência com espada básica", "Proficiência de arma", "Espada", "Teste");
        HeroSkillRules.AddDevelopedAbility(fusionHero, "Proficiência com escudo básica", "Proficiência de arma", "Escudo", "Teste");
        Check(HeroSkillRules.TryCombineCompatibleSkills(fusionHero, out message) &&
            !HeroSkillRules.HasAbility(fusionHero, "Proficiência com espada básica") &&
            HeroSkillRules.HasLearnedAbility(fusionHero, "Proficiência com espada básica"),
            "A combinação não registrou a proficiência de espada como assimilada.", ref checks);
        int fusedSkillCount = fusionHero.abilities.Count;
        HeroSkillRules.AddDevelopedAbility(fusionHero, "Proficiência com espada básica", "Proficiência de arma", "Espada", "Repetição indevida");
        Check(fusionHero.abilities.Count == fusedSkillCount && !HeroSkillRules.HasAbility(fusionHero, "Proficiência com espada básica"),
            "Uma habilidade já assimilada reapareceu como habilidade independente.", ref checks);

        int before = hero.experience;
        second.starGrade = 3; second.level = 6;
        Check(NexusRules.Synthesize(save, hero.instanceId, second.instanceId, out message) && hero.experience > before && hero.experience <= before + 12,
            "Síntese não concedeu a pequena EXP residual por estrelas.", ref checks);

        hero.relationshipCircleId = "circle-test"; hero.relationshipCircleName = "Velha guarda"; hero.relationshipCircleSize = 3;
        HeroInstance relationB = Hero("relation-b", "Celia Moon"); relationB.relationshipCircleId = "circle-test"; relationB.relationshipCircleSize = 3;
        HeroInstance relationC = Hero("relation-c", "Ilan Frost"); relationC.relationshipCircleId = "circle-test"; relationC.relationshipCircleSize = 3;
        int partial = HeroRelationshipRules.TeamSynergyBonus(hero, new List<HeroInstance> { hero, relationB });
        int complete = HeroRelationshipRules.TeamSynergyBonus(hero, new List<HeroInstance> { hero, relationB, relationC });
        Check(partial > 0 && complete > partial && complete == 5, "Bônus de círculo não é parcial/completo.", ref checks);

        int upgraded = 0;
        for (int i = 0; i < 10000; i++)
        {
            HeroInstance rolled = Hero("skill-" + i, "Novato");
            rolled.abilities.Add(new HeroSkillInstance { skillId = "s", displayName = "Postura", level = 1 });
            HeroSkillRules.ApplySummonLevelRoll(rolled, i * 7919 + 3, SummonTier.Standard);
            if (rolled.abilities[0].level > 1) upgraded++;
        }
        Check(upgraded > 30 && upgraded < 180, "Habilidades acima do nível 1 deixaram de ser muito raras.", ref checks);

        var socialSave = new GameSaveData { worldSeed = 99 };
        bool linked = false;
        for (int s = 1; s < 300 && !linked; s++)
        {
            var batch = new List<HeroInstance> { Hero("a-" + s, "A"), Hero("b-" + s, "B") };
            HeroRelationshipRules.LinkSummonSequence(socialSave, batch, new DeterministicRandom(s));
            linked = !string.IsNullOrWhiteSpace(batch[0].relationshipCircleId);
        }
        Check(linked, "Sequências nunca criam heróis relacionados.", ref checks);
        Check(Enum.GetValues(typeof(MissionWeather)).Length >= 5 && Enum.GetValues(typeof(MissionTimeOfDay)).Length >= 4,
            "Clima ou ciclo de horário incompleto.", ref checks);
        return checks;
    }

    static string Fingerprint(MissionRun run)
    {
        var text = run.objectiveType + "|" + run.objectiveStageCount + "|" + run.battlefield + "|" + run.weather + "|" + run.timeOfDay + "|" + run.enemyArchetype;
        foreach (CombatUnit enemy in run.enemies)
            text += "|" + enemy.name + ":" + enemy.hp + ":" + enemy.attack + ":" + enemy.defense + ":" + enemy.visualSeed;
        return text;
    }

    static HeroInstance Hero(string id, string name)
    {
        var hero = new HeroInstance { instanceId = id, displayName = name, profession = "Novato", starGrade = 1, level = 1,
            potential = 45, maxHealth = 85, currentHealth = 85, strength = 14, intelligence = 9, resistance = 13, agility = 12,
            attack = 14, defense = 6, focus = 9, willpower = 10, morale = 70, trust = 40, courage = 55, teamwork = 55, isAlive = true };
        HeroIdentityRules.UpgradeHero(hero); return hero;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
