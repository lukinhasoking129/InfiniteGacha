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
        public int destinationIndex;
        public int routineStep;
        public float wait;
        public float blockedTime;
        public float speed;
        public NexusResidentActivityState state;
        public string targetBuildingId;
        public string activity;
        public bool homeless;
        public bool insideBuilding;
        public bool enteringBuilding;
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
            frame.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0, false);
            frame.Apply(false, false);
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
        shader = Resources.Load<Shader>("AnimeToon");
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
        string message;
        if (!NexusBaseRules.CanStartBuild(currentSave, type, out message))
        {
            Emit(message);
            return;
        }
        placementType = type;
        placing = true;
        moving = false;
        previewPinned = false;
        previewState = new NexusBuildingState { type = type, level = 1 };
        FindSuggestedPlacement(previewState);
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
            instanceId = selected.instanceId, type = selected.type, level = selected.level,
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
        bool changed = placing ? NexusBaseRules.TryPlace(currentSave, previewState.type, previewState.gridX, previewState.gridZ,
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
        int style = NexusBaseRules.CycleGroundStyle(currentSave);
        GameSaveService.Save();
        ApplyStyles();
        Emit("Estilo do terreno alterado para " + (style + 1) + "/4.");
    }

    public void CycleWallStyle()
    {
        int style = NexusBaseRules.CycleWallStyle(currentSave);
        GameSaveService.Save();
        ApplyStyles();
        Emit("Estilo dos muros alterado para " + (style + 1) + "/4.");
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!IsEditing || previewPinned || cameraDragging || cameraRotating || eventData == null) return;
        Vector3 point;
        if (!TryGroundPoint(eventData.position, eventData.pressEventCamera, out point)) return;
        int gridX = Mathf.RoundToInt(point.x / 2f);
        int gridZ = Mathf.RoundToInt(point.z / 2f);
        if (previewState.gridX == gridX && previewState.gridZ == gridZ) return;
        previewState.gridX = gridX;
        previewState.gridZ = gridZ;
        CreateOrRefreshPreview();
        EditModeChanged?.Invoke(true, previewValid);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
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
            previewState.gridX = Mathf.RoundToInt(point.x / 2f);
            previewState.gridZ = Mathf.RoundToInt(point.z / 2f);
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
            RebuildBuildings();
            SelectionChanged?.Invoke(null);
            HeroSelected?.Invoke(hero.hero);
            Emit(hero.hero.displayName + " • " + ResidentStateText(hero));
            return;
        }
        NexusBuildingState selected = BuildingAtPoint(point);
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
        pointerDragged = false;
        cameraRotating = eventData != null && eventData.button == PointerEventData.InputButton.Right;
        cameraDragging = eventData != null && eventData.button == PointerEventData.InputButton.Left && !IsEditing;
        if (eventData != null) previousDragPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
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
        cameraFocus.x = Mathf.Clamp(cameraFocus.x, -14f, 14f);
        cameraFocus.z = Mathf.Clamp(cameraFocus.z, -14f, 14f);
        ApplyCameraPose();
        MarkCameraDirty();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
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
        if (assignedHero != null) ordered.Add(assignedHero);
        for (int i = 0; i < roster.Count; i++)
        {
            HeroInstance candidate = roster[i];
            if (candidate != null && candidate.isAlive && candidate != assignedHero) ordered.Add(candidate);
        }
        var desired = new HashSet<string>();
        for (int i = 0; i < ordered.Count && desired.Count < 12; i++)
            if (ordered[i] != null && ordered[i].isAlive) desired.Add(ordered[i].instanceId);
        for (int i = residents.Count - 1; i >= 0; i--)
        {
            Resident old = residents[i];
            if (old != null && old.hero != null && desired.Contains(old.hero.instanceId)) continue;
            if (old != null && old.root != null) Destroy(old.root);
            residents.RemoveAt(i);
        }

        int shown = 0;
        for (int i = 0; i < ordered.Count && shown < 12; i++)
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
        if (cameraDirty && Time.unscaledTime >= cameraSaveAt) PersistCamera();
        float delta = Mathf.Min(0.05f, Time.unscaledDeltaTime);
        foreach (Resident resident in residents)
        {
            if (resident.root == null) continue;
            if (resident.motion != null) resident.motion.SetBaseActivity(resident.wait > 0 && resident.state == NexusResidentActivityState.Assigned);
            if (resident.wait > 0f)
            {
                resident.wait -= delta;
                resident.motionState.x = resident.root.transform.localPosition.x;
                resident.motionState.z = resident.root.transform.localPosition.z;
                if (resident.motion != null) resident.motion.Apply(resident.motionState, Time.unscaledTime);
                if (resident.wait <= 0f) ChooseNextDestination(resident);
                continue;
            }

            Vector3 before = resident.root.transform.localPosition;
            Vector3 next = Vector3.MoveTowards(before, resident.destination, resident.speed * delta);
            if (ResidentWouldOverlap(resident, next))
            {
                resident.blockedTime += delta;
                resident.motionState.x = before.x;
                resident.motionState.z = before.z;
                if (resident.motion != null) resident.motion.Apply(resident.motionState, Time.unscaledTime);
                if (resident.blockedTime > 1.8f)
                {
                    // Two residents can occasionally choose opposite sides of the
                    // same narrow door and deadlock. Move only the blocked resident
                    // to the closest free cell; normal UI refreshes never reset valid
                    // positions or interrupt an existing routine.
                    Vector3 recovery;
                    if (TryNearestFreeResidentPosition(resident, before, out recovery))
                    {
                        resident.root.transform.localPosition = recovery;
                        resident.destination = recovery;
                        resident.path.Clear();
                        resident.insideBuilding = resident.enteringBuilding = false;
                        SetResidentVisible(resident, true);
                        resident.wait = 0.25f;
                    }
                    else ChooseNextDestination(resident);
                    resident.blockedTime = 0f;
                }
                continue;
            }
            resident.blockedTime = 0f;
            resident.root.transform.localPosition = next;
            Vector3 movement = resident.root.transform.localPosition - before;
            if (movement.sqrMagnitude > 0.000001f)
                resident.root.transform.localRotation = ProceduralAvatarFactory.RotationForMovement(movement);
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
                if (resident.enteringBuilding)
                {
                    resident.insideBuilding = true;
                    resident.enteringBuilding = false;
                    SetResidentVisible(resident, false);
                }
                if (resident.label != null) resident.label.text = resident.hero.displayName + "\n" + resident.activity;
            }
        }
    }

    void ChooseNextDestination(Resident resident)
    {
        resident.routineStep++;
        int seed = Positive(StableHash(resident.hero.instanceId) + resident.routineStep * 7);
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
        NexusBuildingState building = FindBuildingForRoutine(type, seed);
        if (building == null)
        {
            resident.state = NexusResidentActivityState.Idle;
            resident.activity = "Descansando perto do Núcleo";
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
        resident.enteringBuilding = resident.path.Count > 0 && IsEnclosedBuilding(building.type);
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
                invalid = dx * dx + dz * dz < 0.62f * 0.62f;
            }
            if (invalid)
            {
                int seed = resident.hero == null || resident.hero.visualSeed == 0 ?
                    StableHash(resident.hero == null ? i.ToString() : resident.hero.instanceId) : resident.hero.visualSeed;
                position = SafeResidentSpawn(i, seed, resident);
                resident.root.transform.localPosition = position;
                resident.destination = position;
                resident.path.Clear();
                resident.insideBuilding = resident.enteringBuilding = false;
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
        return type != NexusBuildingType.TrainingGround && type != NexusBuildingType.Garden &&
            type != NexusBuildingType.TowerGate;
    }

    Vector2Int InteractionCell(NexusBuildingState building, int seed)
    {
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building.type);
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
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building.type);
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
        const float minimumDistance = 0.62f;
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
                if (visited.Contains(next) || !WalkableCell(next, radius)) continue;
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
        if (Mathf.Abs(cell.x) > radius || Mathf.Abs(cell.y) > radius ||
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
            default: return "Observando o Centro da Cidade";
        }
    }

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
                i % 2 == 0 ? new Color(0.38f, 0.53f, 0.44f) : new Color(0.25f, 0.36f, 0.31f));
            tile.transform.localRotation = Quaternion.Euler(0, i * 31f, 0);
            if (i % 2 == 0) groundLightRenderers.Add(tile.GetComponent<Renderer>());
            else groundDarkRenderers.Add(tile.GetComponent<Renderer>());
        }
        for (int i = 0; i < 4; i++)
        {
            GameObject rune = Primitive("GroundRune", world.transform, PrimitiveType.Cylinder,
                new Vector3((i - 1.5f) * 3.2f, 0.085f, i % 2 == 0 ? -4.6f : 4.6f),
                new Vector3(0.58f, 0.018f, 0.58f), new Color(0.18f, 0.66f, 0.62f));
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
                new Vector3(direction.magnitude + 0.18f, 1.0f, 0.42f), new Color(0.36f, 0.40f, 0.43f));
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
        if (PresentationPerformance.Enabled && !BuildingPresentationChanged()) return;
        ReleaseBuildingPresentationMaterials();
        int materialStart = materials.Count;
        for (int i = buildingRoot.childCount - 1; i >= 0; i--) Destroy(buildingRoot.GetChild(i).gameObject);
        buildingObjects.Clear();
        StylizedBuildingCount = 0;
        if (currentSave == null || currentSave.nexusBuildings == null) return;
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
                    new Vector3(direction.magnitude, 0.025f, 0.58f), new Color(0.22f, 0.31f, 0.38f));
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
    }

    static bool IsVisualAnnexLink(NexusBuildingType annex, NexusBuildingType candidate)
    {
        if (annex == NexusBuildingType.Refectory)
            return candidate == NexusBuildingType.Inn || candidate == NexusBuildingType.Residence || candidate == NexusBuildingType.Refectory;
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
        NexusBuildingDefinition a = NexusBuildingCatalog.Get(first.type), b = NexusBuildingCatalog.Get(second.type);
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
        Color color = BuildingColor(building.type);
        float levelScale = 1f + (building.level - 1) * 0.08f;
        NexusBuildingDefinition buildingDefinition = NexusBuildingCatalog.Get(building.type);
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
                if (NexusBaseRules.CanPlaceAt(currentSave, state.type, x, z, state.rotationQuarterTurns,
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
        previewValid = NexusBaseRules.CanPlaceAt(currentSave, previewState.type, previewState.gridX, previewState.gridZ,
            previewState.rotationQuarterTurns, moving ? previewState.instanceId : null, out ignored);
        Material ghost = PreviewMaterial(previewValid);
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
        Shader transparent = Shader.Find("Unlit/Transparent");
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
        AnimePostProcess post = cameraObject.AddComponent<AnimePostProcess>();
        post.Configure(new Color(0.30f, 0.82f, 1f), true);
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

    void BuildResidentShadow(Transform parent)
    {
        Primitive("Shadow", parent, PrimitiveType.Cylinder, new Vector3(0, 0.025f, 0),
            new Vector3(0.5f, 0.018f, 0.5f), new Color(0.025f, 0.035f, 0.04f));
    }

    TextMesh BuildLabel(Transform parent, string heroName, string activity)
    {
        GameObject labelObject = new GameObject("ResidentLabel");
        labelObject.layer = worldLayer;
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = new Vector3(0, 2.25f, 0);
        labelObject.transform.localRotation = Quaternion.Euler(35f, 0, 0);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = heroName + "\n" + activity;
        label.anchor = TextAnchor.LowerCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = 48;
        label.characterSize = 0.032f;
        label.color = new Color(0.90f, 0.97f, 1f);
        return label;
    }

    GameObject Primitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.sharedMaterial = Material(color, null, Vector2.one);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return obj;
    }

    GameObject MeshPrimitive(string objectName, Transform parent, Mesh mesh, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
        obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = Material(color, null, Vector2.one);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return obj;
    }

    Mesh GetHipRoofMesh()
    {
        if (hipRoofMesh != null) return hipRoofMesh;
        var vertices = new List<Vector3>
        {
            new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 1), new Vector3(-1, 0, 1),
            new Vector3(0, 1, 0)
        };
        var triangles = new List<int>
        {
            0, 4, 1, 1, 4, 2, 2, 4, 3, 3, 4, 0,
            0, 1, 2, 0, 2, 3
        };
        hipRoofMesh = new Mesh { name = "AnimeHipRoofMesh" };
        hipRoofMesh.SetVertices(vertices);
        hipRoofMesh.SetTriangles(triangles, 0);
        hipRoofMesh.RecalculateNormals();
        hipRoofMesh.RecalculateBounds();
        return hipRoofMesh;
    }

    GameObject GlowPrimitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale,
        Color color, float intensity)
    {
        GameObject obj = Primitive(objectName, parent, type, position, scale, color);
        Renderer renderer = obj.GetComponent<Renderer>();
        Material material = renderer == null ? null : renderer.sharedMaterial;
        if (material != null)
        {
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color);
            if (material.HasProperty("_Emission")) material.SetFloat("_Emission", intensity);
            if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.55f);
        }
        bool floating = objectName.Contains("Orb") || objectName.Contains("Crystal") || objectName.Contains("Rune") || objectName.Contains("Sigil");
        if (floating)
            obj.AddComponent<AnimeWorldMotion>().Configure(0.035f, 0.035f, 14f, StableHash(objectName) * 0.0007f);
        return obj;
    }

    Material Material(Color color, Texture texture, Vector2 textureScale)
    {
        Material material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.18f, 0.22f, 0.34f, 1f));
        if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.Lerp(color, new Color(0.30f, 0.82f, 1f), 0.42f));
        if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.22f);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.012f, 0.020f, 0.045f, 1f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", texture != null ? 0f : 0.011f);
        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", texture != null ? texture : Texture2D.whiteTexture);
            material.SetTextureScale("_MainTex", textureScale);
            if (texture != null)
            {
                if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.48f);
                if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0.12f);
            }
        }
        materials.Add(material);
        return material;
    }

    static Mesh DodecagonMesh(float radius, float depth)
    {
        var vertices = new List<Vector3> { Vector3.zero, Vector3.down * depth };
        var uv = new List<Vector2> { new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f) };
        for (int i = 0; i < 12; i++)
        {
            Vector3 point = RingPoint(radius, i);
            vertices.Add(point);
            uv.Add(new Vector2(point.x / radius * 0.5f + 0.5f, point.z / radius * 0.5f + 0.5f));
        }
        for (int i = 0; i < 12; i++)
        {
            Vector3 point = RingPoint(radius, i) + Vector3.down * depth;
            vertices.Add(point);
            uv.Add(new Vector2((float)i / 12f, 0f));
        }
        var triangles = new List<int>();
        for (int i = 0; i < 12; i++)
        {
            int next = (i + 1) % 12;
            // Top faces must point upward toward the elevated camera; the
            // previous winding generated downward normals and could cull them.
            triangles.Add(0); triangles.Add(2 + next); triangles.Add(2 + i);
            triangles.Add(1); triangles.Add(14 + i); triangles.Add(14 + next);
            triangles.Add(2 + i); triangles.Add(14 + i); triangles.Add(2 + next);
            triangles.Add(2 + next); triangles.Add(14 + i); triangles.Add(14 + next);
        }
        var mesh = new Mesh { name = "NexusDodecagonMesh" };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Vector3 RingPoint(float radius, int index)
    {
        float angle = (index * 30f + 15f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
    }

    static int StableHash(string value)
    {
        unchecked
        {
            int hash = 23;
            if (!string.IsNullOrEmpty(value)) foreach (char character in value) hash = hash * 31 + character;
            return hash;
        }
    }

    static int Positive(int value) => value == int.MinValue ? int.MaxValue : Math.Abs(value);

    void ClearResidents()
    {
        foreach (Resident resident in residents)
            if (resident.root != null) Destroy(resident.root);
        residents.Clear();
    }

    void OnDestroy()
    {
        ClearResidents();
        if (target != null && target.texture == renderTexture) target.texture = null;
        if (worldCamera != null) worldCamera.targetTexture = null;
        if (renderTexture != null) { renderTexture.Release(); Destroy(renderTexture); }
        if (world != null) Destroy(world);
        if (hipRoofMesh != null) Destroy(hipRoofMesh);
        foreach (Material material in materials) if (material != null) Destroy(material);
        materials.Clear();
    }
}
