using System;
using System.Collections.Generic;

public enum MissionPhase { Active, Victory, Defeat, Retreated }
// Keep the first three values stable for active saves from v0.20.
public enum SquadOrder
{
    Advance,
    Focus,
    Protect,
    Retreat,
    DefendPosition,
    SplitTeams,
    UseSkills,
    PrioritizeSurvival
}
public enum SquadFormation { Line, Wedge, Defensive, Split }
public enum DailyDungeonType { Mines, Forests, Highlands, Random, Mixed }
public enum DailyDungeonDifficulty { Easy, Normal, Hard, Extreme, Infernal }
public enum MissionWeather { Clear, Sunny, Rain, Storm, Fog }
public enum MissionTimeOfDay { Day, Night, Dawn, Dusk }
public enum MissionMapScale { Interior, Compact, Standard, District, City }
public enum EnemyVariant { Standard, Ogre, MotherSpider, Shaman, PackAlpha, GraveKnight, SiegeAutomaton }
public enum VitalPoint { None, Head, Torso, LeftArm, RightArm, LeftLeg, RightLeg }

[Serializable]
public sealed class TacticalObstacleState
{
    public int kind;
    public float x, z, width, depth, height;
    public float rotation;
}

[Serializable]
public sealed class DailyResourceState
{
    public float x, z;
    public bool collected;
}

[Serializable]
public sealed class MountOpportunityState
{
    public string id;
    public string mountType;
    public string source;
    public float x, z;
    public bool claimed;
    public string claimedByHeroId;
}

[Serializable]
public sealed class CombatUnit
{
    public string id, name;
    public bool enemy;
    public HeroRole role;
    public HeroWeapon weapon;
    public HeroWeapon offHandWeapon;
    public bool usingRustyWeapon;
    public string mainEquipmentId;
    public string storedSecondaryEquipmentId;
    public HeroWeapon storedSecondaryWeapon;
    public EquipmentRank storedSecondaryRank;
    public int storedSecondaryDurability, storedSecondaryMaxDurability, storedSecondarySharpness, storedSecondaryRust;
    public string brokenPrimaryEquipmentId;
    public bool secondaryWeaponDrawn;
    public int weaponDurability, weaponMaxDurability, weaponSharpness, weaponRust;
    public bool weaponBroken, fightingUnarmed;
    public string specialEffectId, specialEffectName;
    public int specialEffectPower;
    public string armorSpecialEffectId;
    public int armorSpecialEffectPower;
    public float specialEffectPulse;
    public bool hasAbility;
    public string abilityName, abilityDescription;
    public SkillResourceType abilityResource;
    public int abilityManaCost;
    public float abilityCooldownSeconds;
    public HeroArmor armor;
    public HeroGender gender;
    public HeroRace race;
    public WorldEnemyArchetype enemyArchetype;
    public int starGrade, visualSeed, awakeningLevel;
    public MentalState mentalState;
    public int mentalPenaltyPercent;
    public int hp, maxHp, attack, defense, focus, kills;
    public float mana, maxMana;
    public float energy, maxEnergy;
    public bool bleeding, nearDeath, dead;
    public float bleedPulse, bleedOutTime;
    public HeroSquadDuty squadDuty;
    public int damageDealt, healingDone, damageTaken, injuryHitCount;
    public CombatInjury combatInjury;
    public HeroTactic tactic;
    public HeroTemperament temperament;
    public int courage, teamwork, discipline, leadership, missionExperience;
    public int morale, fatigue, compatibility;
    public int masterApproval, summoningAcceptance;
    public bool followingLeaderOverMaster;
    public int internalHostility;
    public string rivalHeroId;
    public float furyRemaining;
    public MentalState preFuryMentalState;
    public int friendlyFireAttacks;
    public string lastFriendlyAttackerName;
    public EquipmentRank equipmentRank;
    public int tacticsLevel;
    public int level = 1;
    public EnemyVariant enemyVariant;
    public bool enemyCommander;
    public VitalPoint lastVitalPoint;
    public bool vitalStrike;
    public int vitalDamage;
    public bool mounted;
    public string mountType;
    public bool trainedRider;
    public int mountControlPenaltyPercent;
    public string capturedMountType;
    public int weaponPracticeActions;
    public float refusalTime, nextObedienceCheck;
    public int disobedienceCount;
    public int dailyMaterialCarry;
    public string consumableId;
    public PotionType consumableType;
    public int consumablePotency;
    public float consumableDuration;
    public bool consumableUsed;
    public int consumableHandlingSequence;
    public List<MissionConsumableState> carriedConsumables = new List<MissionConsumableState>();
    public int gatheringActions, huntingActions;
    public float x, z, speed, range, attackInterval;
    public float elevation;
    public float sanity, maxSanity;
    public bool hasComposure, hasPainResistance, hasBerserk, berserkActive;
    public float berserkDurationSeconds, berserkRemaining, berserkCrashSeconds, berserkCrashRemaining;
    public int berserkCrashPenaltyPercent, berserkActivations;
    public bool hasColdBlood, hasMentalAnchor, hasPainFocus, hasSurvivalInstinct, hasDetermination;
    public float attackCooldown, skillCooldown, guardTime, flash, attackEffect;
    public string lastTargetId, pendingTargetId;
    public float windup;
    // Versioned additions: legacy replays keep their old rules/checksum.
    public HeroDeathCause fatalCause;
    public VitalPoint injuredRegion;
    public KillingAversion killingAversion;
    public int crisisTolerance, crisisMoments, witnessedDeaths, killingRefusals;
    public bool refusesTarget;
    public string refusedTargetId;
    public float nextKillingRefusalNotice;
    public int composureLevel, painResistanceLevel;
    public ComposedSkillEffect composedAbility;
    public int composedAbilityLevel;
    // Keep feat last: its frozen v056 checksum projection derives the trailing fragment.
    public CombatFeatSnapshot feat;
}

[Serializable]
public sealed class MissionRun
{
    public int navigationRulesVersion;
    public int featRulesVersion;
    public int mortalityRulesVersion;
    public bool mortalitySettled;
    public int seed, wave = 1;
    public MissionPhase phase;
    public SquadOrder order;
    public SquadFormation formation;
    public string controlledId, selectedEnemyId;
    public float elapsed, intermission;
    public bool settled;
    public bool isTutorial, isTutorialReplay, isTutorialFirstFloor;
    public int worldEncounterVersion;
    public string encounterFactionName;
    public bool isFtuePrologue;
    public BattlefieldType battlefield;
    public WorldEnemyArchetype enemyArchetype;
    public string worldName, worldDifficultyName;
    public int enemyHealthPercent = 100, enemyAttackPercent = 100, enemyCountBonus;
    public MissionWeather weather;
    public MissionTimeOfDay timeOfDay;
    public bool hasFixedFloorDefinition;
    public MissionObjectiveType fixedFloorObjective;
    public List<CombatUnit> heroes = new List<CombatUnit>();
    public List<CombatUnit> enemies = new List<CombatUnit>();
    public string lastEvent = "A missão ainda não revelou todas as condições. Proteja sua equipe e observe o terreno.";

