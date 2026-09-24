using System;

// Never reorder existing values: active missions serialize this enum.
public enum MissionObjectiveType
{
    Elimination,
    Survival,
    Defense,
    Reconnaissance,
    Escort,
    Simultaneous,
    Escape,
    Rescue,
    CapturePosition,
    ProtectStructure,
    DestroyTarget,
    SplitOperation,
    Boss,
    Narrative,
    Gathering
}

public enum MissionObjectiveOutcome { Ongoing, Completed, Failed }

/// <summary>
/// Mission dossier and objective simulation. The briefing deliberately exposes
/// only actionable facts; conditions, traps and enemy doctrine are discovered
/// through time, contact and reconnaissance.
/// </summary>
public static class MissionObjectiveRules
{
    public static void Initialize(MissionRun run)
    {
        if (run == null || run.objectiveInitialized) return;
        run.objectiveInitialized = true;
        run.objectiveElapsed = run.objectiveProgress = run.objectivePulse = 0;
        run.objectiveIntegrity = run.objectiveMaxIntegrity = 100;
        run.missionConditionRevealed = run.isTutorial;
        run.enemyBehaviorRevealed = false;
        run.optionalObjectiveCompleted = false;
        run.trapTriggered = false;
        run.objectiveTargetId = null;

        var random = new DeterministicRandom(unchecked(run.seed ^ run.currentNodeId * 104729 ^ run.floor * 48611 ^ run.objectiveStage * 16127));
        if (run.isTutorial || run.isTutorialFirstFloor || run.legacyExpedition)
            run.objectiveType = MissionObjectiveType.Elimination;
        else if (run.hasFixedFloorDefinition)
            run.objectiveType = run.fixedFloorObjective;
        else if (run.hasLinkedObjective && run.objectiveStage == 0)
            run.objectiveType = run.linkedObjectiveType;
        else if (run.currentRoomType == TowerRoomType.Boss && run.floor % 10 == 0)
            run.objectiveType = MissionObjectiveType.Boss;
        else if (run.currentRoomType == TowerRoomType.Boss && run.floor % 15 == 0)
            run.objectiveType = MissionObjectiveType.Narrative;
        else if (run.openWorld && run.currentRoomType == TowerRoomType.Boss)
            run.objectiveType = MissionObjectiveType.DestroyTarget;
        else
            run.objectiveType = (MissionObjectiveType)random.Range(0, 12);

        if (run.currentRoomType == TowerRoomType.Elite && run.objectiveType == MissionObjectiveType.Elimination)
            run.objectiveType = MissionObjectiveType.Simultaneous;

        if (MissionSimulation.IsValemuralDefense(run))
        {
            run.objectiveType = MissionObjectiveType.Defense;
            run.objectiveIntegrity = run.objectiveMaxIntegrity = 100;
            run.bridgeMaxIntegrity = Math.Max(100f, run.bridgeMaxIntegrity);
            if (run.bridgeIntegrity <= 0) run.bridgeIntegrity = run.bridgeMaxIntegrity;
            run.reinforcementsRemaining = 1;
        }

        run.objectiveTarget = TargetFor(run);
        if (run.objectiveType == MissionObjectiveType.DestroyTarget && run.enemies != null && run.enemies.Count > 0)
            run.objectiveTargetId = run.enemies[run.enemies.Count - 1].id;

        bool canReinforce = run.floor >= 4 && random.Range(0, 100) < Math.Min(55, 15 + run.floor / 2);
        run.reinforcementsRemaining = MissionSimulation.IsValemuralDefense(run) ? 1 :
            canReinforce ? 1 + (run.floor >= 40 && random.Range(0, 100) < 30 ? 1 : 0) : 0;
        run.visibilityPercent = run.battlefield == BattlefieldType.Forest ? 72 : run.battlefield == BattlefieldType.BurningVillage ? 66 :
            run.battlefield == BattlefieldType.Cavern ? 78 : 100;
        BuildDossier(run, random);
    }

    public static bool UsesContinuousPressure(MissionObjectiveType type)
    {
        return type == MissionObjectiveType.Survival || type == MissionObjectiveType.Defense ||
            type == MissionObjectiveType.ProtectStructure || type == MissionObjectiveType.Escort ||
            type == MissionObjectiveType.CapturePosition;
    }

