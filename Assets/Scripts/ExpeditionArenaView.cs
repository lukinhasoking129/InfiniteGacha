using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// A small 3D arena rendered into the UI; all gameplay comes from MissionSimulation.
public sealed partial class ExpeditionArenaView : MonoBehaviour
{
    sealed class Actor
    {
        public GameObject root, avatar, marker, cameraFocusIndicator, attackSlash;
        public ProceduralAvatarMotion motion;
        public ModularCharacterView modular;
        public bool mounted, numberEnemy;
        public float nextLabelUpdate;
        public Text label;
        public RectTransform vitals;
        public Image healthFill, manaFill, energyFill;
        public CombatHealthReadout healthReadout;
        public CombatResourceReadout manaReadout,energyReadout;
        public Vector3 displayVelocity;
        public bool positionReady;
        public int weaponVisualState;
        public Renderer[] flashRenderers;
        public float[] baseGlow;
        public float flashUntil;
        public bool wasFlashing;
    }
    ExpeditionController controller;
    Font font;
    GameObject screen, world, floorSurface, floorArtworkSurface, objectiveMarker;
    Transform objectiveRoot;
    TacticalNavMeshRuntime tacticalNavMesh;
    Camera arenaCamera;
    RenderTexture texture;
    Texture2D activeFloorTexture;
    Shader shader;
    RawImage image, battlefieldBackdrop;
    Text heading, status, team, skillText, pauseText, resultText, returnCaption, cameraCaption, controlCaption, focusCaption;
    GameObject briefingPanel;
    Text briefingText;
    Button attackButton, skillButton, pauseButton, retreatButton, returnButton, cameraButton, rotateButton, controlButton, formationButton;
    Button previousFocusButton, nextFocusButton, intelToggleButton, enemyIdentityButton;
    readonly List<Button> orderButtons = new List<Button>();
    readonly Dictionary<string, Actor> actors = new Dictionary<string, Actor>();
    readonly List<Material> materials = new List<Material>();
    readonly List<Texture2D> generatedTextures = new List<Texture2D>();
    readonly Dictionary<Color, Material> surfaceMaterials = new Dictionary<Color, Material>();
    readonly Dictionary<Vector4, Material> glowMaterials = new Dictionary<Vector4, Material>();
    readonly HashSet<string> visibleActorIds = new HashSet<string>();
    readonly List<string> removedActorIds = new List<string>();
    readonly StringBuilder teamBuilder = new StringBuilder(1024);
    float nextHudUpdate;
    bool lastHudPaused;
    MissionPhase lastHudPhase;
    string floorTextureStatus = "não criada";
    Vector3 smoothedCameraFocus;
    bool cameraFocusReady;
    string cameraFocusHeroId;
    float cameraYaw, cameraPitch = 49f, cameraZoom = 1f;
    int lastSavedQuarterTurns;
    int guaranteedGroundTileCount;
    bool intelExpanded;
    bool showEnemyIdentity;
    int objectiveStageShown = -1;
    MissionObjectiveType objectiveTypeShown;
    Vector3 objectiveMarkerScale;
    MissionRun current;
    int worldLayer;
    public bool Visible => screen != null && screen.activeSelf;
    public bool FloorBackdropReady => battlefieldBackdrop != null && battlefieldBackdrop.texture != null && floorSurface != null;
    public bool GuaranteedGroundReady => floorSurface != null && floorSurface.GetComponent<Renderer>() != null &&
        floorSurface.GetComponent<Renderer>().sharedMaterial != null &&
        floorArtworkSurface != null && floorArtworkSurface.GetComponent<Renderer>() != null &&
        floorArtworkSurface.GetComponent<Renderer>().sharedMaterial != null &&
        floorArtworkSurface.GetComponent<Renderer>().sharedMaterial.mainTexture != null && guaranteedGroundTileCount >= 12;
    public bool GroundArtApplied => activeFloorTexture != null && floorArtworkSurface != null &&
        floorArtworkSurface.GetComponent<Renderer>() != null && floorArtworkSurface.GetComponent<Renderer>().sharedMaterial != null &&
        floorArtworkSurface.GetComponent<Renderer>().sharedMaterial.mainTexture == activeFloorTexture;
    public bool GroundUsesRepeatedUvGrid => floorArtworkSurface != null && floorArtworkSurface.GetComponent<MeshFilter>() != null &&
        floorArtworkSurface.GetComponent<MeshFilter>().sharedMesh != null && floorArtworkSurface.GetComponent<MeshFilter>().sharedMesh.vertexCount > 16 &&
        floorArtworkSurface.GetComponent<MeshFilter>().sharedMesh.uv != null && floorArtworkSurface.GetComponent<MeshFilter>().sharedMesh.uv.Length ==
        floorArtworkSurface.GetComponent<MeshFilter>().sharedMesh.vertexCount;
    public bool TacticalNavigationReady => current != null && (!current.openWorld || tacticalNavMesh != null && tacticalNavMesh.Ready);
    public int TacticalNavigationProbeCorners => tacticalNavMesh == null ? 0 : tacticalNavMesh.LastProbeCornerCount;
    public bool TacticalAvoidanceVerified => tacticalNavMesh != null && tacticalNavMesh.AvoidanceProbeSucceeded;
    public bool FreeCombatCameraReady => arenaCamera != null && image != null;
    public string FocusedHeroId => cameraFocusHeroId;
    public float CameraYaw => cameraYaw;
    public float CameraPitch => cameraPitch;
    public float CameraZoom => cameraZoom;
    public float LastCaptureVisualRange { get; private set; }

#if UNITY_EDITOR
    public bool CaptureFrame(string path)
    {
        if (texture == null || !texture.IsCreated() || string.IsNullOrEmpty(path)) return false;
        RenderTexture previous = RenderTexture.active;
        var frame = new Texture2D(texture.width, texture.height, TextureFormat.RGB24, false);
        try
        {
            RenderTexture.active = texture;
            WorldTextureReadback.Into(texture,frame);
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

    public string Describe() => $"Arena: aberta={Visible}, imagem={image?.rectTransform.rect}, textura={texture != null && texture.IsCreated()}, câmera={arenaCamera != null}, foco={cameraFocusHeroId}, órbita={cameraYaw:0}/{cameraPitch:0}, zoom={cameraZoom:0.00}, atores={actors.Count}, shader={shader?.name}, fundoPiso={FloorBackdropReady}, chãoGarantido={GuaranteedGroundReady}, arteAplicada={GroundArtApplied}, piso={floorTextureStatus}\n";

    public void Initialize(ExpeditionController service, Canvas canvas, Font uiFont)
    {
        controller = service;
        font = uiFont;
        RectTransform root = Rect("ExpeditionScreen", canvas.transform, 0, 0, 1, 1);
        root.gameObject.AddComponent<SafeAreaInset>();
        screen = root.gameObject;
        root.gameObject.AddComponent<Image>().color = new Color(0.015f, 0.024f, 0.042f, 1);
        Canvas overlay = root.gameObject.AddComponent<Canvas>();
        overlay.overrideSorting = true;
        overlay.sortingOrder = 300;
        root.gameObject.AddComponent<GraphicRaycaster>();
        heading = Label(root, "Heading", "TORRE INFINITA", 0.025f, 0.92f, 0.72f, 0.99f, 20);
        heading.color = new Color(0.80f, 0.94f, 1f);
        heading.resizeTextForBestFit = true; heading.resizeTextMinSize = 11; heading.resizeTextMaxSize = 20;
        Image missionHeader = Rect("MissionHeaderPanel", root, 0.018f, 0.91f, 0.73f, 0.992f).gameObject.AddComponent<Image>();
        missionHeader.color = new Color(0.008f, 0.020f, 0.050f, 0.985f);
        missionHeader.transform.SetSiblingIndex(heading.transform.GetSiblingIndex());
        heading.transform.SetAsLastSibling();
        Image headingAccent = Rect("HeadingAccent", root, 0.025f, 0.912f, 0.72f, 0.918f).gameObject.AddComponent<Image>();
        headingAccent.color = new Color(0.12f, 0.72f, 0.88f, 0.85f);
        RectTransform stage = Rect("ArenaViewport", root, 0.005f, 0.005f, 0.995f, 0.995f);
        stage.gameObject.AddComponent<Image>().color = new Color(0.035f, 0.075f, 0.095f, 1f);
        Outline stageOutline = stage.gameObject.AddComponent<Outline>();
        stageOutline.effectColor = new Color(0.13f, 0.64f, 0.82f, 0.32f);
        stageOutline.effectDistance = new Vector2(1f, -1f);
        battlefieldBackdrop = Rect("BattlefieldBackdrop", stage, 0, 0, 1, 1).gameObject.AddComponent<RawImage>();
        battlefieldBackdrop.color = Color.white;
        battlefieldBackdrop.raycastTarget = false;
        var backdropAspect = battlefieldBackdrop.gameObject.AddComponent<AspectRatioFitter>();
        backdropAspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        backdropAspect.aspectRatio = 1.6f;
        image = Rect("ArenaImage", stage, 0, 0, 1, 1).gameObject.AddComponent<RawImage>();
        image.color = Color.white;
        var aspect = image.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        aspect.aspectRatio = 1.6f;
        image.gameObject.AddComponent<RectMask2D>();
        image.gameObject.AddComponent<ArenaTargetInput>().owner = this;
        Image intelPanel = Rect("TacticalIntelPanel", root, 0.775f, 0.205f, 0.992f, 0.915f).gameObject.AddComponent<Image>();
        intelPanel.color = new Color(0.008f, 0.018f, 0.045f, 0.995f);
        Outline intelOutline = intelPanel.gameObject.AddComponent<Outline>();
        intelOutline.effectColor = new Color(0.17f, 0.52f, 0.72f, 0.70f);
        intelOutline.effectDistance = new Vector2(1.5f, -1.5f);
        Image squadCard = Rect("SquadStatusPanel", root, 0.782f, 0.375f, 0.985f, 0.535f).gameObject.AddComponent<Image>();
        squadCard.color = new Color(0.018f, 0.045f, 0.085f, 0.98f);
        Text squadHeading = Label(root, "SquadHeading", GameText.Get("combat.vitals.heading"), 0.792f, 0.545f, 0.975f, 0.57f, 12);
        squadHeading.color = new Color(0.42f, 0.90f, 1f);
        team = Label(root, "Team", "", 0.792f, 0.382f, 0.975f, 0.543f, 11);
        team.alignment = TextAnchor.UpperLeft;
        team.resizeTextForBestFit = true; team.resizeTextMinSize = 9; team.resizeTextMaxSize = 11;
        BuildCompactRoster(squadCard);
        Image intelCard = Rect("ObjectiveIntelPanel", root, 0.782f, 0.215f, 0.985f, 0.365f).gameObject.AddComponent<Image>();
        intelCard.color = new Color(0.018f, 0.030f, 0.070f, 0.98f);
        resultText = Label(root, "Result", "", 0.792f, 0.225f, 0.975f, 0.355f, 12);
        resultText.resizeTextForBestFit = true; resultText.resizeTextMinSize = 9; resultText.resizeTextMaxSize = 12;
        Image commandDock = Rect("CommandDockPanel", root, 0.018f, 0.012f, 0.772f, 0.215f).gameObject.AddComponent<Image>();
        commandDock.color = new Color(0.008f, 0.018f, 0.045f, 0.985f);
        Image statusPanel = Rect("MissionStatusPanel", root, 0.018f, 0.135f, 0.765f, 0.21f).gameObject.AddComponent<Image>();
        statusPanel.color = new Color(0.02f, 0.05f, 0.09f, 0.92f);
        status = Label(root, "Status", "", 0.026f, 0.142f, 0.757f, 0.203f, 12);
        status.color = new Color(0.76f, 0.94f, 0.96f);
        Image controlsPanel = Rect("CombatControlsPanel", root, 0.018f, 0.095f, 0.765f, 0.135f).gameObject.AddComponent<Image>();
        controlsPanel.color = new Color(0.015f, 0.032f, 0.060f, 0.95f);
        Text controlsHint = Label(root, "Controls", "WASD mover  •  Espaço/E agir  •  botão direito orbita  •  roda aproxima  •  Tab troca foco", 0.026f, 0.097f, 0.757f, 0.133f, 11);
        if (GameInput.TouchMode) controlsHint.text = GameText.Get("combat.mobile.controls");
        attackButton = Button(root, "Attack", "ATACAR [ESPAÇO]", 0.025f, 0.025f, 0.19f, 0.09f, controller.QueueAttack);
        skillButton = Button(root, "Skill", "HABILIDADE [E]", 0.20f, 0.025f, 0.365f, 0.09f, controller.QueueSkill);
        skillText = skillButton.GetComponentInChildren<Text>();
        Label(root, "SkillHint", "", 0.025f, 0.002f, 0.72f, 0.024f, 10);
        orderButtons.Add(Button(root, "PreviousOrder", "◀ ORDEM", 0.375f, 0.025f, 0.49f, 0.09f, () => controller.CycleOrder(-1)));
        formationButton = Button(root, "Formation", "G FORMAÇÃO", 0.50f, 0.025f, 0.635f, 0.09f, controller.CycleFormation);
        orderButtons.Add(Button(root, "NextOrder", "ORDEM ▶", 0.645f, 0.025f, 0.765f, 0.09f, () => controller.CycleOrder(1)));
        pauseButton = Button(root, "Pause", "COMEÇAR", 0.785f, 0.92f, 0.982f, 0.985f, controller.TogglePause);
        pauseText = pauseButton.GetComponentInChildren<Text>();
        retreatButton = Button(root, "Retreat", "RETIRAR", 0.887f, 0.92f, 0.982f, 0.985f, controller.Retreat);
        cameraButton = Button(root, "CameraMode", "C CÂMERA", 0.785f, 0.845f, 0.88f, 0.91f, controller.ToggleCameraMode);
        cameraCaption = cameraButton.GetComponentInChildren<Text>();
        rotateButton = Button(root, "RotateCamera", "R GIRAR", 0.887f, 0.845f, 0.982f, 0.91f, controller.RotateCamera);
        previousFocusButton = Button(root, "PreviousCameraFocus", "◀", 0.785f, 0.77f, 0.83f, 0.835f, () => CycleCameraFocus(-1));
        focusCaption = Label(root, "CameraFocus", "FOCO", 0.835f, 0.77f, 0.935f, 0.835f, 11);
        focusCaption.alignment = TextAnchor.MiddleCenter;
        focusCaption.resizeTextForBestFit = true; focusCaption.resizeTextMinSize = 8; focusCaption.resizeTextMaxSize = 11;
        nextFocusButton = Button(root, "NextCameraFocus", "▶", 0.94f, 0.77f, 0.982f, 0.835f, () => CycleCameraFocus(1));
        controlButton = Button(root, "ControlMode", "T CONTROLE", 0.785f, 0.695f, 0.982f, 0.76f, controller.ToggleControlMode);
        controlCaption = controlButton.GetComponentInChildren<Text>();
        enemyIdentityButton = Button(root, "EnemyIdentity", "INIMIGOS: OCULTOS", 0.785f, 0.635f, 0.982f, 0.69f, ToggleEnemyIdentity);
        intelToggleButton = Button(root, "IntelToggle", "ABRIR INTEL", 0.785f, 0.575f, 0.982f, 0.63f, ToggleIntel);
        SummonResultsView.Stretch(team.rectTransform, new Vector2(0.792f, 0.382f), new Vector2(0.975f, 0.543f));
        returnButton = Button(root, "Return", "RECEBER E VOLTAR", 0.745f, 0.13f, 0.98f, 0.21f, controller.ReturnToNexus);
        returnCaption = returnButton.GetComponentInChildren<Text>();
        BuildBriefingOverlay(root);
        BuildMobileControls(root);
        BuildTowerHudRemake(root);
        BuildCombatHud(root);
        missionHeader.transform.SetAsLastSibling();
        heading.transform.SetAsLastSibling();
        headingAccent.transform.SetAsLastSibling();
        screen.SetActive(false);
    }

    void BuildBriefingOverlay(RectTransform root)
    {
        RectTransform panel = Rect("MissionBriefingPopup", root, 0.24f, 0.26f, 0.76f, 0.74f);
        briefingPanel = panel.gameObject;
        Image background = briefingPanel.AddComponent<Image>();
        background.color = new Color(0.018f, 0.028f, 0.052f, 0.985f);
        Outline outline = briefingPanel.AddComponent<Outline>();
        outline.effectColor = new Color(0.18f, 0.78f, 0.94f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);
        Text title = Label(panel, "Title", GameText.Get("mission.briefing.title"), 0.06f, 0.84f, 0.94f, 0.96f, 20);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.60f, 0.93f, 1f);
        briefingText = Label(panel, "Briefing", "", 0.08f, 0.23f, 0.92f, 0.81f, 17);
        briefingText.alignment = TextAnchor.UpperLeft;
        briefingText.resizeTextForBestFit = true;
        briefingText.resizeTextMinSize = 11;
        briefingText.resizeTextMaxSize = 17;
        briefingMoreButton = Button(panel, "More", GameText.Get("ui.more"), 0.08f, 0.065f, 0.38f, 0.18f, () =>
        {
            briefingExpanded = !briefingExpanded;
            RefreshBriefing(current);
        });
        Button(panel, "Enter", "ENTRAR NO ANDAR", 0.43f, 0.065f, 0.92f, 0.18f, AcceptBriefing);
        briefingPanel.SetActive(false);
    }

    void AcceptBriefing()
    {
        controller.AcceptBriefing();
        if (briefingPanel != null) briefingPanel.SetActive(false);
    }

    public void Open(MissionRun run, bool initiallyPaused = false)
    {
        current = run;
        ReleaseWorld();
        worldLayer = LayerMask.NameToLayer("PreviewUI");
        if (worldLayer < 0) worldLayer = 0;
        shader = GameRenderPipeline.Toon;
        if (shader == null) shader = Resources.Load<Shader>("ArenaFlat");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        world = new GameObject("ExpeditionWorld");
        world.transform.position = new Vector3(1000, 0, 1000);
        world.layer = worldLayer;
        Color fieldColor = BattlefieldColor(run.battlefield);
        Color roomColor = Color.Lerp(fieldColor, RoomColor(run.currentRoomType), run.currentRoomType == TowerRoomType.Boss ? 0.55f : 0.18f);
        string requestedTexture = BattlefieldRules.TextureResourcePath(run.battlefield);
        Texture2D sourceArtwork = Resources.Load<Texture2D>(requestedTexture);
        if (run.battlefield == BattlefieldType.Forest || run.battlefield == BattlefieldType.OpenPlains)
        {
            Texture2D paintedForest = Resources.Load<Texture2D>("Textures/Biomes/ForestPainterlyP22");
            if (paintedForest != null) sourceArtwork = paintedForest;
        }
        else if (run.battlefield == BattlefieldType.Swamp)
        {
            Texture2D paintedSwamp = Resources.Load<Texture2D>("Textures/Biomes/SwampPainterlyP22");
            if (paintedSwamp != null) sourceArtwork = paintedSwamp;
        }
        bool proceduralFallback = sourceArtwork == null;
        Texture2D floorTexture = sourceArtwork;
        if (floorTexture == null)
        {
            floorTexture = BuildSeamlessBiomeTile(run.battlefield, fieldColor, run.seed);
            generatedTextures.Add(floorTexture);
        }
        activeFloorTexture = floorTexture;
        activeFloorTexture.wrapMode = TextureWrapMode.Repeat;
        activeFloorTexture.filterMode = FilterMode.Trilinear;
        activeFloorTexture.anisoLevel = 8;
        // Keep the same texture underneath the render target as a defensive
        // fallback, while the actual terrain now renders it in 3D.
        battlefieldBackdrop.texture = floorTexture;
        battlefieldBackdrop.color = Color.Lerp(Color.white, fieldColor, 0.12f);
	        battlefieldBackdrop.uvRect = new Rect(0, 0, Mathf.Max(1f, MissionSimulation.MapHalfWidth(run) / 5f),
	            Mathf.Max(1f, MissionSimulation.MapHalfDepth(run) / 5f));
        floorTextureStatus = requestedTexture + (proceduralFallback ? " ausente; fallback procedural" : " carregada; repetição contínua a cada 3,5 m") +
            ", fundo UI vinculado=" + (battlefieldBackdrop.texture != null);
        // Use an opaque slab instead of relying on a one-sided Plane. Some
        // graphics backends culled or failed to shade that runtime Plane,
        // leaving only the guide lines over a black clear color.
        floorSurface = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floorSurface.name = "GuaranteedBattleFloor";
        floorSurface.layer = worldLayer;
        floorSurface.transform.SetParent(world.transform, false);
        // The solid collider/navmesh slab stays well below the visual sheet.
        // Keeping both surfaces near Y=0 caused severe D3D z-fighting at the
        // long, oblique tactical-camera distances used by the continuous map.
        floorSurface.transform.localPosition = new Vector3(0, -0.50f, 0);
        float halfWidth = MissionSimulation.MapHalfWidth(run);
        float halfDepth = MissionSimulation.MapHalfDepth(run);
        floorSurface.transform.localScale = new Vector3(halfWidth * 2f + 2f, 0.30f, halfDepth * 2f + 2f);
        // Keep physics and navigation on the solid slab. Its visual material
        // is intentionally texture-free: imported artwork is rendered by a
        // dedicated, upward-facing mesh below, with explicit UVs/normals.
        // This avoids the platform-dependent cube-face UV path that sampled
        // black on D3D RenderTextures even though the material was populated.
        Color terrainTint = Color.Lerp(Color.white, fieldColor, 0.08f);
        Material floorMaterial = FlatMaterial(Color.Lerp(fieldColor, Color.white, 0.18f));
        floorSurface.GetComponent<Renderer>().sharedMaterial = floorMaterial;
        Collider floorCollider = floorSurface.GetComponent<Collider>();
        if (!run.openWorld && floorCollider != null) Destroy(floorCollider);
        // Continue the same tiled soil into the scenery instead of surrounding
        // the playable map with a huge, flat, untextured color rectangle.
        float landscapeScale = run.openWorld ? 1.8f : 1f;
        floorArtworkSurface = BuildFloorArtworkSurface((halfWidth + 1f) * landscapeScale,
            (halfDepth + 1f) * landscapeScale, activeFloorTexture, terrainTint);
        floorTextureStatus += ", arte aplicada na malha 3D=" + GroundArtApplied;
        BuildGuaranteedGroundPattern(run, fieldColor);
        if (run.openWorld) BuildDistantWorld(run, fieldColor, floorTexture);
        else
        {
            // Legacy tutorial arenas retain a readable enclosure. Continuous
            // floors instead blend into a decorative landscape beyond the
            // walkable NavMesh, avoiding the boxed-board appearance.
            for (int side = -1; side <= 1; side += 2)
                ObstaclePrimitive("BoundaryWall", PrimitiveType.Cube, new Vector3(side * (halfWidth + 0.65f), 0.45f, 0),
                    new Vector3(0.55f, 0.9f, halfDepth * 2f + 2f), new Color(0.32f, 0.37f, 0.40f));
            for (int side = -1; side <= 1; side += 2)
                ObstaclePrimitive("BoundaryWall", PrimitiveType.Cube, new Vector3(0, 0.45f, side * (halfDepth + 0.65f)),
                    new Vector3(halfWidth * 2f + 2f, 0.9f, 0.55f), new Color(0.32f, 0.37f, 0.40f));
        }
        if (run.openWorld) BuildWorldRoutes(run, roomColor);
        else for (int z = -6; z <= 6; z += 3)
            Primitive("FloorLine", world.transform, PrimitiveType.Cube, new Vector3(0, -0.035f, z), new Vector3(22, 0.02f, 0.035f), new Color(0.18f, 0.29f, 0.32f));
        // Room-colored landmarks make combat and boss arenas immediately distinct.
        float stageX = run.openWorld ? run.stageCenterX : 0f;
        float stageZ = run.openWorld ? run.stageCenterZ : 0f;
        for (int x = -8; x <= 8; x += 16)
            Primitive("RoomPillar", world.transform, PrimitiveType.Cylinder, new Vector3(stageX + x, 0.65f, stageZ + 5.8f),
                new Vector3(run.currentRoomType == TowerRoomType.Boss ? 1.2f : 0.75f, 0.65f, run.currentRoomType == TowerRoomType.Boss ? 1.2f : 0.75f),
                Color.Lerp(roomColor, Color.white, 0.28f));
        BuildRoomLandmarks(run, roomColor);
        BuildObjectiveLandmark(run, roomColor);
        BuildBattlefieldLandmarks(run, fieldColor);
        BuildWeatherAtmosphere(run);
        if (run.openWorld)
        {
            tacticalNavMesh = world.AddComponent<TacticalNavMeshRuntime>();
            tacticalNavMesh.Build(run, worldLayer);
            floorTextureStatus += ", NavMesh=" + tacticalNavMesh.Ready + ", rota de prova=" + tacticalNavMesh.LastProbeCornerCount + " vértices";
        }
        GameObject cameraObject = new GameObject("ExpeditionCamera");
        cameraObject.transform.SetParent(world.transform, false);
        cameraObject.transform.localPosition = new Vector3(0, 20, -16);
        cameraObject.transform.LookAt(world.transform.position);
        arenaCamera = cameraObject.AddComponent<Camera>();
        arenaCamera.orthographic = true;
        arenaCamera.orthographicSize = run.openWorld ? 9.2f : 9.4f;
        arenaCamera.nearClipPlane = 0.1f;
        arenaCamera.farClipPlane = 120;
        arenaCamera.clearFlags = CameraClearFlags.SolidColor;
        // The render target itself is opaque, so a platform-specific alpha
        // composition failure can never turn the battlefield black again.
        arenaCamera.backgroundColor = Color.Lerp(fieldColor, roomColor, 0.22f);
        if (run.timeOfDay == MissionTimeOfDay.Night) arenaCamera.backgroundColor = Color.Lerp(arenaCamera.backgroundColor, new Color(0.02f, 0.04f, 0.12f), 0.62f);
        else if (run.timeOfDay == MissionTimeOfDay.Dawn) arenaCamera.backgroundColor = Color.Lerp(arenaCamera.backgroundColor, new Color(0.95f, 0.44f, 0.30f), 0.20f);
        else if (run.timeOfDay == MissionTimeOfDay.Dusk) arenaCamera.backgroundColor = Color.Lerp(arenaCamera.backgroundColor, new Color(0.36f, 0.16f, 0.46f), 0.30f);
        arenaCamera.backgroundColor = new Color(arenaCamera.backgroundColor.r,
            arenaCamera.backgroundColor.g, arenaCamera.backgroundColor.b, 1f);
        arenaCamera.cullingMask = 1 << worldLayer;
        arenaCamera.allowHDR = WorldRenderTarget.Hdr;
        arenaCamera.allowMSAA = true;
        GameRenderPipeline.ConfigureWorldCamera(arenaCamera, true);
        GameLightingRig.Attach(arenaCamera,world.transform,WorldLightPreset.Mission(run));
        if (!GameRenderPipeline.IsUrp)
        {
            AnimePostProcess post = cameraObject.AddComponent<AnimePostProcess>();
            post.Configure(Color.Lerp(fieldColor, roomColor, 0.35f), false);
        }
        texture = WorldRenderTarget.Create(1024,640,"ExpeditionArenaRT");
        arenaCamera.targetTexture = texture;
        image.texture = texture;
        // Grade only the world's render target, never the floating HUD/cards.
        // The full lighting/skybox pass remains a separate art integration.
        image.color = run.timeOfDay == MissionTimeOfDay.Night ? new Color(.53f, .65f, .91f, 1f) :
            run.timeOfDay == MissionTimeOfDay.Dawn ? new Color(1f, .90f, .82f, 1f) :
            run.timeOfDay == MissionTimeOfDay.Dusk ? new Color(.90f, .76f, .92f, 1f) : Color.white;
        if (run.weather == MissionWeather.Rain || run.weather == MissionWeather.Storm)
            image.color *= new Color(.84f, .90f, .97f, 1f);
        if (!WorldRenderTarget.BaselineComparison && GameRenderPipeline.IsUrp) image.color = Color.white;
        GameSaveData cameraSave = GameSaveService.Current;
        lastSavedQuarterTurns = cameraSave.isometricCameraQuarterTurns;
        cameraYaw = lastSavedQuarterTurns * 90f;
        cameraPitch = cameraSave.combatCameraMode == CombatCameraMode.ThirdPerson ? 28f : 49f;
        cameraZoom = 1f;
        cameraFocusHeroId = MissionSimulation.Controlled(run)?.id ?? run.heroes.Find(hero => hero.hp > 0)?.id;
        cameraFocusReady = false;
        screen.SetActive(true);
        RefreshArenaViewport();
        StaticSceneryBatch.Combine(world.transform, objectiveRoot);
        nextHudUpdate = 0;
        screen.transform.SetAsLastSibling();
        bool showBriefing = run != null && !run.briefingAcknowledged && !string.IsNullOrWhiteSpace(run.knownInformation);
        if (briefingPanel != null)
        {
            briefingPanel.SetActive(showBriefing);
            if (showBriefing)
            {
                briefingExpanded = false;
                RefreshBriefing(run);
                briefingPanel.transform.SetAsLastSibling();
            }
        }
        RenderState(run, initiallyPaused);
    }

    public void RenderState(MissionRun run, bool paused)
    {
        current = run;
        if (combatHud == null) RefreshMobileControls();
        bool replay = controller.IsReplayPlayback;
        bool active = run.phase == MissionPhase.Active && !run.choosingRoute && !run.awaitingRoomChoice &&
            !(replay && controller.ReplayFinished);
        bool needsBriefing = active && !run.briefingAcknowledged && !string.IsNullOrWhiteSpace(run.knownInformation);
        if (needsBriefing && briefingPanel != null && !briefingPanel.activeSelf)
        {
            controller.PauseForBriefing();
            briefingExpanded = false;
            RefreshBriefing(run);
            briefingPanel.SetActive(true);
            briefingPanel.transform.SetAsLastSibling();
        }
        if (!TowerChoicePopup.BlocksInput && active && controller.AutomaticControl && GameInput.Pressed(GameAction.FocusNext))
            CycleCameraFocus(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1);
        if (combatHud == null && (!PresentationPerformance.Enabled || Time.unscaledTime >= nextHudUpdate ||
            lastHudPaused != paused || lastHudPhase != run.phase))
        {
        nextHudUpdate = Time.unscaledTime + .1f;
        lastHudPaused = paused; lastHudPhase = run.phase;
        string encounterProgress = run.openWorld ? MissionObjectiveRules.Name(run.objectiveType) +
            $"  •  FASE {run.objectiveStage + 1}/{Mathf.Max(1, run.objectiveStageCount)}" :
            run.objectiveType == MissionObjectiveType.Elimination ? $"ONDA {run.wave}/{run.totalWaves}" : MissionObjectiveRules.Name(run.objectiveType);
        string location = run.isExplorationDungeon ? "DUNGEON DE EXPLORAÇÃO  •  MARCO " + run.explorationMilestoneFloor + "  •  " + DailyDungeonRules.MaterialText(run) :
            run.isDailyDungeon ? DailyDungeonRules.DungeonName(run.dailyDungeonType, run.dailyDungeonDifficulty) + "  •  " + DailyDungeonRules.MaterialText(run) :
            run.isDailyMission ? "MISSÃO DIÁRIA  •  CONTRATO DO DIA" : run.openWorld ? $"ANDAR {run.floor}/100  •  MAPA CONTÍNUO  •  SETOR {run.objectiveStage + 1}/{Mathf.Max(1, run.objectiveStageCount)}" :
            $"ANDAR {run.floor}/100  •  {TowerRules.RoomName(run.currentRoomType)}";
        heading.text = (replay ? "REPLAY  •  " : "") + (run.isFtuePrologue ? GameText.Get("prologue77.entry.title") : run.isTutorial ? "TUTORIAL  •  PRIMEIRO COMBATE" : run.isTutorialFirstFloor ?
            "TUTORIAL  •  ANDAR 1/100" : location) +
            $"  •  {BattlefieldRules.Name(run.battlefield)}  •  {encounterProgress}" +
            (paused && active ? "  •  PAUSADO" : "");
        pauseText.text = paused ? "CONTINUAR" : "PAUSAR";
        pauseButton.gameObject.SetActive(active);
        GameSaveData save = GameSaveService.Current;
        bool testExit = save != null && save.testMode;
        bool voluntaryExit = DailyDungeonRules.AllowsVoluntaryExit(run);
        retreatButton.gameObject.SetActive(active && (replay || voluntaryExit || testExit));
        if (GameInput.TouchMode)
        {
            SummonResultsView.Stretch(pauseButton.transform as RectTransform,
                new Vector2(0.82f, 0.91f), new Vector2(0.98f, 0.99f));
            SummonResultsView.Stretch(retreatButton.transform as RectTransform,
                new Vector2(0.82f, 0.81f), new Vector2(0.98f, 0.90f));
        }
        else SummonResultsView.Stretch(pauseButton.transform as RectTransform,
            new Vector2(0.785f, 0.92f), new Vector2(active && (replay || voluntaryExit || testExit) ? 0.88f : 0.982f, 0.985f));
        if (active && (replay || voluntaryExit || testExit))
            retreatButton.GetComponentInChildren<Text>().text = replay ? "ENCERRAR REPLAY" : voluntaryExit ? "SAIR DA DUNGEON" : "TESTE • SAIR DA MISSÃO";
        returnButton.gameObject.SetActive(!active);
        returnCaption.text = replay ? "SAIR DO REPLAY" : run.phase == MissionPhase.Victory ? (DailyDungeonRules.IsGathering(run) ? "RECEBER COLETA" : run.isDailyMission ? "CONCLUIR CONTRATO" : run.isTutorial ? "CONCLUIR PRÓLOGO" : "CONCLUIR ANDAR") : "VOLTAR À BASE";
        bool automatic = controller.AutomaticControl;
        EnsureCameraFocus(run, automatic);
        cameraCaption.text = save.combatCameraMode == CombatCameraMode.Isometric ? "C ISOMÉTRICA" : "C 3ª PESSOA";
        controlCaption.text = replay ? (automatic ? "REPLAY • IA GRAVADA" : "REPLAY • COMANDOS GRAVADOS") :
            automatic ? "T COMBATE AUTOMÁTICO" : "T CONTROLAR LÍDER";
        controlButton.interactable = active && !replay;
        CombatUnit cameraFocus = FocusedHero(run);
        focusCaption.text = cameraFocus == null ? "SEM FOCO" : "FOCO\n" + CompactLabel(cameraFocus.name, 0, false);
        previousFocusButton.interactable = nextFocusButton.interactable = active && automatic && AliveHeroCount(run) > 1;
        rotateButton.interactable = active;
        attackButton.interactable = active && !paused && !automatic && !replay;
        CombatUnit leader = MissionSimulation.Controlled(run);
        float skillManaCost = leader != null && leader.abilityResource == SkillResourceType.Mana ? Mathf.Max(1, leader.abilityManaCost) : 0f;
        skillButton.interactable = active && !paused && !automatic && !replay && leader != null && leader.hasAbility && leader.skillCooldown <= 0 &&
            leader.mana >= skillManaCost && leader.energy >= 10f;
        skillText.text = leader == null || !leader.hasAbility ? "SEM HABILIDADE" :
            leader.energy < 10f ? $"ENERGIA {leader.energy:0}/{leader.maxEnergy:0}" :
            leader.mana < skillManaCost ? $"MANA {leader.mana:0}/{leader.maxMana:0}" :
            leader.skillCooldown > 0 ? $"HABILIDADE  {leader.skillCooldown:0.0}s" :
            leader.abilityResource == SkillResourceType.Mana ? $"HABILIDADE [E] • {skillManaCost:0} MP" : "HABILIDADE [E] • RECARGA";
        screen.transform.Find("SkillHint").GetComponent<Text>().text = leader != null ?
            (automatic ? "IA controlando " : "Controlando ") + leader.name + "  •  " + MissionSimulation.SkillName(leader) : "Equipe abatida";
        status.text = MissionObjectiveRules.Status(run) + " • FORMAÇÃO " + MissionSimulation.FormationName(run.formation) +
            (TowerChallengeRules.IsFloor20(run) ? " • " + GameText.Get("tower58.navigation") :
                run.openWorld ? " • NAVMESH " + (TacticalNavigationReady ? "ATIVO" : "PREPARANDO") : "") + "\n" + CampaignEventText.Present(GameSaveService.Current, run, run.lastEvent);
        for (int i = 0; i < orderButtons.Count; i++)
        {
            orderButtons[i].interactable = active && !replay;
            orderButtons[i].GetComponent<Image>().color = new Color(0.08f, 0.20f, 0.28f);
        }
        int orderCount = System.Enum.GetValues(typeof(SquadOrder)).Length;
        SquadOrder previousOrder = (SquadOrder)(((int)run.order - 1 + orderCount) % orderCount);
        SquadOrder nextOrder = (SquadOrder)(((int)run.order + 1) % orderCount);
        orderButtons[0].GetComponentInChildren<Text>().text = "◀ " + MissionSimulation.OrderName(previousOrder);
        orderButtons[1].GetComponentInChildren<Text>().text = MissionSimulation.OrderName(nextOrder) + " ▶";
        formationButton.interactable = active && !replay;
        formationButton.GetComponentInChildren<Text>().text = "G " + MissionSimulation.FormationName(run.formation) + "\n" + MissionSimulation.OrderName(run.order);
        formationButton.GetComponent<Image>().color = new Color(0.1f, 0.42f, 0.46f);
        var teamText = PresentationPerformance.Enabled ? teamBuilder.Clear() : new StringBuilder();
        foreach (CombatUnit hero in run.heroes)
        {
            teamText.AppendLine((hero.id == run.controlledId ? "▶ " : "") + hero.name + "  •  " +
                HeroIdentityRules.SquadDutyName(hero.squadDuty).ToUpperInvariant());
            string vitalLine = hero.dead ? "MORTO" : hero.nearDeath ? $"QUASE-MORTE • {hero.bleedOutTime:0}s" :
                hero.hp > 0 ? $"HP {hero.hp}/{hero.maxHp}  MP {hero.mana:0}  EN {hero.energy:0}  SAN {hero.sanity:0}" : "ABATIDO";
            if (hero.bleeding) vitalLine += "  ⚠ SANGRANDO";
            if (hero.refusalTime > 0 || hero.disobedienceCount > 0)
                vitalLine += hero.refusalTime > 0 ? "  ⚠ RECUSANDO" : "  ⚠ DESOB. " + hero.disobedienceCount + "x";
            /* Detailed conditions are condensed into one warning row so the
               roster reads as cards instead of a console dump. */
            if (hero.weaponBroken || hero.combatInjury != CombatInjury.None || hero.mentalPenaltyPercent > 0 ||
                hero.mentalState == MentalState.Fury || hero.berserkActive)
                vitalLine += "  " + (hero.berserkActive ? "BERSERK  " : "") +
                    (hero.weaponBroken ? "ARMA QUEBRADA  " : "") +
                    (hero.combatInjury != CombatInjury.None ? MissionSimulation.CombatInjuryName(hero.combatInjury).ToUpperInvariant() : "") +
                    (hero.mentalPenaltyPercent > 0 || hero.mentalState == MentalState.Fury ?
                        "  " + MentalStateRules.StateName(hero.mentalState).ToUpperInvariant() : "");
            teamText.AppendLine(vitalLine);
        }
        team.text = teamText.ToString();
        RefreshCompactRoster(run);
        RefreshTowerHudRemake(run);
        if (active) resultText.text = intelExpanded ? MissionObjectiveRules.Dossier(run) + "\n\n" + MissionObjectiveRules.EnemyIntel(run) :
            "OBJETIVO\n" + MissionObjectiveRules.Name(run.objectiveType).ToUpperInvariant() + "  •  " + MissionObjectiveRules.Status(run) +
            "\n" + TowerRules.MapScaleName(run.mapScale) + "  •  " + (int)(run.mapHalfWidth * 2) + "×" + (int)(run.mapHalfDepth * 2) + "m" +
            (string.IsNullOrEmpty(run.enemyLeaderId) ? "" : "\n⚠ LÍDER INIMIGO  •  " + MissionSimulation.OrderName(run.enemyOrder));
        else resultText.text = run.phase == MissionPhase.Victory ? CampaignEventText.Present(GameSaveService.Current, run, run.lastEvent) +
            (run.lastEvent.Contains("MVP:") ? "" : "\n\n" + MissionSimulation.MvpText(run)) :
            run.phase == MissionPhase.Defeat ? $"EQUIPE ABATIDA\nRetorne imediatamente: heróis em quase-morte continuam se esvaindo. Mortes confirmadas são permanentes.\nEspólio: {run.gemsCollected} gemas • {run.materialsCollected} materiais." :
            $"RETIRADA\nEspólio conservado: {run.gemsCollected} gemas • {run.suppliesCollected} suprimentos.";
        // Keep terminal result text above the return button.
        SummonResultsView.Stretch(resultText.rectTransform, new Vector2(0.792f, active ? 0.225f : 0.225f), new Vector2(0.975f, active ? 0.355f : 0.355f));
        }
        ApplyCamera(run);
        EnsureCameraFocus(run, controller.AutomaticControl);
        RefreshCombatHud(run, paused);
        UpdateObjectiveLandmark(run);
        var ids = PresentationPerformance.Enabled ? visibleActorIds : new HashSet<string>();
        ids.Clear();
        for (int i = 0; i < run.heroes.Count; i++)
        { if (!TowerChallengeRules.IsDeployed(run, run.heroes[i])) continue; DrawUnit(run.heroes[i], run, i); ids.Add(run.heroes[i].id); }
        for (int i = 0; i < run.enemies.Count; i++) { DrawUnit(run.enemies[i], run, i); ids.Add(run.enemies[i].id); }
        var removed = PresentationPerformance.Enabled ? removedActorIds : new List<string>();
        removed.Clear();
        foreach (var entry in actors) if (!ids.Contains(entry.Key)) removed.Add(entry.Key);
        foreach (string id in removed)
        {
            Destroy(actors[id].root);
            if (actors[id].attackSlash != null) Destroy(actors[id].attackSlash);
            Destroy(actors[id].label.gameObject);
            if (actors[id].vitals != null) Destroy(actors[id].vitals.gameObject);
            actors.Remove(id);
        }
    }

    void DrawUnit(CombatUnit unit, MissionRun run, int labelIndex)
    {
        Actor actor;
        if (!actors.TryGetValue(unit.id, out actor))
        {
            actor = new Actor { root = new GameObject(unit.id), numberEnemy = unit.enemy };
            actor.root.transform.SetParent(world.transform, false);
            // Build at the authoritative position so the initial spawn is not
            // mistaken for a walking step by the procedural animator.
            actor.root.transform.localPosition = new Vector3(unit.x, unit.elevation, unit.z);
            actor.positionReady = true;
            actor.avatar = ProceduralAvatarFactory.Build(unit, actor.root.transform, worldLayer, shader);
            actor.avatar.transform.localScale = actor.avatar.transform.localScale * 1.18f;
            if (TowerChallengeRules.IsFloor20(run) && unit.id == run.encounter.bossId) actor.avatar.transform.localScale *= 1.65f;
            actor.motion = actor.avatar.GetComponent<ProceduralAvatarMotion>();
            actor.modular = actor.avatar.GetComponent<ModularCharacterView>();
            actor.mounted = unit.mounted;
            if (actor.motion != null) actor.motion.SetPresentationCamera(arenaCamera);
            actor.weaponVisualState = WeaponVisualState(unit);
            actor.cameraFocusIndicator = new GameObject("CameraFocusIndicator");
            actor.cameraFocusIndicator.layer = worldLayer;
            actor.cameraFocusIndicator.transform.SetParent(actor.root.transform, false);
            SelectionRing("FocusAura",actor.cameraFocusIndicator.transform,1.58f,new Color(.08f,.92f,1f,.85f),true);
            GameObject focusDiamond = Primitive("FocusDiamond", actor.cameraFocusIndicator.transform, PrimitiveType.Cube,
                new Vector3(0, 2.75f, 0), new Vector3(0.25f, 0.25f, 0.25f), new Color(0.22f, 1f, 1f));
            focusDiamond.transform.localRotation = Quaternion.Euler(0, 45f, 45f);
            actor.cameraFocusIndicator.SetActive(false);
            actor.marker = SelectionRing("Selection",actor.root.transform,1.25f,new Color(1,.8f,.2f,.9f),false);
            actor.label = Label(image.transform, "Label_" + unit.id, "", 0.5f, 0.5f, 0.5f, 0.5f, 11);
            actor.label.alignment = TextAnchor.MiddleCenter;
            actor.label.rectTransform.sizeDelta = new Vector2(118, 24);
            actor.label.resizeTextForBestFit = true;
            actor.label.resizeTextMinSize = 8;
            actor.label.resizeTextMaxSize = 11;
            actor.vitals = Rect("Vitals_" + unit.id, image.transform, 0.5f, 0.5f, 0.5f, 0.5f);
            actor.vitals.sizeDelta = new Vector2(unit.enemy ? 98 : 116, unit.enemy ? 10 : 24);
            Image vitalsBackground = actor.vitals.gameObject.AddComponent<Image>();
            vitalsBackground.color = new Color(0.015f, 0.02f, 0.03f, 0.92f);
            actor.healthFill = Rect("Health", actor.vitals, 0.02f, unit.enemy ? 0.16f : 0.52f, 0.98f, unit.enemy ? 0.84f : 0.96f).gameObject.AddComponent<Image>();
            actor.healthFill.color = unit.enemy ? new Color(0.94f, 0.22f, 0.16f) : new Color(0.20f, 0.88f, 0.38f);
            actor.healthFill.type = Image.Type.Filled;
            actor.healthFill.fillMethod = Image.FillMethod.Horizontal;
            actor.healthReadout = new CombatHealthReadout(actor.healthFill);
            if (!unit.enemy)
            {
                actor.manaFill = Rect("Mana", actor.vitals, 0.02f, 0.28f, 0.98f, 0.43f).gameObject.AddComponent<Image>();
                actor.manaFill.color = new Color(0.20f, 0.54f, 1f);
                actor.manaFill.type = Image.Type.Filled;
                actor.manaFill.fillMethod = Image.FillMethod.Horizontal;
                actor.manaReadout = new CombatResourceReadout(actor.manaFill);
                actor.energyFill = Rect("Energy", actor.vitals, 0.02f, 0.06f, 0.98f, 0.21f).gameObject.AddComponent<Image>();
                actor.energyFill.color = new Color(1f, 0.72f, 0.14f);
                actor.energyFill.type = Image.Type.Filled;
                actor.energyFill.fillMethod = Image.FillMethod.Horizontal;
                actor.energyReadout = new CombatResourceReadout(actor.energyFill);
            }
            // A stretched emissive mesh is safer than LineRenderer in Unity
            // 2022 headless/offscreen cameras and reads as an anime slash.
            actor.attackSlash = GlowPrimitive("AnimeAttackSlash", PrimitiveType.Cube, Vector3.zero,
                new Vector3(0.08f, 0.08f, 0.5f), unit.enemy ? new Color(1f, 0.22f, 0.12f) : new Color(0.20f, 0.95f, 1f), 0.85f);
            actor.attackSlash.SetActive(false);
            actors.Add(unit.id, actor);
        }
        int requestedWeaponVisual = WeaponVisualState(unit);
        if (actor.weaponVisualState != requestedWeaponVisual)
        {
            if (PresentationPerformance.Enabled && actor.modular != null && actor.mounted == unit.mounted)
                actor.modular.RefreshEquipment(true);
            else
            {
            if (actor.avatar != null) Destroy(actor.avatar);
            actor.avatar = ProceduralAvatarFactory.Build(unit, actor.root.transform, worldLayer, shader);
            actor.avatar.transform.localScale = actor.avatar.transform.localScale * 1.18f;
            actor.motion = actor.avatar.GetComponent<ProceduralAvatarMotion>();
            actor.modular = actor.avatar.GetComponent<ModularCharacterView>();
            actor.mounted = unit.mounted;
            if (actor.motion != null) actor.motion.SetPresentationCamera(arenaCamera);
            }
            actor.weaponVisualState = requestedWeaponVisual;
            actor.flashRenderers = null;
        }
        Vector3 targetPosition = new Vector3(unit.x, unit.elevation, unit.z);
        if (!actor.positionReady)
        {
            actor.root.transform.localPosition = targetPosition;
            actor.positionReady = true;
        }
        else
        {
            // Simulation advances at 20 Hz. Interpolate its authoritative
            // position for display, with a speed ceiling, so a bad recovery
            // can never appear as a one-frame teleport.
            float renderDelta = PresentationDelta;
            Vector3 before = actor.root.transform.localPosition;
            if (renderDelta > 0) actor.root.transform.localPosition = Vector3.SmoothDamp(actor.root.transform.localPosition,
                targetPosition, ref actor.displayVelocity, 0.075f, Mathf.Max(3.5f, unit.speed * 1.8f), renderDelta);
            Vector3 movement = actor.root.transform.localPosition - before;
            movement.y = 0;
            if (movement.sqrMagnitude > 0.00001f)
                actor.root.transform.localRotation = Quaternion.Slerp(actor.root.transform.localRotation,
                    ProceduralAvatarFactory.RotationForMovement(movement), Mathf.Clamp01(renderDelta * 14f));
        }
        ApplyVisibleInjury(actor.avatar, unit.combatInjury);
        OwnActorPresentation(actor);
        if (PresentationDelta > 0)
        {
            if (actor.motion != null) actor.motion.Apply(unit, PresentationClock);
            else if (actor.modular != null) actor.modular.Apply(unit, PresentationClock);
        }
        ApplyImpactFlash(actor);
        SampleWeaponMotion(actor.modular,unit);
        bool cameraFocused = !unit.enemy && unit.hp > 0 && unit.id == cameraFocusHeroId;
        actor.cameraFocusIndicator.SetActive(cameraFocused);
        if (cameraFocused) actor.cameraFocusIndicator.transform.localRotation = Quaternion.Euler(0, Time.unscaledTime * 32f, 0);
        actor.marker.SetActive(unit.hp > 0 && (unit.id == run.controlledId || unit.id == run.selectedEnemyId));
        Vector3 viewport = arenaCamera.WorldToViewportPoint(actor.root.transform.position + Vector3.up * 2);
        actor.label.rectTransform.anchorMin = actor.label.rectTransform.anchorMax = new Vector2(viewport.x, viewport.y);
        float stagger = (labelIndex % 2) * 10f;
        actor.label.rectTransform.anchoredPosition = new Vector2(labelIndex % 2 == 0 ? -10f : 10f, 16f + stagger);
        actor.vitals.anchorMin = actor.vitals.anchorMax = new Vector2(viewport.x, viewport.y);
        actor.vitals.anchoredPosition = new Vector2(0, 3f + stagger);
        actor.healthReadout.Sample(unit, PresentationClock, HealthLossAnimationEnabled);
        actor.manaReadout?.Sample(unit.mana,unit.maxMana);
        actor.energyReadout?.Sample(unit.energy,unit.maxEnergy);
        if(actor.manaFill!=null)actor.manaFill.gameObject.SetActive(unit.hp>0&&!unit.dead&&!unit.nearDeath&&unit.maxMana>0);
        if(actor.energyFill!=null)actor.energyFill.gameObject.SetActive(unit.hp>0&&!unit.dead&&!unit.nearDeath&&unit.maxEnergy>0);
        if (!PresentationPerformance.Enabled || Time.unscaledTime >= actor.nextLabelUpdate)
        {
        actor.nextLabelUpdate = Time.unscaledTime + .1f;
        string identity = unit.enemy ? (showEnemyIdentity ? CompactLabel(unit.name, labelIndex, true) + " • Nv." + Mathf.Max(1, unit.level) :
            unit.enemyCommander ? "LÍDER INIMIGO" : "") :
            cameraFocused || unit.id == run.controlledId ? CompactLabel(unit.name, labelIndex, false) : "";
        actor.label.text = identity +
            (unit.dead ? " • MORTO" : unit.nearDeath ? " • QUASE-MORTE " + unit.bleedOutTime.ToString("0") + "s" :
             unit.bleeding ? " • SANGRANDO" : unit.hp <= 0 ? " • ABATIDO" : "");
        actor.label.color = cameraFocused ? new Color(0.40f, 1f, 1f) : unit.enemy ? new Color(1f, 0.86f, 0.82f) : Color.white;
        actor.label.gameObject.SetActive(!string.IsNullOrEmpty(actor.label.text));
        }
        actor.vitals.gameObject.SetActive(!unit.dead&&(unit.enemy || cameraFocused || unit.id == run.controlledId ||
            unit.bleeding || unit.nearDeath));
        CombatUnit target = FindUnit(run, unit.lastTargetId);
        bool showSlash = CombatPresentationController.Instance == null && !PlayerAccessibility.ReduceMotion && unit.attackEffect > 0 && target != null;
        actor.attackSlash.SetActive(showSlash);
        if (showSlash)
        {
            Vector3 start = actor.root.transform.localPosition + Vector3.up;
            Vector3 end = new Vector3(target.x, 1f, target.z);
            Vector3 direction = end - start;
            actor.attackSlash.transform.localPosition = (start + end) * 0.5f;
            actor.attackSlash.transform.localRotation = direction.sqrMagnitude < 0.001f ? Quaternion.identity :
                Quaternion.LookRotation(direction.normalized, Vector3.up);
            actor.attackSlash.transform.localScale = new Vector3(0.075f, 0.075f, Mathf.Max(0.15f, direction.magnitude));
        }
    }

    static int WeaponVisualState(CombatUnit unit)
    {
        if (unit == null) return 0;
        return (unit.fightingUnarmed ? 2 : unit.weaponBroken ? 1 : 0) + ((int)unit.weapon + 1) * 4 +
            (unit.secondaryWeaponDrawn ? 1000 : 0) + (unit.mounted ? 2000 : 0);
    }

    static CombatUnit FindUnit(MissionRun run, string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        for (int i = 0; i < run.heroes.Count; i++) if (run.heroes[i].id == id) return run.heroes[i];
        for (int i = 0; i < run.enemies.Count; i++) if (run.enemies[i].id == id) return run.enemies[i];
        return null;
    }

    static string CompactLabel(string value, int index, bool enemy)
    {
        if (string.IsNullOrWhiteSpace(value)) return enemy ? "Inimigo " + (index + 1) : "Herói";
        if (value.Length <= 16) return value;
        string[] words = value.Split(' ');
        if (enemy) return words[0] + " " + (index + 1);
        return words.Length > 1 ? words[0] + " " + words[words.Length - 1] : value.Substring(0, 16);
    }

    static string VitalBar(float value, float maximum)
    {
        int filled = maximum <= 0 ? 0 : Mathf.Clamp(Mathf.RoundToInt(value / maximum * 8f), 0, 8);
        return "[" + new string('■', filled) + new string('·', 8 - filled) + "]";
    }

    static void ApplyVisibleInjury(GameObject avatar, CombatInjury injury)
    {
        if (avatar == null) return;
        Transform arm = avatar.transform.Find("LeftArmJoint");
        Transform leg = avatar.transform.Find("LeftLegJoint");
        Transform eye = avatar.transform.Find("Head/EyeL");
        if (arm != null) arm.gameObject.SetActive(injury != CombatInjury.SeveredArm);
        if (leg != null) leg.gameObject.SetActive(injury != CombatInjury.SeveredLeg);
        if (eye != null) eye.gameObject.SetActive(injury != CombatInjury.LostEye);
    }

}
