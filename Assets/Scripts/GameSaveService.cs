using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Estado unico da campanha salvo em JSON. PlayerPrefs fica reservado para
/// configuracoes pequenas; a campanha usa arquivo versionado e backup.
/// </summary>
public static class GameSaveService
{
    public const int CurrentSaveVersion = GameSaveData.LatestVersion;

    private const string SaveFileName = "infinite_gacha_save.json";
    private const string BackupFileName = "infinite_gacha_save.backup.json";

    private static GameSaveData current;
    private static bool writeProtected;
    private static bool recoveredFromBackup;
    private static string validationDirectory;
    private static bool freshAccountValidation;
    private static int freshAccountSeed;
    static bool ProductionInitialization => !IsValidationSession || freshAccountValidation;
    public static string LastLoadMessage { get; private set; } = "Save ainda não carregado.";
    public static string LastSaveMessage { get; private set; } = "Nenhuma gravação nesta sessão.";
    public static bool LastSaveSucceeded { get; private set; }
    public static bool WriteProtected => writeProtected;

    public static GameSaveData Current
    {
        get
        {
            if (current == null)
                current = IsValidationSession && validationDirectory == null ? CreateValidationSave() : LoadFromDisk();
            return current;
        }
    }

    static string CampaignDirectory => validationDirectory ?? (DemoBuildRules.Enabled ? Path.Combine(Application.persistentDataPath, "DEMO") : Application.persistentDataPath);
    public static string SavePath => Path.Combine(CampaignDirectory, SaveFileName);
    public static string BackupPath => Path.Combine(CampaignDirectory, BackupFileName);
    public static bool HasSaveOnDisk => ProductionInitialization && (File.Exists(SavePath) || File.Exists(BackupPath));
    public static bool IsValidationSession => Array.Exists(Environment.GetCommandLineArgs(), value => value == "-infiniteGachaValidation");

    public static void Save()
    {
        LastSaveSucceeded = false;
        if (IsValidationSession && validationDirectory == null)
        {
            LastSaveMessage = "Sessão de validação: gravação em disco suprimida.";
            LastSaveSucceeded = true; // Isolated in-memory validation, not disk certification.
            return;
        }
        if (writeProtected)
        {
            LastSaveMessage = "Gravação bloqueada para preservar um save ilegível ou criado por versão mais nova.";
            Debug.LogWarning("GameSaveService: " + LastSaveMessage + " Use Novo Jogo somente após confirmação explícita.");
            return;
        }
        GameSaveData data = Current;
        data.Upgrade();
        if (data.testMode) TestModeRules.EnsureInfinite(data);
        data.saveVersion = CurrentSaveVersion;
        if (data.heroes == null)
            data.heroes = new List<HeroInstance>();

        try
        {
            new GameSaveDiskStore(CampaignDirectory).Write(data, recoveredFromBackup);
            recoveredFromBackup = false;
            LastSaveMessage = "Campanha salva com segurança.";
            LastSaveSucceeded = true;
        }
        catch (Exception exception)
        {
            LastSaveMessage = "Falha ao salvar: " + exception.Message;
            Debug.LogError($"GameSaveService: nao foi possivel salvar a campanha. {exception.Message}");
        }
    }

    public static void Reload()
    {
        current = LoadFromDisk();
    }

    /// Starts a fresh seeded account. Save() keeps the previous campaign in
    /// the normal backup file before replacing the active slot.
    public static void StartNewGame()
    {
        writeProtected = false;
        recoveredFromBackup = false;
        current = CreateNew();
        Save();
    }

    private static GameSaveData LoadFromDisk()
    {
        bool primaryExists = File.Exists(SavePath);
        bool backupExists = File.Exists(BackupPath);
        GameSaveData loaded = TryRead(SavePath);
        bool usedBackup = loaded == null;
        if (loaded == null) loaded = TryRead(BackupPath);
        bool created = loaded == null;
        if (created) loaded = CreateNew();

        if (loaded.randomState == 0)
            loaded.randomState = CreateSeed();

        bool newerSave = loaded.saveVersion > CurrentSaveVersion || loaded.navigationRulesVersion > 1 || loaded.worldIdentity != null && loaded.worldIdentity.encounterVersion > 1 || loaded.settlement != null && loaded.settlement.rulesVersion > 1 || loaded.progressionRulesVersion > 1 || loaded.dungeons != null && loaded.dungeons.rulesVersion > 1 || loaded.returnLoop != null && loaded.returnLoop.rulesVersion > 1;
        loaded.Upgrade();
        // Install only for future missions. Active/replay MissionRun snapshots keep their original policy.
        if (!newerSave && ProductionInitialization) loaded.navigationRulesVersion = 1;
        if (!newerSave && ProductionInitialization) SettlementRules.Install(loaded);
        if (!newerSave && ProductionInitialization) HeroProgressionRules.Install(loaded);
        if (!newerSave && ProductionInitialization) DungeonActivityRules.Install(loaded);
        if (!newerSave && ProductionInitialization) ReturnRules.Install(loaded, DungeonActivityRules.Clock);

        if (newerSave)
            Debug.LogWarning($"GameSaveService: save v{loaded.saveVersion} e mais novo que o jogo v{CurrentSaveVersion}.");

        writeProtected = created && (primaryExists || backupExists) || newerSave;
        recoveredFromBackup = !created && usedBackup;

        LastLoadMessage = created ? (primaryExists || backupExists ?
            "Os arquivos existentes não puderam ser lidos. Uma campanha temporária foi criada sem apagar os arquivos antigos." :
            "Nenhuma campanha encontrada. Pronto para iniciar um novo jogo.") :
            newerSave ? "Save criado por uma versão mais nova. Carregado em modo protegido, sem sobrescrever o arquivo." :
            usedBackup ? "Save principal indisponível; backup carregado com segurança e cópia de recuperação preparada." :
            "Campanha carregada e migrada para v" + CurrentSaveVersion + ".";

        return loaded;
    }