    public static void UpgradeLegacy(MissionRun run)
    {
        if (run == null) return;
        if (!run.objectiveInitialized)
        {
            run.objectiveInitialized = true;
            run.objectiveType = MissionObjectiveType.Elimination;
            run.objectiveTarget = Math.Max(1, run.enemies == null ? 1 : run.enemies.Count);
            run.objectiveIntegrity = run.objectiveMaxIntegrity = 100;
            run.missionConditionRevealed = true;
        }
        if (run.visibilityPercent <= 0) run.visibilityPercent = 100;
        if (string.IsNullOrWhiteSpace(run.primaryObjectiveText))
            BuildDossier(run, new DeterministicRandom(unchecked(run.seed ^ 0x719A)));
    }

    static float TargetFor(MissionRun run)
    {
        if (MissionSimulation.IsValemuralDefense(run)) return 55f;
        switch (run.objectiveType)
        {
            case MissionObjectiveType.Elimination:
            case MissionObjectiveType.Boss:
            case MissionObjectiveType.DestroyTarget: return Math.Max(1, run.enemies == null ? 1 : run.enemies.Count);
            case MissionObjectiveType.Survival: return Math.Min(36, 18 + run.floor / 3);
            case MissionObjectiveType.Defense:
            case MissionObjectiveType.ProtectStructure: return Math.Min(38, 20 + run.floor / 4);
            case MissionObjectiveType.Simultaneous:
            case MissionObjectiveType.Narrative: return Math.Min(28, 14 + run.floor / 5);
            default: return 100;
        }
    }

    static void BuildDossier(MissionRun run, DeterministicRandom random)
    {
        run.missionMapName = run.openWorld ? BattlefieldRules.Name(run.battlefield) + " • " + MissionClimateRules.Name(run) + " • território " +
            (int)(run.mapHalfWidth * 2) + "×" + (int)(run.mapHalfDepth * 2) + "m • setor " +
            (run.objectiveStage + 1) + "/" + Math.Max(1, run.objectiveStageCount) : BattlefieldRules.Name(run.battlefield);
        run.enemyFactionName = WorldGenerationRules.EnemyFamilyName(run.enemyArchetype);
        run.primaryObjectiveText = BriefingFor(run.objectiveType);
        if (run.isSpecialMission)
        {
            string statueRole = run.twinGoddessStatueMode == 1 ? "Defenda a Estátua das Deusas Gêmeas. " :
                run.twinGoddessStatueMode == 2 ? "Destrua o foco hostil ligado à Estátua das Deusas Gêmeas. " :
                "Use a Estátua das Deusas Gêmeas como referência ritual da operação. ";
            run.primaryObjectiveText = statueRole + run.primaryObjectiveText;
        }
        string[] optional = { "Nenhum herói abatido", "Concluir antes de 30 segundos", "Preservar ao menos 70% da integridade", "Revelar a doutrina inimiga" };
        run.optionalObjectiveText = optional[random.Range(0, optional.Length)];
        string[] traps = { "Nenhuma armadilha confirmada", "Runas de impacto ocultas", "Névoa de exaustão", "Solo instável" };
        run.trapText = traps[random.Range(0, traps.Length)];
        run.restrictionText = run.visibilityPercent < 100 ? "Visibilidade limita ataques à distância a " + (int)run.visibilityPercent + "% do alcance" :
            run.objectiveType == MissionObjectiveType.Escape ? "A eliminação não abre a saída" : "Nenhuma restrição confirmada";
        run.reinforcementText = run.reinforcementsRemaining > 0 ? "Sinais de possíveis reforços; quantidade desconhecida" : "Nenhum reforço detectado";
        run.failureConditionText = FailureFor(run.objectiveType);
        run.rewardPreviewText = "Ouro, materiais e experiência; bônus opcional não garantido";
        run.knownInformation = "MAPA • " + run.missionMapName + "\nFACÇÃO • " + run.enemyFactionName +
            "\nOBJETIVO • " + run.primaryObjectiveText + "\nOPCIONAL • " + run.optionalObjectiveText +
            "\nFRACASSO • " + run.failureConditionText;
        if (run.hasLinkedObjective && run.objectiveStage == 0 && !string.IsNullOrWhiteSpace(run.linkedClue))
            run.knownInformation = "FLUXO DO ANDAR " + run.linkedFromFloor + " • " + run.linkedClue + "\n" + run.knownInformation;
        if (!string.IsNullOrWhiteSpace(run.specialMissionTitle))
            run.knownInformation = "REGISTRO NARRATIVO • " + run.specialMissionTitle +
                (string.IsNullOrWhiteSpace(run.specialMissionContext) ? "" : "\nCONTEXTO • " + run.specialMissionContext) +
                "\n" + run.knownInformation;
        run.discoveredInformation = "CONDIÇÃO • não identificada\nARMADILHAS • não identificadas\nREFORÇOS • não confirmados";
        if (MissionSimulation.IsValemuralDefense(run))
        {
            run.missionMapName = "Valemural e Ponte do Norte • cidade sitiada";
            run.enemyFactionName = "Horda goblin dos Lobos Cinzentos";
            run.primaryObjectiveText = "Separe dez heróis: cinco sustentam a Estátua das Deusas Gêmeas na cidade e cinco impedem a queda da ponte do norte até a chegada da cavalaria.";
            run.optionalObjectiveText = "Preservar ao menos 350 dos 500 guardas de Valemural";
            run.trapText = "Ogros aríetes avançam contra a ponte quando a defesa perde formação";
            run.restrictionText = "Os habitantes não conseguem ver nem ouvir os heróis; sinais e ordens diretas aos NPCs são impossíveis";
            run.reinforcementText = "Cavalaria pesada aguarda além da ponte; ela só chega se a travessia permanecer inteira";
            run.failureConditionText = "Queda da Estátua, destruição da ponte, morte dos 500 guardas ou eliminação das duas equipes";
            run.rewardPreviewText = "Recompensa de marco, pista do arco e montarias recuperadas no campo";
            run.knownInformation = "MISSÃO ESPECIAL • O ÚLTIMO SINO DE VALEMURAL\n" +
                "CONTEXTO • " + run.specialMissionContext + "\nMAPA • " + run.missionMapName +
                "\nFORÇA ALIADA • 500 guardas\nFORÇA INIMIGA • mais de 3.000 goblins montados e ogros\nOBJETIVO • " +
                run.primaryObjectiveText + "\nRESTRIÇÃO ESPECTRAL • " + run.restrictionText + "\nFRACASSO • " + run.failureConditionText;
            run.discoveredInformation = "PONTE • passagem estrutural confirmada\nREFORÇOS • cavalaria detectada além do rio\nESTÁTUA • vínculo de sucesso da defesa";
        }
    }

