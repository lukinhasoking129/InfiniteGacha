using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class PartyPresetState
{
    public string name;
    public List<string> heroIds = new List<string>();
    public bool outOfControl;
    public string outOfControlReason;
    public List<string> outOfControlHeroIds = new List<string>();
}

[Serializable]
public sealed class GameSaveData
{
    public const int LatestVersion = 46;
    public int navigationRulesVersion;
    public ReturnState returnLoop;
    // Additive presentation receipts. Never part of mission/replay simulation.
    public List<MissionReturnSummary> missionReturnSummaries;
    public int saveVersion = LatestVersion;
    public int mortalityRulesVersion;
    public int featRulesVersion;
    public List<FeatProgress> accountFeats = new List<FeatProgress>();
    // Additive base schema. Old replay fixtures stay on rules version zero.
    public SettlementState settlement;
    public int progressionRulesVersion;
    public ProgressionAccountState progression;
    public DungeonAccountState dungeons;
    public List<HeroMemorialRecord> heroMemorials = new List<HeroMemorialRecord>();
    public GameAudioPreferences audioPreferences;
    public CombatPresentationPreferences combatPresentation;
    public bool ftueCreated; // Explicit opt-in: JsonUtility instantiates missing nested objects.
    public FtueState ftue; // Additive v41 field; pre-P14 accounts never start the new flow.
    public int worldIdentityVersion;
    public WorldIdentity worldIdentity;
    public StoryProgress story;
    // Presentation preferences are additive: old v41 saves retain every campaign field.
    public string uiLanguage = "pt-BR";
    public HeroRosterPreferences heroRosterPreferences; // Additive presentation schema; save envelope remains 46.
    public ItemInventoryPreferences itemInventoryPreferences; // Independent per-tab presentation state; envelope unchanged.
    public SummonPresentationPreferences summonPresentation; // UI only; additive envelope 46.
    public SynthesisPresentationPreferences synthesisPresentation; // UI only, no participant IDs.
    public NexusHudPreferences nexusHudPreferences; // Additive presentation only; envelope remains 46.
    public CombatShopPreferences combatShopPreferences; // Presentation only, no pending/accepted purchases.
    public TeamPresentationPreferences teamPresentation; // Additive UI preferences; no team IDs, equipment or commands.
    public TowerPresentationPreferences towerPresentation; // View only; envelope 46, no pending mission/confirmation.
    public SynthesisReceipt pendingSynthesisReceipt; // One unacknowledged result, not a history.
    public int accessibilityFontPercent = 100;
    public int accessibilityPalette;
    public bool accessibilityInitialized;
    public bool accessibilityReduceMotion;
    public bool accessibilitySubtitles = true;
    public int accessibilityTouchButtonPercent = 100;
    public KeyCode keyForward = KeyCode.W, keyBack = KeyCode.S, keyLeft = KeyCode.A, keyRight = KeyCode.D;
    public KeyCode keyAttack = KeyCode.Space, keySkill = KeyCode.E, keyPause = KeyCode.Escape;
    public int gems;
    public int gold = BalanceCatalog.Economy.startingGold;
    public int pullsSinceLastLegendary;
    public int advancedPullsSinceLegendary;
    public int totalPulls;
    public List<SummonHistoryEntry> summonHistory = new List<SummonHistoryEntry>();
    public List<CollectionEntry> collectionJournal = new List<CollectionEntry>();
    public int randomState;
    public List<HeroInstance> heroes = new List<HeroInstance>();
    public List<EquipmentInstance> equipmentInventory = new List<EquipmentInstance>();
    public List<RankedMaterialInstance> rankedMaterials = new List<RankedMaterialInstance>();
    public List<PotionInstance> potions = new List<PotionInstance>();
    public List<CargoItemInstance> cargoItems = new List<CargoItemInstance>();
    public int cargoCraftingSequence;
    public int potionCraftingSequence;
    public int magicResearchSequence;
    public int heroReactionResearchLevel;
    public int heroReactionResearchPoints;
    public int facilityPerformanceResearchLevel;
    public int facilityPerformanceResearchPoints;
    public int dungeonDepthResearchLevel;
    public int dungeonDepthResearchPoints;
    public int researchEfficiencyProgress;
    public int selectedResearchTrack;
    public int tacticsResearchLevel;
    public List<string> recentEquipmentIds = new List<string>();
    public List<string> recentDeathIds = new List<string>();
    public int equipmentRandomState;
    public int totalEquipmentPulls;
    public int equipmentPullsSinceEpic;
    public int craftingSequence;
    public int lastCraftingMinigame = -1;
    public bool testMode;
    public bool testModeBackupCaptured;
    public int testBackupGems, testBackupGold, testBackupSupplies, testBackupMaterials, testBackupEssence, testBackupSeals, testBackupCores;
    public List<RankedMaterialInstance> testBackupRankedMaterials = new List<RankedMaterialInstance>();
    // Ordered instance IDs: index zero is the leader. Never store hero copies here.
    public List<string> partyHeroIds = new List<string>();
    public int activePartyIndex;
    public int specialMissionSecondaryPartyIndex = 1;
    public List<PartyPresetState> partyPresets = new List<PartyPresetState>();
    public int trainingSupplies = 8;
    public int nexusMaterials = 12;
    public int heroEssence = 2;
    public int transcendenceSeals;
    public int apexCores;
    public int forgeLevel = 1;
    public int infirmaryLevel = 1;
    public int trainingHallLevel = 1;
    public int dormitoryLevel = 1;
    public int nexusLayoutVersion;
    public int nexusBuildSequence;
    public int nexusGroundStyle;
    public int nexusWallStyle;
    public float nexusCameraX;
    public float nexusCameraZ;
    public float nexusCameraZoom = 16.5f;
    public int nexusCameraQuarterTurns;
    public float nexusCameraYaw;
    public string nexusTrainingHeroId;
    public List<string> nexusTrainingHeroIds = new List<string>();
    public long nexusTrainingUpdatedUtcTicks;
    public float nexusTrainingProgressMinutes;
    public TrainingFocus nexusTrainingFocus;
    public int nexusTrainingSessionsCompleted;
    public List<string> recentSummonHeroIds = new List<string>();
    public int relationshipSequence;
    public int duelSequence;
    public int giftSequence;
    public int lastHousingEvaluationDay;
    public List<NexusBuildingState> nexusBuildings = new List<NexusBuildingState>();
    public int lastNexusEventDay;
    public string nexusEventText = "O Nexus aguarda o retorno da equipe.";
    public int campaignDay = 1;
    public int missionsStarted;
    public bool introductionCleared;
    public int worldProfileVersion;
    public int worldSeed;
    public string worldName;
    public WorldDifficulty worldDifficulty;
    public WorldMagicLaw worldMagicLaw;
    public WorldSociety worldSociety;
    public WorldEnemyArchetype worldEnemyArchetype;
    public string worldThreat;
    public int worldHumanPercent;
    public string tutorialHeroId;
    public string tutorialAdvancedHeroId;
    public int tutorialFlowVersion;
    public int tutorialStage;
    public bool tutorialCompleted;
    public CombatCameraMode combatCameraMode;
    public CombatControlMode combatControlMode;
    public int isometricCameraQuarterTurns;
    public int highestTowerFloor;
    public int selectedTowerFloor;
    public List<TowerFloorRecord> towerFloorRecords = new List<TowerFloorRecord>();
    public List<MissionReplayRecord> missionReplays = new List<MissionReplayRecord>();
    public MissionReplayRecord activeMissionReplay;
    public int missionReplaySequence;
    public TowerChallengeSave towerChallenges;
    public int specialMissionThirdPartyIndex = 2;
    public int towerRunsCompleted;
    public int dailyMissionCompletedDay;
    public int dailyMissionAttempts;
    public int dailyDungeonCompletedDay;
    public int dailyDungeonAttempts;
    public List<int> completedExplorationDungeons = new List<int>();
    public string waitingRoomName;
    public bool lastGroupEliminated;
    public int lastEliminationFloor;
    public int lastFloorsClimbed;
    public bool missionInProgress;
    public MissionRun activeMission;

