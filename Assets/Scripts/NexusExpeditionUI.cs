using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject preparationPanel, missionPanel;
    Text preparedName, preparedStats, trainingStatus, preparationMessage;
    Text missionTitle, missionBriefing, missionStatus, missionTeam, missionReward;
    Text selectedFloorCaption;
    Text weaponCaption, offhandCaption, storedWeaponCaption, armorCaption, cargoCaption, consumableCaption, gripCaption, trainingCaption, startCaption, secondaryCaption;
    Button weaponButton, offhandButton, storedWeaponButton, armorButton, cargoButton, consumableButton, gripButton, trainButton, restButton, startMissionButton, secondaryMissionButton, replayLibraryButton;
    Button previousFloorButton, nextFloorButton, specialTeamButton;
    ScrollRect routeScroll;
    RectTransform routeRows;
    string preparedHeroId;
    TrainingFocus trainingFocus;

    void BuildPreparation(Transform canvas)
    {
        if (BuildModernTeamPage(canvas, true)) { BuildEquipmentSelection(canvas); return; }
        RectTransform panel = Panel("PreparationPanel", canvas);
        preparationPanel = panel.gameObject;
        BuildPreparationTeams(panel);
        preparationPrevious = Button(panel, "PreviousHero", GameText.Get("prepare69.previous"), 0.03f, 0.755f, 0.17f, 0.865f, () => ChangePreparedHero(-1));
        preparedName = Label(panel, "PreparedName", "", 0.19f, 0.755f, 0.81f, 0.865f, 18, TextAnchor.MiddleCenter);
        preparedName.resizeTextForBestFit = true; preparedName.resizeTextMinSize = 12; preparedName.resizeTextMaxSize = 18;
        preparationNext = Button(panel, "NextHero", GameText.Get("prepare69.next"), 0.83f, 0.755f, 0.97f, 0.865f, () => ChangePreparedHero(1));
        preparedStats = Label(panel, "PreparedStats", "", 0.03f, 0.60f, 0.48f, 0.75f, 13);
        Label(panel, "ArsenalTitle", "ARSENAL • PRINCIPAL / SECUNDÁRIA / ARMADURA", 0.03f, 0.535f, 0.48f, 0.59f, 12);
        weaponButton = Button(panel, "MainHand", "PRINCIPAL", 0.03f, 0.48f, 0.48f, 0.54f, () =>
        {
            HeroInstance hero = PreparationHero(); if (hero == null) return;
            OpenEquipmentSelection(hero, EquipmentSlot.MainHand);
        });
        weaponCaption = weaponButton.GetComponentInChildren<Text>();
        offhandButton = Button(panel, "OffHand", "SECUNDÁRIA", 0.03f, 0.415f, 0.48f, 0.475f, () =>
        {
            HeroInstance hero = PreparationHero(); if (hero == null) return;
            OpenEquipmentSelection(hero, EquipmentSlot.OffHand);
        });
        offhandCaption = offhandButton.GetComponentInChildren<Text>();
        storedWeaponButton = Button(panel, "StoredWeapon", "ARMA GUARDADA", 0.03f, 0.35f, 0.48f, 0.41f, () =>
        {
            HeroInstance hero = PreparationHero(); if (hero == null) return;
            OpenEquipmentSelection(hero, EquipmentSlot.StoredSecondary);
        });
        storedWeaponCaption = storedWeaponButton.GetComponentInChildren<Text>();
        armorButton = Button(panel, "Armor", "ARMADURA", 0.03f, 0.285f, 0.48f, 0.345f, () =>
        {
            HeroInstance hero = PreparationHero(); if (hero == null) return;
            OpenEquipmentSelection(hero, EquipmentSlot.Armor);
        });
        armorCaption = armorButton.GetComponentInChildren<Text>();
        cargoButton = Button(panel, "Cargo", "ITEM DE CARGA", 0.03f, 0.22f, 0.48f, 0.28f, CyclePreparedCargo);
        cargoCaption = cargoButton.GetComponentInChildren<Text>();
        consumableButton = Button(panel, "Consumable", "CONSUMÍVEIS", 0.03f, 0.155f, 0.48f, 0.215f, CyclePreparedConsumable);
        consumableCaption = consumableButton.GetComponentInChildren<Text>();
        gripButton = Button(panel, "Grip", "EMPUNHADURA", 0.03f, 0.09f, 0.48f, 0.15f, () =>
        { HeroInstance hero = PreparationHero(); if (hero != null && CanPrepareHero(hero.instanceId)) ui.Expedition.ToggleGrip(hero.instanceId); RefreshPreparation(); });
        gripCaption = gripButton.GetComponentInChildren<Text>();
        Label(panel, "EquipmentHint", "ARMA GUARDADA: somente armas pequenas. Sem bolsa: 1 consumível pequeno. Bolsa de cintura: 3 pequenos ou 1 médio; frascos ainda podem quebrar no manuseio.", 0.03f, 0.005f, 0.48f, 0.085f, 9);
        trainingStatus = Label(panel, "PreparationStatus", "", 0.53f, 0.075f, 0.97f, 0.125f, 12);
        preparationFormTeam = Button(panel, "PartySubtab", "", 0.53f, 0.245f, 0.97f, 0.345f, () => Show(NexusPage.Heroes));
        restButton = Button(panel, "Rest", GameText.Get("prepare69.rest"), 0.53f, 0.135f, 0.97f, 0.235f, RestPreparationTeam);
        preparationMessage = Label(panel, "PreparationMessage", "", 0.53f, 0.005f, 0.97f, 0.07f, 11, TextAnchor.MiddleCenter);
        BuildEquipmentSelection(canvas);
    }

    HeroInstance PreparationHero()
    {
        if (preparationView != null) return TeamPreparationProjection.Find(GameSaveService.Current, preparationView.SelectedId);
        RefreshPreparationMembers();
        HeroInstance hero = PreparationTeamRoster.Selected(preparationMembers, preparedHeroId);
        preparedHeroId = hero?.instanceId;
        return hero;
    }

    void ChangePreparedHero(int direction)
    {
        RefreshPreparationMembers();
        var hero = PreparationTeamRoster.Move(preparationMembers, preparedHeroId, direction);
        if (hero == null) return;
        HideEquipmentSelection(); preparedHeroId = hero.instanceId;
        if (preparationView != null) preparationView.SelectHero(preparedHeroId);
        RefreshPreparation();
    }

    void RefreshPreparation()
    {
        if (preparationView != null) { preparationView.RefreshData(); return; }
        HeroInstance hero = PreparationHero();
        GameSaveData save = GameSaveService.Current;
        if (hero != null) HeroIdentityRules.UpgradeHero(hero);
        RefreshPreparationTeams();
        RefreshPreparationDemand(hero);
        bool available = hero != null && save.activeMission == null;
        List<EquipmentInstance> weapons = hero == null ? new List<EquipmentInstance>() : EquipmentGachaRules.AvailableFor(save, hero, EquipmentSlot.MainHand);
        List<EquipmentInstance> offhands = hero == null ? new List<EquipmentInstance>() : EquipmentGachaRules.AvailableFor(save, hero, EquipmentSlot.OffHand);
        List<EquipmentInstance> storedWeapons = hero == null ? new List<EquipmentInstance>() : EquipmentGachaRules.AvailableFor(save, hero, EquipmentSlot.StoredSecondary);
        List<EquipmentInstance> armors = hero == null ? new List<EquipmentInstance>() : EquipmentGachaRules.AvailableFor(save, hero, EquipmentSlot.Armor);
        weaponButton.interactable = available && (weapons.Count > 0 || !string.IsNullOrEmpty(hero.equippedMainHandId));
        offhandButton.interactable = available && (offhands.Count > 0 || !string.IsNullOrEmpty(hero.equippedOffHandId));
        storedWeaponButton.interactable = available && (storedWeapons.Count > 0 || !string.IsNullOrEmpty(hero.storedSecondaryWeaponId));
        armorButton.interactable = available && (armors.Count > 0 || !string.IsNullOrEmpty(hero.equippedArmorId));
        consumableButton.interactable = available && save.potions != null && save.potions.Count > 0;
        cargoButton.interactable = available && save.cargoItems != null && save.cargoItems.Count > 0;
        restButton.interactable = available;
        preparationMessage.text = CampaignEventText.Present(save, save.activeMission, ui.Expedition.LastMessage);
        if (hero == null)
        {
            preparedName.text = GameText.Get("prepare69.noMember");
            preparedStats.text = GameText.Get("prepare69.noMemberHint");
            trainingStatus.text = GameText.Get("prepare69.status", GameText.Arg("day", save.campaignDay));
            preparationMessage.text = GameText.Get("prepare69.noActions");
            weaponCaption.text = "PRINCIPAL"; offhandCaption.text = "SECUNDÁRIA"; storedWeaponCaption.text = "ARMA GUARDADA"; armorCaption.text = "ARMADURA";
            cargoCaption.text = "ITEM DE CARGA"; consumableCaption.text = "CONSUMÍVEIS";
            gripCaption.text = "EMPUNHADURA"; gripButton.interactable = false;
            return;
        }
        preparedName.text = GameText.Get("prepare69.selected", GameText.Arg("hero", hero.displayName), GameText.Arg("stars", hero.Stars),
            GameText.Arg("level", hero.level), GameText.Arg("class", HeroClassRules.DisplayClass(hero)), GameText.Arg("duty", GameText.Get("roster68.duty." + hero.squadDuty)));
        preparedStats.text = $"FORÇA {HeroIdentityRules.TotalStrength(hero)}/{HeroIdentityRules.MaximumStrength(hero)}  •  INTELECTO {HeroIdentityRules.TotalIntelligence(hero)}/{HeroIdentityRules.MaximumIntelligence(hero)}\n" +
            $"VITALIDADE {HeroIdentityRules.TotalResistance(hero)}/{HeroIdentityRules.MaximumResistance(hero)}  •  AGILIDADE {HeroIdentityRules.TotalAgility(hero)}/{HeroIdentityRules.MaximumAgility(hero)}\n" +
            $"HABILIDADE: {HeroIdentityRules.EffectiveSkillLabel(hero)}\nVIDA {hero.currentHealth}/{hero.maxHealth} • EXP {hero.experience}/{CampaignRules.ExperienceRequired(hero)}\n" +
            (hero.mentalState == MentalState.Stable ? "MENTAL: ESTÁVEL" : MentalStateRules.StatusMessage(hero));
        trainingStatus.text = GameText.Get("prepare69.condition", GameText.Arg("day", save.campaignDay), GameText.Arg("fatigue", hero.fatigue),
            GameText.Arg("injury", hero.injuryDays), GameText.Arg("rest", GameText.Get("prepare69.restHint")));
        EquipmentInstance weapon = EquipmentGachaRules.Find(save, hero.equippedMainHandId);
        EquipmentInstance offhand = EquipmentGachaRules.Find(save, hero.equippedOffHandId);
        EquipmentInstance storedWeapon = EquipmentGachaRules.Find(save, hero.storedSecondaryWeaponId);
        EquipmentInstance armor = EquipmentGachaRules.Find(save, hero.equippedArmorId);
        weaponCaption.text = weapon == null ? "PRINCIPAL • [F] ESPADA ENFERRUJADA NA MISSÃO" : "PRINCIPAL • " + EquipmentGachaRules.RankTag(weapon) + " " + weapon.displayName.ToUpperInvariant() +
            (weapon.enhancementLevel > 0 ? "  +" + weapon.enhancementLevel : "") + "\n" + EquipmentGachaRules.BonusText(weapon);
        offhandCaption.text = offhand == null ? "SECUNDÁRIA • VAZIA" : "SECUNDÁRIA • " + EquipmentGachaRules.RankTag(offhand) + " " + offhand.displayName.ToUpperInvariant() +
            (offhand.enhancementLevel > 0 ? "  +" + offhand.enhancementLevel : "") + "\n" + EquipmentGachaRules.BonusText(offhand);
        storedWeaponCaption.text = storedWeapon == null ? "ARMA GUARDADA • VAZIA" : "ARMA GUARDADA • " + EquipmentGachaRules.RankTag(storedWeapon) + " " + storedWeapon.displayName.ToUpperInvariant();
        armorCaption.text = armor == null ? "SEM ARMADURA • ABRIR ARSENAL" : EquipmentGachaRules.RankTag(armor) + " " + armor.displayName.ToUpperInvariant() +
            (armor.enhancementLevel > 0 ? "  +" + armor.enhancementLevel : "") + "\n" + EquipmentGachaRules.BonusText(armor);
        cargoCaption.text = CargoItemRules.CargoDescription(save, hero);
        consumableCaption.text = CargoItemRules.DescribeLoadout(save, hero).ToUpperInvariant();
        bool versatile = weapon != null && EquipmentGachaRules.Handedness(weapon.weapon) == WeaponHandedness.Versatile;
        gripButton.interactable = available && versatile;
        gripCaption.text = weapon == null ? "EMPUNHADURA • ARMA PADRÃO" : EquipmentGachaRules.HandednessText(weapon.weapon) +
            (versatile ? " • USANDO " + (hero.weaponGripMode == WeaponGripMode.TwoHanded ? "2 MÃOS" : "1 MÃO") : "");
    }

    void CyclePreparedConsumable()
    {
        HeroInstance hero = PreparationHero();
        GameSaveData save = GameSaveService.Current;
        if (hero == null || save == null || !CanPrepareHero(hero.instanceId)) return;
        CargoItemRules.TryCycleConsumable(save, hero, out string message);
        if (preparationMessage != null) preparationMessage.text = message; else preparationView?.SetStatus(GameText.LocalizeLiteral(message));
        GameSaveService.Save();
        RefreshPreparation();
    }

    void CyclePreparedCargo()
    {
        HeroInstance hero = PreparationHero();
        if (hero == null || !CanPrepareHero(hero.instanceId)) return;
        CargoItemRules.TryCycleCargo(GameSaveService.Current, hero, out string message);
        if (preparationMessage != null) preparationMessage.text = message; else preparationView?.SetStatus(GameText.LocalizeLiteral(message));
        GameSaveService.Save();
        RefreshPreparation();
    }

    void BuildMission(Transform canvas)
    {
        if (BuildModernTower(canvas)) return;
        RectTransform panel = Panel("MissionPanel", canvas);
        missionPanel = panel.gameObject;
        missionTitle = Label(panel, "MissionTitle", "TORRE INFINITA", 0.03f, 0.90f, 0.97f, 0.98f, 21);
        previousFloorButton = Button(panel, "PreviousFloor", "◀ ANDAR", 0.03f, 0.825f, 0.15f, 0.895f, () => CycleTowerFloor(-1));
        selectedFloorCaption = Label(panel, "SelectedFloor", "", 0.16f, 0.825f, 0.48f, 0.895f, 14, TextAnchor.MiddleCenter);
        nextFloorButton = Button(panel, "NextFloor", "ANDAR ▶", 0.49f, 0.825f, 0.61f, 0.895f, () => CycleTowerFloor(1));
        specialTeamButton = Button(panel, "SpecialSecondTeam", "2ª EQUIPE", 0.64f, 0.825f, 0.97f, 0.895f, CycleSpecialMissionTeam);
        missionBriefing = Label(panel, "Briefing", "", 0.03f, 0.70f, 0.61f, 0.82f, 12, TextAnchor.UpperLeft);
        missionBriefing.resizeTextForBestFit = true; missionBriefing.resizeTextMinSize = 9; missionBriefing.resizeTextMaxSize = 12;
        routeScroll = RowsScroll(panel, "TowerRoutes", 0.03f, 0.20f, 0.61f, 0.69f, out routeRows);
        missionTeam = Label(panel, "MissionTeam", "", 0.64f, 0.31f, 0.97f, 0.85f, 13, TextAnchor.UpperLeft);
        missionTeam.resizeTextForBestFit = true; missionTeam.resizeTextMinSize = 9; missionTeam.resizeTextMaxSize = 13;
        missionReward = Label(panel, "Reward", "", 0.64f, 0.20f, 0.97f, 0.30f, 12, TextAnchor.MiddleCenter);
        missionStatus = Label(panel, "MissionStatus", "", 0.03f, 0.14f, 0.97f, 0.195f, 11, TextAnchor.MiddleCenter);
        startMissionButton = Button(panel, "EnterMission", "GERAR ANDAR", 0.03f, 0.025f, 0.49f, 0.13f, () =>
        { ui.Expedition.StartOrResume(); RefreshMission(); });
        startCaption = startMissionButton.GetComponentInChildren<Text>();
        secondaryMissionButton = Button(panel, "ReviewOrAbandon", "REVER EQUIPE", 0.51f, 0.025f, 0.73f, 0.13f, () =>
        {
            if (GameSaveService.Current.activeMission == null)
            {
                TutorialStage stage = TutorialRules.Stage(GameSaveService.Current);
                Show(stage == TutorialStage.AdvancedSummon ? NexusPage.Altar : stage == TutorialStage.Synthesis ? NexusPage.Nexus : NexusPage.Party);
            }
            else ui.Expedition.AbandonFromMap();
        });
        secondaryCaption = secondaryMissionButton.GetComponentInChildren<Text>();
        replayLibraryButton = Button(panel, "ReplayLibrary", "REPLAYS", 0.75f, 0.025f, 0.97f, 0.13f, OpenReplayLibrary);
        BuildReplayLibrary(panel);
        BuildThirdTeamButton(panel);
    }

    void RefreshMission()
    {
        if (towerView != null) { towerView.Enter(); towerView.SetStatus(ui.Expedition.LastMessage); return; }
        GameSaveData save = GameSaveService.Current;
        MissionRun run = save.activeMission;
        MissionReplayRules.UpgradeSave(save);
        int replayCount = save.missionReplays == null ? 0 : save.missionReplays.Count;
        replayLibraryButton.GetComponentInChildren<Text>().text = "REPLAYS • " + replayCount;
        replayLibraryButton.interactable = run == null && replayCount > 0;
        ClearRows(routeRows);
        string recovery = CampaignRecoveryRules.Hint(save);
        if (!string.IsNullOrEmpty(recovery)) AddRouteInformation(GameText.Get("recovery90.title"), recovery);
        bool tutorial = !save.tutorialCompleted || (run != null && (run.isTutorial || run.isTutorialFirstFloor));
        TutorialStage tutorialStage = TutorialRules.Stage(save);
        int selectedFloor = TowerRules.SelectedFloor(save);
        bool replaySelection = selectedFloor <= save.highestTowerFloor;
        bool canSelectFloor = !tutorial && run == null && save.highestTowerFloor > 0;
        previousFloorButton.gameObject.SetActive(canSelectFloor);
        nextFloorButton.gameObject.SetActive(canSelectFloor);
        selectedFloorCaption.gameObject.SetActive(!tutorial && run == null);
        bool requiresTwoTeams = !tutorial && run == null && TowerRules.RequiresTwoTeams(selectedFloor);
        specialTeamButton.gameObject.SetActive(requiresTwoTeams);
        if (requiresTwoTeams)
        {
            int second = Mathf.Clamp(save.specialMissionSecondaryPartyIndex, 0, 4);
            PartyPresetState preset = save.partyPresets[second];
            specialTeamButton.GetComponentInChildren<Text>().text = "2ª EQUIPE • " + preset.name.ToUpperInvariant() + " " + preset.heroIds.Count + "/5";
        }
        if (!tutorial && run == null)
        {
            selectedFloorCaption.text = "ANDAR " + selectedFloor + "/100 • " + (replaySelection ? "REPLAY" : "PROGRESSÃO");
            previousFloorButton.interactable = selectedFloor > 1;
            nextFloorButton.interactable = selectedFloor < Mathf.Min(TowerRules.MaxFloor, save.highestTowerFloor + 1);
        }
        missionTitle.text = tutorial ? (tutorialStage == TutorialStage.FirstTowerFloor || run != null && run.isTutorialFirstFloor ?
            "TUTORIAL • PRIMEIRO ANDAR DA TORRE" : "PRÓLOGO • O SOBREVIVENTE DE 1 ESTRELA") : run == null ?
            $"TORRE DE 100 ANDARES • ESCALADOS {save.highestTowerFloor}/100 • SELECIONADO {selectedFloor}" :
            $"TORRE • ANDAR {run.floor}/100 • ETAPA {run.currentDepth}/{TowerRules.LastDepth} • ESCALADOS {Mathf.Max(save.highestTowerFloor, run.floor)}/100";
        missionBriefing.text = tutorial ? TutorialRules.Briefing(save) : run == null ?
            WorldGenerationRules.ProfileLine(save) + "\nConsulte abaixo o dossiê persistente deste andar antes de confirmar a entrada. " +
            "Informações ainda não descobertas continuam ocultas. Ferimentos fatais, hemorragia e esvaimento podem causar morte permanente." +
            "\nDEGRAU " + TowerRules.DifficultyTier(selectedFloor) + " • " + TowerRules.ProgressionGateText(selectedFloor) +
            (replaySelection ? " • mapa idêntico • informações descobertas preservadas" : "") :
            WorldGenerationRules.ProfileLine(save) + "\n" +
            (run.objectiveInitialized ? MissionObjectiveRules.Status(run) + " • " + MissionObjectiveRules.Briefing(run) + "\n" +
                MissionObjectiveRules.ConditionIntel(run) + " • " + MissionObjectiveRules.EnemyIntel(run) + "\n" : "") +
            TowerRules.MapSummary(run);

        var summary = new StringBuilder("FORMAÇÃO " + party.Count + "/5\n\n");
        for (int i = 0; i < party.Count; i++)
        {
            HeroInstance hero = party.MemberAt(i);
            if (hero == null) continue;
            CombatUnit deployed = run == null ? null : run.heroes.Find(unit => unit.id == hero.instanceId);
            int hp = deployed == null ? hero.currentHealth : deployed.hp;
            int maxHp = deployed == null ? hero.maxHealth : deployed.maxHp;
            summary.AppendLine((i == 0 ? "> " : "") + hero.displayName);
            summary.AppendLine($"{WorldGenerationRules.RaceName(hero.race)} • HP {hp}/{maxHp} • IA {HeroIdentityRules.TacticName(hero.tactic)} • DISC {HeroIdentityRules.DisciplineScore(hero)} • LID {HeroIdentityRules.LeadershipScore(hero, i == 0)}");
            if (hero.mentalState != MentalState.Stable) summary.AppendLine(MentalStateRules.StateName(hero.mentalState).ToUpperInvariant() + " • -" + hero.mentalPenaltyPercent + "% atributos");
        }
        if (party.Count == 0) summary.AppendLine("Escolha integrantes na aba EQUIPE.");
        if (requiresTwoTeams)
        {
            PartyPresetState second = save.partyPresets[save.specialMissionSecondaryPartyIndex];
            summary.AppendLine("\nSEGUNDO GRUPO • " + second.name + " " + second.heroIds.Count + "/5");
            foreach (string id in second.heroIds)
            {
                HeroInstance member = ui.inventory.FindByInstanceId(id);
                if (member != null) summary.AppendLine("• " + member.displayName + " • " + HeroIdentityRules.SquadDutyName(member.squadDuty));
            }
            summary.AppendLine("Os grupos surgirão separados e sem a posição um do outro.");
        }
        missionTeam.text = summary.ToString();

        if (run == null)
        {
            // This button can be disabled while a locked Tower run is active.
            // Always restore it when returning to the tutorial/navigation flow.
            secondaryMissionButton.interactable = true;
            AddRouteInformation(tutorial ? (tutorialStage == TutorialStage.FirstTowerFloor ? "PROVA GUIADA • TRÊS INIMIGOS" : "ETAPA ATUAL DO TUTORIAL") : "DOSSIÊ PRÉ-MISSÃO • ANDAR " + selectedFloor, tutorial ?
                (tutorialStage == TutorialStage.FirstTowerFloor ? "Um combate contra três " + WorldGenerationRules.EnemyFamilyName(save.worldEnemyArchetype) + " básicos. O melhor desempenho será o MVP." : TutorialRules.Guidance(save)) :
                TowerRules.PreEntryIntel(save, selectedFloor));
            if (!tutorial) AddTutorialReplayRow();
            if (!tutorial)
            {
                AddDailyMissionRow(save);
                if (DungeonActivityRules.Enabled(save)) AddDungeonActivityRow();
                else
                {
                    AddDailyDungeonRow(save);
                    foreach (int milestone in ExplorationDungeonRules.AvailableMilestones(save)) AddExplorationDungeonRow(save, milestone);
                }
            }
            missionReward.text = tutorial ? (tutorialStage == TutorialStage.FirstTowerFloor ? "RECOMPENSA • 25 gemas, 6 materiais e registro de MVP" :
                tutorialStage == TutorialStage.BurningVillage || tutorialStage == TutorialStage.VillageCombat ? "RECOMPENSA • 500 gemas para Invocação Avançada" : "SIGA A ORIENTAÇÃO DE ISEL") :
                save.highestTowerFloor >= TowerRules.MaxFloor && !replaySelection ? "TORRE CONCLUÍDA • Núcleo do Ápice obtido" : replaySelection ?
                $"REPLAY • recompensa integral preservada • {CampaignRules.GemReward(save)} gemas • {CampaignRules.GoldReward(save)} ouro" :
                $"Bônus do Guardião: {CampaignRules.GemReward(save)} gemas • {CampaignRules.GoldReward(save)} ouro • {CampaignRules.SupplyReward(save)} suprimento(s)";
            missionStatus.text = CampaignEventText.Present(save, null, ui.Expedition.LastMessage);
            startMissionButton.gameObject.SetActive(true);
            startCaption.text = tutorial ? (tutorialStage == TutorialStage.FirstTowerFloor ? "ENTRAR NO ANDAR 1" :
                tutorialStage == TutorialStage.BurningVillage || tutorialStage == TutorialStage.VillageCombat ? "INICIAR PRIMEIRO COMBATE" : "ETAPA FORA DA TORRE") :
                NexusBaseRules.CoreLevel(save) < TowerRules.RequiredCoreLevel(selectedFloor) ?
                    "REQUER CENTRO NÍVEL " + TowerRules.RequiredCoreLevel(selectedFloor) : replaySelection ? "REJOGAR ANDAR " + selectedFloor : "GERAR E ENTRAR NO ANDAR";
            bool specialReady = !requiresTwoTeams || party.Count == 5 && save.partyPresets[save.specialMissionSecondaryPartyIndex].heroIds.Count == 5;
            startMissionButton.interactable = tutorial ? (tutorialStage == TutorialStage.BurningVillage || tutorialStage == TutorialStage.VillageCombat ? TutorialRules.Hero(save) != null :
                tutorialStage == TutorialStage.FirstTowerFloor && party.Count >= 2) : party.Count > 0 &&
                specialReady && NexusBaseRules.CoreLevel(save) >= TowerRules.RequiredCoreLevel(selectedFloor);
            if(!tutorial)
            {
                int required=TowerRules.RequiredCoreLevel(selectedFloor);
                var access=new FeatureAvailability(NexusBaseRules.CoreLevel(save)>=required,GameText.Get("access84.plaza",GameText.Arg("level",required)));
                FeatureAvailabilityUI.Apply(startMissionButton,replaySelection?"REJOGAR ANDAR "+selectedFloor:"GERAR E ENTRAR NO ANDAR",access,startMissionButton.interactable);
            }
            secondaryCaption.text = tutorial ? (tutorialStage == TutorialStage.PartyFormation ? "ABRIR EQUIPE" : tutorialStage == TutorialStage.AdvancedSummon ? "ABRIR INVOCAR" : tutorialStage == TutorialStage.Synthesis ? "ABRIR NEXUS" : "VER SOBREVIVENTE") : "REVER EQUIPE";
        }
        else
        {
            missionReward.text = $"ESPÓLIO ATUAL\n{run.gemsCollected} gemas • {run.goldCollected} ouro • {run.suppliesCollected} suprimentos • {run.materialsCollected} materiais • {run.essenceCollected} essência";
            missionStatus.text = (run.objectiveInitialized ? MissionObjectiveRules.Status(run) + " • " : "") + CampaignEventText.Present(save, run, run.lastEvent);
            secondaryCaption.text = DailyDungeonRules.AllowsVoluntaryExit(run) ? "SAIR DA DUNGEON" : run.phase == MissionPhase.Active ? "EQUIPE TRANCADA NA MISSÃO" : "EXPEDIÇÃO ENCERRADA";
            secondaryMissionButton.interactable = DailyDungeonRules.AllowsVoluntaryExit(run) || run.phase != MissionPhase.Active;
            if (run.awaitingRoomChoice)
            {
                AddChoiceRow(run, 0);
                AddChoiceRow(run, 1);
                startMissionButton.gameObject.SetActive(false);
            }
            else if (run.choosingRoute)
            {
                List<TowerNode> available = TowerRules.AvailableNodes(run);
                foreach (TowerNode node in available) AddNodeRow(node);
                if (available.Count == 0) AddRouteInformation("ROTA INTERROMPIDA", "Nenhuma sala foi liberada. Use F8 e envie o diagnóstico.");
                startMissionButton.gameObject.SetActive(false);
            }
            else
            {
                string heading = run.phase == MissionPhase.Active ? "COMBATE EM ANDAMENTO" :
                    run.phase == MissionPhase.Victory ? "ANDAR CONCLUÍDO" : run.phase == MissionPhase.Defeat ? "EQUIPE ABATIDA" : "EXPEDIÇÃO ENCERRADA";
                AddRouteInformation(heading, (run.objectiveInitialized ? MissionObjectiveRules.Briefing(run) + "\n" : "") + CampaignEventText.Present(save, run, run.lastEvent));
                startMissionButton.gameObject.SetActive(true);
                startCaption.text = run.phase == MissionPhase.Active ? "RETOMAR SALA" : "VER RESULTADO E RETORNAR";
                startMissionButton.interactable = true;
            }
        }
        RefreshTowerChallenges(save, selectedFloor, run);
        RebuildRows(routeRows, routeScroll);
    }

    void CycleTowerFloor(int direction)
    {
        GameSaveData save = GameSaveService.Current;
        if (save.activeMission != null || !save.tutorialCompleted) return;
        int maximum = Mathf.Max(1, Mathf.Min(TowerRules.MaxFloor, save.highestTowerFloor + 1));
        save.selectedTowerFloor = Mathf.Clamp(TowerRules.SelectedFloor(save) + direction, 1, maximum);
        GameSaveService.Save();
        RefreshMission();
    }

    void CycleSpecialMissionTeam()
    {
        GameSaveData save = GameSaveService.Current;
        if (save == null || save.activeMission != null) return;
        int candidate = save.specialMissionSecondaryPartyIndex;
        do candidate = (candidate + 1) % 5; while (candidate == save.activePartyIndex);
        save.specialMissionSecondaryPartyIndex = candidate;
        GameSaveService.Save();
        RefreshMission();
    }

    void AddNodeRow(TowerNode node)
    {
        RectTransform row = Row(routeRows, "TowerNode_" + node.id);
        Label(row, "Name", $"ETAPA {node.depth} • {TowerRules.RoomName(node.roomType)}", 0.025f, 0.52f, 0.69f, 0.95f, 14);
        Label(row, "Detail", TowerRules.RoomDescription(node.roomType), 0.025f, 0.05f, 0.69f, 0.52f, 11);
        Button(row, "Choose", "ESCOLHER", 0.72f, 0.18f, 0.975f, 0.82f, () =>
        { ui.Expedition.ChooseRoom(node.id); RefreshMission(); });
    }

    void AddChoiceRow(MissionRun run, int option)
    {
        RectTransform row = Row(routeRows, "RoomChoice_" + option);
        Label(row, "Choice", TowerRules.ChoiceLabel(run.currentRoomType, option), 0.025f, 0.12f, 0.69f, 0.88f, 13);
        Button(row, "Resolve", "DECIDIR", 0.72f, 0.18f, 0.975f, 0.82f, () =>
        { ui.Expedition.ResolveRoomChoice(option); RefreshMission(); });
    }

    void AddRouteInformation(string heading, string detail)
    {
        RectTransform row = Row(routeRows, "RouteInformation");
        Label(row, "Name", heading, 0.025f, 0.54f, 0.975f, 0.94f, 14);
        Label(row, "Detail", detail, 0.025f, 0.06f, 0.975f, 0.54f, 11);
    }

    void AddTutorialReplayRow()
    {
        RectTransform row = Row(routeRows, "TutorialReplay");
        Label(row, "Name", GameText.Get(PrologueFlowRules.StatusKey(GameSaveService.Current)), 0.025f, 0.52f, 0.67f, 0.95f, 14);
        Label(row, "Detail", GameText.Get("prologue77.archive.detail"), 0.025f, 0.05f, 0.67f, 0.52f, 11);
        Button replay = Button(row, "Replay", GameText.Get("prologue77.replay.action"), 0.72f, 0.18f, 0.975f, 0.82f, () => ui.GetComponent<FtueController>().ConfirmPrologueReplay());
        replay.interactable = !FtueRules.Active(GameSaveService.Current);
    }

    void AddDailyMissionRow(GameSaveData save)
    {
        RectTransform row = Row(routeRows, "DailyMission");
        bool available = !DailyMissionRules.CompletedToday(save);
        Label(row, "Name", "MISSÃO DIÁRIA • CONTRATO ÚNICO", 0.025f, 0.52f, 0.67f, 0.95f, 14);
        Label(row, "Detail", available ? "Combate curto com objetivo do dia. Recompensa: gemas, ouro e materiais." :
            "Contrato de hoje concluído. A dungeon diária de coleta continua disponível.",
            0.025f, 0.05f, 0.67f, 0.52f, 11);
        Button dailyMission = Button(row, "StartDailyMission", available ? "ACEITAR" : "CONCLUÍDA", 0.72f, 0.18f, 0.975f, 0.82f,
            () => { ui.Expedition.StartDailyMission(); RefreshMission(); });
        FeatureAvailabilityUI.Apply(dailyMission,available?"ACEITAR":"CONCLUÍDA",FeatureAvailabilityRules.For(save,GatedFeature.Daily),available);
    }

    void AddDailyDungeonRow(GameSaveData save)
    {
        RectTransform row = Row(routeRows, "DailyDungeon");
        bool firstClear = save.dailyDungeonCompletedDay < save.campaignDay;
        DailyDungeonType type = DailyDungeonRules.TypeForDay(save);
        DailyDungeonDifficulty difficulty = DailyDungeonRules.DifficultyForDay(save);
        RankedMaterialKind material = DailyDungeonRules.MaterialForDay(save);
        Label(row, "Name", DailyDungeonRules.DungeonName(type, difficulty) + " • REPETÍVEL", 0.025f, 0.52f, 0.67f, 0.95f, 14);
        Label(row, "Detail", RankedMaterialRules.MaterialLabel(material) + " muda com o dia. " +
            (firstClear ? "Primeira conclusão: 4 gemas. Repetições: 1 gema." : "Bônus diário recebido; cada nova conclusão ainda dá 1 gema e materiais."),
            0.025f, 0.05f, 0.67f, 0.52f, 11);
        Button daily = Button(row, "StartDailyDungeon", firstClear ? "ENTRAR" : "REPETIR", 0.72f, 0.18f, 0.975f, 0.82f,
            () => { ui.Expedition.StartDailyDungeon(); RefreshMission(); });
        FeatureAvailabilityUI.Apply(daily,firstClear?"ENTRAR":"REPETIR",FeatureAvailabilityRules.For(save,GatedFeature.Daily));
    }

    void AddExplorationDungeonRow(GameSaveData save, int milestone)
    {
        RectTransform row = Row(routeRows, "ExplorationDungeon_" + milestone);
        RankedMaterialKind rare = ExplorationDungeonRules.RareMaterialFor(save, milestone);
        RankedMaterialKind stone = ExplorationDungeonRules.AdvancementStoneFor(milestone);
        Label(row, "Name", "EXPLORAÇÃO ÚNICA • MARCO " + milestone, 0.025f, 0.52f, 0.67f, 0.95f, 14);
        Label(row, "Detail", "Guardiões ativos • " + RankedMaterialRules.MaterialLabel(rare) + " • " +
            RankedMaterialRules.MaterialLabel(stone) + " • " + ExplorationDungeonRules.GemReward(milestone) + " gemas.",
            0.025f, 0.05f, 0.67f, 0.52f, 11);
        Button(row, "StartExploration", "EXPLORAR", 0.72f, 0.18f, 0.975f, 0.82f,
            () => { ui.Expedition.StartExplorationDungeon(milestone); RefreshMission(); });
    }
}
