using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Runs against the real result prefab and runtime view, without rolling the
/// gacha or writing a save. No test-framework dependency or scene edits.
public static class GachaUiSmokeChecks
{
    static bool running;
    public static bool BatchFinished { get; private set; }
    public static bool BatchPassed { get; private set; }
    public static string BatchSummary { get; private set; }

    public static void RunNavigationForBatch(GachaUI ui)
    {
        BatchFinished = false;
        BatchPassed = false;
        BatchSummary = "Smoke test iniciado.";
        ui.StartCoroutine(CheckNavigationSafely(ui));
    }

    static IEnumerator CheckNavigationSafely(GachaUI ui)
    {
        IEnumerator check = CheckNavigation(ui);
        while (true)
        {
            object current = null;
            bool finished = false;
            bool failed = false;
            try
            {
                if (!check.MoveNext()) finished = true;
                else current = check.Current;
            }
            catch (Exception exception)
            {
                BatchPassed = false;
                BatchSummary = exception.ToString();
                BatchFinished = true;
                Debug.LogException(exception);
                failed = true;
            }
            if (finished || failed) yield break;
            yield return current;
        }
    }

    [MenuItem("Infinite Gacha/Testar estados de animação (Play Mode)")]
    static void RunAnimationStates()
    {
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (!Application.isPlaying || ui == null || running)
        {
            Debug.LogWarning("Abra GachaDemo em Play Mode e aguarde outros testes antes de testar as animações.");
            return;
        }
        ui.StartCoroutine(CheckAnimationStates());
    }

    static IEnumerator CheckAnimationStates()
    {
        running = true;
        GameObject host = null;
        try
        {
            host = new GameObject("Animation state smoke check (temporário)");
            host.transform.position = new Vector3(5000, 0, 5000);
            var unit = new CombatUnit { id = "animation-check", name = "Teste", hp = 100, maxHp = 100,
                role = HeroRole.Vanguard, weapon = HeroWeapon.Sword, armor = HeroArmor.Leather,
                gender = HeroGender.Masculino, starGrade = 2, visualSeed = 12731 };
            GameObject avatar = ProceduralAvatarFactory.Build(unit, host.transform, 0);
            ProceduralAvatarMotion motion = avatar.GetComponent<ProceduralAvatarMotion>();

            motion.Apply(unit, Time.unscaledTime);
            if (motion.IsWalking) throw new Exception("O avatar entrou em Walk sem deslocamento.");

            host.transform.position += Vector3.forward;
            motion.Apply(unit, Time.unscaledTime);
            if (!motion.IsWalking) throw new Exception("O avatar não entrou em Walk após deslocamento.");

            yield return new WaitForSecondsRealtime(0.14f);
            motion.Apply(unit, Time.unscaledTime);
            if (motion.IsWalking) throw new Exception("O avatar não retornou a Idle depois de parar.");

            Debug.Log("[Animação] PASSOU: Idle parado, Walk por deslocamento e retorno automático a Idle.");
        }
        finally
        {
            if (host != null) UnityEngine.Object.Destroy(host);
            running = false;
        }
    }