    public static MissionObjectiveOutcome Step(MissionRun run, float dt)
    {
        if (run == null || !run.objectiveInitialized || run.phase != MissionPhase.Active) return MissionObjectiveOutcome.Ongoing;
        run.objectiveElapsed += dt;
        run.objectivePulse += dt;
        if (run.objectiveElapsed >= 4f) run.missionConditionRevealed = true;
        if (run.objectiveElapsed >= 7f || AnyCombatContact(run)) run.enemyBehaviorRevealed = true;
        int knowledgeBit = 1 << Math.Max(0, Math.Min(30, run.objectiveStage));
        if (run.missionConditionRevealed) run.discoveredConditionMask |= knowledgeBit;
        if (run.enemyBehaviorRevealed) run.discoveredEnemyMask |= knowledgeBit;
        RevealDossier(run);
        TriggerTrap(run);
        int livingEnemies = LivingEnemies(run);
        MissionObjectiveOutcome result;

        if (MissionSimulation.IsValemuralDefense(run))
        {
            result = StepValemuralDefense(run, dt);
            if (result == MissionObjectiveOutcome.Completed) EvaluateOptional(run);
            return result;
        }

        switch (run.objectiveType)
        {
            case MissionObjectiveType.Elimination:
            case MissionObjectiveType.Boss:
                run.objectiveProgress = Math.Max(0, run.objectiveTarget - livingEnemies);
                result = livingEnemies == 0 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            case MissionObjectiveType.DestroyTarget:
                CombatUnit target = run.enemies == null ? null : run.enemies.Find(enemy => enemy != null && enemy.id == run.objectiveTargetId);
                run.objectiveProgress = target == null || target.hp <= 0 ? 100 : Math.Max(0, 100 - target.hp * 100 / Math.Max(1, target.maxHp));
                result = target == null || target.hp <= 0 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            case MissionObjectiveType.Survival:
                run.objectiveProgress = Math.Min(run.objectiveTarget, run.objectiveElapsed);
                result = run.objectiveElapsed >= run.objectiveTarget ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            case MissionObjectiveType.Defense:
            case MissionObjectiveType.ProtectStructure:
                run.objectiveProgress = Math.Min(run.objectiveTarget, run.objectiveElapsed);
                float defenseX, defenseZ; ObjectiveAnchor(run, out defenseX, out defenseZ);
                DamageObjectiveFromNearbyEnemies(run, defenseX, defenseZ, 3.4f, 2);
                result = run.objectiveIntegrity <= 0 ? MissionObjectiveOutcome.Failed :
                    run.objectiveElapsed >= run.objectiveTarget ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            case MissionObjectiveType.Reconnaissance:
                result = ProgressNearTarget(run, dt, 2.2f, 28f);
                break;
            case MissionObjectiveType.Escort:
                result = ProgressNearTarget(run, dt, 3.1f, 7f);
                float escortX, escortZ; GuidanceTarget(run, out escortX, out escortZ);
                DamageObjectiveFromNearbyEnemies(run, escortX, escortZ, 3f, 2);
                if (run.objectiveIntegrity <= 0) result = MissionObjectiveOutcome.Failed;
                break;
            case MissionObjectiveType.Escape:
                result = ProgressNearTarget(run, dt, 2.5f, 45f);
                break;
            case MissionObjectiveType.Rescue:
                result = ProgressNearTarget(run, dt, 2.6f, run.objectiveProgress < 50 ? 32f : 24f);
                break;
            case MissionObjectiveType.CapturePosition:
                float captureX, captureZ; ObjectiveAnchor(run, out captureX, out captureZ);
                run.objectiveProgress = LivingHeroesNear(run, captureX, captureZ, 3f) >= Math.Min(2, LivingHeroes(run)) ?
                    Math.Min(100, run.objectiveProgress + dt * 18f) : Math.Max(0, run.objectiveProgress - dt * 5f);
                result = run.objectiveProgress >= 100 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            case MissionObjectiveType.SplitOperation:
                float splitX, splitZ; ObjectiveAnchor(run, out splitX, out splitZ);
                bool both = LivingHeroNear(run, splitX - 5f, splitZ + 2.5f, 2.4f) && LivingHeroNear(run, splitX + 5f, splitZ + 2.5f, 2.4f);
                run.objectiveProgress = both ? Math.Min(100, run.objectiveProgress + dt * 25f) : Math.Max(0, run.objectiveProgress - dt * 3f);
                result = run.heroes == null || LivingHeroes(run) < 2 ? MissionObjectiveOutcome.Failed :
                    run.objectiveProgress >= 100 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
            default:
                run.objectiveProgress = Math.Min(run.objectiveTarget, run.objectiveElapsed);
                float narrativeX, narrativeZ; ObjectiveAnchor(run, out narrativeX, out narrativeZ);
                DamageObjectiveFromNearbyEnemies(run, narrativeX, narrativeZ, 3.2f, 1);
                result = run.objectiveIntegrity <= 0 ? MissionObjectiveOutcome.Failed :
                    run.objectiveElapsed >= run.objectiveTarget && livingEnemies == 0 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
                break;
        }
        if (result == MissionObjectiveOutcome.Completed) EvaluateOptional(run);
        return result;
    }

