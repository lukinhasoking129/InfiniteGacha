using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusWorldView
{
    void ChooseNextDestination(Resident resident)
    {
        ReleaseResidentDestination(resident);
        resident.routineStep++;
        int seed = Positive(StableHash(resident.hero.instanceId) + resident.routineStep * 7);
        if (TryBenchRoutine(resident, seed)) return;
        NexusBuildingType type;
        bool assigned = NexusTrainingRules.IsAssigned(currentSave, resident.hero);
        if (resident.hero.injuryDays > 0) type = NexusBuildingType.Refectory;
        else if (assigned) type = NexusBuildingType.TrainingGround;
        else if (resident.homeless) type = NexusBuildingType.NexusCore;
        else
        {
            NexusBuildingType[] routine =
            {
                NexusBuildingType.Inn, NexusBuildingType.Garden, NexusBuildingType.Storage,
                NexusBuildingType.Altar, NexusBuildingType.Temple, NexusBuildingType.Forge,
                NexusBuildingType.Refectory, NexusBuildingType.Smithy, NexusBuildingType.Carpentry,
                NexusBuildingType.ReinforcementFacility, NexusBuildingType.EquipmentWorkshop,
                NexusBuildingType.MagicResearchLaboratory, NexusBuildingType.AlchemyLaboratory,
                NexusBuildingType.Library, NexusBuildingType.MagicHall, NexusBuildingType.TacticsRoom
            };
            type = routine[seed % routine.Length];
        }
        if (resident.waitingAtCafe) type = NexusBuildingType.Refectory;
        NexusBuildingState building = resident.waitingAtCafe ? NexusBaseRules.Find(currentSave, resident.targetBuildingId) : FindBuildingForRoutine(type, seed);
        if (SettlementRules.Enabled(currentSave))
        {
            var worker = NexusStaffingRules.AssignedBuilding(currentSave, resident.hero.instanceId);
            if (!assigned && worker != null) building = worker;
            if (!assigned && worker == null && type == NexusBuildingType.Inn)
                building = NexusBaseRules.Find(currentSave, DormitoryRules.Resident(currentSave, resident.hero.instanceId)?.buildingId) ?? building;
            if (building != null && !DormitoryRules.CanAccess(currentSave, resident.hero, building)) building = NexusBaseRules.FindFirst(currentSave, NexusBuildingType.NexusCore);
        }
        if (building == null)
        {
            resident.state = NexusResidentActivityState.Idle;
            resident.activity = SettlementRules.Enabled(currentSave) ? SettlementText.Get("settlement.restingPlaza") : "Descansando perto do Núcleo";
            resident.wait = 2f;
            return;
        }
        // A Oficina substitui fisicamente Arsenal, Forja, Carpintaria e Reforço.
        // A atividade e o texto devem apontar para a instalação que realmente
        // existe, não para um componente já absorvido pela superconstrução.
        type = building.type;
        NexusBuildingState previousBuilding = NexusBaseRules.Find(currentSave, resident.targetBuildingId);
        if (resident.insideBuilding && previousBuilding == building)
        {
            resident.state = assigned && type == NexusBuildingType.TrainingGround ?
                NexusResidentActivityState.Assigned : NexusResidentActivityState.Interacting;
            resident.activity = ActivityFor(type, resident.state == NexusResidentActivityState.Assigned);
            resident.wait = 2.4f;
            return;
        }
        Vector2Int goal = InteractionCell(building, seed);
        bool queuedVisit = building.type == NexusBuildingType.Refectory && !resident.insideBuilding && !resident.waitingAtCafe &&
            !assigned && NexusStaffingRules.AssignedBuilding(currentSave, resident.hero.instanceId) == null;
        if (queuedVisit) goal = CafeQueueCell(building, seed);
        if (!TryReserveResidentGoal(resident, goal, IsEnclosedBuilding(building.type) && !queuedVisit, out goal))
        {
            resident.path.Clear(); resident.wait = .4f;
            return;
        }
        resident.cafeQueue = queuedVisit; resident.waitingAtCafe = false;
        Vector2Int start = new Vector2Int(Mathf.RoundToInt(resident.root.transform.localPosition.x / 2.05f),
            Mathf.RoundToInt(resident.root.transform.localPosition.z / 2.05f));
        bool leavingInterior = resident.insideBuilding && previousBuilding != null;
        Vector3? exitThreshold = null;
        Vector3? exitExterior = null;
        if (leavingInterior)
        {
            Vector2Int exteriorDoor = InteractionCell(previousBuilding, seed);
            if (WalkableCell(exteriorDoor, NexusBaseRules.BuildRadius(currentSave)))
            {
                start = exteriorDoor;
                exitThreshold = DoorThresholdPosition(previousBuilding);
                exitExterior = new Vector3(exteriorDoor.x * 2.05f, 0.12f, exteriorDoor.y * 2.05f);
            }
        }
        BuildResidentPath(resident, start, goal);
        if (resident.path.Count == 0 && start != goal)
        {
            ReleaseResidentDestination(resident);
            resident.wait = 1.2f;
            return;
        }
        if (exitExterior.HasValue)
        {
            Vector3[] remaining = resident.path.ToArray();
            resident.path.Clear();
            resident.path.Enqueue(exitThreshold.Value);
            resident.path.Enqueue(exitExterior.Value);
            foreach (Vector3 waypoint in remaining) resident.path.Enqueue(waypoint);
        }
        if (resident.path.Count == 0 && leavingInterior)
        {
            resident.insideBuilding = true;
            resident.enteringBuilding = false;
            SetResidentVisible(resident, false);
            resident.wait = 1.2f;
            resident.activity = "Aguardando a passagem da porta ficar livre";
            return;
        }
        if (resident.path.Count == 0 && start == goal) resident.path.Enqueue(new Vector3(goal.x * 2.05f, .12f, goal.y * 2.05f));
        if (leavingInterior && (ResidentWouldOverlap(resident, resident.root.transform.localPosition) ||
            !TryAcquireResidentDoor(resident, previousBuilding.instanceId)))
        {
            // Several workers may share the hidden interior. Reveal only when
            // the doorway origin is vacant; otherwise retry without teleporting.
            resident.path.Clear(); resident.wait = .35f;
            ReleaseResidentDestination(resident);
            return;
        }
        resident.exitBuildingId = leavingInterior ? previousBuilding.instanceId : null;
        resident.enteringBuilding = !queuedVisit && resident.path.Count > 0 && IsEnclosedBuilding(building.type);
        if (resident.enteringBuilding)
        {
            resident.path.Enqueue(DoorThresholdPosition(building));
            resident.path.Enqueue(DoorInteriorPosition(building));
        }
        resident.insideBuilding = false;
        SetResidentVisible(resident, true);
        resident.targetBuildingId = building.instanceId;
        resident.state = assigned && type == NexusBuildingType.TrainingGround ? NexusResidentActivityState.Assigned : NexusResidentActivityState.Walking;
        resident.activity = ActivityFor(type, resident.state == NexusResidentActivityState.Assigned);
        if (resident.homeless && !assigned)
            resident.activity = "Sem alojamento • procurando abrigo";
        else if (!assigned && type == NexusBuildingType.Garden && resident.routineStep % 3 == 0)
            resident.activity = "Conversando no Jardim";
        else if (resident.hero.injuryDays == 0 && type == NexusBuildingType.Refectory)
            resident.activity = "Sentado no Refeitório";
        if (queuedVisit) resident.activity = GameText.Get("living.resident.queue");
        if (resident.path.Count > 0) resident.destination = resident.path.Peek();
        else { resident.wait = 1.2f; resident.activity = "Aguardando a porta ficar livre"; }
        if (resident.label != null) resident.label.text = resident.hero.displayName + "\nA caminho de " + NexusBuildingCatalog.Get(type).shortName;
    }

    Vector3 SafeResidentSpawn(int index, int seed, Resident ignored = null)
    {
        int radius = currentSave == null ? NexusBaseRules.GridRadius : NexusBaseRules.BuildRadius(currentSave);
        int span = radius * 2 + 1;
        int cellCount = span * span;
        int start = Positive(seed + index * 31) % cellCount;
        // Walking by a coprime step visits every cell exactly once. The previous
        // arithmetic sampled only part of the grid and frequently fell back to
        // the same three points in the centre.
        int step = cellCount % 2 == 0 ? cellCount - 1 : cellCount - 2;
        while (GreatestCommonDivisor(step, cellCount) != 1) step -= 2;
        for (int attempt = 0; attempt < cellCount; attempt++)
        {
            int value = (start + attempt * step) % cellCount;
            int x = value % span - radius;
            int z = value / span % span - radius;
            Vector3 candidate = new Vector3(x * 2.05f, 0.12f, z * 2.05f);
            if (WalkableCell(new Vector2Int(x, z), radius) && !ResidentWouldOverlap(ignored, candidate)) return candidate;
        }
        // A completely full grid is exceptional. Keep the deterministic result
        // inside the wall instead of stacking everybody at the origin.
        float angle = index * 2.39996323f;
        float distance = Mathf.Max(1f, radius - 0.75f) * 2.05f;
        return new Vector3(Mathf.Cos(angle) * distance, 0.12f, Mathf.Sin(angle) * distance);
    }

    static int GreatestCommonDivisor(int a, int b)
    {
        a = Mathf.Abs(a); b = Mathf.Abs(b);
        while (b != 0) { int remainder = a % b; a = b; b = remainder; }
        return Mathf.Max(1, a);
    }

    void RecoverInvalidResidentPositions()
    {
        int radius = currentSave == null ? NexusBaseRules.GridRadius : NexusBaseRules.BuildRadius(currentSave);
        var accepted = new List<Resident>();
        for (int i = 0; i < residents.Count; i++)
        {
            Resident resident = residents[i];
            if (resident == null || resident.root == null || resident.insideBuilding) continue;
            Vector3 position = resident.root.transform.localPosition;
            Vector2Int cell = new Vector2Int(Mathf.RoundToInt(position.x / 2.05f), Mathf.RoundToInt(position.z / 2.05f));
            bool invalid = !WalkableCell(cell, radius);
            for (int j = 0; !invalid && j < accepted.Count; j++)
            {
                Vector3 other = accepted[j].root.transform.localPosition;
                float dx = position.x - other.x, dz = position.z - other.z;
                invalid = dx * dx + dz * dz < ResidentLocalAvoidance.Clearance * ResidentLocalAvoidance.Clearance;
            }
            if (invalid)
            {
                int seed = resident.hero == null || resident.hero.visualSeed == 0 ?
                    StableHash(resident.hero == null ? i.ToString() : resident.hero.instanceId) : resident.hero.visualSeed;
                position = SafeResidentSpawn(i, seed, resident);
                resident.root.transform.localPosition = position;
                resident.destination = position;
                resident.path.Clear();
                ReleaseResidentDestination(resident);
                resident.insideBuilding = resident.enteringBuilding = false;
                resident.exitBuildingId = resident.doorLeaseBuildingId = null;
                resident.wait = 0.2f + i * 0.08f;
                SetResidentVisible(resident, true);
            }
            accepted.Add(resident);
        }
    }

    bool TryNearestFreeResidentPosition(Resident resident, Vector3 origin, out Vector3 result)
    {
        int radius = currentSave == null ? NexusBaseRules.GridRadius : NexusBaseRules.BuildRadius(currentSave);
        Vector2Int center = new Vector2Int(Mathf.RoundToInt(origin.x / 2.05f), Mathf.RoundToInt(origin.z / 2.05f));
        for (int ring = 1; ring <= radius * 2; ring++)
            for (int x = -ring; x <= ring; x++)
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int z = (ring - Mathf.Abs(x)) * sign;
                    Vector2Int cell = center + new Vector2Int(x, z);
                    Vector3 candidate = new Vector3(cell.x * 2.05f, 0.12f, cell.y * 2.05f);
                    if (WalkableCell(cell, radius) && !ResidentWouldOverlap(resident, candidate))
                    { result = candidate; return true; }
                }
        result = origin;
        return false;
    }

    NexusBuildingState FindBuildingForRoutine(NexusBuildingType type, int seed)
    {
        if (currentSave == null || currentSave.nexusBuildings == null) return null;
        if (IsWorkshopComponent(type))
        {
            NexusBuildingState workshop = NexusBaseRules.FindFirst(currentSave, NexusBuildingType.EquipmentWorkshop);
            if (workshop != null) return workshop;
        }
        if (IsMagicComponent(type))
        {
            NexusBuildingState hall = NexusBaseRules.FindFirst(currentSave, NexusBuildingType.MagicHall);
            if (hall != null) return hall;
        }
        var matches = new List<NexusBuildingState>();
        foreach (NexusBuildingState building in currentSave.nexusBuildings)
            if (building != null && building.type == type) matches.Add(building);
        return matches.Count == 0 ? NexusBaseRules.FindFirst(currentSave, NexusBuildingType.NexusCore) : matches[seed % matches.Count];
    }

    static bool IsWorkshopComponent(NexusBuildingType type)
    {
        return type == NexusBuildingType.Forge || type == NexusBuildingType.Smithy ||
            type == NexusBuildingType.Carpentry || type == NexusBuildingType.ReinforcementFacility ||
            type == NexusBuildingType.EquipmentWorkshop;
    }

    static bool IsMagicComponent(NexusBuildingType type)
    {
        return type == NexusBuildingType.MagicResearchLaboratory || type == NexusBuildingType.AlchemyLaboratory ||
            type == NexusBuildingType.Library || type == NexusBuildingType.MagicHall;
    }

    static bool IsEnclosedBuilding(NexusBuildingType type)
    {
        return type != NexusBuildingType.NexusCore && type != NexusBuildingType.TrainingGround && type != NexusBuildingType.Garden &&
            type != NexusBuildingType.TowerGate;
    }

    Vector2Int InteractionCell(NexusBuildingState building, int seed)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        int rotation = ((building.rotationQuarterTurns % 4) + 4) % 4;
        int width = definition == null ? 1 : (rotation % 2 == 0 ? definition.footprintWidth : definition.footprintDepth);
        int depth = definition == null ? 1 : (rotation % 2 == 0 ? definition.footprintDepth : definition.footprintWidth);
        int minX = building.gridX - (width - 1) / 2, maxX = minX + width - 1;
        int minZ = building.gridZ - (depth - 1) / 2, maxZ = minZ + depth - 1;
        if (rotation == 1) return new Vector2Int(minX - 1, building.gridZ);
        if (rotation == 2) return new Vector2Int(building.gridX, maxZ + 1);
        if (rotation == 3) return new Vector2Int(maxX + 1, building.gridZ);
        return new Vector2Int(building.gridX, minZ - 1);
    }

    Vector3 DoorThresholdPosition(NexusBuildingState building)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        int rotation = ((building.rotationQuarterTurns % 4) + 4) % 4;
        int width = definition == null ? 1 : (rotation % 2 == 0 ? definition.footprintWidth : definition.footprintDepth);
        int depth = definition == null ? 1 : (rotation % 2 == 0 ? definition.footprintDepth : definition.footprintWidth);
        int minX = building.gridX - (width - 1) / 2, maxX = minX + width - 1;
        int minZ = building.gridZ - (depth - 1) / 2, maxZ = minZ + depth - 1;
        if (rotation == 1) return new Vector3((minX - 0.34f) * 2.05f, 0.12f, building.gridZ * 2.05f);
        if (rotation == 2) return new Vector3(building.gridX * 2.05f, 0.12f, (maxZ + 0.34f) * 2.05f);
        if (rotation == 3) return new Vector3((maxX + 0.34f) * 2.05f, 0.12f, building.gridZ * 2.05f);
        return new Vector3(building.gridX * 2.05f, 0.12f, (minZ - 0.34f) * 2.05f);
    }

    Vector3 DoorInteriorPosition(NexusBuildingState building)
    {
        // The final waypoint is deliberately just behind the visible door. The
        // resident is hidden only after reaching it, which makes entering and
        // leaving happen through the doorway instead of teleporting through a wall.
        int rotation = ((building.rotationQuarterTurns % 4) + 4) % 4;
        Vector3 center = new Vector3(building.gridX * 2.05f, 0.12f, building.gridZ * 2.05f);
        if (rotation == 1) return center + Vector3.left * 0.34f;
        if (rotation == 2) return center + Vector3.forward * 0.34f;
        if (rotation == 3) return center + Vector3.right * 0.34f;
        return center + Vector3.back * 0.34f;
    }

    static void SetResidentVisible(Resident resident, bool visible)
    {
        if (resident == null || resident.root == null) return;
        Renderer[] renderers = resident.root.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer renderer in renderers) renderer.enabled = visible;
    }

    bool ResidentWouldOverlap(Resident movingResident, Vector3 next)
    {
        const float minimumDistance = ResidentLocalAvoidance.Clearance;
        foreach (Resident other in residents)
        {
            if (other == null || other == movingResident || other.root == null || other.insideBuilding) continue;
            Vector3 position = other.root.transform.localPosition;
            float dx = next.x - position.x, dz = next.z - position.z;
            if (dx * dx + dz * dz < minimumDistance * minimumDistance) return true;
        }
        return false;
    }

    void BuildResidentPath(Resident resident, Vector2Int start, Vector2Int goal)
    {
        resident.path.Clear();
        int radius = NexusBaseRules.BuildRadius(currentSave);
        var frontier = new Queue<Vector2Int>();
        var visited = new HashSet<Vector2Int>();
        var previous = new Dictionary<Vector2Int, Vector2Int>();
        frontier.Enqueue(start);
        visited.Add(start);
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        bool found = start == goal;
        while (frontier.Count > 0 && !found)
        {
            Vector2Int current = frontier.Dequeue();
            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;
                // The exterior door cell must be genuinely free as well. The old
                // exception for the goal let residents cut through an adjoining
                // building whenever that building happened to cover the door.
                if (visited.Contains(next) || !WalkableCell(next, radius) || !CanResidentEnterSection(resident, next)) continue;
                visited.Add(next);
                previous[next] = current;
                if (next == goal) { found = true; break; }
                frontier.Enqueue(next);
            }
        }
        if (!found) return;
        var reversed = new List<Vector2Int>();
        Vector2Int step = goal;
        while (step != start)
        {
            reversed.Add(step);
            Vector2Int before;
            if (!previous.TryGetValue(step, out before)) break;
            step = before;
        }
        reversed.Reverse();
        foreach (Vector2Int cell in reversed)
            resident.path.Enqueue(new Vector3(cell.x * 2.05f, 0.12f, cell.y * 2.05f));
    }

    bool WalkableCell(Vector2Int cell, int radius)
    {
        if (SettlementRules.Enabled(currentSave)) { if (!SettlementRules.IsWalkableArea(currentSave, cell.x, cell.y)) return false; }
        else if (Mathf.Abs(cell.x) > radius || Mathf.Abs(cell.y) > radius ||
            cell.x * cell.x + cell.y * cell.y > radius * radius + radius / 2) return false;
        if (currentSave == null || currentSave.nexusBuildings == null) return true;
        foreach (NexusBuildingState building in currentSave.nexusBuildings)
            if (NexusBaseRules.OccupiesCell(building, cell.x, cell.y)) return false;
        return true;
    }

    static string ActivityFor(NexusBuildingType type, bool assigned)
    {
        if (assigned) return "Treinamento designado";
        switch (type)
        {
            case NexusBuildingType.Inn: return "Descansando no Alojamento";
            case NexusBuildingType.Garden: return "Observando o Jardim";
            case NexusBuildingType.Storage: return "Ajudando no Armazém";
            case NexusBuildingType.Altar: return "Observando o Portal";
            case NexusBuildingType.Temple: return "Estudando no Altar";
            case NexusBuildingType.Forge: return "Visitando o Arsenal";
            case NexusBuildingType.Smithy: return "Ajudando na Forja";
            case NexusBuildingType.Carpentry: return "Trabalhando na Carpintaria";
            case NexusBuildingType.ReinforcementFacility: return "Observando um reforço";
            case NexusBuildingType.EquipmentWorkshop: return "Trabalhando na Oficina";
            case NexusBuildingType.Refectory: return "Fazendo uma refeição na Cafeteria";
            case NexusBuildingType.MagicResearchLaboratory: return "Investigando um fenômeno arcano";
            case NexusBuildingType.AlchemyLaboratory: return "Preparando reagentes alquímicos";
            case NexusBuildingType.Library: return "Estudando na Biblioteca";
            case NexusBuildingType.MagicHall: return "Estudando no Salão Mágico";
            case NexusBuildingType.AdvancementHall: return "Observando um ritual de avanço";
            case NexusBuildingType.TacticsRoom: return "Analisando uma formação";
            default: return SettlementRules.Enabled(GameSaveService.Current) ? SettlementText.Get("settlement.observingPlaza") : "Observando o Centro da Cidade";
        }
    }

}
