using System;
using System.Collections.Generic;

public enum TutorialStage
{
    BurningVillage = 0,
    VillageCombat = 1,
    AdvancedSummon = 2,
    PartyFormation = 3,
    FirstTowerFloor = 4,
    Synthesis = 5,
    Completed = 6
}

public static class TutorialRules
{
    public const int CurrentVersion = 2;
    public const int AdvancedSummonGift = 500;
    static readonly string[] Names = { "Jenna Vale", "Aren Morn", "Mira Dorn", "Kael Wynn", "Sena Briar", "Ronan Vhal" };
    static readonly string[] Settlements = { "Vila de Lorn", "Aldeia de Brumaviva", "Cidade Baixa de Aster", "Povoado de Nym", "Distrito de Meral" };

    public static TutorialStage Stage(GameSaveData save)
    {
        if (save == null) return TutorialStage.Completed;
        if (save.tutorialCompleted) return TutorialStage.Completed;
        return (TutorialStage)Math.Max(0, Math.Min((int)TutorialStage.Completed, save.tutorialStage));
    }

    public static void InitializeNewSave(GameSaveData save, bool preserveParty = false)
    {
        if (save == null) return;
        WorldGenerationRules.UpgradeSave(save);
        if (save.heroes == null) save.heroes = new List<HeroInstance>();
        if (save.partyHeroIds == null) save.partyHeroIds = new List<string>();
        HeroInstance existing = Hero(save);
        if (existing != null) return;

        bool previousCompleted = save.tutorialCompleted;
        int previousStage = save.tutorialStage;
        if (!string.IsNullOrEmpty(save.tutorialHeroId)) save.tutorialHeroId = null;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ 0x17A110));
        HeroRace race = random.Range(0, 100) < save.worldHumanPercent ? HeroRace.Human : (HeroRace)(1 + random.Range(0, 7));
        string settlement = Settlements[random.Range(0, Settlements.Length)];
        var hero = new HeroInstance
        {
            instanceId = "tutorial_" + unchecked((uint)save.worldSeed).ToString("x8"),
            sourceCharacterId = "tutorial-survivor",
            displayName = Names[random.Range(0, Names.Length)],
            origin = settlement + " • " + save.worldName,
            background = "era um guarda novato quando atacantes desconhecidos incendiaram " + settlement,
            appearance = "roupas simples cobertas de cinzas, olhar assustado e uma arma de treinamento",
            profession = "Guarda novato",
            gender = (HeroGender)random.Range(0, 3),
            role = HeroRole.Duelist,
            temperament = HeroTemperament.Brave,
            race = race,
            raceVersion = WorldGenerationRules.CurrentProfileVersion,
            isTutorialHero = true,
            starGrade = 1,
            level = 1,
            potential = 58,
            maxHealth = 74,
            currentHealth = 74,
            attack = 9,
            defense = 5,
            agility = 9,
            focus = 7,
            willpower = 8,
            strength = 9,
            intelligence = 7,
            resistance = 5,
            primarySkillName = "Esgrima inferior",
            primarySkillLevel = 1,
            morale = 62,
            trust = 15,
            weapon = HeroWeapon.ShortSword,
            armor = HeroArmor.Cloth,
            skills = new List<string>(),
            abilities = new List<HeroSkillInstance>(),
            traits = new List<HeroTraitInstance>()
        };
        HeroIdentityRules.InitializeGenerated(hero, unchecked(save.worldSeed ^ 0x51E1));
        hero.profession = "Guarda novato";
        hero.race = race;
        hero.raceVersion = WorldGenerationRules.CurrentProfileVersion;
        hero.isTutorialHero = true;
        save.heroes.Add(hero);
        if (!preserveParty)
        {
            save.partyHeroIds.Clear();
            save.partyHeroIds.Add(hero.instanceId);
        }
        save.tutorialHeroId = hero.instanceId;
        save.tutorialFlowVersion = CurrentVersion;
        if (preserveParty)
        {
            save.tutorialCompleted = previousCompleted;
            save.tutorialStage = previousStage;
        }
        else
        {
            save.tutorialStage = (int)TutorialStage.BurningVillage;
            save.tutorialCompleted = false;
            save.nexusEventText = CampaignEventText.Source("lifeFound", null, null, GameText.Arg("place", settlement));
        }
    }

    public static HeroInstance Hero(GameSaveData save)
    {
        return save == null || save.heroes == null ? null : save.heroes.Find(hero => hero != null && hero.instanceId == save.tutorialHeroId);
    }

    public static HeroInstance AdvancedHero(GameSaveData save)
    {
        return save == null || save.heroes == null ? null : save.heroes.Find(hero => hero != null && hero.instanceId == save.tutorialAdvancedHeroId);
    }

    public static string Briefing(GameSaveData save)
    {
        HeroInstance hero = Hero(save);
        string name = hero == null ? "O sobrevivente" : hero.displayName;
        string origin = hero == null ? "a vila" : hero.origin.Split('•')[0].Trim();
        switch (Stage(save))
        {
            case TutorialStage.AdvancedSummon:
                return "Isel trouxe " + name + " ao Nexus e entregou " + AdvancedSummonGift +
                    " gemas. Abra INVOCAR e use a INVOCAÇÃO AVANÇADA, que invoca um herói de 2 a 5 estrelas.";
            case TutorialStage.PartyFormation:
                return "A invocação respondeu. Abra EQUIPE e adicione o novo herói ao lado de " + name +
                    ". A primeira posição será o líder controlado pelo jogador.";
            case TutorialStage.FirstTowerFloor:
                return "A formação está pronta. Entre no andar 1: três " +
                    WorldGenerationRules.EnemyFamilyName(save.worldEnemyArchetype) +
                    " básicos deste mundo guardam a passagem.";
            case TutorialStage.Synthesis:
                return "O primeiro andar foi vencido. No NEXUS, abra a CÂMARA DE SÍNTESE, escolha um herói base e outro como MATERIAL. " +
                    "O material será destruído; seus atributos alimentarão a base e uma habilidade poderá ser herdada.";
            case TutorialStage.Completed:
                return "Treinamento concluído. A Torre possui 100 andares e agora todas as rotas estão abertas.";
            default:
                return WorldGenerationRules.Introduction(save) + "\n\n" + name + " é um herói de 1 estrela. " + origin +
                    " está em ruínas e em chamas após o ataque de um inimigo desconhecido. Sobreviva ao primeiro combate e descubra por que o Nexus o observa.";
        }
    }

    public static string Guidance(GameSaveData save)
    {
        switch (Stage(save))
        {
            case TutorialStage.AdvancedSummon: return "ISEL • Use as 500 gemas recebidas em INVOCAR > INVOCAÇÃO AVANÇADA.";
            case TutorialStage.PartyFormation: return "ISEL • Abra EQUIPE e forme um grupo com o sobrevivente e o herói recém-invocado.";
            case TutorialStage.FirstTowerFloor: return "ISEL • Abra TORRE e inicie o andar 1 contra três inimigos básicos deste mundo.";
            case TutorialStage.Synthesis: return "ISEL • Abra SÍNTESE no Nexus, escolha recipiente e MATERIAL. A dupla confirmação destrói o material e pode transmitir uma habilidade.";
            case TutorialStage.Completed: return "ISEL • Treinamento concluído. Suas decisões a partir daqui são permanentes.";
            default: return "ISEL • Salve o sobrevivente da vila em chamas.";
        }
    }

    public static bool CanUseStandardSummon(GameSaveData save) => Stage(save) != TutorialStage.AdvancedSummon;
    public static bool CanUseAdvancedSummon(GameSaveData save) => Stage(save) == TutorialStage.AdvancedSummon || Stage(save) == TutorialStage.Completed;

    public static void RecordAdvancedSummon(GameSaveData save, HeroInstance hero)
    {
        if (save == null || hero == null || Stage(save) != TutorialStage.AdvancedSummon) return;
        HeroSkillRules.Ensure(hero);
        if (hero.abilities == null || hero.abilities.Count == 0)
            HeroSkillRules.AddAbility(hero, "Fundamentos de " + hero.profession, "Conhecimento", hero.profession);
        save.tutorialAdvancedHeroId = hero.instanceId;
        save.tutorialStage = (int)TutorialStage.PartyFormation;
        save.nexusEventText = CampaignEventText.Source("advancedHero", null, null, GameText.Arg("hero", hero.displayName));
        GameEventBus.Publish(new TutorialStepCompleted(TutorialStage.AdvancedSummon));
    }

    public static bool RecordPartyFormation(GameSaveData save)
    {
        if (save == null || Stage(save) != TutorialStage.PartyFormation || save.partyHeroIds == null) return false;
        HeroInstance survivor = Hero(save);
        HeroInstance advanced = AdvancedHero(save);
        if (survivor == null || advanced == null || !save.partyHeroIds.Contains(survivor.instanceId) ||
            !save.partyHeroIds.Contains(advanced.instanceId)) return false;
        save.tutorialStage = (int)TutorialStage.FirstTowerFloor;
        save.nexusEventText = CampaignEventText.Source("partyConfirmed", null, null, GameText.Arg("enemy", WorldGenerationRules.EnemyFamilyName(save.worldEnemyArchetype)));
        GameEventBus.Publish(new TutorialStepCompleted(TutorialStage.PartyFormation));
        return true;
    }

    public static MissionRun CreateMission(GameSaveData save, bool replay = false)
    {
        HeroInstance hero = Hero(save);
        if (hero == null) return null;
        if (!replay)
        {
            save.partyHeroIds.Clear();
            save.partyHeroIds.Add(hero.instanceId);
        }
        int seed = unchecked(save.worldSeed ^ 0x70A11A1 ^ save.missionsStarted * 7919);
        MissionRun run = MissionSimulation.CreateTutorial(hero, seed, save);
        run.isTutorialReplay = replay;
        if (!replay) save.tutorialStage = (int)TutorialStage.VillageCombat;
        return run;
    }

    public static MissionRun CreateFirstFloor(GameSaveData save, IReadOnlyList<HeroInstance> party)
    {
        if (save == null || party == null || party.Count == 0) return null;
        int seed = unchecked(save.worldSeed ^ 0x1F100A ^ (save.missionsStarted + 1) * 7919);
        return MissionSimulation.CreateGuidedFirstFloor(party, seed, save);
    }

    public static void CompleteBattle(MissionRun run)
    {
        if (run == null) return;
        run.roomsCleared = 1;
        run.expeditionComplete = true;
        run.phase = MissionPhase.Victory;
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        if (!run.isTutorialReplay && !run.isFtuePrologue)
        {
            run.gemsCollected += AdvancedSummonGift;
            run.lastEvent = CampaignEventText.Source("prologueResolved", null, null);
        }
        else run.lastEvent = run.isFtuePrologue ? GameText.GetSource("prologue77.aftermath.win") : CampaignEventText.Source("prologueArchive", null, null);
    }

    public static void CompleteFirstFloor(MissionRun run)
    {
        if (run == null) return;
        run.roomsCleared = 1;
        run.expeditionComplete = true;
        run.phase = MissionPhase.Victory;
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        run.gemsCollected += 25;
        run.materialsCollected += 6;
        MissionSimulation.DetermineMvp(run);
        run.lastEvent = CampaignEventText.Source("guidedResolved", null, null, GameText.Arg("mvp", MissionSimulation.MvpText(run)));
    }

    public static void RecordFirstFloor(GameSaveData save)
    {
        if (save == null || Stage(save) != TutorialStage.FirstTowerFloor) return;
        save.tutorialStage = (int)TutorialStage.Synthesis;
        save.nexusEventText = CampaignEventText.Source("synthesisLesson", null, null);
        GameEventBus.Publish(new TutorialStepCompleted(TutorialStage.FirstTowerFloor));
    }

    public static void RecordSynthesis(GameSaveData save, HeroInstance receiver, HeroInstance donor)
    {
        if (save == null || Stage(save) != TutorialStage.Synthesis) return;
        save.tutorialStage = (int)TutorialStage.Completed;
        save.tutorialCompleted = true;
        save.tutorialFlowVersion = CurrentVersion;
        save.nexusEventText = CampaignEventText.Source("synthesisResolved", null, null, GameText.Arg("hero", receiver.displayName), GameText.Arg("donor", donor.displayName));
        GameEventBus.Publish(new TutorialStepCompleted(TutorialStage.Synthesis));
    }
}
