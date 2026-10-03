using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusWorldView
{
    void BuildIsland()
    {
        GameObject island = new GameObject("FloatingDodecagon3D", typeof(MeshFilter), typeof(MeshRenderer));
        island.layer = worldLayer;
        island.transform.SetParent(world.transform, false);
        island.GetComponent<MeshFilter>().sharedMesh = DodecagonMesh(21.0f, 1.35f);
        islandRenderer = island.GetComponent<MeshRenderer>();
        // The painted asset is applied to the world mesh itself. It is not a
        // hidden UI fallback: camera rotation, perspective and buildings all
        // render above this textured surface.
        nexusGroundTexture = Resources.Load<Texture2D>("Textures/Battlefields/NexusStoneAnimeV2");
        if (nexusGroundTexture == null)
            nexusGroundTexture = Resources.Load<Texture2D>("Textures/Battlefields/NexusStone");
        islandRenderer.sharedMaterial = Material(new Color(0.92f, 0.96f, 1f), nexusGroundTexture, new Vector2(2.15f, 2.15f));

        // A stone plaza organizes the starter city and creates a clear route
        // from the northern Space-Time Gate toward the City Center.
        Primitive("CentralPlazaOuter", world.transform, PrimitiveType.Cylinder, new Vector3(0, 0.095f, 0.7f),
            new Vector3(5.4f, 0.025f, 5.4f), new Color(0.34f, 0.40f, 0.46f));
        Primitive("CentralPlazaInner", world.transform, PrimitiveType.Cylinder, new Vector3(0, 0.125f, 0.7f),
            new Vector3(4.4f, 0.018f, 4.4f), new Color(0.52f, 0.58f, 0.62f));
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 0.25f;
            GameObject plazaRune = Primitive("PlazaRune", world.transform, PrimitiveType.Cube,
                new Vector3(Mathf.Cos(angle) * 3.2f, 0.155f, 0.7f + Mathf.Sin(angle) * 3.2f),
                new Vector3(0.20f, 0.025f, 0.75f), new Color(0.12f, 0.76f, 0.86f));
            plazaRune.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 0);
        }

        for (int i = 0; i < 12; i++)
        {
            Vector3 point = RingPoint(i % 2 == 0 ? 10.2f : 12.5f, i) + Vector3.up * 0.075f;
            GameObject tile = Primitive("GroundStone", world.transform, PrimitiveType.Cylinder, point,
                new Vector3(1.45f + i % 3 * 0.22f, 0.025f, 1.05f + (i + 1) % 3 * 0.16f),
                i % 2 == 0 ? new Color(0.38f, 0.53f, 0.44f) : new Color(0.25f, 0.36f, 0.31f), false);
            tile.transform.localRotation = Quaternion.Euler(0, i * 31f, 0);
            if (i % 2 == 0) groundLightRenderers.Add(tile.GetComponent<Renderer>());
            else groundDarkRenderers.Add(tile.GetComponent<Renderer>());
        }
        for (int i = 0; i < 4; i++)
        {
            GameObject rune = Primitive("GroundRune", world.transform, PrimitiveType.Cylinder,
                new Vector3((i - 1.5f) * 3.2f, 0.085f, i % 2 == 0 ? -4.6f : 4.6f),
                new Vector3(0.58f, 0.018f, 0.58f), new Color(0.18f, 0.66f, 0.62f), false);
            groundLightRenderers.Add(rune.GetComponent<Renderer>());
        }

        gridRoot = new GameObject("ConstructionGrid").transform;
        gridRoot.gameObject.layer = worldLayer;
        gridRoot.SetParent(world.transform, false);
        for (int i = -MaximumGridLine(); i <= MaximumGridLine(); i++)
        {
            float offset = i * 2.05f;
            Primitive("GridX", gridRoot, PrimitiveType.Cube, new Vector3(0, 0.055f, offset), new Vector3(32.8f, 0.025f, 0.032f), new Color(0.24f, 0.92f, 0.82f));
            Primitive("GridZ", gridRoot, PrimitiveType.Cube, new Vector3(offset, 0.055f, 0), new Vector3(0.032f, 0.025f, 32.8f), new Color(0.24f, 0.92f, 0.82f));
        }
        gridRoot.gameObject.SetActive(false);

        for (int i = 0; i < 12; i++)
        {
            Vector3 a = RingPoint(19.65f, i);
            Vector3 b = RingPoint(19.65f, (i + 1) % 12);
            Vector3 middle = (a + b) * 0.5f + Vector3.up * 0.52f;
            Vector3 direction = b - a;
            GameObject wall = Primitive("StoneWall", world.transform, PrimitiveType.Cube, middle,
                new Vector3(direction.magnitude + 0.18f, 1.0f, 0.42f), new Color(0.36f, 0.40f, 0.43f), false);
            wall.transform.localRotation = Quaternion.Euler(0, -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg, 0);
            wallRenderers.Add(wall.GetComponent<Renderer>());
        }

        for (int i = 0; i < 8; i++)
        {
            Vector3 cloud = RingPoint(23.5f + i % 2, i * 3 % 12) + Vector3.down * (2.1f + i % 3 * 0.35f);
            Primitive("Cloud", world.transform, PrimitiveType.Sphere, cloud, new Vector3(2.8f, 0.65f, 1.4f), new Color(0.72f, 0.84f, 0.92f));
        }
        for (int i = 0; i < 6; i++)
        {
            Vector3 crystal = RingPoint(18.4f, i * 2) + Vector3.up * 0.42f;
            GameObject shard = Primitive("BoundaryCrystal", world.transform, PrimitiveType.Cube, crystal,
                new Vector3(0.28f, 0.85f + i % 2 * 0.25f, 0.28f), new Color(0.18f, 0.82f, 0.92f));
            shard.transform.localRotation = Quaternion.Euler(12f, i * 60f + 45f, 12f);
        }
    }

    void RebuildBuildings()
    {
        if (buildingRoot == null) return;
        if (PresentationPerformance.Enabled && !BuildingPresentationChanged()) { RefreshLivingEnvironment(); return; }
        ReleaseBuildingPresentationMaterials();
        int materialStart = materials.Count;
        for (int i = buildingRoot.childCount - 1; i >= 0; i--) Destroy(buildingRoot.GetChild(i).gameObject);
        buildingObjects.Clear();
        StylizedBuildingCount = 0;
        if (currentSave == null || currentSave.nexusBuildings == null) return;
        BuildSettlementSections();
        NexusBuildingState core = NexusBaseRules.FindFirst(currentSave, NexusBuildingType.NexusCore);
        if (core != null)
        {
            Vector3 corePosition = new Vector3(core.gridX * 2.05f, 0.08f, core.gridZ * 2.05f);
            foreach (NexusBuildingState building in currentSave.nexusBuildings)
            {
                if (building == null || building == core) continue;
                Vector3 destination = new Vector3(building.gridX * 2.05f, 0.08f, building.gridZ * 2.05f);
                Vector3 direction = destination - corePosition;
                GameObject path = Primitive("NexusPath", buildingRoot, PrimitiveType.Cube,
                    (corePosition + destination) * 0.5f + Vector3.up * 0.005f,
                    new Vector3(direction.magnitude, 0.025f, 0.58f), new Color(0.22f, 0.31f, 0.38f), false);
                path.transform.localRotation = Quaternion.Euler(0, -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg, 0);
                Renderer pathRenderer = path.GetComponent<Renderer>();
                if (pathRenderer != null && pathRenderer.sharedMaterial.HasProperty("_OutlineWidth"))
                    pathRenderer.sharedMaterial.SetFloat("_OutlineWidth", 0f);
            }
        }
        // Annexes receive a brighter short connector to their parent building,
        // making the gameplay requirement visible outside edit mode.
        foreach (NexusBuildingState annex in currentSave.nexusBuildings)
        {
            if (annex == null || !NexusBaseRules.IsAnnex(annex.type)) continue;
            NexusBuildingState parent = currentSave.nexusBuildings.Find(candidate => candidate != null && candidate != annex &&
                IsVisualAnnexLink(annex.type, candidate.type) && VisualFootprintsTouch(annex, candidate));
            if (parent == null) continue;
            Vector3 from = new Vector3(parent.gridX * 2.05f, 0.105f, parent.gridZ * 2.05f);
            Vector3 to = new Vector3(annex.gridX * 2.05f, 0.105f, annex.gridZ * 2.05f);
            Vector3 direction = to - from;
            GameObject link = GlowPrimitive("AnnexLink", buildingRoot, PrimitiveType.Cube, (from + to) * 0.5f,
                new Vector3(direction.magnitude, 0.045f, 0.23f),
                annex.type == NexusBuildingType.Refectory ? new Color(1f, 0.62f, 0.22f) : new Color(0.24f, 0.84f, 1f), 0.55f);
            link.transform.localRotation = Quaternion.Euler(0, -Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg, 0);
        }
        foreach (NexusBuildingState building in currentSave.nexusBuildings)
        {
            if (building == null) continue;
            GameObject root = new GameObject(building.instanceId + "_" + building.type);
            root.layer = worldLayer;
            root.transform.SetParent(buildingRoot, false);
            root.transform.localPosition = new Vector3(building.gridX * 2.05f, 0.08f, building.gridZ * 2.05f);
            root.transform.localRotation = Quaternion.Euler(0, building.rotationQuarterTurns * 90f, 0);
            BuildBuilding(root.transform, building);
            if (root.transform.Find("AnimePlinthOuter") != null) StylizedBuildingCount++;
            buildingObjects[building.instanceId] = root;

            if (building.instanceId == selectedBuildingId)
                Primitive("SelectedBuilding", root.transform, PrimitiveType.Cylinder, new Vector3(0, 0.025f, 0),
                    new Vector3(1.35f, 0.025f, 1.35f), new Color(1f, 0.72f, 0.08f));
        }
        RememberBuildingPresentationMaterials(materialStart);
        RefreshLivingEnvironment();
    }

    static bool IsVisualAnnexLink(NexusBuildingType annex, NexusBuildingType candidate)
    {
        if (NexusBaseRules.IsHousingAnnex(annex))
            return candidate == NexusBuildingType.Inn || candidate == NexusBuildingType.Residence || NexusBaseRules.IsHousingAnnex(candidate);
        if (annex == NexusBuildingType.AdvancementHall)
            return candidate == NexusBuildingType.Temple || candidate == NexusBuildingType.AdvancementHall;
        if (annex == NexusBuildingType.AlchemyLaboratory || annex == NexusBuildingType.Library)
            return candidate == NexusBuildingType.MagicResearchLaboratory || candidate == NexusBuildingType.AlchemyLaboratory ||
                candidate == NexusBuildingType.Library || candidate == NexusBuildingType.MagicHall;
        return candidate == NexusBuildingType.Forge || candidate == NexusBuildingType.EquipmentWorkshop ||
            candidate == NexusBuildingType.Smithy || candidate == NexusBuildingType.Carpentry ||
            candidate == NexusBuildingType.ReinforcementFacility;
    }

    static bool VisualFootprintsTouch(NexusBuildingState first, NexusBuildingState second)
    {
        NexusBuildingDefinition a = NexusBuildingCatalog.Get(first), b = NexusBuildingCatalog.Get(second);
        if (a == null || b == null) return false;
        int ar = ((first.rotationQuarterTurns % 4) + 4) % 4, br = ((second.rotationQuarterTurns % 4) + 4) % 4;
        int aw = ar % 2 == 0 ? a.footprintWidth : a.footprintDepth;
        int ad = ar % 2 == 0 ? a.footprintDepth : a.footprintWidth;
        int bw = br % 2 == 0 ? b.footprintWidth : b.footprintDepth;
        int bd = br % 2 == 0 ? b.footprintDepth : b.footprintWidth;
        int aminX = first.gridX - (aw - 1) / 2, amaxX = aminX + aw - 1;
        int aminZ = first.gridZ - (ad - 1) / 2, amaxZ = aminZ + ad - 1;
        int bminX = second.gridX - (bw - 1) / 2, bmaxX = bminX + bw - 1;
        int bminZ = second.gridZ - (bd - 1) / 2, bmaxZ = bminZ + bd - 1;
        bool horizontal = (amaxX + 1 == bminX || bmaxX + 1 == aminX) && aminZ <= bmaxZ && bminZ <= amaxZ;
        bool vertical = (amaxZ + 1 == bminZ || bmaxZ + 1 == aminZ) && aminX <= bmaxX && bminX <= amaxX;
        return horizontal || vertical;
    }

    void BuildBuilding(Transform parent, NexusBuildingState building)
    {
        if (SettlementRules.Enabled(currentSave) && (building.type == NexusBuildingType.NexusCore ||
            building.type == NexusBuildingType.BathHouse || building.type == NexusBuildingType.Lounge))
        { BuildSettlementArchitecture(parent, building); return; }
        if(building.type==NexusBuildingType.MemoryHall){BuildMemorialArchitecture(parent,building);return;}
        Color color = BuildingColor(building.type);
        int visualLevel = building.type == NexusBuildingType.TowerGate && SettlementRules.Enabled(currentSave) ? NexusBaseRules.CoreLevel(currentSave) : building.level;
        float levelScale = 1f + (visualLevel - 1) * 0.08f;
        NexusBuildingDefinition buildingDefinition = NexusBuildingCatalog.Get(building);
        int footprintWidth = buildingDefinition == null ? 1 : buildingDefinition.footprintWidth;
        int footprintDepth = buildingDefinition == null ? 1 : buildingDefinition.footprintDepth;
        Primitive("AnimeFoundation", parent, footprintWidth > 1 || footprintDepth > 1 ? PrimitiveType.Cube : PrimitiveType.Cylinder,
            new Vector3(0, 0.055f, 0), new Vector3(1.48f * footprintWidth, 0.055f, 1.48f * footprintDepth),
            new Color(0.12f, 0.18f, 0.25f));
        if (building.type == NexusBuildingType.NexusCore)
        {
            Primitive("CoreFoundation", parent, PrimitiveType.Cylinder, new Vector3(0, 0.28f, 0),
                new Vector3(1.55f, 0.28f, 1.55f), new Color(0.10f, 0.18f, 0.24f));
            Primitive("CoreRing", parent, PrimitiveType.Cylinder, new Vector3(0, 0.72f, 0),
                new Vector3(1.12f, 0.20f, 1.12f), color);
            GameObject crystal = Primitive("CoreCrystal", parent, PrimitiveType.Cube, new Vector3(0, 1.72f * levelScale, 0),
                new Vector3(0.72f, 1.18f * levelScale, 0.72f), Color.Lerp(color, Color.white, 0.42f));
            crystal.transform.localRotation = Quaternion.Euler(0, 45, 45);
            crystal.AddComponent<AnimeWorldMotion>().Configure(0.10f, 0.035f, 18f, building.level * 0.37f);
            for (int i = 0; i < building.level; i++)
            {
                float angle = i * Mathf.PI * 2f / building.level;
                Primitive("CoreOrb", parent, PrimitiveType.Sphere,
                    new Vector3(Mathf.Cos(angle) * 1.35f, 1.2f + i * 0.08f, Mathf.Sin(angle) * 1.35f),
                    Vector3.one * 0.22f, new Color(0.38f, 0.94f, 1f));
            }
        }
        else if (building.type == NexusBuildingType.Altar)
        {
            Primitive("PortalDais", parent, PrimitiveType.Cylinder, new Vector3(0, 0.18f, 0),
                new Vector3(1.32f, 0.18f, 1.32f), new Color(0.12f, 0.22f, 0.30f));
            for (int side = -1; side <= 1; side += 2)
                Primitive("PortalPillar", parent, PrimitiveType.Cylinder, new Vector3(side * 0.82f, 1.2f * levelScale, 0),
                    new Vector3(0.22f, 1.2f * levelScale, 0.22f), color);
            Primitive("PortalLintel", parent, PrimitiveType.Cube, new Vector3(0, 2.38f * levelScale, 0),
                new Vector3(1.85f, 0.22f, 0.28f), Color.Lerp(color, Color.white, 0.25f));
            Primitive("PortalLight", parent, PrimitiveType.Cube, new Vector3(0, 1.25f * levelScale, 0.06f),
                new Vector3(1.05f, 1.65f * levelScale, 0.08f), new Color(0.20f, 0.86f, 1f));
        }
        else if (building.type == NexusBuildingType.Temple)
        {
            Primitive("SynthesisDais", parent, PrimitiveType.Cylinder, new Vector3(0, 0.2f, 0),
                new Vector3(1.35f, 0.2f, 1.35f), new Color(0.19f, 0.10f, 0.26f));
            Primitive("SynthesisBowl", parent, PrimitiveType.Sphere, new Vector3(0, 0.78f, 0),
                new Vector3(0.88f, 0.34f, 0.88f), color);
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 2f / 3f;
                GameObject rune = Primitive("SynthesisRune", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 0.9f, 1.15f + i * 0.12f, Mathf.Sin(angle) * 0.9f),
                    new Vector3(0.20f, 0.55f * levelScale, 0.20f), Color.Lerp(color, Color.white, 0.36f));
                rune.transform.localRotation = Quaternion.Euler(18, i * 120f, 45);
            }
        }
        else if (building.type == NexusBuildingType.AdvancementHall)
        {
            Primitive("AdvancementSanctum", parent, PrimitiveType.Cube, new Vector3(0, 0.82f * levelScale, 0),
                new Vector3(2.62f, 1.48f * levelScale, 1.30f), color);
            MeshPrimitive("AdvancementRoof", parent, GetHipRoofMesh(), new Vector3(0, 1.62f * levelScale, 0),
                new Vector3(1.64f, 0.58f, 1.02f), Color.Lerp(color, Color.white, 0.22f));
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 2f / 3f;
                Color element = i == 0 ? new Color(0.40f, 0.90f, 1f) : i == 1 ?
                    new Color(1f, 0.28f, 0.10f) : new Color(0.20f, 0.60f, 1f);
                GlowPrimitive("ElementStone", parent, PrimitiveType.Sphere,
                    new Vector3(Mathf.Cos(angle) * 0.62f, 1.07f + i * 0.08f, -0.72f + Mathf.Sin(angle) * 0.14f),
                    Vector3.one * 0.18f, element, 0.76f);
            }
            GlowPrimitive("AdvancementStar", parent, PrimitiveType.Cube, new Vector3(0, 1.42f, -0.73f),
                new Vector3(0.34f, 0.34f, 0.055f), new Color(1f, 0.82f, 0.30f), 0.82f)
                .transform.localRotation = Quaternion.Euler(0, 0, 45f);
        }
        else if (building.type == NexusBuildingType.TowerGate)
        {
            Primitive("TowerBridge", parent, PrimitiveType.Cube, new Vector3(0, 0.10f, -0.35f),
                new Vector3(2.7f, 0.16f, 1.6f), new Color(0.20f, 0.22f, 0.27f));
            for (int side = -1; side <= 1; side += 2)
                Primitive("GatePillar", parent, PrimitiveType.Cube, new Vector3(side * 1.0f, 1.25f * levelScale, 0),
                    new Vector3(0.48f, 1.25f * levelScale, 0.55f), color);
            Primitive("GateArch", parent, PrimitiveType.Cube, new Vector3(0, 2.45f * levelScale, 0),
                new Vector3(2.5f, 0.42f, 0.58f), Color.Lerp(color, Color.white, 0.22f));
            Primitive("GateVoid", parent, PrimitiveType.Cube, new Vector3(0, 1.25f * levelScale, 0.08f),
                new Vector3(1.35f, 1.65f * levelScale, 0.10f), new Color(0.16f, 0.04f, 0.28f));
        }
        else if (building.type == NexusBuildingType.Forge)
        {
            Primitive("Workshop", parent, PrimitiveType.Cube, new Vector3(0, 0.78f * levelScale, 0),
                new Vector3(1.65f, 1.55f * levelScale, 1.35f), color);
            Primitive("Chimney", parent, PrimitiveType.Cylinder, new Vector3(0.55f, 1.85f * levelScale, 0.2f),
                new Vector3(0.22f, 0.82f * levelScale, 0.22f), new Color(0.18f, 0.16f, 0.17f));
            Primitive("ForgeGlow", parent, PrimitiveType.Cube, new Vector3(-0.38f, 0.58f, -0.72f),
                new Vector3(0.58f, 0.62f, 0.08f), new Color(1f, 0.30f, 0.05f));
            Primitive("Anvil", parent, PrimitiveType.Cube, new Vector3(0.92f, 0.42f, -0.52f),
                new Vector3(0.62f, 0.28f, 0.30f), new Color(0.26f, 0.30f, 0.33f));
        }
        else if (building.type == NexusBuildingType.Smithy)
        {
            Primitive("SmithyHall", parent, PrimitiveType.Cube, new Vector3(0, 0.74f * levelScale, 0),
                new Vector3(1.50f, 1.42f * levelScale, 1.30f), color);
            Primitive("SmithyFurnace", parent, PrimitiveType.Cube, new Vector3(-0.52f, 0.48f, -0.70f),
                new Vector3(0.52f, 0.70f, 0.12f), new Color(0.95f, 0.22f, 0.035f));
            Primitive("SmithyChimney", parent, PrimitiveType.Cylinder, new Vector3(0.50f, 1.68f * levelScale, 0.22f),
                new Vector3(0.19f, 0.82f * levelScale, 0.19f), new Color(0.19f, 0.18f, 0.20f));
        }
        else if (building.type == NexusBuildingType.Carpentry)
        {
            Primitive("CarpentryHall", parent, PrimitiveType.Cube, new Vector3(0, 0.67f * levelScale, 0),
                new Vector3(1.62f, 1.28f * levelScale, 1.35f), color);
            Primitive("TimberRack", parent, PrimitiveType.Cube, new Vector3(0.70f, 0.48f, -0.68f),
                new Vector3(0.38f, 0.78f, 0.16f), new Color(0.32f, 0.17f, 0.07f));
            for (int i = 0; i < 3; i++)
                Primitive("Timber_" + i, parent, PrimitiveType.Cylinder, new Vector3(0.68f, 0.30f + i * 0.21f, -0.78f),
                    new Vector3(0.09f, 0.55f, 0.09f), new Color(0.58f, 0.34f, 0.13f)).transform.localRotation = Quaternion.Euler(0, 0, 90);
        }
        else if (building.type == NexusBuildingType.ReinforcementFacility)
        {
            Primitive("ReinforcementHall", parent, PrimitiveType.Cylinder, new Vector3(0, 0.72f * levelScale, 0),
                new Vector3(1.30f, 1.35f * levelScale, 1.30f), color);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                GlowPrimitive("ReinforcementPylon", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 0.92f, 0.78f, Mathf.Sin(angle) * 0.92f),
                    new Vector3(0.16f, 1.05f, 0.16f), new Color(0.30f, 0.88f, 1f), 0.55f);
            }
        }
        else if (building.type == NexusBuildingType.EquipmentWorkshop)
        {
            Primitive("WorkshopComplex", parent, PrimitiveType.Cube, new Vector3(0, 1.0f * levelScale, 0),
                new Vector3(4.75f, 1.85f * levelScale, 4.75f), color);
            Primitive("WorkshopUpperFloor", parent, PrimitiveType.Cube, new Vector3(0, 2.15f * levelScale, 0),
                new Vector3(3.15f, 0.72f * levelScale, 3.15f), Color.Lerp(color, Color.white, 0.14f));
            for (int side = -1; side <= 1; side += 2)
            {
                Primitive("WorkshopChimney", parent, PrimitiveType.Cylinder, new Vector3(side * 1.65f, 2.65f * levelScale, 1.35f),
                    new Vector3(0.28f, 1.18f * levelScale, 0.28f), new Color(0.16f, 0.17f, 0.20f));
                GlowPrimitive("WorkshopCore", parent, PrimitiveType.Cube, new Vector3(side * 1.30f, 0.85f, -2.42f),
                    new Vector3(0.78f, 0.92f, 0.07f), new Color(0.25f, 0.86f, 1f), 0.72f);
            }
        }
        else if (building.type == NexusBuildingType.MagicResearchLaboratory)
        {
            Primitive("ArcaneLaboratory", parent, PrimitiveType.Cylinder, new Vector3(0, 0.82f * levelScale, 0),
                new Vector3(2.55f, 1.55f * levelScale, 2.55f), color);
            Primitive("ObservatoryDome", parent, PrimitiveType.Sphere, new Vector3(0, 1.73f * levelScale, 0),
                new Vector3(2.28f, 0.72f * levelScale, 2.28f), Color.Lerp(color, Color.white, 0.25f));
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                GameObject crystal = GlowPrimitive("ResearchCrystal", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.18f, 1.05f, Mathf.Sin(angle) * 1.18f),
                    new Vector3(0.22f, 0.82f, 0.22f), new Color(0.45f, 0.82f, 1f), 0.72f);
                crystal.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 45f);
            }
        }
        else if (building.type == NexusBuildingType.AlchemyLaboratory)
        {
            Primitive("AlchemyHouse", parent, PrimitiveType.Cube, new Vector3(0, 0.72f * levelScale, 0),
                new Vector3(2.45f, 1.35f * levelScale, 1.28f), color);
            Primitive("AlchemyRoof", parent, PrimitiveType.Cylinder, new Vector3(0, 1.52f * levelScale, 0),
                new Vector3(1.38f, 0.24f, 1.05f), Color.Lerp(color, Color.white, 0.22f));
            Primitive("Alembic", parent, PrimitiveType.Sphere, new Vector3(0.72f, 0.72f, -0.64f),
                new Vector3(0.52f, 0.62f, 0.52f), new Color(0.28f, 0.86f, 0.55f));
            GlowPrimitive("PotionVial", parent, PrimitiveType.Cylinder, new Vector3(-0.75f, 0.48f, -0.70f),
                new Vector3(0.20f, 0.42f, 0.20f), new Color(0.92f, 0.25f, 0.82f), 0.64f);
        }
        else if (building.type == NexusBuildingType.Library)
        {
            Primitive("LibraryHall", parent, PrimitiveType.Cube, new Vector3(0, 0.82f * levelScale, 0),
                new Vector3(2.48f, 1.55f * levelScale, 1.30f), color);
            MeshPrimitive("LibraryRoof", parent, GetHipRoofMesh(), new Vector3(0, 1.62f * levelScale, 0),
                new Vector3(1.55f, 0.56f, 1.02f), Color.Lerp(color, Color.white, 0.28f));
            for (int side = -1; side <= 1; side += 2)
            {
                Primitive("BookStack", parent, PrimitiveType.Cube, new Vector3(side * 0.72f, 0.72f, -0.70f),
                    new Vector3(0.52f, 0.86f, 0.12f), side < 0 ? new Color(0.74f, 0.28f, 0.22f) : new Color(0.24f, 0.52f, 0.82f));
                GlowPrimitive("LibraryRune", parent, PrimitiveType.Cube, new Vector3(side * 0.72f, 1.18f, -0.77f),
                    new Vector3(0.24f, 0.24f, 0.05f), new Color(0.70f, 0.48f, 1f), 0.55f);
            }
        }
        else if (building.type == NexusBuildingType.MagicHall)
        {
            Primitive("MagicHallLower", parent, PrimitiveType.Cube, new Vector3(0, 1.02f * levelScale, 0),
                new Vector3(4.75f, 1.92f * levelScale, 4.75f), color);
            Primitive("MagicHallUpper", parent, PrimitiveType.Cylinder, new Vector3(0, 2.22f * levelScale, 0),
                new Vector3(3.18f, 0.82f * levelScale, 3.18f), Color.Lerp(color, Color.white, 0.18f));
            Primitive("MagicHallDome", parent, PrimitiveType.Sphere, new Vector3(0, 3.00f * levelScale, 0),
                new Vector3(2.75f, 0.86f * levelScale, 2.75f), Color.Lerp(color, new Color(0.42f, 0.22f, 0.72f), 0.36f));
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                GlowPrimitive("HallPylon", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.72f, 1.52f, Mathf.Sin(angle) * 1.72f),
                    new Vector3(0.20f, 1.65f, 0.20f), new Color(0.54f, 0.35f + i * 0.04f, 1f), 0.75f);
            }
        }
        else if (building.type == NexusBuildingType.TacticsRoom)
        {
            Primitive("TacticsHall", parent, PrimitiveType.Cube, new Vector3(0, 0.78f * levelScale, 0),
                new Vector3(2.58f, 1.48f * levelScale, 2.45f), color);
            MeshPrimitive("TacticsRoof", parent, GetHipRoofMesh(), new Vector3(0, 1.55f * levelScale, 0),
                new Vector3(1.72f, 0.62f, 1.64f), Color.Lerp(color, Color.white, 0.22f));
            Primitive("WarTable", parent, PrimitiveType.Cylinder, new Vector3(0, 0.48f, -1.28f),
                new Vector3(0.78f, 0.16f, 0.78f), new Color(0.32f, 0.20f, 0.12f));
            for (int side = -1; side <= 1; side += 2)
                Primitive("Banner", parent, PrimitiveType.Cube, new Vector3(side * 0.82f, 1.30f, -1.27f),
                    new Vector3(0.34f, 0.76f, 0.08f), side < 0 ? new Color(0.18f, 0.42f, 0.74f) : new Color(0.72f, 0.22f, 0.24f));
        }
        else if (building.type == NexusBuildingType.TrainingGround)
        {
            Primitive("TrainingSand", parent, PrimitiveType.Cylinder, new Vector3(0, 0.06f, 0),
                new Vector3(1.35f, 0.06f, 1.35f), new Color(0.58f, 0.40f, 0.20f));
            for (int side = -1; side <= 1; side += 2)
                Primitive("TrainingDummy", parent, PrimitiveType.Capsule, new Vector3(side * 0.68f, 0.55f, 0),
                    new Vector3(0.18f, 0.48f, 0.18f), color);
        }
        else if (building.type == NexusBuildingType.Garden)
        {
            Primitive("GardenBed", parent, PrimitiveType.Cylinder, new Vector3(0, 0.05f, 0),
                new Vector3(1.25f, 0.05f, 1.25f), new Color(0.12f, 0.39f, 0.18f));
            for (int i = -1; i <= 1; i++)
            {
                Primitive("Shrub", parent, PrimitiveType.Sphere, new Vector3(i * 0.62f, 0.38f, (i & 1) * 0.42f),
                    new Vector3(0.48f, 0.42f, 0.48f), Color.Lerp(color, Color.white, 0.10f));
            }
        }
        else if (building.type == NexusBuildingType.Watchtower)
        {
            Primitive("Tower", parent, PrimitiveType.Cylinder, new Vector3(0, 1.3f * levelScale, 0),
                new Vector3(0.75f, 1.3f * levelScale, 0.75f), color);
            Primitive("TowerTop", parent, PrimitiveType.Cube, new Vector3(0, 2.65f * levelScale, 0),
                new Vector3(1.45f, 0.42f, 1.45f), Color.Lerp(color, Color.white, 0.28f));
        }
        else
        {
            bool monumental = building.type == NexusBuildingType.Altar || building.type == NexusBuildingType.Temple;
            float height = (monumental ? 2.2f : 1.45f) * levelScale;
            Vector3 size = monumental ? new Vector3(1.7f, height, 1.7f) : new Vector3(1.55f, height, 1.35f);
            Primitive("Main", parent, monumental ? PrimitiveType.Cylinder : PrimitiveType.Cube,
                new Vector3(0, height * 0.5f, 0), size, color);
            MeshPrimitive("AnimeHipRoof", parent, GetHipRoofMesh(), new Vector3(0, height, 0),
                new Vector3(size.x * 0.72f, 0.72f, size.z * 0.74f), Color.Lerp(color, Color.white, 0.30f));
            Primitive("Door", parent, PrimitiveType.Cube, new Vector3(0, 0.48f, -size.z * 0.53f),
                new Vector3(0.43f, 0.9f, 0.08f), new Color(0.10f, 0.07f, 0.05f));
            if (building.type == NexusBuildingType.Storage)
            {
                for (int side = -1; side <= 1; side += 2)
                    Primitive("StorageCrate", parent, PrimitiveType.Cube, new Vector3(side * 0.82f, 0.34f, -0.38f),
                        new Vector3(0.46f, 0.46f, 0.46f), new Color(0.30f, 0.19f, 0.10f));
                // Every upgrade adds a visible reinforced chest, in addition
                // to increasing the structure height and storage capacity.
                for (int tier = 1; tier < building.level; tier++)
                {
                    float side = tier % 2 == 0 ? -1f : 1f;
                    Primitive("StorageUpgradeChest_" + tier, parent, PrimitiveType.Cube,
                        new Vector3(side * (0.48f + tier * 0.13f), 0.42f + tier * 0.13f, 0.48f),
                        new Vector3(0.62f, 0.40f, 0.48f), Color.Lerp(color, new Color(0.72f, 0.54f, 0.18f), 0.35f));
                }
            }
            else if (building.type == NexusBuildingType.Inn || building.type == NexusBuildingType.Residence)
            {
                Primitive("Awning", parent, PrimitiveType.Cube, new Vector3(0, 1.16f, -0.78f),
                    new Vector3(1.12f, 0.12f, 0.55f), Color.Lerp(color, Color.white, 0.42f));
            }
            else if (building.type == NexusBuildingType.Refectory)
            {
                Primitive("Table", parent, PrimitiveType.Cube, new Vector3(0.92f, 0.38f, -0.45f),
                    new Vector3(0.82f, 0.16f, 0.48f), new Color(0.38f, 0.20f, 0.09f));
            }
        }
        if (building.type == NexusBuildingType.Forge || building.type == NexusBuildingType.Smithy ||
            building.type == NexusBuildingType.Carpentry || building.type == NexusBuildingType.ReinforcementFacility ||
            building.type == NexusBuildingType.EquipmentWorkshop || building.type == NexusBuildingType.MagicResearchLaboratory ||
            building.type == NexusBuildingType.AlchemyLaboratory || building.type == NexusBuildingType.Library ||
            building.type == NexusBuildingType.MagicHall || building.type == NexusBuildingType.TacticsRoom ||
            building.type == NexusBuildingType.CombatShop || building.type == NexusBuildingType.AdvancementHall)
        {
            bool largeDoor = building.type == NexusBuildingType.EquipmentWorkshop || building.type == NexusBuildingType.MagicHall;
            float doorZ = largeDoor ? -2.43f : building.type == NexusBuildingType.MagicResearchLaboratory ||
                building.type == NexusBuildingType.TacticsRoom || building.type == NexusBuildingType.CombatShop ? -1.28f : -0.72f;
            Primitive("FunctionalDoor", parent, PrimitiveType.Cube, new Vector3(0, 0.50f, doorZ),
                new Vector3(0.50f, 0.96f, 0.09f), new Color(0.055f, 0.045f, 0.052f));
            GlowPrimitive("DoorThreshold", parent, PrimitiveType.Cube, new Vector3(0, 0.08f, doorZ - 0.14f),
                new Vector3(0.68f, 0.035f, 0.28f), Color.Lerp(color, Color.white, 0.28f), 0.22f);
        }
        BuildModernAnimeArchitecture(parent, building, color, levelScale, footprintWidth, footprintDepth);
        BuildBuildingAccents(parent, building, color, levelScale);
    }

    /// <summary>
    /// A common modern-anime architecture pass layered over the functional
    /// silhouettes. It gives every installation a readable podium, entrance,
    /// trim and emblem while preserving the unique equipment already built by
    /// each branch above.
    /// </summary>
    void BuildModernAnimeArchitecture(Transform parent, NexusBuildingState building, Color color, float levelScale,
        int footprintWidth, int footprintDepth)
    {
        Color ink = new Color(0.045f, 0.065f, 0.105f);
        Color stone = Color.Lerp(color, new Color(0.26f, 0.34f, 0.46f), 0.58f);
        Color highlight = Color.Lerp(color, Color.white, 0.42f);
        Color glow = Color.Lerp(color, new Color(0.34f, 0.90f, 1f), 0.58f);
        Color roof = Color.Lerp(new Color(0.07f, 0.11f, 0.21f), color, 0.24f);
        float spanX = Mathf.Max(1.72f, footprintWidth * 1.48f);
        float spanZ = Mathf.Max(1.55f, footprintDepth * 1.48f);

        Primitive("AnimePlinthOuter", parent, footprintWidth > 1 || footprintDepth > 1 ? PrimitiveType.Cube : PrimitiveType.Cylinder,
            new Vector3(0, 0.075f, 0), new Vector3(spanX + 0.30f, 0.11f, spanZ + 0.30f), ink);
        Primitive("AnimePlinthInset", parent, footprintWidth > 1 || footprintDepth > 1 ? PrimitiveType.Cube : PrimitiveType.Cylinder,
            new Vector3(0, 0.145f, 0), new Vector3(spanX, 0.055f, spanZ), stone);

        if (building.type == NexusBuildingType.NexusCore)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 0.25f;
                GameObject fin = Primitive("CoreCrownFin", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.48f, 0.47f, Mathf.Sin(angle) * 1.48f),
                    new Vector3(0.13f, 0.58f + building.level * 0.025f, 0.30f), i % 2 == 0 ? highlight : stone);
                fin.transform.localRotation = Quaternion.Euler(12f, -angle * Mathf.Rad2Deg, 0);
            }
            GlowPrimitive("CoreHalo", parent, PrimitiveType.Cylinder, new Vector3(0, 2.62f * levelScale, 0),
                new Vector3(0.84f, 0.035f, 0.84f), glow, 0.72f);
            return;
        }

        if (building.type == NexusBuildingType.Altar)
        {
            // Segmented crescent makes the summoning room read as a portal,
            // even when viewed from the rear or a low camera angle.
            for (int i = 0; i <= 10; i++)
            {
                float angle = i * Mathf.PI / 10f;
                GameObject segment = GlowPrimitive("PortalCrescent", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.13f, 1.16f + Mathf.Sin(angle) * 1.14f, -0.03f),
                    new Vector3(0.30f, 0.18f, 0.35f), i % 2 == 0 ? glow : highlight, 0.48f);
                segment.transform.localRotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg - 90f);
            }
            BuildAnimeSteps(parent, 0.88f, -0.83f, stone, highlight);
            return;
        }

        if (building.type == NexusBuildingType.Temple)
        {
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 2f / 3f;
                GameObject spire = GlowPrimitive("SynthesisSpire", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.22f, 0.96f, Mathf.Sin(angle) * 1.22f),
                    new Vector3(0.25f, 1.48f, 0.25f), i == 0 ? highlight : glow, 0.52f);
                spire.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 45f);
            }
            GlowPrimitive("SynthesisHalo", parent, PrimitiveType.Cylinder, new Vector3(0, 1.48f, 0),
                new Vector3(1.12f, 0.025f, 1.12f), glow, 0.56f);
            return;
        }

        if (building.type == NexusBuildingType.TowerGate)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                MeshPrimitive("GatePagodaCap", parent, GetHipRoofMesh(), new Vector3(side * 1.0f, 2.43f, 0),
                    new Vector3(0.48f, 0.42f, 0.52f), roof);
                GlowPrimitive("GateEdgeLight", parent, PrimitiveType.Cube, new Vector3(side * 0.70f, 1.28f, -0.31f),
                    new Vector3(0.055f, 1.62f, 0.055f), glow, 0.68f);
            }
            BuildAnimeSteps(parent, 1.35f, -1.18f, stone, highlight);
            return;
        }

        if (building.type == NexusBuildingType.TrainingGround)
        {
            // Open dojo: training remains visible but no longer looks like two
            // capsules standing on bare sand.
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                    Primitive("DojoColumn", parent, PrimitiveType.Cylinder, new Vector3(x * 1.10f, 0.92f, z * 0.62f),
                        new Vector3(0.12f, 0.86f, 0.12f), x == z ? highlight : stone);
            MeshPrimitive("DojoCanopy", parent, GetHipRoofMesh(), new Vector3(0, 1.78f, 0),
                new Vector3(1.43f, 0.50f, 0.94f), roof);
            Primitive("DojoEaveFront", parent, PrimitiveType.Cube, new Vector3(0, 1.79f, -0.68f),
                new Vector3(2.62f, 0.10f, 0.12f), highlight);
            Primitive("DojoEaveBack", parent, PrimitiveType.Cube, new Vector3(0, 1.79f, 0.68f),
                new Vector3(2.62f, 0.10f, 0.12f), highlight);
            Primitive("DojoRidge", parent, PrimitiveType.Cylinder, new Vector3(0, 2.28f, 0),
                new Vector3(0.07f, 1.17f, 0.07f), glow).transform.localRotation = Quaternion.Euler(0, 0, 90f);
            BuildAnimeSteps(parent, 0.92f, -0.88f, stone, highlight);
            return;
        }

        if (building.type == NexusBuildingType.Garden)
        {
            Primitive("GardenMoonBridge", parent, PrimitiveType.Cube, new Vector3(0, 0.28f, -0.78f),
                new Vector3(1.44f, 0.16f, 0.48f), Color.Lerp(stone, highlight, 0.30f));
            for (int side = -1; side <= 1; side += 2)
                GlowPrimitive("GardenLantern", parent, PrimitiveType.Cube, new Vector3(side * 0.88f, 0.62f, -0.75f),
                    new Vector3(0.18f, 0.36f, 0.18f), new Color(0.74f, 0.92f, 1f), 0.42f);
            return;
        }

        if (building.type == NexusBuildingType.Watchtower)
        {
            MeshPrimitive("WatchtowerCrown", parent, GetHipRoofMesh(), new Vector3(0, 3.04f * levelScale, 0),
                new Vector3(0.92f, 0.65f, 0.92f), roof);
            for (int side = -1; side <= 1; side += 2)
                Primitive("WatchtowerBrace", parent, PrimitiveType.Cube, new Vector3(side * 0.54f, 1.45f, -0.30f),
                    new Vector3(0.13f, 2.18f, 0.13f), highlight).transform.localRotation = Quaternion.Euler(0, 0, side * 7f);
            return;
        }

        bool large = building.type == NexusBuildingType.EquipmentWorkshop || building.type == NexusBuildingType.MagicHall;
        bool roundArcane = building.type == NexusBuildingType.MagicResearchLaboratory ||
            building.type == NexusBuildingType.ReinforcementFacility;
        float shellWidth = large ? spanX * 0.94f : roundArcane ? 2.48f : Mathf.Min(spanX * 0.94f, 2.64f);
        float shellDepth = large ? spanZ * 0.94f : roundArcane ? 2.48f : Mathf.Min(spanZ * 0.94f, 2.52f);
        float shellHeight = AnimeShellHeight(building.type, levelScale);
        float frontZ = -shellDepth * 0.51f;

        // Framed facade with deep eaves and warm/arcane windows. The corner
        // columns strongly separate facilities even when their base meshes are boxes.
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Primitive("FacadeCornerColumn", parent, PrimitiveType.Cube,
                    new Vector3(x * shellWidth * 0.43f, shellHeight * 0.48f, z * shellDepth * 0.43f),
                    new Vector3(0.15f, shellHeight * 0.90f, 0.15f), x == z ? highlight : stone);
        for (int side = -1; side <= 1; side += 2)
        {
            GlowPrimitive("FacadeWindow", parent, PrimitiveType.Cube,
                new Vector3(side * shellWidth * 0.27f, shellHeight * 0.52f, frontZ - 0.09f),
                new Vector3(Mathf.Min(0.34f, shellWidth * 0.18f), 0.40f, 0.045f),
                IsWarmBuilding(building.type) ? new Color(1f, 0.58f, 0.22f) : glow, 0.44f);
        }
        Primitive("AnimeEave", parent, PrimitiveType.Cube, new Vector3(0, shellHeight, frontZ - 0.04f),
            new Vector3(shellWidth + 0.28f, 0.16f, 0.35f), roof);
        Primitive("AnimeRearEave", parent, PrimitiveType.Cube, new Vector3(0, shellHeight, -frontZ + 0.04f),
            new Vector3(shellWidth + 0.28f, 0.16f, 0.35f), roof);
        for (int side = -1; side <= 1; side += 2)
        {
            Primitive("AnimeSideBand", parent, PrimitiveType.Cube,
                new Vector3(side * shellWidth * 0.47f, shellHeight * 0.70f, 0),
                new Vector3(0.08f, 0.10f, shellDepth * 0.72f), highlight);
            GlowPrimitive("AnimeSideWindow", parent, PrimitiveType.Cube,
                new Vector3(side * shellWidth * 0.505f, shellHeight * 0.48f, 0),
                new Vector3(0.045f, 0.34f, Mathf.Min(0.36f, shellDepth * 0.20f)),
                IsWarmBuilding(building.type) ? new Color(1f, 0.58f, 0.22f) : glow, 0.38f);
        }
        Primitive("AnimeFacadeBand", parent, PrimitiveType.Cube, new Vector3(0, shellHeight * 0.72f, frontZ - 0.08f),
            new Vector3(shellWidth * 0.86f, 0.09f, 0.055f), highlight);
        BuildAnimeSteps(parent, large ? 1.24f : 0.82f, frontZ - 0.30f, stone, highlight);
        BuildFacilityCrest(parent, building.type, new Vector3(0, shellHeight * 0.78f, frontZ - 0.15f), glow, highlight);

        if (large)
        {
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Primitive("ComplexCornerTower", parent, PrimitiveType.Cylinder,
                        new Vector3(x * shellWidth * 0.43f, shellHeight * 0.58f, z * shellDepth * 0.43f),
                        new Vector3(0.34f, shellHeight * 0.58f, 0.34f), stone);
                    MeshPrimitive("ComplexTowerCap", parent, GetHipRoofMesh(),
                        new Vector3(x * shellWidth * 0.43f, shellHeight * 1.18f, z * shellDepth * 0.43f),
                        new Vector3(0.48f, 0.46f, 0.48f), roof);
                }
        }
        else if (!roundArcane)
        {
            MeshPrimitive("AnimeRoofCrown", parent, GetHipRoofMesh(), new Vector3(0, shellHeight + 0.06f, 0.08f),
                new Vector3(shellWidth * 0.58f, 0.48f, shellDepth * 0.58f), roof);
        }
        else
        {
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                GlowPrimitive("ArcaneOrbitNode", parent, PrimitiveType.Sphere,
                    new Vector3(Mathf.Cos(angle) * shellWidth * 0.54f, shellHeight * 0.76f, Mathf.Sin(angle) * shellDepth * 0.54f),
                    Vector3.one * 0.13f, glow, 0.58f);
            }
        }
    }

    void BuildAnimeSteps(Transform parent, float width, float frontZ, Color stone, Color highlight)
    {
        Primitive("EntranceStepLower", parent, PrimitiveType.Cube, new Vector3(0, 0.13f, frontZ - 0.12f),
            new Vector3(width * 1.28f, 0.12f, 0.42f), stone);
        Primitive("EntranceStepUpper", parent, PrimitiveType.Cube, new Vector3(0, 0.22f, frontZ + 0.05f),
            new Vector3(width, 0.10f, 0.34f), highlight);
    }

    static float AnimeShellHeight(NexusBuildingType type, float levelScale)
    {
        if (type == NexusBuildingType.EquipmentWorkshop) return 2.72f * levelScale;
        if (type == NexusBuildingType.MagicHall) return 3.25f * levelScale;
        if (type == NexusBuildingType.MagicResearchLaboratory) return 2.05f * levelScale;
        if (type == NexusBuildingType.ReinforcementFacility) return 1.55f * levelScale;
        return 1.52f * levelScale;
    }

    static bool IsWarmBuilding(NexusBuildingType type)
    {
        return type == NexusBuildingType.Inn || type == NexusBuildingType.Residence ||
            type == NexusBuildingType.Refectory || type == NexusBuildingType.Forge ||
            type == NexusBuildingType.Smithy || type == NexusBuildingType.Carpentry;
    }

    void BuildFacilityCrest(Transform parent, NexusBuildingType type, Vector3 position, Color glow, Color highlight)
    {
        if (type == NexusBuildingType.Inn || type == NexusBuildingType.Residence)
        {
            GlowPrimitive("MoonCrest", parent, PrimitiveType.Sphere, position, Vector3.one * 0.22f,
                new Color(1f, 0.76f, 0.30f), 0.58f);
            return;
        }
        if (type == NexusBuildingType.Refectory)
        {
            GameObject plate = GlowPrimitive("MealCrest", parent, PrimitiveType.Cylinder, position,
                new Vector3(0.28f, 0.045f, 0.28f), new Color(1f, 0.62f, 0.25f), 0.50f);
            plate.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            return;
        }
        if (type == NexusBuildingType.Forge || type == NexusBuildingType.Smithy ||
            type == NexusBuildingType.Carpentry || type == NexusBuildingType.ReinforcementFacility ||
            type == NexusBuildingType.EquipmentWorkshop)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject tool = GlowPrimitive("CraftCrest", parent, PrimitiveType.Cube,
                    position + Vector3.right * side * 0.07f, new Vector3(0.08f, 0.48f, 0.08f),
                    side < 0 ? glow : highlight, 0.40f);
                tool.transform.localRotation = Quaternion.Euler(0, 0, side * 42f);
            }
            return;
        }
        if (type == NexusBuildingType.Library)
        {
            for (int side = -1; side <= 1; side += 2)
                GlowPrimitive("BookCrest", parent, PrimitiveType.Cube, position + Vector3.right * side * 0.13f,
                    new Vector3(0.22f, 0.30f, 0.055f), side < 0 ? glow : highlight, 0.42f)
                    .transform.localRotation = Quaternion.Euler(0, side * 12f, side * 12f);
            return;
        }
        if (type == NexusBuildingType.TacticsRoom || type == NexusBuildingType.CombatShop)
        {
            Primitive("ShieldCrest", parent, PrimitiveType.Cube, position, new Vector3(0.34f, 0.42f, 0.07f), highlight)
                .transform.localRotation = Quaternion.Euler(0, 0, 45f);
            return;
        }
        GlowPrimitive("ArcaneCrest", parent, PrimitiveType.Sphere, position, Vector3.one * 0.20f, glow, 0.58f);
    }

    void BuildBuildingAccents(Transform parent, NexusBuildingState building, Color color, float levelScale)
    {
        Color glow = Color.Lerp(color, new Color(0.36f, 0.92f, 1f), 0.62f);
        if (building.type == NexusBuildingType.NexusCore)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                GameObject pylon = GlowPrimitive("CorePylon", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.35f, 0.70f, Mathf.Sin(angle) * 1.35f),
                    new Vector3(0.18f, 0.82f * levelScale, 0.18f), glow, 0.72f);
                pylon.transform.localRotation = Quaternion.Euler(12f, -angle * Mathf.Rad2Deg, 45f);
            }
        }
        else if (building.type == NexusBuildingType.Altar)
        {
            GlowPrimitive("PortalVeil", parent, PrimitiveType.Cube, new Vector3(0, 1.30f * levelScale, 0.04f),
                new Vector3(0.72f, 1.38f * levelScale, 0.055f), glow, 0.86f);
            for (int side = -1; side <= 1; side += 2)
                GlowPrimitive("PortalLantern", parent, PrimitiveType.Sphere,
                    new Vector3(side * 1.05f, 0.72f, -0.35f), Vector3.one * 0.18f, glow, 0.62f);
        }
        else if (building.type == NexusBuildingType.Temple)
        {
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 2f / 3f;
                GlowPrimitive("SynthesisOrb", parent, PrimitiveType.Sphere,
                    new Vector3(Mathf.Cos(angle) * 1.02f, 1.48f + i * 0.12f, Mathf.Sin(angle) * 1.02f),
                    Vector3.one * 0.19f, Color.Lerp(glow, new Color(0.82f, 0.36f, 1f), 0.45f), 0.78f);
            }
        }
        else if (building.type == NexusBuildingType.TowerGate)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Primitive("GateBannerPole", parent, PrimitiveType.Cylinder, new Vector3(side * 1.34f, 1.2f, 0.1f),
                    new Vector3(0.06f, 1.15f, 0.06f), new Color(0.26f, 0.29f, 0.36f));
                Primitive("GateBanner", parent, PrimitiveType.Cube, new Vector3(side * 1.34f, 1.65f, -0.06f),
                    new Vector3(0.54f, 0.78f, 0.045f), Color.Lerp(color, new Color(0.62f, 0.20f, 0.82f), 0.55f));
            }
        }
        else if (building.type == NexusBuildingType.Storage)
        {
            Primitive("StorageBand", parent, PrimitiveType.Cube, new Vector3(0, 0.78f, -0.70f),
                new Vector3(1.34f, 0.12f, 0.07f), new Color(0.62f, 0.52f, 0.34f));
            GlowPrimitive("StorageLamp", parent, PrimitiveType.Sphere, new Vector3(0, 1.20f, -0.76f),
                Vector3.one * 0.15f, new Color(1f, 0.66f, 0.20f), 0.48f);
        }
        else if (building.type == NexusBuildingType.Inn || building.type == NexusBuildingType.Residence)
        {
            for (int side = -1; side <= 1; side += 2)
                GlowPrimitive("WarmWindow", parent, PrimitiveType.Cube, new Vector3(side * 0.48f, 0.78f, -0.72f),
                    new Vector3(0.30f, 0.34f, 0.045f), new Color(1f, 0.58f, 0.22f), 0.52f);
        }
        else if (building.type == NexusBuildingType.TrainingGround)
        {
            Primitive("TrainingRack", parent, PrimitiveType.Cube, new Vector3(0, 0.72f, 1.05f),
                new Vector3(1.55f, 0.12f, 0.10f), new Color(0.26f, 0.16f, 0.09f));
            for (int side = -1; side <= 1; side += 2)
                Primitive("PracticeBlade", parent, PrimitiveType.Cube, new Vector3(side * 0.42f, 0.98f, 1.0f),
                    new Vector3(0.07f, 0.72f, 0.07f), new Color(0.62f, 0.66f, 0.70f)).transform.localRotation = Quaternion.Euler(0, 0, side * 22f);
        }

        for (int tier = 1; tier < building.level; tier++)
            GlowPrimitive("UpgradeSigil_" + tier, parent, PrimitiveType.Cube,
                new Vector3(-0.68f + tier * 0.28f, 0.16f, -1.23f), new Vector3(0.16f, 0.16f, 0.05f), glow, 0.38f)
                .transform.localRotation = Quaternion.Euler(45f, tier * 30f, 45f);

        // Shared architectural progression: Level 2 expands the ground floor,
        // Level 3 adds a real upper floor, and Levels 4–10 add increasingly
        // sophisticated structural/rune details instead of simple scaling.
        bool enclosedProgression = building.type == NexusBuildingType.Inn || building.type == NexusBuildingType.Residence ||
            building.type == NexusBuildingType.Refectory || building.type == NexusBuildingType.Storage ||
            building.type == NexusBuildingType.Forge || building.type == NexusBuildingType.Smithy ||
            building.type == NexusBuildingType.Carpentry || building.type == NexusBuildingType.ReinforcementFacility ||
            building.type == NexusBuildingType.MagicResearchLaboratory || building.type == NexusBuildingType.AlchemyLaboratory ||
            building.type == NexusBuildingType.Library || building.type == NexusBuildingType.TacticsRoom ||
            building.type == NexusBuildingType.CombatShop || building.type == NexusBuildingType.AdvancementHall;
        if (building.level >= 2 && enclosedProgression)
        {
            Primitive("Level2Wing", parent, PrimitiveType.Cube, new Vector3(0.94f, 0.54f, 0.30f),
                new Vector3(0.72f, 0.92f, 1.05f), Color.Lerp(color, Color.white, 0.10f));
            MeshPrimitive("Level2WingRoof", parent, GetHipRoofMesh(), new Vector3(0.94f, 1.02f, 0.30f),
                new Vector3(0.48f, 0.34f, 0.66f), Color.Lerp(color, Color.black, 0.30f));
            GlowPrimitive("Level2WingWindow", parent, PrimitiveType.Cube, new Vector3(0.95f, 0.60f, -0.25f),
                new Vector3(0.30f, 0.30f, 0.05f), IsWarmBuilding(building.type) ? new Color(1f, 0.62f, 0.24f) : glow, 0.40f);
        }
        else if (building.level >= 2 && building.type != NexusBuildingType.EquipmentWorkshop && building.type != NexusBuildingType.MagicHall)
        {
            GlowPrimitive("Level2AuraRing", parent, PrimitiveType.Cylinder, new Vector3(0, 0.24f, 0),
                new Vector3(1.46f, 0.025f, 1.46f), glow, 0.44f);
        }
        if (building.level >= 3 && enclosedProgression)
        {
            Primitive("Level3SecondFloor", parent, PrimitiveType.Cube, new Vector3(0, 1.82f * levelScale, 0.12f),
                new Vector3(1.18f, 0.72f, 1.02f), Color.Lerp(color, Color.white, 0.20f));
            MeshPrimitive("Level3Roof", parent, GetHipRoofMesh(), new Vector3(0, 2.24f * levelScale, 0.12f),
                new Vector3(1.42f, 0.45f, 1.22f), Color.Lerp(color, Color.black, 0.12f));
        }
        else if (building.level >= 3 && building.type != NexusBuildingType.EquipmentWorkshop && building.type != NexusBuildingType.MagicHall)
        {
            for (int i = 0; i < 3; i++)
            {
                float angle = i * Mathf.PI * 2f / 3f;
                GameObject spire = GlowPrimitive("Level3Spire", parent, PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(angle) * 1.32f, 1.12f, Mathf.Sin(angle) * 1.32f),
                    new Vector3(0.16f, 1.08f, 0.16f), glow, 0.48f);
                spire.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 45f);
            }
        }
        for (int tier = 4; tier <= building.level; tier++)
        {
            float angle = tier * 2.399963f;
            GlowPrimitive("AdvancedModule_" + tier, parent, tier >= 8 ? PrimitiveType.Sphere : PrimitiveType.Cube,
                new Vector3(Mathf.Cos(angle) * (0.82f + tier * 0.035f), 0.48f + tier * 0.17f,
                    Mathf.Sin(angle) * (0.82f + tier * 0.035f)),
                Vector3.one * (0.13f + tier * 0.012f), glow, 0.35f + tier * 0.035f);
        }
    }

}
