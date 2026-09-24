using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// A small 3D arena rendered into the UI; all gameplay comes from MissionSimulation.
public sealed class ExpeditionArenaView : MonoBehaviour
{
    sealed class Actor
    {
        public GameObject root, avatar, marker, cameraFocusIndicator, attackSlash;
        public ProceduralAvatarMotion motion;
        public ModularCharacterView modular;
        public bool mounted;
        public float nextLabelUpdate;
        public Text label;
        public RectTransform vitals;
        public Image healthFill, manaFill, energyFill;
        public Vector3 displayVelocity;
        public bool positionReady;
        public int weaponVisualState;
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
            frame.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0, false);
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

    public string Describe() => $"Arena: aberta={Visible}, imagem={image?.rectTransform.rect}, textura={texture != null && texture.IsCreated()}, câmera={arenaCamera != null}, foco={cameraFocusHeroId}, órbita={cameraYaw:0}/{cameraPitch:0}, zoom={cameraZoom:0.00}, atores={actors.Count}, shader={shader?.name}, fundoPiso={FloorBackdropReady}, chãoGarantido={GuaranteedGroundReady}, arteAplicada={GroundArtApplied}, piso={floorTextureStatus}\n";

    public void Initialize(ExpeditionController service, Canvas canvas, Font uiFont)
    {
        controller = service;
        font = uiFont;
        RectTransform root = Rect("ExpeditionScreen", canvas.transform, 0, 0, 1, 1);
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
        Image squadCard = Rect("SquadStatusPanel", root, 0.782f, 0.375f, 0.985f, 0.57f).gameObject.AddComponent<Image>();
        squadCard.color = new Color(0.018f, 0.045f, 0.085f, 0.98f);
        Text squadHeading = Label(root, "SquadHeading", "ESQUADRÃO  •  ESTADO VITAL", 0.792f, 0.545f, 0.975f, 0.57f, 10);
        squadHeading.color = new Color(0.42f, 0.90f, 1f);
        team = Label(root, "Team", "", 0.792f, 0.382f, 0.975f, 0.543f, 11);
        team.alignment = TextAnchor.UpperLeft;
        team.resizeTextForBestFit = true; team.resizeTextMinSize = 9; team.resizeTextMaxSize = 11;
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
        Label(root, "Controls", "WASD mover  •  Espaço/E agir  •  botão direito orbita  •  roda aproxima  •  Tab troca foco", 0.026f, 0.097f, 0.757f, 0.133f, 11);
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
        missionHeader.transform.SetAsLastSibling();
        heading.transform.SetAsLastSibling();
        headingAccent.transform.SetAsLastSibling();
        screen.SetActive(false);
    }

