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
}

[Serializable]
public sealed class MissionRun
{
    public int seed, wave = 1;
    public MissionPhase phase;
    public SquadOrder order;
    public SquadFormation formation;
    public string controlledId, selectedEnemyId;
    public float elapsed, intermission;
    public bool settled;
    public bool isTutorial, isTutorialReplay, isTutorialFirstFloor;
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
}

/// Authoritative fixed-step combat. Positions, HP and cooldowns live in the save.
/// The Unity view only reads state and supplies player commands.
public static class MissionSimulation
{
    public static MissionRun Create(IReadOnlyList<HeroInstance> party, int seed, int floor = 1, GameSaveData save = null)
    {
        var run = new MissionRun { seed = seed, floor = Math.Max(1, floor), controlledId = party[0].instanceId,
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
                 string.Equals(skill.displayName, "Fúria de Sobrevivência", StringComparison.CurrentCultureIgnoreCase)));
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
            CargoItemRules.SyncActiveConsumable(unit);
            ApplySquadDuty(unit);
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
        TowerRules.Build(run);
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
            run.lastEvent = hero.trainedRider
                ? hero.name + " assumiu " + mount.mountType + " e controla a montaria com segurança."
                : hero.name + " montou " + mount.mountType + ", mas sem Hipismo seus movimentos e ataques ficaram imprecisos.";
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
        run.lastEvent = "A vila arde. Um inimigo desconhecido bloqueia a única rota de fuga.";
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
        run.lastEvent = "ANDAR 1 • três " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) +
            " básicos bloqueiam a passagem.";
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
        run.lastEvent = "SETOR " + (run.objectiveStage + 1) + "/" + Math.Max(1, run.objectiveStageCount) + " • " +
            MissionObjectiveRules.Briefing(run);
    }

    public static CombatUnit Controlled(MissionRun run) => run.heroes.Find(h => h.id == run.controlledId && h.hp > 0);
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

    public static void Step(MissionRun run, float dt, float moveX, float moveZ, bool attacking, bool skill, bool automaticLeader = false)
    {
        if (run == null || run.phase != MissionPhase.Active || run.choosingRoute || run.awaitingRoomChoice ||
            dt <= 0 || float.IsNaN(dt) || float.IsInfinity(dt)) return;
        dt = Math.Min(dt, 0.05f);
        run.elapsed += dt;
        foreach (CombatUnit hero in run.heroes) Timers(run, hero, dt);
        foreach (CombatUnit enemy in run.enemies) Timers(run, enemy, dt);
        if (!run.heroes.Exists(h => h.hp > 0))
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = "Equipe abatida. Retorne antes que os heróis em estado crítico percam a vida.";
            return;
        }
        CombatUnit leader = Controlled(run);
        if (leader == null)
        {
            leader = run.heroes.Find(h => h.hp > 0);
            run.controlledId = leader.id;
            run.lastEvent = "Controle transferido para " + leader.name + ".";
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
            run.lastEvent = "A equipe obedeceu à ordem de recuo e alcançou a extração.";
            return;
        }
        if (!run.heroes.Exists(h => h.hp > 0))
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = "Equipe abatida. Retorne antes que os heróis em estado crítico percam a vida.";
            return;
        }
        if (DailyDungeonRules.IsGathering(run))
        {
            DailyDungeonRules.ProcessCollection(run);
            return;
        }
        MissionObjectiveOutcome objectiveOutcome = MissionObjectiveRules.Step(run, dt);
        if (objectiveOutcome == MissionObjectiveOutcome.Failed)
        {
            run.phase = MissionPhase.Defeat;
            run.lastEvent = MissionObjectiveRules.Name(run.objectiveType) + " falhou. A equipe foi retirada sob pressão.";
            return;
        }
        if (objectiveOutcome == MissionObjectiveOutcome.Completed && !MissionObjectiveRules.RequiresEnemyElimination(run.objectiveType))
        {
            run.lastEvent = MissionObjectiveRules.Name(run.objectiveType) + " concluída.";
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
                run.lastEvent = "Onda vencida. +8 HP para os ativos; reforços chegando em 3 segundos.";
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
            run.lastEvent = "Sinais hostis confirmados: reforços entrarão em 3 segundos.";
        }
    }

    public static void Retreat(MissionRun run, bool force = false)
    {
        if (run != null && run.phase == MissionPhase.Active && !DailyDungeonRules.AllowsVoluntaryExit(run) && !force)
        {
            run.lastEvent = "A conexão da Torre está selada: a equipe só retorna ao concluir ou cair.";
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
            run.lastEvent = DailyDungeonRules.IsGathering(run) ?
                "Saída confirmada: " + run.dailyMaterialDelivered + " carga(s) já entregues ao portal foram preservadas" +
                (carried > 0 ? "; " + carried + " carga(s) ainda carregadas ficaram na dungeon." : ".") :
                "Saída de teste confirmada. A missão foi encerrada sem conclusão.";
        }
    }

    static void ResolveInternalConflict(MissionRun run, float dt)
    {
        if (run == null || run.heroes == null || run.elapsed < run.nextInternalConflictAt) return;
        run.nextInternalConflictAt = run.elapsed + 3.5f;
        int pulse = (int)(run.elapsed / 3.5f);
        foreach (CombatUnit aggressor in run.heroes)
        {
            if (aggressor == null || aggressor.hp <= 0 || aggressor.nearDeath || aggressor.dead ||
                aggressor.internalHostility < 45 || string.IsNullOrWhiteSpace(aggressor.rivalHeroId)) continue;
            CombatUnit rival = run.heroes.Find(value => value != null && value.id == aggressor.rivalHeroId &&
                value.hp > 0 && !value.nearDeath && !value.dead);
            if (rival == null) continue;
            int pressure = aggressor.internalHostility + Math.Max(0, 65 - (int)aggressor.sanity) +
                (aggressor.mentalState == MentalState.Despair ? 28 : aggressor.mentalState == MentalState.Panic ? 16 : 0);
            int chance = Math.Max(0, Math.Min(38, (pressure - 72) / 3));
            var random = new DeterministicRandom(unchecked(run.seed ^ aggressor.visualSeed * 7919 ^ rival.visualSeed * 3571 ^ pulse * 104729));
            if (random.Range(0, 100) >= chance) continue;

            if (Distance(aggressor, rival) > Math.Max(1.4f, EffectiveRange(run, aggressor)))
            {
                Move(run, aggressor, rival.x, rival.z, dt);
                run.lastEvent = aggressor.name + " perdeu o controle e avançou contra " + rival.name + ".";
                continue;
            }

            if (aggressor.mentalState != MentalState.Fury) aggressor.preFuryMentalState = aggressor.mentalState;
            aggressor.mentalState = MentalState.Fury;
            aggressor.furyRemaining = Math.Max(5f, aggressor.furyRemaining);
            aggressor.friendlyFireAttacks++;
            aggressor.energy = Math.Max(0, aggressor.energy - 7f);
            int before = rival.hp;
            rival.lastFriendlyAttackerName = aggressor.name;
            Hit(run, aggressor, rival, Math.Max(2, aggressor.attack * 115 / 100));
            aggressor.attackCooldown = Math.Max(0.5f, aggressor.attackInterval);
            run.internalConflictOccurred = true;
            run.lastEvent = aggressor.name + " entrou em FÚRIA e atacou " + rival.name +
                " por hostilidade interna (" + Math.Max(0, before - rival.hp) + " dano).";
            break;
        }
    }

    static CombatUnit ChooseAiTarget(MissionRun run, CombatUnit hero, CombatUnit selected, CombatUnit leader)
    {
        if (run.objectiveType == MissionObjectiveType.DestroyTarget && !string.IsNullOrEmpty(run.objectiveTargetId))
        {
            CombatUnit objective = run.enemies.Find(enemy => enemy != null && enemy.id == run.objectiveTargetId && enemy.hp > 0);
            if (objective != null && (hero == leader || ObeysOrder(hero, leader))) return objective;
        }
        if (run.order == SquadOrder.Focus && selected != null && (hero == leader || hero.discipline >= 35)) return selected;
        if (hero.tactic == HeroTactic.Opportunist)
        {
            CombatUnit weakest = null;
            foreach (CombatUnit enemy in run.enemies)
                if (enemy.hp > 0 && (weakest == null || (float)enemy.hp / enemy.maxHp < (float)weakest.hp / weakest.maxHp)) weakest = enemy;
            if (weakest != null) return weakest;
        }
        if (hero.tactic == HeroTactic.Supportive)
        {
            CombatUnit hurt = null;
            foreach (CombatUnit ally in run.heroes)
                if (ally.hp > 0 && ally.hp < ally.maxHp && (hurt == null || (float)ally.hp / ally.maxHp < (float)hurt.hp / hurt.maxHp)) hurt = ally;
            if (hurt != null)
            {
                CombatUnit threat = Nearest(hurt, run.enemies);
                if (threat != null) return threat;
            }
        }
        if (hero.tactic == HeroTactic.Defensive && run.order != SquadOrder.Advance)
        {
            CombatUnit threat = Nearest(leader, run.enemies);
            if (threat != null) return threat;
        }
        return Nearest(hero, run.enemies);
    }

    static float AiRangeFactor(CombatUnit hero, CombatUnit leader)
    {
        int command = leader == null ? 0 : leader.leadership / 8;
        int confidence = hero.courage + hero.discipline / 2 + Math.Min(20, hero.missionExperience * 2) + command;
        if (hero.temperament == HeroTemperament.Cautious || hero.tactic == HeroTactic.Defensive)
            return confidence < 80 ? 1.08f : 0.98f;
        if (hero.temperament == HeroTemperament.Brave || hero.temperament == HeroTemperament.Ruthless || hero.tactic == HeroTactic.Aggressive)
            return confidence > 80 ? 0.68f : 0.78f;
        if (hero.role == HeroRole.Support) return 1.12f;
        return confidence > 105 ? 0.80f : 0.90f;
    }

    static bool ShouldWithdraw(CombatUnit hero, CombatUnit leader)
    {
        if (hero == null || leader == null || hero == leader || hero.role == HeroRole.Guardian || hero.maxHp <= 0) return false;
        int hpPercent = hero.hp * 100 / hero.maxHp;
        int threshold = hero.temperament == HeroTemperament.Cautious ? 48 : hero.courage < 40 ? 38 : 22;
        if (hero.morale < 35) threshold += 14;
        if (hero.fatigue >= 70) threshold += 10;
        if (leader.leadership >= 70) threshold -= 8;
        if (hero.temperament == HeroTemperament.Brave || hero.temperament == HeroTemperament.Ruthless) threshold -= 12;
        return hpPercent <= threshold;
    }

    static bool ObeysOrder(CombatUnit hero, CombatUnit leader)
    {
        if (hero == null || leader == null || hero == leader) return true;
        int command = hero.discipline + leader.leadership / 2 + hero.missionExperience * 2 +
            (hero.followingLeaderOverMaster ? leader.leadership / 3 : hero.masterApproval / 4) +
            hero.summoningAcceptance / 4 + hero.starGrade * 3;
        if (hero.temperament == HeroTemperament.Rebellious) command -= 18;
        return command >= 58;
    }

    static void UpdateDisobedience(MissionRun run, CombatUnit hero, CombatUnit leader)
    {
        if (run == null || hero == null || leader == null || hero == leader || hero.refusalTime > 0 ||
            run.elapsed < hero.nextObedienceCheck) return;
        hero.nextObedienceCheck = run.elapsed + 6f;
        int obedience = hero.discipline + (hero.followingLeaderOverMaster ? leader.leadership : hero.masterApproval / 2) + hero.summoningAcceptance / 2 +
            leader.leadership / 2 + hero.missionExperience * 3 + hero.starGrade * 8;
        if (hero.temperament == HeroTemperament.Rebellious) obedience -= 24;
        int refusalChance = Math.Max(0, Math.Min(45, 34 - obedience / 5 + (hero.starGrade <= 1 ? 14 : 0)));
        int window = (int)(run.elapsed / 6f);
        var random = new DeterministicRandom(unchecked(run.seed ^ hero.visualSeed ^ window * 104729 ^ (int)run.order * 7919));
        if (random.Range(0, 100) >= refusalChance) return;
        hero.refusalTime = 2.5f + random.Range(0, 21) / 10f;
        hero.disobedienceCount++;
        run.lastEvent = hero.name + " recusou a ordem de " + OrderName(run.order) +
            " e deixou os demais assumirem a linha de frente.";
    }

    static bool AllLivingHeroesNear(MissionRun run, float x, float z, float radius)
    {
        bool found = false;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            found = true;
            float dx = hero.x - x, dz = hero.z - z;
            if (dx * dx + dz * dz > radius * radius) return false;
        }
        return found;
    }

    static CombatUnit ChooseEnemyTarget(MissionRun run, CombatUnit enemy)
    {
        if (run != null && (run.enemyOrder == SquadOrder.Focus || enemy != null && enemy.enemyCommander))
        {
            CombatUnit ordered = run.heroes.Find(hero => hero != null && hero.hp > 0 && hero.id == run.enemyFocusTargetId);
            if (ordered != null) return ordered;
        }
        CombatUnit target = null;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            if (target == null) { target = hero; continue; }
            if (enemy.tacticsLevel >= 3)
            {
                bool heroPriority = hero.role == HeroRole.Support || hero.role == HeroRole.Arcanist;
                bool targetPriority = target.role == HeroRole.Support || target.role == HeroRole.Arcanist;
                if (heroPriority && !targetPriority) { target = hero; continue; }
                if (heroPriority == targetPriority && (float)hero.hp / Math.Max(1, hero.maxHp) < (float)target.hp / Math.Max(1, target.maxHp))
                { target = hero; continue; }
            }
            switch (run.enemyArchetype)
            {
                case WorldEnemyArchetype.Wolves:
                case WorldEnemyArchetype.Bandits:
                case WorldEnemyArchetype.Kobolds:
                    if ((float)hero.hp / Math.Max(1, hero.maxHp) < (float)target.hp / Math.Max(1, target.maxHp)) target = hero;
                    break;
                case WorldEnemyArchetype.Orcs:
                    if (hero.maxHp > target.maxHp) target = hero;
                    break;
                case WorldEnemyArchetype.Cultists:
                    if (hero.focus > target.focus) target = hero;
                    break;
                case WorldEnemyArchetype.Harpies:
                    if (hero.defense < target.defense) target = hero;
                    break;
                default:
                    if (Distance(enemy, hero) < Distance(enemy, target)) target = hero;
                    break;
            }
        }
        return target;
    }

    static void ReviewEnemyCommand(MissionRun run)
    {
        if (run == null || run.floor < 15 || run.elapsed < run.nextEnemyCommandAt) return;
        CombatUnit commander = run.enemies.Find(enemy => enemy != null && enemy.hp > 0 && enemy.enemyCommander);
        if (commander == null)
        {
            run.enemyLeaderId = null;
            run.enemyFocusTargetId = null;
            run.enemyOrder = SquadOrder.Advance;
            return;
        }
        run.enemyLeaderId = commander.id;
        run.nextEnemyCommandAt = run.elapsed + Math.Max(4.5f, 9f - commander.tacticsLevel * 0.45f);
        var random = new DeterministicRandom(unchecked(run.seed ^ commander.visualSeed ^ (int)(run.elapsed / 4f) * 104729));
        int choice = random.Range(0, commander.tacticsLevel >= 4 ? 4 : 3);
        run.enemyOrder = choice == 0 ? SquadOrder.Focus : choice == 1 ? SquadOrder.DefendPosition :
            choice == 2 ? SquadOrder.SplitTeams : SquadOrder.Advance;
        CombatUnit focus = null;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            int priority = (hero.role == HeroRole.Support || hero.role == HeroRole.Arcanist ? 10000 : 0) - hero.hp;
            int currentPriority = focus == null ? int.MinValue :
                (focus.role == HeroRole.Support || focus.role == HeroRole.Arcanist ? 10000 : 0) - focus.hp;
            if (focus == null || priority > currentPriority) focus = hero;
        }
        run.enemyFocusTargetId = focus == null ? null : focus.id;
        run.lastEvent = commander.name + " ordenou " + OrderName(run.enemyOrder) +
            (run.enemyOrder == SquadOrder.Focus && focus != null ? " contra " + focus.name : "") + ".";
    }

    static void Timers(MissionRun run, CombatUnit unit, float dt)
    {
        if (unit == null || unit.dead) return;
        unit.attackCooldown = Math.Max(0, unit.attackCooldown - dt);
        unit.skillCooldown = Math.Max(0, unit.skillCooldown - dt);
        unit.guardTime = Math.Max(0, unit.guardTime - dt);
        unit.flash = Math.Max(0, unit.flash - dt);
        unit.attackEffect = Math.Max(0, unit.attackEffect - dt);
        unit.refusalTime = Math.Max(0, unit.refusalTime - dt);
        if (unit.furyRemaining > 0)
        {
            unit.furyRemaining = Math.Max(0, unit.furyRemaining - dt);
            if (unit.furyRemaining <= 0 && unit.mentalState == MentalState.Fury)
                unit.mentalState = unit.preFuryMentalState;
        }
        if (unit.berserkActive)
        {
            unit.berserkRemaining = Math.Max(0, unit.berserkRemaining - dt);
            if (unit.berserkRemaining <= 0)
            {
                unit.berserkActive = false;
                unit.berserkCrashRemaining = Math.Max(1f, unit.berserkCrashSeconds);
                run.lastEvent = unit.name + " saiu do Berserk e sofreu exaustão temporária.";
            }
        }
        else unit.berserkCrashRemaining = Math.Max(0, unit.berserkCrashRemaining - dt);
        if (!unit.enemy && unit.maxMana > 0) unit.mana = Math.Min(unit.maxMana, unit.mana + dt * (1.5f + unit.focus * 0.025f));
        if (!unit.enemy && unit.maxEnergy > 0 && !unit.nearDeath)
            unit.energy = Math.Min(unit.maxEnergy, unit.energy + dt * 3.2f);
        if (!unit.enemy && !string.IsNullOrWhiteSpace(unit.consumableId))
            TryUseEquippedConsumable(run, unit);
        if (!unit.enemy && unit.armorSpecialEffectId == "regeneration" && unit.hp > 0 && unit.hp < unit.maxHp)
        {
            unit.specialEffectPulse += dt;
            if (unit.specialEffectPulse >= 4f)
            { unit.specialEffectPulse -= 4f; unit.hp = Math.Min(unit.maxHp, unit.hp + Math.Max(1, unit.armorSpecialEffectPower)); }
        }
        if (unit.nearDeath)
        {
            unit.bleedOutTime = Math.Max(0, unit.bleedOutTime - dt);
            if (unit.bleedOutTime <= 0)
            {
                unit.dead = true;
                unit.nearDeath = false;
                unit.bleeding = false;
                run.lastEvent = unit.name + " morreu enquanto sua vida se esvaía.";
            }
            return;
        }
        if (unit.bleeding && unit.hp > 0)
        {
            unit.bleedPulse += dt;
            if (unit.bleedPulse >= 1f)
            {
                unit.bleedPulse -= 1f;
                unit.hp = Math.Max(0, unit.hp - Math.Max(1, unit.maxHp / 100));
                if (unit.hp <= 0)
                {
                    if (unit.enemy) { unit.dead = true; run.lastEvent = unit.name + " sucumbiu à hemorragia."; }
                    else EnterNearDeath(run, unit, 0);
                }
            }
        }
        if (!unit.enemy && unit.hasBerserk && !unit.berserkActive && unit.berserkCrashRemaining <= 0 &&
            unit.berserkActivations == 0 && unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 35 && unit.sanity > 8)
        {
            unit.berserkActive = true;
            unit.berserkActivations++;
            unit.berserkRemaining = Math.Max(3f, unit.berserkDurationSeconds);
            run.lastEvent = unit.name + " entrou em Berserk por " + unit.berserkRemaining.ToString("0") + "s.";
        }
    }

    static void TryUseEquippedConsumable(MissionRun run, CombatUnit unit)
    {
        MissionConsumableState carried = CargoItemRules.ActiveConsumable(unit);
        if (carried != null && !ShouldUseConsumable(unit, carried.type) && unit.carriedConsumables != null)
        {
            carried = unit.carriedConsumables.Find(item => item != null && !item.used && !item.broken && ShouldUseConsumable(unit, item.type));
            if (carried != null) CargoItemRules.ActivateConsumable(unit, carried);
        }
        if (carried == null || !ShouldUseConsumable(unit, carried.type)) return;
        if (carried != null && CargoItemRules.BreaksDuringHandling(run, unit, carried))
        {
            carried.broken = true;
            run.lastEvent = unit.name + " quebrou acidentalmente " + carried.displayName + " durante o manuseio.";
            CargoItemRules.SyncActiveConsumable(unit);
            return;
        }
        unit.consumableUsed = true;
        if (carried != null) carried.used = true;
        int potency = Math.Max(1, unit.consumablePotency);
        switch (unit.consumableType)
        {
            case PotionType.Healing: unit.hp = Math.Min(unit.maxHp, unit.hp + potency); break;
            case PotionType.Mana: unit.mana = Math.Min(unit.maxMana, unit.mana + potency); break;
            case PotionType.Energy: unit.energy = Math.Min(unit.maxEnergy, unit.energy + potency); break;
            case PotionType.Composure: unit.sanity = Math.Min(unit.maxSanity, unit.sanity + potency); break;
            case PotionType.FireResistance:
            case PotionType.PainResistance: unit.guardTime = Math.Max(unit.guardTime, Math.Max(4f, unit.consumableDuration)); break;
        }
        run.lastEvent = unit.name + " usou " + MagicFacilityRules.PotionName(unit.consumableType) + ".";
        CargoItemRules.SyncActiveConsumable(unit);
    }

    static bool ShouldUseConsumable(CombatUnit unit, PotionType type)
    {
        return type == PotionType.Healing ? unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 42 :
            type == PotionType.Mana ? unit.maxMana > 0 && unit.mana / unit.maxMana <= 0.28f :
            type == PotionType.Energy ? unit.maxEnergy > 0 && unit.energy / unit.maxEnergy <= 0.25f :
            type == PotionType.Composure ? unit.sanity <= 45f : unit.damageTaken > 0;
    }

    static void BasicAttack(MissionRun run, CombatUnit attacker, CombatUnit target)
    {
        if (target == null || target.hp <= 0 || attacker.attackCooldown > 0 || Distance(attacker, target) > EffectiveRange(run, attacker) ||
            !attacker.enemy && attacker.energy < 4f) return;
        if (!attacker.enemy) attacker.energy = Math.Max(0, attacker.energy - 4f);
        Hit(run, attacker, target, attacker.attack);
        if (!attacker.enemy)
        {
            attacker.weaponPracticeActions++;
            if (attacker.berserkActive) attacker.sanity = Math.Max(0, attacker.sanity - 3f);
            WearWeapon(run, attacker);
        }
        attacker.attackCooldown = attacker.attackInterval;
    }

    static void UseSkill(MissionRun run, CombatUnit caster, CombatUnit target)
    {
        float manaCost = caster.abilityResource == SkillResourceType.Mana ? Math.Max(1, caster.abilityManaCost) : 0f;
        if (caster.skillCooldown > 0 || !caster.hasAbility || caster.mana < manaCost || !caster.enemy && caster.energy < 10f) return;
        if (caster.role == HeroRole.Support)
        {
            CombatUnit patient = null;
            foreach (CombatUnit hero in run.heroes)
                if (hero.hp > 0 && hero.hp < hero.maxHp && Distance(caster, hero) <= 6 &&
                    (patient == null || (float)hero.hp / hero.maxHp < (float)patient.hp / patient.maxHp)) patient = hero;
            if (patient == null) return;
            int healing = 15 + caster.focus;
            int before = patient.hp;
            patient.hp = Math.Min(patient.maxHp, patient.hp + healing);
            caster.healingDone += patient.hp - before;
            caster.lastTargetId = patient.id;
            caster.attackEffect = 0.3f;
            run.lastEvent = caster.name + " socorreu " + patient.name + ".";
        }
        else if (caster.role == HeroRole.Guardian)
        {
            if (target == null || Distance(caster, target) > 4) return;
            foreach (CombatUnit hero in run.heroes) if (hero.hp > 0 && Distance(caster, hero) <= 4) hero.guardTime = 4;
            run.lastEvent = caster.name + " protegeu aliados próximos por 4 segundos.";
        }
        else
        {
            float range = caster.role == HeroRole.Ranger || caster.role == HeroRole.Arcanist ? 7 : 2.8f;
            if (target == null || target.hp <= 0 || Distance(caster, target) > range) return;
            int damage = caster.attack * 2 + caster.focus / 2;
            if (caster.role == HeroRole.Arcanist || caster.role == HeroRole.Vanguard)
            {
                foreach (CombatUnit enemy in run.enemies)
                    if (enemy.hp > 0 && Distance(target, enemy) <= 2.7f) Hit(run, caster, enemy, damage);
            }
            else Hit(run, caster, target, damage);
            run.lastEvent = caster.name + " usou " + (string.IsNullOrWhiteSpace(caster.abilityName) ? SkillName(caster.role) : caster.abilityName) + ".";
        }
        caster.skillCooldown = Math.Max(2f, caster.abilityCooldownSeconds > 0 ? caster.abilityCooldownSeconds :
            run.order == SquadOrder.UseSkills ? 6 : 8);
        caster.mana = Math.Max(0, caster.mana - manaCost);
        if (!caster.enemy) caster.energy = Math.Max(0, caster.energy - 10f);
    }

    static void Hit(MissionRun run, CombatUnit attacker, CombatUnit victim, int power)
    {
        if (victim.hp <= 0) return;
        if (attacker.specialEffectId == "flame" || attacker.specialEffectId == "frost" || attacker.specialEffectId == "lightning")
            power += Math.Max(1, attacker.specialEffectPower);
        power = ModifiedPower(run, attacker, power);
        int defense = victim.defense + BattlefieldRules.DefenseBonus(run.battlefield);
        if (attacker.elevation > victim.elevation + 0.55f) power = power * 115 / 100;
        else if (victim.elevation > attacker.elevation + 0.55f) power = power * 88 / 100;
        // A damaged/old checkpoint could temporarily restore defense before the
        // derived attack values, reducing every hit to one until a reload. Keep a
        // proportional floor so both sides always deal meaningful damage while
        // armor and guarding continue to matter.
        int minimumDamage = Math.Max(2, power / 6);
        int damage = Math.Max(minimumDamage, power - defense * 3 / 5);
        ResolveVitalPoint(run, attacker, victim, ref damage);
        if (victim.guardTime > 0) damage = Math.Max(1, damage / 2);
        int before = victim.hp;
        victim.hp = Math.Max(0, victim.hp - damage);
        attacker.damageDealt += damage;
        victim.damageTaken += damage;
        if (!victim.enemy)
        {
            float sanityLoss = Math.Max(1f, damage * 8f / Math.Max(1, victim.maxHp));
            if (victim.hasComposure) sanityLoss *= 0.52f;
            if (victim.hasColdBlood) sanityLoss *= 0.72f;
            victim.sanity = Math.Max(victim.hasMentalAnchor && victim.hp > 0 ? 12f : 0f, victim.sanity - sanityLoss);
        }
        victim.injuryHitCount++;
        MissionConsumableState shattered = CargoItemRules.TryBreakFromImpact(run, victim, damage);
        if (shattered != null) run.lastEvent = victim.name + " sofreu um impacto e " + shattered.displayName + " se quebrou na carga.";
        victim.flash = 0.16f;
        attacker.attackEffect = 0.18f;
        attacker.lastTargetId = victim.id;
        if (attacker.specialEffectId == "vampiric" && !attacker.enemy)
            attacker.hp = Math.Min(attacker.maxHp, attacker.hp + Math.Max(1, damage / 5));
        if (attacker.specialEffectId == "lightning" && !attacker.enemy)
        {
            CombatUnit chained = null;
            foreach (CombatUnit candidate in run.enemies)
                if (candidate != null && candidate != victim && candidate.hp > 0 && Distance(candidate, victim) <= 3.2f)
                { chained = candidate; break; }
            if (chained != null)
            {
                int chainDamage = Math.Max(2, attacker.specialEffectPower);
                chained.hp = Math.Max(0, chained.hp - chainDamage);
                attacker.damageDealt += chainDamage;
                if (chained.hp == 0) attacker.kills++;
            }
        }
        if (victim.hp > 0)
        {
            TryApplyCombatInjury(run, victim, damage);
            TryApplyBleeding(run, victim, damage);
        }
        if (victim.hp == 0)
        {
            attacker.kills++;
            if (victim.enemy)
            {
                DropMount(run, victim);
                run.lastEvent = victim.name + " foi derrotado.";
                if (DailyDungeonRules.IsGathering(run) && !attacker.enemy)
                {
                    attacker.huntingActions++;
                    run.meatCollected += 1;
                }
            }
            else EnterNearDeath(run, victim, Math.Max(0, damage - before));
        }
    }

    static void ResolveVitalPoint(MissionRun run, CombatUnit attacker, CombatUnit victim, ref int damage)
    {
        int seed = unchecked(run.seed ^ attacker.visualSeed * 31 ^ victim.visualSeed * 131 ^ victim.injuryHitCount * 8191);
        var random = new DeterministicRandom(seed);
        int region = random.Range(0, 100);
        victim.lastVitalPoint = region < 9 ? VitalPoint.Head : region < 54 ? VitalPoint.Torso : region < 66 ? VitalPoint.LeftArm :
            region < 78 ? VitalPoint.RightArm : region < 89 ? VitalPoint.LeftLeg : VitalPoint.RightLeg;
        int criticalChance = Math.Min(26, 5 + Math.Max(0, attacker.level - victim.level) + attacker.tacticsLevel * 2);
        victim.vitalStrike = damage >= Math.Max(4, victim.maxHp / 18) && random.Range(0, 100) < criticalChance;
        if (victim.vitalStrike)
        {
            damage = damage * (victim.lastVitalPoint == VitalPoint.Head ? 160 :
                victim.lastVitalPoint == VitalPoint.Torso ? 140 : 122) / 100;
            victim.vitalDamage += damage;
        }
    }

    public static float Distance(CombatUnit a, CombatUnit b)
    { float x = a.x - b.x, z = a.z - b.z; return (float)Math.Sqrt(x * x + z * z); }

    static CombatUnit Nearest(CombatUnit origin, List<CombatUnit> candidates)
    {
        CombatUnit result = null;
        float closest = float.MaxValue;
        foreach (CombatUnit unit in candidates)
        {
            if (unit.hp <= 0) continue;
            float distance = Distance(origin, unit);
            if (distance < closest) { closest = distance; result = unit; }
        }
        return result;
    }

    static void Move(MissionRun run, CombatUnit unit, float x, float z, float dt)
    {
        if (unit == null || unit.dead || unit.nearDeath || !unit.enemy && unit.energy <= 0.5f) return;
        float steeringX, steeringZ;
        if (TacticalNavMeshRuntime.TrySteer(unit == null ? null : unit.id, unit.x, unit.z, x, z, out steeringX, out steeringZ))
        {
            x = steeringX;
            z = steeringZ;
        }
        float dx = x - unit.x, dz = z - unit.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        if (distance < 0.03f) return;
        float injurySpeed = unit.combatInjury == CombatInjury.SeveredLeg ? 0.45f : unit.combatInjury == CombatInjury.InternalBleeding ? 0.8f : 1f;
        int missionFatigue = Math.Min(95, unit.fatigue + (int)(run.elapsed / 4f));
        float fatigueSpeed = missionFatigue >= 80 ? 0.72f : missionFatigue >= 55 ? 0.87f : 1f;
        float energySpeed = unit.enemy || unit.maxEnergy <= 0 ? 1f : unit.energy < 20f ? 0.58f : unit.energy < 45f ? 0.82f : 1f;
        float mountSpeed = !unit.mounted ? 1f : unit.trainedRider || unit.enemy ? 1.42f : 0.82f;
        float step = Math.Min(distance, unit.speed * injurySpeed * fatigueSpeed * energySpeed * mountSpeed * BattlefieldRules.SpeedMultiplier(run.battlefield) * dt);
        unit.x = Clamp(unit.x + dx / distance * step, -MapHalfWidth(run), MapHalfWidth(run));
        unit.z = Clamp(unit.z + dz / distance * step, -MapHalfDepth(run), MapHalfDepth(run));
        UpdateElevation(run, unit);
        if (!unit.enemy) unit.energy = Math.Max(0, unit.energy - dt * (unit.mounted && !unit.trainedRider ? 3.4f : 2.4f));
    }

    static void UpdateElevation(MissionRun run, CombatUnit unit)
    {
        unit.elevation = 0;
        if (run == null || run.tacticalObstacles == null) return;
        foreach (TacticalObstacleState obstacle in run.tacticalObstacles)
        {
            if (obstacle == null || obstacle.kind != 4) continue;
            if (Math.Abs(unit.x - obstacle.x) <= obstacle.width * 0.43f &&
                Math.Abs(unit.z - obstacle.z) <= obstacle.depth * 0.43f)
            { unit.elevation = Math.Max(unit.elevation, obstacle.height); }
        }
    }

    static void MoveToCombatRange(MissionRun run, CombatUnit unit, CombatUnit target, float desiredRange, float dt)
    {
        if (unit == null || target == null) return;
        float dx = unit.x - target.x, dz = unit.z - target.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        if (distance < 0.01f) { dx = unit.enemy ? -1f : 1f; dz = 0; distance = 1f; }
        // Cautious/support AI may prefer distance, but must still stop inside
        // its actual attack reach. Visibility and injuries affect that reach.
        desiredRange = Math.Min(desiredRange, EffectiveRange(run, unit) * 0.95f);
        float standOff = Math.Max(1.05f, desiredRange * 0.82f);
        float destinationX = target.x + dx / distance * standOff;
        float destinationZ = target.z + dz / distance * standOff;
        if (distance > desiredRange * 0.95f || desiredRange > 2.5f && distance < standOff * 0.68f)
            Move(run, unit, destinationX, destinationZ, dt);
    }

    static void FormationPosition(SquadFormation formation, CombatUnit unit, int index, int count, out float x, out float z)
    {
        DutyFormationOffset(formation, unit, index, count, out x, out z);
        z -= 4f;
    }

    static void DutyFormationOffset(SquadFormation formation, CombatUnit unit, int index, int count, out float x, out float z)
    {
        FormationOffset(formation, index, count, out x, out z);
        if (unit == null) return;
        switch (unit.squadDuty)
        {
            case HeroSquadDuty.Vanguard: z += 1.15f; break;
            case HeroSquadDuty.Defender: z += 0.70f; x *= 0.72f; break;
            case HeroSquadDuty.Striker: z += 0.20f; x *= 1.15f; break;
            case HeroSquadDuty.Ranged: z -= 2.10f; x *= 1.25f; break;
            case HeroSquadDuty.Controller: z -= 1.70f; break;
            case HeroSquadDuty.Support: z -= 2.35f; x *= 0.82f; break;
            case HeroSquadDuty.Scout: z -= 0.55f; x = x == 0 ? (index % 2 == 0 ? -3.4f : 3.4f) : x * 1.55f; break;
        }
    }

    static void FormationOffset(SquadFormation formation, int index, int count, out float x, out float z)
    {
        float center = index - (count - 1) * 0.5f;
        x = center * 2.45f;
        z = 0;
        if (formation == SquadFormation.Wedge) z = -Math.Abs(center) * 1.15f;
        else if (formation == SquadFormation.Defensive) { x = center * 1.35f; z = index == 0 ? 0.8f : -0.6f; }
        else if (formation == SquadFormation.Split) { x = index % 2 == 0 ? -3.6f - index * 0.35f : 3.6f + index * 0.35f; z = index % 3 * -0.55f; }
    }

    static float Clamp(float value, float min, float max) => Math.Max(min, Math.Min(max, value));

    public static float MapHalfWidth(MissionRun run) => run != null && run.openWorld && run.mapHalfWidth > 0 ? run.mapHalfWidth : 10f;
    public static float MapHalfDepth(MissionRun run) => run != null && run.openWorld && run.mapHalfDepth > 0 ? run.mapHalfDepth : 7f;
    static float ExtractionX(MissionRun run) => run != null && run.openWorld ? run.extractionX : 0f;
    static float ExtractionZ(MissionRun run) => run != null && run.openWorld ? run.extractionZ : -6.2f;

    static float EffectiveRange(MissionRun run, CombatUnit unit)
    {
        float reach = unit.weaponBroken && unit.fightingUnarmed ? 1.10f :
            unit.weaponBroken ? Math.Min(1.25f, unit.range) : unit.range;
        // Smoke limits aiming at distant targets, not the length of a blade.
        // The former 66% tutorial multiplier made a 1.5m sword reach 0.99m,
        // while collision separation kept opponents at least 1.05m apart.
        if (reach > 2.8f)
            reach *= (unit.combatInjury == CombatInjury.LostEye ? 0.72f : 1f) *
                Math.Max(0.5f, Math.Min(1f, run.visibilityPercent <= 0 ? 1f : run.visibilityPercent / 100f));
        return Math.Max(1.10f, reach * BattlefieldRules.RangeMultiplier(run.battlefield, unit) *
            (unit.elevation > 0.5f ? 1.12f : 1f));
    }

    static void MoveDailyCollector(MissionRun run, CombatUnit unit, float dt)
    {
        if (run == null || unit == null || unit.hp <= 0) return;
        if (unit.dailyMaterialCarry > 0)
        {
            Move(run, unit, run.extractionX, run.extractionZ, dt);
            return;
        }
        DailyResourceState resource = DailyDungeonRules.NearestAvailable(run, unit);
        if (resource != null) Move(run, unit, resource.x, resource.z, dt);
    }

    static int ModifiedPower(MissionRun run, CombatUnit unit, int power)
    {
        int injuryPercent = unit.combatInjury == CombatInjury.SeveredArm ? 55 :
            unit.combatInjury == CombatInjury.CrushedHand ? 70 : unit.combatInjury == CombatInjury.InternalBleeding ? 80 : 100;
        if (unit.hasPainResistance && injuryPercent < 100) injuryPercent = Math.Min(100, injuryPercent + 14);
        int missionFatigue = Math.Min(95, unit.fatigue + (int)(run.elapsed / 4f));
        int fatiguePercent = missionFatigue >= 80 ? 72 : missionFatigue >= 55 ? 88 : 100;
        int moralePercent = unit.enemy ? 100 : Math.Max(75, Math.Min(110, 80 + unit.morale / 3));
        int compatibilityPercent = unit.enemy ? 100 : Math.Max(90, Math.Min(105, 90 + unit.compatibility / 7));
        int energyPercent = unit.enemy || unit.maxEnergy <= 0 ? 100 : unit.energy < 15f ? 55 : unit.energy < 40f ? 78 : 100;
        int conditionPercent = unit.enemy ? 100 : unit.weaponBroken ? (unit.fightingUnarmed ? 48 : 61) :
            Math.Max(58, 70 + unit.weaponSharpness / 4 - unit.weaponRust / 5);
        int sanityPercent = unit.enemy || unit.maxSanity <= 0 ? 100 : unit.sanity < 20 ? 78 : 100;
        int berserkPercent = unit.berserkActive ? 135 : unit.mentalState == MentalState.Fury ? 125 : 100;
        int crashPercent = unit.berserkCrashRemaining > 0 ? Math.Max(35, 100 - Math.Max(1, unit.berserkCrashPenaltyPercent)) : 100;
        int crisisPercent = !unit.enemy && unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 35 ?
            (unit.hasPainFocus ? 116 : unit.hasSurvivalInstinct ? 110 : unit.hasDetermination ? 106 : 100) : 100;
        int mountPercent = !unit.mounted ? 100 : unit.enemy || unit.trainedRider ? 112 :
            Math.Max(45, 100 - Math.Max(1, unit.mountControlPenaltyPercent));
        // Round once. Integer division at every modifier disproportionately
        // erased the small attacks of starting heroes and enemies.
        double scaled = power * (injuryPercent / 100d) * (fatiguePercent / 100d) * (moralePercent / 100d) *
            (compatibilityPercent / 100d) * (energyPercent / 100d) * (conditionPercent / 100d) * (sanityPercent / 100d) *
            (berserkPercent / 100d) * (crashPercent / 100d) * (crisisPercent / 100d) * (mountPercent / 100d) *
            (BattlefieldRules.AttackPercent(run.battlefield, unit) / 100d);
        return Math.Max(1, (int)Math.Round(scaled, MidpointRounding.AwayFromZero));
    }

    static void ApplySquadDuty(CombatUnit unit)
    {
        if (unit == null) return;
        switch (unit.squadDuty)
        {
            case HeroSquadDuty.Defender: unit.defense += 2; unit.maxHp += 5; unit.hp += 5; break;
            case HeroSquadDuty.Striker: unit.attack += 2; break;
            case HeroSquadDuty.Support: unit.focus += 2; unit.maxMana += 8; unit.mana += 8; break;
            case HeroSquadDuty.Scout: unit.speed += 0.25f; unit.range += 0.35f; break;
            case HeroSquadDuty.Ranged: unit.range += 1.15f; unit.focus += 1; break;
            case HeroSquadDuty.Controller: unit.focus += 3; unit.maxMana += 5; unit.mana += 5; break;
            default: unit.attack++; unit.maxHp += 3; unit.hp += 3; break;
        }
    }

    static void WearWeapon(MissionRun run, CombatUnit unit)
    {
        if (unit == null || unit.enemy || unit.weaponBroken) return;
        int rankProtection = Math.Max(0, Math.Min(6, (int)unit.equipmentRank));
        int interval = 4 + rankProtection;
        if (unit.weaponPracticeActions % interval == 0) unit.weaponDurability = Math.Max(0, unit.weaponDurability - 1);
        if (unit.weaponPracticeActions % 7 == 0 && unit.weapon != HeroWeapon.Staff)
            unit.weaponSharpness = Math.Max(0, unit.weaponSharpness - 1);
        if ((run.battlefield == BattlefieldType.FrozenPass || run.battlefield == BattlefieldType.BurningVillage) &&
            unit.weaponPracticeActions % 11 == 0) unit.weaponRust = Math.Min(100, unit.weaponRust + 1);
        if (unit.weaponDurability > 0) return;
        unit.weaponBroken = true;
        if (!string.IsNullOrWhiteSpace(unit.storedSecondaryEquipmentId) && unit.storedSecondaryWeapon != HeroWeapon.None &&
            unit.storedSecondaryDurability > 0)
        {
            unit.brokenPrimaryEquipmentId = unit.mainEquipmentId;
            unit.mainEquipmentId = unit.storedSecondaryEquipmentId;
            unit.weapon = unit.storedSecondaryWeapon;
            unit.equipmentRank = unit.storedSecondaryRank;
            unit.weaponDurability = unit.storedSecondaryDurability;
            unit.weaponMaxDurability = unit.storedSecondaryMaxDurability;
            unit.weaponSharpness = unit.storedSecondarySharpness;
            unit.weaponRust = unit.storedSecondaryRust;
            unit.range = WeaponRange(unit.weapon);
            unit.weaponBroken = false;
            unit.fightingUnarmed = false;
            unit.secondaryWeaponDrawn = true;
            run.lastEvent = unit.name + " teve a arma principal quebrada e sacou " + CampaignRules.WeaponName(unit.weapon) + " da reserva.";
            return;
        }
        var random = new DeterministicRandom(unchecked(run.seed ^ unit.visualSeed ^ unit.weaponPracticeActions * 48611));
        unit.fightingUnarmed = random.Range(0, 100) < 48;
        run.lastEvent = unit.name + " teve a arma quebrada e " + (unit.fightingUnarmed ?
            "passou a lutar desarmado provisoriamente." : "continua usando os restos da arma com alcance e eficiência reduzidos.");
    }

    static float WeaponRange(HeroWeapon weapon)
    {
        HeroWeapon visual = EquipmentTaxonomyRules.VisualRepresentative(weapon);
        if (weapon == HeroWeapon.Longbow) return 9f;
        if (weapon == HeroWeapon.Musket || weapon == HeroWeapon.Rifle) return 10.5f;
        if (weapon == HeroWeapon.Pistol || weapon == HeroWeapon.Chakram || weapon == HeroWeapon.Wand) return 5.8f;
        if (weapon == HeroWeapon.Pike) return 3.5f;
        weapon = visual;
        switch (weapon)
        {
            case HeroWeapon.Bow: return 7.2f;
            case HeroWeapon.Crossbow: return 8.0f;
            case HeroWeapon.Staff: return 6.4f;
            case HeroWeapon.Spear: return 2.5f;
            case HeroWeapon.ShortSpear: return 2.05f;
            case HeroWeapon.Dagger:
            case HeroWeapon.ShortSword: return 1.35f;
            default: return 1.75f;
        }
    }

    public static void ApplyPriorKnowledge(MissionRun run)
    {
        if (run == null || !run.replayingFloor) return;
        int bit = 1 << Math.Max(0, Math.Min(30, run.objectiveStage));
        if ((run.priorKnownConditionMask & bit) != 0) run.missionConditionRevealed = true;
        if ((run.priorKnownEnemyMask & bit) != 0) run.enemyBehaviorRevealed = true;
        if (run.missionConditionRevealed) run.discoveredConditionMask |= bit;
        if (run.enemyBehaviorRevealed) run.discoveredEnemyMask |= bit;
        run.briefingAcknowledged = false;
    }

    static void TryApplyBleeding(MissionRun run, CombatUnit victim, int damage)
    {
        if (victim == null || victim.bleeding || damage < Math.Max(5, victim.maxHp / 10)) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 31337 ^ damage * 97);
        var random = new DeterministicRandom(seed);
        int chance = 8 + Math.Min(28, damage * 100 / Math.Max(1, victim.maxHp));
        if (victim.combatInjury == CombatInjury.InternalBleeding) chance += 25;
        if (random.Range(0, 100) >= chance) return;
        victim.bleeding = true;
        victim.bleedPulse = 0;
        run.lastEvent = victim.name + " está sangrando; a hemorragia continuará até ser estabilizada.";
    }

    static void EnterNearDeath(MissionRun run, CombatUnit victim, int overkill)
    {
        if (victim == null || victim.enemy || victim.dead || victim.nearDeath) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 65537 ^ overkill * 8191);
        var random = new DeterministicRandom(seed);
        int fatalChance = 8 + Math.Min(37, overkill * 100 / Math.Max(1, victim.maxHp));
        if (victim.combatInjury == CombatInjury.InternalBleeding) fatalChance += 15;
        if (random.Range(0, 100) < Math.Min(65, fatalChance))
        {
            victim.dead = true;
            victim.bleeding = false;
            run.lastEvent = victim.name + " morreu imediatamente devido aos ferimentos.";
            return;
        }
        victim.nearDeath = true;
        victim.bleeding = true;
        victim.bleedOutTime = Math.Max(16f, 38f - run.floor * 0.16f - overkill * 0.15f);
        run.lastEvent = victim.name + " caiu em estado de quase-morte; restam " + (int)victim.bleedOutTime + "s para encerrar a missão.";
    }

    static void ReviewLeaderFormation(MissionRun run, CombatUnit leader)
    {
        if (run == null || leader == null || run.elapsed < run.masterFormationLockUntil || run.elapsed < run.nextLeaderFormationReview || leader.leadership < 45) return;
        run.nextLeaderFormationReview = run.elapsed + 8f;
        SquadFormation desired = run.formation;
        int wounded = run.heroes.FindAll(hero => hero != null && hero.hp > 0 && hero.hp * 100 / Math.Max(1, hero.maxHp) < 45).Count;
        if (run.order == SquadOrder.SplitTeams || run.objectiveType == MissionObjectiveType.SplitOperation) desired = SquadFormation.Split;
        else if (run.order == SquadOrder.Protect || run.order == SquadOrder.DefendPosition || run.order == SquadOrder.PrioritizeSurvival || wounded >= 2) desired = SquadFormation.Defensive;
        else if (run.order == SquadOrder.Advance || run.order == SquadOrder.Focus) desired = SquadFormation.Wedge;
        else desired = SquadFormation.Line;
        if (desired == run.formation) return;
        run.formation = desired;
        run.leaderFormationChanges++;
        run.lastEvent = leader.name + " adaptou a formação para " + FormationName(desired) + " sem alterar a ordem do Mestre.";
    }

    public static void TryApplyCombatInjury(MissionRun run, CombatUnit victim, int damage)
    {
        if (run == null || victim == null || victim.combatInjury != CombatInjury.None ||
            victim.hp > victim.maxHp * 60 / 100 || damage < Math.Max(4, victim.maxHp / 20)) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 48611 ^ victim.hp * 7919);
        var random = new DeterministicRandom(seed);
        int chance = 10 + Math.Max(0, 50 - victim.hp * 100 / Math.Max(1, victim.maxHp)) / 2;
        if (random.Range(0, 100) >= chance) return;
        if (victim.lastVitalPoint == VitalPoint.Head) victim.combatInjury = CombatInjury.LostEye;
        else if (victim.lastVitalPoint == VitalPoint.LeftArm || victim.lastVitalPoint == VitalPoint.RightArm)
            victim.combatInjury = random.Range(0, 100) < 48 ? CombatInjury.SeveredArm : CombatInjury.CrushedHand;
        else if (victim.lastVitalPoint == VitalPoint.LeftLeg || victim.lastVitalPoint == VitalPoint.RightLeg)
            victim.combatInjury = CombatInjury.SeveredLeg;
        else if (victim.lastVitalPoint == VitalPoint.Torso) victim.combatInjury = CombatInjury.InternalBleeding;
        else victim.combatInjury = (CombatInjury)(1 + random.Range(0, 5));
        run.lastEvent = victim.name + " sofreu " + CombatInjuryName(victim.combatInjury).ToLowerInvariant() +
            ". " + CombatInjuryEffect(victim.combatInjury);
    }

    public static string CombatInjuryName(CombatInjury injury)
    {
        switch (injury)
        {
            case CombatInjury.SeveredArm: return "Braço perdido";
            case CombatInjury.SeveredLeg: return "Perna perdida";
            case CombatInjury.LostEye: return "Olho perdido";
            case CombatInjury.CrushedHand: return "Mão esmagada";
            case CombatInjury.InternalBleeding: return "Hemorragia interna";
            default: return "Sem lesão grave";
        }
    }

    public static string CombatInjuryEffect(CombatInjury injury)
    {
        switch (injury)
        {
            case CombatInjury.SeveredArm: return "Dano reduzido em 45% até o retorno.";
            case CombatInjury.SeveredLeg: return "Movimento reduzido em 55% até o retorno.";
            case CombatInjury.LostEye: return "Alcance reduzido em 28% até o retorno.";
            case CombatInjury.CrushedHand: return "Dano reduzido em 30% até o retorno.";
            case CombatInjury.InternalBleeding: return "Dano e movimento reduzidos em 20% até o retorno.";
            default: return "Nenhum efeito.";
        }
    }

    public static void DetermineMvp(MissionRun run)
    {
        if (run == null || run.heroes == null) return;
        CombatUnit best = null;
        int bestScore = int.MinValue;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null) continue;
            int score = hero.damageDealt + hero.healingDone * 2 + hero.kills * 30 - hero.damageTaken / 3 + (hero.hp > 0 ? 20 : 0);
            if (best == null || score > bestScore || score == bestScore && string.CompareOrdinal(hero.id, best.id) < 0)
            { best = hero; bestScore = score; }
        }
        run.mvpHeroId = best == null ? null : best.id;
        run.mvpHeroName = best == null ? null : best.name;
        run.mvpScore = Math.Max(0, bestScore);
    }

    public static string MvpText(MissionRun run) => run == null || string.IsNullOrEmpty(run.mvpHeroName)
        ? "MVP não definido." : "MVP: " + run.mvpHeroName + " • desempenho " + run.mvpScore + ".";

    public static void ResolveUnitOverlaps(MissionRun run)
    {
        if (run == null) return;
        Separate(run, run.heroes);
        Separate(run, run.enemies);
        SeparateOpposing(run);
    }

    static void SeparateOpposing(MissionRun run)
    {
        float halfWidth = MapHalfWidth(run), halfDepth = MapHalfDepth(run);
        foreach (CombatUnit hero in run.heroes) foreach (CombatUnit enemy in run.enemies)
        {
            if (hero.hp <= 0 || enemy.hp <= 0) continue;
            float distance = Distance(hero, enemy);
            if (distance >= 1.05f) continue;
            float dx = distance < 0.01f ? 1f : (hero.x - enemy.x) / distance;
            float dz = distance < 0.01f ? 0f : (hero.z - enemy.z) / distance;
            float push = (1.05f - distance) * 0.5f;
            hero.x = Clamp(hero.x + dx * push, -halfWidth, halfWidth);
            hero.z = Clamp(hero.z + dz * push, -halfDepth, halfDepth);
            enemy.x = Clamp(enemy.x - dx * push, -halfWidth, halfWidth);
            enemy.z = Clamp(enemy.z - dz * push, -halfDepth, halfDepth);
        }
    }

    static void Separate(MissionRun run, List<CombatUnit> units)
    {
        float halfWidth = MapHalfWidth(run);
        float halfDepth = MapHalfDepth(run);
        for (int i = 0; i < units.Count; i++) for (int j = i + 1; j < units.Count; j++)
        {
            CombatUnit a = units[i], b = units[j];
            if (a.hp <= 0 || b.hp <= 0) continue;
            float distance = Distance(a, b);
            if (distance >= 0.8f) continue;
            float dx = distance < 0.01f ? 1 : (a.x - b.x) / distance;
            float dz = distance < 0.01f ? 0 : (a.z - b.z) / distance;
            float push = (0.8f - distance) * 0.5f;
            // The old arena used fixed 10x7 bounds. Keeping those clamps on
            // the 50x36 territory caused both units to jump back toward the
            // origin whenever separation happened outside the legacy arena.
            // Separation is now local and respects the authoritative map.
            a.x = Clamp(a.x + dx * push, -halfWidth, halfWidth);
            a.z = Clamp(a.z + dz * push, -halfDepth, halfDepth);
            b.x = Clamp(b.x - dx * push, -halfWidth, halfWidth);
            b.z = Clamp(b.z - dz * push, -halfDepth, halfDepth);
            float projectedX, projectedZ;
            if (TacticalNavMeshRuntime.TryConstrain(a.x, a.z, out projectedX, out projectedZ))
            { a.x = projectedX; a.z = projectedZ; }
            if (TacticalNavMeshRuntime.TryConstrain(b.x, b.z, out projectedX, out projectedZ))
            { b.x = projectedX; b.z = projectedZ; }
        }
    }

    static void SpawnWave(MissionRun run)
    {
        run.enemies.Clear();
        run.selectedEnemyId = null;
        int roomPressure = run.currentRoomType == TowerRoomType.Boss ? 2 : run.currentRoomType == TowerRoomType.Elite ? 1 : 0;
        var random = new DeterministicRandom(unchecked(run.seed + run.currentNodeId * 97 + run.wave * 1237));
        // Tower opposition belongs to the floor seed, not to the currently
        // selected party. Replaying with another team must not rewrite it.
        int count = IsValemuralDefense(run) ? 12 : run.isTutorial ? 2 : run.isTutorialFirstFloor ? 3 : run.floor == 1 ?
            2 + random.Range(0, 2) + roomPressure : run.floor == 2 ? 3 + roomPressure : run.floor <= 3 ?
            3 + random.Range(0, 2) + roomPressure + Math.Max(0, run.enemyCountBonus) : run.floor <= 10 ?
            4 + random.Range(0, 2) + roomPressure + Math.Max(0, run.enemyCountBonus) :
            2 + random.Range(0, 2) + run.wave + roomPressure + Math.Max(0, run.enemyCountBonus);
        bool hasCommander = !run.isTutorial && !run.isTutorialFirstFloor && !DailyDungeonRules.IsGathering(run) && run.floor >= 15 &&
            (run.isSpecialMission || random.Range(0, 100) < Math.Min(82, 22 + run.floor));
        for (int i = 0; i < count; i++)
        {
            int kind = (i + random.Range(0, 3)) % 3;
            bool elite = run.currentRoomType == TowerRoomType.Boss && run.wave == run.totalWaves && i == count - 1;
            int difficulty = Math.Max(0, run.floor - 1) * 4 + Math.Max(0, run.currentDepth - 1) * 3 + roomPressure * 6 +
                (TowerRules.DifficultyTier(run.floor) - 1) * 12;
            bool commander = hasCommander && i == count - 1;
            EnemyVariant variant = IsValemuralDefense(run) && i >= count - 2 ? EnemyVariant.Ogre :
                ChooseEnemyVariant(run, random, i, elite, commander);
            int hp = elite ? 105 + difficulty * 3 : run.isTutorial ? 24 + i * 4 :
                (run.floor <= 5 ? 36 + run.wave * 10 : 39 + run.wave * 11) + difficulty + (kind == 2 ? (run.floor <= 5 ? 14 : 18) : 0);
            if (commander) hp = hp * 135 / 100;
            if (variant == EnemyVariant.Ogre || variant == EnemyVariant.MotherSpider || variant == EnemyVariant.SiegeAutomaton) hp = hp * 145 / 100;
            hp = Math.Max(1, hp * Math.Max(1, run.enemyHealthPercent) / 100);
            if (!run.isTutorial && !run.isTutorialFirstFloor && !DailyDungeonRules.IsGathering(run))
            {
                if (run.floor == 1) hp = Math.Max(12, hp * 84 / 100);
                else if (run.floor == 2) hp = Math.Max(16, hp * 92 / 100);
            }
            float centerX = run.openWorld ? run.stageCenterX : 0f;
            float centerZ = run.openWorld ? run.stageCenterZ : 0f;
            float x = centerX + (i - (count - 1) * 0.5f) * 2.8f;
            float z = centerZ + (run.openWorld ? 3.8f : 5.5f);
            if (IsValemuralDefense(run))
            {
                float postX, postZ;
                if (i % 2 == 0) ValemuralCityAnchor(run, out postX, out postZ);
                else ValemuralBridgeAnchor(run, out postX, out postZ);
                x = postX + (i % 4 - 1.5f) * 2.5f;
                z = postZ + 8f + (i / 4) * 1.4f;
            }
            if (run.wave == 2)
            {
                x = run.openWorld ? centerX + (i % 2 == 0 ? -5f : 5f) : (i % 2 == 0 ? -9 : 9);
                z = centerZ + (i / 2) * 2;
            }
            EquipmentRank enemyRank = RankedMaterialRules.RankForFloor(run.floor);
            int rankBonus = (int)enemyRank * 2 + (elite ? 2 : 0);
            int tactics = Math.Max(0, TowerRules.DifficultyTier(run.floor) - 1 + (elite ? 1 : 0));
            bool humanoidFaction = run.enemyArchetype != WorldEnemyArchetype.Wolves && run.enemyArchetype != WorldEnemyArchetype.Slimes &&
                run.enemyArchetype != WorldEnemyArchetype.GiantInsects && run.enemyArchetype != WorldEnemyArchetype.FungalCreatures &&
                run.enemyArchetype != WorldEnemyArchetype.Harpies && run.enemyArchetype != WorldEnemyArchetype.Automatons;
            bool mounted = IsValemuralDefense(run) ? variant != EnemyVariant.Ogre && i < 9 :
                humanoidFaction && run.floor >= 20 && (elite || random.Range(0, 100) < Math.Min(38, 5 + run.floor / 3));
            int enemyLevel = Math.Max(1, run.floor + run.currentDepth - 1 + (elite ? 4 : 0) + (commander ? 3 : 0));
            string variantName = EnemyVariantName(run.enemyArchetype, variant);
            run.enemies.Add(new CombatUnit { id = "enemy-" + run.currentNodeId + "-" + run.wave + "-" + i,
                name = run.isTutorial ? "Inimigo desconhecido" : IsValemuralDefense(run) ?
                    (variant == EnemyVariant.Ogre ? "Ogro aríete" : mounted ? "Saqueador goblin montado" : "Infante goblin") : !string.IsNullOrEmpty(variantName) ? variantName :
                    commander ? "Líder " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) : mounted && elite ? "Guardião Montado" : elite ? "Guardião do andar" :
                    mounted ? "Cavaleiro " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    run.isTutorialFirstFloor ? WorldGenerationRules.BasicEnemyName(run.enemyArchetype, i) :
                    kind == 1 ? "Batedor " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    kind == 2 ? "Brutamontes " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    WorldGenerationRules.BasicEnemyName(run.enemyArchetype, i),
                enemy = true, hp = hp + rankBonus * 3, maxHp = hp + rankBonus * 3,
                attack = EarlyFloorAttack(run, Math.Max(1, (elite ? 15 + run.floor * 2 : run.isTutorial ? 5 : (run.floor <= 5 ? 10 + run.wave : 11 + run.wave * 2) + difficulty / 3) * Math.Max(1, run.enemyAttackPercent) / 100) + rankBonus + (commander ? 2 : 0)),
                defense = (elite ? 4 + run.floor / 2 : (run.floor <= 5 ? 3 : 4) + run.floor / 3) + rankBonus + (commander ? 2 : 0),
                speed = (kind == 2 || elite ? 1.8f : 2.6f) + tactics * 0.06f + (mounted ? 0.72f : 0f),
                range = kind == 1 && !elite ? 6 : 1.6f, attackInterval = 1.5f,
                role = kind == 2 || elite ? HeroRole.Guardian : kind == 1 ? HeroRole.Ranger : HeroRole.Vanguard,
                weapon = kind == 1 ? HeroWeapon.Bow : kind == 2 ? HeroWeapon.Spear : HeroWeapon.Sword,
                armor = kind == 2 || elite ? HeroArmor.Plate : HeroArmor.Leather,
                race = run.isTutorial ? HeroRace.Revenant : WorldGenerationRules.EnemyRace(run.enemyArchetype),
                enemyArchetype = run.enemyArchetype,
                starGrade = run.isTutorial ? 1 : elite ? Math.Min(7, 1 + run.floor / 16) : Math.Min(6, 1 + run.floor / 20),
                equipmentRank = enemyRank, tacticsLevel = tactics,
                level = enemyLevel, enemyVariant = variant, enemyCommander = commander,
                mounted = mounted, trainedRider = mounted,
                mountType = mounted ? (IsValemuralDefense(run) ? "Lobo de Guerra Goblin" :
                    run.enemyArchetype == WorldEnemyArchetype.Orcs ? "Javali de Guerra" : "Corcel Sombrio") : null,
                visualSeed = unchecked(run.seed + run.currentNodeId * 997 + run.wave * 89 + i * 3571),
                x = Clamp(x, -MapHalfWidth(run) + 1f, MapHalfWidth(run) - 1f),
                z = Clamp(z, -MapHalfDepth(run) + 1f, MapHalfDepth(run) - 1f), attackCooldown = 0.6f + i * 0.15f });
        }
        CombatUnit leader = run.enemies.Find(enemy => enemy != null && enemy.enemyCommander);
        run.enemyLeaderId = leader == null ? null : leader.id;
        run.enemyOrder = SquadOrder.Advance;
        run.nextEnemyCommandAt = run.elapsed + 2.5f;
        run.lastEvent = (run.isTutorial ? "PRIMEIRO COMBATE" : run.isTutorialFirstFloor ? "ANDAR 1 • PROVA GUIADA" : TowerRules.RoomName(run.currentRoomType)) + " • " + BattlefieldRules.Name(run.battlefield) +
            " • onda " + run.wave + "/" + run.totalWaves + ": " +
            (run.wave == 2 ? "inimigos nos flancos!" :
            run.currentRoomType == TowerRoomType.Boss && run.wave == run.totalWaves ? "o Guardião entrou em campo!" : "defenda sua formação.");
    }

    static int EarlyFloorAttack(MissionRun run, int attack)
    {
        if (run == null || run.isTutorial || run.isTutorialFirstFloor || DailyDungeonRules.IsGathering(run)) return attack;
        if (run.floor == 1) return Math.Max(4, attack * 84 / 100);
        if (run.floor == 2) return Math.Max(5, attack * 92 / 100);
        return attack;
    }

    static EnemyVariant ChooseEnemyVariant(MissionRun run, DeterministicRandom random, int index, bool elite, bool commander)
    {
        if (run == null || run.floor < 6) return EnemyVariant.Standard;
        if (run.enemyArchetype == WorldEnemyArchetype.Goblins && (elite || commander || run.floor >= 12 && index == 0 && random.Range(0, 100) < 38))
            return run.floor >= 25 && random.Range(0, 100) < 35 ? EnemyVariant.Shaman : EnemyVariant.Ogre;
        if (run.enemyArchetype == WorldEnemyArchetype.GiantInsects && (elite || commander || run.floor >= 10 && index == 0 && random.Range(0, 100) < 42))
            return EnemyVariant.MotherSpider;
        if (run.enemyArchetype == WorldEnemyArchetype.Wolves && (elite || commander)) return EnemyVariant.PackAlpha;
        if (run.enemyArchetype == WorldEnemyArchetype.Undead && (elite || commander) && run.floor >= 18) return EnemyVariant.GraveKnight;
        if (run.enemyArchetype == WorldEnemyArchetype.Automatons && (elite || commander) && run.floor >= 22) return EnemyVariant.SiegeAutomaton;
        return EnemyVariant.Standard;
    }

    static string EnemyVariantName(WorldEnemyArchetype archetype, EnemyVariant variant)
    {
        switch (variant)
        {
            case EnemyVariant.Ogre: return "Ogro de guerra";
            case EnemyVariant.MotherSpider: return "Aranha-mãe";
            case EnemyVariant.Shaman: return "Xamã goblin";
            case EnemyVariant.PackAlpha: return "Lobo alfa";
            case EnemyVariant.GraveKnight: return "Cavaleiro sepulcral";
            case EnemyVariant.SiegeAutomaton: return "Autômato de cerco";
            default: return null;
        }
    }
}
