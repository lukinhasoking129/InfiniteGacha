using System;
using System.Collections.Generic;

// Keep the first five numeric values stable: they already exist in player saves.
public enum HeroWeapon
{
    None = 0,
    Sword = 1,
    Spear = 2,
    Bow = 3,
    Staff = 4,
    Mace = 5,
    ShortSword = 6,
    LongSword = 7,
    Axe = 8,
    Shield = 9,
    Dagger = 10,
    Crossbow = 11,
    Warhammer = 12,
    // Append-only: existing saves serialize the numeric enum value.
    ShortSpear = 13,
    Katana = 14,
    Wakizashi = 15,
    Jian = 16,
    Dao = 17,
    Nodachi = 18,
    Rapier = 19,
    Scimitar = 20,
    Falchion = 21,
    Kukri = 22,
    Naginata = 23,
    Glaive = 24,
    Halberd = 25,
    Pike = 26,
    Guandao = 27,
    Trident = 28,
    Javelin = 29,
    RecurveBow = 30,
    Longbow = 31,
    CompositeBow = 32,
    RepeatingCrossbow = 33,
    Flail = 34,
    Club = 35,
    Kanabo = 36,
    GreatAxe = 37,
    Tomahawk = 38,
    Musket = 39,
    Pistol = 40,
    Rifle = 41,
    Chakram = 42,
    Wand = 43,
    Grimoire = 44,
    Seax = 45,
    DaneAxe = 46,
    HookSword = 47,
    MeteorHammer = 48,
    MorningStar = 49,
    Zweihander = 50,
    Sabre = 51,
    Khopesh = 52,
    Kopis = 53,
    WarScythe = 54,
    Sling = 55,
    Blowgun = 56
}
public enum HeroArmor
{
    None = 0, Cloth = 1, Leather = 2, Plate = 3,
    Padded = 4, Chainmail = 5, Scale = 6, Lamellar = 7,
    Brigandine = 8, Samurai = 9, ArcaneRobe = 10, ModernVest = 11,
    Gambeson = 12, Hauberk = 13, CoatOfPlates = 14, MirrorArmor = 15,
    MountainPattern = 16, DoMaru = 17, OYoroi = 18, Linothorax = 19,
    LoricaSegmentata = 20, Cuirass = 21, PlateCarrier = 22
}
public enum TrainingFocus { Attack, Defense, Agility, WeaponUse }
public enum WeaponHandedness { OneHanded, TwoHanded, Versatile }
public enum WeaponGripMode { OneHanded, TwoHanded }
public enum EquipmentSlot { MainHand, OffHand, Armor, StoredSecondary }

public struct HeroCombatStats
{
    public int attack, defense, focus;
    public float range, speed, attackInterval;
}

/// Preparation and settlement rules. No Unity APIs or file writes.
public static class CampaignRules
{
    public static HeroCombatStats Stats(HeroInstance hero)
    {
        HeroIdentityRules.UpgradeHero(hero);
        var stats = new HeroCombatStats { attack = HeroIdentityRules.TotalStrength(hero),
            defense = HeroIdentityRules.TotalResistance(hero), focus = HeroIdentityRules.TotalIntelligence(hero),
            range = 1.5f, speed = 3.2f + Math.Min(20, HeroIdentityRules.TotalAgility(hero)) * 0.035f, attackInterval = 1f };
        HeroWeapon combatWeapon = hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon;
        bool rustyFallback = hero.weapon == HeroWeapon.None;
        switch (combatWeapon)
        {
            case HeroWeapon.Sword: stats.attack += rustyFallback ? 1 : 4; stats.attackInterval = 0.9f; break;
            case HeroWeapon.Spear: stats.attack += 3; stats.range = 2.6f; stats.attackInterval = 1.15f; break;
            case HeroWeapon.Bow: stats.attack += 2; stats.range = 7; stats.attackInterval = 1.3f; break;
            case HeroWeapon.Staff: stats.attack += 1; stats.focus += 5; stats.range = 5; stats.attackInterval = 1.2f; break;
            case HeroWeapon.Mace: stats.attack += 5; stats.defense += 1; stats.attackInterval = 1.2f; break;
            case HeroWeapon.ShortSword: stats.attack += 3; stats.range = 1.35f; stats.attackInterval = 0.72f; break;
            case HeroWeapon.LongSword: stats.attack += 6; stats.range = 2.1f; stats.attackInterval = 1.15f; break;
            case HeroWeapon.Axe: stats.attack += 7; stats.range = 1.75f; stats.attackInterval = 1.3f; break;
            case HeroWeapon.Shield: stats.attack += 1; stats.defense += 6; stats.range = 1.25f; stats.attackInterval = 1.05f; break;
            case HeroWeapon.Dagger: stats.attack += 2; stats.range = 1.15f; stats.attackInterval = 0.62f; break;
            case HeroWeapon.Crossbow: stats.attack += 5; stats.range = 7.5f; stats.attackInterval = 1.6f; break;
            case HeroWeapon.Warhammer: stats.attack += 8; stats.defense += 1; stats.attackInterval = 1.5f; break;
            case HeroWeapon.ShortSpear: stats.attack += 3; stats.range = 2.05f; stats.attackInterval = 0.95f; break;
        }
        if (hero.weapon != HeroWeapon.None && EquipmentGachaRules.Handedness(hero.weapon) == WeaponHandedness.Versatile)
        {
            if (hero.weaponGripMode == WeaponGripMode.OneHanded) stats.attack = Math.Max(1, stats.attack * 85 / 100);
            else { stats.attack += 2; stats.range += 0.15f; }
        }
        if (hero.offHandWeapon == HeroWeapon.Shield) stats.defense += 6;
        else if (hero.offHandWeapon != HeroWeapon.None) { stats.attack += 2; stats.attackInterval *= 0.92f; }
        switch (hero.armor)
        {
            case HeroArmor.Cloth: stats.defense += 1; break;
            case HeroArmor.Leather: stats.defense += 3; stats.speed -= 0.15f; break;
            case HeroArmor.Plate: stats.defense += 6; stats.speed -= 0.6f; break;
            default:
                stats.defense += EquipmentTaxonomyRules.ArmorDefense(hero.armor);
                stats.speed -= EquipmentTaxonomyRules.ArmorSpeedPenalty(hero.armor);
                break;
        }
        EquipmentTaxonomyRules.ApplyVariantCombatProfile(combatWeapon, ref stats);
        HeroClassRules.ApplyCombatClass(hero, ref stats);
        HeroSkillRules.ApplyPassiveCombatEffects(hero, ref stats);
        int reactionBonus = NexusResearchRules.ReactionCombatBonusPercent(GameSaveService.Current, hero);
        if (reactionBonus > 0)
        {
            stats.focus += Math.Max(1, stats.focus * reactionBonus / 100);
            stats.speed += reactionBonus * 0.01f;
        }
        if (hero.fatigue >= 50) { stats.attack = Math.Max(1, stats.attack * 9 / 10); stats.speed -= 0.3f; }
        if (hero.injuryDays > 0) { stats.attack = Math.Max(1, stats.attack * 8 / 10); stats.speed -= 0.35f; }
        stats.speed = Math.Max(1.5f, stats.speed);
        return stats;
    }

