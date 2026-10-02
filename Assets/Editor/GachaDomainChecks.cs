using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Read-only fixtures for the v0.43.0 domain rules. Never opens the player's save.</summary>
public static class GachaDomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.43.0")]
    public static void RunFromMenu()
    {
        RunAll();
        Debug.Log("[Domínio v0.43.0] PASSOU.");
    }

    public static void RunBatch()
    {
        try
        {
            int checks = RunAll();
            Debug.Log("[Domínio v0.43.0] PASSOU: " + checks + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    static int RunAll()
    {
        int checks = 0;
        Check(SummonRarityRules.StandardRarity(0) == Rarity.Rare, "O altar comum gerou ★4/★5.", ref checks);
        Check(SummonRarityRules.StandardRarity(269) == Rarity.Rare, "Limite ★3 incorreto.", ref checks);
        Check(SummonRarityRules.StandardRarity(270) == Rarity.Uncommon, "Limite ★2 incorreto.", ref checks);
        Check(SummonRarityRules.StandardRarity(1769) == Rarity.Uncommon, "Faixa ★2 incorreta.", ref checks);
        Check(SummonRarityRules.StandardRarity(1770) == Rarity.Common, "Faixa ★1 incorreta.", ref checks);
        Check(SummonRarityRules.AdvancedRarity(0) == Rarity.Legendary, "Invocação especial perdeu ★5.", ref checks);
        int common = 0, uncommon = 0, rare = 0;
        for (int roll = 0; roll < 10000; roll++)
        {
            Rarity rarity = SummonRarityRules.StandardRarity(roll);
            if (rarity == Rarity.Common) common++;
            else if (rarity == Rarity.Uncommon) uncommon++;
            else if (rarity == Rarity.Rare) rare++;
        }
        Check(common == 8230 && uncommon == 1500 && rare == 270,
            "Distribuição do altar comum não corresponde a 82,3% / 15% / 2,7%.", ref checks);

        int oneStarWithSkill = 0, oneStarWithActiveSkill = 0;
        for (int seed = 1; seed <= 4000; seed++)
        {
            HeroInstance rolled = Hero("skill-" + seed, "Aldeão");
            HeroSkillRules.GenerateInitialSkills(rolled, seed);
            if (rolled.abilities.Count > 0) oneStarWithSkill++;
            foreach (HeroSkillInstance skill in rolled.abilities)
            {
                Check(skill.displayName.IndexOf("desarmado", StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    skill.description.IndexOf("desarmado", StringComparison.CurrentCultureIgnoreCase) < 0,
                    "Uma habilidade gerada pressupõe combate desarmado.", ref checks);
                if (skill.activeCombat) oneStarWithActiveSkill++;
            }
        }
        Check(oneStarWithSkill >= 220 && oneStarWithSkill <= 380,
            "Habilidades prontas deixaram de ser raras entre pessoas ★1.", ref checks);
        Check(oneStarWithActiveSkill >= 25 && oneStarWithActiveSkill <= 100,
            "Técnicas ativas ★1 estão comuns demais ou impossíveis.", ref checks);

        HeroInstance migrated = Hero("migration", "Carpinteiro");
        migrated.identityVersion = 7;
        migrated.weapon = HeroWeapon.Staff;
        migrated.weaponSlotVersion = 2;
        HeroIdentityRules.UpgradeHero(migrated);
        Check(migrated.weapon == HeroWeapon.None, "A migração manteve arma básica por função.", ref checks);
        Check(migrated.aptitudes.Exists(value => value.type == HeroAptitudeType.Carpentry), "O ofício não virou aptidão civil.", ref checks);
        Check(migrated.abilities == null || !migrated.abilities.Exists(value => value != null && value.displayName.Contains("Carpint")), "Ofício civil virou habilidade de combate.", ref checks);
        Check(!string.IsNullOrWhiteSpace(migrated.fear) && !string.IsNullOrWhiteSpace(migrated.motivation), "Perfil pessoal incompleto.", ref checks);
        Check(migrated.appearance == HeroIdentityRules.AppearanceFor(migrated),
            "A descrição física persistida não corresponde à semente usada pelo modelo procedural.", ref checks);

        HeroInstance commonSummon = Hero("acceptance-common", "Fazendeiro");
        commonSummon.starGrade = 1;
        HeroIdentityRules.UpgradeHero(commonSummon);
        HeroInstance exceptionalSummon = Hero("acceptance-exceptional", "Cavaleiro");
        exceptionalSummon.starGrade = 5;
        HeroIdentityRules.UpgradeHero(exceptionalSummon);
        Check(exceptionalSummon.summoningAcceptance > commonSummon.summoningAcceptance &&
            exceptionalSummon.masterApproval > commonSummon.masterApproval,
            "Raridade não influencia aceitação da invocação e confiança inicial no Mestre.", ref checks);

        var save = new GameSaveData { tutorialCompleted = true, worldSeed = 771, worldName = "Teste" };
        NexusBaseRules.InitializeNewLayout(save);
        Check(NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore) != null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.TowerGate)?.gridZ == NexusBaseRules.MaximumGridRadius &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.Temple) != null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.Altar) != null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.Inn) != null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround) != null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.Forge) != null,
            "Mapa inicial não contém Centro, Portão, Síntese, Invocação, Dormitório, Treino e Arsenal.", ref checks);
        NexusBuildingState fixedGate = NexusBaseRules.FindFirst(save, NexusBuildingType.TowerGate);
        Check(!NexusBaseRules.CanStartBuild(save, NexusBuildingType.TowerGate, out string fixedGateMessage) &&
            fixedGateMessage.Contains("fixo") && !NexusBaseRules.TryUpgrade(save, fixedGate.instanceId, out fixedGateMessage),
            "O Portão voltou ao catálogo ou pôde receber melhoria.", ref checks);
        Check(NexusBaseRules.TryRotate(save, fixedGate.instanceId, out fixedGateMessage) &&
            fixedGate.gridX == NexusBaseRules.MaximumGridRadius && fixedGate.gridZ == 0 &&
            fixedGateMessage.Contains("LESTE"), "O Portão não mudou da parede norte para a leste.", ref checks);
        Check(SummonRarityRules.StandardRarity(1770, false, 10) >= Rarity.Uncommon,
            "Melhorar a Sala de Invocação não melhora gradualmente suas probabilidades.", ref checks);
        Check(NexusBuildingCatalog.Get(NexusBuildingType.NexusCore).goldPerHour == 0 &&
            NexusBuildingCatalog.Get(NexusBuildingType.NexusCore).materialsPerHour == 0,
            "Centro da Cidade ainda produz recursos passivamente.", ref checks);
        Check(NexusEconomyRules.HeroCapacity(save) == 10,
            "O Dormitório inicial não oferece exatamente 10 vagas.", ref checks);
        Check(CampaignRules.GemReward(new GameSaveData { selectedTowerFloor = 1 }) < GachaUI.AdvancedCost / 20 &&
            GachaUI.AdvancedCost > 4 * 100,
            "Gemas ou a Invocação Avançada continuam fáceis demais em relação à invocação com ouro.", ref checks);
        save.heroes.Add(migrated);
        save.partyHeroIds.Add(migrated.instanceId);
        MissionRun mission = MissionSimulation.Create(new List<HeroInstance> { migrated }, 811, 3, save);
        Check(mission.openWorld && !mission.choosingRoute && !mission.awaitingRoomChoice,
            "O andar novo não começou diretamente no mapa contínuo.", ref checks);
        Check(mission.objectiveStageCount >= 1 && mission.objectiveStageCount <= 4 && mission.mapHalfWidth >= 11f && mission.mapHalfDepth >= 8f &&
            Enum.IsDefined(typeof(MissionMapScale), mission.mapScale),
            "A escala variável do mapa ou a quantidade de fases ficou inválida.", ref checks);
        Check(mission.tacticalObstacles != null && mission.tacticalObstacles.Count >= 8,
            "O mapa não gerou obstáculos táticos persistentes.", ref checks);
        Check(mission.heroes[0].weapon == HeroWeapon.Sword && mission.heroes[0].usingRustyWeapon,
            "Herói sem arma não recebeu a espada enferrujada temporária.", ref checks);
        Check(CampaignRules.MissionWeaponName(migrated).Contains("Espada enferrujada"), "Nome da arma temporária incorreto.", ref checks);
        Check(mission.heroes[0].maxMana > 0 && mission.heroes[0].mana == mission.heroes[0].maxMana,
            "Herói entrou no combate sem reserva persistente de mana.", ref checks);
        Check(mission.heroes[0].maxEnergy == 100f && mission.heroes[0].energy > 0f,
            "Herói entrou no combate sem energia funcional.", ref checks);
        Check(!string.IsNullOrWhiteSpace(mission.knownInformation) && !mission.briefingAcknowledged,
            "Missão conhecida não preparou o briefing anterior à entrada.", ref checks);
        CombatUnit separationLead = mission.heroes[0];
        float originalLeadX = separationLead.x, originalLeadZ = separationLead.z;
        separationLead.x = 18f; separationLead.z = 11.5f;
        var separationWing = new CombatUnit { id = "separation-wing", name = "Ala", hp = 80, maxHp = 80,
            x = 18f, z = 11.5f, speed = 4f };
        mission.heroes.Add(separationWing);
        MissionSimulation.ResolveUnitOverlaps(mission);
        Check(separationLead.x > 15f && separationWing.x > 15f &&
            Math.Abs(separationLead.x - 18f) < 1f && Math.Abs(separationWing.x - 18f) < 1f,
            "Separar agentes fora da arena antiga teleportou a equipe para o centro.", ref checks);
        mission.heroes.Remove(separationWing);
        separationLead.x = originalLeadX; separationLead.z = originalLeadZ;
        float continuousX = mission.heroes[0].x, continuousZ = mission.heroes[0].z;
        bool hasFollowingStage = mission.objectiveStageCount > 1;
        TowerRules.CompleteBattle(mission);
        Check(hasFollowingStage ?
                mission.phase == MissionPhase.Active && mission.objectiveStage == 1 && mission.currentDepth == 2 &&
                    !mission.choosingRoute && !mission.awaitingRoomChoice :
                mission.phase == MissionPhase.Victory && mission.expeditionComplete,
            "Concluir a fase não avançou o mapa contínuo nem encerrou corretamente o andar curto.", ref checks);
        Check(Math.Abs(mission.heroes[0].x - continuousX) < 0.001f && Math.Abs(mission.heroes[0].z - continuousZ) < 0.001f,
            "A equipe foi teleportada entre objetivos do mesmo andar.", ref checks);
        Check(!hasFollowingStage || mission.objectiveInitialized && mission.enemies.Count > 0,
            "O objetivo seguinte não foi ativado dentro do mesmo mapa.", ref checks);

        mission.choosingRoute = false;
        mission.currentRoomType = TowerRoomType.Battle;
        mission.phase = MissionPhase.Defeat;
        mission.heroes[0].hp = Math.Max(1, mission.heroes[0].maxHp / 3);
        mission.heroes[0].combatInjury = CombatInjury.LostEye;
        save.activeMission = mission;
        save.missionInProgress = true;
        string message;
        Check(CampaignRules.SettleMission(save, out message), "Não foi possível encerrar a missão-fixture.", ref checks);
        Check(migrated.currentHealth == migrated.maxHealth && migrated.fatigue == 0 && migrated.injuryDays == 0 && migrated.injuryType == InjuryType.None,
            "Ferimentos físicos ou fadiga persistiram no retorno.", ref checks);
        Check(migrated.trauma > 0 && migrated.mentalScars.Count > 0, "A lesão mental não persistiu.", ref checks);
        Check(migrated.healedInjuryHistory.Count > 0, "Histórico físico curado não foi registrado.", ref checks);

        var deathSave = new GameSaveData { tutorialCompleted = true, worldSeed = 9121 };
        NexusBaseRules.InitializeNewLayout(deathSave);
        HeroInstance doomed = Hero("no-protected-rescue", "Mercenário");
        deathSave.heroes.Add(doomed);
        deathSave.partyHeroIds.Add(doomed.instanceId);
        MissionRun deathRun = MissionSimulation.Create(new List<HeroInstance> { doomed }, 1129, 7, deathSave);
        deathRun.phase = MissionPhase.Defeat;
        deathRun.heroes[0].hp = 0;
        deathRun.heroes[0].dead = true;
        deathSave.activeMission = deathRun;
        deathSave.missionInProgress = true;
        Check(CampaignRules.SettleMission(deathSave, out message) && !doomed.isAlive && doomed.currentHealth == 0 &&
            deathSave.recentDeathIds.Contains(doomed.instanceId),
            "Uma morte confirmada ainda foi revertida por resgate protegido.", ref checks);

        HeroInstance trainee = Hero("training-bias", "Lenhador");
        save.heroes.Add(trainee);
        save.trainingSupplies = 4;
        int traineeExperience = trainee.experience;
        int traineeStrength = trainee.strength;
        Check(CampaignRules.Train(save, trainee.instanceId, TrainingFocus.Attack, out message), "Treino de tendência falhou.", ref checks);
        Check(trainee.experience == traineeExperience && trainee.strength == traineeStrength && trainee.growthBiasStrength > 0 && trainee.growthBiasResistance > 0,
            "Treino concedeu EXP/atributo imediato ou não preparou FOR/VIT.", ref checks);
        trainee.weapon = HeroWeapon.Sword;
        int practiceBefore = trainee.weaponPractice == null ? 0 : trainee.weaponPractice.Count;
        Check(CampaignRules.Train(save, trainee.instanceId, TrainingFocus.WeaponUse, out message) &&
            trainee.experience == traineeExperience && trainee.weaponPractice != null &&
            (trainee.weaponPractice.Count > practiceBefore || trainee.weaponPractice.Exists(value => value != null && value.weapon == HeroWeapon.Sword)),
            "Treino de uso das armas equipadas não registrou prática ou concedeu EXP.", ref checks);
        HeroSkillRules.AddDevelopedAbility(trainee, "Proficiência com espada básica", "Proficiência de arma", "Espada", "Teste");
        HeroSkillRules.AddDevelopedAbility(trainee, "Proficiência com escudo básica", "Proficiência de arma", "Escudo", "Teste");
        string combination;
        Check(HeroSkillRules.TryCombineWeaponProficiencies(trainee, out combination) &&
            HeroSkillRules.HasAbility(trainee, "Proficiência em espada e escudo básica") &&
            !HeroSkillRules.HasAbility(trainee, "Proficiência com espada básica") &&
            !HeroSkillRules.HasAbility(trainee, "Proficiência com escudo básica") && !string.IsNullOrWhiteSpace(combination),
            "Proficiências de espada e escudo não se combinaram.", ref checks);
        HeroInstance rangerCombination = Hero("combination-ranger", "Batedor");
        HeroSkillRules.AddDevelopedAbility(rangerCombination, "Proficiência com armas de disparo básica", "Proficiência de arma", "Arco", "Teste");
        HeroSkillRules.AddDevelopedAbility(rangerCombination, "Mira controlada", "Conhecimento", "Batedor", "Teste");
        Check(HeroSkillRules.TryCombineCompatibleSkills(rangerCombination, out combination) &&
            HeroSkillRules.HasAbility(rangerCombination, "Tiro de precisão disciplinado básico"),
            "O catálogo geral não combinou disparo e precisão.", ref checks);
        HeroInstance arcaneCombination = Hero("combination-arcane", "Curandeiro aprendiz");
        HeroSkillRules.AddDevelopedAbility(arcaneCombination, "Fundamentos arcanos", "Conhecimento", "Mago", "Teste");
        HeroSkillRules.AddDevelopedAbility(arcaneCombination, "Primeiros socorros", "Conhecimento", "Curandeiro", "Teste");
        Check(HeroSkillRules.TryCombineCompatibleSkills(arcaneCombination, out combination) &&
            HeroSkillRules.HasAbility(arcaneCombination, "Socorro arcano básico"),
            "O catálogo geral não combinou cura e conhecimento arcano.", ref checks);
        HeroInstance openEndedCombination = Hero("combination-open-ended", "Aprendiz");
        HeroSkillRules.AddDevelopedAbility(openEndedCombination, "Instinto de caça básico", "Técnica de campo", "Caçador", "Teste");
        HeroSkillRules.AddDevelopedAbility(openEndedCombination, "Leitura de terreno básica", "Conhecimento", "Batedor", "Teste");
        int openEndedBefore = openEndedCombination.abilities.Count;
        Check(HeroSkillRules.TryCombineCompatibleSkills(openEndedCombination, out combination) &&
            openEndedCombination.abilities.Count == openEndedBefore - 1 &&
            !HeroSkillRules.HasAbility(openEndedCombination, "Instinto de caça básico"),
            "A combinação não assimilou as habilidades de origem.", ref checks);
        HeroSkillRules.AddDevelopedAbility(openEndedCombination, "Coleta criteriosa básica", "Técnica de coleta", "Coletor", "Teste");
        openEndedBefore = openEndedCombination.abilities.Count;
        Check(HeroSkillRules.TryCombineCompatibleSkills(openEndedCombination, out combination) && openEndedCombination.abilities.Count == openEndedBefore - 1,
            "Uma combinação compatível não pôde evoluir sem duplicar suas habilidades-matéria.", ref checks);
        HeroInstance opposed = Hero("opposed-skills", "Aprendiz");
        HeroSkillRules.AddDevelopedAbility(opposed, "Chama ofensiva", "Arcano", "Fogo", "Teste");
        HeroSkillRules.AddDevelopedAbility(opposed, "Maré defensiva", "Arcano", "Água", "Teste");
        Check(!HeroSkillRules.TryCombineCompatibleSkills(opposed, out combination),
            "Habilidades explicitamente opostas foram combinadas.", ref checks);
        Check(NexusRules.LevelCap(trainee) == trainee.starGrade * 10,
            "O limite por estrela não exige evolução para continuar subindo de nível.", ref checks);

        HeroInstance donor = Hero("donor", "Padeiro");
        save.heroes.Add(donor);
        donor.isFavorite = true;
        Check(!NexusRules.Synthesize(save, migrated.instanceId, donor.instanceId, out message) && message.Contains("favoritado"),
            "Herói favorito pôde ser consumido pela Síntese.", ref checks);
        donor.isFavorite = false;
        int synthesisExperience = migrated.experience;
        int synthesisLevel = migrated.level;
        int synthesisStrength = migrated.strength;
        int synthesisIntelligence = migrated.intelligence;
        int synthesisResistance = migrated.resistance;
        int synthesisAgility = migrated.agility;
        SynthesisTransfer expectedTransfer = NexusRules.CalculateSynthesisTransfer(migrated, donor);
        Check(NexusRules.Synthesize(save, migrated.instanceId, donor.instanceId, out message), "Síntese-fixture falhou: " + message, ref checks);
        Check(message.Contains("RESULTADO PARA") && message.Contains("ATRIBUTOS") && message.Contains("HABILIDADE") && message.Contains("CONSEQUÊNCIA MENTAL"),
            "Resultado da síntese não discrimina os ganhos.", ref checks);
        Check(migrated.level >= synthesisLevel && migrated.experience >= synthesisExperience &&
            message.Contains("EXP RESIDUAL") && migrated.experience - synthesisExperience <= 5,
            "Síntese não concedeu apenas a EXP residual pequena esperada.", ref checks);
        Check(migrated.strength - synthesisStrength == expectedTransfer.strength &&
            migrated.intelligence - synthesisIntelligence == expectedTransfer.intelligence &&
            migrated.resistance - synthesisResistance == expectedTransfer.resistance &&
            migrated.agility - synthesisAgility == expectedTransfer.agility,
            "Síntese aplicou ganhos diferentes da prévia garantida.", ref checks);

        HeroInstance physicalMaterial = Hero("physical-material", "Mineiro");
        physicalMaterial.role = HeroRole.Guardian;
        physicalMaterial.strength = 22;
        physicalMaterial.intelligence = 4;
        physicalMaterial.resistance = 28;
        physicalMaterial.agility = 5;
        physicalMaterial.aptitudes = new List<HeroAptitudeInstance>
        {
            new HeroAptitudeInstance { type = HeroAptitudeType.Mining, displayName = "Mineração", level = 4, isRevealed = true }
        };
        HeroInstance arcaneMaterial = Hero("arcane-material", "Herbalista");
        arcaneMaterial.role = HeroRole.Arcanist;
        arcaneMaterial.starGrade = 4;
        arcaneMaterial.strength = 4;
        arcaneMaterial.intelligence = 29;
        arcaneMaterial.resistance = 7;
        arcaneMaterial.agility = 10;
        arcaneMaterial.aptitudes = new List<HeroAptitudeInstance>
        {
            new HeroAptitudeInstance { type = HeroAptitudeType.Herbalism, displayName = "Herbalismo", level = 4, isRevealed = true }
        };
        arcaneMaterial.ApplyTrait(new HeroTraitInstance { traitId = "arcane-mind", displayName = "Mente arcana",
            isRevealed = true, focusModifier = 5, potentialModifier = 3 });
        SynthesisTransfer physicalTransfer = NexusRules.CalculateSynthesisTransfer(migrated, physicalMaterial);
        SynthesisTransfer arcaneTransfer = NexusRules.CalculateSynthesisTransfer(migrated, arcaneMaterial);
        Check(physicalTransfer.resistance > physicalTransfer.intelligence && arcaneTransfer.intelligence > arcaneTransfer.resistance &&
            physicalTransfer.AttributeText() != arcaneTransfer.AttributeText(),
            "Materiais com raridade, atributos, aptidões e traços diferentes geraram a mesma transferência.", ref checks);
        Check(NexusRules.SynthesisPreview(migrated, arcaneMaterial).Contains("TRANSFERÊNCIA GARANTIDA") &&
            NexusRules.SynthesisPreview(migrated, arcaneMaterial).Contains("Nível e EXP não mudam") &&
            arcaneTransfer.materialFactors.Contains("Herbalismo") && arcaneTransfer.materialFactors.Contains("Mente arcana"),
            "Prévia da síntese não expõe ganhos garantidos ou a ausência de EXP.", ref checks);

        HeroInstance revealedSummon = Hero("summon-reveal", "Padeiro");
        revealedSummon.displayName = "Lina Vale";
        revealedSummon.role = HeroRole.Support;
        revealedSummon.starGrade = 3;
        string initialReveal = ResultSlot.ImmediateRevealText(revealedSummon);
        Check(initialReveal.Contains("Lina Vale") &&
            initialReveal.Contains("CLASSE " + HeroClassRules.DisplayClass(revealedSummon).ToUpperInvariant()) &&
            initialReveal.Contains("3 ESTRELAS"),
            "Invocação não revela imediatamente nome, classe e número de estrelas.", ref checks);

        var found = new HashSet<MissionObjectiveType>();
        for (int seed = 1; seed <= 4000 && found.Count < 12; seed++)
        {
            MissionRun candidate = ObjectiveFixture(seed, 7, TowerRoomType.Battle);
            MissionObjectiveRules.Initialize(candidate);
            found.Add(candidate.objectiveType);
            Check(!string.IsNullOrWhiteSpace(candidate.knownInformation) && !string.IsNullOrWhiteSpace(candidate.failureConditionText),
                "Dossiê de missão incompleto.", ref checks);
        }
        Check(found.Count == 12, "Nem todos os doze objetivos regulares podem ser gerados.", ref checks);
        MissionRun boss = ObjectiveFixture(41, 10, TowerRoomType.Boss);
        MissionObjectiveRules.Initialize(boss);
        Check(boss.objectiveType == MissionObjectiveType.Boss, "Andar de marco não gerou chefe.", ref checks);
        MissionRun narrative = ObjectiveFixture(42, 15, TowerRoomType.Boss);
        MissionObjectiveRules.Initialize(narrative);
        Check(narrative.objectiveType == MissionObjectiveType.Narrative, "Missão narrativa especial não foi gerada.", ref checks);
        Check(TowerRules.RequiredCoreLevel(10) == 1 && TowerRules.RequiredCoreLevel(11) == 2 && TowerRules.RequiredCoreLevel(76) == 5,
            "Degraus de progressão da Torre incorretos.", ref checks);

        var materialSave = new GameSaveData();
        RankedMaterialRules.InitializeNewGame(materialSave);
        Check(materialSave.rankedMaterials.Exists(item => item.displayName == "Couro Curtido" && item.rank == EquipmentRank.E) &&
            materialSave.rankedMaterials.Exists(item => item.displayName == "Minério de Ferro Puro" && item.rank == EquipmentRank.C) &&
            RankedMaterialRules.FixedRank(RankedMaterialKind.LifeTreeWood) == EquipmentRank.S &&
            RankedMaterialRules.RankLabel(RankedMaterialKind.LowWindAttributeStone) == "D-" &&
            RankedMaterialRules.RankForFloor(45) == EquipmentRank.C && RankedMaterialRules.RankForFloor(100) == EquipmentRank.Z,
            "Materiais não possuem identidade e rank fixos na progressão F-Z.", ref checks);
        MissionRun highFloor = MissionSimulation.Create(new List<HeroInstance> { exceptionalSummon }, 9017, 80, save);
        Check(highFloor.enemies.Exists(enemy => enemy.equipmentRank >= EquipmentRank.A && enemy.tacticsLevel >= 4),
            "Andares altos não melhoram equipamento e tática dos inimigos.", ref checks);

        var constructionSave = new GameSaveData { tutorialCompleted = true, worldSeed = 2600, gems = 200,
            gold = 5000, nexusMaterials = 500 };
        NexusBaseRules.InitializeNewLayout(constructionSave);
        NexusBuildingState city = NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.NexusCore);
        city.level = 5;
        NexusBuildingState arsenal = NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.Forge);
        arsenal.level = 2;
        NexusBuildingState dormitory = NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.Inn);
        dormitory.level = 2;
        int gemsBeforeAnnex = constructionSave.gems;
        Check(NexusBaseRules.TryPlace(constructionSave, NexusBuildingType.Smithy, 1, -4, out NexusBuildingState smithy, out message),
            "Forja anexa não pôde encostar no Arsenal: " + message, ref checks);
        Check(constructionSave.gems == gemsBeforeAnnex - NexusBuildingCatalog.Get(NexusBuildingType.Smithy).buildGemCost,
            "Construção anexa não consumiu gemas junto dos materiais.", ref checks);
        Check(!NexusBaseRules.CanPlaceAt(constructionSave, NexusBuildingType.Carpentry, 5, 0, 0, null, out message) && message.Contains("encostar"),
            "Anexo pôde ser colocado longe da instalação-mãe.", ref checks);
        Check(NexusBaseRules.TryPlace(constructionSave, NexusBuildingType.Carpentry, 2, -4, out NexusBuildingState carpentry, out message) &&
            NexusBaseRules.TryPlace(constructionSave, NexusBuildingType.ReinforcementFacility, 3, -4, out NexusBuildingState reinforcement, out message),
            "Anexos em cadeia não puderam encostar em outro anexo já ligado ao Arsenal.", ref checks);
        Check(NexusBaseRules.CanFuseEquipmentWorkshop(constructionSave, arsenal.instanceId, out message) &&
            NexusBaseRules.TryFuseEquipmentWorkshop(constructionSave, arsenal.instanceId, out message) &&
            NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.EquipmentWorkshop) != null &&
            NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.Forge) == null,
            "Arsenal e anexos não se fundiram na Oficina de Equipamentos.", ref checks);
        Check(NexusBuildingCatalog.Get(NexusBuildingType.EquipmentWorkshop).maxLevel == 10 && NexusBaseRules.MaxBuildingLevel == 10,
            "Construções não alcançam o Nível 10.", ref checks);
        Check(NexusBaseRules.TryPlace(constructionSave, NexusBuildingType.Refectory, -4, -2, out NexusBuildingState cafeteria, out message),
            "Cafeteria não pôde ser anexada ao Dormitório: " + message, ref checks);

        HeroInstance smith = Hero("artisan-smith", "Ferreiro");
        smith.aptitudes = new List<HeroAptitudeInstance>
        {
            new HeroAptitudeInstance { type = HeroAptitudeType.Smithing, displayName = "Ferraria", level = 4, isRevealed = true }
        };
        constructionSave.heroes.Add(smith);
        NexusBuildingState workshop = NexusBaseRules.FindFirst(constructionSave, NexusBuildingType.EquipmentWorkshop);
        workshop.chiefWorkerId = smith.instanceId;
        RankedMaterialRules.InitializeNewGame(constructionSave);
        var craftRequest = new EquipmentCraftingRequest { kind = EquipmentKind.Weapon, weapon = HeroWeapon.Sword,
            targetRank = EquipmentRank.F, mode = CraftingMode.Manual, difficulty = CraftingDifficulty.Normal };
        EquipmentCraftingPreview craftPreview = EquipmentCraftingRules.Preview(constructionSave, craftRequest);
        Check(craftPreview.successChance > 0 && craftPreview.factors.Count >= 4 && craftPreview.artisanLevel == 4,
            "Prévia de fabricação não expõe chance, penalidades e artesão.", ref checks);
        Check(EquipmentCraftingRules.TryBeginManual(constructionSave, craftRequest, out CraftingManualSession manualSession, out message) &&
            manualSession.timeLimit > 0 && manualSession.lives > 0 && manualSession.solution.Length == manualSession.targetSteps,
            "Minigame manual não recebeu tempo, vidas e meta coerentes.", ref checks);
        EquipmentCraftingResult crafted = EquipmentCraftingRules.CompleteManual(constructionSave, manualSession,
            manualSession.targetSteps, true, true);
        Check(crafted.grade == CraftingResultGrade.SuperSuccess && crafted.item != null &&
            constructionSave.equipmentInventory.Contains(crafted.item) && !crafted.item.displayName.Contains("da Oficina") &&
            crafted.item.rank <= craftPreview.rankCeiling &&
            (crafted.item.rank < EquipmentRank.A || !string.IsNullOrWhiteSpace(crafted.item.specialEffectId)),
            "Super sucesso manual não respeitou teto/identidade/efeito reservado a rank alto.", ref checks);
        var favorableAlloy = new EquipmentCraftingRequest { kind = EquipmentKind.Weapon, weapon = HeroWeapon.Sword,
            primaryMaterialKind = RankedMaterialKind.IronOre, primaryMaterialRank = EquipmentRank.C,
            secondaryMaterialKind = RankedMaterialKind.EtherCrystal, secondaryMaterialRank = EquipmentRank.C,
            useSecondaryMaterial = true, mode = CraftingMode.Automatic };
        var incompatibleAlloy = new EquipmentCraftingRequest { kind = EquipmentKind.Weapon, weapon = HeroWeapon.Sword,
            primaryMaterialKind = RankedMaterialKind.Leather, primaryMaterialRank = EquipmentRank.C,
            secondaryMaterialKind = RankedMaterialKind.EtherCrystal, secondaryMaterialRank = EquipmentRank.C,
            useSecondaryMaterial = true, mode = CraftingMode.Automatic };
        EquipmentCraftingPreview favorablePreview = EquipmentCraftingRules.Preview(constructionSave, favorableAlloy);
        EquipmentCraftingPreview incompatiblePreview = EquipmentCraftingRules.Preview(constructionSave, incompatibleAlloy);
        Check(favorablePreview.alloyName != incompatiblePreview.alloyName &&
            favorablePreview.alloyChanceModifier != incompatiblePreview.alloyChanceModifier &&
            favorablePreview.successChance != incompatiblePreview.successChance,
            "Escolher materiais e liga diferentes não alterou a chance de fabricação.", ref checks);
        RankedMaterialRules.EnsureTestStock(constructionSave, 50);
        constructionSave.gold = 10000;
        var minigames = new HashSet<CraftingMinigameType>();
        CraftingMinigameType previousMinigame = (CraftingMinigameType)(-1);
        for (int attempt = 0; attempt < 3; attempt++)
        {
            Check(EquipmentCraftingRules.TryBeginManual(constructionSave, craftRequest, out CraftingManualSession variedSession, out message),
                "Tentativa manual de variedade falhou: " + message, ref checks);
            Check(attempt == 0 || variedSession.minigame != previousMinigame,
                "O mesmo minigame apareceu em tentativas manuais consecutivas.", ref checks);
            previousMinigame = variedSession.minigame;
            minigames.Add(variedSession.minigame);
        }
        Check(minigames.Count == 3, "Três fabricações manuais não percorreram os três minigames.", ref checks);
        Check(EquipmentGachaRules.SetPersonalEquipment(constructionSave, smith.instanceId, crafted.item.instanceId, true, out message) &&
            crafted.item.personalHeroId == smith.instanceId, "Equipamento não pôde ser vinculado como pessoal.", ref checks);
        HeroInstance outsider = Hero("personal-outsider", "Aldeão");
        constructionSave.heroes.Add(outsider);
        Check(!EquipmentGachaRules.Equip(constructionSave, outsider.instanceId, crafted.item.instanceId, out message) && message.Contains("pessoal"),
            "Outro herói conseguiu equipar uma arma pessoal.", ref checks);
        Check(NexusEconomyRules.HeroCapacity(constructionSave) == 20 &&
            NexusEconomyRules.CanReceiveHeroes(constructionSave, 18, out message),
            "Nível e quantidade de Dormitórios não determinam a capacidade do inventário.", ref checks);

        HeroInstance civilian = Hero("civilian-cook", "Cozinheiro");
        civilian.isCombatant = false;
        civilian.personProfileVersion = 3;
        constructionSave.heroes.Add(civilian);
        var civilianParty = new PartySelection(constructionSave.heroes, new List<string>());
        Check(civilianParty.TryAdd(civilian.instanceId, out message) && civilianParty.Contains(civilian.instanceId),
            "Profissão civil bloqueou a escolha voluntária do jogador para combate/treino.", ref checks);
        Check(NexusStaffingRules.Unlocked(constructionSave) &&
            NexusStaffingRules.TryAssignAssistant(constructionSave, workshop.instanceId, civilian.instanceId, WorkshopDepartment.Carpentry, out message) &&
            NexusStaffingRules.Department(workshop, WorkshopDepartment.Carpentry, true).assistantWorkerIds.Contains(civilian.instanceId) &&
            civilianParty.Contains(civilian.instanceId) && NexusStaffingRules.AssistantCapacity(workshop) >= 2,
            "Oficina não desbloqueou especialista civil, chefe/assistentes ou duas vagas iniciais.", ref checks);
        HeroInstance smithChief = constructionSave.heroes.Find(value => value != null && value.instanceId == smith.instanceId);
        Check(NexusStaffingRules.TryAssignChief(constructionSave, workshop.instanceId, smithChief.instanceId, WorkshopDepartment.Blacksmithing, out message) &&
            NexusStaffingRules.Department(workshop, WorkshopDepartment.Blacksmithing, true).chiefWorkerId == smithChief.instanceId,
            "Oficina fundida não aceitou um chefe ferreiro independente do chefe carpinteiro/armeiro.", ref checks);
        constructionSave.nexusMaterials = Math.Max(constructionSave.nexusMaterials, 100);
        constructionSave.gold = Math.Max(constructionSave.gold, 10000);
        int enhancementBefore = crafted.item.enhancementLevel;
        EquipmentGachaRules.EnsureCondition(crafted.item);
        crafted.item.durability = Math.Max(1, crafted.item.maxDurability - 9);
        crafted.item.sharpness = 31;
        crafted.item.rust = 44;
        int damagedDurability = crafted.item.durability;
        Check(EquipmentGachaRules.TryImprove(constructionSave, crafted.item.instanceId, out message) &&
            crafted.item.enhancementLevel == enhancementBefore + 1 && crafted.item.durability == damagedDurability,
            "Melhoria não alterou o item persistente ou restaurou sua condição indevidamente.", ref checks);
        Check(EquipmentGachaRules.TryMaintain(constructionSave, crafted.item.instanceId, out message) &&
            crafted.item.durability == crafted.item.maxDurability && crafted.item.sharpness == 100 && crafted.item.rust == 0,
            "Manutenção separada não restaurou durabilidade, fio e ferrugem.", ref checks);
        var noWorkshopSave = new GameSaveData { gold = 9999, nexusMaterials = 9999, nexusLayoutVersion = NexusBaseRules.CurrentLayoutVersion };
        noWorkshopSave.equipmentInventory.Add(crafted.item);
        Check(!EquipmentGachaRules.TryImprove(noWorkshopSave, crafted.item.instanceId, out message) && message.Contains("Reforço"),
            "Equipamento pôde ser melhorado sem Instalação de Reforço/Oficina construída.", ref checks);
        var blockedCraft = new EquipmentCraftingRequest { kind = EquipmentKind.Weapon, weapon = HeroWeapon.Sword,
            primaryMaterialKind = RankedMaterialKind.IronOre, primaryMaterialRank = EquipmentRank.F, primaryMaterialQuantity = 1 };
        Check(!EquipmentCraftingRules.CanBegin(noWorkshopSave, blockedCraft, out _, out message) && message.Contains("Forja"),
            "Fabricação pôde começar sem Forja/Oficina construída.", ref checks);

        HeroInstance dutyHero = Hero("duty-specialist", "Guarda");
        HeroIdentityRules.UpgradeHero(dutyHero);
        dutyHero.squadDuty = HeroSquadDuty.Defender;
        MissionRun dutyRun = MissionSimulation.Create(new List<HeroInstance> { dutyHero }, 77191, 2, constructionSave);
        Check(dutyRun.heroes[0].squadDuty == HeroSquadDuty.Defender && dutyRun.heroes[0].defense > CampaignRules.Stats(dutyHero).defense,
            "A função escolhida para o herói não alterou sua atuação na equipe.", ref checks);
        HeroInstance rangedHero = Hero("duty-ranged", "Arqueira");
        HeroIdentityRules.UpgradeHero(rangedHero);
        rangedHero.squadDuty = HeroSquadDuty.Ranged;
        MissionRun rangedRun = MissionSimulation.Create(new List<HeroInstance> { rangedHero }, 77192, 2, constructionSave);
        Check(rangedRun.heroes[0].range > CampaignRules.Stats(rangedHero).range,
            "A função de longo alcance não alterou distância tática ou alcance.", ref checks);
        int dutyExperienceBefore = dutyHero.squadDutyExperience;
        HeroDevelopmentRules.RecordDutyExperience(dutyHero, HeroSquadDuty.Defender, 80, 11);
        Check(dutyHero.squadDutyExperience > dutyExperienceBefore,
            "Experiência na função atribuída não foi registrada para desenvolvimento de habilidades.", ref checks);

        var bleedingRun = new MissionRun { seed = 9127, floor = 8, phase = MissionPhase.Active,
            objectiveInitialized = true, objectiveType = MissionObjectiveType.Survival, objectiveTarget = 999f };
        var bleedingHero = new CombatUnit { id = "bleeding", name = "Ferido", hp = 1, maxHp = 100,
            bleeding = true, bleedPulse = 0.99f, energy = 50f, maxEnergy = 100f, speed = 1f };
        bleedingRun.heroes.Add(bleedingHero);
        bleedingRun.heroes.Add(new CombatUnit { id = "escort", name = "Escolta", hp = 100, maxHp = 100,
            energy = 100f, maxEnergy = 100f, speed = 1f, x = -15f, z = -15f });
        bleedingRun.enemies.Add(new CombatUnit { id = "enemy", name = "Inimigo", enemy = true, hp = 100, maxHp = 100,
            x = 20f, z = 20f, speed = 1f, range = 1f, attackInterval = 10f });
        MissionSimulation.Step(bleedingRun, 0.1f, 0, 0, false, false, true);
        Check(bleedingHero.hp == 0 && (bleedingHero.nearDeath || bleedingHero.dead),
            "Sangramento não reduziu a vida até quase-morte/morte.", ref checks);
        if (!bleedingHero.dead)
        {
            bleedingHero.bleedOutTime = 0.01f;
            MissionSimulation.Step(bleedingRun, 0.1f, 0, 0, false, false, true);
            Check(bleedingHero.dead, "Herói em quase-morte não morreu após o tempo de esvaimento.", ref checks);
        }

        var dailySave = new GameSaveData { tutorialCompleted = true, highestTowerFloor = 5, selectedTowerFloor = 6,
            campaignDay = 3, worldSeed = 919191, partyHeroIds = new List<string>(), heroes = new List<HeroInstance>() };
        HeroInstance dailyHero = Hero("daily-hero", "Mensageira");
        dailySave.heroes.Add(dailyHero); dailySave.partyHeroIds.Add(dailyHero.instanceId);
        Check(CampaignRules.StartDailyMission(dailySave, out message) && dailySave.activeMission != null && dailySave.activeMission.isDailyMission &&
            !dailySave.activeMission.isDailyDungeon,
            "Missão diária não foi liberada depois do quinto andar.", ref checks);
        MissionSimulation.Retreat(dailySave.activeMission);
        Check(dailySave.activeMission.phase == MissionPhase.Active,
            "A missão diária permitiu retirada como se fosse dungeon diária.", ref checks);
        dailySave.activeMission = null; dailySave.missionInProgress = false;
        Check(CampaignRules.StartDailyDungeon(dailySave, out message) && dailySave.activeMission != null && dailySave.activeMission.isDailyDungeon &&
            !dailySave.activeMission.isDailyMission, "Dungeon diária não foi separada da missão diária.", ref checks);
        DailyDungeonType dayThreeType = dailySave.activeMission.dailyDungeonType;
        RankedMaterialKind dayThreeMaterial = dailySave.activeMission.dailyMaterialKind;
        MissionRun dayThreeRun = dailySave.activeMission;
        MissionSimulation.Retreat(dayThreeRun);
        Check(dayThreeRun.phase == MissionPhase.Retreated,
            "Dungeon diária não permitiu saída voluntária imediata.", ref checks);
        dailySave.activeMission = null; dailySave.missionInProgress = false;
        Check(CampaignRules.StartDailyDungeon(dailySave, out message) && dailySave.activeMission.dailyDungeonType == dayThreeType &&
            dailySave.activeMission.dailyMaterialKind == dayThreeMaterial,
            "Repetir a dungeon no mesmo dia alterou seu tipo ou material.", ref checks);
        dailySave.activeMission = null; dailySave.missionInProgress = false; dailySave.campaignDay++;
        Check(CampaignRules.StartDailyDungeon(dailySave, out message) && dailySave.activeMission.dailyDungeonType != dayThreeType &&
            dailySave.activeMission.dailyMaterialKind != dayThreeMaterial,
            "A dungeon/material não mudou no dia seguinte.", ref checks);
        var dungeonTypes = new HashSet<DailyDungeonType>();
        var dungeonDifficulties = new HashSet<DailyDungeonDifficulty>();
        dailySave.highestTowerFloor = 100;
        for (int day = 1; day <= 10; day++)
        {
            dailySave.campaignDay = day;
            dungeonTypes.Add(DailyDungeonRules.TypeForDay(dailySave));
            dungeonDifficulties.Add(DailyDungeonRules.DifficultyForDay(dailySave));
            RankedMaterialKind dailyKind = DailyDungeonRules.MaterialForDay(dailySave);
            Check(RankedMaterialRules.FixedRank(dailyKind) >= EquipmentRank.F,
                "Dungeon diária gerou material sem rank fixo.", ref checks);
        }
        Check(dungeonTypes.Count == 5 && dungeonDifficulties.Count == 5,
            "Os cinco tipos (Minas, Florestas, Planaltos, Aleatória, Mista) ou suas cinco dificuldades não são gerados.", ref checks);
        var lockedTowerRun = new MissionRun { phase = MissionPhase.Active, isDailyMission = false };
        MissionSimulation.Retreat(lockedTowerRun);
        Check(lockedTowerRun.phase == MissionPhase.Active,
            "Foi possível retirar uma equipe de um andar da Torre já iniciado.", ref checks);

        var benchmark = Hero("strong-two-star-reference", "Novato");
        benchmark.starGrade = 2;
        benchmark.level = HeroBalanceRules.StrongTwoStarLevel;
        benchmark.experience = 0;
        benchmark.strength = HeroBalanceRules.StrongTwoStarStrength;
        benchmark.resistance = HeroBalanceRules.StrongTwoStarResistance;
        benchmark.intelligence = HeroBalanceRules.StrongTwoStarIntelligence;
        benchmark.agility = HeroBalanceRules.StrongTwoStarAgility;
        benchmark.abilities = new List<HeroSkillInstance>();
        benchmark.skills = new List<string>();
        benchmark.skillGenerationVersion = HeroSkillRules.CurrentVersion;
        int[] benchmarkLevels = { 7, 4, 4, 4, 3, 2, 1 };
        for (int i = 0; i < benchmarkLevels.Length; i++)
            benchmark.abilities.Add(new HeroSkillInstance { skillId = "benchmark-" + i,
                displayName = "Técnica de referência " + i, level = benchmarkLevels[i], category = "Referência" });
        Check(CampaignRules.ExperienceRequired(benchmark) == 120 &&
            HeroBalanceRules.MatchesStrongTwoStarReference(benchmark),
            "O marco de um herói ★2 forte no nível 15 não corresponde a 120 XP, 35/32/10/30 e sete skills 7/4/4/4/3/2/1.", ref checks);
        benchmark.starGrade = 3;
        Check(CampaignRules.ExperienceRequired(benchmark) > 120,
            "Promover para ★3 não aumentou a EXP necessária no mesmo nível.", ref checks);

        var recordingSave = new GameSaveData { tutorialCompleted = true, worldSeed = 430043, worldName = "Replay Fixture" };
        NexusBaseRules.InitializeNewLayout(recordingSave);
        HeroInstance replayHero = Hero("replay-hero", "Batedor");
        replayHero.starGrade = 2;
        recordingSave.heroes.Add(replayHero);
        recordingSave.partyHeroIds.Add(replayHero.instanceId);
        MissionRun recordedRun = MissionSimulation.Create(new List<HeroInstance> { replayHero }, 430043, 2, recordingSave);
        recordedRun.briefingAcknowledged = true;
        MissionReplayRecord activeRecording = MissionReplayRules.Begin(recordingSave, recordedRun);
        for (int tick = 0; tick < 80 && recordedRun.phase == MissionPhase.Active; tick++)
        {
            bool automatic = true;
            MissionReplayRules.CaptureInput(recordingSave, recordedRun, 0, 0, false, false, automatic);
            MissionSimulation.Step(recordedRun, MissionReplayRules.FixedDelta, 0, 0, false, false, automatic);
        }
        if (recordedRun.phase == MissionPhase.Active)
        {
            MissionReplayRules.RecordRetreat(recordingSave, recordedRun, true);
            MissionSimulation.Retreat(recordedRun, true);
        }
        MissionReplayRecord finishedRecording = MissionReplayRules.Complete(recordingSave, recordedRun);
        Check(activeRecording == finishedRecording && recordingSave.activeMissionReplay == null &&
            recordingSave.missionReplays.Count == 1 && finishedRecording.totalTicks > 0,
            "A gravação não foi finalizada e arquivada no save.", ref checks);
        MissionRun playback = MissionReplayRules.CreatePlayback(finishedRecording,
            out MissionReplayPlaybackCursor replayCursor, out string replayMessage);
        int replayGuard = 0;
        while (playback != null && MissionReplayRules.StepPlayback(playback, replayCursor) && replayGuard++ < 1000) { }
        Check(playback != null && replayCursor.finished && replayCursor.checksumMatches &&
            MissionReplayRules.Checksum(playback) == finishedRecording.finalChecksum,
            "O replay não reproduziu deterministicamente o estado final gravado. " + replayMessage, ref checks);
        GameSaveData replayReloaded = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(recordingSave));
        replayReloaded.Upgrade();
        Check(replayReloaded.missionReplays.Count == 1 &&
            replayReloaded.missionReplays[0].commands.Count == finishedRecording.commands.Count,
            "Save/load perdeu a gravação ou sua trilha de comandos.", ref checks);

        var legacyTeams = new GameSaveData { saveVersion = 25, partyHeroIds = new List<string> { "team-a", "team-b" } };
        legacyTeams.Upgrade();
        Check(legacyTeams.partyPresets.Count == 5 && legacyTeams.partyPresets[0].heroIds.Count == 2 &&
            ReferenceEquals(legacyTeams.partyHeroIds, legacyTeams.partyPresets[0].heroIds),
            "A equipe antiga não foi migrada para cinco formações selecionáveis.", ref checks);
        legacyTeams.partyPresets[1].heroIds.Add("team-a");
        legacyTeams.Upgrade();
        Check(!legacyTeams.partyPresets[1].heroIds.Contains("team-a"),
            "O mesmo herói permaneceu atribuído a duas equipes.", ref checks);

        var legacyLayout = new GameSaveData { nexusLayoutVersion = 7, nexusMaterials = 0, gems = 0,
            nexusBuildings = new List<NexusBuildingState>
            {
                new NexusBuildingState { instanceId = "core", type = NexusBuildingType.NexusCore, level = 2 },
                new NexusBuildingState { instanceId = "old-storage", type = NexusBuildingType.Storage, level = 2 },
                new NexusBuildingState { instanceId = "old-home", type = NexusBuildingType.Residence, level = 1 },
                new NexusBuildingState { instanceId = "dorm", type = NexusBuildingType.Inn, level = 1 }
            }};
        NexusBaseRules.EnsureLayout(legacyLayout);
        Check(!legacyLayout.nexusBuildings.Exists(value => value != null && NexusBuildingCatalog.IsRetired(value.type)) &&
            NexusBuildingCatalog.All.Count >= 16 &&
            NexusBuildingCatalog.Get(NexusBuildingType.MagicResearchLaboratory) != null &&
            NexusBuildingCatalog.Get(NexusBuildingType.AlchemyLaboratory) != null &&
            NexusBuildingCatalog.Get(NexusBuildingType.Library) != null &&
            NexusBuildingCatalog.Get(NexusBuildingType.MagicHall) != null &&
            NexusBuildingCatalog.Get(NexusBuildingType.TacticsRoom) != null && legacyLayout.gems > 0 &&
            !new List<NexusBuildingDefinition>(NexusBuildingCatalog.All).Exists(value => value.type == NexusBuildingType.TowerGate),
            "Migração não removeu construções antigas/repetidas com restituição.", ref checks);

        var replaySave = new GameSaveData { tutorialCompleted = true, worldSeed = 778899, highestTowerFloor = 4, selectedTowerFloor = 2 };
        TowerFloorRecord floorRecord = TowerRules.Record(replaySave, 2, true);
        floorRecord.knownConditionMask = 0b0011;
        floorRecord.knownEnemyMask = 0b0001;
        MissionRun replayA = MissionSimulation.Create(new List<HeroInstance> { exceptionalSummon }, floorRecord.seed, 2, replaySave);
        MissionRun replayB = MissionSimulation.Create(new List<HeroInstance> { exceptionalSummon }, TowerRules.StableFloorSeed(replaySave, 2), 2, replaySave);
        Check(replayA.seed == replayB.seed && replayA.battlefield == replayB.battlefield && replayA.tacticalObstacles.Count == replayB.tacticalObstacles.Count &&
            replayA.tacticalObstacles[0].x == replayB.tacticalObstacles[0].x,
            "Repetição do andar não recompôs o mesmo mapa determinístico.", ref checks);
        HeroInstance replayCompanion = Hero("replay-companion", "Guarda");
        MissionRun replayWithLargerParty = MissionSimulation.Create(new List<HeroInstance> { exceptionalSummon, replayCompanion }, floorRecord.seed, 2, replaySave);
        Check(replayA.enemies.Count == replayWithLargerParty.enemies.Count && replayA.objectiveType == replayWithLargerParty.objectiveType &&
            replayA.enemies[0].visualSeed == replayWithLargerParty.enemies[0].visualSeed,
            "Trocar a equipe alterou inimigos ou objetivo do andar já definido.", ref checks);
        replayA.replayingFloor = true; replayA.priorKnownConditionMask = floorRecord.knownConditionMask; replayA.priorKnownEnemyMask = floorRecord.knownEnemyMask;
        MissionSimulation.ApplyPriorKnowledge(replayA);
        Check(replayA.missionConditionRevealed && replayA.enemyBehaviorRevealed && !replayA.briefingAcknowledged,
            "Replay não revelou desde o início as informações já descobertas.", ref checks);
        replayA.discoveredConditionMask = 0b1111; replayA.discoveredEnemyMask = 0b0101;
        TowerRules.RecordDiscovery(replaySave, replayA, true);
        Check(floorRecord.knownConditionMask == 0b1111 && floorRecord.knownEnemyMask == 0b0101 && floorRecord.clears == 1,
            "Conhecimento descoberto no andar não foi persistido para o replay.", ref checks);
        TowerFloorRecord linkedFloor = TowerRules.Record(replaySave, 3, false);
        Check(linkedFloor != null && linkedFloor.hasLinkedObjective && linkedFloor.linkedFromFloor == 2 &&
            !string.IsNullOrWhiteSpace(linkedFloor.linkedClue),
            "A conclusão de um andar não criou pista/objetivo vinculado para o próximo fluxo.", ref checks);

        var testSave = new GameSaveData { gems = 7, gold = 33, nexusMaterials = 2 };
        TestModeRules.SetEnabled(testSave, true, out message);
        Check(testSave.testMode && testSave.gems == TestModeRules.InfiniteAmount &&
            RankedMaterialRules.Count(testSave, RankedMaterialKind.StarMetal, EquipmentRank.Z) == TestModeRules.InfiniteAmount,
            "Modo teste não forneceu estoque infinito.", ref checks);
        TestModeRules.SetEnabled(testSave, false, out message);
        Check(!testSave.testMode && testSave.gems == 7 && testSave.gold == 33 && testSave.nexusMaterials == 2,
            "Modo teste não restaurou os recursos anteriores.", ref checks);

        var damageRun = new MissionRun
        {
            phase = MissionPhase.Active, objectiveInitialized = true,
            objectiveType = MissionObjectiveType.Elimination, battlefield = BattlefieldType.Ruins
        };
        damageRun.heroes.Add(new CombatUnit
        {
            id = "damage-hero", name = "Atacante", hp = 100, maxHp = 100, attack = 24, defense = 8,
            range = 2.2f, attackInterval = 1f, speed = 2f, energy = 100, maxEnergy = 100,
            sanity = 100, maxSanity = 100, morale = 70, compatibility = 70, weaponSharpness = 70
        });
        damageRun.enemies.Add(new CombatUnit
        {
            id = "damage-enemy", name = "Blindado", enemy = true, hp = 100, maxHp = 100,
            attack = 1, defense = 100, range = 1f, attackInterval = 10f, speed = 0.1f, x = 1f
        });
        MissionSimulation.Step(damageRun, 0.05f, 0, 0, false, false, true);
        Check(damageRun.enemies[0].hp <= 98,
            "Defesa alta reduziu novamente todo dano a um ponto até recarregar o jogo.", ref checks);

        var dailyExit = new MissionRun { phase = MissionPhase.Active, isDailyDungeon = true, dailyMaterialDelivered = 3 };
        dailyExit.heroes.Add(new CombatUnit { id = "collector", hp = 40, maxHp = 40, dailyMaterialCarry = 1 });
        MissionSimulation.Retreat(dailyExit);
        Check(dailyExit.phase == MissionPhase.Retreated && dailyExit.materialsCollected == 3 &&
            dailyExit.heroes[0].dailyMaterialCarry == 0 && dailyExit.lastEvent.Contains("3 carga"),
            "Sair da dungeon não preservou as cargas já entregues ao portal ou preservou carga ainda carregada.", ref checks);
        var forcedExit = new MissionRun { phase = MissionPhase.Active, isDailyMission = false };
        MissionSimulation.Retreat(forcedExit);
        Check(forcedExit.phase == MissionPhase.Active, "Uma missão normal permitiu retirada fora do modo de teste.", ref checks);
        MissionSimulation.Retreat(forcedExit, true);
        Check(forcedExit.phase == MissionPhase.Retreated, "O modo de teste não liberou a saída de uma missão normal.", ref checks);

        HeroInstance denseSkills = Hero("dense-skills", "Aprendiz");
        denseSkills.abilities = new List<HeroSkillInstance>();
        for (int i = 0; i < 200; i++) denseSkills.abilities.Add(new HeroSkillInstance
        {
            skillId = "dense-" + i, displayName = "Combinação procedimental " + i,
            level = 1, description = "Descrição compactada para proteger a malha da interface."
        });
        HeroSkillRules.Ensure(denseSkills);
        string compactSkills = HeroIdentityRules.CompactSkillsText(denseSkills, 24, true);
        Check(compactSkills.Length < 10000 && denseSkills.abilities.Count == HeroSkillRules.SkillCapacity(denseSkills) &&
            denseSkills.abilities.Count == 10,
            "O limite de dez habilidades para ★1 não foi aplicado ao carregar um save inflado.", ref checks);

        var startingGearSave = new GameSaveData();
        HeroInstance oneStarGear = Hero("gear-one-star", "Aldeão");
        EquipmentGachaRules.GrantStartingEquipment(startingGearSave, oneStarGear, 91);
        Check(string.IsNullOrEmpty(oneStarGear.equippedMainHandId) && startingGearSave.equipmentInventory.Count == 0,
            "Herói ★1 chegou com equipamento permanente.", ref checks);
        HeroInstance fourStarGear = Hero("gear-four-star", "Cavaleiro"); fourStarGear.starGrade = 4;
        List<EquipmentInstance> startingGear = EquipmentGachaRules.GrantStartingEquipment(startingGearSave, fourStarGear, 92);
        Check(startingGear.Count > 0 && !string.IsNullOrEmpty(fourStarGear.equippedMainHandId),
            "Herói de raridade alta não pôde chegar com equipamento próprio.", ref checks);

        RankedMaterialRules.Add(constructionSave, RankedMaterialKind.RawMeat, EquipmentRank.F, 1, "Teste de cozinha");
        int stressedBeforeMeal = smith.stress = 35;
        Check(NexusEconomyRules.TryCookMeal(constructionSave, out message) && smith.stress < stressedBeforeMeal,
            "Carne coletada não pôde ser cozinhada na Cafeteria para recuperar estado mental.", ref checks);

        var arcSave = new GameSaveData { worldSeed = 4040, tutorialCompleted = true, worldEnemyArchetype = WorldEnemyArchetype.Slimes };
        TowerFloorRecord goblinArc = TowerRules.Record(arcSave, 3, true);
        TowerFloorRecord undeadArc = TowerRules.Record(arcSave, 13, true);
        TowerFloorRecord navalArc = TowerRules.Record(arcSave, 23, true);
        Check(goblinArc.narrativeArcId == "ashes_valemural" && goblinArc.enemyArchetype == WorldEnemyArchetype.Goblins,
            "Os primeiros dez andares não preservam o arco da invasão goblin.", ref checks);
        Check(undeadArc.narrativeArcId == "grave_dawn" && undeadArc.enemyArchetype == WorldEnemyArchetype.Undead,
            "Os andares 11–20 não mudam para o arco da ressurreição dos mortos.", ref checks);
        Check(navalArc.narrativeArcId == "war_of_tides" && navalArc.narrativeTitle.Contains("Marés"),
            "Os andares 21–30 não mudam para a guerra naval.", ref checks);

        var groupTraining = new GameSaveData { worldSeed = 991, tutorialCompleted = true, trainingSupplies = 20 };
        NexusBaseRules.InitializeNewLayout(groupTraining);
        NexusBuildingState trainingGround = NexusBaseRules.FindFirst(groupTraining, NexusBuildingType.TrainingGround);
        trainingGround.level = 10;
        for (int i = 0; i < 5; i++) groupTraining.heroes.Add(Hero("group-training-" + i, "Aprendiz"));
        for (int i = 0; i < 4; i++)
            Check(NexusTrainingRules.Assign(groupTraining, groupTraining.heroes[i].instanceId, 0, out message),
                "Não foi possível montar o treino coletivo com quatro heróis.", ref checks);
        Check(NexusTrainingRules.Capacity(groupTraining) == 4 &&
            !NexusTrainingRules.Assign(groupTraining, groupTraining.heroes[4].instanceId, 0, out message),
            "O Campo aceitou mais de quatro heróis no treino coletivo.", ref checks);
        int suppliesBeforeGroup = groupTraining.trainingSupplies;
        Check(NexusTrainingRules.TrainAssigned(groupTraining, groupTraining.heroes[0].instanceId, out message) &&
            groupTraining.trainingSupplies == suppliesBeforeGroup - 4 &&
            groupTraining.heroes[0].trainingSessions == 1 && groupTraining.heroes[1].trainingSessions == 1 &&
            groupTraining.heroes[2].trainingSessions == 1 && groupTraining.heroes[3].trainingSessions == 1 &&
            groupTraining.heroes[4].trainingSessions == 0,
            "A sessão coletiva não treinou todos ou não cobrou um suprimento por participante.", ref checks);

        HeroInstance desperate = Hero("desperate", "Sobrevivente");
        desperate.stress = 100; desperate.trauma = 100;
        MentalStateRules.Refresh(desperate);
        Check(desperate.mentalState == MentalState.Despair && desperate.mentalPenaltyPercent == 80,
            "Desespero máximo não reduz os atributos em até 80%.", ref checks);

        var controlSave = new GameSaveData { worldSeed = 712, tutorialCompleted = true };
        HeroInstance rebel = Hero("rebel", "Mercenário");
        rebel.masterApproval = 10; rebel.deploymentRefusalActive = true; rebel.deploymentDemandType = "Trust";
        rebel.deploymentDemandTarget = 50; rebel.deploymentDemandText = "exige confiança";
        controlSave.heroes.Add(rebel);
        controlSave.partyPresets.Add(new PartyPresetState { name = "Insubmissos", heroIds = new List<string> { rebel.instanceId },
            outOfControl = true, outOfControlReason = "Todos recusaram.", outOfControlHeroIds = new List<string> { rebel.instanceId } });
        while (controlSave.partyPresets.Count < 5) controlSave.partyPresets.Add(new PartyPresetState { name = "Reserva" });
        Check(HeroDeploymentRules.IsTeamLocked(controlSave, 0, out message),
            "Fora de Controle foi apagado ao apenas reabrir a equipe.", ref checks);
        rebel.masterApproval = 55;
        HeroDeploymentRules.ResolveAllTeamControl(controlSave);
        Check(!controlSave.partyPresets[0].outOfControl && !rebel.deploymentRefusalActive,
            "Atender a exigência registrada não recuperou o controle da equipe.", ref checks);

        HeroInstance hostileA = Hero("hostile-a", "Duelista");
        HeroInstance hostileB = Hero("hostile-b", "Duelista");
        hostileA.bonds.Add(new HeroBond { targetHeroId = hostileB.instanceId, rivalry = 100 });
        hostileB.bonds.Add(new HeroBond { targetHeroId = hostileA.instanceId, rivalry = 100 });
        var hostileParty = new List<HeroInstance> { hostileA, hostileB };
        Check(HeroRelationshipRules.TeamConflictPenalty(hostileA, hostileParty) == 30,
            "Relação hostil não aplicou penalidade real à equipe.", ref checks);
        var conflictRun = new MissionRun { seed = 8123, phase = MissionPhase.Active, objectiveInitialized = true,
            objectiveType = MissionObjectiveType.Survival, objectiveTarget = 999, battlefield = BattlefieldType.Ruins };
        conflictRun.heroes.Add(new CombatUnit { id = hostileA.instanceId, name = hostileA.displayName, hp = 100, maxHp = 100,
            attack = 30, defense = 2, range = 2, speed = 2, attackInterval = 0.7f, energy = 100, maxEnergy = 100,
            sanity = 0, maxSanity = 100, internalHostility = 100, rivalHeroId = hostileB.instanceId, visualSeed = 101 });
        conflictRun.heroes.Add(new CombatUnit { id = hostileB.instanceId, name = hostileB.displayName, hp = 100, maxHp = 100,
            attack = 30, defense = 2, range = 2, speed = 2, attackInterval = 0.7f, energy = 100, maxEnergy = 100,
            sanity = 0, maxSanity = 100, internalHostility = 100, rivalHeroId = hostileA.instanceId, visualSeed = 202, x = 0.5f });
        conflictRun.enemies.Add(new CombatUnit { id = "distant-target", name = "Alvo distante", enemy = true, hp = 9999,
            maxHp = 9999, attack = 0, defense = 999, range = 0.1f, speed = 0, x = 40, z = 40, attackCooldown = 999 });
        for (int i = 0; i < 1200 && !conflictRun.internalConflictOccurred; i++)
            MissionSimulation.Step(conflictRun, 0.05f, 0, 0, false, false, false);
        Check(conflictRun.internalConflictOccurred && conflictRun.heroes.Exists(hero => hero.mentalState == MentalState.Fury),
            "Hostilidade extrema não pôde produzir ataque entre aliados e estado de Fúria.", ref checks);

        var researchSave = new GameSaveData { tutorialCompleted = true, worldSeed = 0x4141, gems = 500, campaignDay = 3 };
        NexusBaseRules.InitializeNewLayout(researchSave);
        var researchBuilding = new NexusBuildingState
        {
            instanceId = "research-lab-fixture", type = NexusBuildingType.MagicResearchLaboratory,
            gridX = -7, gridZ = 2, level = 1
        };
        researchSave.nexusBuildings.Add(researchBuilding);
        HeroInstance researcher = Hero("researcher", "Escriba arcano");
        researcher.intelligence = 30;
        researchSave.heroes.Add(researcher);
        researchBuilding.chiefWorkerId = researcher.instanceId;
        Check(NexusResearchRules.PointsRequired(0) == 30 &&
            NexusResearchRules.IsUnlocked(researchSave, NexusResearchTrack.HeroReaction) &&
            !NexusResearchRules.IsUnlocked(researchSave, NexusResearchTrack.FacilityPerformance) &&
            !NexusResearchRules.IsUnlocked(researchSave, NexusResearchTrack.DungeonDepth),
            "Instalação de pesquisa nível 1 não deixou apenas Tempo de Reação disponível ou alterou o custo inicial de 30 pontos.", ref checks);
        int researchGems = researchSave.gems;
        Check(NexusResearchRules.TryBuyAndAllocatePoint(researchSave, researchBuilding, NexusResearchTrack.HeroReaction, out message) &&
            researchSave.gems == researchGems - 10 && researchSave.heroReactionResearchPoints >= 1,
            "A pesquisa não converteu exatamente 10 gemas em ao menos um ponto-base eficiente.", ref checks);
        researchSave.heroReactionResearchLevel = 1;
        researcher.missionsCompleted = 7;
        HeroInstance mostUsed = Hero("reaction-veteran", "Caçador");
        mostUsed.missionsCompleted = 14; mostUsed.enemiesDefeated = 38;
        HeroInstance reserveHero = Hero("reaction-reserve", "Fazendeiro");
        researchSave.heroes.Add(mostUsed); researchSave.heroes.Add(reserveHero);
        Check(NexusResearchRules.HeroSelfAwarenessUnlocked(researchSave) &&
            NexusResearchRules.HeroSelfAwarenessUnlocked(researchSave, researcher) &&
            NexusResearchRules.HeroSelfAwarenessUnlocked(researchSave, mostUsed) &&
            !NexusResearchRules.HeroSelfAwarenessUnlocked(researchSave, reserveHero) &&
            NexusResearchRules.HeroRecommendation(researchSave, researcher).Contains("função"),
            "Tempo de Reação nível 1 não ficou restrito aos dois heróis mais utilizados.", ref checks);
        researchBuilding.level = 3;
        Check(NexusResearchRules.IsUnlocked(researchSave, NexusResearchTrack.FacilityPerformance) &&
            NexusResearchRules.IsUnlocked(researchSave, NexusResearchTrack.DungeonDepth),
            "Os níveis da instalação não liberaram as três linhas de pesquisa progressivamente.", ref checks);
        researchSave.dungeonDepthResearchLevel = 3;
        string researchedIntel = TowerRules.PreEntryIntel(researchSave, 4);
        Check(researchedIntel.Contains("OBJETIVO") && researchedIntel.Contains("pressão estimada"),
            "Aprofundamento das Dungeons não revelou informações adicionais antes da entrada.", ref checks);
        var hostileWorld = new GameSaveData { worldDifficulty = WorldDifficulty.Hostile };
        var standardWorld = new GameSaveData { worldDifficulty = WorldDifficulty.Standard };
        Check(TowerRules.IsSpecialMissionFloor(hostileWorld, 5) && TowerRules.IsSpecialMissionFloor(hostileWorld, 10) &&
            TowerRules.IsSpecialMissionFloor(hostileWorld, 15) && !TowerRules.IsSpecialMissionFloor(hostileWorld, 6) &&
            TowerRules.IsSpecialMissionFloor(standardWorld, 15) && !TowerRules.IsSpecialMissionFloor(standardWorld, 5),
            "Cadência de missões especiais não diferencia mundos de alta dificuldade (5 em 5) e operações narrativas irregulares.", ref checks);

        HeroInstance noviceClass = Hero("class-one", "Lenhador");
        noviceClass.starGrade = 1; noviceClass.isCombatant = true; HeroClassRules.Refresh(noviceClass);
        HeroInstance apprenticeClass = Hero("class-two", "Aprendiz");
        apprenticeClass.starGrade = 2; apprenticeClass.isCombatant = true; HeroClassRules.Refresh(apprenticeClass);
        HeroInstance civilianClass = Hero("class-civil", "Cozinheiro");
        civilianClass.starGrade = 2; civilianClass.isCombatant = false; HeroClassRules.Refresh(civilianClass);
        HeroInstance evolvedClass = Hero("class-three", "Aprendiz");
        evolvedClass.starGrade = 3; evolvedClass.weapon = HeroWeapon.Katana; evolvedClass.squadDuty = HeroSquadDuty.Striker;
        HeroClassRules.Refresh(evolvedClass);
        string swordClass = evolvedClass.heroClassName;
        evolvedClass.weapon = HeroWeapon.Longbow; evolvedClass.squadDuty = HeroSquadDuty.Ranged; HeroClassRules.Ensure(evolvedClass);
        HeroInstance rangedClass = Hero("class-three-ranged", "Aprendiz");
        rangedClass.starGrade = 3; rangedClass.weapon = HeroWeapon.Longbow; rangedClass.squadDuty = HeroSquadDuty.Ranged;
        HeroClassRules.Refresh(rangedClass);
        Check(noviceClass.heroClassName == "Novato" && apprenticeClass.heroClassName == "Aprendiz" &&
            civilianClass.heroClassName == "Cozinheiro" && swordClass == evolvedClass.heroClassName &&
            swordClass != rangedClass.heroClassName,
            "Classes baixas/civis ou a classe procedural desbloqueada em ★3 não seguem trajetória, arma e função.", ref checks);
        Check(EquipmentTaxonomyRules.Family(HeroWeapon.Katana) == EquipmentTaxonomyRules.Family(HeroWeapon.Sword) &&
            EquipmentTaxonomyRules.Family(HeroWeapon.DaneAxe) == EquipmentTaxonomyRules.Family(HeroWeapon.Axe) &&
            EquipmentTaxonomyRules.Family(HeroArmor.OYoroi) == ArmorFamily.Samurai &&
            !string.IsNullOrWhiteSpace(EquipmentTaxonomyRules.WeaponName(HeroWeapon.MeteorHammer)) &&
            !string.IsNullOrWhiteSpace(EquipmentTaxonomyRules.ArmorName(HeroArmor.MountainPattern)),
            "Catálogo multicultural de armas/armaduras ou maestria compartilhada por categoria está incompleto.", ref checks);
        evolvedClass.abilities = new List<HeroSkillInstance>
        {
            new HeroSkillInstance { displayName = "Arquearia básica", category = "Domínio", level = 3, activeCombat = false }
        };
        var passiveStats = new HeroCombatStats { attack = 10, defense = 5, focus = 5, range = 4, speed = 3, attackInterval = 1 };
        HeroSkillRules.ApplyPassiveCombatEffects(evolvedClass, ref passiveStats);
        Check(passiveStats.attack > 10 && passiveStats.focus > 5 && passiveStats.range > 4,
            "Habilidade passiva compatível continuou meramente descritiva, sem efeito real em combate.", ref checks);
        Check(ResultSlot.RarityColor(1) == ResultSlot.RarityColor(2) &&
            ResultSlot.RarityColor(3) == ResultSlot.RarityColor(4) &&
            ResultSlot.RarityColor(5) == ResultSlot.RarityColor(6) &&
            ResultSlot.RarityColor(2) != ResultSlot.RarityColor(3) &&
            ResultSlot.RarityColor(4) != ResultSlot.RarityColor(5) &&
            ResultSlot.RarityColor(6) != ResultSlot.RarityColor(7),
            "As molduras das cartas não respeitam bronze 1–2, prata 3–4, ouro 5–6 e diamante 7.", ref checks);
        Check(HeroClassBadgeUI.Code(noviceClass) == "N" && HeroClassBadgeUI.Code(rangedClass) == "R",
            "O emblema superior da carta não representa a classe do herói.", ref checks);

        HeroInstance oneStarExperience = Hero("xp-one", "Novato");
        oneStarExperience.level = 8; oneStarExperience.starGrade = 1;
        HeroInstance fourStarExperience = Hero("xp-four", "Veterano");
        fourStarExperience.level = 8; fourStarExperience.starGrade = 4;
        Check(CampaignRules.ExperienceRequired(fourStarExperience) > CampaignRules.ExperienceRequired(oneStarExperience),
            "Heróis de estrelas maiores não exigem mais EXP no mesmo nível.", ref checks);

        var promotionSave = new GameSaveData { nexusMaterials = 999, heroEssence = 99 };
        HeroInstance promotionHero = Hero("promotion-level", "Novato");
        promotionHero.level = 10; promotionHero.starGrade = 1; promotionHero.potential = 90;
        promotionSave.heroes.Add(promotionHero);
        promotionSave.nexusBuildings.Add(new NexusBuildingState { instanceId = "advance-test", type = NexusBuildingType.AdvancementHall, level = 1 });
        RankedMaterialRules.Add(promotionSave, RankedMaterialKind.AdvancementStoneLow, EquipmentRank.D, 1, "Teste");
        Check(NexusRules.Promote(promotionSave, promotionHero.instanceId, out message) && promotionHero.starGrade == 2 && promotionHero.level == 10,
            "A promoção por estrelas resetou o nível do herói.", ref checks);

        var cargoSave = new GameSaveData { gold = 1000 };
        cargoSave.nexusBuildings.Add(new NexusBuildingState { instanceId = "carpentry-test", type = NexusBuildingType.Carpentry, level = 1 });
        RankedMaterialRules.Add(cargoSave, RankedMaterialKind.Leather, EquipmentRank.E, 3, "Teste");
        RankedMaterialRules.Add(cargoSave, RankedMaterialKind.Wood, EquipmentRank.F, 2, "Teste");
        HeroInstance carrier = Hero("carrier", "Mensageiro"); cargoSave.heroes.Add(carrier);
        PotionInstance smallPotion = new PotionInstance { instanceId = "small-dose", displayName = "Poção pequena", type = PotionType.Healing,
            rank = EquipmentRank.D, potency = 20, quantity = 3, carryVersion = 1, size = ConsumableSize.Small, fragilityPercent = 7 };
        PotionInstance mediumPotion = new PotionInstance { instanceId = "medium-dose", displayName = "Elixir médio", type = PotionType.Composure,
            rank = EquipmentRank.B, potency = 40, quantity = 1, carryVersion = 1, size = ConsumableSize.Medium, fragilityPercent = 10 };
        cargoSave.potions.Add(smallPotion); cargoSave.potions.Add(mediumPotion);
        Check(CargoItemRules.ConsumableUnitCapacity(cargoSave, carrier) == 1 &&
            !CargoItemRules.CanAddConsumable(cargoSave, carrier, mediumPotion, out _),
            "Herói sem bolsa não ficou limitado a um consumível pequeno.", ref checks);
        Check(CargoItemRules.TryCraftLeatherWaistBag(cargoSave, out message) && cargoSave.cargoItems.Count == 1,
            "A Carpintaria não criou a bolsa de cintura com seus custos reais.", ref checks);
        carrier.equippedCargoId = cargoSave.cargoItems[0].instanceId;
        Check(CargoItemRules.ConsumableUnitCapacity(cargoSave, carrier) == 3 &&
            CargoItemRules.MediumConsumableCapacity(cargoSave, carrier) == 1 &&
            CargoItemRules.CanAddConsumable(cargoSave, carrier, mediumPotion, out _),
            "A bolsa não liberou três pequenos ou um médio.", ref checks);
        carrier.carriedConsumableIds.Add(smallPotion.instanceId);
        carrier.carriedConsumableIds.Add(smallPotion.instanceId);
        carrier.carriedConsumableIds.Add(smallPotion.instanceId);
        string cargoJson = JsonUtility.ToJson(cargoSave);
        GameSaveData cargoReloaded = JsonUtility.FromJson<GameSaveData>(cargoJson);
        cargoReloaded.Upgrade();
        HeroInstance reloadedCarrier = cargoReloaded.heroes.Find(value => value != null && value.instanceId == carrier.instanceId);
        Check(cargoReloaded.cargoItems.Count == 1 && reloadedCarrier != null &&
            reloadedCarrier.equippedCargoId == cargoSave.cargoItems[0].instanceId && reloadedCarrier.carriedConsumableIds.Count == 3,
            "Bolsa e doses carregadas não sobreviveram ao round-trip do save v40.", ref checks);
        var breakRun = new MissionRun { seed = 42 };
        var breakUnit = new CombatUnit { visualSeed = 7 };
        var fragile = new MissionConsumableState { instanceId = "fragile", slotIndex = 0, breakChancePercent = 100 };
        Check(CargoItemRules.BreaksDuringHandling(breakRun, breakUnit, fragile),
            "A quebra acidental de consumíveis não participa da simulação.", ref checks);

        foreach (SquadOrder order in Enum.GetValues(typeof(SquadOrder)))
            Check(!string.IsNullOrWhiteSpace(MissionSimulation.OrderName(order)), "Ordem sem descrição: " + order, ref checks);
        foreach (SquadFormation formation in Enum.GetValues(typeof(SquadFormation)))
            Check(!string.IsNullOrWhiteSpace(MissionSimulation.FormationName(formation)), "Formação sem descrição: " + formation, ref checks);
        return checks;
    }

    static HeroInstance Hero(string id, string profession)
    {
        return new HeroInstance
        {
            instanceId = id, displayName = "Pessoa " + id, origin = "Aldeia de teste", appearance = "aparência de teste",
            profession = profession, role = HeroRole.Vanguard, temperament = HeroTemperament.Cautious,
            starGrade = 1, level = 1, potential = 48, maxHealth = 80, currentHealth = 80,
            attack = 9, defense = 6, focus = 5, agility = 8, strength = 9, resistance = 6, intelligence = 5,
            willpower = 7, courage = 45, teamwork = 50, trust = 30, visualSeed = id.GetHashCode(), isAlive = true
        };
    }

    static MissionRun ObjectiveFixture(int seed, int floor, TowerRoomType room)
    {
        var run = new MissionRun
        {
            seed = seed, floor = floor, currentNodeId = 20, currentRoomType = room, phase = MissionPhase.Active,
            battlefield = BattlefieldType.Forest, enemyArchetype = WorldEnemyArchetype.Bandits
        };
        run.heroes.Add(new CombatUnit { id = "h1", hp = 80, maxHp = 80 });
        run.heroes.Add(new CombatUnit { id = "h2", hp = 80, maxHp = 80 });
        run.enemies.Add(new CombatUnit { id = "e1", hp = 50, maxHp = 50, enemy = true });
        run.enemies.Add(new CombatUnit { id = "e2", hp = 60, maxHp = 60, enemy = true });
        return run;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        checks++;
        if (!condition) throw new Exception(message);
    }
}
