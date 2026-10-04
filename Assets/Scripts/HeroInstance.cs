using System;
using System.Collections.Generic;

public enum HeroGender
{
    Feminino,
    Masculino,
    NaoBinario
}

public enum HeroRole
{
    Vanguard,
    Guardian,
    Duelist,
    Ranger,
    Arcanist,
    Support
}

public enum MagicAffinity { None, Fire, Water, Wind, Earth, Support, Light, Shadow, Space, Telekinesis }

public enum HeroSquadDuty
{
    Vanguard,
    Defender,
    Striker,
    Support,
    Scout,
    Ranged,
    Controller
}

public enum SkillResourceType
{
    Passive,
    Mana,
    Cooldown
}

public enum HeroTemperament
{
    Brave,
    Cautious,
    Disciplined,
    Compassionate,
    Curious,
    Rebellious,
    Ruthless
}

public enum HeroGrowthType
{
    Constant,
    Prodigy,
    LateBloomer,
    Specialist
}

public enum HeroDrive
{
    Duty,
    Survival,
    Ambition,
    Loyalty,
    Freedom,
    Discovery
}

public enum HeroTactic
{
    Aggressive,
    Balanced,
    Defensive,
    Opportunist,
    Supportive
}

public enum InjuryType
{
    None,
    Bruised,
    Fracture,
    DeepWound,
    ArcaneBurn
}

public enum CombatInjury
{
    None,
    SeveredArm,
    SeveredLeg,
    LostEye,
    CrushedHand,
    InternalBleeding
}

public enum HeroAptitudeType
{
    Hunting,
    Butchery,
    Carpentry,
    Smithing,
    Cooking,
    Herbalism,
    Logistics,
    Scouting,
    Farming,
    Mining,
    AnimalHandling,
    Crafting
}

[Serializable]
public sealed class HeroAptitudeInstance
{
    public HeroAptitudeType type;
    public string displayName;
    public int level = 1;
    public bool isRevealed = true;
}

[Serializable]
public sealed class HeroWeaponAffinity
{
    public HeroWeapon weapon;
    public int affinity;
    public bool isRevealed;
}

[Serializable]
public sealed class HeroWeaponPractice
{
    public HeroWeapon weapon;
    public int practice;
    public int trainingSessions;
    public int missionActions;
}

[Serializable]
public sealed class HeroMissionRecord
{
    public int floor;
    public string missionType;
    public string outcome;
    public int enemiesDefeated;
    public string note;
}

[Serializable]
public sealed class HeroBond
{
    public string targetHeroId;
    public int affinity;
    public int rivalry;
    public int sharedMissions;
}

[Serializable]
public sealed class HeroTraitInstance
{
    public string traitId;
    public string displayName;
    public string description;
    public bool isRevealed = true;

    public int maxHealthModifier;
    public int attackModifier;
    public int defenseModifier;
    public int agilityModifier;
    public int focusModifier;
    public int willpowerModifier;
    public int potentialModifier;
}

[Serializable]
public sealed class HeroSkillInstance
{
    public string skillId;
    public string displayName;
    public int level = 1;
    public string category;
    public string lineage;
    public bool inheritedBySynthesis;
    public string inheritedFromHero;
    public string developmentTendency;
    public string description;
    public bool activeCombat;
    public SkillResourceType resourceType;
    public int manaCost;
    public float cooldownSeconds;
    // Timed transformations can leave a temporary cost instead of becoming a
    // permanent binary modifier for the rest of the mission.
    public float durationSeconds;
    public string afterEffectName;
    public float afterEffectDurationSeconds;
    public int afterEffectPenaltyPercent;
    // Combination provenance prevents a result from repeatedly recombining
    // with the same ancestral skills after save/load.
    public int fusionDepth;
    public string fusionSignature;
    // Names are persisted as well as the technical signature. Skill ids can
    // change when an old save is migrated or its list is reordered, whereas
    // the learned discipline must never be generated a second time.
    public List<string> assimilatedAbilityNames = new List<string>();
    public ComposedSkillEffect composition;
}

/// <summary>
/// Um individuo persistente. CharacterData descreve somente o arquetipo visual
/// e a faixa de raridade; HeroInstance guarda a pessoa que saiu do gacha.
/// </summary>
[Serializable]
public sealed class HeroInstance
{
    public string instanceId;
    public string sourceCharacterId;
    public string worldCultureId, namedRoleId;
    // Zero is the immutable legacy cohort. Installed only when a new person is generated.
    public int compositionVersion;
    public ComposedPersonality composedPersonality;
    // Birth-package cohort, never retroactively installed on existing heroes.
    public int summonCoherenceVersion;
    public HeroWeapon summonArchetypeWeapon;