    // Procedural tower state. Combat and route choices share one serializable run,
    // so HP, room rewards and the generated map survive closing the game.
    public bool towerMode, legacyExpedition, choosingRoute, awaitingRoomChoice, expeditionComplete;
    public bool isSpecialMission, splitDeployment;
    public int secondTeamStartIndex;
    // 1=defender, 2=destruir, 3=ponto de referência narrativo.
    public int twinGoddessStatueMode;
    public string specialMissionId, specialMissionTitle, specialMissionContext;
    public bool heroesUnseenByNpcs;
    public int alliedNpcInitial, alliedNpcRemaining, enemyArmyInitial, enemyArmyRemaining;
    public int mountedEnemyReserve, ogreReserve;
    public float bridgeIntegrity, bridgeMaxIntegrity, specialArmyPulse;
    public bool bridgeHeld, cityHeld, strongReinforcementsArrived;
    public int floor = 1, currentDepth, currentNodeId = -1, totalWaves = 1, roomsCleared;
    public TowerRoomType currentRoomType;
    public int gemsCollected, goldCollected, suppliesCollected, materialsCollected, essenceCollected, meatCollected;
    public int attackBlessing, defenseBlessing, focusBlessing, solidarityBonus;
    public string mvpHeroId, mvpHeroName;
    public int mvpScore;
    public List<TowerNode> nodes = new List<TowerNode>();
    public List<string> journeyLog = new List<string>();

    // Mission objectives and imperfect intelligence. These fields are part of
    // the checkpoint so no progress is lost when the player closes the game.
    public bool objectiveInitialized, missionConditionRevealed, enemyBehaviorRevealed;
    public bool briefingAcknowledged;
    public MissionObjectiveType objectiveType;
    public float objectiveProgress, objectiveTarget, objectiveElapsed;
    public float objectiveIntegrity = 100, objectiveMaxIntegrity = 100, objectivePulse;
    public string missionMapName, enemyFactionName, primaryObjectiveText, optionalObjectiveText;
    public string trapText, restrictionText, reinforcementText, failureConditionText, rewardPreviewText;
    public string knownInformation, discoveredInformation, objectiveTargetId;
    public bool optionalObjectiveCompleted, trapTriggered;
    public int reinforcementsRemaining;
    public float visibilityPercent = 100;

    // v0.22 continuous-floor state. One large deterministic map hosts a chain
    // of objectives; only the current objective mutates while the party keeps
    // its position, health and tactical state between sectors.
    public bool openWorld;
    public int openWorldVersion;
    public int objectiveStage;
    public int objectiveStageCount;
    public float mapHalfWidth, mapHalfDepth;
    public MissionMapScale mapScale;
    public float stageCenterX, stageCenterZ;
    public float extractionX, extractionZ;
    public List<TacticalObstacleState> tacticalObstacles = new List<TacticalObstacleState>();
    public bool replayingFloor;
    public bool isDailyMission;
    public bool isDailyDungeon;
    public bool isExplorationDungeon;
    public DungeonRunState dungeon;
    public int explorationMilestoneFloor;
    public DailyDungeonType dailyDungeonType;
    public DailyDungeonDifficulty dailyDungeonDifficulty;
    public RankedMaterialKind dailyMaterialKind;
    public EquipmentRank dailyMaterialRank;
    public int dailyMaterialTarget, dailyMaterialDelivered;
    public List<DailyResourceState> dailyResources = new List<DailyResourceState>();
    public List<MountOpportunityState> mountOpportunities = new List<MountOpportunityState>();
    public int priorKnownConditionMask, priorKnownEnemyMask;
    public int discoveredConditionMask, discoveredEnemyMask;
    public bool hasLinkedObjective;
    public int linkedFromFloor;
    public MissionObjectiveType linkedObjectiveType;
    public string linkedClue, nextFloorClue;
    public float masterFormationLockUntil, nextLeaderFormationReview;
    public int leaderFormationChanges;
    public SquadOrder enemyOrder;
    public string enemyLeaderId, enemyFocusTargetId;
    public float nextEnemyCommandAt;
    public float nextInternalConflictAt;
    public bool internalConflictOccurred;
    public TowerEncounterState encounter;
}

