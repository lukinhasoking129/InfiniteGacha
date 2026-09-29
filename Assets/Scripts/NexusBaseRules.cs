using System;
using System.Collections.Generic;

public enum NexusBuildingType
{
    // Values 0–8 belong to v0.18.1 saves and must never be reordered.
    Altar,
    Temple,
    Storage,
    Refectory,
    TrainingGround,
    Inn,
    Residence,
    Garden,
    Watchtower,
    NexusCore,
    TowerGate,
    Forge,
    // Added after every legacy value so old integer-backed saves remain valid.
    Smithy,
    Carpentry,
    ReinforcementFacility,
    EquipmentWorkshop,
    // v0.33 additions. Append-only: saves serialize the numeric enum values.
    MagicResearchLaboratory,
    AlchemyLaboratory,
    Library,
    MagicHall,
    TacticsRoom,
    CombatShop,
    // v0.39 addition. Append-only because saves serialize enum integers.
    AdvancementHall,
    // Stable, string-addressed content definitions; legacy numeric IDs never move.
    Custom,
    MemoryHall,
    BathHouse,
    Lounge,
    ConversionChamber
}

public enum WorkshopDepartment { General, Blacksmithing, Carpentry, Armory }

[Serializable]
public sealed class NexusStaffDepartmentState
{
    public WorkshopDepartment department;
    public string chiefWorkerId;
    public List<string> assistantWorkerIds = new List<string>();
}

[Serializable]
public sealed class NexusBuildingState
{
    public string instanceId;
    public NexusBuildingType type;
    public string contentId;
    public int gridX;
    public int gridZ;
    public int rotationQuarterTurns;
    public int level = 1;
    public float storedGold;
    public float storedMaterials;
    public long lastProductionUtcTicks;
    public string chiefWorkerId;
    public List<string> assistantWorkerIds = new List<string>();
    public List<NexusStaffDepartmentState> staffDepartments = new List<NexusStaffDepartmentState>();
}

/// <summary>Persistent construction, placement and progression rules for the Nexus.</summary>
public static partial class NexusBaseRules
{
    public const int CurrentLayoutVersion = 13;
    public const int MaxBuildingLevel = 10;
    public const int GridRadius = 5;
    public const int MaximumGridRadius = 9;