    public static string WeaponName(HeroWeapon weapon) => EquipmentTaxonomyRules.WeaponName(weapon);
    public static string MissionWeaponName(HeroInstance hero) => hero == null || string.IsNullOrEmpty(hero.equippedMainHandId) || hero.weapon == HeroWeapon.None
        ? "[TEMPORÁRIA] Espada enferrujada" : WeaponName(hero.weapon);
    public static string ArmorName(HeroArmor armor) => EquipmentTaxonomyRules.ArmorName(armor);
    public static string TrainingName(TrainingFocus focus) => new[] { "Físico • FOR/VIT", "Guarda • VIT/FOR", "Mobilidade • AGI", "Uso das armas equipadas" }[(int)focus];

    static HeroInstance Find(GameSaveData save, string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return save.heroes.Find(hero => hero != null && hero.instanceId == id);
    }

    static bool CanPrepare(GameSaveData save, string id, out HeroInstance hero, out string message)
    {
        hero = Find(save, id);
        if (save.activeMission != null) { message = "Conclua a missão em andamento antes de preparar os heróis."; return false; }
        if (hero == null || !hero.isAlive) { message = "Selecione um herói vivo do inventário."; return false; }
        if (DungeonActivityRules.IsReserved(save, id)) { message = DungeonText.Source("reserved"); return false; }
        HeroIdentityRules.UpgradeHero(hero);
        message = "";
        return true;
    }

    public static bool Equip(GameSaveData save, string id, HeroWeapon weapon, HeroArmor armor, out string message)
    {
        HeroInstance hero;
        if (!CanPrepare(save, id, out hero, out message)) return false;
        if (!Enum.IsDefined(typeof(HeroWeapon), weapon) || !Enum.IsDefined(typeof(HeroArmor), armor))
        { message = "Equipamento inválido."; return false; }
        hero.weapon = weapon;
        hero.armor = armor;
        message = "Equipado: " + WeaponName(weapon) + " / " + ArmorName(armor) + ".";
        return true;
    }

    public static bool Train(GameSaveData save, string id, TrainingFocus focus, out string message)
    {
        HeroInstance hero;
        if (!CanPrepare(save, id, out hero, out message)) return false;
        if (!Enum.IsDefined(typeof(TrainingFocus), focus)) { message = "Treino inválido."; return false; }
        if (HeroProgressionRules.Enabled(save) && focus == TrainingFocus.Attack)
            return TrainingFacilityRules.StartPhysical(save,hero,DateTime.UtcNow.Ticks,out message);
        if (focus == TrainingFocus.WeaponUse && !TrainingEffectRules.HasEquipment(hero))
        { message = GameText.GetSource("training78.equipFirst"); return false; }
        if (save.trainingSupplies <= 0) { message = "Sem suprimentos de treino. Conclua missões para obter mais."; return false; }
        if (hero.fatigue > 68 || hero.injuryDays > 0 || hero.trauma >= 70) { message = "Este herói precisa se recuperar antes de treinar."; return false; }
        save.trainingSupplies--;
        int power = NexusRules.TrainingPower(save);
        hero.fatigue = Math.Min(100, hero.fatigue + 12);
        hero.trainingSessions++;
        if (hero.trainingSessions >= 3) { hero.growthRevealed = true; hero.potentialRevealed = true; }
        string development = HeroDevelopmentRules.ApplyTraining(hero, focus, power,
            unchecked(save.worldSeed ^ hero.visualSeed ^ hero.trainingSessions * 7919));
        message = hero.displayName + ": treino x" + power + " sem EXP. " + development + " Fadiga +12; suprimentos -1.";
        return true;
    }

    public static bool Rest(GameSaveData save, out string message)
    {
        return RestHeroes(save, null, out message);
    }

    public static bool RestActiveTeam(GameSaveData save, out string message)
    {
        if (save == null || save.partyHeroIds == null)
        { message = GameText.GetSource("prepare69.noActions"); return false; }
        bool hasMember = false;
        foreach (string id in save.partyHeroIds)
            if (Find(save, id)?.isAlive == true) { hasMember = true; break; }
        if (!hasMember) { message = GameText.GetSource("prepare69.noActions"); return false; }
        return RestHeroes(save, save.partyHeroIds, out message);
    }

