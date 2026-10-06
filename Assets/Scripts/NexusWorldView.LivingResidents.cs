using UnityEngine;

public sealed partial class NexusWorldView
{
    float plazaReaction;
    public int VisibleResidentCount
    {
        get { int count = 0; foreach (var r in residents) if (r != null && !r.insideBuilding) count++; return count; }
    }
    void OnEnable() { GameEventBus.Subscribe<BuildingUpgraded>(ResidentUpgrade); GameEventBus.Subscribe<BuildingCompleted>(ResidentBuilt); }
    void OnDisable() { GameEventBus.Unsubscribe<BuildingUpgraded>(ResidentUpgrade); GameEventBus.Unsubscribe<BuildingCompleted>(ResidentBuilt); }
    void ResidentUpgrade(BuildingUpgraded e) { if (e.type == NexusBuildingType.NexusCore && currentSave != null) plazaReaction = 2.5f; }
    void ResidentBuilt(BuildingCompleted e) { if (currentSave != null) plazaReaction = 2.5f; }
    bool ResidentAway(HeroInstance hero)
    {
        if (currentSave == null || hero == null) return false;
        if (DungeonActivityRules.IsReserved(currentSave, hero.instanceId)) return true;
        if (currentSave.activeMission?.heroes != null)
            foreach (var unit in currentSave.activeMission.heroes) if (unit != null && unit.id == hero.instanceId) return true;
        return false;
    }
    void UpdateResidentReactions(float delta)
    {
        bool newlyObserved = plazaReaction > 0; plazaReaction = 0;
        foreach (var r in residents)
        {
            if (r == null || r.root == null || r.insideBuilding) continue;
            if (newlyObserved && r.wait > 0 && r.reactionTime <= 0)
            {
                r.activityBeforeReaction = r.activity; r.reactionTime = 2.5f;
                r.activity = GameText.Get("living.resident.react"); r.wait = Mathf.Max(r.wait, r.reactionTime);
                var plaza = NexusBaseRules.FindFirst(currentSave, NexusBuildingType.NexusCore);
                Vector3 p = plaza == null ? Vector3.zero : new Vector3(plaza.gridX * 2.05f, 0, plaza.gridZ * 2.05f);
                r.root.transform.localRotation = ProceduralAvatarFactory.RotationForMovement(p - r.root.transform.localPosition);
                if (r.label != null) r.label.text = r.hero.displayName + "\n" + r.activity;
            }
            if (r.reactionTime <= 0) continue;
            r.reactionTime -= delta;
            if (r.reactionTime <= 0)
            { r.activity = r.activityBeforeReaction; if (r.label != null) r.label.text = r.hero.displayName + "\n" + r.activity; }
        }
    }
    bool TryBenchRoutine(Resident r, int seed)
    {
        if (r.insideBuilding || r.waitingAtCafe || r.routineStep % 5 != 0 || NexusTrainingRules.IsAssigned(currentSave, r.hero) ||
            NexusStaffingRules.AssignedBuilding(currentSave, r.hero.instanceId) != null) return false;
        Vector3 seat = LivingBenchPosition(seed % 4);
        var goal = new Vector2Int(Mathf.RoundToInt(seat.x / 2.05f), Mathf.RoundToInt(seat.z / 2.05f));
        if (!WalkableCell(goal, NexusBaseRules.BuildRadius(currentSave)) || !CanResidentEnterSection(r, goal)) return false;
        if (!TryReserveResidentGoal(r, goal, false, out goal)) return false;
        var p = r.root.transform.localPosition;
        BuildResidentPath(r, new Vector2Int(Mathf.RoundToInt(p.x / 2.05f),Mathf.RoundToInt(p.z / 2.05f)), goal);
        if (r.path.Count == 0) { ReleaseResidentDestination(r); return false; }
        r.destination = r.path.Peek(); r.state = NexusResidentActivityState.Walking;
        r.enteringBuilding = false; r.targetBuildingId = null; r.activity = GameText.Get("living.resident.bench");
        if (r.label != null) r.label.text = r.hero.displayName + "\n" + r.activity;
        return true;
    }
    Vector2Int CafeQueueCell(NexusBuildingState b, int seed)
    {
        Vector2Int door = InteractionCell(b, seed);
        Vector2Int side = b.rotationQuarterTurns % 2 == 0 ? Vector2Int.right : Vector2Int.up;
        int offset = seed % 3 - 1; var result = door + side * offset;
        if (!WalkableCell(result, NexusBaseRules.BuildRadius(currentSave))) return door;
        return result;
    }
}