    static MissionObjectiveOutcome ProgressNearTarget(MissionRun run, float dt, float radius, float speed)
    {
        float x, z; GuidanceTarget(run, out x, out z);
        if (LivingHeroNear(run, x, z, radius)) run.objectiveProgress = Math.Min(100, run.objectiveProgress + dt * speed);
        return run.objectiveProgress >= 100 ? MissionObjectiveOutcome.Completed : MissionObjectiveOutcome.Ongoing;
    }

    public static bool HasGuidanceTarget(MissionRun run)
    {
        if (run == null) return false;
        return run.objectiveType == MissionObjectiveType.Reconnaissance || run.objectiveType == MissionObjectiveType.Escort ||
            run.objectiveType == MissionObjectiveType.Escape || run.objectiveType == MissionObjectiveType.Rescue ||
            run.objectiveType == MissionObjectiveType.CapturePosition || run.objectiveType == MissionObjectiveType.SplitOperation ||
            run.objectiveType == MissionObjectiveType.Narrative;
    }

    public static void GuidanceTarget(MissionRun run, out float x, out float z)
    {
        ObjectiveAnchor(run, out x, out z);
        if (run == null) return;
        switch (run.objectiveType)
        {
            case MissionObjectiveType.Reconnaissance: x += run.objectiveProgress < 50 ? 5f : -5f; z += 3.4f; break;
            case MissionObjectiveType.Escort: z += -5f + Math.Min(100, run.objectiveProgress) * 0.10f; break;
            case MissionObjectiveType.Escape: z += 5f; break;
            case MissionObjectiveType.Rescue: z += run.objectiveProgress < 50 ? 3.5f : -5f; break;
            case MissionObjectiveType.SplitOperation: x += run.objectiveProgress < 50 ? -5f : 5f; z += 2.5f; break;
        }
    }