    public void Upgrade()
    {
        // Inline JsonUtility classes may materialize a null presentation receipt.
        if (pendingSynthesisReceipt != null && string.IsNullOrEmpty(pendingSynthesisReceipt.receiverId)) pendingSynthesisReceipt = null;
        int loadedVersion = saveVersion;
        ReturnRules.Normalize(this);
        DungeonActivityRules.Normalize(this);
        if (audioPreferences != null) audioPreferences.Sanitize();
        if (string.IsNullOrWhiteSpace(uiLanguage)) uiLanguage = "pt-BR";
        if (!accessibilityInitialized) { accessibilitySubtitles = true; accessibilityInitialized = true; }
        accessibilityFontPercent = accessibilityFontPercent == 0 ? 100 : Math.Max(80, Math.Min(150, accessibilityFontPercent));
        accessibilityPalette = Math.Max(0, Math.Min(3, accessibilityPalette));
        accessibilityTouchButtonPercent = accessibilityTouchButtonPercent == 0 ? 100 :
            Math.Max(80, Math.Min(150, accessibilityTouchButtonPercent));
        if (keyForward == KeyCode.None) keyForward = KeyCode.W;
        if (keyBack == KeyCode.None) keyBack = KeyCode.S;
        if (keyLeft == KeyCode.None) keyLeft = KeyCode.A;
        if (keyRight == KeyCode.None) keyRight = KeyCode.D;
        if (keyAttack == KeyCode.None) keyAttack = KeyCode.Space;
        if (keySkill == KeyCode.None) keySkill = KeyCode.E;
        if (keyPause == KeyCode.None) keyPause = KeyCode.Escape;
        if (saveVersion < 2)
        {
            gems = 1000;
            saveVersion = 2;
        }
        if (heroes == null) heroes = new List<HeroInstance>();
        if (equipmentInventory == null) equipmentInventory = new List<EquipmentInstance>();
        if (rankedMaterials == null) rankedMaterials = new List<RankedMaterialInstance>();
        if (potions == null) potions = new List<PotionInstance>();
        potions.RemoveAll(item => item == null || item.quantity <= 0);
        if (cargoItems == null) cargoItems = new List<CargoItemInstance>();
        heroReactionResearchLevel = Math.Max(0, Math.Min(NexusResearchRules.MaxLevel, heroReactionResearchLevel));
        facilityPerformanceResearchLevel = Math.Max(0, Math.Min(NexusResearchRules.MaxLevel, facilityPerformanceResearchLevel));
        dungeonDepthResearchLevel = Math.Max(0, Math.Min(NexusResearchRules.MaxLevel, dungeonDepthResearchLevel));
        heroReactionResearchPoints = Math.Max(0, heroReactionResearchPoints);
        facilityPerformanceResearchPoints = Math.Max(0, facilityPerformanceResearchPoints);
        dungeonDepthResearchPoints = Math.Max(0, dungeonDepthResearchPoints);
        researchEfficiencyProgress = Math.Max(0, Math.Min(99, researchEfficiencyProgress));
        selectedResearchTrack = Math.Max(0, Math.Min(2, selectedResearchTrack));
        if (testBackupRankedMaterials == null) testBackupRankedMaterials = new List<RankedMaterialInstance>();
        if (recentEquipmentIds == null) recentEquipmentIds = new List<string>();
        if (recentDeathIds == null) recentDeathIds = new List<string>();
        if (recentSummonHeroIds == null) recentSummonHeroIds = new List<string>();
        if (nexusTrainingHeroIds == null) nexusTrainingHeroIds = new List<string>();
        if (nexusTrainingHeroIds.Count == 0 && !string.IsNullOrWhiteSpace(nexusTrainingHeroId))
            nexusTrainingHeroIds.Add(nexusTrainingHeroId);
        if (partyHeroIds == null) partyHeroIds = new List<string>();
        if (partyPresets == null) partyPresets = new List<PartyPresetState>();
        if (loadedVersion < 26 && partyPresets.Count == 0)
            partyPresets.Add(new PartyPresetState { name = "Equipe 1", heroIds = new List<string>(partyHeroIds) });
        while (partyPresets.Count < 5)
            partyPresets.Add(new PartyPresetState { name = "Equipe " + (partyPresets.Count + 1), heroIds = new List<string>() });
        if (partyPresets.Count > 5) partyPresets.RemoveRange(5, partyPresets.Count - 5);
        activePartyIndex = Math.Max(0, Math.Min(4, activePartyIndex));
        specialMissionSecondaryPartyIndex = Math.Max(0, Math.Min(4, specialMissionSecondaryPartyIndex));
        if (specialMissionSecondaryPartyIndex == activePartyIndex)
            specialMissionSecondaryPartyIndex = (activePartyIndex + 1) % 5;
        for (int i = 0; i < partyPresets.Count; i++)
        {
            if (partyPresets[i] == null) partyPresets[i] = new PartyPresetState();
            if (string.IsNullOrWhiteSpace(partyPresets[i].name)) partyPresets[i].name = "Equipe " + (i + 1);
            if (partyPresets[i].heroIds == null) partyPresets[i].heroIds = new List<string>();
            if (partyPresets[i].outOfControlHeroIds == null) partyPresets[i].outOfControlHeroIds = new List<string>();
        }
        var assignedToTeam = new HashSet<string>(StringComparer.Ordinal);
        for (int team = 0; team < partyPresets.Count; team++)
            for (int member = partyPresets[team].heroIds.Count - 1; member >= 0; member--)
            {
                string id = partyPresets[team].heroIds[member];
                if (!string.IsNullOrWhiteSpace(id) && assignedToTeam.Add(id)) continue;
                partyPresets[team].heroIds.RemoveAt(member);
            }
        partyHeroIds = partyPresets[activePartyIndex].heroIds;
        if (towerFloorRecords == null) towerFloorRecords = new List<TowerFloorRecord>();
        MissionReplayRules.UpgradeSave(this);
        if (completedExplorationDungeons == null) completedExplorationDungeons = new List<int>();
        completedExplorationDungeons.RemoveAll(floor => floor < 10 || floor > TowerRules.MaxFloor || floor % 10 != 0);
        if (loadedVersion < 36)
        {
            // Until v0.37 the gathering dungeon was serialized under the
            // misleading isDailyMission flag. Move those counters and active
            // runs to their true meaning without discarding progress.
            dailyDungeonCompletedDay = Math.Max(dailyDungeonCompletedDay, dailyMissionCompletedDay);
            dailyDungeonAttempts = Math.Max(dailyDungeonAttempts, dailyMissionAttempts);
            dailyMissionCompletedDay = 0;
            dailyMissionAttempts = 0;
            if (activeMission != null && activeMission.isDailyMission &&
                activeMission.dailyResources != null && activeMission.dailyResources.Count > 0)
            {
                activeMission.isDailyDungeon = true;
                activeMission.isDailyMission = false;
            }
        }
        NexusBaseRules.EnsureLayout(this);
        SettlementRules.Normalize(this);
        nexusCameraX = Math.Max(-14f, Math.Min(SettlementRules.Enabled(this) ? 55f : 14f, nexusCameraX));
        nexusCameraZ = Math.Max(-14f, Math.Min(SettlementRules.Enabled(this) ? 55f : 14f, nexusCameraZ));
        nexusCameraZoom = Math.Max(8.5f, Math.Min(21f, nexusCameraZoom <= 0 ? 16.5f : nexusCameraZoom));
        nexusCameraQuarterTurns = ((nexusCameraQuarterTurns % 4) + 4) % 4;
        if (loadedVersion < 17) nexusCameraYaw = nexusCameraQuarterTurns * 90f;
        nexusCameraYaw = (nexusCameraYaw % 360f + 360f) % 360f;
        nexusTrainingProgressMinutes = Math.Max(0f, Math.Min(NexusTrainingRules.SessionMinutes, nexusTrainingProgressMinutes));
        nexusTrainingSessionsCompleted = Math.Max(0, nexusTrainingSessionsCompleted);
        lastHousingEvaluationDay = Math.Max(0, Math.Min(campaignDay, lastHousingEvaluationDay));
        HeroIdentityRules.UpgradeRoster(heroes);
        RankedMaterialRules.UpgradeInventory(this);
        WorldGenerationRules.UpgradeSave(this);
        WorldIdentityRules.Upgrade(this);
        WorldStoryRules.Upgrade(this);
        NexusNamingRules.EnsureName(this);
        if (loadedVersion < 11)
        {
            // Existing campaigns enter directly at their current progression.
            // The narrative tutorial belongs to genuinely new accounts only.
            tutorialCompleted = heroes.Count > 0 || totalPulls > 0 || missionsStarted > 0 || introductionCleared;
            tutorialStage = tutorialCompleted ? 2 : tutorialStage;
            if (!tutorialCompleted && heroes.Count == 0) TutorialRules.InitializeNewSave(this);
        }
        if (loadedVersion < 12)
        {
            // v0.15 considered the prologue complete immediately after the
            // burning village. Existing campaigns must not be forced through
            // the newly expanded onboarding sequence.
            if (tutorialCompleted) tutorialStage = (int)TutorialStage.Completed;
            tutorialFlowVersion = TutorialRules.CurrentVersion;
            // Preserve the percentage toward the next level while moving from
            // the old 60×level curve to the new 10×level curve.
            foreach (HeroInstance hero in heroes)
                if (hero != null) hero.experience = Math.Max(0, hero.experience / 6);
        }
        if (saveVersion < 4)
        {
            trainingSupplies = 8;
            campaignDay = 1;
        }
        if (saveVersion < 6)
        {
            // One-time starter stock for the systems introduced in v0.10.
            nexusMaterials = 12;
            heroEssence = 2;
            forgeLevel = infirmaryLevel = trainingHallLevel = dormitoryLevel = 1;
        }
        if (saveVersion < 7)
        {
            // One-time starter balance for the equipment altar. Existing gems,
            // heroes and hero-gacha RNG are not touched.
            gold = 2000;
        }
        if (equipmentRandomState == 0 && randomState != 0)
            equipmentRandomState = unchecked(randomState ^ 0x5EED71A3);
        EquipmentGachaRules.MigrateLegacyEquipment(this);
        EquipmentGachaRules.UpgradeInventory(this);
        EquipmentGachaRules.RefreshAllBonuses(this);
        CargoItemRules.UpgradeSave(this);
        forgeLevel = Math.Max(1, Math.Min(NexusRules.MaxFacilityLevel, forgeLevel));
        infirmaryLevel = Math.Max(1, Math.Min(NexusRules.MaxFacilityLevel, infirmaryLevel));
        trainingHallLevel = Math.Max(1, Math.Min(NexusRules.MaxFacilityLevel, trainingHallLevel));
        dormitoryLevel = Math.Max(1, Math.Min(NexusRules.MaxFacilityLevel, dormitoryLevel));
        if (nexusEventText == null) nexusEventText = "O Nexus aguarda o retorno da equipe.";
        lastEliminationFloor = Math.Max(0, lastEliminationFloor);
        lastFloorsClimbed = Math.Max(0, lastFloorsClimbed);
        // Unity's inline class serialization can materialize an empty object for
        // a null reference. Use an explicit presence flag for this optional state.
        if (!missionInProgress || activeMission == null || activeMission.settled ||
            activeMission.heroes == null || activeMission.heroes.Count == 0)
        {
            activeMission = null;
            missionInProgress = false;
        }
        else
        {
            if (activeMission.encounter != null && activeMission.encounter.version <= 0) activeMission.encounter = null;
            if (activeMission.isTutorial || activeMission.isTutorialFirstFloor)
            {
                if (activeMission.heroes == null) activeMission.heroes = new List<CombatUnit>();
                if (activeMission.enemies == null) activeMission.enemies = new List<CombatUnit>();
                if (activeMission.nodes == null) activeMission.nodes = new List<TowerNode>();
                if (activeMission.journeyLog == null) activeMission.journeyLog = new List<string>();
                if (activeMission.isTutorial) activeMission.battlefield = BattlefieldType.BurningVillage;
                MissionObjectiveRules.UpgradeLegacy(activeMission);
            }
            else if (DailyDungeonRules.IsGathering(activeMission)) DailyDungeonRules.UpgradeActive(activeMission);
            else TowerRules.UpgradeLegacyRun(activeMission);
            PrologueFlowRules.NormalizeSnapshot(activeMission);
            // Active v0.8 runs did not serialize the new avatar identity. Rebind
            // it from the persistent roster without changing combat stats.
            foreach (CombatUnit unit in activeMission.heroes)
            {
                if (unit == null) continue;
                HeroInstance hero = heroes.Find(item => item != null && item.instanceId == unit.id);
                if (hero == null) continue;
                if(!hero.isAlive)
                { unit.dead=true;unit.hp=0;unit.nearDeath=unit.bleeding=false;continue; }
                // Preserve complete snapshots, but never revive a dead roster
                // member or manufacture a rescue timer for inconsistent zero HP.
                if (activeMission.encounter != null && activeMission.encounter.version > 0 || MortalityRules.Enabled(activeMission))
                {
                    if (unit.hp <= 0 && !unit.dead && !unit.nearDeath)
                        MortalityRules.MarkDead(activeMission, unit, HeroDeathCause.FatalWound);
                    continue;
                }
                HeroIdentityRules.UpgradeHero(hero);
                unit.visualSeed = hero.visualSeed;
                unit.gender = hero.gender;
                unit.race = hero.race;
                unit.starGrade = hero.starGrade;
                unit.weapon = hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon;
                unit.offHandWeapon = hero.offHandWeapon;
                unit.usingRustyWeapon = hero.weapon == HeroWeapon.None;
                HeroSkillInstance activeSkill = HeroSkillRules.UsableActiveSkill(hero);
                unit.hasAbility = activeSkill != null;
                unit.abilityName = activeSkill == null ? null : activeSkill.displayName;
                unit.abilityDescription = activeSkill == null ? null : activeSkill.description;
                unit.abilityResource = activeSkill == null ? SkillResourceType.Passive : activeSkill.resourceType;
                unit.abilityManaCost = activeSkill == null ? 0 : Math.Max(0, activeSkill.manaCost);
                unit.abilityCooldownSeconds = activeSkill == null ? 8f : Math.Max(2f, activeSkill.cooldownSeconds);
                unit.armor = hero.armor;
                unit.awakeningLevel = hero.awakeningLevel;
                if(!MortalityRules.Enabled(activeMission))
                { unit.mentalState = hero.mentalState; unit.mentalPenaltyPercent = hero.mentalPenaltyPercent; }
                unit.tactic = hero.tactic;
                unit.temperament = hero.temperament;
                unit.courage = hero.courage;
                unit.teamwork = hero.teamwork;
                unit.morale = hero.morale;
                unit.fatigue = hero.fatigue;
                unit.compatibility = Math.Min(100, hero.teamwork + 20);
                unit.missionExperience = hero.missionsCompleted;
                unit.discipline = HeroIdentityRules.DisciplineScore(hero);
                unit.leadership = HeroIdentityRules.LeadershipScore(hero,
                    partyHeroIds != null && partyHeroIds.Count > 0 && partyHeroIds[0] == hero.instanceId);
                unit.masterApproval = hero.masterApproval;
                unit.summoningAcceptance = hero.summoningAcceptance;
                unit.squadDuty = hero.squadDuty;
                EquipmentInstance main = EquipmentGachaRules.Find(this, hero.equippedMainHandId);
                EquipmentInstance stored = EquipmentGachaRules.Find(this, hero.storedSecondaryWeaponId);
                EquipmentInstance armorEquipment = EquipmentGachaRules.Find(this, hero.equippedArmorId);
                if (main != null) EquipmentGachaRules.EnsureCondition(main);
                unit.specialEffectId = main == null ? null : main.specialEffectId;
                unit.specialEffectName = main == null ? null : main.specialEffectName;
                unit.specialEffectPower = main == null ? 0 : main.specialEffectPower;
                unit.armorSpecialEffectId = armorEquipment == null ? null : armorEquipment.specialEffectId;
                unit.armorSpecialEffectPower = armorEquipment == null ? 0 : armorEquipment.specialEffectPower;
                if (unit.weaponMaxDurability <= 0)
                {
                    unit.mainEquipmentId = main == null ? null : main.instanceId;
                    unit.equipmentRank = main == null ? EquipmentRank.F : main.rank;
                    unit.weaponMaxDurability = main == null ? 45 : main.maxDurability;
                    unit.weaponDurability = main == null ? 45 : main.durability;
                    unit.weaponSharpness = main == null ? 28 : main.sharpness;
                    unit.weaponRust = main == null ? 72 : main.rust;
                }
                unit.storedSecondaryEquipmentId = stored == null ? null : stored.instanceId;
                unit.storedSecondaryWeapon = stored == null ? HeroWeapon.None : stored.weapon;
                unit.storedSecondaryRank = stored == null ? EquipmentRank.F : stored.rank;
                unit.storedSecondaryDurability = stored == null ? 0 : stored.durability;
                unit.storedSecondaryMaxDurability = stored == null ? 0 : stored.maxDurability;
                unit.storedSecondarySharpness = stored == null ? 0 : stored.sharpness;
                unit.storedSecondaryRust = stored == null ? 0 : stored.rust;
                if (unit.carriedConsumables == null || unit.carriedConsumables.Count == 0)
                    unit.carriedConsumables = CargoItemRules.BuildMissionLoadout(this, hero);
                CargoItemRules.SyncActiveConsumable(unit);
                if (unit.maxSanity <= 0) unit.maxSanity = 100f;
                if (unit.sanity <= 0 && !unit.dead && !MortalityRules.Enabled(activeMission)) unit.sanity = Math.Max(18f, 100f - hero.trauma - hero.stress * 0.45f);
                unit.hasComposure = HeroSkillRules.HasAbility(hero, "Compostura");
                unit.hasPainResistance = HeroSkillRules.HasAbility(hero, "Resistência à Dor");
                if(MortalityRules.Enabled(activeMission))
                { unit.hasComposure |= unit.composureLevel>0;unit.hasPainResistance |= unit.painResistanceLevel>0; }
                unit.hasBerserk = HeroSkillRules.HasAbility(hero, "Berserk") || HeroSkillRules.HasAbility(hero, "Fúria de Sobrevivência");
                HeroSkillInstance berserk = hero.abilities == null ? null : hero.abilities.Find(skill => skill != null &&
                    (string.Equals(skill.displayName, "Berserk", StringComparison.CurrentCultureIgnoreCase) ||
                     string.Equals(skill.displayName, "Fúria de Sobrevivência", StringComparison.CurrentCultureIgnoreCase)));
                unit.berserkDurationSeconds = berserk == null || berserk.durationSeconds <= 0 ? 10f : berserk.durationSeconds;
                unit.berserkCrashSeconds = berserk == null || berserk.afterEffectDurationSeconds <= 0 ? 6f : berserk.afterEffectDurationSeconds;
                unit.berserkCrashPenaltyPercent = berserk == null || berserk.afterEffectPenaltyPercent <= 0 ? 24 : berserk.afterEffectPenaltyPercent;
                unit.hasColdBlood = HeroSkillRules.HasAbility(hero, "Sangue Frio");
                unit.hasMentalAnchor = HeroSkillRules.HasAbility(hero, "Âncora Mental");
                unit.hasPainFocus = HeroSkillRules.HasAbility(hero, "Foco Doloroso");
                unit.hasSurvivalInstinct = HeroSkillRules.HasAbility(hero, "Instinto de Sobrevivência");
                unit.hasDetermination = HeroSkillRules.HasAbility(hero, "Determinação Implacável");
                unit.trainedRider = HeroSkillRules.HasLearnedAbility(hero, "Hipismo Iniciante") ||
                    hero.aptitudes != null && hero.aptitudes.Exists(value => value != null &&
                        value.type == HeroAptitudeType.AnimalHandling && value.level >= 2);
                if (unit.mounted && string.IsNullOrWhiteSpace(unit.mountType)) unit.mountType = hero.ownedMountType;
                if (unit.maxMana <= 0) unit.maxMana = Math.Max(20, 22 + unit.focus * 3 + hero.starGrade * 5);
                if (unit.mana <= 0 && !MortalityRules.Enabled(activeMission)) unit.mana = unit.maxMana;
                if (unit.maxEnergy <= 0) unit.maxEnergy = 100f;
                if (unit.energy <= 0 && !unit.nearDeath && !unit.dead && !MortalityRules.Enabled(activeMission)) unit.energy = Math.Max(25f, 100f - hero.fatigue * 0.65f);
                if (unit.hp <= 0 && !unit.dead && !unit.nearDeath)
                {
                    // A reload cannot manufacture a rescue window, including legacy campaigns.
                    MortalityRules.MarkDead(activeMission,unit,HeroDeathCause.FatalWound);continue;
                }
                if(MortalityRules.Enabled(activeMission))MortalityRules.EnforceInjury(activeMission,unit);
            }
        }
        highestTowerFloor = Math.Max(0, Math.Min(TowerRules.MaxFloor, highestTowerFloor));
        selectedTowerFloor = TowerRules.SelectedFloor(this);
        towerFloorRecords.RemoveAll(record => record == null || record.floor < 1 || record.floor > TowerRules.MaxFloor);
        foreach (TowerFloorRecord record in towerFloorRecords)
        {
            if (record.seed == 0) record.seed = TowerRules.StableFloorSeed(this, record.floor);
            TowerRules.EnsureDefinition(this, record);
        }
        if (testMode) TestModeRules.EnsureInfinite(this);
        SummonJournalRules.Upgrade(this);
        FtueRules.Upgrade(this);
        // v2 -> v3 adds an empty party, keeping gems, roster, pity and RNG intact.
        MemorialRules.UpgradeSave(this);
        TowerChallengeRules.Upgrade(this);
        HeroProgressionRules.Normalize(this);
        FeatRules.UpgradeSave(this, loadedVersion);
        navigationRulesVersion = Math.Max(0, navigationRulesVersion);
        if (saveVersion < LatestVersion) saveVersion = LatestVersion;
    }
}