    public static void EnsureLayout(GameSaveData save)
    {
        if (save == null) return;
        bool migrateFacilityLevels = save.nexusLayoutVersion < 1;
        if (save.nexusBuildings == null) save.nexusBuildings = new List<NexusBuildingState>();
        if (save.nexusLayoutVersion < 12)
            RemoveRetiredBuildings(save);
        if (save.nexusLayoutVersion > 0 && save.nexusLayoutVersion < 3)
            PruneRetiredStarterTemplates(save);
        if (save.nexusBuildings.Count == 0)
        {
            AddStarterBuildings(save);
        }
        if (save.nexusLayoutVersion < 2)
        {
            AddRequired(save, NexusBuildingType.NexusCore, 0, 0);
            AddRequired(save, NexusBuildingType.TowerGate, 0, 4);
        }
        if (save.nexusLayoutVersion < 4)
            AddRequired(save, NexusBuildingType.Temple, 1, 3);
        if (save.nexusLayoutVersion < 5)
            MigrateStarterPlaza(save);
        MigrateUntouchedWaitingRoomRing(save);
        // The City Center and the wall gate are fixed landmarks. The latter is
        // stored as a building only so old saves keep their selected wall.
        AddRequired(save, NexusBuildingType.NexusCore, 0, 0);
        AddRequired(save, NexusBuildingType.TowerGate, 0, MaximumGridRadius);

        save.nexusGroundStyle = ClampStyle(save.nexusGroundStyle);
        save.nexusWallStyle = ClampStyle(save.nexusWallStyle);
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            if (building == null) continue;
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
            if (migrateFacilityLevels)
                building.level = Math.Max(building.level, ExistingFacilityLevel(save, building.type));
            building.level = Math.Max(1, Math.Min(definition == null ? MaxBuildingLevel : definition.maxLevel, building.level));
            building.rotationQuarterTurns = NormalizeRotation(building.rotationQuarterTurns);
            building.storedGold = Math.Max(0, building.storedGold);
            building.storedMaterials = Math.Max(0, building.storedMaterials);
            if (building.assistantWorkerIds == null) building.assistantWorkerIds = new List<string>();
            if (string.IsNullOrEmpty(building.instanceId)) building.instanceId = NextId(save, building.type);
            if (building.type == NexusBuildingType.TowerGate) PlaceGateOnSelectedWall(building);
            SyncFacilityLevel(save, building);
        }
        save.nexusLayoutVersion = CurrentLayoutVersion;
    }

    /// <summary>Creates the City Center and the six functional starter installations.</summary>
    public static void InitializeNewLayout(GameSaveData save)
    {
        if (save == null) return;
        if (save.nexusBuildings == null) save.nexusBuildings = new List<NexusBuildingState>();
        else save.nexusBuildings.Clear();
        save.nexusBuildSequence = 0;
        AddStarterBuildings(save);
        save.nexusLayoutVersion = CurrentLayoutVersion;
        EnsureLayout(save);
    }

    static void AddStarterBuildings(GameSaveData save)
    {
        // Waiting-room composition: the circulation plaza remains open in the
        // centre while the functional rooms form a readable ring around it.
        // Existing player layouts are never rewritten by this starter layout.
        AddRequired(save, NexusBuildingType.NexusCore, -4, 0);
        AddRequired(save, NexusBuildingType.Altar, 4, 2);
        AddRequired(save, NexusBuildingType.Temple, -3, 3);
        AddRequired(save, NexusBuildingType.TrainingGround, 3, -2);
        AddRequired(save, NexusBuildingType.TowerGate, 0, 4);
        AddRequired(save, NexusBuildingType.Inn, -4, -3);
        AddRequired(save, NexusBuildingType.Forge, 0, -4);
    }

    static void MigrateStarterPlaza(GameSaveData save)
    {
        if (save == null || save.nexusBuildings == null) return;
        bool untouchedStarter = save.nexusBuildings.Count <= 8 &&
            StarterAt(save, NexusBuildingType.NexusCore, 0, 0) && StarterAt(save, NexusBuildingType.TowerGate, 0, 4) &&
            StarterAt(save, NexusBuildingType.Altar, -1, 3) && StarterAt(save, NexusBuildingType.Temple, 1, 3) &&
            StarterAt(save, NexusBuildingType.TrainingGround, 3, 1) && StarterAt(save, NexusBuildingType.Storage, -3, 1) &&
            StarterAt(save, NexusBuildingType.Inn, 2, -2);
        if (!untouchedStarter)
        {
            AddRequired(save, NexusBuildingType.Forge, 0, -4);
            return;
        }
        NexusBuildingState storage = FindFirst(save, NexusBuildingType.Storage);
        NexusBuildingState forge = FindFirst(save, NexusBuildingType.Forge);
        if (forge == null && storage != null)
        {
            storage.type = NexusBuildingType.Forge;
            storage.storedGold = storage.storedMaterials = 0;
            forge = storage;
        }
        if (forge == null) { AddRequired(save, NexusBuildingType.Forge, 0, -4); forge = FindFirst(save, NexusBuildingType.Forge); }
        MoveStarter(FindFirst(save, NexusBuildingType.NexusCore), 0, 0);
        MoveStarter(FindFirst(save, NexusBuildingType.TowerGate), 0, 4);
        MoveStarter(FindFirst(save, NexusBuildingType.Temple), -3, 2);
        MoveStarter(FindFirst(save, NexusBuildingType.Altar), 3, 2);
        MoveStarter(FindFirst(save, NexusBuildingType.Inn), -3, -2);
        MoveStarter(FindFirst(save, NexusBuildingType.TrainingGround), 3, -2);
        MoveStarter(forge, 0, -4);
    }

    static void MigrateUntouchedWaitingRoomRing(GameSaveData save)
    {
        if (save == null || save.nexusBuildings == null || save.nexusBuildings.Count > 7) return;
        // Only the exact pre-v0.39 starter placement is moved. Levels may have
        // changed, but one moved structure or one constructed annex makes this
        // a player-authored layout and therefore untouchable by migration.
        bool oldRing = BuildingAt(save, NexusBuildingType.NexusCore, 0, 0) &&
            BuildingAt(save, NexusBuildingType.Altar, 3, 2) &&
            BuildingAt(save, NexusBuildingType.Temple, -3, 2) &&
            BuildingAt(save, NexusBuildingType.TrainingGround, 3, -2) &&
            BuildingAt(save, NexusBuildingType.Inn, -3, -2) &&
            BuildingAt(save, NexusBuildingType.Forge, 0, -4);
        if (!oldRing) return;
        MoveStarter(FindFirst(save, NexusBuildingType.NexusCore), -4, 0);
        MoveStarter(FindFirst(save, NexusBuildingType.Altar), 4, 2);
        MoveStarter(FindFirst(save, NexusBuildingType.Temple), -3, 3);
        MoveStarter(FindFirst(save, NexusBuildingType.TrainingGround), 3, -2);
        MoveStarter(FindFirst(save, NexusBuildingType.Inn), -4, -3);
        MoveStarter(FindFirst(save, NexusBuildingType.Forge), 0, -4);
        save.nexusEventText = "A Sala de Espera inicial foi reorganizada ao redor da praça central; construções personalizadas foram preservadas.";
    }

    static bool BuildingAt(GameSaveData save, NexusBuildingType type, int x, int z)
    {
        NexusBuildingState building = FindFirst(save, type);
        return building != null && building.gridX == x && building.gridZ == z;
    }

    static bool StarterAt(GameSaveData save, NexusBuildingType type, int x, int z)
    {
        NexusBuildingState building = FindFirst(save, type);
        return building != null && building.level == 1 && building.gridX == x && building.gridZ == z;
    }

    static void MoveStarter(NexusBuildingState building, int x, int z)
    {
        if (building == null) return;
        building.gridX = x;
        building.gridZ = z;
        building.rotationQuarterTurns = 0;
    }

    static void PruneRetiredStarterTemplates(GameSaveData save)
    {
        // v0.18.1/v0.19.0 injected these optional templates for free. Remove
        // only untouched copies at their exact generated coordinates. Anything
        // moved, upgraded, producing resources or created elsewhere is player
        // progress and remains intact.
        save.nexusBuildings.RemoveAll(building => building != null && building.level <= 1 &&
            building.storedGold <= 0f && building.storedMaterials <= 0f &&
            (IsTemplate(building, NexusBuildingType.Refectory, -3, -2) ||
             IsTemplate(building, NexusBuildingType.Inn, 0, -3) ||
             IsTemplate(building, NexusBuildingType.Forge, 4, -1)));
    }

    static bool IsTemplate(NexusBuildingState building, NexusBuildingType type, int x, int z)
    {
        return building.type == type && building.gridX == x && building.gridZ == z;
    }

    static void RemoveRetiredBuildings(GameSaveData save)
    {
        if (save == null || save.nexusBuildings == null) return;
        int materialRefund = 0, gemRefund = 0, transferredGold = 0, transferredMaterials = 0;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            if (building == null || !NexusBuildingCatalog.IsRetired(building.type)) continue;
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
            if (definition != null)
            {
                materialRefund += definition.buildCost / 2;
                gemRefund += definition.buildGemCost;
                for (int level = 1; level < Math.Max(1, building.level); level++)
                {
                    materialRefund += definition.UpgradeCost(level) / 2;
                    gemRefund += definition.UpgradeGemCost(level);
                }
            }
            transferredGold += Math.Max(0, (int)building.storedGold);
            transferredMaterials += Math.Max(0, (int)building.storedMaterials);
        }
        int removed = save.nexusBuildings.RemoveAll(building => building != null && NexusBuildingCatalog.IsRetired(building.type));
        if (removed <= 0) return;
        save.gold += transferredGold;
        save.nexusMaterials += transferredMaterials + materialRefund;
        save.gems += gemRefund;
        save.nexusEventText = removed + " estrutura(s) antiga(s) foram desmontadas; estoques e gemas investidas foram devolvidos.";
    }

    public static bool CanStartBuild(GameSaveData save, NexusBuildingType type, out string message)
    {
        return CanStartBuild(save, NexusBuildingCatalog.Get(type), out message);
    }

    public static bool CanStartBuild(GameSaveData save, string contentId, out string message)
    {
        return CanStartBuild(save, NexusBuildingCatalog.Get(contentId), out message);
    }

    static bool CanStartBuild(GameSaveData save, NexusBuildingDefinition definition, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        EnsureLayout(save);
        if (definition == null) { message = "Definição de construção indisponível."; return false; }
        if (!SettlementRules.CanBuild(save, definition.id, out message)) return false;
        NexusBuildingType type = definition.type;
        if (definition.retired)
        { message = "Essa estrutura do layout antigo foi substituída pelas instalações atuais."; return false; }
        if (type == NexusBuildingType.TowerGate)
        {
            message = "O Portão do Espaço-Tempo é fixo no muro. Selecione-o para mudar entre norte, leste, sul e oeste.";
            return false;
        }
        if (type == NexusBuildingType.EquipmentWorkshop)
        {
            message = "A Oficina de Equipamentos só pode ser criada pela fusão do Arsenal e seus três anexos.";
            return false;
        }
        if (type == NexusBuildingType.MagicHall)
        {
            message = "O Salão Mágico só pode ser criado ao fundir Pesquisa Mágica, Alquimia e Biblioteca conectadas.";
            return false;
        }
        if (BuildingCount(save, definition.id) >= definition.maxCount)
        {
            message = definition.name + " atingiu o limite de " + definition.maxCount + ".";
            return false;
        }
        int coreLevel = CoreLevel(save);
        if (coreLevel < definition.requiredCoreLevel)
        {
            message = SettlementRules.Enabled(save) ? SettlementText.Format("settlement.plazaRequired", "level", definition.requiredCoreLevel) :
                "Requer Centro da Cidade Nível " + definition.requiredCoreLevel + ".";
            return false;
        }
        if (save.nexusMaterials < definition.buildCost)
        {
            message = "Requer " + definition.buildCost + " materiais; disponível: " + save.nexusMaterials + ".";
            return false;
        }
        if (save.gems < definition.buildGemCost)
        {
            message = "Requer " + definition.buildGemCost + " gemas; disponível: " + save.gems + ".";
            return false;
        }
        if (IsAnnex(type) && !HasEligibleAnnexParent(save, type))
        {
            message = AnnexRequirement(type) + " deve existir no Nível 2 ou superior antes de receber este anexo.";
            return false;
        }
        message = "Pronto para posicionar.";
        return true;
    }

    public static bool CanPlaceAt(GameSaveData save, NexusBuildingType type, int gridX, int gridZ, int rotationQuarterTurns,
        string movingId, out string message)
    {
        if (save == null) { message = "Dados da base indisponíveis."; return false; }
        NexusBuildingState moving = Find(save, movingId);
        if (moving != null && SettlementRules.Enabled(save)) return ValidateComplexMove(save, moving, gridX, gridZ, rotationQuarterTurns, out message);
        return CanOccupy(save, moving, type, gridX, gridZ, rotationQuarterTurns, out message);
    }

    public static bool CanPlaceAt(GameSaveData save, string contentId, int gridX, int gridZ, int rotationQuarterTurns,
        string movingId, out string message)
    {
        if (save == null) { message = "Dados da base indisponíveis."; return false; }
        NexusBuildingState moving = Find(save, movingId);
        if (moving != null && SettlementRules.Enabled(save)) return ValidateComplexMove(save, moving, gridX, gridZ, rotationQuarterTurns, out message);
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(contentId);
        if (definition == null) { message = "Definição de construção indisponível."; return false; }
        return CanOccupy(save, moving, definition.type, gridX, gridZ, rotationQuarterTurns, out message, contentId);
    }

    public static bool TryPlace(GameSaveData save, NexusBuildingType type, int gridX, int gridZ,
        out NexusBuildingState placed, out string message)
    {
        return TryPlace(save, type, gridX, gridZ, 0, out placed, out message);
    }

    public static bool TryPlace(GameSaveData save, NexusBuildingType type, int gridX, int gridZ, int rotationQuarterTurns,
        out NexusBuildingState placed, out string message)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(type);
        return TryPlace(save, definition == null ? null : definition.id, gridX, gridZ, rotationQuarterTurns,
            out placed, out message);
    }

    public static bool TryPlace(GameSaveData save, string contentId, int gridX, int gridZ, int rotationQuarterTurns,
        out NexusBuildingState placed, out string message)
    {
        placed = null;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(contentId);
        if (!CanStartBuild(save, definition, out message)) return false;
        if (SettlementRules.Enabled(save) && !SettlementRules.CustomizerUnlocked(save) &&
            !TryAutomaticPosition(save, contentId, out gridX, out gridZ, out rotationQuarterTurns))
        { message = SettlementText.Get("settlement.complexOutside"); return false; }
        if (!CanOccupy(save, null, definition.type, gridX, gridZ, rotationQuarterTurns, out message, contentId)) return false;
        placed = new NexusBuildingState
        {
            instanceId = NextId(save, definition.type),
            type = definition.type,
            contentId = definition.type == NexusBuildingType.Custom ? definition.id : null,
            gridX = gridX,
            gridZ = gridZ,
            rotationQuarterTurns = NormalizeRotation(rotationQuarterTurns),
            level = 1
        };
        save.nexusBuildings.Add(placed);
        save.nexusMaterials -= definition.buildCost;
        save.gems -= definition.buildGemCost;
        SyncFacilityLevel(save, placed);
        message = definition.name + " construída por " + definition.buildCost + " materiais e " +
            definition.buildGemCost + " gemas.";
        GameEventBus.Publish(new BuildingCompleted());
        return true;
    }

    public static bool TryMove(GameSaveData save, string id, int gridX, int gridZ, out string message)
    {
        NexusBuildingState building = Find(save, id);
        return TryMove(save, id, gridX, gridZ, building == null ? 0 : building.rotationQuarterTurns, out message);
    }

    public static bool TryMove(GameSaveData save, string id, int gridX, int gridZ, int rotationQuarterTurns, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        EnsureLayout(save);
        NexusBuildingState building = Find(save, id);
        if (building == null) { message = "Selecione uma construção para mover."; return false; }
        if (SettlementRules.Enabled(save)) return MoveComplex(save, building, gridX, gridZ, rotationQuarterTurns, out message);
        if (building.type == NexusBuildingType.TowerGate)
        {
            message = "O Portão é preso ao muro. Use MUDAR PAREDE para escolher norte, leste, sul ou oeste.";
            return false;
        }
        if (!CanOccupy(save, building, building.type, gridX, gridZ, rotationQuarterTurns, out message)) return false;
        building.gridX = gridX;
        building.gridZ = gridZ;
        building.rotationQuarterTurns = NormalizeRotation(rotationQuarterTurns);
        message = DisplayName(building) + " reposicionada.";
        return true;
    }

    public static bool TryRotate(GameSaveData save, string id, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        NexusBuildingState building = Find(save, id);
        if (building == null) { message = "Selecione uma construção para girar."; return false; }
        if (!SettlementRules.CustomizerUnlocked(save)) { message = SettlementText.Get("settlement.customizerRequired"); return false; }
        if (building.type == NexusBuildingType.TowerGate)
        {
            building.rotationQuarterTurns = NormalizeRotation(building.rotationQuarterTurns + 1);
            PlaceGateOnSelectedWall(building);
            message = "Portão transferido para a parede " + GateWallName(building.rotationQuarterTurns) + ".";
            return true;
        }
        int rotation = NormalizeRotation(building.rotationQuarterTurns + 1);
        if (SettlementRules.Enabled(save)) return MoveComplex(save, building, building.gridX, building.gridZ, rotation, out message);
        if (!CanOccupy(save, building, building.type, building.gridX, building.gridZ, rotation, out message)) return false;
        building.rotationQuarterTurns = rotation;
        message = DisplayName(building) + " girada 90°.";
        return true;
    }

    public static bool TryUpgrade(GameSaveData save, string id, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        NexusBuildingState building = Find(save, id);
        if (building == null) { message = "Selecione uma construção para melhorar."; return false; }
        if (SettlementRules.Enabled(save) && building.type == NexusBuildingType.NexusCore)
        { message = SettlementText.Get("settlement.plazaAutomatic"); return false; }
        if (building.type == NexusBuildingType.TowerGate)
        {
            message = "O Portão do Espaço-Tempo é uma passagem fixa e não possui níveis.";
            return false;
        }
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        int maxLevel = definition == null ? MaxBuildingLevel : definition.maxLevel;
        if (building.level >= maxLevel) { message = DisplayName(building) + " já está no nível máximo."; return false; }
        if (building.type != NexusBuildingType.NexusCore && building.level >= SettlementRules.MaximumInstallationLevel(save))
        {
            message = SettlementRules.Enabled(save) ? SettlementText.Format("settlement.plazaRequired", "level", building.level) :
                "Melhore o Centro da Cidade antes de elevar esta construção ao Nível " + (building.level + 1) + ".";
            return false;
        }
        int cost = UpgradeCost(building);
        int gemCost = UpgradeGemCost(building);
        if (save.nexusMaterials < cost)
        {
            message = "Melhoria exige " + cost + " materiais; disponível: " + save.nexusMaterials + ".";
            return false;
        }
        if (save.gems < gemCost)
        {
            message = "Melhoria exige " + gemCost + " gemas; disponível: " + save.gems + ".";
            return false;
        }
        save.nexusMaterials -= cost;
        save.gems -= gemCost;
        building.level++;
        SyncFacilityLevel(save, building);
        SettlementRules.RecordUpgrade(save, building);
        GameEventBus.Publish(new BuildingUpgraded(building.instanceId, building.type, building.level));
        message = DisplayName(building) + " alcançou o Nível " + building.level + " por " + cost +
            " materiais e " + gemCost + " gemas.";
        return true;
    }

    public static bool TryDemolish(GameSaveData save, string id, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        NexusBuildingState building = Find(save, id);
        if (building == null) { message = "Selecione uma construção para demolir."; return false; }
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        if (definition != null && definition.mandatory)
        {
            message = definition.name + " é essencial e não pode ser demolida.";
            return false;
        }
        if (HasAttachedAnnex(save, building))
        {
            message = "Remova ou mova primeiro as instalações anexas interligadas a " + definition.name + ".";
            return false;
        }
        int refund = Math.Max(1, (definition == null ? 0 : definition.buildCost) / 2);
        save.nexusBuildings.Remove(building);
        save.nexusMaterials += refund;
        message = DisplayName(building) + " demolida. " + refund + " materiais recuperados.";
        return true;
    }

    public static int CycleGroundStyle(GameSaveData save)
    {
        if (save == null) return 0;
        if (!SettlementRules.CustomizerUnlocked(save)) return save.nexusGroundStyle;
        save.nexusGroundStyle = (ClampStyle(save.nexusGroundStyle) + 1) % 4;
        return save.nexusGroundStyle;
    }

    public static int CycleWallStyle(GameSaveData save)
    {
        if (save == null) return 0;
        if (!SettlementRules.CustomizerUnlocked(save)) return save.nexusWallStyle;
        save.nexusWallStyle = (ClampStyle(save.nexusWallStyle) + 1) % 4;
        return save.nexusWallStyle;
    }

    public static NexusBuildingState Find(GameSaveData save, string id)
    {
        if (save == null || save.nexusBuildings == null || string.IsNullOrEmpty(id)) return null;
        return save.nexusBuildings.Find(building => building != null && building.instanceId == id);
    }

    public static NexusBuildingState FindFirst(GameSaveData save, NexusBuildingType type)
    {
        return save == null || save.nexusBuildings == null ? null :
            save.nexusBuildings.Find(building => building != null && building.type == type);
    }

    public static int BuildingCount(GameSaveData save, NexusBuildingType type)
    {
        if (save == null || save.nexusBuildings == null) return 0;
        int count = 0;
        foreach (NexusBuildingState building in save.nexusBuildings)
            if (building != null && building.type == type) count++;
        return count;
    }

    public static int BuildingCount(GameSaveData save, string contentId)
    {
        if (save == null || save.nexusBuildings == null || string.IsNullOrEmpty(contentId)) return 0;
        int count = 0;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
            if (definition != null && definition.id == contentId) count++;
        }
        return count;
    }

    public static bool OccupiesCell(NexusBuildingState building, int x, int z)
    {
        if (building == null) return false;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        if (definition == null) return building.gridX == x && building.gridZ == z;
        int width = NormalizeRotation(building.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(building.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (GridCell occupied in Cells(building.gridX, building.gridZ, width, depth))
            if (occupied.x == x && occupied.z == z) return true;
        return false;
    }

    public static int CoreLevel(GameSaveData save)
    {
        NexusBuildingState core = FindFirst(save, NexusBuildingType.NexusCore);
        return core == null ? 1 : Math.Max(1, core.level);
    }

    public static int BuildRadius(GameSaveData save) => SettlementRules.Enabled(save) ?
        Math.Max(save.settlement.minimumBuildRadius, BuildRadiusForCore(CoreLevel(save))) : BuildRadiusForCore(CoreLevel(save));
    public static int BuildRadiusForCore(int coreLevel) => Math.Min(MaximumGridRadius, GridRadius + Math.Max(0, coreLevel - 1));

    public static int BuildCost(NexusBuildingType type)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(type);
        return definition == null ? 14 : definition.buildCost;
    }

    public static int UpgradeCost(NexusBuildingState building)
    {
        if (building == null) return 0;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        return definition == null ? (building.level >= MaxBuildingLevel ? 0 : 5 + building.level * 5) : definition.UpgradeCost(building.level);
    }

    public static int BuildGemCost(NexusBuildingType type)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(type);
        return definition == null ? 1 : definition.buildGemCost;
    }

    public static int UpgradeGemCost(NexusBuildingState building)
    {
        if (building == null) return 0;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        return definition == null ? Math.Max(1, building.level / 2) : definition.UpgradeGemCost(building.level);
    }

    public static string DisplayName(NexusBuildingType type)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(type);
        return definition == null ? type.ToString() : definition.name;
    }

    public static string DisplayName(NexusBuildingState building)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        return definition == null ? (building == null ? "" : building.type.ToString()) : definition.name;
    }

    public static string SelectionSummary(GameSaveData save, NexusBuildingState building)
    {
        if (building == null) return "Nenhuma construção selecionada.";
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        string benefit = definition == null ? "" : definition.BenefitAt(building.level);
        string production = NexusEconomyRules.ProductionStatus(save, building);
        string storage = building.type == NexusBuildingType.Storage ?
            "\nCapacidade global: " + save.gold + "/" + NexusEconomyRules.GoldCapacity(save) + " ouro • " +
            save.nexusMaterials + "/" + NexusEconomyRules.MaterialsCapacity(save) + " materiais" : "";
        string annex = IsAnnex(building.type) ? "\nAnexo: " + AnnexRequirement(building.type) +
            (HasTouchingAnnexNetwork(save, building.type, building.gridX, building.gridZ, building.rotationQuarterTurns, building.instanceId)
                ? " • interligado" : " • ligação interrompida") : "";
        return DisplayName(building) + " • Nível " + building.level + "\n" + benefit +
            (string.IsNullOrEmpty(production) ? "" : "\n" + production) +
            storage + annex +
            "\nPosição [" + building.gridX + ", " + building.gridZ + "]";
    }

    static bool CanEdit(GameSaveData save, out string message)
    {
        if (save == null) { message = "Dados da base indisponíveis."; return false; }
        if (save.activeMission != null) { message = "A base fica protegida durante uma expedição. Finalize ou abandone a atividade para editá-la."; return false; }
        message = "";
        return true;
    }

    static bool CanOccupy(GameSaveData save, NexusBuildingState moving, NexusBuildingType type, int gridX, int gridZ,
        int rotationQuarterTurns, out string message, string contentId = null)
    {
        NexusBuildingDefinition definition = contentId == null ?
            (moving == null ? NexusBuildingCatalog.Get(type) : NexusBuildingCatalog.Get(moving)) :
            NexusBuildingCatalog.Get(contentId);
        if (definition == null) { message = "Definição de construção indisponível."; return false; }
        int width = NormalizeRotation(rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        int radius = BuildRadius(save);
        foreach (GridCell cell in Cells(gridX, gridZ, width, depth))
        {
            if (SettlementRules.Enabled(save) ? SettlementRules.SectionAt(save, cell.x, cell.z) < 0 : !InsideIsland(cell.x, cell.z, radius))
            {
                message = SettlementRules.Enabled(save) ? SettlementText.Get("settlement.complexOutside") :
                    "Posição fora da área liberada pelo Núcleo (raio " + radius + ").";
                return false;
            }
            foreach (NexusBuildingState other in save.nexusBuildings)
            {
                if (other == null || other == moving) continue;
                NexusBuildingDefinition otherDefinition = NexusBuildingCatalog.Get(other);
                if (otherDefinition == null) continue;
                int otherWidth = NormalizeRotation(other.rotationQuarterTurns) % 2 == 0 ? otherDefinition.footprintWidth : otherDefinition.footprintDepth;
                int otherDepth = NormalizeRotation(other.rotationQuarterTurns) % 2 == 0 ? otherDefinition.footprintDepth : otherDefinition.footprintWidth;
                foreach (GridCell occupied in Cells(other.gridX, other.gridZ, otherWidth, otherDepth))
                    if (cell.x == occupied.x && cell.z == occupied.z)
                    {
                        message = "Espaço ocupado por " + DisplayName(other.type) + ".";
                        return false;
                    }
            }
        }
        if (IsAnnex(type) && !HasTouchingAnnexNetwork(save, type, gridX, gridZ, rotationQuarterTurns,
            moving == null ? null : moving.instanceId))
        {
            message = DisplayName(type) + " precisa encostar na instalação principal ou em um anexo já ligado a ela.";
            return false;
        }
        if (moving != null && !DependentsRemainConnected(save, moving, gridX, gridZ, rotationQuarterTurns))
        {
            message = "O movimento romperia a ligação com uma instalação anexa.";
            return false;
        }
        message = "Posição válida.";
        return true;
    }

    public static bool IsAnnex(NexusBuildingType type)
    {
        return type == NexusBuildingType.Refectory || type == NexusBuildingType.BathHouse || type == NexusBuildingType.Lounge || type == NexusBuildingType.Smithy ||
            type == NexusBuildingType.Carpentry || type == NexusBuildingType.ReinforcementFacility ||
            type == NexusBuildingType.AlchemyLaboratory || type == NexusBuildingType.Library ||
            type == NexusBuildingType.AdvancementHall || type == NexusBuildingType.ConversionChamber;
    }

    public static string AnnexRequirement(NexusBuildingType type)
    {
        if (IsHousingAnnex(type)) return "Dormitório";
        if (type == NexusBuildingType.AdvancementHall || type == NexusBuildingType.ConversionChamber) return "Câmara de Síntese";
        if (type == NexusBuildingType.AlchemyLaboratory || type == NexusBuildingType.Library)
            return "Laboratório de Pesquisa Mágica";
        return "Arsenal";
    }

    static bool HasEligibleAnnexParent(GameSaveData save, NexusBuildingType annexType)
    {
        if (save == null || save.nexusBuildings == null) return false;
        foreach (NexusBuildingState building in save.nexusBuildings)
            if (building != null && IsParentFor(annexType, building.type) && building.level >= 2) return true;
        return false;
    }

    static bool HasTouchingAnnexParent(GameSaveData save, NexusBuildingType annexType, int x, int z, int rotation,
        string ignoredId)
    {
        if (save == null || save.nexusBuildings == null) return false;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(annexType);
        if (definition == null) return false;
        int width = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (NexusBuildingState parent in save.nexusBuildings)
        {
            if (parent == null || parent.instanceId == ignoredId || parent.level < 2 || !IsParentFor(annexType, parent.type)) continue;
            if (FootprintsTouch(x, z, width, depth, parent)) return true;
        }
        return false;
    }

    static bool HasTouchingAnnexNetwork(GameSaveData save, NexusBuildingType annexType, int x, int z, int rotation,
        string ignoredId)
    {
        if (save == null || save.nexusBuildings == null) return false;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(annexType);
        if (definition == null) return false;
        int width = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (NexusBuildingState candidate in save.nexusBuildings)
        {
            if (candidate == null || candidate.instanceId == ignoredId || !SameAnnexNetwork(annexType, candidate.type)) continue;
            if (!FootprintsTouch(x, z, width, depth, candidate)) continue;
            var visited = new HashSet<string>();
            if (ConnectedToEligibleRoot(save, candidate, annexType, ignoredId, visited)) return true;
        }
        return false;
    }

    static bool ConnectedToEligibleRoot(GameSaveData save, NexusBuildingState node, NexusBuildingType annexType,
        string ignoredId, HashSet<string> visited)
    {
        if (node == null || node.instanceId == ignoredId || !visited.Add(node.instanceId)) return false;
        if (IsParentFor(annexType, node.type)) return node.level >= 2;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(node);
        if (definition == null) return false;
        int width = NormalizeRotation(node.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(node.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (NexusBuildingState other in save.nexusBuildings)
            if (other != null && other.instanceId != ignoredId && SameAnnexNetwork(annexType, other.type) &&
                FootprintsTouch(node.gridX, node.gridZ, width, depth, other) &&
                ConnectedToEligibleRoot(save, other, annexType, ignoredId, visited)) return true;
        return false;
    }

    static bool SameAnnexNetwork(NexusBuildingType annex, NexusBuildingType candidate)
    {
        if (IsHousingAnnex(annex))
            return IsHousingAnnex(candidate) || candidate == NexusBuildingType.Inn || candidate == NexusBuildingType.Residence;
        if (annex == NexusBuildingType.AdvancementHall || annex == NexusBuildingType.ConversionChamber)
            return candidate == NexusBuildingType.AdvancementHall || candidate == NexusBuildingType.ConversionChamber || candidate == NexusBuildingType.Temple;
        if (annex == NexusBuildingType.AlchemyLaboratory || annex == NexusBuildingType.Library)
            return candidate == NexusBuildingType.MagicResearchLaboratory || candidate == NexusBuildingType.AlchemyLaboratory ||
                candidate == NexusBuildingType.Library || candidate == NexusBuildingType.MagicHall;
        return candidate == NexusBuildingType.Forge || candidate == NexusBuildingType.EquipmentWorkshop ||
            candidate == NexusBuildingType.Smithy || candidate == NexusBuildingType.Carpentry ||
            candidate == NexusBuildingType.ReinforcementFacility;
    }

    static void PlaceGateOnSelectedWall(NexusBuildingState gate)
    {
        if (gate == null) return;
        gate.rotationQuarterTurns = NormalizeRotation(gate.rotationQuarterTurns);
        int edge = MaximumGridRadius;
        switch (gate.rotationQuarterTurns)
        {
            case 1: gate.gridX = edge; gate.gridZ = 0; break;
            case 2: gate.gridX = 0; gate.gridZ = -edge; break;
            case 3: gate.gridX = -edge; gate.gridZ = 0; break;
            default: gate.gridX = 0; gate.gridZ = edge; break;
        }
    }

    public static string GateWallName(int rotation)
    {
        switch (NormalizeRotation(rotation))
        {
            case 1: return "LESTE";
            case 2: return "SUL";
            case 3: return "OESTE";
            default: return "NORTE";
        }
    }

    static bool IsParentFor(NexusBuildingType annex, NexusBuildingType parent)
    {
        if (IsHousingAnnex(annex)) return parent == NexusBuildingType.Inn || parent == NexusBuildingType.Residence;
        if (annex == NexusBuildingType.AdvancementHall || annex == NexusBuildingType.ConversionChamber) return parent == NexusBuildingType.Temple;
        if (annex == NexusBuildingType.AlchemyLaboratory || annex == NexusBuildingType.Library)
            return parent == NexusBuildingType.MagicResearchLaboratory || parent == NexusBuildingType.MagicHall;
        return parent == NexusBuildingType.Forge || parent == NexusBuildingType.EquipmentWorkshop;
    }

    static bool FootprintsTouch(int x, int z, int width, int depth, NexusBuildingState other)
    {
        NexusBuildingDefinition otherDefinition = NexusBuildingCatalog.Get(other);
        if (otherDefinition == null) return false;
        int otherWidth = NormalizeRotation(other.rotationQuarterTurns) % 2 == 0 ? otherDefinition.footprintWidth : otherDefinition.footprintDepth;
        int otherDepth = NormalizeRotation(other.rotationQuarterTurns) % 2 == 0 ? otherDefinition.footprintDepth : otherDefinition.footprintWidth;
        int minX = x - (width - 1) / 2, maxX = minX + width - 1;
        int minZ = z - (depth - 1) / 2, maxZ = minZ + depth - 1;
        int otherMinX = other.gridX - (otherWidth - 1) / 2, otherMaxX = otherMinX + otherWidth - 1;
        int otherMinZ = other.gridZ - (otherDepth - 1) / 2, otherMaxZ = otherMinZ + otherDepth - 1;
        bool horizontal = (maxX + 1 == otherMinX || otherMaxX + 1 == minX) &&
            Math.Max(minZ, otherMinZ) <= Math.Min(maxZ, otherMaxZ);
        bool vertical = (maxZ + 1 == otherMinZ || otherMaxZ + 1 == minZ) &&
            Math.Max(minX, otherMinX) <= Math.Min(maxX, otherMaxX);
        return horizontal || vertical;
    }

    static bool DependentsRemainConnected(GameSaveData save, NexusBuildingState moving, int x, int z, int rotation)
    {
        if (save == null || save.nexusBuildings == null) return true;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(moving);
        if (definition == null) return true;
        int width = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(rotation) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (NexusBuildingState annex in save.nexusBuildings)
        {
            if (annex == null || annex == moving || !IsAnnex(annex.type) || !IsParentFor(annex.type, moving.type)) continue;
            // Only annexes currently attached to this parent are its dependants.
            if (!FootprintsTouch(moving.gridX, moving.gridZ,
                NormalizeRotation(moving.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth,
                NormalizeRotation(moving.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth, annex)) continue;
            if (!FootprintsTouch(x, z, width, depth, annex)) return false;
        }
        return true;
    }

    static bool HasAttachedAnnex(GameSaveData save, NexusBuildingState parent)
    {
        if (save == null || parent == null || save.nexusBuildings == null) return false;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(parent);
        if (definition == null) return false;
        int width = NormalizeRotation(parent.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
        int depth = NormalizeRotation(parent.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
        foreach (NexusBuildingState annex in save.nexusBuildings)
            if (annex != null && IsAnnex(annex.type) && IsParentFor(annex.type, parent.type) &&
                FootprintsTouch(parent.gridX, parent.gridZ, width, depth, annex)) return true;
        return false;
    }

    public static bool CanFuseEquipmentWorkshop(GameSaveData save, string selectedId, out string message)
    {
        NexusBuildingState arsenal = Find(save, selectedId);
        if (arsenal != null && arsenal.type != NexusBuildingType.Forge)
            arsenal = FindFirst(save, NexusBuildingType.Forge);
        if (arsenal == null) { message = "Construa um Arsenal antes de formar a Oficina de Equipamentos."; return false; }
        NexusBuildingState smithy = FindConnectedType(save, arsenal, NexusBuildingType.Smithy);
        NexusBuildingState carpentry = FindConnectedType(save, arsenal, NexusBuildingType.Carpentry);
        NexusBuildingState reinforcement = FindConnectedType(save, arsenal, NexusBuildingType.ReinforcementFacility);
        if (smithy == null || carpentry == null || reinforcement == null)
        {
            message = "A fusão exige Forja, Carpintaria e Instalação de Reforço na mesma rede física do Arsenal.";
            return false;
        }
        NexusBuildingDefinition workshop = NexusBuildingCatalog.Get(NexusBuildingType.EquipmentWorkshop);
        foreach (GridCell cell in Cells(arsenal.gridX, arsenal.gridZ, workshop.footprintWidth, workshop.footprintDepth))
        {
            if (SettlementRules.Enabled(save) ? SettlementRules.SectionAt(save, cell.x, cell.z) < 0 : !InsideIsland(cell.x, cell.z, BuildRadius(save))) { message = "A Oficina grande não cabe nesta região da cidade."; return false; }
            foreach (NexusBuildingState other in save.nexusBuildings)
                if (other != null && other != arsenal && other != smithy && other != carpentry && other != reinforcement && OccupiesCell(other, cell.x, cell.z))
                { message = "Libere a área 3x3 ao redor do Arsenal antes da fusão."; return false; }
        }
        message = "Arsenal, Forja, Carpintaria e Reforço podem formar uma Oficina de Equipamentos 3x3.";
        return true;
    }

    public static bool TryFuseEquipmentWorkshop(GameSaveData save, string selectedId, out string message)
    {
        if (!CanEdit(save, out message) || !CanFuseEquipmentWorkshop(save, selectedId, out message)) return false;
        NexusBuildingState arsenal = Find(save, selectedId);
        if (arsenal == null || arsenal.type != NexusBuildingType.Forge) arsenal = FindFirst(save, NexusBuildingType.Forge);
        NexusBuildingState smithy = FindConnectedType(save, arsenal, NexusBuildingType.Smithy);
        NexusBuildingState carpentry = FindConnectedType(save, arsenal, NexusBuildingType.Carpentry);
        NexusBuildingState reinforcement = FindConnectedType(save, arsenal, NexusBuildingType.ReinforcementFacility);
        int level = Math.Max(2, Math.Max(arsenal.level, Math.Max(smithy.level, Math.Max(carpentry.level, reinforcement.level))));
        save.nexusBuildings.Remove(arsenal); save.nexusBuildings.Remove(smithy);
        save.nexusBuildings.Remove(carpentry); save.nexusBuildings.Remove(reinforcement);
        var fused = new NexusBuildingState { instanceId = NextId(save, NexusBuildingType.EquipmentWorkshop),
            type = NexusBuildingType.EquipmentWorkshop, gridX = arsenal.gridX, gridZ = arsenal.gridZ,
            rotationQuarterTurns = arsenal.rotationQuarterTurns, level = Math.Min(MaxBuildingLevel, level) };
        save.nexusBuildings.Add(fused);
        PreserveFusionStaff(save, fused, new[] { arsenal, smithy, carpentry, reinforcement });
        SyncFacilityLevel(save, fused);
        message = "As quatro instalações se fundiram na Oficina de Equipamentos Nível " + fused.level + ".";
        return true;
    }

    public static bool CanFuseMagicHall(GameSaveData save, string selectedId, out string message)
    {
        NexusBuildingState research = Find(save, selectedId);
        if (research == null || research.type != NexusBuildingType.MagicResearchLaboratory)
            research = FindFirst(save, NexusBuildingType.MagicResearchLaboratory);
        if (research == null) { message = "Construa o Laboratório de Pesquisa Mágica antes de formar o Salão."; return false; }
        NexusBuildingState alchemy = FindConnectedMagicType(save, research, NexusBuildingType.AlchemyLaboratory);
        NexusBuildingState library = FindConnectedMagicType(save, research, NexusBuildingType.Library);
        if (alchemy == null || library == null)
        { message = "A fusão exige Alquimia e Biblioteca na mesma rede física da Pesquisa Mágica."; return false; }
        NexusBuildingDefinition hall = NexusBuildingCatalog.Get(NexusBuildingType.MagicHall);
        foreach (GridCell cell in Cells(research.gridX, research.gridZ, hall.footprintWidth, hall.footprintDepth))
        {
            if (SettlementRules.Enabled(save) ? SettlementRules.SectionAt(save, cell.x, cell.z) < 0 : !InsideIsland(cell.x, cell.z, BuildRadius(save))) { message = "O Salão Mágico 3x3 não cabe nesta região."; return false; }
            foreach (NexusBuildingState other in save.nexusBuildings)
                if (other != null && other != research && other != alchemy && other != library && OccupiesCell(other, cell.x, cell.z))
                { message = "Libere a área 3x3 ao redor da Pesquisa antes da fusão."; return false; }
        }
        message = "Pesquisa Mágica, Alquimia e Biblioteca podem formar um Salão Mágico 3x3.";
        return true;
    }

    public static bool TryFuseMagicHall(GameSaveData save, string selectedId, out string message)
    {
        if (!CanEdit(save, out message) || !CanFuseMagicHall(save, selectedId, out message)) return false;
        NexusBuildingState research = Find(save, selectedId);
        if (research == null || research.type != NexusBuildingType.MagicResearchLaboratory)
            research = FindFirst(save, NexusBuildingType.MagicResearchLaboratory);
        NexusBuildingState alchemy = FindConnectedMagicType(save, research, NexusBuildingType.AlchemyLaboratory);
        NexusBuildingState library = FindConnectedMagicType(save, research, NexusBuildingType.Library);
        int level = Math.Max(2, Math.Max(research.level, Math.Max(alchemy.level, library.level)));
        save.nexusBuildings.Remove(research); save.nexusBuildings.Remove(alchemy); save.nexusBuildings.Remove(library);
        var hall = new NexusBuildingState
        {
            instanceId = NextId(save, NexusBuildingType.MagicHall), type = NexusBuildingType.MagicHall,
            gridX = research.gridX, gridZ = research.gridZ, rotationQuarterTurns = research.rotationQuarterTurns,
            level = Math.Min(MaxBuildingLevel, level)
        };
        save.nexusBuildings.Add(hall);
        PreserveFusionStaff(save, hall, new[] { research, alchemy, library });
        message = "As três instalações se fundiram no Salão Mágico Nível " + hall.level + ".";
        return true;
    }

    static NexusBuildingState FindConnectedMagicType(GameSaveData save, NexusBuildingState root, NexusBuildingType type)
    {
        if (save == null || root == null || save.nexusBuildings == null) return null;
        var frontier = new Queue<NexusBuildingState>();
        var visited = new HashSet<string>();
        frontier.Enqueue(root);
        while (frontier.Count > 0)
        {
            NexusBuildingState current = frontier.Dequeue();
            if (current == null || !visited.Add(current.instanceId)) continue;
            if (current.type == type) return current;
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(current);
            if (definition == null) continue;
            int width = NormalizeRotation(current.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
            int depth = NormalizeRotation(current.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
            foreach (NexusBuildingState candidate in save.nexusBuildings)
                if (candidate != null && !visited.Contains(candidate.instanceId) &&
                    SameAnnexNetwork(NexusBuildingType.AlchemyLaboratory, candidate.type) &&
                    FootprintsTouch(current.gridX, current.gridZ, width, depth, candidate)) frontier.Enqueue(candidate);
        }
        return null;
    }

    static NexusBuildingState FindTouching(GameSaveData save, NexusBuildingState parent, NexusBuildingType type)
    {
        if (save == null || parent == null || save.nexusBuildings == null) return null;
        NexusBuildingDefinition parentDefinition = NexusBuildingCatalog.Get(parent);
        int width = NormalizeRotation(parent.rotationQuarterTurns) % 2 == 0 ? parentDefinition.footprintWidth : parentDefinition.footprintDepth;
        int depth = NormalizeRotation(parent.rotationQuarterTurns) % 2 == 0 ? parentDefinition.footprintDepth : parentDefinition.footprintWidth;
        return save.nexusBuildings.Find(building => building != null && building.type == type &&
            FootprintsTouch(parent.gridX, parent.gridZ, width, depth, building));
    }

    static NexusBuildingState FindConnectedType(GameSaveData save, NexusBuildingState root, NexusBuildingType type)
    {
        if (save == null || root == null || save.nexusBuildings == null) return null;
        var frontier = new Queue<NexusBuildingState>();
        var visited = new HashSet<string>();
        frontier.Enqueue(root);
        while (frontier.Count > 0)
        {
            NexusBuildingState current = frontier.Dequeue();
            if (current == null || !visited.Add(current.instanceId)) continue;
            if (current.type == type) return current;
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(current);
            if (definition == null) continue;
            int width = NormalizeRotation(current.rotationQuarterTurns) % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
            int depth = NormalizeRotation(current.rotationQuarterTurns) % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
            foreach (NexusBuildingState candidate in save.nexusBuildings)
                if (candidate != null && !visited.Contains(candidate.instanceId) &&
                    SameAnnexNetwork(NexusBuildingType.Smithy, candidate.type) &&
                    FootprintsTouch(current.gridX, current.gridZ, width, depth, candidate)) frontier.Enqueue(candidate);
        }
        return null;
    }

    static IEnumerable<GridCell> Cells(int x, int z, int width, int depth)
    {
        int minX = x - (width - 1) / 2;
        int minZ = z - (depth - 1) / 2;
        for (int dz = 0; dz < depth; dz++)
            for (int dx = 0; dx < width; dx++) yield return new GridCell(minX + dx, minZ + dz);
    }

    static bool InsideIsland(int x, int z, int radius)
    {
        return Math.Abs(x) <= radius && Math.Abs(z) <= radius && x * x + z * z <= radius * radius + radius / 2;
    }

    static void AddRequired(GameSaveData save, NexusBuildingType type, int preferredX, int preferredZ)
    {
        if (FindFirst(save, type) != null) return;
        int x = preferredX, z = preferredZ;
        if (CellOccupied(save, x, z)) FindFreeCell(save, out x, out z);
        AddDefault(save, type, x, z);
    }

    static bool CellOccupied(GameSaveData save, int x, int z)
    {
        return save.nexusBuildings.Exists(building => building != null && building.gridX == x && building.gridZ == z);
    }

    static void FindFreeCell(GameSaveData save, out int x, out int z)
    {
        for (int radius = 0; radius <= MaximumGridRadius; radius++)
            for (int candidateZ = -radius; candidateZ <= radius; candidateZ++)
                for (int candidateX = -radius; candidateX <= radius; candidateX++)
                    if (!CellOccupied(save, candidateX, candidateZ) && InsideIsland(candidateX, candidateZ, MaximumGridRadius))
                    {
                        x = candidateX; z = candidateZ; return;
                    }
        x = 0; z = 0;
    }

    static void AddDefault(GameSaveData save, NexusBuildingType type, int x, int z)
    {
        save.nexusBuildings.Add(new NexusBuildingState
        {
            instanceId = NextId(save, type), type = type, gridX = x, gridZ = z, level = 1
        });
    }

    static string NextId(GameSaveData save, NexusBuildingType type)
    {
        save.nexusBuildSequence = Math.Max(0, save.nexusBuildSequence) + 1;
        return "building_" + save.nexusBuildSequence.ToString("D4") + "_" + type.ToString().ToLowerInvariant();
    }

    static void SyncFacilityLevel(GameSaveData save, NexusBuildingState building)
    {
        if (save == null || building == null) return;
        switch (building.type)
        {
            case NexusBuildingType.Forge:
            case NexusBuildingType.Smithy:
            case NexusBuildingType.Carpentry:
            case NexusBuildingType.ReinforcementFacility:
            case NexusBuildingType.EquipmentWorkshop:
            case NexusBuildingType.Storage: save.forgeLevel = Math.Max(save.forgeLevel, building.level); break;
            case NexusBuildingType.Refectory: save.infirmaryLevel = Math.Max(save.infirmaryLevel, building.level); break;
            case NexusBuildingType.TrainingGround: save.trainingHallLevel = Math.Max(save.trainingHallLevel, building.level); break;
            case NexusBuildingType.Inn:
            case NexusBuildingType.Residence: save.dormitoryLevel = Math.Max(save.dormitoryLevel, building.level); break;
        }
    }

    static int ExistingFacilityLevel(GameSaveData save, NexusBuildingType type)
    {
        switch (type)
        {
            case NexusBuildingType.Forge:
            case NexusBuildingType.Smithy:
            case NexusBuildingType.Carpentry:
            case NexusBuildingType.ReinforcementFacility:
            case NexusBuildingType.EquipmentWorkshop:
            case NexusBuildingType.Storage: return save.forgeLevel;
            case NexusBuildingType.Refectory: return save.infirmaryLevel;
            case NexusBuildingType.TrainingGround: return save.trainingHallLevel;
            case NexusBuildingType.Inn:
            case NexusBuildingType.Residence: return save.dormitoryLevel;
            default: return 1;
        }
    }

    static int NormalizeRotation(int value) => ((value % 4) + 4) % 4;
    static int ClampStyle(int style) => Math.Max(0, Math.Min(3, style));

    struct GridCell
    {
        public readonly int x, z;
        public GridCell(int x, int z) { this.x = x; this.z = z; }
    }
}