    public static void ObjectiveAnchor(MissionRun run, out float x, out float z)
    {
        if (MissionSimulation.IsValemuralDefense(run))
        {
            MissionSimulation.ValemuralCityAnchor(run, out x, out z);
            return;
        }
        x = run != null && run.openWorld ? run.stageCenterX : 0f;
        z = run != null && run.openWorld ? run.stageCenterZ : 1.5f;
    }

    public static string Name(MissionObjectiveType type)
    {
        switch (type)
        {
            case MissionObjectiveType.Survival: return "SOBREVIVÊNCIA";
            case MissionObjectiveType.Defense: return "DEFESA";
            case MissionObjectiveType.Reconnaissance: return "RECONHECIMENTO";
            case MissionObjectiveType.Escort: return "ESCOLTA";
            case MissionObjectiveType.Simultaneous: return "OBJETIVOS SIMULTÂNEOS";
            case MissionObjectiveType.Escape: return "FUGA";
            case MissionObjectiveType.Rescue: return "RESGATE";
            case MissionObjectiveType.CapturePosition: return "CAPTURA DE POSIÇÃO";
            case MissionObjectiveType.ProtectStructure: return "PROTEÇÃO DE ESTRUTURA";
            case MissionObjectiveType.DestroyTarget: return "DESTRUIÇÃO DE ALVO";
            case MissionObjectiveType.SplitOperation: return "OPERAÇÃO DIVIDIDA";
            case MissionObjectiveType.Boss: return "CHEFE DE MARCO";
            case MissionObjectiveType.Narrative: return "MISSÃO NARRATIVA";
            case MissionObjectiveType.Gathering: return "COLETA E EXTRAÇÃO";
            default: return "ELIMINAÇÃO";
        }
    }

    static string BriefingFor(MissionObjectiveType type)
    {
        switch (type)
        {
            case MissionObjectiveType.Survival: return "Resista até a abertura da rota; eliminar todos não é necessário.";
            case MissionObjectiveType.Defense: return "Defenda a posição central até o portal estabilizar.";
            case MissionObjectiveType.Reconnaissance: return "Investigue os dois sinais marcados no terreno.";
            case MissionObjectiveType.Escort: return "Acompanhe o eco do Nexus até a saída.";
            case MissionObjectiveType.Simultaneous: return "Elimine as ameaças sem perder a integridade dos selos.";
            case MissionObjectiveType.Escape: return "Alcance a saída ao norte; lutar é opcional.";
            case MissionObjectiveType.Rescue: return "Encontre o cativo e conduza-o ao ponto de extração.";
            case MissionObjectiveType.CapturePosition: return "Mantenha dois heróis na posição central.";
            case MissionObjectiveType.ProtectStructure: return "Proteja a estrutura até a extração.";
            case MissionObjectiveType.DestroyTarget: return "Destrua o alvo prioritário marcado; os demais são opcionais.";
            case MissionObjectiveType.SplitOperation: return "Ocupe os dois flancos simultaneamente com heróis diferentes.";
            case MissionObjectiveType.Boss: return "Derrote o chefe que bloqueia o próximo degrau da Torre.";
            case MissionObjectiveType.Narrative: return "Sobreviva, observe os sinais e alcance o foco narrativo.";
            case MissionObjectiveType.Gathering: return "Colete os depósitos do dia e entregue cada carga no Portal do Mestre.";
            default: return "Elimine a força que bloqueia a passagem.";
        }
    }

    public static string Briefing(MissionRun run) => run == null || !run.objectiveInitialized ?
        "Objetivo ainda não identificado." : MissionSimulation.IsValemuralDefense(run) ?
        "Divida as equipes: proteja a Estátua em Valemural e mantenha a ponte do norte até os reforços atravessarem." :
        BriefingFor(run.objectiveType);

    static string FailureFor(MissionObjectiveType type)
    {
        if (type == MissionObjectiveType.Defense || type == MissionObjectiveType.ProtectStructure || type == MissionObjectiveType.Escort || type == MissionObjectiveType.Simultaneous)
            return "Integridade do objetivo chegar a zero ou toda a equipe ser abatida";
        if (type == MissionObjectiveType.SplitOperation) return "Perder a capacidade de ocupar os dois flancos";
        if (type == MissionObjectiveType.Gathering) return "Toda a equipe ser abatida; saída voluntária é permitida";
        return "Toda a equipe ser abatida";
    }

