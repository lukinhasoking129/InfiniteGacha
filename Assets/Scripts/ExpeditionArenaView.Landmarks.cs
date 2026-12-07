using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    void BuildWorldRoutes(MissionRun run, Color roomColor)
    {
        var points = new List<Vector3> { new Vector3(run.extractionX, 0, run.extractionZ) };
        float savedX = run.stageCenterX, savedZ = run.stageCenterZ;
        float savedExtractionX = run.extractionX, savedExtractionZ = run.extractionZ;
        for (int stage = 0; stage < run.objectiveStageCount; stage++)
        {
            TowerRules.SetStagePosition(run, stage);
            points.Add(new Vector3(run.stageCenterX, 0, run.stageCenterZ));
        }
        run.stageCenterX = savedX; run.stageCenterZ = savedZ;
        run.extractionX = savedExtractionX; run.extractionZ = savedExtractionZ;

        Color road = Color.Lerp(roomColor, new Color(0.42f, 0.32f, 0.23f), 0.66f);
        for (int i = 0; i + 1 < points.Count; i++)
        {
            Vector3 direction = points[i + 1] - points[i];
            GameObject segment = Primitive("ContinuousRoute_" + i, world.transform, PrimitiveType.Cube,
                (points[i] + points[i + 1]) * 0.5f + Vector3.up * 0.025f,
                new Vector3(direction.magnitude, 0.035f, 1.18f), road);
            segment.GetComponent<Renderer>().sharedMaterial = FlatMaterial(road);
            segment.transform.localRotation = Quaternion.Euler(0, -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg, 0);
            for (int rune = 1; rune <= 3; rune++)
            {
                Vector3 point = Vector3.Lerp(points[i], points[i + 1], rune / 4f) + Vector3.up * 0.055f;
                GameObject sigil = GlowPrimitive("RouteSigil", PrimitiveType.Cube, point,
                    new Vector3(0.42f, 0.025f, 0.08f), new Color(0.18f, 0.88f, 0.84f), 0.55f);
                sigil.transform.localRotation = segment.transform.localRotation * Quaternion.Euler(0, 45f, 0);
            }
        }
        for (int i = 1; i < points.Count; i++)
        {
            Color sectorColor = i == points.Count - 1 ? new Color(0.72f, 0.22f, 0.50f) :
                Color.Lerp(roomColor, new Color(0.18f, 0.82f, 0.78f), i / (float)points.Count);
            for (int rune = 0; rune < 8; rune++)
            {
                float angle = rune * Mathf.PI * 0.25f;
                Vector3 point = points[i] + new Vector3(Mathf.Cos(angle) * 2.35f, 0.035f, Mathf.Sin(angle) * 2.35f);
                GameObject stone = GlowPrimitive("SectorRune_" + i, PrimitiveType.Cube, point,
                    new Vector3(0.48f, 0.05f, 0.16f), sectorColor, i == points.Count - 1 ? 0.70f : 0.42f);
                stone.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 0);
            }
            GlowPrimitive("SectorBeacon_" + i, PrimitiveType.Cylinder,
                points[i] + Vector3.up * 0.72f, new Vector3(0.20f, 0.72f, 0.20f),
                Color.Lerp(sectorColor, Color.white, 0.34f), 0.75f);
        }
    }

    void BuildRoomLandmarks(MissionRun run, Color roomColor)
    {
        float centerX = run != null && run.openWorld ? run.stageCenterX : 0f;
        float centerZ = run != null && run.openWorld ? run.stageCenterZ : 0f;
        if (run.currentRoomType == TowerRoomType.Boss)
        {
            Primitive("BossGate", world.transform, PrimitiveType.Cube, new Vector3(centerX, 1.5f, centerZ + 7.1f), new Vector3(5.2f, 3f, 0.35f), new Color(0.12f, 0.04f, 0.18f));
            for (int i = -2; i <= 2; i++) Primitive("GateRune", world.transform, PrimitiveType.Cube,
                new Vector3(centerX + i * 0.85f, 1.5f + Mathf.Abs(i) * 0.15f, centerZ + 6.88f), new Vector3(0.18f, 1.45f, 0.06f), Color.Lerp(roomColor, Color.white, 0.45f));
        }
        else if (run.currentRoomType == TowerRoomType.Elite)
        {
            for (int i = -2; i <= 2; i += 2)
            {
                GameObject spike = Primitive("EliteSpike", world.transform, PrimitiveType.Cylinder, new Vector3(centerX + i * 3.4f, 0.55f, centerZ + 2.7f), new Vector3(0.32f, 0.75f, 0.32f), Color.Lerp(roomColor, Color.red, 0.35f));
                spike.transform.localRotation = Quaternion.Euler(12, 0, i * 7);
            }
        }
        else
        {
            for (int i = -1; i <= 1; i += 2)
                GlowPrimitive("NexusBrazier", PrimitiveType.Cylinder, new Vector3(centerX + i * 5.6f, 0.36f, centerZ - 4.6f),
                    new Vector3(0.34f, 0.36f, 0.34f), Color.Lerp(roomColor, Color.cyan, 0.42f), 0.55f);
        }
    }

    void BuildObjectiveLandmark(MissionRun run, Color roomColor)
    {
        if (objectiveRoot != null) Destroy(objectiveRoot.gameObject);
        objectiveRoot = new GameObject("CurrentObjectiveLandmarks").transform;
        objectiveRoot.gameObject.layer = worldLayer;
        objectiveRoot.SetParent(world.transform, false);
        objectiveMarker = null;
        objectiveStageShown = run == null ? -1 : run.objectiveStage;
        objectiveTypeShown = run == null ? MissionObjectiveType.Elimination : run.objectiveType;
        if (TowerChallengeRules.IsFloor20(run)) { BuildFloor20Landmarks(run, roomColor); return; }
        if (run != null && run.isSpecialMission) BuildTwinGoddessStatue(run, roomColor);
        if (MissionSimulation.IsValemuralDefense(run)) BuildValemuralDefenseSite(run, roomColor);
        SyncMountOpportunities(run);
        RefreshFloor20Landmarks(run);
        if (run == null || run.objectiveType == MissionObjectiveType.Elimination || run.objectiveType == MissionObjectiveType.Boss) return;
        Color signal = Color.Lerp(roomColor, new Color(0.25f, 1f, 0.92f), 0.72f);
        float anchorX, anchorZ;
        MissionObjectiveRules.ObjectiveAnchor(run, out anchorX, out anchorZ);
        if (DailyDungeonRules.IsGathering(run) && run.objectiveType == MissionObjectiveType.Gathering)
        {
            objectiveMarker = Primitive("MasterPortal", objectiveRoot, PrimitiveType.Cylinder,
                new Vector3(run.extractionX, 0.20f, run.extractionZ), new Vector3(2.3f, 0.12f, 2.3f), signal);
            Primitive("MasterPortalCore", objectiveMarker.transform, PrimitiveType.Cylinder, new Vector3(0, 0.45f, 0),
                new Vector3(1.45f, 0.48f, 1.45f), Color.Lerp(signal, Color.white, 0.44f));
            if (run.dailyResources != null) for (int i = 0; i < run.dailyResources.Count; i++)
            {
                DailyResourceState resource = run.dailyResources[i];
                if (resource == null || resource.collected) continue;
                GameObject deposit = GlowPrimitive("DailyResource_" + i, PrimitiveType.Cube,
                    new Vector3(resource.x, 0.52f, resource.z), new Vector3(0.55f, 0.90f, 0.55f),
                    Color.Lerp(signal, new Color(0.92f, 0.62f, 0.22f), (int)run.dailyMaterialRank / 8f), 0.42f);
                deposit.transform.SetParent(objectiveRoot, true);
                deposit.transform.localRotation = Quaternion.Euler(18f, i * 37f, 18f);
            }
        }
        else if (run.objectiveType == MissionObjectiveType.Defense || run.objectiveType == MissionObjectiveType.Simultaneous ||
            run.objectiveType == MissionObjectiveType.ProtectStructure || run.objectiveType == MissionObjectiveType.CapturePosition ||
            run.objectiveType == MissionObjectiveType.Narrative)
        {
            objectiveMarker = Primitive("ObjectiveCore", objectiveRoot, PrimitiveType.Cylinder,
                new Vector3(anchorX, 0.55f, anchorZ),
                new Vector3(1.15f, 0.55f, 1.15f), signal);
            Primitive("ObjectiveCoreLight", objectiveMarker.transform, PrimitiveType.Sphere, new Vector3(0, 1.2f, 0),
                new Vector3(0.65f, 0.65f, 0.65f), Color.Lerp(signal, Color.white, 0.5f));
        }
        else if (run.objectiveType == MissionObjectiveType.Reconnaissance)
        {
            objectiveMarker = Primitive("ScanBeaconA", objectiveRoot, PrimitiveType.Cylinder, new Vector3(anchorX + 5f, 0.18f, anchorZ + 3.4f),
                new Vector3(1.25f, 0.08f, 1.25f), signal);
            Primitive("ScanBeaconB", objectiveRoot, PrimitiveType.Cylinder, new Vector3(anchorX - 5f, 0.18f, anchorZ + 3.4f),
                new Vector3(1.25f, 0.08f, 1.25f), Color.Lerp(signal, Color.black, 0.25f));
        }
        else if (run.objectiveType == MissionObjectiveType.Escort || run.objectiveType == MissionObjectiveType.Rescue)
        {
            float targetX, targetZ; MissionObjectiveRules.GuidanceTarget(run, out targetX, out targetZ);
            objectiveMarker = Primitive("NexusEcho", objectiveRoot, PrimitiveType.Sphere, new Vector3(targetX, 0.75f, targetZ),
                new Vector3(0.8f, 0.8f, 0.8f), signal);
            Primitive("NexusEchoRing", objectiveMarker.transform, PrimitiveType.Cylinder, new Vector3(0, -0.82f, 0),
                new Vector3(1.8f, 0.04f, 1.8f), Color.Lerp(signal, Color.white, 0.30f));
        }
        else if (run.objectiveType == MissionObjectiveType.SplitOperation)
        {
            objectiveMarker = Primitive("SplitBeaconA", objectiveRoot, PrimitiveType.Cylinder, new Vector3(anchorX - 5f, 0.18f, anchorZ + 2.5f),
                new Vector3(1.4f, 0.08f, 1.4f), signal);
            Primitive("SplitBeaconB", objectiveRoot, PrimitiveType.Cylinder, new Vector3(anchorX + 5f, 0.18f, anchorZ + 2.5f),
                new Vector3(1.4f, 0.08f, 1.4f), Color.Lerp(signal, Color.white, 0.22f));
        }
        else if (run.objectiveType == MissionObjectiveType.Survival || run.objectiveType == MissionObjectiveType.Escape)
        {
            float targetX, targetZ; MissionObjectiveRules.GuidanceTarget(run, out targetX, out targetZ);
            objectiveMarker = Primitive("SurvivalAnchor", objectiveRoot, PrimitiveType.Cylinder, new Vector3(targetX, 0.08f, targetZ),
                new Vector3(3.2f, 0.035f, 3.2f), new Color(signal.r, signal.g, signal.b, 0.7f));
        }
        else if (run.objectiveType == MissionObjectiveType.DestroyTarget)
            objectiveMarker = Primitive("PriorityTarget", objectiveRoot, PrimitiveType.Cylinder, new Vector3(anchorX, 0.08f, anchorZ + 3.8f),
                new Vector3(2.0f, 0.035f, 2.0f), new Color(1f, 0.22f, 0.18f, 0.8f));
        if (objectiveMarker != null) objectiveMarkerScale = objectiveMarker.transform.localScale;
    }

    void BuildTwinGoddessStatue(MissionRun run, Color roomColor)
    {
        float x, z;
        MissionObjectiveRules.ObjectiveAnchor(run, out x, out z);
        Color purpose = run.twinGoddessStatueMode == 1 ? new Color(0.22f, 0.88f, 0.92f) :
            run.twinGoddessStatueMode == 2 ? new Color(1f, 0.24f, 0.32f) : new Color(0.90f, 0.69f, 0.25f);
        GameObject shrine = Primitive("TwinGoddessShrine", objectiveRoot, PrimitiveType.Cylinder,
            new Vector3(x, 0.32f, z), new Vector3(2.15f, 0.32f, 2.15f), Color.Lerp(roomColor, purpose, 0.55f));
        Primitive("ShrineRing", shrine.transform, PrimitiveType.Cylinder, new Vector3(0, 0.42f, 0),
            new Vector3(1.48f, 0.13f, 1.48f), purpose);
        for (int side = -1; side <= 1; side += 2)
        {
            Color stone = side < 0 ? Color.Lerp(Color.white, purpose, 0.22f) : Color.Lerp(new Color(0.42f, 0.46f, 0.58f), purpose, 0.28f);
            Primitive("GoddessBody", shrine.transform, PrimitiveType.Capsule, new Vector3(side * 0.48f, 1.45f, 0),
                new Vector3(0.42f, 0.92f, 0.42f), stone);
            Primitive("GoddessHead", shrine.transform, PrimitiveType.Sphere, new Vector3(side * 0.48f, 2.47f, -0.02f),
                new Vector3(0.38f, 0.38f, 0.38f), stone);
            GameObject wing = Primitive("GoddessWing", shrine.transform, PrimitiveType.Cube,
                new Vector3(side * 0.86f, 1.70f, 0.16f), new Vector3(0.16f, 1.18f, 0.58f), stone);
            wing.transform.localRotation = Quaternion.Euler(0, side * 12f, side * 24f);
        }
        GlowPrimitive("GoddessBond", PrimitiveType.Sphere, new Vector3(x, 3.05f, z),
            new Vector3(0.32f, 0.32f, 0.32f), purpose, 0.72f).transform.SetParent(objectiveRoot, true);
    }

    void BuildValemuralDefenseSite(MissionRun run, Color roomColor)
    {
        float cityX, cityZ, bridgeX, bridgeZ;
        MissionSimulation.ValemuralCityAnchor(run, out cityX, out cityZ);
        MissionSimulation.ValemuralBridgeAnchor(run, out bridgeX, out bridgeZ);
        Color stone = Color.Lerp(new Color(0.24f, 0.27f, 0.31f), roomColor, 0.24f);
        Color wood = new Color(0.25f, 0.13f, 0.065f);
        Color guard = new Color(0.34f, 0.58f, 0.78f);
        for (int side = -1; side <= 1; side += 2)
        {
            Primitive("CityWall", objectiveRoot, PrimitiveType.Cube,
                new Vector3(cityX + side * 9.5f, 1.5f, cityZ + 1.5f), new Vector3(1.1f, 3f, 15f), stone);
            Primitive("CityHouse", objectiveRoot, PrimitiveType.Cube,
                new Vector3(cityX + side * 6.2f, 1.1f, cityZ - 7.2f), new Vector3(4.2f, 2.2f, 3.8f), Color.Lerp(stone, wood, 0.32f));
        }
        Primitive("NorthBridgeDeck", objectiveRoot, PrimitiveType.Cube,
            new Vector3(bridgeX, 0.38f, bridgeZ), new Vector3(7.2f, 0.38f, 12f), wood);
        for (int side = -1; side <= 1; side += 2)
            Primitive("NorthBridgeRail", objectiveRoot, PrimitiveType.Cube,
                new Vector3(bridgeX + side * 3.3f, 1.0f, bridgeZ), new Vector3(0.24f, 1f, 12f), stone);
        // A small proxy formation communicates the 500 defenders without
        // allocating hundreds of animated objects. Exact force counts live in
        // the authoritative objective HUD and simulation.
        for (int i = 0; i < 12; i++)
        {
            float gx = cityX + (i % 6 - 2.5f) * 1.45f;
            float gz = cityZ + 4.0f + (i / 6) * 1.7f;
            Primitive("ValemuralGuardProxy", objectiveRoot, PrimitiveType.Capsule,
                new Vector3(gx, 0.82f, gz), new Vector3(0.28f, 0.76f, 0.28f), guard);
        }
    }

    void SyncMountOpportunities(MissionRun run)
    {
        if (objectiveRoot == null || run == null || run.mountOpportunities == null) return;
        for (int i = 0; i < run.mountOpportunities.Count; i++)
        {
            MountOpportunityState state = run.mountOpportunities[i];
            if (state == null) continue;
            string objectName = "MountPickup_" + i;
            Transform existing = objectiveRoot.Find(objectName);
            if (existing == null)
            {
                if(MeshyCreaturePresentation.TryCreateMountPickup(state.mountType,objectName,objectiveRoot,new Vector3(state.x,0,state.z),worldLayer,out var nativeMount))
                {Primitive("MountSignal",nativeMount.transform,PrimitiveType.Sphere,new Vector3(0,2.15f,0),new Vector3(.22f,.22f,.22f),new Color(.18f,.94f,1f));nativeMount.SetActive(!state.claimed);continue;}
                Color hide = state.mountType != null && state.mountType.IndexOf("Lobo", System.StringComparison.OrdinalIgnoreCase) >= 0
                    ? new Color(0.22f, 0.25f, 0.31f) : new Color(0.38f, 0.23f, 0.12f);
                GameObject root = Primitive(objectName, objectiveRoot, PrimitiveType.Capsule,
                    new Vector3(state.x, 0.78f, state.z), new Vector3(0.68f, 0.82f, 0.78f), hide);
                root.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                Primitive("MountHead", root.transform, PrimitiveType.Cube, new Vector3(0, -0.72f, -0.55f),
                    new Vector3(0.48f, 0.58f, 0.58f), hide);
                Primitive("MountSignal", root.transform, PrimitiveType.Sphere, new Vector3(0, 0, -2.15f),
                    new Vector3(0.22f, 0.22f, 0.22f), new Color(0.18f, 0.94f, 1f));
                existing = root.transform;
            }
            existing.gameObject.SetActive(!state.claimed);
        }
    }

    void UpdateObjectiveLandmark(MissionRun run)
    {
        if (run != null && (objectiveStageShown != run.objectiveStage || objectiveTypeShown != run.objectiveType))
            BuildObjectiveLandmark(run, Color.Lerp(BattlefieldColor(run.battlefield), RoomColor(run.currentRoomType), 0.35f));
        SyncMountOpportunities(run);
        if (objectiveMarker == null || run == null) return;
        if (DailyDungeonRules.IsGathering(run) && run.dailyResources != null)
            for (int i = 0; i < run.dailyResources.Count; i++)
            {
                Transform deposit = objectiveRoot == null ? null : objectiveRoot.Find("DailyResource_" + i);
                if (deposit != null) deposit.gameObject.SetActive(!run.dailyResources[i].collected);
            }
        if (run.objectiveType == MissionObjectiveType.Escort || run.objectiveType == MissionObjectiveType.Rescue)
        {
            float x, z;
            MissionObjectiveRules.GuidanceTarget(run, out x, out z);
            objectiveMarker.transform.localPosition = new Vector3(x, 0.75f, z);
        }
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * 3f) * 0.06f;
        objectiveMarker.transform.localScale = objectiveMarkerScale * pulse;
    }

    void BuildBattlefieldLandmarks(MissionRun run, Color fieldColor)
    {
        MeshyWeaponsSwampCityPresentation.BuildAmbient(run, world.transform, worldLayer);
        if (run.openWorld)
        {
            if (run.tacticalObstacles != null) foreach (TacticalObstacleState obstacle in run.tacticalObstacles)
            {
                if (obstacle == null) continue;
                BuildAnimeObstacle(obstacle, fieldColor, run.battlefield);
            }
            BuildBiomeAtmosphere(run, fieldColor);
            MeshyBiomePresentation.BuildOutskirts(run, world.transform, worldLayer);
            return;
        }
        if (MeshyBiomePresentation.TryLegacyLandmarks(run, world.transform, worldLayer)) return;
        switch (run.battlefield)
        {
            case BattlefieldType.OpenPlains:
                for (int i = -4; i <= 4; i += 2)
                    Primitive("Grass", world.transform, PrimitiveType.Cube, new Vector3(i * 2.1f, 0.08f, 2.2f + (i % 3)), new Vector3(0.7f, 0.12f, 0.18f), new Color(0.28f, 0.48f, 0.18f));
                break;
            case BattlefieldType.Forest:
                for (int i = -1; i <= 1; i += 2) for (int z = -1; z <= 1; z += 2)
                {
                    Primitive("TreeTrunk", world.transform, PrimitiveType.Cylinder, new Vector3(i * 8.5f, 1.1f, z * 5.5f), new Vector3(0.55f, 1.1f, 0.55f), new Color(0.24f, 0.13f, 0.06f));
                    Primitive("TreeCrown", world.transform, PrimitiveType.Sphere, new Vector3(i * 8.5f, 3.0f, z * 5.5f), new Vector3(2f, 1.7f, 2f), new Color(0.09f, 0.34f, 0.16f));
                }
                break;
            case BattlefieldType.Ruins:
                for (int i = -2; i <= 2; i += 2)
                {
                    Vector3 size = new Vector3(0.7f, i == 0 ? 0.55f : 1.1f, 0.7f);
                    Vector3 center = new Vector3(i * 4f, 0.55f, i % 3);
                    if (!MeshyEquipmentRuinsPresentation.TryPillar(world.transform, worldLayer, center - Vector3.up * size.y * .5f, Quaternion.identity, size))
                        Primitive("BrokenColumn", world.transform, PrimitiveType.Cube, center, size, new Color(0.42f, 0.43f, 0.40f));
                }
                MeshyEquipmentRuinsPresentation.BuildOutskirts(run, world.transform, worldLayer);
                break;
            case BattlefieldType.BurningVillage:
                for (int i = -1; i <= 1; i += 2)
                {
                    Primitive("BurningHouse", world.transform, PrimitiveType.Cube, new Vector3(i * 7.5f, 1f, 3.8f), new Vector3(3.2f, 2f, 2.5f), new Color(0.18f, 0.10f, 0.07f));
                    Primitive("Flame", world.transform, PrimitiveType.Capsule, new Vector3(i * 7.5f, 2.7f, 3.8f), new Vector3(0.5f, 0.9f, 0.5f), new Color(1f, 0.24f, 0.04f));
                    Primitive("Ember", world.transform, PrimitiveType.Sphere, new Vector3(i * 7.5f + 0.5f, 3.8f, 3.8f), new Vector3(0.35f, 0.55f, 0.35f), new Color(1f, 0.72f, 0.06f));
                }
                break;
            case BattlefieldType.Cavern:
                for (int i = -2; i <= 2; i += 2)
                {
                    GameObject crystal = Primitive("Crystal", world.transform, PrimitiveType.Cube, new Vector3(i * 4.2f, 0.75f, 5.4f), new Vector3(0.55f, 1.5f, 0.55f), new Color(0.24f, 0.72f, 0.88f));
                    crystal.transform.localRotation = Quaternion.Euler(0, 45, 12 * i);
                }
                break;
            case BattlefieldType.Swamp:
                for (int i = -2; i <= 2; i += 2)
                    Primitive("SwampPool", world.transform, PrimitiveType.Cylinder, new Vector3(i * 3.5f, -0.02f, i), new Vector3(2.1f, 0.025f, 1.25f), new Color(0.16f, 0.30f, 0.24f));
                break;
            case BattlefieldType.FrozenPass:
                for (int i = -2; i <= 2; i += 2)
                    Primitive("IceSpire", world.transform, PrimitiveType.Cylinder, new Vector3(i * 4f, 0.75f, 5.4f), new Vector3(0.45f, 1.5f, 0.45f), new Color(0.58f, 0.86f, 1f));
                break;
        }
    }

    void BuildAnimeObstacle(TacticalObstacleState obstacle, Color fieldColor, BattlefieldType field)
    {
        if (obstacle.kind == 4)
        {
            Color platformColor = Color.Lerp(fieldColor, new Color(0.36f, 0.34f, 0.42f), 0.68f);
            GameObject platform = ObstaclePrimitive("ClimbablePlatform", PrimitiveType.Cube,
                new Vector3(obstacle.x, obstacle.height * 0.5f, obstacle.z),
                new Vector3(obstacle.width, obstacle.height, obstacle.depth), platformColor);
            platform.transform.localRotation = Quaternion.Euler(0, obstacle.rotation, 0);
            float rampLength = Mathf.Max(3.4f, obstacle.height * 2.4f);
            GameObject ramp = ObstaclePrimitive("ClimbableRamp", PrimitiveType.Cube,
                new Vector3(obstacle.x, obstacle.height * 0.48f, obstacle.z - obstacle.depth * 0.5f - rampLength * 0.38f),
                new Vector3(obstacle.width * 0.72f, 0.18f, rampLength), Color.Lerp(platformColor, Color.white, 0.10f));
            ramp.transform.localRotation = Quaternion.Euler(Mathf.Atan2(obstacle.height, rampLength) * Mathf.Rad2Deg,
                obstacle.rotation, 0);
            for (int i = -1; i <= 1; i++)
                Primitive("HighGroundRune", world.transform, PrimitiveType.Cube,
                    new Vector3(obstacle.x + i * obstacle.width * 0.25f, obstacle.height + 0.08f, obstacle.z),
                    new Vector3(0.10f, 0.04f, obstacle.depth * 0.55f), new Color(0.18f, 0.88f, 1f));
            return;
        }
        GameObject blocker = ObstaclePrimitive("NavObstacle_" + obstacle.kind, PrimitiveType.Cube,
            new Vector3(obstacle.x, obstacle.height * 0.5f, obstacle.z),
            new Vector3(obstacle.width, obstacle.height, obstacle.depth), Color.black);
        blocker.transform.localRotation = Quaternion.Euler(0, obstacle.rotation, 0);
        Renderer blockerRenderer = blocker.GetComponent<Renderer>();
        if (blockerRenderer != null) blockerRenderer.enabled = false;
        if (MeshyBiomePresentation.TryObstacle(field, obstacle, world.transform, worldLayer)) return;

        var random = new DeterministicRandom(unchecked((int)(obstacle.x * 997f) ^ (int)(obstacle.z * 619f) ^ obstacle.kind * 3571));
        if (obstacle.kind == 1)
        {
            Color trunk = new Color(0.20f, 0.11f, 0.075f);
            Color leaves = Color.Lerp(fieldColor, new Color(0.055f, 0.30f, 0.19f), 0.62f);
            Primitive("AncientTreeTrunk", world.transform, PrimitiveType.Cylinder,
                new Vector3(obstacle.x, obstacle.height * 0.48f, obstacle.z),
                new Vector3(obstacle.width * 0.32f, obstacle.height * 0.50f, obstacle.depth * 0.32f), trunk);
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 0.5f + obstacle.rotation * Mathf.Deg2Rad;
                Vector3 crownPosition = new Vector3(obstacle.x + Mathf.Cos(angle) * obstacle.width * 0.32f,
                    obstacle.height + 0.35f + (i & 1) * 0.28f,
                    obstacle.z + Mathf.Sin(angle) * obstacle.depth * 0.30f);
                Primitive("LayeredCanopy", world.transform, PrimitiveType.Sphere, crownPosition,
                    new Vector3(obstacle.width * 0.56f, 0.70f + random.Range(0, 25) / 100f, obstacle.depth * 0.56f),
                    Color.Lerp(leaves, i % 2 == 0 ? Color.black : Color.white, i % 2 == 0 ? 0.08f : 0.06f));
            }
        }
        else if (obstacle.kind == 2)
        {
            Color stone = Color.Lerp(fieldColor, new Color(0.40f, 0.42f, 0.48f), 0.74f);
            for (int side = -1; side <= 1; side += 2)
            {
                float pillarHeight = obstacle.height * (side < 0 ? 0.92f : 0.66f);
                Vector3 size = new Vector3(obstacle.width * 0.30f, pillarHeight, obstacle.depth * 0.60f);
                Quaternion rotation = Quaternion.Euler(side * 3f, obstacle.rotation, side * 4f);
                Vector3 center = new Vector3(obstacle.x + side * obstacle.width * 0.27f, pillarHeight * 0.5f, obstacle.z);
                // Only replace actual Ruins columns; leave lintel and hidden logical blocker intact.
                if (field == BattlefieldType.Ruins && MeshyEquipmentRuinsPresentation.TryPillar(world.transform, worldLayer,
                    center - rotation * Vector3.up * (pillarHeight * .5f), rotation, size)) continue;
                GameObject pillar = Primitive("BrokenRuinPillar", world.transform, PrimitiveType.Cube,
                    new Vector3(obstacle.x + side * obstacle.width * 0.27f, pillarHeight * 0.5f, obstacle.z),
                    size, stone);
                pillar.transform.localRotation = Quaternion.Euler(side * 3f, obstacle.rotation, side * 4f);
            }
            Primitive("RuinLintel", world.transform, PrimitiveType.Cube,
                new Vector3(obstacle.x, obstacle.height * 0.82f, obstacle.z),
                new Vector3(obstacle.width * 0.88f, 0.22f, obstacle.depth * 0.62f), Color.Lerp(stone, Color.white, 0.12f));
        }
        else if (obstacle.kind == 3)
        {
            Color crystal = Color.Lerp(fieldColor, new Color(0.22f, 0.92f, 1f), 0.76f);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                GameObject shard = GlowPrimitive("ManaCrystal", PrimitiveType.Cube,
                    new Vector3(obstacle.x + Mathf.Cos(angle) * obstacle.width * 0.20f,
                        obstacle.height * (0.35f + i * 0.10f), obstacle.z + Mathf.Sin(angle) * obstacle.depth * 0.20f),
                    new Vector3(obstacle.width * 0.22f, obstacle.height * (0.62f + i * 0.10f), obstacle.depth * 0.22f),
                    Color.Lerp(crystal, Color.white, i * 0.08f), 0.85f);
                shard.transform.localRotation = Quaternion.Euler(10f + i * 4f, obstacle.rotation + i * 31f, 45f);
            }
        }
        else
        {
            Color rock = Color.Lerp(fieldColor, new Color(0.28f, 0.29f, 0.34f), 0.72f);
            for (int i = 0; i < 3; i++)
            {
                GameObject piece = Primitive("FacetedRock", world.transform, PrimitiveType.Sphere,
                    new Vector3(obstacle.x + (i - 1) * obstacle.width * 0.18f,
                        obstacle.height * (0.25f + i * 0.10f), obstacle.z + (i % 2 == 0 ? -1 : 1) * obstacle.depth * 0.12f),
                    new Vector3(obstacle.width * (0.52f - i * 0.06f), obstacle.height * (0.55f + i * 0.12f),
                        obstacle.depth * (0.54f - i * 0.05f)), Color.Lerp(rock, Color.white, i * 0.045f));
                piece.transform.localRotation = Quaternion.Euler(i * 7f, obstacle.rotation + i * 37f, i * 9f);
            }
        }
    }

    void BuildBiomeAtmosphere(MissionRun run, Color fieldColor)
    {
        var random = new DeterministicRandom(unchecked(run.seed ^ (int)run.battlefield * 7919 ^ 0x71C55));
        float halfWidth = MissionSimulation.MapHalfWidth(run) - 1.2f;
        float halfDepth = MissionSimulation.MapHalfDepth(run) - 1.2f;
        for (int i = 0; i < 20; i++)
        {
            float x = random.Range((int)(-halfWidth * 10), (int)(halfWidth * 10)) / 10f;
            float z = random.Range((int)(-halfDepth * 10), (int)(halfDepth * 10)) / 10f;
            if (run.battlefield == BattlefieldType.Forest || run.battlefield == BattlefieldType.OpenPlains)
            {
                float grassHeight = random.Range(18, 42) / 100f;
                float yaw = random.Range(0, 180), tilt = random.Range(-18, 19);
                if (MeshyBiomePresentation.TryAmbient(run.battlefield, world.transform, worldLayer, new Vector3(x, 0, z), yaw, grassHeight)) continue;
                GameObject grass = Primitive("AnimeGrassTuft", world.transform, PrimitiveType.Cube,
                    new Vector3(x, 0.12f, z), new Vector3(0.08f, grassHeight, 0.34f),
                    Color.Lerp(fieldColor, new Color(0.24f, 0.62f, 0.28f), 0.48f));
                grass.transform.localRotation = Quaternion.Euler(0, yaw, tilt);
            }
            else if (run.battlefield == BattlefieldType.Cavern || run.battlefield == BattlefieldType.FrozenPass)
            {
                float yaw = random.Range(0, 180);
                if (MeshyBiomePresentation.TryAmbient(run.battlefield, world.transform, worldLayer, new Vector3(x, 0, z), yaw)) continue;
                GameObject shard = GlowPrimitive("AmbientShard", PrimitiveType.Cube, new Vector3(x, 0.20f, z),
                    new Vector3(0.12f, 0.42f, 0.12f), Color.Lerp(fieldColor, Color.cyan, 0.54f), 0.35f);
                shard.transform.localRotation = Quaternion.Euler(10f, yaw, 40f);
            }
            else
                Primitive("AmbientStone", world.transform, PrimitiveType.Sphere, new Vector3(x, 0.08f, z),
                    new Vector3(0.26f, 0.12f, 0.22f), Color.Lerp(fieldColor, Color.gray, 0.35f));
        }
    }

    void BuildWeatherAtmosphere(MissionRun run)
    {
        if (run == null || world == null) return;
        var random = new DeterministicRandom(unchecked(run.seed ^ 0xC11A7E));
        int drops = run.weather == MissionWeather.Storm ? 70 : run.weather == MissionWeather.Rain ? 42 : 0;
        for (int i = 0; i < drops; i++)
        {
            float x = random.Range((int)(-MissionSimulation.MapHalfWidth(run) * 10), (int)(MissionSimulation.MapHalfWidth(run) * 10)) / 10f;
            float z = random.Range((int)(-MissionSimulation.MapHalfDepth(run) * 10), (int)(MissionSimulation.MapHalfDepth(run) * 10)) / 10f;
            GameObject drop = GlowPrimitive("RainStroke", PrimitiveType.Cube, new Vector3(x, random.Range(15, 55) / 10f, z),
                new Vector3(0.025f, random.Range(20, 55) / 100f, 0.025f),
                run.weather == MissionWeather.Storm ? new Color(0.48f, 0.66f, 1f) : new Color(0.42f, 0.82f, 1f), 0.12f);
            drop.transform.localRotation = Quaternion.Euler(0, 0, -12f);
        }
        if (run.weather == MissionWeather.Fog)
            for (int i = 0; i < 12; i++)
                Primitive("FogBank", world.transform, PrimitiveType.Sphere,
                    new Vector3(random.Range(-220, 221) / 10f, 0.35f, random.Range(-150, 151) / 10f),
                    new Vector3(random.Range(18, 42) / 10f, 0.22f, random.Range(12, 30) / 10f), new Color(0.55f, 0.65f, 0.72f));
    }

}