    [MenuItem("Infinite Gacha/Testar save da expedição (sem alterar campanha)")]
    static void CheckExpeditionSerialization()
    {
        // Isolated fixture: never uses GameSaveService.Current or writes a file.
        var fixture = new GameSaveData { tutorialCompleted = true };
        var hero = new HeroInstance { instanceId = "serialization-check", displayName = "Teste", currentHealth = 100,
            maxHealth = 100, attack = 15, defense = 7, focus = 12, weapon = HeroWeapon.Bow };
        fixture.heroes.Add(hero); fixture.partyHeroIds.Add(hero.instanceId);
        string message;
        if (!CampaignRules.StartMission(fixture, out message)) throw new Exception(message);
        TowerNode battle = TowerRules.AvailableNodes(fixture.activeMission).Find(node => node.roomType == TowerRoomType.Battle);
        if (battle == null || !TowerRules.EnterNode(fixture.activeMission, battle.id, out message))
            throw new Exception("Não foi possível abrir uma sala de combate para o teste: " + message);
        for (int i = 0; i < 20; i++) MissionSimulation.Step(fixture.activeMission, 0.05f, 0, 1, true, false);
        GameSaveData restored = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(fixture));
        if (restored != null) restored.Upgrade();
        if (restored == null || restored.activeMission == null || restored.activeMission.heroes.Count != 1)
            throw new Exception("JsonUtility não recuperou a missão salva.");
        for (int i = 0; i < 30; i++)
        {
            MissionSimulation.Step(fixture.activeMission, 0.05f, 1, 0, true, true);
            MissionSimulation.Step(restored.activeMission, 0.05f, 1, 0, true, true);
        }
        if (JsonUtility.ToJson(fixture.activeMission) != JsonUtility.ToJson(restored.activeMission))
            throw new Exception("Retomada pelo JsonUtility produziu estados diferentes.");
        var legacy = JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":3,\"gems\":77,\"randomState\":123,\"heroes\":[],\"partyHeroIds\":[]}");
        legacy.Upgrade();
        if (legacy.gems != 77 || legacy.randomState != 123 || legacy.trainingSupplies != 8 || legacy.saveVersion != GameSaveData.LatestVersion ||
            legacy.nexusMaterials != 12 || legacy.heroEssence != 2 || legacy.gold != 2000)
            throw new Exception("Migração para a versão atual incorreta no JsonUtility.");
        GameSaveData empty = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(new GameSaveData()));
        empty.Upgrade();
        if (empty.activeMission != null || empty.missionInProgress)
            throw new Exception("Save sem missão recuperou uma missão fantasma.");
        Debug.Log("[Save da expedição] PASSOU: JsonUtility recupera a missão e preserva a migração. Campanha real não foi acessada.");
    }

    [MenuItem("Infinite Gacha/Testar navegação (Play Mode)")]
    static void RunNavigation()
    {
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (!Application.isPlaying || ui == null || ui.NavigationUI == null || running || GameSaveService.Current.activeMission != null)
        {
            Debug.LogWarning("Abra GachaDemo em Play Mode e aguarde a interface e outros testes antes de testar a navegação.");
            return;
        }
        ui.StartCoroutine(CheckNavigation(ui));
    }

    static IEnumerator CheckNavigation(GachaUI ui)
    {
        running = true;
        BatchFinished = false;
        NexusPage original = ui.NavigationUI.CurrentPage;
        int gems = ui.currency.gems;
        int heroes = ui.inventory.Heroes.Count;
        var memberIds = new List<string>(ui.Party.MemberIds);
        var issues = new List<string>();
        try
        {
            Transform canvas = ui.gemsText.GetComponentInParent<Canvas>().transform;
            Transform startup = canvas.Find("StartupScreen");
            if (startup == null || ui.StartupUI == null)
                issues.Add("Tela inicial com Continuar/Novo Jogo/Configurações/Sair não foi criada.");
            else
            {
                string[] startupControls = { "Continue", "NewGame", "Settings", "Quit" };
                foreach (string control in startupControls)
                {
                    Transform controlTransform = startup.Find(control);
                    if (controlTransform == null) issues.Add("Controle ausente na tela inicial: " + control);
                    else if (!HasVisibleButtonFrame(controlTransform.GetComponent<Button>()))
                        issues.Add("Botão inicial sem moldura geométrica visível: " + control + ".");
                }
                string startupCapture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v035-startup-ui.png"));
                if (!CaptureFullCanvas(canvas.GetComponent<Canvas>(), startupCapture))
                    issues.Add("A captura da nova tela inicial ficou vazia.");
                Button settingsButton = startup.Find("Settings")?.GetComponent<Button>();
                if (settingsButton != null)
                {
                    settingsButton.onClick.Invoke();
                    yield return null;
                    Transform settingsPanel = startup.Find("SettingsPanel");
                    if (settingsPanel == null || !settingsPanel.gameObject.activeSelf || startup.Find("Continue").gameObject.activeSelf ||
                        startup.Find("NewGame").gameObject.activeSelf || startup.Find("Quit").gameObject.activeSelf)
                        issues.Add("Configurações não abriu como modal isolado; elementos do menu continuam sobrepostos.");
                    Button back = settingsPanel?.Find("Back")?.GetComponent<Button>();
                    if (back != null) back.onClick.Invoke();
                    yield return null;
                }
                ui.StartupUI.DismissForAutomatedTest();
                yield return null;
                if (ui.StartupUI.Visible) issues.Add("A tela inicial não liberou a entrada no Nexus.");
            }
            Transform diagnostic = canvas.Find("ResultsStatus");
            if (diagnostic != null && diagnostic.gameObject.activeSelf)
                issues.Add("O diagnóstico F8 deveria iniciar oculto para jogadores comuns.");
            if (canvas.GetComponent<AnimeUiPolish>() == null)
                issues.Add("O acabamento anime global da interface não foi aplicado ao Canvas.");
            if (Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1") == null || canvas.Find("__ManhwaGlobalBackdrop") == null)
                issues.Add("A direção visual manhwa não foi importada/aplicada como fundo global.");
            Transform advancedPull = canvas.Find("PullAdvanced");
            if (advancedPull == null || !advancedPull.GetComponentInChildren<Text>().text.Contains("500 GEMAS") ||
                !advancedPull.GetComponentInChildren<Text>().text.Contains("2–5★"))
                issues.Add("Invocação Avançada de 500 gemas e 2–5 estrelas não foi criada corretamente.");
            foreach (string pullName in new[] { "PullOnce", "PullTen", "PullAdvanced" })
            {
                Button pull = canvas.Find(pullName)?.GetComponent<Button>();
                if (!HasVisibleButtonFrame(pull))
                    issues.Add("Botão principal sem caixa/contorno visível: " + pullName + ".");
            }
            foreach (BattlefieldType field in System.Enum.GetValues(typeof(BattlefieldType)))
                if (Resources.Load<Texture2D>(BattlefieldRules.TextureResourcePath(field)) == null)
                    issues.Add("Textura de campo ausente: " + field);
            Transform tabRoot = canvas.Find("NexusTabs");
            Transform trainingRoster = canvas.Find("NexusFacilities/NexusBaseMap/TrainingRoster");
            if (trainingRoster == null)
                issues.Add("O Campo de Treino não criou o seletor próprio de heróis.");
            else
            {
                Canvas trainingCanvas = trainingRoster.GetComponent<Canvas>();
                if (trainingCanvas == null || !trainingCanvas.overrideSorting || trainingCanvas.sortingOrder < 200)
                    issues.Add("O seletor do Campo de Treino não possui camada modal acima do contexto da construção.");
                System.Reflection.MethodInfo refreshTraining = typeof(NexusNavigationUI).GetMethod("RefreshTrainingSelection",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                trainingRoster.gameObject.SetActive(true);
                refreshTraining?.Invoke(ui.NavigationUI, new object[] { null });
                yield return null;
                Canvas.ForceUpdateCanvases();
                for (int focus = 0; focus < 4; focus++)
                    if (trainingRoster.Find("Focus_" + focus) == null ||
                        !HasVisibleButtonFrame(trainingRoster.Find("Focus_" + focus).GetComponent<Button>()))
                        issues.Add("Foco ausente no seletor de treinamento: " + focus + ".");
                Transform trainingContent = trainingRoster.Find("HeroRows/Viewport/Content");
                if (trainingContent == null)
                    issues.Add("A lista rolável de heróis do treinamento não foi criada.");
                else if (ui.inventory.GetLivingHeroes().Count > 0 && trainingContent.childCount == 0)
                    issues.Add("O seletor de treinamento não listou os heróis vivos.");
                Button weaponFocus = trainingRoster.Find("Focus_3")?.GetComponent<Button>();
                weaponFocus?.onClick.Invoke();
                yield return null;
                Canvas.ForceUpdateCanvases();
                if (!trainingRoster.gameObject.activeSelf || trainingRoster.GetSiblingIndex() != trainingRoster.parent.childCount - 1)
                    issues.Add("Alterar o foco do treino reabriu/cobriu o seletor com o contexto da construção.");
                string trainingCapture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v035-training-ui.png"));
                if (!CaptureFullCanvas(canvas.GetComponent<Canvas>(), trainingCapture))
                    issues.Add("A captura visual do seletor de treinamento ficou vazia ou sem contraste.");
                trainingRoster.gameObject.SetActive(false);
            }
            // Team management is intentionally a Preparation subtab rather
            // than a permanent top-level button.
            NexusPage[] journey = { NexusPage.Altar, NexusPage.Heroes, NexusPage.Nexus, NexusPage.Equipment, NexusPage.CombatShop, NexusPage.Preparation,
                NexusPage.Mission, NexusPage.Altar, NexusPage.Heroes, NexusPage.Altar };
            int altarCount = -1;
            bool cardFlipVerified = false;
            bool rosterFlipVerified = false;
            foreach (NexusPage destination in journey)
            {
                string tabName = destination == NexusPage.Altar ? "TabAltar" : destination == NexusPage.Heroes ? "TabHeroes" :
                    destination == NexusPage.Equipment ? "TabEquipment" :
                    destination == NexusPage.Party ? "TabParty" : destination == NexusPage.Nexus ? "TabNexus" :
                    destination == NexusPage.Preparation ? "TabPreparation" : destination == NexusPage.CombatShop ? "TabCombatShop" : "TabMission";
                Button tab = tabRoot.Find(tabName).GetComponent<Button>();
                tab.onClick.Invoke();
                if (destination == NexusPage.Altar)
                {
                    Transform heroMode = canvas.Find("AltarModeSelector/HeroMode");
                    if (heroMode != null) heroMode.GetComponent<Button>().onClick.Invoke();
                }
                yield return null;
                yield return null;
                yield return null;
                Canvas.ForceUpdateCanvases();
                if (ui.NavigationUI.CurrentPage != destination) issues.Add("A aba não abriu: " + destination);
                if (destination != NexusPage.Nexus && !ButtonReceivesRaycast(tab)) issues.Add("A aba está coberta ou não recebe clique: " + destination);
                if (canvas.Find("HeroesInventory").gameObject.activeSelf != (destination == NexusPage.Heroes))
                    issues.Add("Visibilidade incorreta do inventário.");
                if (canvas.Find("EquipmentInventory").gameObject.activeSelf != (destination == NexusPage.Equipment))
                    issues.Add("Visibilidade incorreta do inventário de equipamentos.");
                if (canvas.Find("PartyFormation").gameObject.activeSelf != (destination == NexusPage.Party))
                    issues.Add("Visibilidade incorreta da equipe.");
                if (canvas.Find("NexusFacilities").gameObject.activeSelf != (destination == NexusPage.Nexus))
                    issues.Add("Visibilidade incorreta das instalações do Nexus.");
                if (canvas.Find("PreparationPanel").gameObject.activeSelf != (destination == NexusPage.Preparation))
                    issues.Add("Visibilidade incorreta da preparação.");
                if (canvas.Find("MissionPanel").gameObject.activeSelf != (destination == NexusPage.Mission))
                    issues.Add("Visibilidade incorreta da torre.");
                if (canvas.Find("CombatShop").gameObject.activeSelf != (destination == NexusPage.CombatShop))
                    issues.Add("Visibilidade incorreta da Loja de Combate global.");
                if (ui.resultsScrollRect.gameObject.activeInHierarchy != (destination == NexusPage.Altar))
                    issues.Add("Visibilidade incorreta do altar.");

                if (destination == NexusPage.Heroes && !rosterFlipVerified && ui.inventory.GetLivingHeroes().Count > 0)
                {
                    var collection=ui.NavigationUI.HeroCollection;
                    HeroRosterCardView rosterCard = canvas.Find("HeroesInventory").GetComponentInChildren<HeroRosterCardView>();
                    for(int wait=0;wait<12 && rosterCard!=null && rosterCard.Portrait.texture==null;wait++)yield return null;
                    if (rosterCard == null || rosterCard.Portrait.texture == null)
                        issues.Add("A lista de heróis não usa a imagem fixa persistente da carta.");
                    else
                    {
                        collection.Select(rosterCard.Hero);collection.ToggleSelectedModel();
                        if (collection.SelectedModel == null ||
                            !PreviewRenderer.Instance.IsFullyFramed(collection.SelectedModel))
                            issues.Add("Clicar na carta da lista não a virou para o modelo 3D.");
                        collection.ToggleSelectedModel();
                        if (collection.SelectedModel != null)
                            issues.Add("A carta da lista não voltou ao retrato fixo.");
                    }
                    rosterFlipVerified = true;
                }

                ResultSlot[] slots = ui.resultsContainer.GetComponentsInChildren<ResultSlot>();
                if (destination == NexusPage.Altar)
                {
                    if (altarCount < 0) altarCount = slots.Length;
                    else if (slots.Length != altarCount) issues.Add("Quantidade de resultados mudou ao voltar ao altar.");
                    foreach (ResultSlot slot in slots)
                    {
                        Texture2D portrait = slot.previewRaw.texture as Texture2D;
                        if (portrait == null || slot.FixedPortrait != portrait)
                            issues.Add("Retrato fixo não foi recuperado ao retornar ao altar.");
                        if (slot.detailsButton == null)
                            issues.Add("A carta não possui botão FICHA separado.");
                    }
                    if (!cardFlipVerified && slots.Length > 0)
                    {
                        ResultSlot card = slots[0];
                        if (!ButtonReceivesRaycast(card.detailsButton))
                            issues.Add("O botão FICHA da primeira carta visível está coberto ou não recebe clique.");
                        card.OnViewClicked();
                        if (card.ActivePreview == null || card.previewRaw.texture is Texture2D ||
                            !PreviewRenderer.Instance.IsFullyFramed(card.ActivePreview))
                            issues.Add("Virar a carta não exibiu o modelo 3D vivo e enquadrado.");
                        card.OnViewClicked();
                        if (card.ActivePreview != null || card.previewRaw.texture != card.FixedPortrait)
                            issues.Add("Virar a carta novamente não restaurou a imagem fixa.");
                        cardFlipVerified = true;
                    }
                    Transform equipmentMode = canvas.Find("AltarModeSelector/EquipmentMode");
                    Transform equipmentPanel = canvas.Find("EquipmentSummonResults");
                    Transform equipmentOne = canvas.Find("PullEquipmentOnce");
                    if (equipmentMode == null || equipmentPanel == null || equipmentOne == null)
                        issues.Add("Altar de equipamentos ou seus controles estão ausentes.");
                    else
                    {
                        equipmentMode.GetComponent<Button>().onClick.Invoke();
                        yield return null;
                        if (!equipmentPanel.gameObject.activeSelf || ui.resultsScrollRect.gameObject.activeInHierarchy)
                            issues.Add("Alternância HERÓIS/EQUIPAMENTOS não isolou os dois resultados.");
                        if (!ButtonReceivesRaycast(equipmentOne.GetComponent<Button>()))
                            issues.Add("O botão de invocar equipamento está coberto ou não recebe clique.");
                        Transform equipmentRows = equipmentPanel.Find("EquipmentScroll/Viewport/Content");
                        Button equipmentDetails = equipmentRows == null ? null : equipmentRows.GetComponentInChildren<Button>();
                        if (equipmentDetails != null)
                        {
                            equipmentDetails.onClick.Invoke();
                            yield return null;
                            Transform detailsRoot = canvas.Find("EquipmentDetails");
                            if (detailsRoot == null || !detailsRoot.gameObject.activeSelf)
                                issues.Add("Detalhes do equipamento não abriu pelo Arsenal.");
                            else
                            {
                                Button closeEquipment = detailsRoot.Find("Record/Close").GetComponent<Button>();
                                closeEquipment.onClick.Invoke();
                                if (detailsRoot.gameObject.activeSelf) issues.Add("Detalhes do equipamento não fechou.");
                            }
                        }
                        canvas.Find("AltarModeSelector/HeroMode").GetComponent<Button>().onClick.Invoke();
                        yield return null;
                    }
                }
                else if (slots.Length != 0) issues.Add("Cards do altar permaneceram ativos em outra aba.");

                if (destination == NexusPage.Nexus)
                {
                    RawImage mural = canvas.Find("NexusFacilities/NexusMural").GetComponent<RawImage>();
                    if (mural.texture == null) issues.Add("Textura procedural do Nexus não foi carregada.");
                    Transform legacyAdmin = canvas.Find("NexusFacilities/LegacyNexusAdmin");
                    if (legacyAdmin == null || legacyAdmin.gameObject.activeInHierarchy)
                        issues.Add("O painel administrativo legado ainda está visível por trás do Nexus.");
                    Transform worldViewport = canvas.Find("NexusFacilities/NexusBaseMap/NexusWorldViewport");
                    if (worldViewport == null)
                        issues.Add("Base 3D principal ausente.");
                    else
                    {
                        yield return null;
                        NexusWorldView worldView = worldViewport.GetComponent<NexusWorldView>();
                        if (!worldViewport.gameObject.activeInHierarchy || worldView == null || !worldView.TextureReady)
                            issues.Add("A câmera da base 3D não alimentou o viewport.");
                        if (worldView != null && !worldView.GuaranteedGroundReady)
                            issues.Add("O chão do Nexus não foi criado com material válido.");
                        if (worldView != null && !worldView.GroundArtApplied)
                            issues.Add("A arte NexusStoneAnimeV2 não está aplicada à malha 3D do Nexus.");
                        if (worldView != null && !worldView.ModernArchitectureReady)
                            issues.Add("Nem todas as instalações receberam a arquitetura anime estilizada (" +
                                worldView.StylizedBuildingCount + "/" + worldView.BuildingCount + ").");
                        if (worldView != null)
                        {
                            string nexusCapture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v029-nexus.png"));
                            if (!worldView.CaptureFrame(nexusCapture))
                                issues.Add("A captura do Nexus está vazia/uniforme (faixa visual " + worldView.LastCaptureVisualRange.ToString("0.000") + ").");
                        }
                        if (heroes > 0 && worldView != null && worldView.ResidentCount == 0)
                            issues.Add("A base 3D não instanciou os heróis vivos.");
                        if (!worldViewport.GetComponent<RawImage>().raycastTarget || worldView == null || worldView.BuildingCount < 7)
                            issues.Add("A base principal não oferece seleção clicável e as sete construções iniciais persistentes.");
                        Transform quickBar = canvas.Find("NexusFacilities/NexusBaseMap/QuickBar");
                        Transform context = canvas.Find("NexusFacilities/NexusBaseMap/BuildingContext");
                        Transform edit = canvas.Find("NexusFacilities/NexusBaseMap/EditControls");
                        Transform catalog = canvas.Find("NexusFacilities/NexusBaseMap/ConstructionCatalog");
                        if (quickBar == null || context == null || edit == null || catalog == null)
                            issues.Add("HUD contextual de construção está incompleto.");
                        else
                        {
                            foreach (Button quickButton in quickBar.GetComponentsInChildren<Button>(true))
                                if (!HasVisibleButtonFrame(quickButton))
                                    issues.Add("Botão da barra principal sem caixa/contorno visível: " + quickButton.name + ".");

                            Button openSynthesis = quickBar.Find("Synthesis")?.GetComponent<Button>();
                            if (quickBar.Find("CombatShop")?.GetComponent<Button>() == null)
                                issues.Add("A Loja de Combate não possui entrada na barra rápida do Nexus.");
                            if (openSynthesis == null) issues.Add("A Câmara de Síntese não possui entrada na barra principal.");
                            else
                            {
                                openSynthesis.onClick.Invoke();
                                yield return null;
                                Canvas.ForceUpdateCanvases();
                                Transform chamber = canvas.Find("SynthesisChamber");
                                Image backdrop = chamber?.Find("OpaqueBackdrop")?.GetComponent<Image>();
                                if (chamber == null || !chamber.gameObject.activeInHierarchy || backdrop == null ||
                                    backdrop.color.a < 0.99f || !backdrop.raycastTarget)
                                    issues.Add("A Câmara de Síntese não abriu como modal opaco e bloqueante.");
                                else
                                {
                                    if (legacyAdmin != null && legacyAdmin.gameObject.activeInHierarchy)
                                        issues.Add("A tela administrativa legada reapareceu dentro da Câmara de Síntese.");
                                    foreach (Button chamberButton in chamber.GetComponentsInChildren<Button>(false))
                                    {
                                        // Remake scopes use creation-time filled controls, not the
                                        // legacy four luminous border objects on every button.
                                        var plate = chamberButton.targetGraphic as Image;
                                        if (plate == null || !plate.enabled || plate.color.a < .75f)
                                            issues.Add("Controle da Câmara sem fundo legível: " + chamberButton.name + ".");
                                        if (chamberButton.interactable && ButtonInsideClip(chamberButton) && !ButtonReceivesRaycast(chamberButton))
                                            issues.Add("Controle da Câmara não recebe clique: " + chamberButton.name + ".");
                                    }
                                    Button closeChamber = System.Array.Find(chamber.GetComponentsInChildren<Button>(false), b => b.name == "Close");
                                    if (closeChamber != null) closeChamber.onClick.Invoke();
                                    yield return null;
                                    if (chamber.gameObject.activeSelf || !worldViewport.gameObject.activeInHierarchy)
                                        issues.Add("Fechar a Câmara não retornou corretamente ao Nexus.");
                                }
                            }
                        }
                        if (worldView != null && worldView.GridVisible)
                            issues.Add("A grade do Nexus apareceu fora do modo de edição.");
                        if (worldView != null && EventSystem.current != null)
                        {
                            string residentPositionsBeforeClick = worldView.ResidentPositionSignature;
                            RectTransform viewportRect = worldViewport as RectTransform;
                            Vector2 center = RectTransformUtility.WorldToScreenPoint(null,
                                viewportRect.TransformPoint(viewportRect.rect.center));
                            float yawBefore = worldView.CameraYaw;
                            var rotateDrag = new PointerEventData(EventSystem.current)
                            {
                                position = center,
                                button = PointerEventData.InputButton.Right
                            };
                            worldView.OnBeginDrag(rotateDrag);
                            rotateDrag.position = center + new Vector2(120f, 0f);
                            worldView.OnDrag(rotateDrag);
                            worldView.OnEndDrag(rotateDrag);
                            if (Mathf.Abs(Mathf.DeltaAngle(yawBefore, worldView.CameraYaw)) < 10f)
                                issues.Add("Arrastar com o botão direito não girou livremente a câmera do Nexus.");
                            Vector2 buildingPoint;
                            bool projectedBuilding = worldView.TryGetBuildingScreenPoint(NexusBuildingType.TowerGate, out buildingPoint) ||
                                worldView.TryGetBuildingScreenPoint(NexusBuildingType.NexusCore, out buildingPoint);
                            var selectClick = new PointerEventData(EventSystem.current)
                            {
                                position = projectedBuilding ? buildingPoint : center,
                                button = PointerEventData.InputButton.Left
                            };
                            worldView.OnPointerClick(selectClick);
                            // EndDrag deliberately consumes the synthetic click
                            // dispatched by EventSystem. The next real click must
                            // immediately select the projected installation.
                            if (worldView.SelectedBuilding == null) worldView.OnPointerClick(selectClick);
                            if (worldView.SelectedBuilding == null)
                                issues.Add("Construções não voltaram a ser selecionáveis depois de navegar e girar a câmera.");
                            if (residentPositionsBeforeClick != worldView.ResidentPositionSignature)
                                issues.Add("Clicar/selecionar na base reiniciou a posição dos heróis residentes.");
                        }
                        if (quickBar != null && catalog != null && worldView != null)
                        {
                            GameSaveData buildFixture = GameSaveService.Current;
                            int originalBuildGems = buildFixture.gems;
                            buildFixture.gems = Math.Max(buildFixture.gems,
                                NexusBuildingCatalog.Get(NexusBuildingType.Inn).buildGemCost);
                            quickBar.Find("Build").GetComponent<Button>().onClick.Invoke();
                            yield return null;
                            if (!catalog.gameObject.activeSelf) issues.Add("O catálogo de construções não abriu.");
                            Transform garden = catalog.Find("Rows/Viewport/Content/Build_Inn/Choose");
                            if (garden == null || !garden.GetComponent<Button>().interactable)
                                issues.Add("Um segundo Dormitório não está disponível como construção atual.");
                            else
                            {
                                garden.GetComponent<Button>().onClick.Invoke();
                                yield return null;
                                if (!worldView.IsEditing || !worldView.GridVisible || !edit.gameObject.activeSelf)
                                    issues.Add("A prévia de construção não ativou grade e controles de confirmação.");
                                if (worldView.PreviewPinned || edit.Find("Confirm").GetComponent<Button>().interactable)
                                    issues.Add("A construção pôde ser confirmada antes de fixar a prévia no terreno.");
                                edit.Find("Cancel").GetComponent<Button>().onClick.Invoke();
                                yield return null;
                                if (worldView.IsEditing || worldView.GridVisible)
                                    issues.Add("Cancelar construção não ocultou a grade nem preservou a base.");
                            }
                            buildFixture.gems = originalBuildGems;
                            if (GameSaveService.IsValidationSession && NexusBaseRules.FindFirst(buildFixture, NexusBuildingType.Smithy) == null)
                            {
                                NexusBuildingState core = NexusBaseRules.FindFirst(buildFixture, NexusBuildingType.NexusCore);
                                NexusBuildingState arsenal = NexusBaseRules.FindFirst(buildFixture, NexusBuildingType.Forge);
                                if (core != null) core.level = Math.Max(2, core.level);
                                if (arsenal != null) arsenal.level = Math.Max(2, arsenal.level);
                                buildFixture.nexusBuildings.Add(new NexusBuildingState
                                {
                                    instanceId = "smoke-smithy", type = NexusBuildingType.Smithy,
                                    level = 1, gridX = 1, gridZ = -4
                                });
                            }
                            ui.currency.RefreshFromSave();
                        }
                    }
                }
                else if (destination == NexusPage.CombatShop)
                {
                    string shopCapture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v035-shop-ui.png"));
                    if (!CaptureFullCanvas(canvas.GetComponent<Canvas>(), shopCapture))
                        issues.Add("A captura da Loja de Combate global ficou vazia.");
                }

                if (destination == NexusPage.Equipment)
                {
                    Transform inventory = canvas.Find("EquipmentInventory");
                    if (inventory.Find("CategoryFilter") == null || inventory.Find("TypeFilter") == null || inventory.Find("EquipmentOrder") == null)
                        issues.Add("Filtros do inventário de equipamentos estão ausentes.");
                    Transform equipmentRows = inventory.Find("EquipmentRows/Viewport/Content");
                    if (equipmentRows == null) issues.Add("Lista completa de equipamentos está ausente.");
                    else
                    {
                        Button itemDetails = null;
                        foreach (Button candidate in equipmentRows.GetComponentsInChildren<Button>())
                            if (candidate.name == "Details") { itemDetails = candidate; break; }
                        if (itemDetails != null)
                        {
                            itemDetails.onClick.Invoke();
                            yield return null;
                            Transform inventoryDetails = canvas.Find("EquipmentInventoryDetails");
                            if (inventoryDetails == null || !inventoryDetails.gameObject.activeSelf)
                                issues.Add("Detalhes não abriu pelo inventário completo de equipamentos.");
                            else inventoryDetails.Find("Record/Close").GetComponent<Button>().onClick.Invoke();
                        }
                    }
                    Transform crafting = canvas.Find("EquipmentCrafting");
                    Button openCrafting = inventory.Find("OpenCrafting")?.GetComponent<Button>();
                    if (crafting == null || openCrafting == null)
                        issues.Add("A Oficina de fabricação não está conectada ao inventário.");
                    else
                    {
                        bool craftingUnlocked = NexusBaseRules.FindFirst(GameSaveService.Current, NexusBuildingType.EquipmentWorkshop) != null ||
                            NexusBaseRules.FindFirst(GameSaveService.Current, NexusBuildingType.Smithy) != null;
                        openCrafting.onClick.Invoke();
                        yield return null;
                        Text preview = crafting.Find("Preview")?.GetComponent<Text>();
                        if (craftingUnlocked && (!crafting.gameObject.activeSelf || preview == null ||
                            !preview.text.Contains("CHANCE DE CRIAR") || !preview.text.Contains("ROLETA DE RANK")))
                            issues.Add("A fabricação não mostrou chance e fatores antes da confirmação.");
                        if (!craftingUnlocked && crafting.gameObject.activeSelf)
                            issues.Add("A fabricação abriu sem Forja ou Oficina construída.");
                        if (crafting.gameObject.activeSelf) crafting.Find("Close").GetComponent<Button>().onClick.Invoke();
                    }
                }

                if (destination == NexusPage.Preparation && heroes > 0)
                {
                    Button partySubtab = canvas.Find("PreparationPanel/PartySubtab")?.GetComponent<Button>();
                    if (partySubtab == null)
                        issues.Add("Montar equipe não existe como subaba de Preparar.");
                    else
                    {
                        partySubtab.onClick.Invoke();
                        yield return null;
                        Transform partyPanel = canvas.Find("PartyFormation");
                        if (ui.NavigationUI.CurrentPage != NexusPage.Party || partyPanel == null || !partyPanel.gameObject.activeSelf)
                            issues.Add("A subaba MONTAR EQUIPE não abriu a formação.");
                        else
                        {
                            Transform partyRowsRoot = canvas.Find("PartyFormation/PartyRows/Viewport/Content");
                            Button duty = null;
                            if (partyRowsRoot != null)
                                foreach (Button candidate in partyRowsRoot.GetComponentsInChildren<Button>(true))
                                    if (candidate.name == "Duty") { duty = candidate; break; }
                            if (duty == null && ui.Party.Count > 0)
                                issues.Add("A função individual do integrante não pode ser escolhida na equipe.");
                        }
                        Button backToPreparation = canvas.Find("PartyFormation/BackPreparation")?.GetComponent<Button>();
                        if (backToPreparation != null) backToPreparation.onClick.Invoke();
                        yield return null;
                        if (ui.NavigationUI.CurrentPage != NexusPage.Preparation)
                            issues.Add("Voltar da equipe não retornou à preparação.");
                    }
                    Transform weaponSlot = canvas.Find("PreparationPanel/MainHand");
                    Transform offhandSlot = canvas.Find("PreparationPanel/OffHand");
                    Transform equipmentSelector = canvas.Find("EquipmentSelection");
                    if (weaponSlot == null || offhandSlot == null || equipmentSelector == null)
                        issues.Add("A seleção PRINCIPAL/SECUNDÁRIA está ausente.");
                    else
                    {
                        weaponSlot.GetComponent<Button>().onClick.Invoke();
                        yield return null;
                        if (!equipmentSelector.gameObject.activeSelf)
                            issues.Add("O Arsenal de seleção não abriu pelo slot de arma.");
                        else
                        {
                            Button closeSelector = equipmentSelector.Find("Close").GetComponent<Button>();
                            if (!ButtonReceivesRaycast(closeSelector)) issues.Add("O botão VOLTAR do Arsenal não recebe clique.");
                            closeSelector.onClick.Invoke();
                            if (equipmentSelector.gameObject.activeSelf) issues.Add("O Arsenal de seleção não fechou.");
                        }
                    }
                }

                if (destination == NexusPage.Party && ui.Party.Count > 0)
                {
                    Transform partyRowsRoot = canvas.Find("PartyFormation/PartyRows/Viewport/Content");
                    Button duty = null;
                    if (partyRowsRoot != null)
                        foreach (Button candidate in partyRowsRoot.GetComponentsInChildren<Button>(true))
                            if (candidate.name == "Duty") { duty = candidate; break; }
                    if (duty == null) issues.Add("A função individual do integrante não pode ser escolhida na tela de equipe.");
                    else
                    {
                        string beforeDuty = duty.GetComponentInChildren<Text>().text;
                        duty.onClick.Invoke();
                        yield return null;
                        Button refreshedDuty = null;
                        partyRowsRoot = canvas.Find("PartyFormation/PartyRows/Viewport/Content");
                        if (partyRowsRoot != null)
                            foreach (Button candidate in partyRowsRoot.GetComponentsInChildren<Button>(true))
                                if (candidate.name == "Duty") { refreshedDuty = candidate; break; }
                        if (refreshedDuty == null || refreshedDuty.GetComponentInChildren<Text>().text == beforeDuty)
                            issues.Add("O botão de função não alterou a atribuição do integrante.");
                    }
                }

                if (destination == NexusPage.Heroes && heroes > 0)
                {
                    // Exercise the real Details handler and close back to the inventory.
                    var collection=ui.NavigationUI.HeroCollection;
                    Button details = collection.Results.Count==0 ? null : HeroRosterTestAccess.Action(collection.Results[0].instanceId,"OpenFullHeroDetails");
                    if (details != null && HeroPreviewPanel.Instance != null)
                    {
                        details.onClick.Invoke();
                        yield return null;
                        if (!HeroPreviewPanel.Instance.panelRoot.activeSelf) issues.Add("Detalhes não abriu pelo inventário.");
                        HeroPreviewPanel.Instance.closeButton.onClick.Invoke();
                        if (HeroPreviewPanel.Instance.panelRoot.activeSelf || ui.NavigationUI.CurrentPage != NexusPage.Heroes)
                            issues.Add("Fechar Detalhes não retornou ao inventário.");
                    }
                }
            }
            if (ui.currency.gems != gems || ui.inventory.Heroes.Count != heroes ||
                string.Join(",", memberIds) != string.Join(",", ui.Party.MemberIds))
                issues.Add("Gemas, inventário ou equipe mudaram durante a navegação.");
            if (GameSaveService.IsValidationSession)
            {
                GameSaveData validation = GameSaveService.Current;
                HeroInstance navigator = validation.heroes.Find(hero => hero != null && hero.isAlive);
                if (navigator == null)
                {
                    navigator = new HeroInstance
                    {
                        instanceId = "navmesh-smoke-hero", displayName = "Navegador de teste", profession = "Batedor",
                        role = HeroRole.Vanguard, temperament = HeroTemperament.Disciplined, starGrade = 1, level = 1,
                        maxHealth = 90, currentHealth = 90, attack = 12, defense = 7, focus = 6, agility = 9,
                        strength = 10, resistance = 8, intelligence = 6, willpower = 8, courage = 60, teamwork = 60,
                        morale = 70, trust = 40, isAlive = true, visualSeed = 98231
                    };
                    HeroIdentityRules.UpgradeHero(navigator);
                    validation.heroes.Add(navigator);
                }
                HeroInstance observer = validation.heroes.Find(hero => hero != null && hero.isAlive && hero.instanceId != navigator.instanceId);
                if (observer == null)
                {
                    observer = new HeroInstance
                    {
                        instanceId = "camera-smoke-hero", displayName = "Sentinela de teste", profession = "Guarda",
                        role = HeroRole.Guardian, temperament = HeroTemperament.Cautious, starGrade = 1, level = 1,
                        maxHealth = 98, currentHealth = 98, attack = 10, defense = 10, focus = 6, agility = 7,
                        strength = 9, resistance = 11, intelligence = 6, willpower = 9, courage = 58, teamwork = 66,
                        morale = 72, trust = 42, isAlive = true, visualSeed = 77331
                    };
                    HeroIdentityRules.UpgradeHero(observer);
                    validation.heroes.Add(observer);
                }
                validation.activeMission = null;
                validation.missionInProgress = false;
                validation.tutorialCompleted = true;
                validation.combatControlMode = CombatControlMode.Automatic;
                validation.partyHeroIds.Clear();
                validation.partyHeroIds.Add(navigator.instanceId);
                validation.partyHeroIds.Add(observer.instanceId);
                ui.Expedition.StartOrResume();
                yield return null;
                yield return null;
                MissionRun openWorld = validation.activeMission;
                if (openWorld == null || !openWorld.openWorld || openWorld.choosingRoute || openWorld.awaitingRoomChoice)
                    issues.Add("O andar novo não entrou diretamente no mapa contínuo.");
                Transform briefingPopup = canvas.Find("ExpeditionScreen/MissionBriefingPopup");
                if (briefingPopup == null || !briefingPopup.gameObject.activeSelf ||
                    briefingPopup.Find("Enter") == null)
                    issues.Add("A missão conhecida não exibiu o popup de tipo e objetivo antes da entrada.");
                else
                {
                    briefingPopup.Find("Enter").GetComponent<Button>().onClick.Invoke();
                    yield return null;
                    if (ui.Expedition.SimulationPaused || !openWorld.briefingAcknowledged)
                        issues.Add("Confirmar o briefing não iniciou o andar.");
                }
                if (!ui.Expedition.TacticalNavigationReady || ui.Expedition.TacticalNavigationProbeCorners < 2)
                    issues.Add("O NavMesh tático não foi construído ou não encontrou uma rota válida.");
                if (!ui.Expedition.TacticalAvoidanceVerified)
                    issues.Add("O NavMesh não demonstrou desvio real ao redor de um obstáculo do mapa.");
                int expectedObstacleMinimum = openWorld != null && openWorld.mapScale == MissionMapScale.Interior ? 6 :
                    openWorld != null && openWorld.mapScale == MissionMapScale.Compact ? 8 : 12;
                if (openWorld == null || openWorld.tacticalObstacles == null || openWorld.tacticalObstacles.Count < expectedObstacleMinimum)
                    issues.Add("O mapa contínuo não possui obstáculos táticos persistentes suficientes para sua escala.");
                ArenaTargetInput arenaInput = null;
                foreach (ArenaTargetInput candidate in Resources.FindObjectsOfTypeAll<ArenaTargetInput>())
                    if (candidate != null && candidate.gameObject.activeInHierarchy) { arenaInput = candidate; break; }
                ExpeditionArenaView arenaView = arenaInput == null ? null : arenaInput.owner;
                if (arenaView == null || !arenaView.FreeCombatCameraReady)
                    issues.Add("A câmera orbital do combate não foi inicializada.");
                else
                {
                    if (!arenaView.GroundArtApplied)
                        issues.Add("A textura artística do bioma não está aplicada à malha 3D da arena.");
                    if (!arenaView.GroundUsesRepeatedUvGrid)
                        issues.Add("O piso da arena não usa malha ladrilhada com UV reiniciada por célula.");
                    float yawBefore = arenaView.CameraYaw;
                    float pitchBefore = arenaView.CameraPitch;
                    float zoomBefore = arenaView.CameraZoom;
                    arenaView.OrbitCamera(new Vector2(42f, -18f));
                    arenaView.ZoomCamera(1f);
                    if (Mathf.Abs(Mathf.DeltaAngle(yawBefore, arenaView.CameraYaw)) < 1f || Mathf.Approximately(pitchBefore, arenaView.CameraPitch))
                        issues.Add("Arrastar com o botão direito não altera yaw e pitch da câmera de combate.");
                    if (!(arenaView.CameraZoom < zoomBefore))
                        issues.Add("A roda do mouse não altera o zoom da câmera de combate.");
                    arenaView.SetCameraFocus(observer.instanceId);
                    if (arenaView.FocusedHeroId != observer.instanceId)
                        issues.Add("O modo automático não aceitou a troca explícita do aliado focal.");
                    yield return null;
                    bool visibleFocusIndicator = false;
                    foreach (Transform candidate in Resources.FindObjectsOfTypeAll<Transform>())
                        if (candidate != null && candidate.name == "CameraFocusIndicator" && candidate.gameObject.activeInHierarchy)
                        { visibleFocusIndicator = true; break; }
                    if (!visibleFocusIndicator)
                        issues.Add("O aliado focal não possui indicador visual ativo na arena.");
                    arenaView.CycleCameraFocus(1);
                    if (arenaView.FocusedHeroId == observer.instanceId)
                        issues.Add("Os botões/Tab não alternam o aliado focal no combate automático.");
                    if (!(arenaInput is IPointerDownHandler) || !(arenaInput is IDragHandler) || !(arenaInput is IScrollHandler))
                        issues.Add("A arena não recebe arrasto direito e roda do mouse.");
                    Transform previousFocus = canvas.Find("ExpeditionScreen/PreviousCameraFocus");
                    Transform nextFocus = canvas.Find("ExpeditionScreen/NextCameraFocus");
                    if (previousFocus == null || nextFocus == null || !previousFocus.GetComponent<Button>().interactable || !nextFocus.GetComponent<Button>().interactable)
                        issues.Add("Os controles visíveis para trocar o aliado focal estão ausentes ou indisponíveis.");
                }
                string capturePath = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v029-arena.png"));
                if (!ui.Expedition.CaptureArenaFrame(capturePath))
                    issues.Add("A captura da arena está vazia/uniforme; o RenderTexture não comprova o cenário 3D.");
                if (openWorld != null)
                {
                    string fullHudCapture = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../Logs/v035-combat-hud.png"));
                    if (!CaptureFullCanvas(canvas.GetComponent<Canvas>(), fullHudCapture))
                        issues.Add("A captura do HUD completo ficou vazia.");
                    validation.testMode = true;
                    yield return null;
                    Transform retreat = canvas.Find("ExpeditionScreen/Retreat");
                    if (retreat == null || !retreat.gameObject.activeSelf)
                        issues.Add("O modo de teste não liberou a saída da missão em andamento.");
                    ui.Expedition.Retreat();
                    ui.Expedition.ReturnToNexus();
                    validation.testMode = false;
                    yield return null;
                }
            }
            BatchPassed = issues.Count == 0;
            BatchSummary = BatchPassed ? "Abas, Nexus 3D, construção, mapa contínuo, NavMesh e câmera orbital validados." : string.Join("\n", issues);
            if (!BatchPassed) Debug.LogError("[Navegação] FALHOU:\n" + BatchSummary);
            else Debug.Log("[Navegação] PASSOU: " + BatchSummary + " " +
                (altarCount > 0 ? "Previews recriados ao retornar." : "Sem heróis salvos: teste de previews não exercitado."));
        }
        finally
        {
            ui.NavigationUI.Show(original);
            running = false;
            BatchFinished = true;
        }
    }

    static bool ButtonReceivesRaycast(Button button)
    {
        if (EventSystem.current == null) return false;
        RectTransform rect = button.transform as RectTransform;
        Vector3 center = rect.TransformPoint(rect.rect.center);
        var pointer = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, center) };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        return hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button;
    }

    static bool ButtonInsideClip(Button button)
    {
        var rect = (RectTransform)button.transform;
        var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        Vector2 center = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, rect.TransformPoint(rect.rect.center));
        foreach (var mask in button.GetComponentsInParent<RectMask2D>())
            if (mask.isActiveAndEnabled && !RectTransformUtility.RectangleContainsScreenPoint(mask.rectTransform, center, canvas.worldCamera)) return false;
        return true;
    }

    public static bool CaptureFullCanvas(Canvas canvas, string path)
    {
        if (canvas == null) return false;
        RenderMode previousMode = canvas.renderMode;
        Camera previousCamera = canvas.worldCamera;
        float previousDistance = canvas.planeDistance;
        GameObject cameraObject = new GameObject("FullUiCaptureCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        RenderTexture target = new RenderTexture(1536, 864, 24, RenderTextureFormat.ARGB32);
        Texture2D frame = new Texture2D(1536, 864, TextureFormat.RGB24, false);
        RenderTexture previousTarget = RenderTexture.active;
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer;
            camera.targetTexture = target;
            target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0, false);
            frame.Apply(false, false);
            Color32[] pixels = frame.GetPixels32();
            byte min = 255, max = 0;
            for (int i = 0; i < pixels.Length; i += 131)
            {
                byte luminance = (byte)((pixels[i].r * 54 + pixels[i].g * 183 + pixels[i].b * 19) >> 8);
                if (luminance < min) min = luminance;
                if (luminance > max) max = luminance;
            }
            System.IO.File.WriteAllBytes(path, frame.EncodeToPNG());
            return max - min >= 24;
        }
        finally
        {
            canvas.renderMode = previousMode;
            canvas.worldCamera = previousCamera;
            canvas.planeDistance = previousDistance;
            RenderTexture.active = previousTarget;
            target.Release();
            UnityEngine.Object.Destroy(target);
            UnityEngine.Object.Destroy(frame);
            UnityEngine.Object.Destroy(cameraObject);
        }
    }

    static bool HasVisibleButtonFrame(Button button)
    {
        if (button == null) return false;
        Image image = button.targetGraphic as Image ?? button.GetComponent<Image>();
        Outline outline = button.GetComponent<Outline>();
        Transform explicitFrame = button.transform.Find("__VisibleFrame");
        return image != null && image.enabled && image.color.a >= 0.75f &&
            outline != null && outline.enabled && outline.effectColor.a >= 0.45f &&
            explicitFrame != null && explicitFrame.GetComponentsInChildren<Image>(true).Length == 4;
    }

    [MenuItem("Infinite Gacha/Testar cards x1 e x10 (Play Mode)")]
    static void Run()
    {
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (!Application.isPlaying || ui == null || running)
        {
            Debug.LogWarning("Abra GachaDemo em Play Mode antes de executar o teste (e aguarde testes em andamento).");
            return;
        }
        if (ui.resultSlotPrefab == null || ui.gemsText == null || PreviewRenderer.Instance == null)
        {
            Debug.LogError("Teste: faltam prefab, fonte ou PreviewRenderer na cena.");
            return;
        }
        ui.StartCoroutine(CheckCases(ui));
    }

    static IEnumerator CheckCases(GachaUI ui)
    {
        running = true;
        GameObject host = null;
        var issues = new List<string>();
        int initialGems = ui.currency != null ? ui.currency.gems : 0;
        int initialRoster = ui.inventory != null ? ui.inventory.Heroes.Count : 0;
        try
        {
            host = new GameObject("Gacha UI smoke check (temporário)", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            host.layer = ui.gemsText.gameObject.layer;
            Canvas canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;
            CanvasScaler scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(800f, 600f);

            // Include small and wide layouts by changing logical canvas width.
            foreach (float logicalWidth in new[] { 800f, 600f })
            {
                scaler.referenceResolution = new Vector2(logicalWidth, 600f);
                foreach (int count in new[] { 1, 10 })
                {
                    SummonResultsView view = SummonResultsView.Create(host.transform, ui.gemsText.font);
                    for (int i = 0; i < count; i++)
                    {
                        GameObject card = UnityEngine.Object.Instantiate(ui.resultSlotPrefab, view.Content, false);
                        var hero = new HeroInstance
                        {
                            instanceId = "ui_test_" + i,
                            displayName = "Herói de teste " + (i + 1),
                            starGrade = i % 7 + 1,
                            visualSeed = 1019 + i * 3571,
                            role = (HeroRole)(i % 6),
                            weapon = (HeroWeapon)(1 + i % (System.Enum.GetValues(typeof(HeroWeapon)).Length - 1)),
                            armor = (HeroArmor)(1 + i % 3)
                        };
                        card.GetComponent<ResultSlot>().SetData(hero);
                    }
                    view.Refresh(true);
                    // Wait for normal layout and camera render cycles, not just Awake.
                    yield return null;
                    yield return null;
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    CheckView(view, count, issues);

                    if (count == 10)
                    {
                        view.Scroll.verticalNormalizedPosition = 0f;
                        yield return null;
                        Canvas.ForceUpdateCanvases();
                        ResultSlot[] slots = view.Content.GetComponentsInChildren<ResultSlot>();
                        if (slots.Length == 10 && !InsideViewport(view, slots[9].viewButton.transform as RectTransform))
                            issues.Add("x10: botão do último card não alcançável ao rolar até o fim.");
                    }

                    view.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(view.gameObject);
                    yield return null;
                }
            }
            if (ui.currency != null && ui.currency.gems != initialGems)
                issues.Add("Saldo mudou durante o teste.");
            if (ui.inventory != null && ui.inventory.Heroes.Count != initialRoster)
                issues.Add("Roster mudou durante o teste.");
            if (issues.Count > 0)
                Debug.LogError("[Gacha UI teste] FALHOU:\n" + string.Join("\n", issues));
            else
                Debug.Log("[Gacha UI teste] PASSOU: x1/x10 em duas larguras, geometria, clipping, malha de texto, textura e raycast. Não é uma comparação visual de pixels. Save não foi alterado.");
        }
        finally
        {
            if (host != null) UnityEngine.Object.Destroy(host);
            running = false;
        }
    }

    static void CheckView(SummonResultsView view, int count, List<string> issues)
    {
        string prefix = "x" + count + ": ";
        if (view.CardCount != count) issues.Add(prefix + "contagem de cards incorreta.");
        if (view.Scroll.viewport.rect.width < 1 || view.Scroll.viewport.rect.height < 1)
            issues.Add(prefix + "viewport sem área.");
        if (view.GetComponentInChildren<Mask>(true) != null)
            issues.Add(prefix + "máscara antiga de stencil encontrada.");
        if (view.Scroll.verticalScrollbar != null || view.Scroll.horizontalScrollbar != null)
            issues.Add(prefix + "barra antiga ainda controla o viewport.");
        ResultSlot[] slots = view.Content.GetComponentsInChildren<ResultSlot>();
        foreach (ResultSlot slot in slots)
        {
            if (slot.nameText == null || slot.nameText.text.IndexOf("CLASSE ", StringComparison.Ordinal) < 0 ||
                slot.nameText.text.IndexOf(" ESTRELA", StringComparison.Ordinal) < 0)
                issues.Add(prefix + "resultado não revela nome, classe e raridade imediatamente.");
            RectTransform card = slot.transform as RectTransform;
            foreach (RectTransform child in new[] { slot.nameText.rectTransform, slot.previewRaw.rectTransform,
                slot.viewButton.transform as RectTransform, slot.detailsButton.transform as RectTransform })
            {
                Bounds b = RectTransformUtility.CalculateRelativeRectTransformBounds(card, child);
                if (child.rect.width < 1 || child.rect.height < 1 ||
                    b.min.x < card.rect.xMin - 1 || b.max.x > card.rect.xMax + 1 ||
                    b.min.y < card.rect.yMin - 1 || b.max.y > card.rect.yMax + 1)
                    issues.Add(prefix + child.name + " está vazio ou fora do card.");
            }
            Texture2D portrait = slot.previewRaw.texture as Texture2D;
            if (portrait == null || portrait.width < 128 || slot.FixedPortrait != portrait)
                issues.Add(prefix + "imagem fixa da frente não foi registrada para " + slot.nameText.text);
            slot.OnViewClicked();
            if (slot.ActivePreview == null || !PreviewRenderer.Instance.IsFullyFramed(slot.ActivePreview))
                issues.Add(prefix + "verso 3D cortado ou fora do enquadramento para " + slot.nameText.text);
            slot.OnViewClicked();
            if (slot.previewRaw.texture != slot.FixedPortrait || slot.ActivePreview != null)
                issues.Add(prefix + "a carta não voltou ao retrato fixo depois de virar duas vezes.");
        }
        if (slots.Length == 0) return;
        ResultSlot first = slots[0];
        if (!InsideViewport(view, first.nameText.rectTransform) || first.nameText.canvasRenderer.cull)
            issues.Add(prefix + "nome do primeiro card recortado.");
        // Unity 2022.3 returns the mesh; GetMesh has no destination parameter.
        Mesh mesh = first.nameText.canvasRenderer.GetMesh();
        if (mesh == null || mesh.vertexCount == 0)
            issues.Add(prefix + "texto sem malha renderizável.");

        if (EventSystem.current == null)
        {
            issues.Add(prefix + "EventSystem ausente.");
            return;
        }
        Vector3 center = first.viewButton.transform.TransformPoint((first.viewButton.transform as RectTransform).rect.center);
        var pointer = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, center) };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != first.viewButton)
            issues.Add(prefix + "botão Virar coberto ou não clicável.");
    }

    static bool InsideViewport(SummonResultsView view, RectTransform child)
    {
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(view.Scroll.viewport, child);
        Rect viewport = view.Scroll.viewport.rect;
        return bounds.max.x > viewport.xMin && bounds.min.x < viewport.xMax &&
               bounds.max.y > viewport.yMin && bounds.min.y < viewport.yMax;
    }
}
