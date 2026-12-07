using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Runtime 3D view of the floating Nexus. The scene is generated with native
/// Unity meshes and cameras, so the base is a real world rather than a painted
/// UI diagram. Living heroes follow deterministic routines between facilities.
/// </summary>
public enum NexusResidentActivityState { Idle, Walking, Interacting, Assigned }

public sealed partial class NexusWorldView : MonoBehaviour, IPointerClickHandler, IPointerMoveHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    delegate bool SelectedAction(GameSaveData save, string id, out string message);

    sealed class Resident
    {
        public HeroInstance hero;
        public GameObject root;
        public ProceduralAvatarMotion motion;
        public CombatUnit motionState;
        public TextMesh label;
        public Vector3 destination;
        public Vector2Int activityGoal;
        public bool hasActivityGoal;
        public int destinationIndex;
        public int routineStep;
        public float wait;
        public float blockedTime;
        public float speed;
        public NexusResidentActivityState state;
        public string targetBuildingId;
        public string exitBuildingId;
        public string doorLeaseBuildingId;
        public string activity;
        public bool homeless;
        public bool insideBuilding;
        public bool enteringBuilding;
        public bool cafeQueue, waitingAtCafe;
        public float reactionTime;
        public string activityBeforeReaction;
        public readonly Queue<Vector3> path = new Queue<Vector3>();
    }

    static readonly Vector3[] ActivityPoints =
    {
        new Vector3(-1.1f, 0.12f, -0.7f), new Vector3(1.1f, 0.12f, -0.7f),
        new Vector3(-6.4f, 0.12f, 3.1f), new Vector3(6.1f, 0.12f, 3.0f),
        new Vector3(-6.3f, 0.12f, -3.4f), new Vector3(6.2f, 0.12f, -3.5f),
        new Vector3(-1.8f, 0.12f, 5.1f), new Vector3(2.0f, 0.12f, 5.0f),
        new Vector3(-2.6f, 0.12f, -5.2f), new Vector3(2.7f, 0.12f, -5.1f)
    };

    static readonly string[] Activities =
    {
        "Conversando no pátio", "Conversando no pátio", "Visitando o Armazém", "Treinando",
        "Descansando no Refeitório", "Voltando à Estalagem", "Observando o Altar", "Estudando no Templo",
        "Passeando pelos muros", "Cuidando da base"
    };

    readonly List<Material> materials = new List<Material>();
    readonly List<Resident> residents = new List<Resident>();
    readonly Dictionary<string, GameObject> buildingObjects = new Dictionary<string, GameObject>();
    readonly List<Renderer> wallRenderers = new List<Renderer>();
    readonly List<Renderer> groundLightRenderers = new List<Renderer>();
    readonly List<Renderer> groundDarkRenderers = new List<Renderer>();
    RawImage target;
    GameObject world;
    Transform residentRoot, buildingRoot, gridRoot, previewRoot;
    Camera worldCamera;
    RenderTexture renderTexture;
    Shader shader;
    Texture2D nexusGroundTexture;
    Material previewValidMaterial, previewInvalidMaterial;
    MeshRenderer islandRenderer;
    Mesh hipRoofMesh;
    GameSaveData currentSave;
    NexusBuildingType placementType;
    NexusBuildingState previewState;
    string selectedBuildingId;
    bool placing, moving, previewValid, previewPinned, cameraDragging, cameraRotating, pointerDragged, cameraDirty;
    Vector2 previousDragPosition;
    Vector3 cameraFocus;
    float cameraZoom = 16.5f;
    float cameraYaw;
    float cameraSaveAt;
    int worldLayer;

    public int ResidentCount => residents.Count;
    public string ResidentPositionSignature
    {
        get
        {
            var positions = new List<string>();
            foreach (Resident resident in residents)
                if (resident != null && resident.hero != null && resident.root != null)
                {
                    Vector3 point = resident.root.transform.localPosition;
                    positions.Add(resident.hero.instanceId + ":" + point.x.ToString("0.000") + "," + point.z.ToString("0.000"));
                }
            positions.Sort(StringComparer.Ordinal);
            return string.Join("|", positions);
        }
    }
    public int BuildingCount => currentSave == null || currentSave.nexusBuildings == null ? 0 : currentSave.nexusBuildings.Count;
    public int StylizedBuildingCount { get; private set; }
    public bool ModernArchitectureReady => BuildingCount > 0 && StylizedBuildingCount == BuildingCount;
    public string SelectedBuildingId => selectedBuildingId;
    public NexusBuildingState SelectedBuilding => NexusBaseRules.Find(currentSave, selectedBuildingId);
    public bool IsEditing => placing || moving;
    public bool PreviewValid => previewValid;
    public bool PreviewPinned => previewPinned;
    public float CameraYaw => cameraYaw;
    public bool GridVisible => gridRoot != null && gridRoot.gameObject.activeSelf;
    public bool TextureReady => renderTexture != null && renderTexture.IsCreated() && target != null && target.texture == renderTexture;
    public bool GuaranteedGroundReady => islandRenderer != null && islandRenderer.sharedMaterial != null &&
        islandRenderer.sharedMaterial.mainTexture != null &&
        groundLightRenderers.Count + groundDarkRenderers.Count >= 12;
    public bool GroundArtApplied => nexusGroundTexture != null && islandRenderer != null &&
        islandRenderer.sharedMaterial != null && islandRenderer.sharedMaterial.mainTexture == nexusGroundTexture;
    public float LastCaptureVisualRange { get; private set; }