    private static GameSaveData TryRead(string path)
    {
        if (!File.Exists(path)) return null;

        try
        {
            var store = new GameSaveDiskStore(CampaignDirectory);
            GameSaveData data = store.Read(path);
            if (data == null && store.LastReadIssue != null)
                Debug.LogWarning("GameSaveService: " + store.LastReadIssue);
            return data;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"GameSaveService: falha ao ler '{path}'. {exception.Message}");
            return null;
        }
    }

    private static GameSaveData CreateNew()
    {
        var save = new GameSaveData
        {
            saveVersion = CurrentSaveVersion,
            mortalityRulesVersion = ProductionInitialization ? MortalityRules.CurrentVersion : 0,
            featRulesVersion = ProductionInitialization ? FeatRules.CurrentVersion : 0,
            towerChallenges = ProductionInitialization ? new TowerChallengeSave { rulesVersion = 1 } : null,
            gems = BalanceCatalog.Economy.startingGems,
            gold = BalanceCatalog.Economy.startingGold,
            randomState = CreateSeed(),
            combatControlMode = Application.isMobilePlatform ? CombatControlMode.Automatic : CombatControlMode.ManualLeader,
            heroes = new List<HeroInstance>(),
            equipmentInventory = new List<EquipmentInstance>(),
            rankedMaterials = new List<RankedMaterialInstance>()
        };
        RankedMaterialRules.InitializeNewGame(save);
        if (ProductionInitialization) save.navigationRulesVersion = 1;
        WorldGenerationRules.UpgradeSave(save);
        if (ProductionInitialization) WorldIdentityRules.InitializeNew(save, true, true);
        NexusBaseRules.InitializeNewLayout(save);
        if (ProductionInitialization)
        {
            NexusBuildingState plaza = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
            plaza.gridX = 0; plaza.gridZ = 0;
            SettlementRules.Install(save);
            HeroProgressionRules.Install(save);
        }
        TutorialRules.InitializeNewSave(save);
        if (ProductionInitialization) HeroProgressionRules.Install(save);
        if (ProductionInitialization) DungeonActivityRules.Install(save);
        if (ProductionInitialization) WorldIdentityRules.ResolveProcedural(save, TutorialRules.Hero(save));
        if (ProductionInitialization) FtueRules.InitializeNew(save);
        if (ProductionInitialization) TutorialRules.Hero(save).appearance = HeroIdentityRules.AppearanceFor(TutorialRules.Hero(save));
        if (ProductionInitialization) ReturnRules.Install(save, DungeonActivityRules.Clock);
        return save;
    }

    private static GameSaveData CreateValidationSave()
    {
        GameSaveData save = CreateNew();
        save.ftue = null; // Legacy runners opt into FTUE explicitly; no automatic UI interception.
        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        LastLoadMessage = "Campanha isolada criada para validação automatizada.";
        return save;
    }

    private static int CreateSeed()
    {
        if (freshAccountValidation && freshAccountSeed != 0) return freshAccountSeed;
        int seed = unchecked((int)DateTime.UtcNow.Ticks ^ Environment.TickCount);
        return seed == 0 ? 0x13579BDF : seed;
    }

    /// The real service is fuzzed only under a newly allocated OS temp sandbox.
    public static IDisposable OpenIsolatedValidationStore()
    {
        if (!IsValidationSession || validationDirectory != null) throw new InvalidOperationException("Isolated validation session required.");
        return new ValidationDiskScope();
    }
    /// Same initialization as a player's account, with disk isolation and optional deterministic test seed.
    /// Explicit validation flag is mandatory; never changes a real campaign or the default release flow.
    public static IDisposable OpenFreshAccountValidationStore(int seed = 0)
    {
        if (!IsValidationSession || validationDirectory != null) throw new InvalidOperationException("Isolated validation session required.");
        return new ValidationDiskScope(true, seed);
    }
    sealed class ValidationDiskScope : IDisposable
    {
        readonly GameSaveData previous = current;
        readonly bool priorProtected = writeProtected, priorRecovered = recoveredFromBackup;
        readonly string priorLoad = LastLoadMessage, priorSave = LastSaveMessage;
        readonly bool priorSaved = LastSaveSucceeded;
        readonly string sandbox;
        public ValidationDiskScope(bool fresh = false, int seed = 0)
        {
            sandbox = Path.Combine(Path.GetTempPath(), "InfiniteGacha-SaveFuzz-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(sandbox);
            validationDirectory = sandbox; current = null; writeProtected = recoveredFromBackup = false;
            freshAccountValidation = fresh; freshAccountSeed = seed;
        }
        public void Dispose()
        {
            current = previous; writeProtected = priorProtected; recoveredFromBackup = priorRecovered;
            LastLoadMessage = priorLoad; LastSaveMessage = priorSave; validationDirectory = null;
            LastSaveSucceeded = priorSaved;
            freshAccountValidation = false; freshAccountSeed = 0;
            // Own nonce directory only, never the personal campaign directory.
            try { Directory.Delete(sandbox, true); } catch (IOException) { }
        }
    }

}