    static bool RestHeroes(GameSaveData save, IReadOnlyList<string> restingMembers, out string message)
    {
        if (save.activeMission != null) { message = "Conclua ou abandone a missão antes de descansar."; return false; }
        save.campaignDay++;
        HeroProgressionRules.RefreshDelayedOptions(save);
        int recovery = NexusRules.RestRecoveryDays(save);
        int morale = 1 + NexusRules.FacilityLevel(save, NexusFacility.Inn);
        int stressRecovery = 2 + NexusRules.FacilityLevel(save, NexusFacility.Refectory) * 2;
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || !hero.isAlive) continue;
            if (restingMembers != null && !PreparationTeamRoster.Contains(restingMembers, hero.instanceId)) continue;
            if (TrainingFacilityRules.CanUseAcceleratedHealing(save,hero))
            {
                hero.currentHealth = hero.maxHealth;
                hero.injuryDays = Math.Max(0, hero.injuryDays - recovery);
                hero.injurySeverity = Math.Max(0, hero.injurySeverity - recovery);
            }
            hero.fatigue = 0;
            if (hero.injuryDays == 0) { hero.injuryType = InjuryType.None; hero.injurySeverity = 0; }
            hero.morale = Math.Min(100, hero.morale + morale);
            hero.stress = Math.Max(0, hero.stress - stressRecovery);
            hero.trauma = Math.Max(0, hero.trauma - (2 + NexusRules.FacilityLevel(save, NexusFacility.Inn)));
            MentalStateRules.Refresh(hero);
        }
        string dailyEvent = NexusRules.ResolveDailyEvent(save);
        string autonomousConditioning = RecoveryExperimentRules.ResolveAutonomousChoices(save, restingMembers);
        message = CampaignEventText.Source("restDay", save, null, GameText.Arg("day", save.campaignDay), GameText.Arg("days", recovery),
            GameText.Arg("event", dailyEvent), GameText.Arg("extra", string.IsNullOrWhiteSpace(autonomousConditioning) ? "" : " " + autonomousConditioning));
        return true;
    }

    public static bool StartMission(GameSaveData save, out string message)
    {
        if (save.activeMission != null) { message = "Já existe uma missão em andamento. Use Retomar."; return false; }
        if (PrologueFlowRules.Pending(save) && FtueRules.Active(save))
        { message = GameText.GetSource("prologue77.entry.body"); return false; }
        if (!save.tutorialCompleted)
        {
            if (TutorialRules.Hero(save) == null) TutorialRules.InitializeNewSave(save);
            TutorialStage stage = TutorialRules.Stage(save);
            if (stage == TutorialStage.AdvancedSummon || stage == TutorialStage.PartyFormation || stage == TutorialStage.Synthesis)
            { message = TutorialRules.Guidance(save); return false; }
            if (stage == TutorialStage.FirstTowerFloor)
            {
                var guidedParty = new List<HeroInstance>();
                foreach (string id in save.partyHeroIds)
                {
                    HeroInstance member = Find(save, id);
                    if (member != null && member.isAlive && member.currentHealth > 0) guidedParty.Add(member);
                }
                HeroInstance survivor = TutorialRules.Hero(save);
                HeroInstance advanced = TutorialRules.AdvancedHero(save);
                if (guidedParty.Count < 2 || survivor == null || advanced == null ||
                    !save.partyHeroIds.Contains(survivor.instanceId) || !save.partyHeroIds.Contains(advanced.instanceId))
                { message = "Isel: forme a equipe com o sobrevivente e o herói da invocação avançada."; return false; }
                save.activeMission = TutorialRules.CreateFirstFloor(save, guidedParty);
                message = "Tutorial: entre no andar 1 e derrote os três " +
                    WorldGenerationRules.EnemyFamilyName(save.worldEnemyArchetype) + ".";
            }
            else
            {
                save.activeMission = TutorialRules.CreateMission(save);
                message = "Tutorial iniciado: defenda a vila em chamas com o herói de 1 estrela.";
            }
            if (save.activeMission == null) { message = "Não foi possível preparar a etapa atual do tutorial."; return false; }
            save.missionInProgress = true;
            save.missionsStarted++;
            return true;
        }
        int floor = TowerRules.SelectedFloor(save);
        if (DungeonActivityRules.TeamReserved(save, save.activePartyIndex) ||
            (floor == 10 && DungeonActivityRules.TeamReserved(save, save.specialMissionSecondaryPartyIndex)) ||
            (floor == 20 && (DungeonActivityRules.TeamReserved(save, save.specialMissionSecondaryPartyIndex) || DungeonActivityRules.TeamReserved(save, save.specialMissionThirdPartyIndex))))
        { message = DungeonText.Source("reserved"); return false; }
        if (floor == 20 && TowerChallengeRules.Enabled(save)) return TowerChallengeCampaign.StartFloor20(save, out message);
        if (!TowerChallengeRules.CanReplay(save, floor))
        { message = GameText.Get("tower58.stoneRequired"); return false; }
        if (!DemoBuildRules.AllowsFloor(floor, DemoBuildRules.Enabled))
        { message = GameText.Get("ftue.demo.limit"); return false; }
        bool requiresTwoTeams = TowerRules.RequiresTwoTeams(floor);
        if (save.partyHeroIds.Count == 0 || save.partyHeroIds.Count > PartySelection.Capacity)
        { message = "Monte uma equipe de um a cinco heróis."; return false; }
        var party = new List<HeroInstance>();
        var seen = new HashSet<string>();
        foreach (string id in save.partyHeroIds)
        {
            HeroInstance hero = Find(save, id);
            if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || !seen.Add(id))
            { message = "A equipe contém um integrante indisponível. Revise a formação."; return false; }
            if (hero.fatigue >= 80) { message = hero.displayName + " está exausto. Descanse no Nexus."; return false; }
            party.Add(hero);
        }
        string deploymentNotice = "";
        if (!HeroDeploymentRules.PrepareTeam(save, save.activePartyIndex, floor, party, out List<HeroInstance> activeReady, out deploymentNotice))
        { message = deploymentNotice; return false; }
        party = activeReady;
        if (requiresTwoTeams)
        {
            if (save.partyHeroIds.Count != PartySelection.Capacity)
            { message = "O andar 10 exige duas equipes completas: a equipe ativa ainda não possui cinco membros."; return false; }
            int secondaryIndex = Math.Max(0, Math.Min(4, save.specialMissionSecondaryPartyIndex));
            PartyPresetState secondary = save.partyPresets == null || secondaryIndex >= save.partyPresets.Count ? null : save.partyPresets[secondaryIndex];
            if (secondary == null || secondaryIndex == save.activePartyIndex || secondary.heroIds == null || secondary.heroIds.Count != PartySelection.Capacity)
            { message = "O andar 10 exige uma segunda equipe diferente com cinco membros."; return false; }
            var secondaryParty = new List<HeroInstance>();
            foreach (string id in secondary.heroIds)
            {
                HeroInstance hero = Find(save, id);
                if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || !seen.Add(id))
                { message = "A segunda equipe contém um integrante indisponível ou repetido."; return false; }
                if (hero.fatigue >= 80) { message = hero.displayName + " está exausto. Descanse no Nexus."; return false; }
                secondaryParty.Add(hero);
            }
            if (!HeroDeploymentRules.PrepareTeam(save, secondaryIndex, floor, secondaryParty,
                out List<HeroInstance> secondaryReady, out string secondaryNotice))
            { message = secondaryNotice; return false; }
            if (party.Count != PartySelection.Capacity || secondaryReady.Count != PartySelection.Capacity)
            {
                message = "O andar 10 exige dez participantes dispostos. " + deploymentNotice +
                    (string.IsNullOrWhiteSpace(secondaryNotice) ? "" : " " + secondaryNotice);
                return false;
            }
            party.AddRange(secondaryReady);
        }
        bool replay = floor <= save.highestTowerFloor;
        int requiredCore = TowerRules.RequiredCoreLevel(floor);
        int currentCore = NexusBaseRules.CoreLevel(save);
        if (currentCore < requiredCore)
        {
            message = "O andar " + floor + " inicia um novo degrau de dificuldade. Melhore o Centro da Cidade para o nível " +
                requiredCore + " antes de prosseguir.";
            return false;
        }
        TowerFloorRecord record = TowerRules.Record(save, floor, true);
        int seed = record.seed;
        save.activeMission = MissionSimulation.Create(party, seed, floor, save);
        TowerChallengeRules.ConsumeReplayStone(save, floor);
        save.activeMission.replayingFloor = replay;
        TowerChallengeRules.AdmitRequestedHeroes(save, save.activeMission);
        save.activeMission.priorKnownConditionMask = record.knownConditionMask;
        save.activeMission.priorKnownEnemyMask = record.knownEnemyMask;
        MissionSimulation.ApplyPriorKnowledge(save.activeMission);
        save.missionInProgress = true;
        save.missionsStarted++;
        message = CampaignEventText.Source("missionEntry", save, null, GameText.Arg("mode", replay ? "Rejogando" : "Entrando no"),
            GameText.Arg("floor", floor), GameText.Arg("world", save.worldName), GameText.Arg("notice", string.IsNullOrWhiteSpace(deploymentNotice) ? "" : " " + deploymentNotice));
        ReturnRules.BeginMission(save, DungeonActivityRules.Clock);
        return true;
    }

    public static bool StartDailyMission(GameSaveData save, out string message)
        => StartDailyMission(save, DungeonActivityRules.Clock, out message);

    public static bool StartDailyMission(GameSaveData save, IDungeonClock clock, out string message)
    {
        if (DungeonActivityRules.TeamReserved(save, save == null ? 0 : save.activePartyIndex)) { message = DungeonText.Source("reserved"); return false; }
        if (save == null || save.activeMission != null) { message = "Conclua a missão atual primeiro."; return false; }
        if (!DailyMissionRules.Available(save))
        { message = "Missões diárias são liberadas após concluir o andar 5."; return false; }
        if (DailyMissionRules.CompletedToday(save, clock))
        { message = "O contrato diário de hoje já foi concluído. A dungeon diária continua repetível."; return false; }
        var party = new List<HeroInstance>();
        var seen = new HashSet<string>();
        foreach (string id in save.partyHeroIds)
        {
            HeroInstance hero = Find(save, id);
            if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || !seen.Add(id)) continue;
            party.Add(hero);
        }
        if (party.Count == 0) { message = "Monte uma equipe antes do contrato diário."; return false; }
        int date = DailyMissionRules.DateKey(save, clock);
        ReturnRules.Refresh(save, clock);
        int floor = ReturnRules.Unlocked(save) ? save.returnLoop.contractFloor : Math.Max(1, Math.Min(save.highestTowerFloor, 5 + date % Math.Max(1, save.highestTowerFloor - 4)));
        int seed = unchecked(save.worldSeed ^ date * 982451653 ^ 0x0D4117);
        save.activeMission = MissionSimulation.Create(party, seed, floor, save, false);
        DailyMissionRules.Configure(save.activeMission, save);
        save.activeMission.replayingFloor = false;
        save.missionInProgress = true;
        save.missionsStarted++;
        message = "Contrato diário aberto: " + MissionObjectiveRules.Name(save.activeMission.objectiveType) +
            ". Ele pode ser concluído uma vez hoje e não é uma dungeon de coleta.";
        ReturnRules.BeginMission(save, clock);
        return true;
    }

    public static bool StartDailyDungeon(GameSaveData save, out string message)
    {
        if (DungeonActivityRules.Enabled(save)) return DungeonActivityRules.Start(save, false, DungeonActivityRules.Clock, out message);
        if (save == null || save.activeMission != null) { message = "Conclua a missão atual primeiro."; return false; }
        if (!save.tutorialCompleted || save.highestTowerFloor < 5)
        { message = "Dungeons diárias são liberadas após concluir o andar 5."; return false; }
        var party = new List<HeroInstance>();
        var seen = new HashSet<string>();
        foreach (string id in save.partyHeroIds)
        {
            HeroInstance hero = Find(save, id);
            if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || !seen.Add(id)) continue;
            party.Add(hero);
        }
        if (party.Count == 0) { message = "Monte uma equipe antes da dungeon diária."; return false; }
        int floor = Math.Max(1, Math.Min(save.highestTowerFloor, 5 + save.campaignDay % Math.Max(1, save.highestTowerFloor - 4)));
        int seed = unchecked(save.worldSeed ^ save.campaignDay * 982451653 ^ 0x0DA11E5);
        save.activeMission = MissionSimulation.Create(party, seed, floor, save, false);
        DailyDungeonRules.Configure(save.activeMission, save);
        save.activeMission.replayingFloor = false;
        save.missionInProgress = true;
        save.missionsStarted++;
        message = DailyDungeonRules.DungeonName(save.activeMission.dailyDungeonType, save.activeMission.dailyDungeonDifficulty) + " aberta: " +
            DailyDungeonRules.MaterialText(save.activeMission) + ". É repetível hoje e permite sair a qualquer momento.";
        return true;
    }

    public static bool StartExplorationDungeon(GameSaveData save, int milestone, out string message)
    {
        if (DungeonActivityRules.Enabled(save)) { message = DungeonText.Source("usePlanner"); return false; }
        if (save == null || save.activeMission != null) { message = "Conclua a missão atual primeiro."; return false; }
        if (!ExplorationDungeonRules.IsUnlocked(save, milestone))
        { message = "Esta dungeon de exploração ainda não foi revelada."; return false; }
        if (ExplorationDungeonRules.IsCompleted(save, milestone))
        { message = "A dungeon de exploração do marco " + milestone + " já foi concluída nesta campanha."; return false; }
        var party = new List<HeroInstance>();
        var seen = new HashSet<string>();
        foreach (string id in save.partyHeroIds)
        {
            HeroInstance hero = Find(save, id);
            if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || !seen.Add(id)) continue;
            party.Add(hero);
        }
        if (party.Count == 0) { message = "Monte uma equipe antes da dungeon de exploração."; return false; }
        int seed = unchecked(save.worldSeed ^ milestone * 982451653 ^ 0x45A10E);
        save.activeMission = MissionSimulation.Create(party, seed, Math.Max(1, milestone), save, false);
        ExplorationDungeonRules.Configure(save.activeMission, save, milestone);
        save.activeMission.replayingFloor = false;
        save.missionInProgress = true;
        save.missionsStarted++;
        message = "Dungeon de exploração do marco " + milestone + " aberta. É uma expedição única com inimigos, materiais raros e pedras de avanço.";
        return true;
    }

    public static bool StartTutorialReplay(GameSaveData save, out string message)
    {
        if (FtueRules.Active(save))
        { message = GameText.GetSource("prologue77.archive.pending"); return false; }
        if (save == null || save.activeMission != null)
        { message = "Conclua a missão atual antes de rever o prólogo."; return false; }
        if (TutorialRules.Hero(save) == null) TutorialRules.InitializeNewSave(save, true);
        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        save.activeMission = TutorialRules.CreateMission(save, true);
        if (save.activeMission == null) { message = "Não foi possível recuperar o sobrevivente do prólogo."; return false; }
        save.missionInProgress = true;
        save.missionsStarted++;
        message = "Prólogo reaberto. Recompensas de primeira conclusão não serão repetidas.";
        return true;
    }

    public static int GemReward(GameSaveData save)
    {
        int floor = save != null && save.activeMission != null ? save.activeMission.floor : TowerRules.SelectedFloor(save);
        MissionRun run = save == null ? null : save.activeMission;
        EconomyBalanceRecord balance = BalanceCatalog.Economy;
        if (run != null && run.isSpecialMission) return balance.gemSpecialBase + floor / balance.gemSpecialFloorDivisor;
        if (floor > 0 && floor % 10 == 0) return balance.gemTenthBase + floor / balance.gemTenthFloorDivisor;
        if (floor > 0 && floor % 5 == 0) return balance.gemFifthBase + floor / balance.gemFifthFloorDivisor;
        return balance.gemStandardBase + floor / balance.gemStandardFloorDivisor;
    }

    public static int SupplyReward(GameSaveData save)
    {
        int floor = save != null && save.activeMission != null ? save.activeMission.floor : TowerRules.SelectedFloor(save);
        return BalanceCatalog.Economy.supplyRewardBase + floor / BalanceCatalog.Economy.supplyFloorDivisor;
    }

    public static int GoldReward(GameSaveData save)
    {
        int floor = save != null && save.activeMission != null ? save.activeMission.floor : TowerRules.SelectedFloor(save);
        EconomyBalanceRecord balance = BalanceCatalog.Economy;
        int reward = balance.goldRewardBase + floor * balance.goldRewardPerFloor;
        if (save != null && save.activeMission != null && save.activeMission.isSpecialMission)
            reward = reward * balance.specialGoldNumerator / balance.specialGoldDenominator;
        return reward;
    }

    /// <summary>General construction stock brought back by a completed expedition.</summary>
    public static int ConstructionMaterialsEarned(MissionRun run, bool won)
    {
        if (run == null) return 0;
        if (!DailyDungeonRules.IsGathering(run)) return Math.Max(0, run.materialsCollected);
        // Delivered daily cargo now also feeds city construction. Undelivered
        // cargo is still lost on exit, preserving the portal extraction rule.
        return Math.Max(0, run.dailyMaterialDelivered * BalanceCatalog.Economy.dailyCargoMaterialMultiplier +
            (won ? BalanceCatalog.Economy.dailyWinMaterialBonus : 0));
    }

    public static bool SettleMission(GameSaveData save, out string message)
    {
        MissionRun run = save.activeMission;
        if (run == null || run.settled || run.phase == MissionPhase.Active)
        { message = "Não há uma missão concluída para receber."; return false; }
        var returnSnapshot = MissionReturnSummaryRules.Capture(save, run);
        bool won = run.phase == MissionPhase.Victory;
        bool safeGathering = DungeonActivityRules.SafeGathering(run);
        // Daily/weekly safety is explicit in P06; never applies to Tower, contracts or old replay snapshots.
        if (safeGathering) foreach (var unit in run.heroes)
            if (unit.dead || unit.nearDeath || unit.hp <= 0)
            { unit.dead = unit.nearDeath = unit.bleeding = false; unit.hp = unit.maxHp; unit.bleedOutTime = 0; }
        if (!won && run.phase == MissionPhase.Defeat && run.isSpecialMission)
        {
            foreach (CombatUnit deployed in run.heroes)
            {
                if (deployed == null) continue;
                bool newlyDead = !deployed.dead;
                if (newlyDead && MortalityRules.Enabled(run)) deployed.fatalCause = HeroDeathCause.SpecialMissionFailure;
                deployed.dead = true;
                deployed.nearDeath = false;
                deployed.bleeding = false;
                deployed.hp = 0;
                if (newlyDead && deployed.id != null) GameEventBus.Publish(new HeroDied(run.floor, deployed.id));
            }
            run.lastEvent = CampaignEventText.Source("specialFailure", save, null, GameText.Arg("floor", run.floor));
        }
        bool gatheringDungeon = DailyDungeonRules.IsGathering(run);
        bool towerRun = !run.isDailyMission && !gatheringDungeon && !run.isTutorial && !run.isTutorialFirstFloor;
        if (towerRun) TowerRules.RecordDiscovery(save, run, won);
        bool firstClear = towerRun && won && run.floor > save.highestTowerFloor;
        bool guided = run.isTutorialFirstFloor;
        bool tutorialBattle = run.isTutorial || guided;
        bool firstDailyDungeonClear = run.isDailyDungeon && save.dailyDungeonCompletedDay < save.campaignDay;
        int gems = safeGathering ? DungeonActivityRules.Gems(save, run, won) : run.isExplorationDungeon ? (won ? ExplorationDungeonRules.GemReward(run.explorationMilestoneFloor) : 0) :
            run.isDailyDungeon ? (won ? (firstDailyDungeonClear ? 4 : 1) : 0) :
            run.isDailyMission ? (won ? GemIncomeRules.Contract(run.floor) : 0) : run.isTutorialReplay ? 0 :
            run.gemsCollected + (won && !tutorialBattle ? GemReward(save) : 0);
        int gold = run.isExplorationDungeon ? Math.Max(80, run.dailyMaterialDelivered * 35 + (won ? 400 + run.explorationMilestoneFloor * 40 : 0)) :
            run.isDailyDungeon ? Math.Max(30, run.dailyMaterialDelivered * 20 + (won ? 90 : 0)) :
            run.isDailyMission ? run.goldCollected + (won ? 220 + run.floor * 35 : 0) : run.isTutorialReplay ? 0 :
            run.goldCollected + (won && !tutorialBattle ? GoldReward(save) : tutorialBattle ? 0 : run.roomsCleared * 40);
        int supplies = run.suppliesCollected + (won && !tutorialBattle && !gatheringDungeon ? SupplyReward(save) : 0);
        int experience = run.isTutorialReplay ? 0 : run.isTutorial ? 10 : guided ? 15 : run.isExplorationDungeon && won ?
            35 + run.explorationMilestoneFloor * 3 : run.isDailyDungeon ? (won ? 18 + run.floor * 2 : 6) : won ? 20 + run.roomsCleared * 10 + run.floor * 5 :
            run.phase == MissionPhase.Defeat ? 10 + run.roomsCleared * 3 : run.roomsCleared * 2;
        int fatigue = Math.Min(45, 12 + run.roomsCleared * 6);
        var participants = new List<HeroInstance>();
        var consequences = new List<string>();
        save.lastGroupEliminated = false;
        save.lastEliminationFloor = 0;
        save.lastFloorsClimbed = 0;
        if (save.recentDeathIds == null) save.recentDeathIds = new List<string>();
        save.recentDeathIds.Clear();
        foreach (CombatUnit unit in run.heroes)
        {
            HeroInstance hero = Find(save, unit.id);
            if (hero == null || !hero.isAlive) continue;
            EquipmentInstance usedEquipment = EquipmentGachaRules.Find(save, unit.mainEquipmentId);
            EquipmentInstance brokenPrimary = EquipmentGachaRules.Find(save, unit.brokenPrimaryEquipmentId);
            if (brokenPrimary != null)
            {
                EquipmentGachaRules.EnsureCondition(brokenPrimary);
                brokenPrimary.durability = 0;
                consequences.Add(CampaignEventText.Source("brokenReserve", save, hero, GameText.Arg("item", brokenPrimary.displayName)));
            }
            if (unit.carriedConsumables != null && unit.carriedConsumables.Count > 0)
                CargoItemRules.SettleMissionLoadout(save, hero, unit, consequences);
            else if (unit.consumableUsed && !string.IsNullOrWhiteSpace(unit.consumableId))
            {
                // Legacy active missions still settle their one pre-v0.42 dose.
                PotionInstance usedPotion = MagicFacilityRules.Find(save, unit.consumableId);
                if (usedPotion != null) usedPotion.quantity = Math.Max(0, usedPotion.quantity - 1);
                hero.equippedConsumableId = null;
            }
            if (usedEquipment != null)
            {
                EquipmentGachaRules.EnsureCondition(usedEquipment);
                usedEquipment.durability = Math.Max(0, Math.Min(usedEquipment.maxDurability, unit.weaponDurability));
                usedEquipment.sharpness = Math.Max(0, Math.Min(100, unit.weaponSharpness));
                usedEquipment.rust = Math.Max(0, Math.Min(100, unit.weaponRust));
                if (unit.weaponBroken) consequences.Add(CampaignEventText.Source("broken", save, null, GameText.Arg("item", usedEquipment.displayName)));
            }
            if (MortalityRules.Enabled(run) && !unit.dead && (unit.nearDeath && unit.bleedOutTime <= 0 || unit.hp <= 0 && !unit.nearDeath))
                MortalityRules.MarkDead(run, unit, unit.bleeding ? HeroDeathCause.Hemorrhage : HeroDeathCause.FatalWound);
            hero.currentHealth = Math.Max(1, Math.Min(hero.maxHealth, unit.hp));
            int stressGain = unit.hp <= 0 ? 30 : won ? Math.Max(1, run.roomsCleared) : 12 + run.roomsCleared * 2;
            hero.stress = Math.Min(100, hero.stress + stressGain);
            // Fatigue matters inside the expedition, but the Nexus restores the
            // body on return. Trauma and mental consequences remain persistent.
            hero.fatigue = Math.Min(100, hero.fatigue + fatigue);
            int traumaGain = unit.hp <= 0 ? Math.Min(40, 20 + run.floor * 2) : run.phase == MissionPhase.Defeat ?
                12 : unit.combatInjury != CombatInjury.None ? 8 : won ? 1 : 4;
            hero.trauma = Math.Min(100, hero.trauma + traumaGain);
            if (unit.friendlyFireAttacks > 0)
            {
                hero.furyIncidents += unit.friendlyFireAttacks;
                hero.stress = Math.Min(100, hero.stress + 8 * unit.friendlyFireAttacks);
                hero.trauma = Math.Min(100, hero.trauma + 4 * unit.friendlyFireAttacks);
                HeroIdentityRules.AddMentalScar(hero, "Fúria contra um aliado no andar " + run.floor);
                consequences.Add(CampaignEventText.Source("fury", save, hero, GameText.Arg("count", unit.friendlyFireAttacks)));
            }
            if (unit.dead)
            {
                hero.isAlive = false;
                hero.currentHealth = 0;
                hero.deathFloor = run.floor;
                hero.deathEpitaph = HeroIdentityRules.FixedDeathEpitaph(hero);
                hero.deathReason = "Causa da morte — " + (!string.IsNullOrWhiteSpace(unit.lastFriendlyAttackerName) ?
                    "ferimentos causados por " + unit.lastFriendlyAttackerName + " durante um conflito interno no andar " + run.floor + "." :
                    unit.combatInjury == CombatInjury.InternalBleeding || unit.bleeding ?
                    "hemorragia não contida no andar " + run.floor + "." : "ferimentos fatais sofridos no andar " + run.floor + ".");
                save.nexusEventText = CampaignEventText.Source("memorial", save, hero, GameText.Arg("floor", run.floor));
                if (MortalityRules.Enabled(run) && unit.fatalCause != HeroDeathCause.Unknown)
                    hero.deathReason = GameText.GetSource(MortalityRules.CauseKey(unit.fatalCause));
                consequences.Add(hero.deathEpitaph + " " + hero.deathReason);
                save.recentDeathIds.Add(hero.instanceId);
            }
            else if (unit.nearDeath || unit.hp <= 0)
            {
                HeroIdentityRules.RecordHealedInjury(hero, run.floor, "Estado de quase-morte");
                consequences.Add(CampaignEventText.Source("nearDeath", save, hero));
            }
            HeroIdentityRules.RecordMission(hero, run, unit, won);
            if (run.featRulesVersion > 0)
            {
                string featOutcome = FeatRules.SettleHero(save, hero, unit, run, won);
                if (!string.IsNullOrEmpty(featOutcome)) consequences.Add(featOutcome);
            }
            if (!hero.isAlive) continue;
            string weaponDevelopment = HeroDevelopmentRules.RecordMissionUse(hero, unit.weapon, unit.offHandWeapon,
                unit.weaponPracticeActions, unchecked(run.seed ^ hero.visualSeed ^ run.floor * 104729));
            if (!string.IsNullOrEmpty(weaponDevelopment)) consequences.Add(weaponDevelopment);
            string dutyDevelopment = HeroDevelopmentRules.RecordDutyExperience(hero, unit.squadDuty,
                Math.Max(1, unit.weaponPracticeActions + unit.kills * 2 + unit.healingDone / 12),
                unchecked(run.seed ^ hero.visualSeed ^ run.floor * 48611));
            if (!string.IsNullOrEmpty(dutyDevelopment)) consequences.Add(dutyDevelopment);
            string fieldDevelopment = HeroDevelopmentRules.RecordFieldExperience(hero, unit.huntingActions,
                unit.gatheringActions, unchecked(run.seed ^ hero.visualSeed ^ run.floor * 982451653));
            if (!string.IsNullOrEmpty(fieldDevelopment)) consequences.Add(fieldDevelopment);
            string crisisDevelopment = HeroDevelopmentRules.ResolveCrisisAwakening(hero, unit,
                unchecked(run.seed ^ hero.visualSeed ^ run.floor * 32452843));
            if (!string.IsNullOrEmpty(crisisDevelopment)) consequences.Add(crisisDevelopment);
            if (won && !string.IsNullOrWhiteSpace(unit.capturedMountType))
            {
                hero.ownedMountType = unit.capturedMountType;
                hero.ridingExperience = Math.Max(0, hero.ridingExperience) + (unit.trainedRider ? 3 : 1);
                consequences.Add(CampaignEventText.Source("mount", save, hero, GameText.Arg("mount", unit.capturedMountType),
                    GameText.Arg("detail", unit.trainedRider ? " e já sabe conduzi-la." : ", mas precisa aprender Hipismo para usá-la com eficiência.")));
            }
            if (traumaGain >= 8)
            {
                HeroIdentityRules.AddMentalScar(hero, "Eco traumático do andar " + run.floor);
                consequences.Add(CampaignEventText.Source("trauma", save, hero, GameText.Arg("state", MentalStateRules.TraumaName(hero.trauma))));
            }
            if (unit.hp > 0 && unit.combatInjury != CombatInjury.None)
            {
                HeroIdentityRules.RecordHealedInjury(hero, run.floor, MissionSimulation.CombatInjuryName(unit.combatInjury));
                consequences.Add(CampaignEventText.Source("injury", save, hero, GameText.Arg("injury", MissionSimulation.CombatInjuryName(unit.combatInjury).ToLowerInvariant())));
            }
            hero.currentHealth = hero.maxHealth;
            hero.fatigue = 0;
            hero.injuryDays = 0;
            hero.injurySeverity = 0;
            hero.injuryType = InjuryType.None;
            string mentalOutcome = MentalStateRules.ResolveAfterMission(hero);
            if (!string.IsNullOrEmpty(mentalOutcome)) consequences.Add(mentalOutcome);
            participants.Add(hero);
            hero.enemiesDefeated += unit.kills;
            if (won && !run.isTutorialReplay) hero.missionsCompleted++;
            hero.potentialRevealed |= hero.missionsCompleted >= 2 || hero.trainingSessions >= 3;
            if (experience > 0) AddExperience(hero, experience);
            if (won && unit.id == run.mvpHeroId)
            {
                hero.mvpCount++;
                hero.lastMvpFloor = run.floor;
            }
            if (won && hero.traits != null)
            {
                HeroTraitInstance hidden = hero.traits.Find(trait => trait != null && !trait.isRevealed);
                if (hidden != null && hero.missionsCompleted >= 2) hidden.isRevealed = true;
            }
        }
        bool groupEliminated = run.phase == MissionPhase.Defeat && run.heroes.Count > 0;
        if (groupEliminated)
        {
            foreach (CombatUnit unit in run.heroes)
            {
                HeroInstance deployed = Find(save, unit.id);
                if (deployed != null && deployed.isAlive) { groupEliminated = false; break; }
            }
        }
        if (groupEliminated)
        {
            save.lastGroupEliminated = true;
            save.lastEliminationFloor = run.floor;
            save.lastFloorsClimbed = run.floor;
        }
        if (run.featRulesVersion > 0)
        {
            string accountFeats = FeatRules.SettleAccount(save, run, won, firstClear,
                participants.Count > 0 ? participants[0] : null);
            if (!string.IsNullOrEmpty(accountFeats)) consequences.Add(accountFeats);
        }
        save.gems += gems;
        if (save.potions != null) save.potions.RemoveAll(item => item == null || item.quantity <= 0);
        save.gold += gold;
        save.trainingSupplies += supplies;
        int constructionMaterials = ConstructionMaterialsEarned(run, won);
        if (SettlementRules.Enabled(save)) constructionMaterials = constructionMaterials * SettlementContent.Data.materialsRewardPercent / 100;
        if (SettlementRules.Enabled(save) && run.isDailyDungeon && run.dailyMaterialDelivered > 0)
            save.settlement.wheatStock += Math.Max(1, run.dailyMaterialDelivered / 3);
        save.nexusMaterials += constructionMaterials;
        save.heroEssence += run.essenceCollected;
        RankedMaterialInstance rankedReward = won && !tutorialBattle && towerRun ? RankedMaterialRules.AwardForFloor(save, run) : null;
        RankedMaterialInstance dailyReward = run.isDailyDungeon && run.dailyMaterialDelivered > 0 ? RankedMaterialRules.AwardDaily(save, run) : null;
        RankedMaterialInstance explorationRareReward = run.isExplorationDungeon && run.dailyMaterialDelivered > 0 ? RankedMaterialRules.Add(save,
            run.dailyMaterialKind, RankedMaterialRules.FixedRank(run.dailyMaterialKind), Math.Max(2, run.dailyMaterialDelivered / 2),
            "Dungeon de exploração • marco " + run.explorationMilestoneFloor) : null;
        RankedMaterialInstance advancementReward = run.isExplorationDungeon && won ? RankedMaterialRules.Add(save,
            ExplorationDungeonRules.AdvancementStoneFor(run.explorationMilestoneFloor), EquipmentRank.F,
            1 + run.explorationMilestoneFloor / 50, "Dungeon de exploração • marco " + run.explorationMilestoneFloor) : null;
        RankedMaterialInstance meatReward = gatheringDungeon && run.meatCollected > 0 && (!SettlementRules.Enabled(save) || run.isDailyDungeon) ? RankedMaterialRules.Add(save,
            RankedMaterialKind.RawMeat, EquipmentRank.F, run.meatCollected, run.isExplorationDungeon ? "Caça na exploração" : "Caça na dungeon diária") : null;
        // Replaying a floor reproduces its complete reward table. Progression
        // still advances only on the first clear, but milestone loot is not
        // silently replaced by an inferior replay version.
        int sealsGained = towerRun && won && run.floor % 10 == 0 ? 1 : 0;
        int coresGained = towerRun && won && run.floor == TowerRules.MaxFloor ? 1 : 0;
        save.transcendenceSeals += sealsGained;
        save.apexCores += coresGained;
        MemorialRules.Settle(save, run);
        HeroIdentityRules.RecordSharedExpedition(participants, won, run.solidarityBonus);
        HeroRelationshipRules.EvaluateAfterMission(save, participants, won);
        if (run.isDailyMission && won)
        {
            save.dailyMissionCompletedDay = save.campaignDay;
            save.dailyMissionAttempts++;
        }
        if (run.isDailyDungeon && won)
        {
            save.dailyDungeonCompletedDay = save.campaignDay;
            save.dailyDungeonAttempts++;
        }
        if (run.isExplorationDungeon && won)
        {
            if (save.completedExplorationDungeons == null) save.completedExplorationDungeons = new List<int>();
            if (!save.completedExplorationDungeons.Contains(run.explorationMilestoneFloor))
                save.completedExplorationDungeons.Add(run.explorationMilestoneFloor);
        }
        if (won && run.isTutorial && !run.isTutorialReplay && !run.isFtuePrologue)
        {
            save.introductionCleared = true;
            save.tutorialStage = (int)TutorialStage.AdvancedSummon;
            save.nexusEventText = CampaignEventText.Source("tutorialReward", save);
        }
        else if (won && guided)
        {
            save.introductionCleared = true;
            save.highestTowerFloor = Math.Max(save.highestTowerFloor, 1);
            save.selectedTowerFloor = Math.Min(TowerRules.MaxFloor, save.highestTowerFloor + 1);
            save.towerRunsCompleted++;
            TutorialRules.RecordFirstFloor(save);
        }
        else if (won && towerRun)
        {
            bool revealName = save.highestTowerFloor < 10 && run.floor >= 10;
            save.introductionCleared = true;
            save.highestTowerFloor = Math.Max(save.highestTowerFloor, run.floor);
            if (firstClear) save.selectedTowerFloor = Math.Min(TowerRules.MaxFloor, save.highestTowerFloor + 1);
            save.towerRunsCompleted++;
            if (revealName)
            {
                string reveal = NexusNamingRules.RevealMessage(save);
                save.nexusEventText = reveal;
                consequences.Add(reveal);
            }
        }
        TowerChallengeRules.OnSettled(save, run, won, firstClear);
        ReturnRules.SettleMission(save, run, won, DungeonActivityRules.Clock);
        PrologueFlowRules.Settled(save, run, won);
        run.settled = true;
        save.activeMission = null;
        save.missionInProgress = false;
        new PartySelection(save.heroes, save.partyHeroIds).Normalize();
        string resources = ", +" + constructionMaterials + " materiais, +" + run.essenceCollected + " essência" +
            (rankedReward == null ? "" : ", +" + RankedMaterialRules.MaterialLabel(rankedReward.kind)) +
            (sealsGained > 0 ? ", +1 Selo da Deusa" : "") + (coresGained > 0 ? ", +1 Núcleo do Ápice" : "");
        string consequenceText = consequences.Count == 0 ? "" : " " + string.Join(" ", consequences);
        string dailyRankedText = dailyReward == null ? "nenhum material ranqueado" :
            RankedMaterialRules.MaterialLabel(dailyReward.kind) + " x" + Math.Max(1, run.dailyMaterialDelivered / 2);
        string explorationText = explorationRareReward == null ? "nenhum depósito entregue" :
            RankedMaterialRules.MaterialLabel(explorationRareReward.kind) + " x" + Math.Max(2, run.dailyMaterialDelivered / 2) +
            (advancementReward == null ? "" : " e " + RankedMaterialRules.MaterialLabel(advancementReward.kind));
        if (!string.IsNullOrWhiteSpace(run.nextFloorClue)) consequenceText += CampaignEventText.Source("clue", save, null, GameText.Arg("clue", run.nextFloorClue));
        string eliminationText = groupEliminated ? "\n" + GroupEliminationMessage(save.lastFloorsClimbed) : "";
        string resultKey = won && run.isTutorialReplay ? "prologueReplay" : won && run.isTutorial ? "prologueWin" :
            won && guided ? "guidedWin" : won && run.isExplorationDungeon ? "explorationWin" :
            run.isExplorationDungeon && explorationRareReward != null ? "explorationReturn" : run.isExplorationDungeon ? "explorationEmpty" :
            won && run.isDailyDungeon ? "dailyWin" : run.isDailyDungeon && dailyReward != null ? "dailyReturn" : run.isDailyDungeon ? "dailyEmpty" :
            won && run.isDailyMission ? "contractWin" : won ? "floorWin" : "return";
        message = CampaignEventText.Source(resultKey, save, null, GameText.Arg("floor", run.floor), GameText.Arg("mvp", MissionSimulation.MvpText(run)),
            GameText.Arg("gems", gems), GameText.Arg("gold", gold), GameText.Arg("materials", constructionMaterials), GameText.Arg("supplies", supplies),
            GameText.Arg("xp", experience), GameText.Arg("resources", resources), GameText.Arg("consequences", consequenceText),
            GameText.Arg("elimination", eliminationText), GameText.Arg("count", run.dailyMaterialDelivered),
            GameText.Arg("loot", run.isExplorationDungeon ? explorationText : dailyRankedText),
            GameText.Arg("meat", meatReward == null ? "." : $", mais Carne Fresca(F) x{run.meatCollected}."));
        MissionReturnSummaryRules.Complete(save, returnSnapshot, MissionReturnSummaryRules.Activity(run),
            run.isExplorationDungeon ? run.explorationMilestoneFloor : run.floor, won);
        return true;
    }

    public static string GroupEliminationMessage(int floorsClimbed)
    {
        return CampaignEventText.Source("elimination", null, null, GameText.Arg("count", Math.Max(0, floorsClimbed)));
    }

    public static void AddExperience(HeroInstance hero, int amount)
    {
        HeroIdentityRules.UpgradeHero(hero);
        hero.experience += HeroIdentityRules.AdjustExperience(hero, amount);
        while (hero.level < NexusRules.LevelCap(hero) && hero.experience >= ExperienceRequired(hero))
        {
            hero.experience -= ExperienceRequired(hero);
            hero.level++;
            HeroDevelopmentRules.ApplyLevelGrowth(hero);
            HeroClassRules.ApplyLevelGrowth(hero);
            if (!HeroProgressionRules.Enabled(hero) && hero.growthType == HeroGrowthType.Specialist)
            {
                if (hero.role == HeroRole.Guardian) { hero.defense++; hero.resistance++; }
                else if (hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support) { hero.focus++; hero.intelligence++; }
                else { hero.attack++; hero.strength++; }
            }
            if (hero.potential >= 80 && hero.level % 2 == 0) hero.maxHealth += 3;
            hero.currentHealth = Math.Min(hero.maxHealth, hero.currentHealth + 8);
        }
    }

    public static int ExperienceRequired(int level) => HeroBalanceRules.ExperienceRequired(level, 1);

    public static int ExperienceRequired(HeroInstance hero)
    {
        if (hero == null) return ExperienceRequired(1);
        return HeroBalanceRules.ExperienceRequired(hero.level, hero.starGrade);
    }
}
