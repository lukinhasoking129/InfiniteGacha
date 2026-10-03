using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusWorldView
{
    void RunSelectedAction(SelectedAction action)
    {
        string message;
        if (action(currentSave, selectedBuildingId, out message)) CommitAndRebuild();
        Emit(message);
        SelectionChanged?.Invoke(SelectedBuilding);
    }

    void CommitAndRebuild()
    {
        GameSaveService.Save();
        ApplyStyles();
        RebuildBuildings();
    }

    NexusBuildingState ClosestBuilding(Vector3 point)
    {
        if (currentSave == null || currentSave.nexusBuildings == null) return null;
        NexusBuildingState closest = null;
        float best = 1.35f * 1.35f;
        foreach (NexusBuildingState building in currentSave.nexusBuildings)
        {
            if (building == null) continue;
            Vector2 delta = new Vector2(point.x - building.gridX * 2.05f, point.z - building.gridZ * 2.05f);
            if (delta.sqrMagnitude > best) continue;
            best = delta.sqrMagnitude;
            closest = building;
        }
        return closest;
    }

    NexusBuildingState BuildingAtPoint(Vector3 point)
    {
        if (currentSave == null || currentSave.nexusBuildings == null) return null;
        int x = Mathf.RoundToInt(point.x / 2.05f);
        int z = Mathf.RoundToInt(point.z / 2.05f);
        foreach (NexusBuildingState building in currentSave.nexusBuildings)
            if (NexusBaseRules.OccupiesCell(building, x, z)) return building;
        return ClosestBuilding(point);
    }

    void ApplyStyles()
    {
        if (currentSave == null) return;
        Color[] ground =
        {
            new Color(0.31f, 0.43f, 0.36f), new Color(0.28f, 0.40f, 0.51f),
            new Color(0.48f, 0.36f, 0.25f), new Color(0.38f, 0.29f, 0.49f)
        };
        Color[] walls =
        {
            new Color(0.36f, 0.40f, 0.43f), new Color(0.33f, 0.52f, 0.58f),
            new Color(0.48f, 0.34f, 0.25f), new Color(0.52f, 0.42f, 0.62f)
        };
        int groundIndex = Mathf.Clamp(currentSave.nexusGroundStyle, 0, ground.Length - 1);
        int wallIndex = Mathf.Clamp(currentSave.nexusWallStyle, 0, walls.Length - 1);
        if (islandRenderer != null)
            islandRenderer.sharedMaterial.color = nexusGroundTexture == null ? ground[groundIndex] :
                Color.Lerp(Color.white, ground[groundIndex], 0.18f);
        foreach (Renderer renderer in groundLightRenderers)
            if (renderer != null) renderer.sharedMaterial.color = Color.Lerp(ground[groundIndex], Color.white, 0.24f);
        foreach (Renderer renderer in groundDarkRenderers)
            if (renderer != null) renderer.sharedMaterial.color = Color.Lerp(ground[groundIndex], Color.black, 0.16f);
        foreach (Renderer renderer in wallRenderers)
            if (renderer != null) renderer.sharedMaterial.color = walls[wallIndex];
        ApplyLivingStyles();
    }

    void Emit(string message)
    {
        if (!string.IsNullOrEmpty(message)) Feedback?.Invoke(message);
    }

    static Color BuildingColor(NexusBuildingType type)
    {
        switch (type)
        {
            case NexusBuildingType.Altar: return new Color(0.18f, 0.62f, 0.86f);
            case NexusBuildingType.Temple: return new Color(0.55f, 0.32f, 0.78f);
            case NexusBuildingType.Storage: return new Color(0.48f, 0.32f, 0.20f);
            case NexusBuildingType.Refectory: return new Color(0.72f, 0.37f, 0.18f);
            case NexusBuildingType.TrainingGround: return new Color(0.58f, 0.26f, 0.12f);
            case NexusBuildingType.Inn: return new Color(0.26f, 0.46f, 0.64f);
            case NexusBuildingType.Residence: return new Color(0.42f, 0.54f, 0.68f);
            case NexusBuildingType.Garden: return new Color(0.10f, 0.52f, 0.23f);
            case NexusBuildingType.NexusCore: return new Color(0.18f, 0.72f, 0.88f);
            case NexusBuildingType.TowerGate: return new Color(0.32f, 0.20f, 0.48f);
            case NexusBuildingType.Forge: return new Color(0.55f, 0.24f, 0.12f);
            case NexusBuildingType.Smithy: return new Color(0.66f, 0.20f, 0.08f);
            case NexusBuildingType.Carpentry: return new Color(0.52f, 0.31f, 0.12f);
            case NexusBuildingType.ReinforcementFacility: return new Color(0.16f, 0.46f, 0.60f);
            case NexusBuildingType.EquipmentWorkshop: return new Color(0.24f, 0.34f, 0.48f);
            case NexusBuildingType.MagicResearchLaboratory: return new Color(0.22f, 0.42f, 0.72f);
            case NexusBuildingType.AlchemyLaboratory: return new Color(0.38f, 0.56f, 0.30f);
            case NexusBuildingType.Library: return new Color(0.42f, 0.25f, 0.60f);
            case NexusBuildingType.MagicHall: return new Color(0.34f, 0.22f, 0.68f);
            case NexusBuildingType.TacticsRoom: return new Color(0.36f, 0.40f, 0.50f);
            case NexusBuildingType.CombatShop: return new Color(0.52f, 0.18f, 0.22f);
            case NexusBuildingType.AdvancementHall: return new Color(0.42f, 0.24f, 0.68f);
            case NexusBuildingType.MemoryHall: return new Color(0.52f,0.46f,0.65f);
            default: return new Color(0.62f, 0.58f, 0.44f);
        }
    }

    void FindSuggestedPlacement(NexusBuildingState state)
    {
        if (state == null || currentSave == null) return;
        int radius = NexusBaseRules.BuildRadius(currentSave);
        string ignored;
        for (int z = -radius; z <= radius; z++)
            for (int x = -radius; x <= radius; x++)
                if (NexusBaseRules.CanPlaceAt(currentSave, NexusBuildingCatalog.Get(state).id, x, z, state.rotationQuarterTurns,
                    moving ? state.instanceId : null, out ignored))
                {
                    state.gridX = x;
                    state.gridZ = z;
                    return;
                }
    }

    void CreateOrRefreshPreview()
    {
        if (previewState == null || buildingRoot == null) return;
        if (previewRoot == null)
        {
            previewRoot = new GameObject("ConstructionPreview").transform;
            previewRoot.gameObject.layer = worldLayer;
            previewRoot.SetParent(buildingRoot, false);
            BuildBuilding(previewRoot, previewState);
        }
        previewRoot.localPosition = new Vector3(previewState.gridX * 2.05f, 0.13f, previewState.gridZ * 2.05f);
        previewRoot.localRotation = Quaternion.Euler(0, previewState.rotationQuarterTurns * 90f, 0);
        string ignored;
        previewValid = NexusBaseRules.CanPlaceAt(currentSave, NexusBuildingCatalog.Get(previewState).id, previewState.gridX, previewState.gridZ,
            previewState.rotationQuarterTurns, moving ? previewState.instanceId : null, out ignored);
        Material ghost = PreviewMaterial(previewValid);
        UpdateComplexPreview();
        foreach (Renderer renderer in previewRoot.GetComponentsInChildren<Renderer>(true))
        {
            renderer.sharedMaterial = ghost;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    Material PreviewMaterial(bool valid)
    {
        if (valid && previewValidMaterial != null) return previewValidMaterial;
        if (!valid && previewInvalidMaterial != null) return previewInvalidMaterial;
        Shader transparent = GameRenderPipeline.PreviewTransparent;
        if (transparent == null) transparent = Shader.Find("Sprites/Default");
        if (transparent == null) transparent = shader;
        Material material = new Material(transparent);
        material.color = valid ? new Color(0.18f, 1f, 0.62f, 0.55f) : new Color(1f, 0.16f, 0.18f, 0.62f);
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        material.renderQueue = 3000;
        materials.Add(material);
        if (valid) previewValidMaterial = material; else previewInvalidMaterial = material;
        return material;
    }

    void FinishEditing(bool restoreExisting)
    {
        FinishComplexPreview(restoreExisting);
        if (restoreExisting && moving)
        {
            GameObject existing;
            if (buildingObjects.TryGetValue(selectedBuildingId, out existing) && existing != null) existing.SetActive(true);
        }
        if (previewRoot != null) Destroy(previewRoot.gameObject);
        previewRoot = null;
        previewState = null;
        placing = moving = previewValid = previewPinned = false;
        SetGridVisible(false);
        EditModeChanged?.Invoke(false, false);
    }

    void SetGridVisible(bool visible)
    {
        if (gridRoot != null) gridRoot.gameObject.SetActive(visible);
    }

    bool TryGroundPoint(Vector2 screenPosition, Camera eventCamera, out Vector3 point)
    {
        point = Vector3.zero;
        if (target == null || worldCamera == null || currentSave == null) return false;
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(target.rectTransform, screenPosition, eventCamera, out local)) return false;
        Rect rect = target.rectTransform.rect;
        float u = Mathf.InverseLerp(rect.xMin, rect.xMax, local.x);
        float v = Mathf.InverseLerp(rect.yMin, rect.yMax, local.y);
        Ray ray = worldCamera.ViewportPointToRay(new Vector3(u, v, 0));
        Plane ground = new Plane(Vector3.up, world.transform.position + Vector3.up * 0.1f);
        float distance;
        if (!ground.Raycast(ray, out distance)) return false;
        point = world.transform.InverseTransformPoint(ray.GetPoint(distance));
        return true;
    }

    Resident ClosestResident(Vector3 point)
    {
        Resident closest = null;
        float best = 0.72f * 0.72f;
        foreach (Resident resident in residents)
        {
            if (resident == null || resident.root == null) continue;
            Vector3 position = resident.root.transform.localPosition;
            float distance = (new Vector2(point.x - position.x, point.z - position.z)).sqrMagnitude;
            if (distance > best) continue;
            best = distance;
            closest = resident;
        }
        return closest;
    }

    static string ResidentStateText(Resident resident)
    {
        if (resident == null) return "";
        switch (resident.state)
        {
            case NexusResidentActivityState.Walking: return "a caminho de uma atividade";
            case NexusResidentActivityState.Interacting: return "interagindo na base";
            case NexusResidentActivityState.Assigned: return "em atividade designada";
            default: return "descansando";
        }
    }

    void ApplyCameraPose()
    {
        if (worldCamera == null || world == null) return;
        float distanceScale = worldCamera.orthographic ? 1f : Mathf.Lerp(0.63f, 1.28f, Mathf.InverseLerp(8.5f, 21f, cameraZoom));
        Vector3 offset = Quaternion.Euler(0, cameraYaw, 0) * new Vector3(0, 18.5f * distanceScale, -20.5f * distanceScale);
        worldCamera.transform.localPosition = cameraFocus + offset;
        worldCamera.transform.LookAt(world.transform.position + cameraFocus + Vector3.up * 0.45f);
        if (worldCamera.orthographic) worldCamera.orthographicSize = cameraZoom;
    }

    void MarkCameraDirty()
    {
        cameraDirty = true;
        cameraSaveAt = Time.unscaledTime + 0.6f;
    }

    void PersistCamera()
    {
        if (currentSave == null) return;
        currentSave.nexusCameraX = cameraFocus.x;
        currentSave.nexusCameraZ = cameraFocus.z;
        currentSave.nexusCameraZoom = cameraZoom;
        currentSave.nexusCameraYaw = Mathf.Repeat(cameraYaw, 360f);
        // Kept for old readers; new saves preserve the exact free angle above.
        currentSave.nexusCameraQuarterTurns = Mathf.RoundToInt(currentSave.nexusCameraYaw / 90f) % 4;
        cameraDirty = false;
        GameSaveService.Save();
    }

    static int MaximumGridLine() => NexusBaseRules.MaximumGridRadius;

    void BuildCamera()
    {
        GameObject cameraObject = new GameObject("NexusWorldCamera");
        cameraObject.layer = worldLayer;
        cameraObject.transform.SetParent(world.transform, false);
        worldCamera = cameraObject.AddComponent<Camera>();
        worldCamera.orthographic = false;
        worldCamera.fieldOfView = 43f;
        worldCamera.nearClipPlane = 0.1f;
        worldCamera.farClipPlane = 80f;
        worldCamera.clearFlags = CameraClearFlags.SolidColor;
        worldCamera.backgroundColor = new Color(0.055f, 0.12f, 0.19f, 1f);
        worldCamera.cullingMask = 1 << worldLayer;
        worldCamera.allowHDR = false;
        worldCamera.allowMSAA = true;
        GameRenderPipeline.ConfigureWorldCamera(worldCamera, true, false);
        if (!GameRenderPipeline.IsUrp)
        {
            AnimePostProcess post = cameraObject.AddComponent<AnimePostProcess>();
            post.Configure(new Color(0.30f, 0.82f, 1f), true);
        }
        renderTexture = new RenderTexture(1024, 640, 24, RenderTextureFormat.ARGB32)
        {
            name = "NexusLivingBaseRT",
            useMipMap = false,
            autoGenerateMips = false
        };
        renderTexture.Create();
        worldCamera.targetTexture = renderTexture;
        if (target != null)
        {
            target.texture = renderTexture;
            target.color = Color.white;
            target.material = null;
        }
        ApplyCameraPose();
    }

}