    public static string Status(MissionRun run)
    {
        if (run == null || !run.objectiveInitialized) return "OBJETIVO • aguardando leitura";
        if (MissionSimulation.IsValemuralDefense(run))
        {
            int remaining = Math.Max(0, (int)Math.Ceiling(run.objectiveTarget - run.objectiveElapsed));
            return "DEFESA DE VALEMURAL • GUARDAS " + Math.Max(0, run.alliedNpcRemaining) + "/" + Math.Max(1, run.alliedNpcInitial) +
                " • HORDA " + Math.Max(0, run.enemyArmyRemaining) + "/" + Math.Max(1, run.enemyArmyInitial) +
                " • ESTÁTUA " + Math.Max(0, (int)run.objectiveIntegrity) + "% • PONTE " + Math.Max(0, (int)run.bridgeIntegrity) +
                "% • " + (run.strongReinforcementsArrived ? "REFORÇOS CHEGARAM" : "REFORÇOS " + remaining + "s");
        }
        string progress;
        if (run.objectiveType == MissionObjectiveType.Elimination || run.objectiveType == MissionObjectiveType.Boss)
            progress = (int)run.objectiveProgress + "/" + Math.Max(1, (int)run.objectiveTarget) + " ameaças";
        else if (run.objectiveType == MissionObjectiveType.Survival || run.objectiveType == MissionObjectiveType.Defense ||
            run.objectiveType == MissionObjectiveType.ProtectStructure || run.objectiveType == MissionObjectiveType.Simultaneous || run.objectiveType == MissionObjectiveType.Narrative)
            progress = Math.Min((int)run.objectiveTarget, (int)run.objectiveElapsed) + "/" + Math.Max(1, (int)run.objectiveTarget) + "s";
        else if (run.objectiveType == MissionObjectiveType.Gathering)
            progress = run.dailyMaterialDelivered + "/" + Math.Max(1, run.dailyMaterialTarget) + " cargas no portal";
        else progress = Math.Min(100, (int)run.objectiveProgress) + "%";
        if (UsesIntegrity(run.objectiveType)) progress += " • integridade " + Math.Max(0, (int)run.objectiveIntegrity) + "%";
        return "OBJETIVO • " + Name(run.objectiveType) + " • " + progress;
    }

    public static string ConditionIntel(MissionRun run)
    {
        if (run == null || !run.missionConditionRevealed) return "CONDIÇÃO • interferência ainda não identificada";
        return "CONDIÇÃO REVELADA • " + BattlefieldRules.Effect(run.battlefield) + " • " + run.restrictionText;
    }

    public static string EnemyIntel(MissionRun run)
    {
        if (run == null || !run.enemyBehaviorRevealed) return "INIMIGOS • comportamento desconhecido";
        string progression = " • equipamento " + RankedMaterialRules.RankForFloor(run.floor) +
            " • doutrina tática " + TowerRules.DifficultyTier(run.floor) + "/5";
        switch (run.enemyArchetype)
        {
            case WorldEnemyArchetype.Wolves: return "INIMIGOS • a matilha isola o herói mais ferido" + progression;
            case WorldEnemyArchetype.Bandits: return "INIMIGOS • bandidos procuram o alvo mais vulnerável" + progression;
            case WorldEnemyArchetype.Kobolds: return "INIMIGOS • kobolds cercam quem demonstra fraqueza" + progression;
            case WorldEnemyArchetype.Orcs: return "INIMIGOS • orcs desafiam o integrante mais resistente" + progression;
            case WorldEnemyArchetype.Cultists: return "INIMIGOS • cultistas perseguem a maior presença mágica" + progression;
            case WorldEnemyArchetype.Harpies: return "INIMIGOS • harpias mergulham sobre a menor defesa" + progression;
            default: return "INIMIGOS • pressão adaptativa sobre a formação" + progression;
        }
    }

    public static string Dossier(MissionRun run)
    {
        if (run == null) return "Dossiê indisponível.";
        return run.knownInformation + "\n\nDESCOBERTO DURANTE A MISSÃO\n" + run.discoveredInformation +
            "\nRECOMPENSAS • " + run.rewardPreviewText;
    }