/// Authoritative fixed-step combat. Positions, HP and cooldowns live in the save.
/// The Unity view only reads state and supplies player commands.
public static partial class MissionSimulation
{
    public static MissionRun Create(IReadOnlyList<HeroInstance> party, int seed, int floor = 1, GameSaveData save = null, bool towerMission = true)
    {
        var run = new MissionRun { navigationRulesVersion = save == null ? 0 : save.navigationRulesVersion,
            seed = seed, floor = Math.Max(1, floor), controlledId = party[0].instanceId,
            worldName = save == null ? "Mundo desconhecido" : save.worldName,
            worldDifficultyName = WorldGenerationRules.DifficultyName(save == null ? WorldDifficulty.Standard : save.worldDifficulty),
            enemyHealthPercent = WorldGenerationRules.EnemyHealthPercent(save),
            enemyAttackPercent = WorldGenerationRules.EnemyAttackPercent(save), enemyCountBonus = WorldGenerationRules.EnemyCountBonus(save),
            enemyArchetype = save == null ? WorldEnemyArchetype.Goblins : save.worldEnemyArchetype };
        TowerFloorRecord linkedRecord = save == null ? null : TowerRules.Record(save, floor, true);
        run.isSpecialMission = TowerRules.IsSpecialMissionFloor(save, floor);
        run.splitDeployment = TowerRules.RequiresTwoTeams(floor) && party.Count > PartySelection.Capacity;
        run.secondTeamStartIndex = run.splitDeployment ? PartySelection.Capacity : party.Count;
        if (linkedRecord != null)
        {
            run.hasFixedFloorDefinition = true;
            run.fixedFloorObjective = linkedRecord.objectiveType;
            run.objectiveStageCount = Math.Max(1, linkedRecord.objectivePhaseCount);
            run.battlefield = linkedRecord.battlefield;
            run.weather = linkedRecord.weather;
            run.timeOfDay = linkedRecord.timeOfDay;
            run.enemyArchetype = linkedRecord.enemyArchetype;
            run.enemyHealthPercent = Math.Max(1, linkedRecord.enemyHealthPercent);
            run.enemyAttackPercent = Math.Max(1, linkedRecord.enemyAttackPercent);
            run.enemyCountBonus = Math.Max(0, linkedRecord.enemyCountBonus);
            run.mapScale = linkedRecord.mapScale;
            run.mapHalfWidth = linkedRecord.mapHalfWidth;
            run.mapHalfDepth = linkedRecord.mapHalfDepth;
            run.specialMissionId = linkedRecord.floor == 10 && linkedRecord.narrativeArcId == "ashes_valemural" ? "valemural_bridge_defense" :
                run.isSpecialMission ? linkedRecord.narrativeArcId : null;
            run.specialMissionTitle = linkedRecord.narrativeTitle;
            run.specialMissionContext = linkedRecord.narrativeSummary;
        }
        WorldStoryRules.BindMission(save,run);
        WorldEncounterRules.Bind(run, linkedRecord, save, towerMission);
        run.mortalityRulesVersion = save == null ? 0 : save.mortalityRulesVersion;
        run.featRulesVersion = save == null ? 0 : save.featRulesVersion;
        if (linkedRecord != null && linkedRecord.hasLinkedObjective)
        {
            run.hasLinkedObjective = true;
            run.linkedFromFloor = linkedRecord.linkedFromFloor;
            run.linkedObjectiveType = linkedRecord.linkedObjectiveType;
            run.linkedClue = linkedRecord.linkedClue;
        }
        for (int i = 0; i < party.Count; i++)
        {
            HeroInstance hero = party[i];
            HeroIdentityRules.UpgradeHero(hero);
            HeroCombatStats stats = CampaignRules.Stats(hero);
            HeroSkillInstance activeSkill = HeroSkillRules.UsableActiveSkill(hero);
            HeroSkillInstance berserkSkill = hero.abilities == null ? null : hero.abilities.Find(skill => skill != null &&
                (string.Equals(skill.displayName, "Berserk", StringComparison.CurrentCultureIgnoreCase) ||
                 string.Equals(skill.displayName, "Fúria de Sobrevivência", StringComparison.CurrentCultureIgnoreCase) ||
                 hero.compositionVersion > 0 && skill.durationSeconds > 0 && skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Exists(n=>n=="Berserk"||n=="Fúria de Sobrevivência")));
            EquipmentInstance mainEquipment = save == null ? null : EquipmentGachaRules.Find(save, hero.equippedMainHandId);
            EquipmentInstance armorEquipment = save == null ? null : EquipmentGachaRules.Find(save, hero.equippedArmorId);
            EquipmentInstance storedSecondary = save == null ? null : EquipmentGachaRules.Find(save, hero.storedSecondaryWeaponId);
            List<MissionConsumableState> carriedConsumables = CargoItemRules.BuildMissionLoadout(save, hero);
            if (mainEquipment != null) EquipmentGachaRules.EnsureCondition(mainEquipment);
            float maximumMana = Math.Max(20, 22 + stats.focus * 3 + hero.starGrade * 5);
            float maximumEnergy = 100f;
            int circleBonus = HeroRelationshipRules.TeamSynergyBonus(hero, party);
            int conflictPenalty = HeroRelationshipRules.TeamConflictPenalty(hero, party);
            HeroInstance rival = HeroRelationshipRules.MostHostileRival(hero, party, out int hostility);
            int conflictPercent = Math.Max(70, 100 - conflictPenalty);
            var unit = new CombatUnit { id = hero.instanceId, name = hero.displayName, hp = hero.currentHealth,
                maxHp = hero.maxHealth,
                attack = Math.Max(1, (stats.attack + HeroIdentityRules.TeamAttackBonus(hero, party) + circleBonus) * conflictPercent / 100),
                defense = Math.Max(0, (stats.defense + HeroIdentityRules.TeamDefenseBonus(hero, party) + circleBonus) * conflictPercent / 100),
                focus = Math.Max(1, (stats.focus + HeroIdentityRules.TeamFocusBonus(hero, party) + circleBonus) * conflictPercent / 100),
                speed = stats.speed, range = stats.range, attackInterval = stats.attackInterval,
                role = hero.role, weapon = hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon,
                offHandWeapon = hero.offHandWeapon, usingRustyWeapon = hero.weapon == HeroWeapon.None,
                mainEquipmentId = mainEquipment == null ? null : mainEquipment.instanceId,
                storedSecondaryEquipmentId = storedSecondary == null ? null : storedSecondary.instanceId,
                storedSecondaryWeapon = storedSecondary == null ? HeroWeapon.None : storedSecondary.weapon,
                storedSecondaryRank = storedSecondary == null ? EquipmentRank.F : storedSecondary.rank,
                storedSecondaryDurability = storedSecondary == null ? 0 : storedSecondary.durability,
                storedSecondaryMaxDurability = storedSecondary == null ? 0 : storedSecondary.maxDurability,
                storedSecondarySharpness = storedSecondary == null ? 0 : storedSecondary.sharpness,
                storedSecondaryRust = storedSecondary == null ? 0 : storedSecondary.rust,
                equipmentRank = mainEquipment == null ? EquipmentRank.F : mainEquipment.rank,
                weaponDurability = mainEquipment == null ? 45 : mainEquipment.durability,
                weaponMaxDurability = mainEquipment == null ? 45 : mainEquipment.maxDurability,
                weaponSharpness = mainEquipment == null ? 28 : mainEquipment.sharpness,
                weaponRust = mainEquipment == null ? 72 : mainEquipment.rust,
                specialEffectId = mainEquipment == null ? null : mainEquipment.specialEffectId,
                specialEffectName = mainEquipment == null ? null : mainEquipment.specialEffectName,
                specialEffectPower = mainEquipment == null ? 0 : mainEquipment.specialEffectPower,
                armorSpecialEffectId = armorEquipment == null ? null : armorEquipment.specialEffectId,
                armorSpecialEffectPower = armorEquipment == null ? 0 : armorEquipment.specialEffectPower,
                hasAbility = activeSkill != null, abilityName = activeSkill == null ? null : activeSkill.displayName,
                abilityDescription = activeSkill == null ? null : activeSkill.description,
                abilityResource = activeSkill == null ? SkillResourceType.Passive : activeSkill.resourceType,
                abilityManaCost = activeSkill == null ? 0 : Math.Max(0, activeSkill.manaCost),
                abilityCooldownSeconds = activeSkill == null ? 8f : Math.Max(2f, activeSkill.cooldownSeconds),
                composedAbility = activeSkill != null && activeSkill.composition != null && activeSkill.composition.version > 0 ?
                    UnityEngine.JsonUtility.FromJson<ComposedSkillEffect>(UnityEngine.JsonUtility.ToJson(activeSkill.composition)) : null,
                composedAbilityLevel = activeSkill != null && activeSkill.composition != null && activeSkill.composition.version > 0 ? activeSkill.level : 0,
                armor = hero.armor, gender = hero.gender, race = hero.race, level = Math.Max(1, hero.level),
                starGrade = hero.starGrade, visualSeed = hero.visualSeed, awakeningLevel = hero.awakeningLevel,
                mentalState = hero.mentalState, mentalPenaltyPercent = hero.mentalPenaltyPercent,
                tactic = hero.tactic, temperament = hero.temperament, courage = hero.courage,
                discipline = HeroIdentityRules.DisciplineScore(hero), leadership = HeroIdentityRules.LeadershipScore(hero, i == 0), missionExperience = hero.missionsCompleted,
                teamwork = hero.teamwork, morale = hero.morale, fatigue = hero.fatigue,
                masterApproval = hero.masterApproval, summoningAcceptance = hero.summoningAcceptance,
                followingLeaderOverMaster = hero.followsLeaderOverMaster,
                internalHostility = hostility, rivalHeroId = rival == null ? null : rival.instanceId,
                carriedConsumables = carriedConsumables,
                mana = maximumMana, maxMana = maximumMana,
                energy = Math.Max(25f, maximumEnergy - hero.fatigue * 0.65f), maxEnergy = maximumEnergy,
                sanity = Math.Max(18f, 100f - hero.trauma - hero.stress * 0.45f), maxSanity = 100f,
                hasComposure = HeroSkillRules.HasAbility(hero, "Compostura"),
                hasPainResistance = HeroSkillRules.HasAbility(hero, "Resistência à Dor"),
                hasBerserk = HeroSkillRules.HasAbility(hero, "Berserk") || HeroSkillRules.HasAbility(hero, "Fúria de Sobrevivência"),
                berserkDurationSeconds = berserkSkill == null || berserkSkill.durationSeconds <= 0 ? 10f : berserkSkill.durationSeconds,
                berserkCrashSeconds = berserkSkill == null || berserkSkill.afterEffectDurationSeconds <= 0 ? 6f : berserkSkill.afterEffectDurationSeconds,
                berserkCrashPenaltyPercent = berserkSkill == null || berserkSkill.afterEffectPenaltyPercent <= 0 ? 24 : berserkSkill.afterEffectPenaltyPercent,
                hasColdBlood = HeroSkillRules.HasAbility(hero, "Sangue Frio"),
                hasMentalAnchor = HeroSkillRules.HasAbility(hero, "Âncora Mental"),
                hasPainFocus = HeroSkillRules.HasAbility(hero, "Foco Doloroso"),
                hasSurvivalInstinct = HeroSkillRules.HasAbility(hero, "Instinto de Sobrevivência"),
                hasDetermination = HeroSkillRules.HasAbility(hero, "Determinação Implacável"),
                trainedRider = HeroSkillRules.HasLearnedAbility(hero, "Hipismo Iniciante") ||
                    HasAptitude(hero, HeroAptitudeType.AnimalHandling, 2),
                mounted = !string.IsNullOrWhiteSpace(hero.ownedMountType) &&
                    (HeroSkillRules.HasLearnedAbility(hero, "Hipismo Iniciante") || HasAptitude(hero, HeroAptitudeType.AnimalHandling, 2)),
                mountType = hero.ownedMountType,
                squadDuty = hero.squadDuty,
                compatibility = Math.Max(0, Math.Min(100, hero.teamwork + HeroIdentityRules.TeamFocusBonus(hero, party) * 10 - conflictPenalty * 2)),
                x = (i - (party.Count - 1) * 0.5f) * 2.45f, z = -4 };
            if (MortalityRules.Enabled(run)) MissionMentalRules.ConfigureHero(hero, unit);
            CargoItemRules.SyncActiveConsumable(unit);
            ApplySquadDuty(unit);
            FeatRules.PrepareUnit(save, hero, unit);
            if (unit.specialEffectId == "returning") unit.range = Math.Max(unit.range, 6.5f);
            if (unit.armorSpecialEffectId == "ember_ward" || unit.armorSpecialEffectId == "frost_ward")
                unit.defense += Math.Max(1, unit.armorSpecialEffectPower);
            else if (unit.armorSpecialEffectId == "storm_ward")
            { unit.defense += Math.Max(1, unit.armorSpecialEffectPower / 2); unit.speed += 0.35f; }
            run.heroes.Add(unit);
        }
        if (run.isSpecialMission)
        {
            run.twinGoddessStatueMode = run.fixedFloorObjective == MissionObjectiveType.ProtectStructure ||
                run.fixedFloorObjective == MissionObjectiveType.Defense ? 1 :
                run.fixedFloorObjective == MissionObjectiveType.DestroyTarget ? 2 : 3;
        }
        // The objective dossier is constructed inside TowerRules.Build. Set the
        // statue role first so protect/destroy missions never receive the generic
        // "ritual reference" briefing from the enum's default zero value.
        if (TowerChallengeRules.Enabled(save))
        {
            run.encounter = new TowerEncounterState { version = 1 };
            if (floor == 20 && towerMission)
            {
                run.encounter.floor20 = true;
                run.encounter.boss = UnityEngine.JsonUtility.FromJson<UniqueBossDefinition>(UnityEngine.JsonUtility.ToJson(TowerChallengeRules.Boss(save)));
            }
        }
        TowerRules.Build(run);
        if (towerMission) InitializeEncounterEffects(run);
        return run;
    }