    public string displayName;
    public string origin;
    public string background;
    public string appearance;
    public string profession;
    // A classe descreve a trajetória desenvolvida pela pessoa; a função de
    // equipe continua sendo uma responsabilidade tática independente.
    public string heroClassName;
    public int heroClassVersion;
    public string heroClassSignature;
    public int researchSessionsToday;
    public int researchSessionDay;
    public int researchDiscontent;
    public int huntingExperience;
    public int gatheringExperience;

    public HeroGender gender;
    public HeroRole role;
    public HeroTemperament temperament;
    public HeroRace race;
    public int raceVersion;
    public bool isTutorialHero;

    // Identity v2. These fields make two heroes with the same role and rarity
    // grow and behave differently while preserving their rolled base stats.
    public int identityVersion;
    public HeroGrowthType growthType;
    public HeroDrive drive;
    public HeroTactic tactic;
    public string personalGoal;
    public string quirk;
    public int courage;
    public int teamwork;
    public bool growthRevealed;
    public bool potentialRevealed;
    public int visualSeed;

    // Person-first profile. Summoning creates an individual before that person
    // becomes a combat unit. Civil aptitudes never masquerade as abilities.
    public int personProfileVersion;
    public string fear;
    public string motivation;
    public int leaderTrust;
    public int masterApproval;
    // Higher-star summons understand the contract better. This does not make
    // them mindless: approval, discipline and the current leader still matter.
    public int summoningAcceptance;
    public string lastMasterDecision;
    public bool isCombatant = true;
    public HeroSquadDuty squadDuty;
    public int squadDutyExperience;
    public MagicAffinity magicAffinity;
    public MagicAffinity secondaryMagicAffinity;
    public string relationshipCircleId;
    public string relationshipCircleName;
    public int relationshipCircleSize;
    public bool wantsToLeaveParty;
    public string leaveRequestReason;

    // Deployment autonomy. A refusal is persisted with a concrete demand so
    // reopening the menu cannot reroll or silently erase the hero's decision.
    public bool deploymentRefusalActive;
    public string deploymentDemandType;
    public string deploymentDemandText;
    public int deploymentDemandTarget;
    public string deploymentDemandHeroId;
    public int deploymentRefusalFloor;
    public int deploymentRefusalCount;
    public int followsLeaderOverMasterCount;
    public bool followsLeaderOverMaster;
    public int furyIncidents;

    // Hero cards are photographs, not live equipment mirrors. The image is
    // captured once on summon and invalidated only by a star promotion.
    public int cardPortraitStar;
    public string cardPortraitFileName;
    public string cardPortraitMainHandId;
    public string cardPortraitOffHandId;
    public string cardPortraitArmorId;

    // Training prepares future growth instead of awarding experience or
    // immediate attributes. Bias is consumed gradually on level-up.
    public int growthBiasStrength;
    public int growthBiasIntelligence;
    public int growthBiasResistance;
    public int growthBiasAgility;
    public TrainingFocus lastTrainingFocus;
    public int trainingFocusStreak;
    public int trainingDevelopmentVersion;
    public bool isFavorite;

    public int starGrade = 1;
    public int progressionRulesVersion;
    public HeroProgressionState progression;
    public int level = 1;
    public int experience;
    public int potential;

    public int maxHealth;
    public int currentHealth;
    // Atributos exibidos ao jogador. Os campos antigos de combate logo abaixo
    // continuam serializados para compatibilidade com campanhas anteriores.
    public int strength;
    public int intelligence;
    public int resistance;
    public int attack;
    public int defense;
    public int agility;
    public int focus;
    public int willpower;
    public string primarySkillName;
    public int primarySkillLevel = 1;
    public int skillGenerationVersion;