    public static string OptionalOutcome(MissionRun run)
    {
        if (run == null || string.IsNullOrWhiteSpace(run.optionalObjectiveText)) return "Sem objetivo opcional registrado.";
        return "Opcional \"" + run.optionalObjectiveText + "\": " + (run.optionalObjectiveCompleted ? "concluído" : "não concluído") + ".";
    }

    public static bool RequiresEnemyElimination(MissionObjectiveType type) =>
        type == MissionObjectiveType.Elimination || type == MissionObjectiveType.Boss;

    static bool UsesIntegrity(MissionObjectiveType type) => type == MissionObjectiveType.Defense || type == MissionObjectiveType.Escort ||
        type == MissionObjectiveType.Simultaneous || type == MissionObjectiveType.ProtectStructure;

    static void RevealDossier(MissionRun run)
    {
        if (MissionSimulation.IsValemuralDefense(run))
        {
            run.discoveredInformation = "ESTÁTUA • " + Math.Max(0, (int)run.objectiveIntegrity) + "%\nPONTE DO NORTE • " +
                Math.Max(0, (int)run.bridgeIntegrity) + "%\nGUARDA DE VALEMURAL • " + Math.Max(0, run.alliedNpcRemaining) +
                " sobreviventes\nHORDA • cerca de " + Math.Max(0, run.enemyArmyRemaining) +
                " combatentes\nPERCEPÇÃO DOS NPCS • os heróis permanecem invisíveis e inaudíveis";
            return;
        }
        string condition = run.missionConditionRevealed ? BattlefieldRules.Effect(run.battlefield) + " • " + run.restrictionText : "não identificada";
        string trap = run.trapTriggered ? run.trapText : "não identificadas";
        string reinforcement = run.enemyBehaviorRevealed ? run.reinforcementText : "não confirmados";
        run.discoveredInformation = "CONDIÇÃO • " + condition + "\nARMADILHAS • " + trap + "\nREFORÇOS • " + reinforcement;
    }

    static void TriggerTrap(MissionRun run)
    {
        if (run.trapTriggered || run.objectiveElapsed < 6f || string.IsNullOrWhiteSpace(run.trapText) || run.trapText.StartsWith("Nenhuma")) return;
        run.trapTriggered = true;
        if (run.heroes != null) foreach (CombatUnit hero in run.heroes)
            if (hero != null && hero.hp > 0) hero.hp = Math.Max(1, hero.hp - Math.Max(1, hero.maxHp / 25));
        run.lastEvent = "ARMADILHA REVELADA • " + run.trapText + ". A equipe sofreu dano leve.";
    }

    static void EvaluateOptional(MissionRun run)
    {
        string value = run.optionalObjectiveText ?? "";
        if (value.StartsWith("Nenhum")) run.optionalObjectiveCompleted = run.heroes != null && !run.heroes.Exists(hero => hero != null && hero.hp <= 0);
        else if (value.StartsWith("Concluir")) run.optionalObjectiveCompleted = run.objectiveElapsed <= 30f;
        else if (value.StartsWith("Preservar")) run.optionalObjectiveCompleted = run.objectiveIntegrity >= 70f;
        else run.optionalObjectiveCompleted = run.enemyBehaviorRevealed;
    }