    static bool HasAptitude(HeroInstance hero, HeroAptitudeType type, int minimumLevel)
    {
        if (hero == null || hero.aptitudes == null) return false;
        HeroAptitudeInstance aptitude = hero.aptitudes.Find(value => value != null && value.type == type);
        return aptitude != null && aptitude.level >= minimumLevel;
    }

    public static bool IsValemuralDefense(MissionRun run) => run != null &&
        string.Equals(run.specialMissionId, "valemural_bridge_defense", StringComparison.Ordinal);

    public static void ValemuralCityAnchor(MissionRun run, out float x, out float z)
    {
        x = run == null ? 0f : run.stageCenterX;
        z = run == null ? 0f : Math.Min(run.stageCenterZ, -MapHalfDepth(run) * 0.12f);
    }

    public static void ValemuralBridgeAnchor(MissionRun run, out float x, out float z)
    {
        x = run == null ? 0f : run.stageCenterX * 0.22f;
        z = run == null ? 5f : MapHalfDepth(run) * 0.70f;
    }

    static void EnsureMountOpportunities(MissionRun run)
    {
        if (run == null) return;
        if (run.mountOpportunities == null) run.mountOpportunities = new List<MountOpportunityState>();
        if (run.mountOpportunities.Count > 0) return;
        var random = new DeterministicRandom(unchecked(run.seed ^ run.floor * 65537 ^ 0x4D4F554E));
        if (IsValemuralDefense(run))
        {
            float bridgeX, bridgeZ;
            ValemuralBridgeAnchor(run, out bridgeX, out bridgeZ);
            run.mountOpportunities.Add(new MountOpportunityState
            {
                id = "valemural-messenger-horse", mountType = "Cavalo de Mensageiro",
                source = "cavalo de um soldado caído", x = bridgeX - 4.2f, z = bridgeZ - 3.2f
            });
            run.mountOpportunities.Add(new MountOpportunityState
            {
                id = "valemural-war-wolf", mountType = "Lobo de Guerra Goblin",
                source = "montaria abandonada por um batedor goblin", x = bridgeX + 5.1f, z = bridgeZ - 1.8f
            });
        }
        else if (run.openWorld && run.floor >= 3 && random.Range(0, 100) < Math.Min(52, 14 + run.floor))
        {
            run.mountOpportunities.Add(new MountOpportunityState
            {
                id = "field-mount-" + run.floor,
                mountType = run.enemyArchetype == WorldEnemyArchetype.Goblins ? "Lobo de Guerra Goblin" : "Cavalo de Campanha",
                source = "montaria encontrada sem cavaleiro",
                x = Clamp(run.stageCenterX + random.Range(-65, 66) / 10f, -MapHalfWidth(run) + 2f, MapHalfWidth(run) - 2f),
                z = Clamp(run.stageCenterZ + random.Range(-48, 49) / 10f, -MapHalfDepth(run) + 2f, MapHalfDepth(run) - 2f)
            });
        }
    }