#if UNITY_EDITOR
    public bool CaptureFrame(string path)
    {
        if (renderTexture == null || !renderTexture.IsCreated() || string.IsNullOrEmpty(path)) return false;
        RenderTexture previous = RenderTexture.active;
        var frame = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
        try
        {
            RenderTexture.active = renderTexture;
            WorldTextureReadback.Into(renderTexture,frame);
            Color32[] pixels = frame.GetPixels32();
            byte minimum = 255, maximum = 0;
            for (int i = 0; i < pixels.Length; i += 97)
            {
                byte luminance = (byte)((pixels[i].r * 54 + pixels[i].g * 183 + pixels[i].b * 19) >> 8);
                if (luminance < minimum) minimum = luminance;
                if (luminance > maximum) maximum = luminance;
            }
            LastCaptureVisualRange = (maximum - minimum) / 255f;
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) System.IO.Directory.CreateDirectory(directory);
            System.IO.File.WriteAllBytes(path, frame.EncodeToPNG());
            return LastCaptureVisualRange >= 0.08f;
        }
        finally
        {
            RenderTexture.active = previous;
            Destroy(frame);
        }
    }
#endif
    public string Describe() => "Nexus 3D: textura=" + TextureReady + ", residentes=" + ResidentCount +
        ", construções=" + BuildingCount + ", câmera=" + (worldCamera != null) + ", chãoGarantido=" + GuaranteedGroundReady +
        ", arquiteturaAnime=" + StylizedBuildingCount + "/" + BuildingCount + ", arteAplicada=" + GroundArtApplied;
    public event Action<string> Feedback;
    public event Action<NexusBuildingState> SelectionChanged;
    public event Action<HeroInstance> HeroSelected;
    public event Action<bool, bool> EditModeChanged;

    public string ActivityForHero(HeroInstance hero)
    {
        if (hero == null) return "atividade desconhecida";
        Resident resident = residents.Find(candidate => candidate != null && candidate.hero == hero);
        if (resident == null) return "fora da área visível";
        return string.IsNullOrEmpty(resident.activity) ? ResidentStateText(resident) : resident.activity;
    }

    public void Initialize(RawImage output)
    {
        if (world != null) return;
        target = output;
        worldLayer = LayerMask.NameToLayer("PreviewUI");
        if (worldLayer < 0) worldLayer = 0;
        shader = GameRenderPipeline.Toon;
        if (shader == null) shader = Resources.Load<Shader>("ArenaFlat");
        if (shader == null) shader = Shader.Find("Unlit/Texture");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        world = new GameObject("NexusWorld3D");
        world.layer = worldLayer;
        world.transform.position = new Vector3(3000f, 0f, 3000f);
        BuildIsland();
        buildingRoot = new GameObject("PlayerBuildings").transform;
        buildingRoot.gameObject.layer = worldLayer;
        buildingRoot.SetParent(world.transform, false);
        GameObject isel = ProceduralFairyFactory.BuildIsel(world.transform, worldLayer, shader);
        isel.transform.localPosition = new Vector3(-0.2f, 1.1f, 4.3f);
        isel.transform.localScale = Vector3.one * 0.62f;
        BuildCamera();
        residentRoot = new GameObject("LivingHeroes").transform;
        residentRoot.gameObject.layer = worldLayer;
        residentRoot.SetParent(world.transform, false);
    }

    public void RefreshBase(GameSaveData save, IReadOnlyList<HeroInstance> roster)
    {
        bool changedSave = currentSave != save;
        currentSave = save;
        NexusBaseRules.EnsureLayout(currentSave);
        if (changedSave && currentSave != null)
        {
            ClearResidents();
            cameraFocus = new Vector3(currentSave.nexusCameraX, 0, currentSave.nexusCameraZ);
            cameraZoom = Mathf.Clamp(currentSave.nexusCameraZoom <= 0 ? 16.5f : currentSave.nexusCameraZoom, 8.5f, 21f);
            cameraYaw = Mathf.Repeat(currentSave.nexusCameraYaw, 360f);
            ApplyCameraPose();
        }
        pointerDragged = false;
        cameraDragging = false;
        cameraRotating = false;
        ApplyStyles();
        RebuildBuildings();
        RefreshResidents(roster);
        SelectionChanged?.Invoke(SelectedBuilding);
    }

    public void BeginPlacement(NexusBuildingType type)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(type);
        BeginPlacement(definition == null ? null : definition.id);
    }

    public void BeginPlacement(string contentId)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(contentId);
        string message;
        if (!NexusBaseRules.CanStartBuild(currentSave, contentId, out message))
        {
            Emit(message);
            return;
        }
        placementType = definition.type;
        placing = true;
        moving = false;
        previewPinned = false;
        previewState = new NexusBuildingState { type = definition.type,
            contentId = definition.type == NexusBuildingType.Custom ? definition.id : null, level = 1 };
        FindSuggestedPlacement(previewState);
        if (!SettlementRules.CustomizerUnlocked(currentSave))
        {
            if (NexusBaseRules.TryPlaceAutomatically(currentSave, contentId, out var automatic, out message))
            { selectedBuildingId = automatic.instanceId; FinishEditing(false); CommitAndRebuild(); SelectionChanged?.Invoke(SelectedBuilding); }
            if (IsEditing) FinishEditing(true);
            Emit(message); return;
        }
        CreateOrRefreshPreview();
        SetGridVisible(true);
        EditModeChanged?.Invoke(true, previewValid);
        Emit("Mova a prévia e clique no terreno para fixar. Depois gire ou confirme.");
    }

    public void BeginMoveSelected()
    {
        NexusBuildingState selected = NexusBaseRules.Find(currentSave, selectedBuildingId);
        if (selected == null)
        {
            Emit("Clique primeiro em uma construção da base.");
            return;
        }
        if (!SettlementRules.CustomizerUnlocked(currentSave)) { Emit(SettlementText.Get("settlement.customizerRequired")); return; }
        if (selected.type == NexusBuildingType.TowerGate)
        {
            RunSelectedAction(NexusBaseRules.TryRotate);
            return;
        }
        moving = true;
        placing = false;
        previewPinned = false;
        previewState = new NexusBuildingState
        {
            instanceId = selected.instanceId, type = selected.type, contentId = selected.contentId, level = selected.level,
            gridX = selected.gridX, gridZ = selected.gridZ, rotationQuarterTurns = selected.rotationQuarterTurns
        };
        GameObject existing;
        if (buildingObjects.TryGetValue(selectedBuildingId, out existing)) existing.SetActive(false);
        CreateOrRefreshPreview();
        SetGridVisible(true);
        EditModeChanged?.Invoke(true, previewValid);
        Emit("Clique no terreno para fixar a nova posição. Cancelar preserva a posição original.");
    }

    public void RotateEditing()
    {
        if (!IsEditing || previewState == null) { Emit("Entre no modo de construção ou movimento primeiro."); return; }
        previewState.rotationQuarterTurns = (previewState.rotationQuarterTurns + 1) % 4;
        CreateOrRefreshPreview();
        Emit(previewValid ? "Rotação válida." : "A rotação ocupa uma posição inválida.");
    }

    public void ConfirmEditing()
    {
        if (!IsEditing || previewState == null) { Emit("Nenhuma alteração aguardando confirmação."); return; }
        if (!previewPinned) { Emit("Clique primeiro no terreno para fixar a posição."); return; }
        if (!previewValid) { Emit("A posição vermelha não pode ser confirmada."); return; }
        string message;
        NexusBuildingState placed = null;
        bool changed = placing ? NexusBaseRules.TryPlace(currentSave, NexusBuildingCatalog.Get(previewState).id, previewState.gridX, previewState.gridZ,
            previewState.rotationQuarterTurns, out placed, out message) :
            NexusBaseRules.TryMove(currentSave, previewState.instanceId, previewState.gridX, previewState.gridZ,
                previewState.rotationQuarterTurns, out message);
        if (changed)
        {
            selectedBuildingId = placed == null ? previewState.instanceId : placed.instanceId;
            FinishEditing(false);
            CommitAndRebuild();
            SelectionChanged?.Invoke(SelectedBuilding);
        }
        Emit(message);
    }

    public void CancelEditing()
    {
        if (!IsEditing) return;
        FinishEditing(true);
        Emit("Alteração cancelada; a base foi preservada.");
    }

    public void RotateSelected() => RunSelectedAction(NexusBaseRules.TryRotate);
    public void UpgradeSelected() => RunSelectedAction(NexusBaseRules.TryUpgrade);

    public void CollectSelected()
    {
        string message;
        if (NexusEconomyRules.TryCollect(currentSave, selectedBuildingId, out message)) CommitAndRebuild();
        Emit(message);
        SelectionChanged?.Invoke(SelectedBuilding);
    }

    public void DemolishSelected()
    {
        string message;
        if (NexusBaseRules.TryDemolish(currentSave, selectedBuildingId, out message))
        {
            selectedBuildingId = null;
            CommitAndRebuild();
            SelectionChanged?.Invoke(null);
        }
        Emit(message);
    }

    public void CycleGroundStyle()
    {
        if (!SettlementRules.CustomizerUnlocked(currentSave)) { Emit(SettlementText.Get("settlement.customizerRequired")); return; }
        int style = NexusBaseRules.CycleGroundStyle(currentSave);
        GameSaveService.Save();
        ApplyStyles();
        Emit("Estilo do terreno alterado para " + (style + 1) + "/4.");
    }

    public void CycleWallStyle()
    {
        if (!SettlementRules.CustomizerUnlocked(currentSave)) { Emit(SettlementText.Get("settlement.customizerRequired")); return; }
        int style = NexusBaseRules.CycleWallStyle(currentSave);
        GameSaveService.Save();
        ApplyStyles();
        Emit("Estilo dos muros alterado para " + (style + 1) + "/4.");
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        if (!IsEditing || previewPinned || cameraDragging || cameraRotating || eventData == null) return;
        Vector3 point;
        if (!TryGroundPoint(eventData.position, eventData.pressEventCamera, out point)) return;
        int gridX = Mathf.RoundToInt(point.x / 2.05f);
        int gridZ = Mathf.RoundToInt(point.z / 2.05f);
        if (previewState.gridX == gridX && previewState.gridZ == gridZ) return;
        previewState.gridX = gridX;
        previewState.gridZ = gridZ;
        CreateOrRefreshPreview();
        EditModeChanged?.Invoke(true, previewValid);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        if (eventData == null) return;
        if (pointerDragged)
        {
            // PointerClick is dispatched after EndDrag. Consume only this one
            // synthetic click and immediately restore normal selection.
            pointerDragged = false;
            return;
        }
        if (eventData.button != PointerEventData.InputButton.Left) return;
        Vector3 point;
        if (!TryGroundPoint(eventData.position, eventData.pressEventCamera, out point)) return;
        if (IsEditing)
        {
            previewState.gridX = Mathf.RoundToInt(point.x / 2.05f);
            previewState.gridZ = Mathf.RoundToInt(point.z / 2.05f);
            CreateOrRefreshPreview();
            previewPinned = true;
            EditModeChanged?.Invoke(true, previewValid);
            Emit(previewValid ? "Posição fixada. Agora você pode clicar em CONFIRMAR." : "Posição inválida. Clique em outro espaço.");
            return;
        }
        Resident hero = ClosestResident(point);
        if (hero != null)
        {
            selectedBuildingId = null;
            hudResidentId = hero.hero.instanceId;
            RebuildBuildings();
            SelectionChanged?.Invoke(null);
            HeroSelected?.Invoke(hero.hero);
            Emit(hero.hero.displayName + " • " + ResidentStateText(hero));
            return;
        }
        NexusBuildingState selected = BuildingAtPoint(point);
        hudResidentId = null;
        selectedBuildingId = selected == null ? null : selected.instanceId;
        RebuildBuildings();
        SelectionChanged?.Invoke(selected);
        Emit(selected == null ? "Área livre da base." : NexusBaseRules.DisplayName(selected.type) + " selecionado.");
    }

    /// <summary>
    /// Maps a persistent building to the RawImage screen coordinates. Besides
    /// automated validation, this is useful for future world-space tutorials
    /// that need to point at an actual installation after arbitrary camera yaw.
    /// </summary>
    public bool TryGetBuildingScreenPoint(NexusBuildingType type, out Vector2 screenPoint)
    {
        screenPoint = Vector2.zero;
        if (target == null || worldCamera == null || currentSave == null) return false;
        NexusBuildingState building = NexusBaseRules.FindFirst(currentSave, type);
        if (building == null) return false;
        Vector3 buildingWorld = world.transform.TransformPoint(new Vector3(building.gridX * 2.05f, 0.12f, building.gridZ * 2.05f));
        Vector3 viewport = worldCamera.WorldToViewportPoint(buildingWorld);
        if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f) return false;
        Rect rect = target.rectTransform.rect;
        Vector3 local = new Vector3(Mathf.Lerp(rect.xMin, rect.xMax, viewport.x), Mathf.Lerp(rect.yMin, rect.yMax, viewport.y), 0f);
        screenPoint = RectTransformUtility.WorldToScreenPoint(null, target.rectTransform.TransformPoint(local));
        return true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        pointerDragged = false;
        cameraRotating = eventData != null && eventData.button == PointerEventData.InputButton.Right;
        cameraDragging = eventData != null && eventData.button == PointerEventData.InputButton.Left && !IsEditing;
        if (eventData != null) previousDragPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        if (GameInput.TouchMode && Input.touchCount > 1) return;
        if (IsEditing && GameInput.TouchMode && eventData != null && eventData.pointerId >= 0)
        {
            pointerDragged = true;
            previewPinned = false;
            OnPointerMove(eventData);
            return;
        }
        if ((!cameraDragging && !cameraRotating) || eventData == null) return;
        Vector2 delta = eventData.position - previousDragPosition;
        previousDragPosition = eventData.position;
        if (delta.sqrMagnitude > 4f) pointerDragged = true;
        if (cameraRotating)
        {
            cameraYaw = Mathf.Repeat(cameraYaw + delta.x * 0.28f, 360f);
            ApplyCameraPose();
            MarkCameraDirty();
            return;
        }
        Vector3 right = worldCamera.transform.right; right.y = 0; right.Normalize();
        Vector3 forward = Vector3.Cross(right, Vector3.up); forward.Normalize();
        float scale = cameraZoom * 0.0026f;
        cameraFocus += (-right * delta.x - forward * delta.y) * scale;
        float cameraLimit = SettlementRules.Enabled(currentSave) ? 55f : 14f;
        cameraFocus.x = Mathf.Clamp(cameraFocus.x, -14f, cameraLimit);
        cameraFocus.z = Mathf.Clamp(cameraFocus.z, -14f, cameraLimit);
        ApplyCameraPose();
        MarkCameraDirty();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) { cameraDragging = cameraRotating = false; pointerDragged = false; return; }
        if (IsEditing && GameInput.TouchMode && !touchCameraGesture && eventData != null && eventData.pointerId >= 0)
        {
            OnPointerMove(eventData);
            previewPinned = previewValid;
            EditModeChanged?.Invoke(true, previewValid);
            Emit(GameText.Get(previewValid ? "nexus.mobile.positionPinned" : "nexus.mobile.positionInvalid"));
        }
        cameraDragging = false;
        cameraRotating = false;
        PersistCamera();
        // Unity suppresses PointerClick after a real drag. Do not carry this
        // flag into the player's next independent click or selection appears
        // permanently broken after camera movement/navigation.
        pointerDragged = false;
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (NexusCompanionUI.BlocksWorldInput) return;
        if (eventData == null) return;
        cameraZoom = Mathf.Clamp(cameraZoom - eventData.scrollDelta.y * 0.8f, 8.5f, 21f);
        ApplyCameraPose();
        MarkCameraDirty();
    }

    public void RotateCamera()
    {
        cameraYaw = Mathf.Repeat(cameraYaw + 90f, 360f);
        ApplyCameraPose();
        MarkCameraDirty();
        Emit("Câmera girada 90°.");
    }

    public void ResetCamera()
    {
        cameraFocus = Vector3.zero;
        cameraZoom = 16.5f;
        cameraYaw = 0f;
        ApplyCameraPose();
        PersistCamera();
        Emit("Câmera centralizada.");
    }

    public void RefreshResidents(IReadOnlyList<HeroInstance> roster)
    {
        if (residentRoot == null || roster == null) return;
        var ordered = new List<HeroInstance>();
        HeroInstance assignedHero = NexusTrainingRules.AssignedHero(currentSave);
        if (assignedHero != null && !ResidentAway(assignedHero)) ordered.Add(assignedHero);
        for (int i = 0; i < roster.Count; i++)
        {
            HeroInstance candidate = roster[i];
            if (candidate != null && candidate.isAlive && candidate != assignedHero && !ResidentAway(candidate)) ordered.Add(candidate);
        }
        var desired = new HashSet<string>();
        int residentLimit = PresentationPerformance.ResidentDisplayLimit;
        for (int i = 0; i < ordered.Count && desired.Count < residentLimit; i++)
            if (ordered[i] != null && ordered[i].isAlive) desired.Add(ordered[i].instanceId);
        for (int i = residents.Count - 1; i >= 0; i--)
        {
            Resident old = residents[i];
            if (old != null && old.hero != null && desired.Contains(old.hero.instanceId)) continue;
            if (old != null && old.root != null) Destroy(old.root);
            residents.RemoveAt(i);
        }

        int shown = 0;
        for (int i = 0; i < ordered.Count && shown < residentLimit; i++)
        {
            HeroInstance hero = ordered[i];
            if (hero == null || !hero.isAlive) continue;
            Resident resident = residents.Find(value => value != null && value.hero != null && value.hero.instanceId == hero.instanceId);
            if (resident == null)
            {
                HeroIdentityRules.UpgradeHero(hero);
                int seed = hero.visualSeed == 0 ? StableHash(hero.instanceId) : hero.visualSeed;
                resident = new Resident
                {
                    hero = hero,
                    root = new GameObject("Resident_" + hero.instanceId),
                    destinationIndex = Positive(seed + shown * 3) % ActivityPoints.Length,
                    routineStep = 0,
                    speed = 0.85f + Positive(seed) % 35 / 100f,
                    wait = shown % 3 * 0.65f,
                    state = NexusResidentActivityState.Idle,
                    homeless = !NexusHousingRules.IsHoused(currentSave, hero),
                    activity = NexusHousingRules.IsHoused(currentSave, hero) ? "Observando o Nexus" : "Sem alojamento",
                    motionState = new CombatUnit { id = hero.instanceId, name = hero.displayName, hp = 1, maxHp = 1 }
                };
                resident.root.layer = worldLayer;
                resident.root.transform.SetParent(residentRoot, false);
                resident.root.transform.localPosition = SafeResidentSpawn(shown, seed);
                resident.destination = resident.root.transform.localPosition;
                GameObject avatar = ProceduralAvatarFactory.Build(hero, resident.root.transform, worldLayer, shader);
                avatar.transform.localScale = Vector3.one * 0.46f;
                resident.motion = avatar.GetComponent<ProceduralAvatarMotion>();
                if (resident.motion != null) resident.motion.SetPresentationCamera(worldCamera);
                if (resident.motion != null) resident.motion.CaptureRestTransform();
                BuildResidentShadow(resident.root.transform);
                resident.label = BuildLabel(resident.root.transform, hero.displayName, resident.activity);
                residents.Add(resident);
            }
            else
            {
                // Clicks and generic UI refreshes only synchronize identity;
                // position, destination and routine remain continuous.
                resident.hero = hero;
                resident.homeless = !NexusHousingRules.IsHoused(currentSave, hero);
                if (resident.motionState != null) resident.motionState.name = hero.displayName;
            }
            shown++;
        }
        RecoverInvalidResidentPositions();
    }

    public void SetRendering(bool enabled)
    {
        if (worldCamera != null) worldCamera.enabled = enabled;
    }

    void Update()
    {
        if (world == null || !gameObject.activeInHierarchy) return;
        if (!NexusCompanionUI.BlocksWorldInput) UpdateTouchCamera();
        if (cameraDirty && Time.unscaledTime >= cameraSaveAt) PersistCamera();
        float delta = Mathf.Min(0.05f, Time.unscaledDeltaTime);
        UpdateResidentReactions(delta);
        SnapshotResidentTraffic();
        for (int residentIndex = 0; residentIndex < residents.Count; residentIndex++)
        {
            Resident resident = residents[residentIndex];
            if (resident.root == null) continue;
            if (resident.motion != null) resident.motion.SetBaseActivity(resident.wait > 0 && resident.state == NexusResidentActivityState.Assigned);
            if (resident.wait > 0f)
            {
                resident.wait -= delta;
                resident.motionState.x = resident.root.transform.localPosition.x;
                resident.motionState.z = resident.root.transform.localPosition.z;
                if (resident.motion != null && !resident.insideBuilding) resident.motion.Apply(resident.motionState, Time.unscaledTime);
                if (resident.wait <= 0f)
                {
                    ChooseNextDestination(resident);
                    residentTraffic.Set(residentIndex, resident.root.transform.localPosition,
                        resident.destination, !resident.insideBuilding, false);
                }
                continue;
            }

            if (resident.path.Count == 0)
            {
                ChooseNextDestination(resident);
                residentTraffic.Set(residentIndex, resident.root.transform.localPosition,
                    resident.destination, !resident.insideBuilding, false);
                continue;
            }

            Vector3 before = resident.root.transform.localPosition;
            bool doorway = IsResidentDoorStep(resident);
            trafficMovingResident = resident;
            Vector3 next;
            bool ownsWaypoint = residentWaypoints.Owns(residentIndex, resident.destination);
            bool doorAvailable = ownsWaypoint && (!doorway || TryAcquireResidentDoor(resident, resident.exitBuildingId ?? resident.targetBuildingId));
            if (!doorAvailable || !residentTraffic.TryStep(residentIndex, resident.speed * delta, !doorway,
                doorway ? null : residentTraverse, out next))
            {
                resident.blockedTime += delta;
                resident.motionState.x = before.x;
                resident.motionState.z = before.z;
                if (resident.motion != null) resident.motion.Apply(resident.motionState, Time.unscaledTime);
                if (resident.blockedTime > 6f && !doorway)
                {
                    // A crowded idle destination can be retried with the existing
                    // route planner, but normal traffic never relocates an agent.
                    resident.path.Clear(); resident.doorLeaseBuildingId = null;
                    ReleaseResidentDestination(resident);
                    resident.wait = .35f;
                    resident.blockedTime = 0f;
                }
                continue;
            }
            resident.blockedTime = 0f;
            resident.root.transform.localPosition = next;
            if (resident.exitBuildingId != null)
            {
                var exit = FindResidentTrafficBuilding(resident.exitBuildingId);
                if (exit == null || (next - new Vector3(InteractionCell(exit, 0).x * 2.05f,
                    .12f, InteractionCell(exit, 0).y * 2.05f)).sqrMagnitude < .0025f)
                { resident.exitBuildingId = null; resident.doorLeaseBuildingId = null; }
            }
            Vector3 movement = resident.root.transform.localPosition - before;
            TurnResidentTowardsMovement(resident, movement, delta);
            resident.motionState.x = resident.root.transform.localPosition.x;
            resident.motionState.z = resident.root.transform.localPosition.z;
            if (resident.motion != null) resident.motion.Apply(resident.motionState, Time.unscaledTime);
            if ((resident.root.transform.localPosition - resident.destination).sqrMagnitude < 0.0025f)
            {
                if (resident.path.Count > 0) resident.path.Dequeue();
                if (resident.path.Count > 0)
                {
                    resident.destination = resident.path.Peek();
                    continue;
                }
                resident.state = resident.state == NexusResidentActivityState.Assigned ?
                    NexusResidentActivityState.Assigned : NexusResidentActivityState.Interacting;
                resident.wait = 2.4f + Positive(StableHash(resident.hero.instanceId) + resident.routineStep * 17) % 35 / 10f;
                if (resident.cafeQueue) { resident.waitingAtCafe = true; resident.cafeQueue = false; resident.wait = 3f; }
                if (resident.enteringBuilding)
                {
                    resident.insideBuilding = true;
                    resident.enteringBuilding = false;
                    resident.doorLeaseBuildingId = null;
                    ReleaseResidentDestination(resident);
                    SetResidentVisible(resident, false);
                }
                if (resident.label != null) resident.label.text = resident.hero.displayName + "\n" + resident.activity;
            }
        }
    }

}