    static MissionObjectiveOutcome StepValemuralDefense(MissionRun run, float dt)
    {
        float cityX, cityZ, bridgeX, bridgeZ;
        MissionSimulation.ValemuralCityAnchor(run, out cityX, out cityZ);
        MissionSimulation.ValemuralBridgeAnchor(run, out bridgeX, out bridgeZ);
        int cityTeam = LivingAssignedHeroesNear(run, 0, Math.Max(1, run.secondTeamStartIndex), cityX, cityZ, 10.5f);
        int bridgeTeam = LivingAssignedHeroesNear(run, Math.Max(1, run.secondTeamStartIndex),
            run.heroes == null ? 0 : run.heroes.Count, bridgeX, bridgeZ, 10.5f);
        run.cityHeld = cityTeam > 0;
        run.bridgeHeld = bridgeTeam > 0;
        run.objectiveProgress = Math.Min(run.objectiveTarget, run.objectiveElapsed);
        run.specialArmyPulse += dt;
        while (run.specialArmyPulse >= 1f && !run.strongReinforcementsArrived)
        {
            run.specialArmyPulse -= 1f;
            int livingVisibleEnemies = LivingEnemies(run);
            int enemyPressure = Math.Max(1, run.enemyArmyRemaining / 420) + livingVisibleEnemies / 2;
            int alliedDamage = 23 + Math.Max(0, run.alliedNpcRemaining) / 42 + cityTeam * 4 + bridgeTeam * 5;
            run.enemyArmyRemaining = Math.Max(0, run.enemyArmyRemaining - alliedDamage);
            int guardLoss = Math.Max(0, enemyPressure + (cityTeam == 0 ? 8 : 0) - cityTeam * 2);
            run.alliedNpcRemaining = Math.Max(0, run.alliedNpcRemaining - guardLoss);
            if (cityTeam == 0)
                run.objectiveIntegrity = Math.Max(0, run.objectiveIntegrity - Math.Max(3, enemyPressure / 2));
            else if (cityTeam < 3)
                run.objectiveIntegrity = Math.Max(0, run.objectiveIntegrity - 1);
            if (bridgeTeam == 0)
                run.bridgeIntegrity = Math.Max(0, run.bridgeIntegrity - Math.Max(4, 3 + run.ogreReserve / 10));
            else if (bridgeTeam < 3)
                run.bridgeIntegrity = Math.Max(0, run.bridgeIntegrity - 1);
        }
        if (run.objectiveIntegrity <= 0 || run.bridgeIntegrity <= 0 || run.alliedNpcRemaining <= 0 || LivingHeroes(run) <= 0)
            return MissionObjectiveOutcome.Failed;
        if (run.objectiveElapsed >= run.objectiveTarget && run.bridgeHeld && run.cityHeld)
        {
            run.strongReinforcementsArrived = true;
            run.enemyArmyRemaining = 0;
            run.reinforcementsRemaining = 0;
            run.lastEvent = "A ponte resistiu. A cavalaria atravessou ao som do último sino e rompeu a horda diante de Valemural.";
            return MissionObjectiveOutcome.Completed;
        }
        return MissionObjectiveOutcome.Ongoing;
    }

    static int LivingAssignedHeroesNear(MissionRun run, int first, int last, float x, float z, float radius)
    {
        if (run == null || run.heroes == null) return 0;
        int count = 0;
        float radiusSquared = radius * radius;
        first = Math.Max(0, first);
        last = Math.Min(run.heroes.Count, Math.Max(first, last));
        for (int i = first; i < last; i++)
        {
            CombatUnit hero = run.heroes[i];
            if (hero == null || hero.hp <= 0) continue;
            float dx = hero.x - x, dz = hero.z - z;
            if (dx * dx + dz * dz <= radiusSquared) count++;
        }
        return count;
    }

    static void DamageObjectiveFromNearbyEnemies(MissionRun run, float x, float z, float radius, int damagePerEnemy)
    {
        if (run.objectivePulse < 1f) return;
        run.objectivePulse -= 1f;
        int pressure = 0;
        if (run.enemies != null) foreach (CombatUnit enemy in run.enemies)
        {
            if (enemy == null || enemy.hp <= 0) continue;
            float dx = enemy.x - x, dz = enemy.z - z;
            if (dx * dx + dz * dz <= radius * radius) pressure += damagePerEnemy;
        }
        run.objectiveIntegrity = Math.Max(0, run.objectiveIntegrity - pressure);
    }

    static bool LivingHeroNear(MissionRun run, float x, float z, float radius) => LivingHeroesNear(run, x, z, radius) > 0;

    static int LivingHeroesNear(MissionRun run, float x, float z, float radius)
    {
        if (run.heroes == null) return 0;
        int count = 0;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            float dx = hero.x - x, dz = hero.z - z;
            if (dx * dx + dz * dz <= radius * radius) count++;
        }
        return count;
    }

    static int LivingHeroes(MissionRun run)
    {
        if (run.heroes == null) return 0;
        int count = 0; foreach (CombatUnit hero in run.heroes) if (hero != null && hero.hp > 0) count++;
        return count;
    }

    static int LivingEnemies(MissionRun run)
    {
        if (run.enemies == null) return 0;
        int count = 0; foreach (CombatUnit enemy in run.enemies) if (enemy != null && enemy.hp > 0) count++;
        return count;
    }

    static bool AnyCombatContact(MissionRun run)
    {
        if (run.heroes != null) foreach (CombatUnit hero in run.heroes) if (hero != null && hero.damageTaken > 0) return true;
        if (run.enemies != null) foreach (CombatUnit enemy in run.enemies) if (enemy != null && enemy.damageTaken > 0) return true;
        return false;
    }
}