    static void TryClaimNearbyMount(MissionRun run, CombatUnit hero)
    {
        if (run == null || hero == null || hero.enemy || hero.hp <= 0 || hero.mounted || run.mountOpportunities == null) return;
        foreach (MountOpportunityState mount in run.mountOpportunities)
        {
            if (mount == null || mount.claimed) continue;
            float dx = hero.x - mount.x, dz = hero.z - mount.z;
            if (dx * dx + dz * dz > 2.1f * 2.1f) continue;
            mount.claimed = true;
            mount.claimedByHeroId = hero.id;
            hero.mounted = true;
            hero.mountType = mount.mountType;
            hero.capturedMountType = mount.mountType;
            hero.mountControlPenaltyPercent = hero.trainedRider ? 0 : 38;
            run.lastEvent = CampaignEventText.Source(hero.trainedRider ? "mountTrained" : "mountUntrained", null, null,
                GameText.Arg("hero", hero.name), GameText.Arg("mount", mount.mountType));
            return;
        }
    }

    static void DropMount(MissionRun run, CombatUnit victim)
    {
        if (run == null || victim == null || !victim.enemy || !victim.mounted || string.IsNullOrWhiteSpace(victim.mountType)) return;
        if (run.mountOpportunities == null) run.mountOpportunities = new List<MountOpportunityState>();
        string id = "fallen-mount-" + victim.id;
        if (run.mountOpportunities.Exists(value => value != null && value.id == id)) return;
        run.mountOpportunities.Add(new MountOpportunityState
        {
            id = id, mountType = victim.mountType,
            source = "montaria deixada por " + victim.name,
            x = victim.x, z = victim.z
        });
    }

    static void MoveValemuralDefender(MissionRun run, CombatUnit hero, int index, CombatUnit target, float dt)
    {
        if (run == null || hero == null) return;
        bool bridgeTeam = index >= Math.Max(1, run.secondTeamStartIndex);
        float anchorX, anchorZ;
        if (bridgeTeam) ValemuralBridgeAnchor(run, out anchorX, out anchorZ);
        else ValemuralCityAnchor(run, out anchorX, out anchorZ);
        float lane = (index % 5 - 2) * 1.65f;
        float dutyDepth = hero.squadDuty == HeroSquadDuty.Ranged || hero.squadDuty == HeroSquadDuty.Support ? -2.1f : 0f;
        float assignedX = anchorX + lane;
        float assignedZ = anchorZ + dutyDepth + (bridgeTeam ? -1.0f : -2.4f);
        bool targetThreatensPost = target != null && PositionDistanceSquared(target.x, target.z, anchorX, anchorZ) <= 11f * 11f;
        if (targetThreatensPost)
            MoveToCombatRange(run, hero, target, EffectiveRange(run, hero) * AiRangeFactor(hero, hero), dt);
        else Move(run, hero, assignedX, assignedZ, dt);
    }

    static float PositionDistanceSquared(float ax, float az, float bx, float bz)
    {
        float dx = ax - bx, dz = az - bz;
        return dx * dx + dz * dz;
    }

    public static MissionRun CreateTutorial(HeroInstance hero, int seed, GameSaveData save)
    {
        MissionRun run = Create(new List<HeroInstance> { hero }, seed, 1, save);
        run.isTutorial = true;
        run.towerMode = false;
        run.floor = 0;
        run.currentDepth = 0;
        run.currentNodeId = 0;
        run.currentRoomType = TowerRoomType.Battle;
        run.nodes.Clear();
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        run.totalWaves = 1;
        BeginBattle(run);
        run.lastEvent = CampaignEventText.Source("prologueThreat", null, null);
        return run;
    }

    public static MissionRun CreateGuidedFirstFloor(IReadOnlyList<HeroInstance> party, int seed, GameSaveData save)
    {
        MissionRun run = Create(party, seed, 1, save);
        run.isTutorialFirstFloor = true;
        run.towerMode = false;
        run.floor = 1;
        run.currentDepth = 1;
        run.currentNodeId = 1;
        run.currentRoomType = TowerRoomType.Battle;
        run.nodes.Clear();
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        BeginBattle(run);
        run.lastEvent = CampaignEventText.Source("guidedThreat", null, null, GameText.Arg("enemy", WorldGenerationRules.EnemyFamilyName(run.enemyArchetype)));
        return run;
    }