    void BuildBriefingOverlay(RectTransform root)
    {
        RectTransform panel = Rect("MissionBriefingPopup", root, 0.16f, 0.16f, 0.84f, 0.86f);
        briefingPanel = panel.gameObject;
        Image background = briefingPanel.AddComponent<Image>();
        background.color = new Color(0.018f, 0.028f, 0.052f, 0.985f);
        Outline outline = briefingPanel.AddComponent<Outline>();
        outline.effectColor = new Color(0.18f, 0.78f, 0.94f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);
        Text title = Label(panel, "Title", "INFORMAÇÕES CONHECIDAS ANTES DA ENTRADA", 0.06f, 0.84f, 0.94f, 0.96f, 23);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.60f, 0.93f, 1f);
        briefingText = Label(panel, "Briefing", "", 0.08f, 0.23f, 0.92f, 0.81f, 17);
        briefingText.alignment = TextAnchor.UpperLeft;
        briefingText.resizeTextForBestFit = true;
        briefingText.resizeTextMinSize = 11;
        briefingText.resizeTextMaxSize = 17;
        Button(panel, "Enter", "ENTRAR NO ANDAR", 0.28f, 0.065f, 0.72f, 0.18f, AcceptBriefing);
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
        shader = Resources.Load<Shader>("AnimeToon");
        if (shader == null) shader = Resources.Load<Shader>("ArenaFlat");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        world = new GameObject("ExpeditionWorld");
        world.transform.position = new Vector3(1000, 0, 1000);
        world.layer = worldLayer;
        Color fieldColor = BattlefieldColor(run.battlefield);
        Color roomColor = Color.Lerp(fieldColor, RoomColor(run.currentRoomType), run.currentRoomType == TowerRoomType.Boss ? 0.55f : 0.18f);
        string requestedTexture = BattlefieldRules.TextureResourcePath(run.battlefield);
        Texture2D sourceArtwork = Resources.Load<Texture2D>(requestedTexture);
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
        arenaCamera.allowHDR = false;
        arenaCamera.allowMSAA = true;
        AnimePostProcess post = cameraObject.AddComponent<AnimePostProcess>();
        post.Configure(Color.Lerp(fieldColor, roomColor, 0.35f), false);
        texture = new RenderTexture(1024, 640, 24, RenderTextureFormat.ARGB32);
        texture.name = "ExpeditionArenaRT";
        texture.Create();
        arenaCamera.targetTexture = texture;
        image.texture = texture;
        GameSaveData cameraSave = GameSaveService.Current;
        lastSavedQuarterTurns = cameraSave.isometricCameraQuarterTurns;
        cameraYaw = lastSavedQuarterTurns * 90f;
        cameraPitch = cameraSave.combatCameraMode == CombatCameraMode.ThirdPerson ? 28f : 49f;
        cameraZoom = 1f;
        cameraFocusHeroId = MissionSimulation.Controlled(run)?.id ?? run.heroes.Find(hero => hero.hp > 0)?.id;
        cameraFocusReady = false;
        screen.SetActive(true);
        StaticSceneryBatch.Combine(world.transform, objectiveRoot);
        nextHudUpdate = 0;
        screen.transform.SetAsLastSibling();
        bool showBriefing = run != null && !run.briefingAcknowledged && !string.IsNullOrWhiteSpace(run.knownInformation);
        if (briefingPanel != null)
        {
            briefingPanel.SetActive(showBriefing);
            if (showBriefing)
            {
                briefingText.text = "TIPO • " + MissionObjectiveRules.Name(run.objectiveType) + "\n\n" + run.knownInformation +
                    (run.replayingFloor ? "\n\nREGISTRO ANTERIOR\n" + MissionObjectiveRules.ConditionIntel(run) + "\n" + MissionObjectiveRules.EnemyIntel(run) :
                    "\n\nO restante será descoberto durante a missão.");
                briefingPanel.transform.SetAsLastSibling();
            }
        }
        RenderState(run, initiallyPaused);
    }

    public void RenderState(MissionRun run, bool paused)
    {
        current = run;
        bool replay = controller.IsReplayPlayback;
        bool active = run.phase == MissionPhase.Active && !run.choosingRoute && !run.awaitingRoomChoice &&
            !(replay && controller.ReplayFinished);
        bool needsBriefing = active && !run.briefingAcknowledged && !string.IsNullOrWhiteSpace(run.knownInformation);
        if (needsBriefing && briefingPanel != null && !briefingPanel.activeSelf)
        {
            controller.PauseForBriefing();
            briefingText.text = "TIPO • " + MissionObjectiveRules.Name(run.objectiveType) + "\n\n" + run.knownInformation +
                (run.replayingFloor ? "\n\nREGISTRO ANTERIOR\n" + MissionObjectiveRules.ConditionIntel(run) + "\n" + MissionObjectiveRules.EnemyIntel(run) :
                "\n\nO restante será descoberto durante a missão.");
            briefingPanel.SetActive(true);
            briefingPanel.transform.SetAsLastSibling();
        }
        if (active && controller.AutomaticControl && Input.GetKeyDown(KeyCode.Tab))
            CycleCameraFocus(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1);
        if (!PresentationPerformance.Enabled || Time.unscaledTime >= nextHudUpdate ||
            lastHudPaused != paused || lastHudPhase != run.phase)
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
        heading.text = (replay ? "REPLAY  •  " : "") + (run.isTutorial ? "TUTORIAL  •  PRIMEIRO COMBATE" : run.isTutorialFirstFloor ?
            "TUTORIAL  •  ANDAR 1/100" : location) +
            $"  •  {BattlefieldRules.Name(run.battlefield)}  •  {MissionClimateRules.Name(run)}  •  {encounterProgress}" +
            (paused && active ? "  •  PAUSADO" : "");
        pauseText.text = paused ? "CONTINUAR" : "PAUSAR";
        pauseButton.gameObject.SetActive(active);
        GameSaveData save = GameSaveService.Current;
        bool testExit = save != null && save.testMode;
        bool voluntaryExit = DailyDungeonRules.AllowsVoluntaryExit(run);
        retreatButton.gameObject.SetActive(active && (replay || voluntaryExit || testExit));
        SummonResultsView.Stretch(pauseButton.transform as RectTransform,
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
            (run.openWorld ? " • NAVMESH " + (TacticalNavigationReady ? "ATIVO" : "PREPARANDO") : "") + "\n" + run.lastEvent;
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
        if (active) resultText.text = intelExpanded ? MissionObjectiveRules.Dossier(run) + "\n\n" + MissionObjectiveRules.EnemyIntel(run) :
            "OBJETIVO\n" + MissionObjectiveRules.Name(run.objectiveType).ToUpperInvariant() + "  •  " + MissionObjectiveRules.Status(run) +
            "\n" + TowerRules.MapScaleName(run.mapScale) + "  •  " + (int)(run.mapHalfWidth * 2) + "×" + (int)(run.mapHalfDepth * 2) + "m" +
            (string.IsNullOrEmpty(run.enemyLeaderId) ? "" : "\n⚠ LÍDER INIMIGO  •  " + MissionSimulation.OrderName(run.enemyOrder));
        else resultText.text = run.phase == MissionPhase.Victory ? run.lastEvent +
            (run.lastEvent.Contains("MVP:") ? "" : "\n\n" + MissionSimulation.MvpText(run)) :
            run.phase == MissionPhase.Defeat ? $"EQUIPE ABATIDA\nRetorne imediatamente: heróis em quase-morte continuam se esvaindo. Mortes confirmadas são permanentes.\nEspólio: {run.gemsCollected} gemas • {run.materialsCollected} materiais." :
            $"RETIRADA\nEspólio conservado: {run.gemsCollected} gemas • {run.suppliesCollected} suprimentos.";
        // Keep terminal result text above the return button.
        SummonResultsView.Stretch(resultText.rectTransform, new Vector2(0.792f, active ? 0.225f : 0.225f), new Vector2(0.975f, active ? 0.355f : 0.355f));
        }
        ApplyCamera(run);
        UpdateObjectiveLandmark(run);
        var ids = PresentationPerformance.Enabled ? visibleActorIds : new HashSet<string>();
        ids.Clear();
        for (int i = 0; i < run.heroes.Count; i++) { DrawUnit(run.heroes[i], run, i); ids.Add(run.heroes[i].id); }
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
            actor = new Actor { root = new GameObject(unit.id) };
            actor.root.transform.SetParent(world.transform, false);
            // Build at the authoritative position so the initial spawn is not
            // mistaken for a walking step by the procedural animator.
            actor.root.transform.localPosition = new Vector3(unit.x, unit.elevation, unit.z);
            actor.positionReady = true;
            actor.avatar = ProceduralAvatarFactory.Build(unit, actor.root.transform, worldLayer, shader);
            actor.avatar.transform.localScale = actor.avatar.transform.localScale * 1.18f;
            actor.motion = actor.avatar.GetComponent<ProceduralAvatarMotion>();
            actor.modular = actor.avatar.GetComponent<ModularCharacterView>();
            actor.mounted = unit.mounted;
            if (actor.motion != null) actor.motion.SetPresentationCamera(arenaCamera);
            actor.weaponVisualState = WeaponVisualState(unit);
            actor.cameraFocusIndicator = new GameObject("CameraFocusIndicator");
            actor.cameraFocusIndicator.layer = worldLayer;
            actor.cameraFocusIndicator.transform.SetParent(actor.root.transform, false);
            Primitive("FocusAura", actor.cameraFocusIndicator.transform, PrimitiveType.Cylinder, new Vector3(0, 0.065f, 0),
                new Vector3(1.58f, 0.018f, 1.58f), new Color(0.08f, 0.92f, 1f));
            GameObject focusDiamond = Primitive("FocusDiamond", actor.cameraFocusIndicator.transform, PrimitiveType.Cube,
                new Vector3(0, 2.75f, 0), new Vector3(0.25f, 0.25f, 0.25f), new Color(0.22f, 1f, 1f));
            focusDiamond.transform.localRotation = Quaternion.Euler(0, 45f, 45f);
            actor.cameraFocusIndicator.SetActive(false);
            actor.marker = Primitive("Selection", actor.root.transform, PrimitiveType.Cylinder, new Vector3(0, 0.025f, 0), new Vector3(1.25f, 0.025f, 1.25f), new Color(1, 0.8f, 0.2f));
            actor.label = Label(image.transform, "Label_" + unit.id, "", 0.5f, 0.5f, 0.5f, 0.5f, 11);
            actor.label.alignment = TextAnchor.MiddleCenter;
            actor.label.rectTransform.sizeDelta = new Vector2(118, 24);
            actor.label.resizeTextForBestFit = true;
            actor.label.resizeTextMinSize = 8;
            actor.label.resizeTextMaxSize = 11;
            actor.vitals = Rect("Vitals_" + unit.id, image.transform, 0.5f, 0.5f, 0.5f, 0.5f);
            actor.vitals.sizeDelta = new Vector2(unit.enemy ? 90 : 116, unit.enemy ? 7 : 18);
            Image vitalsBackground = actor.vitals.gameObject.AddComponent<Image>();
            vitalsBackground.color = new Color(0.015f, 0.02f, 0.03f, 0.92f);
            actor.healthFill = Rect("Health", actor.vitals, 0.02f, unit.enemy ? 0.16f : 0.69f, 0.98f, unit.enemy ? 0.84f : 0.96f).gameObject.AddComponent<Image>();
            actor.healthFill.color = unit.enemy ? new Color(0.94f, 0.22f, 0.16f) : new Color(0.20f, 0.88f, 0.38f);
            actor.healthFill.type = Image.Type.Filled;
            actor.healthFill.fillMethod = Image.FillMethod.Horizontal;
            if (!unit.enemy)
            {
                actor.manaFill = Rect("Mana", actor.vitals, 0.02f, 0.37f, 0.98f, 0.63f).gameObject.AddComponent<Image>();
                actor.manaFill.color = new Color(0.20f, 0.54f, 1f);
                actor.manaFill.type = Image.Type.Filled;
                actor.manaFill.fillMethod = Image.FillMethod.Horizontal;
                actor.energyFill = Rect("Energy", actor.vitals, 0.02f, 0.06f, 0.98f, 0.31f).gameObject.AddComponent<Image>();
                actor.energyFill.color = new Color(1f, 0.72f, 0.14f);
                actor.energyFill.type = Image.Type.Filled;
                actor.energyFill.fillMethod = Image.FillMethod.Horizontal;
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
            float renderDelta = Mathf.Max(0.001f, Time.unscaledDeltaTime);
            Vector3 before = actor.root.transform.localPosition;
            actor.root.transform.localPosition = Vector3.SmoothDamp(actor.root.transform.localPosition,
                targetPosition, ref actor.displayVelocity, 0.075f, Mathf.Max(3.5f, unit.speed * 1.8f), renderDelta);
            Vector3 movement = actor.root.transform.localPosition - before;
            movement.y = 0;
            if (movement.sqrMagnitude > 0.00001f)
                actor.root.transform.localRotation = Quaternion.Slerp(actor.root.transform.localRotation,
                    ProceduralAvatarFactory.RotationForMovement(movement), Mathf.Clamp01(renderDelta * 14f));
        }
        ApplyVisibleInjury(actor.avatar, unit.combatInjury);
        if (actor.motion != null) actor.motion.Apply(unit, Time.unscaledTime);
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
        actor.healthFill.fillAmount = unit.maxHp <= 0 ? 0 : Mathf.Clamp01((float)unit.hp / unit.maxHp);
        if (actor.manaFill != null) actor.manaFill.fillAmount = unit.maxMana <= 0 ? 0 : Mathf.Clamp01(unit.mana / unit.maxMana);
        if (actor.energyFill != null) actor.energyFill.fillAmount = unit.maxEnergy <= 0 ? 0 : Mathf.Clamp01(unit.energy / unit.maxEnergy);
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
        actor.vitals.gameObject.SetActive(unit.enemy || cameraFocused || unit.id == run.controlledId ||
            unit.bleeding || unit.nearDeath || unit.dead);
        CombatUnit target = FindUnit(run, unit.lastTargetId);
        bool showSlash = unit.attackEffect > 0 && target != null;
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

    public void PickTarget(Vector2 screenPosition, Camera eventCamera)
    {
        if (current == null || current.phase != MissionPhase.Active || arenaCamera == null) return;
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(image.rectTransform, screenPosition, eventCamera, out local)) return;
        Rect bounds = image.rectTransform.rect;
        Vector2 uv = new Vector2((local.x - bounds.xMin) / bounds.width, (local.y - bounds.yMin) / bounds.height);
        bool automatic = GameSaveService.Current.combatControlMode == CombatControlMode.Automatic;
        if (automatic)
        {
            CombatUnit focused = null;
            float heroBest = 0.09f;
            foreach (CombatUnit hero in current.heroes)
            {
                if (hero.hp <= 0) continue;
                Vector3 projected = arenaCamera.WorldToViewportPoint(world.transform.position + new Vector3(hero.x, 0.9f, hero.z));
                float distance = Vector2.Distance(uv, new Vector2(projected.x, projected.y));
                if (projected.z > 0 && distance < heroBest) { heroBest = distance; focused = hero; }
            }
            if (focused != null)
            {
                SetCameraFocus(focused.id);
                return;
            }
        }
        CombatUnit selected = null;
        float best = 0.09f;
        foreach (CombatUnit enemy in current.enemies)
        {
            if (enemy.hp <= 0) continue;
            Vector3 projected = arenaCamera.WorldToViewportPoint(world.transform.position + new Vector3(enemy.x, 0.8f, enemy.z));
            float distance = Vector2.Distance(uv, new Vector2(projected.x, projected.y));
            if (projected.z > 0 && distance < best) { best = distance; selected = enemy; }
        }
        if (selected != null) controller.SelectTarget(selected.id);
    }

    public void OrbitCamera(Vector2 pointerDelta)
    {
        if (!Visible || arenaCamera == null) return;
        cameraYaw = Mathf.Repeat(cameraYaw + pointerDelta.x * 0.28f, 360f);
        float minPitch = GameSaveService.Current.combatCameraMode == CombatCameraMode.ThirdPerson ? 10f : 24f;
        float maxPitch = GameSaveService.Current.combatCameraMode == CombatCameraMode.ThirdPerson ? 62f : 76f;
        cameraPitch = Mathf.Clamp(cameraPitch - pointerDelta.y * 0.20f, minPitch, maxPitch);
    }

    public void ZoomCamera(float wheelDelta)
    {
        if (!Visible || arenaCamera == null || Mathf.Abs(wheelDelta) < 0.001f) return;
        cameraZoom = Mathf.Clamp(cameraZoom * Mathf.Pow(0.86f, wheelDelta), 0.52f, 1.85f);
    }

    public void CycleCameraFocus(int direction)
    {
        if (current == null || current.phase != MissionPhase.Active || direction == 0) return;
        var alive = current.heroes.FindAll(hero => hero.hp > 0);
        if (alive.Count == 0) { cameraFocusHeroId = null; return; }
        int index = alive.FindIndex(hero => hero.id == cameraFocusHeroId);
        if (index < 0) index = 0;
        else index = (index + (direction < 0 ? -1 : 1) + alive.Count) % alive.Count;
        SetCameraFocus(alive[index].id);
    }

    void ToggleEnemyIdentity()
    {
        showEnemyIdentity = !showEnemyIdentity;
        if (enemyIdentityButton != null)
            enemyIdentityButton.GetComponentInChildren<Text>().text = showEnemyIdentity ? "INIMIGOS: NOME/NÍVEL" : "INIMIGOS: OCULTOS";
    }

    void ToggleIntel()
    {
        intelExpanded = !intelExpanded;
        if (intelToggleButton != null)
            intelToggleButton.GetComponentInChildren<Text>().text = intelExpanded ? "RESUMIR INTEL" : "ABRIR INTEL";
    }

    public void SetCameraFocus(string heroId)
    {
        if (current == null || current.heroes.Find(hero => hero.id == heroId && hero.hp > 0) == null) return;
        cameraFocusHeroId = heroId;
    }

    public void Close() { if (screen != null) screen.SetActive(false); ReleaseWorld(); current = null; }

    void ReleaseWorld()
    {
        foreach (Actor actor in actors.Values)
        {
            if (actor.label != null) Destroy(actor.label.gameObject);
            if (actor.vitals != null) Destroy(actor.vitals.gameObject);
        }
        actors.Clear();
        if (world != null) { world.SetActive(false); Destroy(world); world = null; }
        floorSurface = null;
        floorArtworkSurface = null;
        objectiveMarker = null;
        objectiveRoot = null;
        tacticalNavMesh = null;
        objectiveStageShown = -1;
        guaranteedGroundTileCount = 0;
        cameraFocusReady = false;
        cameraFocusHeroId = null;
        if (image != null) image.texture = null;
        if (battlefieldBackdrop != null) battlefieldBackdrop.texture = null;
        if (texture != null) { texture.Release(); Destroy(texture); texture = null; }
        foreach (Material mat in materials) if (mat != null) Destroy(mat);
        materials.Clear();
        surfaceMaterials.Clear(); glowMaterials.Clear();
        visibleActorIds.Clear(); removedActorIds.Clear();
        foreach (Texture2D generated in generatedTextures) if (generated != null) Destroy(generated);
        generatedTextures.Clear();
        floorTextureStatus = "não criada";
        activeFloorTexture = null;
    }

    Material Material(Color color)
    {
        if (PresentationPerformance.Enabled && surfaceMaterials.TryGetValue(color, out var cached)) return cached;
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        ConfigureToon(material, color, false);
        materials.Add(material);
        if (PresentationPerformance.Enabled) surfaceMaterials[color] = material;
        return material;
    }

    Material GlowMaterial(Color color, float intensity = 0.8f)
    {
        Vector4 key = new Vector4(color.r, color.g, color.b, intensity);
        if (PresentationPerformance.Enabled && color.a == 1 && glowMaterials.TryGetValue(key, out var cached)) return cached;
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        ConfigureToon(material, color, true);
        if (material.HasProperty("_Emission")) material.SetFloat("_Emission", intensity);
        materials.Add(material);
        if (PresentationPerformance.Enabled && color.a == 1) glowMaterials[key] = material;
        return material;
    }

    Material FlatMaterial(Color color)
    {
        Shader flat = Shader.Find("Unlit/Color");
        if (flat == null) flat = Resources.Load<Shader>("ArenaFlat");
        var material = new Material(flat) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.22f);
        if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0f);
        materials.Add(material);
        return material;
    }

    static void ConfigureToon(Material material, Color color, bool glowing)
    {
        if (material == null) return;
        if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.20f, 0.25f, 0.36f, 1f));
        if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.Lerp(color, new Color(0.35f, 0.88f, 1f), 0.48f));
        if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", glowing ? 0.64f : 0.20f);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.018f, 0.025f, 0.055f, 1f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", glowing ? 0.006f : 0.008f);
        if (glowing && material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color);
    }

    GameObject BuildFloorArtworkSurface(float halfWidth, float halfDepth, Texture2D floorTexture, Color tint)
    {
        // Continuous metre-scaled UVs preserve mip derivatives across adjacent
        // cells. Resetting 1 to 0 at every edge created filtering seams/bands.
        GameObject surface = new GameObject("BiomeArtworkSurface", typeof(MeshFilter), typeof(MeshRenderer));
        surface.name = "BiomeArtworkSurface";
        surface.layer = worldLayer;
        surface.transform.SetParent(world.transform, false);
        // Above the slab's top (-0.35), below roads and accents.
        surface.transform.localPosition = new Vector3(0, -0.020f, 0);
        surface.GetComponent<MeshFilter>().sharedMesh = BuildRepeatedFloorMesh(halfWidth, halfDepth, 3.5f);
        surface.AddComponent<PresentationMeshOwner>().OwnedMesh = surface.GetComponent<MeshFilter>().sharedMesh;
        MeshRenderer renderer = surface.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = TexturedMaterial(floorTexture, tint, 5f, 5f);
        if (renderer.sharedMaterial.HasProperty("_MainTex"))
            renderer.sharedMaterial.SetTextureScale("_MainTex", Vector2.one);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return surface;
    }

    static Mesh BuildRepeatedFloorMesh(float halfWidth, float halfDepth, float tileSize)
    {
        int columns = Mathf.Max(1, Mathf.CeilToInt(halfWidth * 2f / tileSize));
        int rows = Mathf.Max(1, Mathf.CeilToInt(halfDepth * 2f / tileSize));
        int cells = columns * rows;
        Vector3[] vertices = new Vector3[cells * 4];
        Vector2[] uv = new Vector2[cells * 4];
        Vector3[] normals = new Vector3[cells * 4];
        int[] triangles = new int[cells * 6];
        float cellWidth = halfWidth * 2f / columns;
        float cellDepth = halfDepth * 2f / rows;
        int v = 0, t = 0;
        for (int row = 0; row < rows; row++) for (int column = 0; column < columns; column++)
        {
            float x0 = -halfWidth + column * cellWidth, x1 = x0 + cellWidth;
            float z0 = -halfDepth + row * cellDepth, z1 = z0 + cellDepth;
            vertices[v] = new Vector3(x0, 0, z0); vertices[v + 1] = new Vector3(x1, 0, z0);
            vertices[v + 2] = new Vector3(x0, 0, z1); vertices[v + 3] = new Vector3(x1, 0, z1);
            uv[v] = new Vector2(x0 / tileSize, z0 / tileSize);
            uv[v + 1] = new Vector2(x1 / tileSize, z0 / tileSize);
            uv[v + 2] = new Vector2(x0 / tileSize, z1 / tileSize);
            uv[v + 3] = new Vector2(x1 / tileSize, z1 / tileSize);
            normals[v] = normals[v + 1] = normals[v + 2] = normals[v + 3] = Vector3.up;
            triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            v += 4; t += 6;
        }
        Mesh mesh = new Mesh { name = "RepeatedBiomeFloorGrid" };
        mesh.vertices = vertices; mesh.uv = uv; mesh.normals = normals; mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    Material TexturedMaterial(Texture2D floorTexture, Color tint, float halfWidth, float halfDepth)
    {
        // The terrain pass renders both winding directions and avoids the
        // character-only outline pass. UV repetition and filtering are kept
        // conservative above so dense painted detail remains readable.
        Shader textureShader = Resources.Load<Shader>("BattlefieldGround");
        if (textureShader == null) textureShader = Resources.Load<Shader>("AnimeToon");
        if (textureShader == null) textureShader = Resources.Load<Shader>("ArenaFlat");
        if (textureShader == null) textureShader = Shader.Find("Unlit/Texture");
        Material material = new Material(textureShader) { color = tint };
        if (!material.HasProperty("_MainTex"))
        {
            Destroy(material);
            textureShader = Shader.Find("Unlit/Texture");
            if (textureShader == null) textureShader = Shader.Find("Sprites/Default");
            material = new Material(textureShader) { color = tint };
        }
        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", floorTexture != null ? floorTexture : Texture2D.whiteTexture);
            material.SetTextureScale("_MainTex", new Vector2(Mathf.Max(1f, halfWidth / 5f), Mathf.Max(1f, halfDepth / 5f)));
            if (material.HasProperty("_Tint")) material.SetColor("_Tint", tint);
            // Several source biome paintings (notably the burning village and
            // cavern) intentionally live in a very dark range. Lift them
            // before the anime post pass so its contrast curve cannot crush
            // the terrain into an apparently missing black floor.
            if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.18f);
            if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0.32f);
            if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.34f, 0.42f, 0.38f, 1f));
            if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", 0f);
            if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.04f);
        }
        materials.Add(material);
        return material;
    }

    static Texture2D BuildFallbackTexture(Color fieldColor)
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "ProceduralBattlefieldFallback",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };
        Color light = Color.Lerp(fieldColor, Color.white, 0.32f);
        Color dark = Color.Lerp(fieldColor, Color.black, 0.28f);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            int cell = (x / 8 + y / 8) & 1;
            float variation = ((x * 17 + y * 31) % 13) / 120f;
            pixels[y * size + x] = Color.Lerp(cell == 0 ? fieldColor : dark, light, variation);
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        return texture;
    }

    static Texture2D BuildSeamlessBiomeTile(BattlefieldType biome, Color fieldColor, int seed)
    {
        const int size = 256;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "Seamless_" + biome,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Trilinear,
            anisoLevel = 6
        };
        var pixels = new Color[size * size];
        Color light = Color.Lerp(fieldColor, Color.white, biome == BattlefieldType.FrozenPass ? 0.58f : 0.30f);
        Color dark = Color.Lerp(fieldColor, Color.black, 0.30f);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            float u = x / (float)size, v = y / (float)size;
            // Tileable value noise avoids the diagonal moiré produced by the
            // old sine bands. Every octave wraps at the texture boundary.
            float broad = PeriodicNoise(u, v, 4, seed) * 0.56f +
                PeriodicNoise(u, v, 8, seed ^ 0x51F2A) * 0.29f +
                PeriodicNoise(u, v, 16, seed ^ 0x173B1) * 0.15f;
            float detail = PeriodicNoise(u, v, 32, seed ^ 0x72A91);
            Color color = Color.Lerp(dark, light, Mathf.Clamp01(0.18f + broad * 0.72f + (detail - 0.5f) * 0.08f));
            if (biome == BattlefieldType.FrozenPass)
            {
                float crack = Mathf.Abs(PeriodicNoise(u, v, 12, seed ^ 0x28A11) - 0.50f);
                color = crack < 0.030f ? Color.Lerp(new Color(0.12f, 0.36f, 0.55f), new Color(0.54f, 0.82f, 0.96f), crack / 0.030f) :
                    Color.Lerp(color, new Color(0.76f, 0.91f, 1f), 0.34f);
            }
            else if (biome == BattlefieldType.BurningVillage && detail > 0.86f)
                color = Color.Lerp(color, new Color(0.72f, 0.22f, 0.05f), 0.55f);
            else if (biome == BattlefieldType.Cavern && detail > 0.88f)
                color = Color.Lerp(color, new Color(0.22f, 0.72f, 0.86f), 0.48f);
            pixels[y * size + x] = color;
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        return texture;
    }

    static float PeriodicNoise(float u, float v, int period, int seed)
    {
        float px = u * period, py = v * period;
        int x0 = Mathf.FloorToInt(px), y0 = Mathf.FloorToInt(py);
        float tx = px - x0, ty = py - y0;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float a = NoiseCorner(x0, y0, period, seed);
        float b = NoiseCorner(x0 + 1, y0, period, seed);
        float c = NoiseCorner(x0, y0 + 1, period, seed);
        float d = NoiseCorner(x0 + 1, y0 + 1, period, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    static float NoiseCorner(int x, int y, int period, int seed)
    {
        x = (x % period + period) % period;
        y = (y % period + period) % period;
        unchecked
        {
            uint hash = (uint)(seed ^ x * 374761393 ^ y * 668265263);
            hash = (hash ^ (hash >> 13)) * 1274126177u;
            hash ^= hash >> 16;
            return (hash & 0x00FFFFFFu) / 16777215f;
        }
    }

    void BuildGuaranteedGroundPattern(MissionRun run, Color fieldColor)
    {
        Color baseColor = Color.Lerp(fieldColor, Color.white, 0.20f);
        float halfWidth = MissionSimulation.MapHalfWidth(run);
        float halfDepth = MissionSimulation.MapHalfDepth(run);
        var random = new DeterministicRandom(unchecked((run == null ? 17 : run.seed) ^ 0x32A17F));
        int patchCount = run != null && run.openWorld ? 18 : 14;
        for (int i = 0; i < patchCount; i++)
        {
            float x = random.Range((int)(-halfWidth * 10f + 18), (int)(halfWidth * 10f - 18)) / 10f;
            float z = random.Range((int)(-halfDepth * 10f + 18), (int)(halfDepth * 10f - 18)) / 10f;
            float width = random.Range(20, 56) / 10f;
            float depth = random.Range(12, 39) / 10f;
            Color patch = Color.Lerp(baseColor, i % 3 == 0 ? new Color(0.12f, 0.25f, 0.18f) :
                new Color(0.30f, 0.25f, 0.18f), 0.24f);
            GameObject accent = Primitive("OrganicGroundAccent", world.transform, PrimitiveType.Cylinder,
                new Vector3(x, -0.012f, z), new Vector3(width, 0.010f, depth), patch);
            accent.GetComponent<Renderer>().sharedMaterial = FlatMaterial(patch);
            accent.transform.localRotation = Quaternion.Euler(0, random.Range(0, 180), 0);
            guaranteedGroundTileCount++;
        }
    }

    void BuildDistantWorld(MissionRun run, Color fieldColor, Texture2D floorTexture)
    {
        float halfWidth = MissionSimulation.MapHalfWidth(run);
        float halfDepth = MissionSimulation.MapHalfDepth(run);
        GameObject horizon = Primitive("LandscapeBeyondNavMesh", world.transform, PrimitiveType.Cube,
            new Vector3(0, -1.25f, 0), new Vector3(halfWidth * 3.2f, 1.25f, halfDepth * 3.4f),
            Color.Lerp(fieldColor, new Color(0.035f, 0.055f, 0.075f), 0.34f));
        Renderer horizonRenderer = horizon.GetComponent<Renderer>();
        if (horizonRenderer != null)
        {
            Material horizonMaterial = FlatMaterial(Color.Lerp(fieldColor, Color.white, 0.22f));
            horizonRenderer.sharedMaterial = horizonMaterial;
        }

        var random = new DeterministicRandom(unchecked(run.seed ^ 0x6E6A2D));
        Color rock = Color.Lerp(fieldColor, new Color(0.18f, 0.22f, 0.29f), 0.68f);
        Color foliage = Color.Lerp(fieldColor, new Color(0.035f, 0.16f, 0.13f), 0.55f);
        for (int i = 0; i < 28; i++)
        {
            float angle = i * Mathf.PI * 2f / 28f + random.Range(-8, 9) * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * (halfWidth + random.Range(35, 90) / 10f);
            float z = Mathf.Sin(angle) * (halfDepth + random.Range(30, 75) / 10f);
            float height = random.Range(12, 37) / 10f;
            if (i % 3 == 0 || run.battlefield == BattlefieldType.Ruins || run.battlefield == BattlefieldType.Cavern)
            {
                GameObject ridge = Primitive("DistantCliff", world.transform, PrimitiveType.Cube,
                    new Vector3(x, height * 0.35f - 0.1f, z),
                    new Vector3(random.Range(18, 42) / 10f, height, random.Range(15, 35) / 10f), rock);
                ridge.transform.localRotation = Quaternion.Euler(random.Range(-8, 9), random.Range(0, 180), random.Range(-8, 9));
            }
            else
            {
                Primitive("DistantTrunk", world.transform, PrimitiveType.Cylinder,
                    new Vector3(x, height * 0.42f, z), new Vector3(0.42f, height * 0.48f, 0.42f),
                    new Color(0.18f, 0.11f, 0.08f));
                Primitive("DistantCanopy", world.transform, PrimitiveType.Sphere,
                    new Vector3(x, height + 0.4f, z), new Vector3(2.0f, 1.15f, 1.75f), foliage);
            }
        }
    }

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
        if (run != null && run.isSpecialMission) BuildTwinGoddessStatue(run, roomColor);
        if (MissionSimulation.IsValemuralDefense(run)) BuildValemuralDefenseSite(run, roomColor);
        SyncMountOpportunities(run);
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
        if (run.openWorld)
        {
            if (run.tacticalObstacles != null) foreach (TacticalObstacleState obstacle in run.tacticalObstacles)
            {
                if (obstacle == null) continue;
                BuildAnimeObstacle(obstacle, fieldColor);
            }
            BuildBiomeAtmosphere(run, fieldColor);
            return;
        }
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
                    Primitive("BrokenColumn", world.transform, PrimitiveType.Cube, new Vector3(i * 4f, 0.55f, i % 3), new Vector3(0.7f, i == 0 ? 0.55f : 1.1f, 0.7f), new Color(0.42f, 0.43f, 0.40f));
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

    void BuildAnimeObstacle(TacticalObstacleState obstacle, Color fieldColor)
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

        var random = new DeterministicRandom(unchecked((int)(obstacle.x * 997f) ^ (int)(obstacle.z * 619f) ^ obstacle.kind * 3571));
        if (obstacle.kind == 1)
        {
            Color trunk = new Color(0.20f, 0.11f, 0.075f);
            Color leaves = Color.Lerp(fieldColor, new Color(0.055f, 0.30f, 0.19f), 0.62f);
            Primitive("AncientTreeTrunk", world.transform, PrimitiveType.Cylinder,
                new Vector3(obstacle.x, obstacle.height * 0.48f, obstacle.z),
                new Vector3(obstacle.width * 0.32f, obstacle.height * 0.50f, obstacle.depth * 0.32f), trunk);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f + obstacle.rotation * Mathf.Deg2Rad;
                Vector3 crownPosition = new Vector3(obstacle.x + Mathf.Cos(angle) * obstacle.width * 0.32f,
                    obstacle.height + 0.35f + (i & 1) * 0.28f,
                    obstacle.z + Mathf.Sin(angle) * obstacle.depth * 0.30f);
                Primitive("LayeredCanopy", world.transform, PrimitiveType.Sphere, crownPosition,
                    new Vector3(obstacle.width * 0.72f, 0.78f + random.Range(0, 35) / 100f, obstacle.depth * 0.72f),
                    Color.Lerp(leaves, i % 2 == 0 ? Color.black : Color.white, i % 2 == 0 ? 0.08f : 0.06f));
            }
        }
        else if (obstacle.kind == 2)
        {
            Color stone = Color.Lerp(fieldColor, new Color(0.40f, 0.42f, 0.48f), 0.74f);
            for (int side = -1; side <= 1; side += 2)
            {
                float pillarHeight = obstacle.height * (side < 0 ? 0.92f : 0.66f);
                GameObject pillar = Primitive("BrokenRuinPillar", world.transform, PrimitiveType.Cube,
                    new Vector3(obstacle.x + side * obstacle.width * 0.27f, pillarHeight * 0.5f, obstacle.z),
                    new Vector3(obstacle.width * 0.30f, pillarHeight, obstacle.depth * 0.60f), stone);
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
                GameObject grass = Primitive("AnimeGrassTuft", world.transform, PrimitiveType.Cube,
                    new Vector3(x, 0.12f, z), new Vector3(0.08f, random.Range(18, 42) / 100f, 0.34f),
                    Color.Lerp(fieldColor, new Color(0.24f, 0.62f, 0.28f), 0.48f));
                grass.transform.localRotation = Quaternion.Euler(0, random.Range(0, 180), random.Range(-18, 19));
            }
            else if (run.battlefield == BattlefieldType.Cavern || run.battlefield == BattlefieldType.FrozenPass)
            {
                GameObject shard = GlowPrimitive("AmbientShard", PrimitiveType.Cube, new Vector3(x, 0.20f, z),
                    new Vector3(0.12f, 0.42f, 0.12f), Color.Lerp(fieldColor, Color.cyan, 0.54f), 0.35f);
                shard.transform.localRotation = Quaternion.Euler(10f, random.Range(0, 180), 40f);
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

    void ApplyCamera(MissionRun run)
    {
        if (arenaCamera == null || world == null || run == null) return;
        GameSaveData save = GameSaveService.Current;
        if (save.isometricCameraQuarterTurns != lastSavedQuarterTurns)
        {
            int oldQuarter = lastSavedQuarterTurns;
            lastSavedQuarterTurns = save.isometricCameraQuarterTurns;
            cameraYaw = Mathf.Repeat(cameraYaw + Mathf.DeltaAngle(oldQuarter * 90f, lastSavedQuarterTurns * 90f), 360f);
        }
        CombatUnit leader = FocusedHero(run) ?? MissionSimulation.Controlled(run) ?? run.heroes.Find(hero => hero.hp > 0);
        Vector3 desiredFocus = leader == null ? Vector3.zero : new Vector3(leader.x, 0, leader.z);
        if (!cameraFocusReady)
        {
            smoothedCameraFocus = desiredFocus;
            cameraFocusReady = true;
        }
        else
        {
            float follow = 1f - Mathf.Exp(-Mathf.Max(0.001f, Time.unscaledDeltaTime) * 6.5f);
            smoothedCameraFocus = Vector3.Lerp(smoothedCameraFocus, desiredFocus, follow);
        }
        Vector3 focus = smoothedCameraFocus;
        if (save.combatCameraMode == CombatCameraMode.ThirdPerson)
        {
            cameraPitch = Mathf.Clamp(cameraPitch, 10f, 62f);
            Vector3 forward = Quaternion.Euler(0, cameraYaw, 0) * Vector3.forward;
            arenaCamera.orthographic = false;
            arenaCamera.fieldOfView = 50f;
            Vector3 orbit = Quaternion.Euler(cameraPitch, cameraYaw, 0) * Vector3.back * (8.0f * cameraZoom);
            arenaCamera.transform.localPosition = focus + orbit;
            arenaCamera.transform.LookAt(world.transform.position + focus + forward * (2.8f * cameraZoom) + Vector3.up * 1.15f);
        }
        else
        {
            // Elevated perspective keeps tactical readability while giving
            // characters, trees and ruins the depth expected from a modern
            // anime RPG. The saved quarter-turn still rotates this view.
            arenaCamera.orthographic = !run.openWorld;
            arenaCamera.fieldOfView = 42f;
            cameraPitch = Mathf.Clamp(cameraPitch, 24f, 76f);
            if (!run.openWorld) arenaCamera.orthographicSize = 9.4f * cameraZoom;
            Vector3 offset = Quaternion.Euler(cameraPitch, cameraYaw, 0) * Vector3.back * (21.75f * cameraZoom);
            Vector3 cameraFocus = run.openWorld ? focus : focus * 0.25f;
            arenaCamera.transform.localPosition = cameraFocus + offset;
            arenaCamera.transform.LookAt(world.transform.position + cameraFocus + Vector3.up * 0.45f);
        }
    }

    void EnsureCameraFocus(MissionRun run, bool automatic)
    {
        if (run == null) { cameraFocusHeroId = null; return; }
        CombatUnit controlled = MissionSimulation.Controlled(run);
        if (!automatic && controlled != null)
            cameraFocusHeroId = controlled.id;
        if (run.heroes.Find(hero => hero.id == cameraFocusHeroId && hero.hp > 0) == null)
            cameraFocusHeroId = controlled?.id ?? run.heroes.Find(hero => hero.hp > 0)?.id;
    }

    CombatUnit FocusedHero(MissionRun run)
    {
        return run == null ? null : run.heroes.Find(hero => hero.id == cameraFocusHeroId && hero.hp > 0);
    }

    static int AliveHeroCount(MissionRun run)
    {
        int count = 0;
        if (run != null) for (int i = 0; i < run.heroes.Count; i++) if (run.heroes[i].hp > 0) count++;
        return count;
    }

    GameObject Primitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName; obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position; obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = Material(color);
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        return obj;
    }

    GameObject ObstaclePrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(world.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = Material(color);
        return obj;
    }

    GameObject GlowPrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Color color, float intensity)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(world.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = GlowMaterial(color, intensity);
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        bool floating = objectName.Contains("Orb") || objectName.Contains("Crystal") || objectName.Contains("Rune") ||
            objectName.Contains("Sigil") || objectName.Contains("Shard") || objectName.Contains("Beacon");
        if (floating)
            obj.AddComponent<AnimeWorldMotion>().Configure(0.025f, 0.025f, 12f, objectName.GetHashCode() * 0.0003f);
        return obj;
    }

    static Color RoleColor(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return new Color(0.3f, 0.55f, 0.95f);
            case HeroRole.Support: return new Color(0.25f, 0.95f, 0.55f);
            case HeroRole.Arcanist: return new Color(0.7f, 0.4f, 1);
            case HeroRole.Ranger: return new Color(0.3f, 0.85f, 0.85f);
            default: return new Color(0.95f, 0.72f, 0.3f);
        }
    }

    static Color RoomColor(TowerRoomType type)
    {
        switch (type)
        {
            case TowerRoomType.Elite: return new Color(0.24f, 0.12f, 0.17f);
            case TowerRoomType.Boss: return new Color(0.23f, 0.10f, 0.28f);
            default: return new Color(0.12f, 0.21f, 0.25f);
        }
    }

    static Color BattlefieldColor(BattlefieldType type)
    {
        switch (type)
        {
            case BattlefieldType.OpenPlains: return new Color(0.20f, 0.34f, 0.15f);
            case BattlefieldType.Forest: return new Color(0.08f, 0.22f, 0.13f);
            case BattlefieldType.BurningVillage: return new Color(0.27f, 0.10f, 0.06f);
            case BattlefieldType.Cavern: return new Color(0.10f, 0.15f, 0.24f);
            case BattlefieldType.Swamp: return new Color(0.11f, 0.22f, 0.18f);
            case BattlefieldType.FrozenPass: return new Color(0.35f, 0.52f, 0.62f);
            default: return new Color(0.20f, 0.21f, 0.22f);
        }
    }

    static RectTransform Rect(string name, Transform parent, float x0, float y0, float x1, float y1)
    {
        var obj = new GameObject(name, typeof(RectTransform)); obj.layer = parent.gameObject.layer;
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(x0, y0), new Vector2(x1, y1));
        return rect;
    }

    Text Label(Transform parent, string name, string caption, float x0, float y0, float x1, float y1, int size)
    {
        Text text = Rect(name, parent, x0, y0, x1, y1).gameObject.AddComponent<Text>();
        text.font = font; text.fontSize = size; text.text = caption; text.color = new Color(0.88f, 0.95f, 1);
        text.alignment = TextAnchor.MiddleLeft; text.raycastTarget = false; text.supportRichText = false;
        Shadow shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.82f);
        shadow.effectDistance = new Vector2(1.2f, -1.2f);
        return text;
    }

    Button Button(Transform parent, string name, string caption, float x0, float y0, float x1, float y1, UnityAction action)
    {
        var rect = Rect(name, parent, x0, y0, x1, y1);
        Image background = rect.gameObject.AddComponent<Image>(); background.color = new Color(0.07f, 0.20f, 0.31f);
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.16f, 0.62f, 0.82f, 0.68f);
        outline.effectDistance = new Vector2(1.2f, -1.2f);
        Button button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colors.pressedColor = new Color(0.66f, 0.82f, 0.92f, 1f);
        colors.disabledColor = new Color(0.38f, 0.42f, 0.48f, 0.65f);
        colors.colorMultiplier = 1f;
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None }; button.onClick.AddListener(action);
        Text label = Label(rect, "Label", caption, 0.02f, 0, 0.98f, 1, 13); label.alignment = TextAnchor.MiddleCenter;
        label.resizeTextForBestFit = true; label.resizeTextMinSize = 9; label.resizeTextMaxSize = 13;
        return button;
    }

    void OnDestroy() { ReleaseWorld(); if (screen != null) Destroy(screen); }
}