    public int morale = 60;
    public int trust = 25;
    public int stress;
    public int fatigue;
    // Trauma is a slow-recovery consequence, separate from day-to-day stress.
    // It influences mental stability until the hero has spent time recovering.
    public int trauma;
    public MentalState mentalState;
    public int mentalSeverity;
    public int mentalPenaltyPercent;
    public int mentalStateVersion;
    public HeroWeapon weapon;
    public HeroWeapon offHandWeapon;
    public WeaponGripMode weaponGripMode;
    public int weaponSlotVersion;
    public HeroArmor armor;
    // equippedWeaponId remains as the legacy alias for the main-hand slot.
    public string equippedWeaponId;
    public string equippedMainHandId;
    public string equippedOffHandId;
    // Stored weapon can be swapped to in battle if the primary breaks or the
    // tactical range changes; it is not the same as a shield/off-hand weapon.
    public string storedSecondaryWeaponId;
    // Mounts can be recovered in a floor. A trained rider may deploy with the
    // captured animal on later missions; an untrained hero keeps it registered
    // but cannot control it reliably until learning Hipismo or Manejo.
    public string ownedMountType;
    public int ridingExperience;
    public string equippedArmorId;
    public string equippedConsumableId;
    // Loadout v1 keeps the legacy single id as an alias for old saves/UI while
    // persisting one entry per physical dose. Cargo items expand this capacity.
    public int consumableLoadoutVersion;
    public string equippedCargoId;
    public List<string> carriedConsumableIds = new List<string>();
    public List<string> carriedGeneralItemIds = new List<string>();
    public int equipmentStrengthBonus;
    public int equipmentIntelligenceBonus;
    public int equipmentResistanceBonus;
    public int equipmentAgilityBonus;
    public int injuryDays;
    public InjuryType injuryType;
    public int injurySeverity;
    public int trainingSessions;
    // Resistance conditioning is an autonomous personal decision. The player
    // can provide a safe recovery room, but cannot order a hero to suffer.
    public int lastSelfConditioningDay;
    public int weaponRank;
    public int armorRank;
    public int promotionCount;
    public int awakeningLevel;
    public string awakeningName;
    public int synthesizedCount;
    public int mvpCount;
    public int lastMvpFloor;

    public bool isAlive = true;
    public int missionsCompleted;
    public int enemiesDefeated;
    public int deathFloor;
    public string deathReason;
    public string deathEpitaph;
    public int killingAversionVersion;
    public KillingAversion killingAversion;
    public int crisisTolerance;
    public int witnessedCompanionDeaths;
    public string mourningMessage;

    public List<string> skills = new List<string>();
    public List<HeroSkillInstance> abilities = new List<HeroSkillInstance>();
    public List<string> synthesisTendencies = new List<string>();
    public List<HeroTraitInstance> traits = new List<HeroTraitInstance>();
    public List<HeroBond> bonds = new List<HeroBond>();
    public List<HeroAptitudeInstance> aptitudes = new List<HeroAptitudeInstance>();
    public List<HeroWeaponAffinity> weaponAffinities = new List<HeroWeaponAffinity>();
    public List<HeroWeaponPractice> weaponPractice = new List<HeroWeaponPractice>();
    public List<HeroMissionRecord> missionHistory = new List<HeroMissionRecord>();
    // Physical wounds are restored on return, but their history remains part
    // of the person. Mental scars persist and can still affect behaviour.
    public List<string> healedInjuryHistory = new List<string>();
    public List<string> mentalScars = new List<string>();
    public List<string> masterDecisionHistory = new List<string>();
    // Accepted unique gifts are persisted so expensive functional presents
    // cannot be farmed repeatedly on the same person.
    public List<string> receivedGiftIds = new List<string>();
    public List<FeatProgress> feats = new List<FeatProgress>();
    public List<string> equippedTitleIds = new List<string>();

    [NonSerialized] public CharacterData definition;

    public string Stars
    {
        get { return new string('\u2605', Math.Max(1, starGrade)); }
    }

    public void BindDefinition(CharacterData characterDefinition)
    {
        definition = characterDefinition;
    }

    public void ApplyTrait(HeroTraitInstance trait)
    {
        if (trait == null) return;

        if (traits == null)
            traits = new List<HeroTraitInstance>();

        traits.Add(trait);
        maxHealth += trait.maxHealthModifier;
        attack += trait.attackModifier;
        defense += trait.defenseModifier;
        agility += trait.agilityModifier;
        focus += trait.focusModifier;
        if (strength > 0) strength += trait.attackModifier;
        if (resistance > 0) resistance += trait.defenseModifier;
        if (intelligence > 0) intelligence += trait.focusModifier;
        willpower += trait.willpowerModifier;
        potential += trait.potentialModifier;

        maxHealth = Math.Max(1, maxHealth);
        attack = Math.Max(1, attack);
        defense = Math.Max(0, defense);
        agility = Math.Max(1, agility);
        focus = Math.Max(1, focus);
        willpower = Math.Max(1, willpower);
        potential = Math.Max(1, Math.Min(100, potential));
        currentHealth = maxHealth;
    }
}