    public static void BeginBattle(MissionRun run)
    {
        if (run == null) return;
        if (run.openWorld)
        {
            if (!run.hasFixedFloorDefinition) run.battlefield = BattlefieldRules.Choose(run);
            if (run.roomsCleared == 0)
            {
                for (int i = 0; i < run.heroes.Count; i++)
                {
                    CombatUnit hero = run.heroes[i];
                    float x, z;
                    DutyFormationOffset(run.formation, hero, i, run.heroes.Count, out x, out z);
                    bool secondGroup = run.splitDeployment && i >= run.secondTeamStartIndex;
                    if (IsValemuralDefense(run))
                    {
                        float anchorX, anchorZ;
                        if (secondGroup) ValemuralBridgeAnchor(run, out anchorX, out anchorZ);
                        else ValemuralCityAnchor(run, out anchorX, out anchorZ);
                        hero.x = anchorX + x * 0.52f;
                        hero.z = anchorZ - 2.2f + z * 0.46f;
                    }
                    else
                    {
                        hero.x = (secondGroup ? -run.extractionX : run.extractionX) + x * 0.62f;
                        hero.z = (secondGroup ? -run.extractionZ : run.extractionZ) + z;
                    }
                }
            }
            EnsureMountOpportunities(run);
            BeginOpenWorldStage(run);
            return;
        }
        run.phase = MissionPhase.Active;
        run.wave = 1;
        run.intermission = 0;
        run.totalWaves = run.currentRoomType == TowerRoomType.Boss ? 3 :
            run.currentRoomType == TowerRoomType.Elite ? 2 : 1;
        run.awaitingRoomChoice = false;
        run.choosingRoute = false;
        run.selectedEnemyId = null;
        run.battlefield = BattlefieldRules.Choose(run);
        run.objectiveInitialized = false;
        for (int i = 0; i < run.heroes.Count; i++)
        {
            CombatUnit hero = run.heroes[i];
            FormationPosition(run.formation, hero, i, run.heroes.Count, out hero.x, out hero.z);
            hero.attackCooldown = hero.skillCooldown = hero.windup = 0;
            hero.pendingTargetId = null;
        }
        CombatUnit controlled = Controlled(run) ?? run.heroes.Find(hero => hero.hp > 0);
        if (controlled != null) run.controlledId = controlled.id;
        SpawnWave(run);
        MissionObjectiveRules.Initialize(run);
        ApplyPriorKnowledge(run);
        run.lastEvent = MissionObjectiveRules.Briefing(run);
    }

    public static void BeginOpenWorldStage(MissionRun run)
    {
        if (run == null) return;
        run.phase = MissionPhase.Active;
        run.wave = 1;
        run.totalWaves = 1;
        run.intermission = 0;
        run.awaitingRoomChoice = false;
        run.choosingRoute = false;
        run.selectedEnemyId = null;
        run.objectiveInitialized = false;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null) continue;
            hero.attackCooldown = hero.skillCooldown = hero.windup = 0;
            hero.pendingTargetId = null;
        }
        CombatUnit controlled = Controlled(run) ?? run.heroes.Find(hero => hero.hp > 0);
        if (controlled != null) run.controlledId = controlled.id;
        SpawnWave(run);
        MissionObjectiveRules.Initialize(run);
        ApplyPriorKnowledge(run);
        run.lastEvent = CampaignEventText.Source("sector", null, null, GameText.Arg("current", run.objectiveStage + 1),
            GameText.Arg("total", Math.Max(1, run.objectiveStageCount)), GameText.Arg("briefing", MissionObjectiveRules.Briefing(run)));
    }

    public static CombatUnit Controlled(MissionRun run) => run.heroes.Find(h => h.id == run.controlledId && h.hp > 0 && TowerChallengeRules.IsDeployed(run, h));
    public static string SkillName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Bastião (proteção em área)";
            case HeroRole.Support: return "Socorro (cura um aliado)";
            case HeroRole.Arcanist: return "Explosão arcana (área)";
            case HeroRole.Ranger: return "Tiro preciso (longo alcance)";
            case HeroRole.Duelist: return "Estocada (dano concentrado)";
            default: return "Impacto (dano em área)";
        }
    }

    public static string SkillName(CombatUnit unit) => unit == null || string.IsNullOrWhiteSpace(unit.abilityName) ?
        "Sem habilidade ativa" : unit.abilityName + " — " + unit.abilityDescription;

    public static string OrderName(SquadOrder order)
    {
        switch (order)
        {
            case SquadOrder.Focus: return "CONCENTRAR ATAQUE";
            case SquadOrder.Protect: return "PROTEGER ALVO";
            case SquadOrder.Retreat: return "RECUAR";
            case SquadOrder.DefendPosition: return "DEFENDER POSIÇÃO";
            case SquadOrder.SplitTeams: return "SEPARAR EQUIPES";
            case SquadOrder.UseSkills: return "USAR HABILIDADES";
            case SquadOrder.PrioritizeSurvival: return "PRIORIZAR SOBREVIVÊNCIA";
            default: return "AVANÇAR";
        }
    }

    public static string FormationName(SquadFormation formation)
    {
        switch (formation)
        {
            case SquadFormation.Wedge: return "CUNHA";
            case SquadFormation.Defensive: return "DEFENSIVA";
            case SquadFormation.Split: return "DIVIDIDA";
            default: return "LINHA";
        }
    }

    static void StepCore(MissionRun run, float dt, float moveX, float moveZ, bool attacking, bool skill, bool automaticLeader = false)
    {
        if (run == null || run.phase != MissionPhase.Active || run.choosingRoute || run.awaitingRoomChoice ||
            dt <= 0 || float.IsNaN(dt) || float.IsInfinity(dt)) return;
        dt = Math.Min(dt, 0.05f);
        if (TowerChallengeRules.IsFloor20(run))
        { StepFloor20(run, dt, moveX, moveZ, attacking, skill, automaticLeader); return; }
        run.elapsed += dt;
        foreach (CombatUnit hero in run.heroes) Timers(run, hero, dt);
        foreach (CombatUnit enemy in run.enemies) Timers(run, enemy, dt);
        StepEncounterPoison(run, dt);
        StepHiddenTarget(run, dt);
        if (run.phase != MissionPhase.Active) return;
        if (!run.heroes.Exists(h => h.hp > 0))
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = CampaignEventText.Source("teamCritical", null, null);
            return;
        }
        CombatUnit leader = Controlled(run);
        if (leader == null)
        {
            leader = run.heroes.Find(h => h.hp > 0);
            run.controlledId = leader.id;
            run.lastEvent = CampaignEventText.Source("focusChanged", null, null, GameText.Arg("hero", leader.name));
        }
        foreach (CombatUnit hero in run.heroes) TryClaimNearbyMount(run, hero);
        ResolveInternalConflict(run, dt);

        float length = (float)Math.Sqrt(moveX * moveX + moveZ * moveZ);
        if (!automaticLeader && length > 0.01f) Move(run, leader, leader.x + moveX / length, leader.z + moveZ / length, dt);

        if (run.intermission > 0)
        {
            run.intermission -= dt;
            if (run.intermission <= 0) SpawnWave(run);
            return;
        }
        CombatUnit selected = run.enemies.Find(e => e.id == run.selectedEnemyId && e.hp > 0);
        CombatUnit leaderTarget = selected ?? Nearest(leader, run.enemies);
        if (automaticLeader)
        {
            ReviewLeaderFormation(run, leader);
            leaderTarget = ChooseAiTarget(run, leader, selected, leader);
            float objectiveX, objectiveZ;
            if (DailyDungeonRules.IsGathering(run) && (leaderTarget == null || Distance(leader, leaderTarget) > 4.5f))
                MoveDailyCollector(run, leader, dt);
            else if (run.order == SquadOrder.Retreat || run.order == SquadOrder.PrioritizeSurvival && leader.hp * 100 / Math.Max(1, leader.maxHp) < 45)
                Move(run, leader, ExtractionX(run), ExtractionZ(run), dt);
            else if (IsValemuralDefense(run))
                MoveValemuralDefender(run, leader, run.heroes.IndexOf(leader), leaderTarget, dt);
            else if (run.order == SquadOrder.DefendPosition && !MissionObjectiveRules.HasGuidanceTarget(run))
            {
                MissionObjectiveRules.ObjectiveAnchor(run, out objectiveX, out objectiveZ);
                Move(run, leader, objectiveX, objectiveZ - 2.5f, dt);
            }
            else if (MissionObjectiveRules.HasGuidanceTarget(run))
            {
                MissionObjectiveRules.GuidanceTarget(run, out objectiveX, out objectiveZ);
                Move(run, leader, objectiveX, objectiveZ, dt);
            }
            else if (leaderTarget != null && Distance(leader, leaderTarget) > Math.Min(0.95f, AiRangeFactor(leader, leader)) * EffectiveRange(run, leader))
                MoveToCombatRange(run, leader, leaderTarget, EffectiveRange(run, leader) * AiRangeFactor(leader, leader), dt);
            BasicAttack(run, leader, leaderTarget);
            UseSkill(run, leader, leaderTarget);
        }
        else
        {
            if (attacking) BasicAttack(run, leader, leaderTarget);
            if (skill) UseSkill(run, leader, leaderTarget);
        }
        for (int i = 0; i < run.heroes.Count; i++)
        {
            CombatUnit hero = run.heroes[i];
            if (hero.hp <= 0 || hero == leader) continue;
            if (run.encounter != null && run.encounter.targetJoined && hero.id == "protected-npc") continue;
            UpdateDisobedience(run, hero, leader);
            if (hero.refusalTime > 0)
            {
                // A refusing hero stays out of contact instead of secretly
                // dealing damage while the log claims disobedience.
                Move(run, hero, leader.x + (i % 2 == 0 ? -3.2f : 3.2f), leader.z - 3.0f, dt);
                continue;
            }
            CombatUnit target = ChooseAiTarget(run, hero, selected, leader);
            if (DailyDungeonRules.IsGathering(run))
            {
                if (target != null && Distance(hero, target) <= 4.5f)
                {
                    MoveToCombatRange(run, hero, target, EffectiveRange(run, hero) * AiRangeFactor(hero, leader), dt);
                    BasicAttack(run, hero, target);
                    UseSkill(run, hero, target);
                }
                else MoveDailyCollector(run, hero, dt);
                continue;
            }
            bool obeys = ObeysOrder(hero, leader);
            if (IsValemuralDefense(run))
            {
                MoveValemuralDefender(run, hero, i, target, dt);
                if (target != null) { BasicAttack(run, hero, target); UseSkill(run, hero, target); }
                continue;
            }
            if (run.objectiveType == MissionObjectiveType.SplitOperation)
            {
                float splitX = run.openWorld ? run.stageCenterX : 0f;
                float splitZ = run.openWorld ? run.stageCenterZ : 0f;
                Move(run, hero, splitX + (i % 2 == 0 ? -5f : 5f), splitZ + 2.5f, dt);
                if (target != null) { BasicAttack(run, hero, target); UseSkill(run, hero, target); }
                continue;
            }
            if (run.objectiveType == MissionObjectiveType.CapturePosition && i == 1)
            {
                float captureX, captureZ; MissionObjectiveRules.ObjectiveAnchor(run, out captureX, out captureZ);
                Move(run, hero, captureX, captureZ, dt);
                if (target != null) { BasicAttack(run, hero, target); UseSkill(run, hero, target); }
                continue;
            }
            if (obeys && run.order == SquadOrder.Retreat)
            {
                Move(run, hero, ExtractionX(run) + (i % 3 - 1) * 1.3f, ExtractionZ(run), dt);
                UseSkill(run, hero, target);
                continue;
            }
            if (obeys && run.order == SquadOrder.SplitTeams)
            {
                float flankX = (run.openWorld ? run.stageCenterX : 0f) + (i % 2 == 0 ? -5f : 5f);
                Move(run, hero, flankX, (run.openWorld ? run.stageCenterZ : 0f) + 2.5f, dt);
                if (target != null) { BasicAttack(run, hero, target); UseSkill(run, hero, target); }
                continue;
            }
            if (obeys && run.order == SquadOrder.DefendPosition && !MissionObjectiveRules.HasGuidanceTarget(run))
            {
                float holdX, holdZ; DutyFormationOffset(run.formation, hero, i, run.heroes.Count, out holdX, out holdZ);
                float anchorX, anchorZ; MissionObjectiveRules.ObjectiveAnchor(run, out anchorX, out anchorZ);
                Move(run, hero, anchorX + holdX, anchorZ - 2.5f + holdZ, dt);
                if (target != null && Distance(hero, target) <= EffectiveRange(run, hero) * 1.2f)
                { BasicAttack(run, hero, target); UseSkill(run, hero, target); }
                continue;
            }
            if (ShouldWithdraw(hero, leader) || obeys && run.order == SquadOrder.PrioritizeSurvival && hero.hp * 100 / Math.Max(1, hero.maxHp) < 58)
            {
                Move(run, hero, leader.x + (i % 2 == 0 ? 1.8f : -1.8f), leader.z - 1.8f, dt);
                UseSkill(run, hero, target);
                continue;
            }
            if (run.order == SquadOrder.Protect && hero.discipline >= 35 && target != null && Distance(target, leader) > 4.5f)
            {
                Move(run, hero, leader.x + (i % 3 - 1) * 1.6f, leader.z - 1.5f - i / 3, dt);
                UseSkill(run, hero, null);
                continue;
            }
            if (target != null)
            {
                float desiredRange = EffectiveRange(run, hero) * AiRangeFactor(hero, leader);
                MoveToCombatRange(run, hero, target, desiredRange, dt);
                BasicAttack(run, hero, target);
                UseSkill(run, hero, target);
            }
        }
        ReviewEnemyCommand(run);
        foreach (CombatUnit enemy in run.enemies)
        {
            if (enemy.hp <= 0) continue;
            // Daily fauna is neutral until hunted. It can be avoided while
            // gathering, but retaliates as soon as a hero damages it.
            if (run.isDailyDungeon && enemy.hp >= enemy.maxHp && string.IsNullOrEmpty(enemy.pendingTargetId)) continue;
            if (!string.IsNullOrEmpty(enemy.pendingTargetId))
            {
                enemy.windup -= dt;
                if (enemy.windup <= 0)
                {
                    CombatUnit victim = run.heroes.Find(h => h.id == enemy.pendingTargetId && h.hp > 0);
                    if (victim != null && Distance(enemy, victim) <= EffectiveRange(run, enemy) + 0.5f)
                        Hit(run, enemy, victim, enemy.attack);
                    enemy.pendingTargetId = null;
                    enemy.attackCooldown = enemy.attackInterval;
                }
                continue;
            }
            CombatUnit target = ChooseEnemyTarget(run, enemy);
            if (target == null) continue;
            CombatUnit enemyLeader = run.enemies.Find(unit => unit != null && unit.hp > 0 && unit.id == run.enemyLeaderId);
            if (enemyLeader != null && enemy != enemyLeader && run.enemyOrder == SquadOrder.DefendPosition &&
                Distance(enemy, enemyLeader) > 5.5f)
            {
                Move(run, enemy, enemyLeader.x + ((enemy.visualSeed & 1) == 0 ? -2f : 2f), enemyLeader.z - 1.2f, dt);
                continue;
            }
            if (enemyLeader != null && enemy != enemyLeader && run.enemyOrder == SquadOrder.SplitTeams &&
                Distance(enemy, target) > EffectiveRange(run, enemy))
            {
                float flank = (enemy.visualSeed & 1) == 0 ? -3.8f : 3.8f;
                Move(run, enemy, target.x + flank, target.z + 1.5f, dt);
            }
            if (Distance(enemy, target) > EffectiveRange(run, enemy) || EffectiveRange(run, enemy) > 2.5f && Distance(enemy, target) < 1.8f)
                MoveToCombatRange(run, enemy, target, EffectiveRange(run, enemy), dt);
            else if (enemy.attackCooldown <= 0)
            {
                enemy.pendingTargetId = target.id;
                enemy.windup = enemy.role == HeroRole.Guardian ? 1.1f : 0.45f;
            }
        }
        ResolveUnitOverlaps(run);
        if (DailyDungeonRules.AllowsVoluntaryExit(run) && run.order == SquadOrder.Retreat && AllLivingHeroesNear(run, ExtractionX(run), ExtractionZ(run), 2.5f))
        {
            run.phase = MissionPhase.Retreated;
            run.lastEvent = CampaignEventText.Source("retreat", null, null);
            return;
        }
        if (!run.heroes.Exists(h => h.hp > 0))
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = CampaignEventText.Source("teamCriticalAgain", null, null);
            return;
        }
        if (DailyDungeonRules.IsGathering(run))
        {
            DailyDungeonRules.ProcessCollection(run);
            return;
        }
        MissionObjectiveOutcome objectiveOutcome = MissionObjectiveRules.Step(run, dt);
        if (run.encounter != null && run.encounter.hiddenTarget)
        {
            if (!run.encounter.targetFound) return;
            if (objectiveOutcome == MissionObjectiveOutcome.Completed && run.objectiveType == MissionObjectiveType.ProtectStructure)
            {
                run.objectiveType = MissionObjectiveType.Escape; run.objectiveProgress = 0; run.objectiveTarget = 100;
                run.primaryObjectiveText = GameText.GetSource("tower58.escapeNpc");
                run.lastEvent = run.primaryObjectiveText;
            }
            if (objectiveOutcome != MissionObjectiveOutcome.Failed) return;
        }
        if (objectiveOutcome == MissionObjectiveOutcome.Failed)
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = CampaignEventText.Source("objectiveFailed", null, null, GameText.Arg("objective", MissionObjectiveRules.Name(run.objectiveType)));
            return;
        }
        if (objectiveOutcome == MissionObjectiveOutcome.Completed && !MissionObjectiveRules.RequiresEnemyElimination(run.objectiveType))
        {
            run.lastEvent = CampaignEventText.Source("objectiveWon", null, null, GameText.Arg("objective", MissionObjectiveRules.Name(run.objectiveType)));
            TowerRules.CompleteBattle(run);
            return;
        }
        if (MissionObjectiveRules.RequiresEnemyElimination(run.objectiveType) && !run.enemies.Exists(e => e.hp > 0))
        {
            if (run.wave >= run.totalWaves)
            {
                if (run.isTutorial) TutorialRules.CompleteBattle(run);
                else if (run.isTutorialFirstFloor) TutorialRules.CompleteFirstFloor(run);
                else TowerRules.CompleteBattle(run);
            }
            else
            {
                run.wave++;
                run.intermission = 3;
                foreach (CombatUnit hero in run.heroes) if (hero.hp > 0) hero.hp = Math.Min(hero.maxHp, hero.hp + 8);
                run.lastEvent = CampaignEventText.Source("waveHeal", null, null);
            }
        }
        else if (!MissionObjectiveRules.RequiresEnemyElimination(run.objectiveType) &&
            !run.enemies.Exists(e => e.hp > 0) &&
            (run.reinforcementsRemaining > 0 || MissionObjectiveRules.UsesContinuousPressure(run.objectiveType)))
        {
            if (run.reinforcementsRemaining > 0) run.reinforcementsRemaining--;
            run.wave++;
            run.totalWaves = Math.Max(run.totalWaves, run.wave);
            run.intermission = 3;
            run.enemyBehaviorRevealed = true;
            run.lastEvent = CampaignEventText.Source("reinforcements", null, null);
        }
    }

    public static void Retreat(MissionRun run, bool force = false)
    {
        if (run != null && run.phase == MissionPhase.Active && !DailyDungeonRules.AllowsVoluntaryExit(run) && !force)
        {
            run.lastEvent = CampaignEventText.Source("towerSealed", null, null);
            return;
        }
        if (run != null && run.phase == MissionPhase.Active)
        {
            int carried = 0;
            if (DailyDungeonRules.IsGathering(run) && run.heroes != null)
            {
                foreach (CombatUnit hero in run.heroes)
                {
                    if (hero == null) continue;
                    carried += Math.Max(0, hero.dailyMaterialCarry);
                    hero.dailyMaterialCarry = 0;
                }
                // Only loads that crossed the portal are already in the Master's
                // possession. They survive an early exit; loads still carried in
                // the dungeon are left behind.
                run.materialsCollected = Math.Max(0, run.dailyMaterialDelivered);
            }
            run.phase = MissionPhase.Retreated;
            run.choosingRoute = false;
            run.awaitingRoomChoice = false;
            run.lastEvent = DailyDungeonRules.IsGathering(run) ? CampaignEventText.Source("dailyExit", null, null,
                GameText.Arg("delivered", run.dailyMaterialDelivered), GameText.Arg("event", carried > 0 ?
                    CampaignEventText.Source("cargoLeft", null, null, GameText.Arg("count", carried)) : ".")) :
                CampaignEventText.Source("testExit");
        }
    }

}
