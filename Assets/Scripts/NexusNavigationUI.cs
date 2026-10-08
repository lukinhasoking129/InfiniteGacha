using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum NexusPage { Altar, Heroes, Equipment, Party, Nexus, Preparation, Mission, CombatShop }

/// Persistent navigation; collection pages use light rows, with 3D only in Details.
public sealed partial class NexusNavigationUI : MonoBehaviour
{
    const int PageSize = 8;
    GachaUI ui;
    PartyManager party;
    Font font;
    GameObject heroesPanel, partyPanel;
    Text title, rosterCount, pagination, rosterMessage, partySummary, partyMessage;
    Text roleLabel, sortLabel;
    InputField search, partyNameInput;
    string duelFirstHeroId;
    bool duelSynthesisStake;
    ScrollRect rosterScroll, partyScroll;
    RectTransform rosterRows, partyRows;
    Button previous, next;
    Button[] partyTeamButtons = new Button[PartyManager.TeamCount];
    Text partyTeamHeading;
    GameObject navigationRoot;
    readonly Button[] tabs = new Button[8];
    readonly List<HeroInstance> filtered = new List<HeroInstance>();
    int page, roleFilter = -1, sortMode;
    public NexusPage CurrentPage { get; private set; }
    public bool ReturnDockOccluded => constructionCatalogPanel != null && constructionCatalogPanel.activeSelf ||
        baseEditPanel != null && baseEditPanel.activeSelf || synthesisChamberPanel != null && synthesisChamberPanel.activeSelf ||
        baseHeroCardPanel != null && baseHeroCardPanel.activeSelf || baseContextPanel != null && baseContextPanel.activeSelf ||
        researchPanel != null && researchPanel.activeSelf || staffingPanel != null && staffingPanel.activeSelf ||
        trainingSelectionPanel != null && trainingSelectionPanel.activeSelf;

    public void Initialize(GachaUI owner, PartyManager team, Canvas canvas)
    {
        ui = owner;
        party = team;
        font = ui.gemsText.font;
        title = canvas.transform.Find("SummonTitle").GetComponent<Text>();
        // Keep long titles legible beside the currency counter on small windows.
        SummonResultsView.Stretch(title.rectTransform, new Vector2(0.32f, 0.89f), new Vector2(0.96f, 0.975f));
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 14;
        title.resizeTextMaxSize = 25;

        RectTransform navigation = Rect("NexusTabs", canvas.transform, 0.055f, 0.815f, 0.945f, 0.88f);
        navigationRoot = navigation.gameObject;
        Image navigationPlate = navigation.gameObject.AddComponent<Image>();
        navigationPlate.color = new Color(0.012f, 0.025f, 0.060f, 0.88f);
        AnimeUiPolish.AddVisibleFrame(navigation, new Color(0.28f, 0.78f, 1f, 0.68f));
        tabs[0] = Button(navigation, "TabAltar", GameText.Get("nav.summon"), 0, 0, 0.13f, 1, () => Show(NexusPage.Altar));
        tabs[1] = Button(navigation, "TabHeroes", GameText.Get("nav.heroes"), 0.14f, 0, 0.27f, 1, () => Show(NexusPage.Heroes));
        tabs[2] = Button(navigation, "TabEquipment", GameText.Get("nav.items"), 0.28f, 0, 0.41f, 1, () => Show(NexusPage.Equipment));
        tabs[3] = Button(navigation, "TabParty", GameText.Get("nav.party"), 0.432f, 0, 0.564f, 1, () => Show(NexusPage.Party));
        tabs[3].gameObject.SetActive(false);
        tabs[4] = Button(navigation, "TabNexus", GameText.Get("nav.base"), 0.42f, 0, 0.55f, 1, () => Show(NexusPage.Nexus));
        tabs[7] = Button(navigation, "TabCombatShop", GameText.Get("nav.shop"), 0.56f, 0, 0.69f, 1, () => Show(NexusPage.CombatShop));
        tabs[5] = Button(navigation, "TabPreparation", GameText.Get("nav.prepare"), 0.70f, 0, 0.83f, 1, () => Show(NexusPage.Preparation));
        tabs[6] = Button(navigation, "TabMission", GameText.Get("nav.tower"), 0.84f, 0, 1, 1, () => Show(NexusPage.Mission));
        BuildHeroes(canvas.transform);
        BuildEquipmentInventory(canvas.transform);
        BuildParty(canvas.transform);
        BuildNexus(canvas.transform);
        BuildCombatShopUI(canvas.transform);
        BuildPreparation(canvas.transform);
        BuildMission(canvas.transform);
        ui.inventory.RosterChanged += OnRosterChanged;
        party.PartyChanged += OnPartyChanged;
        GameText.Changed += RefreshLocalizedNavigation;
        CurrentPage = NexusPage.Nexus;
        ui.SetAltarVisible(false);
        heroesPanel.SetActive(false);
        equipmentInventoryPanel.SetActive(false);
        partyPanel.SetActive(false);
        nexusPanel.SetActive(false);
        preparationPanel.SetActive(false);
        missionPanel.SetActive(false);
        combatShopPanel.SetActive(false);
        navigationRoot.SetActive(false);
        UpdateTabs();
    }

    public void Show(NexusPage destination)
    {
        if (ui == null) return;
        if (!RequireTutorialPage(destination)) return;
        HideResourceCapacity();
        HideDemandDetails();
        HidePreparationSuggestion();
        if (dungeonManagement != null) dungeonManagement.Hide();
        if (memorialHall != null && memorialHall.Visible) memorialHall.Hide();
        HideReplayLibrary();
        if (synthesisChamberPanel != null) synthesisChamberPanel.SetActive(false);
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Hide();
        HideEquipmentSelection();
        HideEquipmentInventoryDetails();
        HideCrafting();
        HidePotionCrafting();
        HideResearchUI();
        HideCombatShop();
        CurrentPage = destination;
        if (navigationRoot != null) navigationRoot.SetActive(destination != NexusPage.Nexus);
        ui.SetAltarVisible(destination == NexusPage.Altar);
        heroesPanel.SetActive(destination == NexusPage.Heroes);
        equipmentInventoryPanel.SetActive(destination == NexusPage.Equipment);
        partyPanel.SetActive(destination == NexusPage.Party);
        nexusPanel.SetActive(destination == NexusPage.Nexus);
        if (destination != NexusPage.Nexus) HideNexusBase();
        preparationPanel.SetActive(destination == NexusPage.Preparation);
        missionPanel.SetActive(destination == NexusPage.Mission);
        combatShopPanel.SetActive(destination == NexusPage.CombatShop);
        string domainName = GameText.LocalizeLiteral(NexusNamingRules.DisplayName(GameSaveService.Current));
        string titleKey = TitleKey(destination);
        title.text = GameText.Get(titleKey, GameText.Arg("world", domainName));
        UpdateTabs();
        if (destination == NexusPage.Heroes) RefreshHeroes();
        if (destination == NexusPage.Equipment) RefreshEquipmentInventory();
        if (destination == NexusPage.Party) RefreshParty();
        if (destination == NexusPage.Nexus) { RefreshNexus(); ShowNexusBase(); }
        else ReleaseIselPreview();
        if (destination == NexusPage.Preparation) RefreshPreparation();
        if (destination == NexusPage.Mission) RefreshMission();
        if (destination == NexusPage.CombatShop) RefreshCombatShop();
    }

    static string TitleKey(NexusPage destination) => destination == NexusPage.Altar ? "nav.title.summon"
            : destination == NexusPage.Heroes ? "nav.title.heroes"
            : destination == NexusPage.Equipment ? "nav.title.items"
            : destination == NexusPage.Party ? "nav.title.party"
            : destination == NexusPage.Nexus ? "nav.title.base"
            : destination == NexusPage.Preparation ? "nav.title.prepare"
            : destination == NexusPage.CombatShop ? "nav.title.shop" : "nav.title.tower";

    void RefreshLocalizedNavigation()
    {
        if (title == null) return;
        string[] keys = { "nav.summon", "nav.heroes", "nav.items", "nav.party", "nav.base",
            "nav.prepare", "nav.tower", "nav.shop" };
        for (int i = 0; i < tabs.Length; i++)
            if (tabs[i] != null) tabs[i].GetComponentInChildren<Text>().text = GameText.Get(keys[i]);
        title.text = GameText.Get(TitleKey(CurrentPage),
            GameText.Arg("world", GameText.LocalizeLiteral(NexusNamingRules.DisplayName(GameSaveService.Current))));
        UpdateTabs();
        if (CurrentPage == NexusPage.Heroes) RefreshHeroes();
        if (CurrentPage == NexusPage.Party) RefreshParty();
        if (CurrentPage == NexusPage.Preparation) RefreshPreparation();
        if (CurrentPage == NexusPage.Equipment) RefreshEquipmentInventory();
        RefreshBaseHudLanguage();
    }

    static NexusPage TutorialPage(GameSaveData save)
    {
        return NexusPage.Nexus;
    }

    void BuildHeroes(Transform canvas)
    {
        if (GameSaveService.IsValidationSession && Array.Exists(Environment.GetCommandLineArgs(), arg => arg == "-roster91Baseline"))
        { BuildHeroesLegacy(canvas); return; }
        var root = RosterUiElements.Rect("HeroesInventory", canvas);
        RosterUiElements.Stretch(root);
        heroesPanel = root.gameObject;
        heroCollection = root.gameObject.AddComponent<HeroRosterView>();
        heroCollection.Initialize(ui.inventory, party, font, canvas.GetComponent<Canvas>(), ToggleFavorite, ToggleMember, OpenDetails, ShowLeaderSuggestion, ShowDemandDetails);
    }

    void BuildHeroesLegacy(Transform canvas)
    {
        RectTransform panel = Panel("HeroesInventory", canvas);
        heroesPanel = panel.gameObject;
        RectTransform searchRoot = Rect("Search", panel, 0.03f, 0.88f, 0.97f, 0.98f);
        Image searchBackground = searchRoot.gameObject.AddComponent<Image>();
        searchBackground.color = new Color(0.07f, 0.10f, 0.15f, 1);
        search = searchRoot.gameObject.AddComponent<InputField>();
        search.targetGraphic = searchBackground;
        search.textComponent = Label(searchRoot, "InputText", "", 0.04f, 0.08f, 0.96f, 0.92f, 15);
        search.textComponent.supportRichText = false;
        Text placeholder = Label(searchRoot, "Placeholder", GameText.Get("roster68.search"), 0.04f, 0.08f, 0.96f, 0.92f, 15);
        placeholder.color = new Color(0.55f, 0.65f, 0.77f, 1);
        search.placeholder = placeholder;
        search.characterLimit = 80;
        search.lineType = InputField.LineType.SingleLine;
        search.onValueChanged.AddListener(_ => { page = 0; RefreshHeroes(); });

        BuildRosterFilters(panel);
        rosterCount = Label(panel, "Count", "", 0.03f, 0.705f, 0.97f, 0.76f, 13);
        rosterScroll = RowsScroll(panel, "HeroRows", 0.03f, 0.22f, 0.97f, 0.695f, out rosterRows);
        previous = Button(panel, "PreviousPage", "ANTERIOR", 0.2f, 0.115f, 0.38f, 0.195f, () => { page--; RefreshHeroes(); });
        pagination = Label(panel, "Page", "", 0.39f, 0.115f, 0.61f, 0.195f, 14, TextAnchor.MiddleCenter);
        next = Button(panel, "NextPage", "PRÓXIMA", 0.62f, 0.115f, 0.80f, 0.195f, () => { page++; RefreshHeroes(); });
        rosterMessage = Label(panel, "Message", "Escolha os integrantes da equipe ou abra Detalhes para conhecer cada herói.", 0.03f, 0.02f, 0.97f, 0.10f, 13, TextAnchor.MiddleCenter);
    }

    void BuildParty(Transform canvas)
    {
        RectTransform panel = Panel("PartyFormation", canvas);
        partyPanel = panel.gameObject;
        partyTeamHeading = Label(panel, "Heading", "SUA EQUIPE", 0.03f, 0.89f, 0.63f, 0.97f, 20);
        Button(panel, "ChooseHeroes", "ESCOLHER HERÓIS", 0.52f, 0.89f, 0.73f, 0.97f, () => Show(NexusPage.Heroes));
        Button(panel, "BackPreparation", "VOLTAR A PREPARAR", 0.75f, 0.89f, 0.97f, 0.97f, () => Show(NexusPage.Preparation));
        for (int i = 0; i < partyTeamButtons.Length; i++)
        {
            int captured = i;
            float x = 0.03f + i * 0.19f;
            partyTeamButtons[i] = Button(panel, "Team" + (i + 1), "EQUIPE " + (i + 1), x, 0.80f, x + 0.17f, 0.875f, () => SwitchPartyTeam(captured));
        }
        RectTransform nameRoot = Rect("PartyName", panel, 0.03f, 0.735f, 0.30f, 0.795f);
        Image nameBackground = nameRoot.gameObject.AddComponent<Image>(); nameBackground.color = new Color(0.07f, 0.10f, 0.15f, 1);
        partyNameInput = nameRoot.gameObject.AddComponent<InputField>(); partyNameInput.targetGraphic = nameBackground;
        partyNameInput.textComponent = Label(nameRoot, "Text", "", 0.04f, 0.05f, 0.96f, 0.95f, 13);
        partyNameInput.placeholder = Label(nameRoot, "Placeholder", "Nome do grupo", 0.04f, 0.05f, 0.96f, 0.95f, 13);
        partyNameInput.characterLimit = 24;
        Button(panel, "RenameTeam", "RENOMEAR", 0.31f, 0.735f, 0.43f, 0.795f, RenameActiveParty);
        Button(panel, "LeaderSuggestion", "SUGESTÃO DO LÍDER", 0.44f, 0.735f, 0.67f, 0.795f, ShowLeaderSuggestion);
        Button duelTerms = null;
        duelTerms = Button(panel, "DuelTerms", "DUELO • HONRA", 0.68f, 0.735f, 0.97f, 0.795f, () =>
        {
            duelSynthesisStake = !duelSynthesisStake;
            duelTerms.GetComponentInChildren<Text>().text = duelSynthesisStake ? "DUELO • TERMO: SÍNTESE" : "DUELO • HONRA";
        });
        partyScroll = RowsScroll(panel, "PartyRows", 0.03f, 0.25f, 0.97f, 0.73f, out partyRows);
        partySummary = Label(panel, "Summary", "", 0.03f, 0.12f, 0.74f, 0.23f, 12);
        Button(panel, "TeamDemands", GameText.Get("demand66.teamHelp"), .76f, .12f, .97f, .23f, ShowTeamDemands);
        partyMessage = Label(panel, "Message", "Monte sua formação. Remover um integrante mantém o herói no inventário.", 0.03f, 0.02f, 0.97f, 0.10f, 13, TextAnchor.MiddleCenter);
    }

    void RefreshHeroes()
    {
        if (heroCollection != null) { heroCollection.RefreshData(); return; }
        if (rosterRows == null) return;
        if (ui.gacha != null) ui.inventory.BindDefinitions(ui.gacha.pool);
        RefreshRosterFilterLabels();
        ((Text)search.placeholder).text = GameText.Get("roster68.search");
        IReadOnlyList<HeroInstance> heroes = ui.inventory.Heroes;
        int livingCount = HeroRosterProjection.LivingCount(heroes);
        HeroRosterProjection.Fill(filtered, heroes, GameSaveService.Current, roleFilter, raceFilter, sortMode, search.text);

        int pages = Mathf.Max(1, (filtered.Count + PageSize - 1) / PageSize);
        page = Mathf.Clamp(page, 0, pages - 1);
        ClearRows(rosterRows);
        int end = Mathf.Min(filtered.Count, (page + 1) * PageSize);
        int start = page * PageSize;
        for (int i = start; i < end; i++)
        {
            int team = HeroRosterProjection.TeamIndex(GameSaveService.Current, filtered[i].instanceId);
            if (HeroRosterProjection.StartsSection(filtered, GameSaveService.Current, i, start))
                AddRosterSection(team, HeroRosterProjection.SectionCount(filtered, GameSaveService.Current, team));
            AddHeroRow(filtered[i]);
        }
        if (filtered.Count == 0)
        {
            RectTransform row = Row(rosterRows, "Empty");
            Label(row, "Text", GameText.Get(livingCount == 0 ? "roster68.empty" : "roster68.noMatch"), 0.04f, 0.1f, 0.96f, 0.9f, 15, TextAnchor.MiddleCenter);
        }
        int free = HeroRosterProjection.SectionCount(filtered, GameSaveService.Current, -1);
        rosterCount.text = GameText.Get("roster68.count", GameText.Arg("total", livingCount), GameText.Arg("found", filtered.Count),
            GameText.Arg("assigned", filtered.Count - free), GameText.Arg("free", free));
        pagination.text = $"{page + 1} / {pages}";
        previous.interactable = page > 0;
        next.interactable = page < pages - 1;
        RebuildRows(rosterRows, rosterScroll);
    }

    void AddHeroRow(HeroInstance hero)
    {
        RectTransform row = Row(rosterRows, "Hero_" + hero.instanceId);
        LayoutElement cardLayout = row.GetComponent<LayoutElement>();
        cardLayout.minHeight = cardLayout.preferredHeight = 126;
        bool selected = party.Contains(hero.instanceId);
        int assignedTeam = party.TeamForHero(hero.instanceId);
        Image background = row.GetComponent<Image>();
        if (selected) background.color = new Color(0.06f, 0.17f, 0.21f, 1);
        Color cardColor = ResultSlot.RarityColor(hero.starGrade);
        AnimeUiPolish.AddVisibleFrame(row, cardColor);
        BuildHeroCardPortrait(row, hero, cardColor);
        Label(row, "Name", (hero.isFavorite ? "★ " : "") + hero.displayName, 0.20f, 0.52f, 0.56f, 0.95f, 16);
        Label(row, "Stats", HeroSummary(hero), 0.20f, 0.05f, 0.56f, 0.52f, 12);
        Button favorite = Button(row, "Favorite", hero.isFavorite ? "★" : "☆", 0.58f, 0.21f, 0.65f, 0.79f, () => ToggleFavorite(hero.instanceId));
        favorite.GetComponentInChildren<Text>().color = hero.isFavorite ? new Color(1f, 0.78f, 0.20f) : new Color(0.68f, 0.75f, 0.82f);
        Button(row, "Details", "DETALHES", 0.665f, 0.21f, 0.80f, 0.79f, () => OpenDetails(hero));
        Button toggle = Button(row, "ToggleParty", selected ? "REMOVER" : assignedTeam >= 0 ? "EM OUTRA EQUIPE" : "ADICIONAR", 0.815f, 0.21f, 0.975f, 0.79f, () => ToggleMember(hero.instanceId));
        toggle.interactable = selected || hero.isAlive && assignedTeam < 0;
        AddDemandWarning(row, hero);
    }

    void BuildHeroCardPortrait(Transform row, HeroInstance hero, Color rarity)
    {
        RectTransform portrait = Rect("AnimeCardPortrait", row, 0.018f, 0.055f, 0.185f, 0.945f);
        Image portraitBackground = portrait.gameObject.AddComponent<Image>();
        portraitBackground.color = Color.Lerp(new Color(0.015f, 0.025f, 0.05f), rarity, 0.18f);
        AnimeUiPolish.AddVisibleFrame(portrait, rarity);
        CardShape(portrait, "InnerCard", 0.06f, 0.05f, 0.94f, 0.95f, new Color(rarity.r, rarity.g, rarity.b, 0.12f));
        RawImage fixedImage = Rect("FixedHeroImage", portrait, 0.055f, 0.075f, 0.945f, 0.94f).gameObject.AddComponent<RawImage>();
        fixedImage.raycastTarget = false;
        Text stars = Rect("Stars", portrait, 0.05f, 0.01f, 0.95f, 0.20f).gameObject.AddComponent<Text>();
        stars.font = font;
        stars.text = hero.Stars + " • VIRAR"; stars.alignment = TextAnchor.MiddleCenter; stars.fontSize = 10;
        stars.color = rarity; stars.fontStyle = FontStyle.Bold; stars.raycastTarget = false;
        Button flip = portrait.gameObject.AddComponent<Button>();
        flip.targetGraphic = portraitBackground;
        flip.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = flip.colors;
        colors.normalColor = Color.white; colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
        colors.pressedColor = new Color(0.76f, 0.86f, 1f, 1f); colors.colorMultiplier = 1f;
        flip.colors = colors;
        HeroRosterCardFlip behavior = portrait.gameObject.AddComponent<HeroRosterCardFlip>();
        behavior.Initialize(hero, fixedImage, stars);
        HeroClassBadgeUI.Build(portrait, hero, font, new Vector2(0.35f, 0.84f), new Vector2(0.65f, 1.025f), rarity);
    }

    static Image CardShape(Transform parent, string name, float x0, float y0, float x1, float y1, Color color)
    {
        Image image = Rect(name, parent, x0, y0, x1, y1).gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false;
        return image;
    }

    void RefreshParty()
    {
        ClearRows(partyRows);
        int activeTeam = party.ActiveTeamIndex;
        PartyPresetState activePreset = GameSaveService.Current.partyPresets[activeTeam];
        HeroDeploymentRules.ResolveAllTeamControl(GameSaveService.Current);
        if (partyTeamHeading != null) partyTeamHeading.text = activePreset.name.ToUpperInvariant() + " • FORMAÇÃO ATIVA" +
            (activePreset.outOfControl ? " • FORA DE CONTROLE" : "");
        if (partyNameInput != null && !partyNameInput.isFocused) partyNameInput.text = activePreset.name;
        for (int i = 0; i < partyTeamButtons.Length; i++) if (partyTeamButtons[i] != null)
        {
            int count = GameSaveService.Current.partyPresets[i].heroIds.Count;
            PartyPresetState preset = GameSaveService.Current.partyPresets[i];
            partyTeamButtons[i].GetComponentInChildren<Text>().text = preset.name.ToUpperInvariant() + "  " + count + "/5" +
                (preset.outOfControl ? "  ⚠" : "");
            partyTeamButtons[i].GetComponent<Image>().color = i == activeTeam ? new Color(0.16f, 0.46f, 0.52f) : new Color(0.07f, 0.20f, 0.29f);
        }
        int strength = 0, intelligence = 0, resistance = 0, agility = 0;
        var roles = new HashSet<HeroRole>();
        for (int i = 0; i < PartySelection.Capacity; i++)
        {
            HeroInstance hero = party.MemberAt(i);
            RectTransform row = Row(partyRows, "PartySlot_" + i);
            if (hero == null)
            {
                Label(row, "EmptySlot", $"{i + 1}  •  VAGA LIVRE", 0.025f, 0.1f, 0.62f, 0.9f, 16);
                Button(row, "Choose", "ESCOLHER", 0.72f, 0.21f, 0.975f, 0.79f, () => Show(NexusPage.Heroes));
                continue;
            }
            HeroIdentityRules.UpgradeHero(hero);
            strength += HeroIdentityRules.TotalStrength(hero);
            intelligence += HeroIdentityRules.TotalIntelligence(hero);
            resistance += HeroIdentityRules.TotalResistance(hero);
            agility += HeroIdentityRules.TotalAgility(hero);
            roles.Add(hero.role);
            string request = hero.wantsToLeaveParty ? "  •  PEDE PARA SAIR" : "";
            Label(row, "Name", $"{i + 1}  •  {hero.displayName}" + (i == 0 ? "  •  LÍDER" : "") + request, 0.025f, 0.52f, 0.38f, 0.95f, 15);
            Label(row, "Stats", HeroSummary(hero), 0.025f, 0.05f, 0.38f, 0.52f, 12);
            Button(row, "Duty", HeroIdentityRules.SquadDutyName(hero.squadDuty).ToUpperInvariant(), 0.40f, 0.21f, 0.53f, 0.79f, () =>
            {
                string message;
                party.CycleDuty(hero.instanceId, out message);
                partyMessage.text = message;
            });
            Button(row, "Details", "DETALHES", 0.54f, 0.21f, 0.65f, 0.79f, () => OpenDetails(hero));
            Button leader = Button(row, "MakeLeader", i == 0 ? "LÍDER" : "LIDERAR", 0.66f, 0.21f, 0.75f, 0.79f, () =>
            {
                string message;
                party.MakeLeader(hero.instanceId, out message);
                partyMessage.text = message;
            });
            leader.interactable = i != 0;
            Button(row, "Duel", "DUELO", 0.76f, 0.21f, 0.85f, 0.79f, () => SelectDuelist(hero.instanceId));
            Button(row, "Remove", "REMOVER", 0.86f, 0.21f, 0.985f, 0.79f, () => ToggleMember(hero.instanceId));
            AddDemandWarning(row, hero);
        }
        var partyHeroes = new List<HeroInstance>();
        for (int i = 0; i < party.Count; i++) if (party.MemberAt(i) != null) partyHeroes.Add(party.MemberAt(i));
        partySummary.text = $"FORMAÇÃO  {party.Count}/5   •   {roles.Count} função(ões) representada(s)\n" +
            $"FOR {strength}   •   INT {intelligence}   •   VIT {resistance}   •   AGI {agility}\n" +
            HeroIdentityRules.FriendshipBonusText(partyHeroes) + "\n" + HeroRelationshipRules.TeamSynergyText(partyHeroes) + "\n" +
            GameText.Get(activePreset.outOfControl ? "demand66.warning" : "demand66.control",
                GameText.Arg("count", partyHeroes.FindAll(hero => hero.deploymentRefusalActive).Count));
        if (!GameSaveService.Current.tutorialCompleted)
            partyMessage.text = TutorialRules.Guidance(GameSaveService.Current);
        RebuildRows(partyRows, partyScroll);
    }

    void RenameActiveParty()
    {
        string message; party.RenameTeam(partyNameInput == null ? "" : partyNameInput.text, out message);
        partyMessage.text = message; RefreshParty();
    }

    void ShowLeaderSuggestion()
    {
        string suggestion = HeroRelationshipRules.LeaderSuggestion(GameSaveService.Current, party.ActiveTeamIndex);
        if (CurrentPage == NexusPage.Preparation || CurrentPage == NexusPage.Heroes) ShowPreparationSuggestion(suggestion);
        else partyMessage.text = suggestion;
    }

    void SelectDuelist(string heroId)
    {
        if (string.IsNullOrWhiteSpace(duelFirstHeroId) || duelFirstHeroId == heroId)
        {
            duelFirstHeroId = heroId;
            HeroInstance hero = GameSaveService.Current.heroes.Find(value => value != null && value.instanceId == heroId);
            partyMessage.text = (hero == null ? "Herói" : hero.displayName) + " desafia alguém. Clique em DUELO no oponente.";
            return;
        }
        string message;
        bool changed = HeroRelationshipRules.TryDuel(GameSaveService.Current, duelFirstHeroId, heroId, duelSynthesisStake, out message);
        duelFirstHeroId = null;
        if (changed) { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); }
        partyMessage.text = message; RefreshParty();
    }

    void SwitchPartyTeam(int index)
    {
        string message;
        party.SwitchTeam(index, out message);
        if (partyMessage != null) partyMessage.text = message;
        RefreshParty();
        UpdateTabs();
    }

    void ToggleMember(string instanceId)
    {
        string message;
        party.Toggle(instanceId, out message);
        if (rosterMessage != null) rosterMessage.text = message;
        heroCollection?.SetMessage(message);
        partyMessage.text = message;
    }

    void ToggleFavorite(string instanceId)
    {
        HeroInstance hero = ui.inventory.FindByInstanceId(instanceId);
        if (hero == null) return;
        hero.isFavorite = !hero.isFavorite;
        GameEventBus.Publish(new HeroFavoriteChanged(hero.instanceId, hero.isFavorite));
        string message = hero.isFavorite ? hero.displayName + " foi protegido como favorito e não pode ser material de Síntese." :
            hero.displayName + " foi removido dos favoritos.";
        if (rosterMessage != null) rosterMessage.text = message;
        heroCollection?.SetMessage(message);
        GameSaveService.Save();
        ui.inventory.NotifyProgressChanged();
    }

    void OpenDetails(HeroInstance hero)
    {
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Show(hero);
    }

    void OnRosterChanged()
    {
        UpdateTabs();
        if (CurrentPage == NexusPage.Heroes) RefreshHeroes();
        if (CurrentPage == NexusPage.Equipment) RefreshEquipmentInventory();
        if (CurrentPage == NexusPage.Party) RefreshParty();
        if (CurrentPage == NexusPage.Nexus) RefreshNexus();
        if (CurrentPage == NexusPage.Preparation) RefreshPreparation();
        if (CurrentPage == NexusPage.Mission) RefreshMission();
        if (CurrentPage == NexusPage.CombatShop) RefreshCombatShop();
    }

    void OnPartyChanged() => OnRosterChanged();

    void UpdateTabs()
    {
        tabs[3].GetComponentInChildren<Text>().text = GameText.Get("nav.party") + "  " + party.Count + "/5";
        int selectedTab = CurrentPage == NexusPage.Party ? 5 : CurrentPage == NexusPage.CombatShop ? 7 : (int)CurrentPage;
        for (int i = 0; i < tabs.Length; i++)
            tabs[i].GetComponent<Image>().color = i == selectedTab
                ? new Color(0.11f, 0.38f, 0.49f, 1) : new Color(0.06f, 0.13f, 0.20f, 1);
        RefreshTutorialIndicators();
        ui.UpdateResultsStatus();
    }

    public string Describe() => $"Aba={CurrentPage}, equipe={party.Count}/5, página do inventário={page + 1}, encontrados={filtered.Count}\n";

    static bool Matches(string value, string term) => value != null && value.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0;

    static int CompareNames(HeroInstance a, HeroInstance b)
    {
        int name = string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase);
        return name != 0 ? name : string.Compare(a.instanceId, b.instanceId, StringComparison.Ordinal);
    }

    static string HeroSummary(HeroInstance hero)
    {
        HeroIdentityRules.UpgradeHero(hero);
        return $"{hero.Stars}  •  Nível {hero.level} (EXP {hero.experience}/{CampaignRules.ExperienceRequired(hero)})\n" +
            (hero.isAlive ? $"{HeroClassRules.DisplayClass(hero)} • função {HeroIdentityRules.SquadDutyName(hero.squadDuty)} • {hero.profession} • {WorldGenerationRules.RaceName(hero.race)}  •  FOR {HeroIdentityRules.TotalStrength(hero)}/{HeroIdentityRules.MaximumStrength(hero)}  •  INT {HeroIdentityRules.TotalIntelligence(hero)}/{HeroIdentityRules.MaximumIntelligence(hero)}  •  VIT {HeroIdentityRules.TotalResistance(hero)}/{HeroIdentityRules.MaximumResistance(hero)}  •  AGI {HeroIdentityRules.TotalAgility(hero)}/{HeroIdentityRules.MaximumAgility(hero)}" +
            (hero.mentalState == MentalState.Stable ? "" : "  •  " + MentalStateRules.StateName(hero.mentalState).ToUpperInvariant()) : "MORTO • MEMORIAL DISPONÍVEL");
    }

    public static string RoleName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Vanguard: return "Vanguarda";
            case HeroRole.Guardian: return "Guardião";
            case HeroRole.Duelist: return "Duelista";
            case HeroRole.Ranger: return "Atirador";
            case HeroRole.Arcanist: return "Arcanista";
            case HeroRole.Support: return "Suporte";
            default: return role.ToString();
        }
    }

    RectTransform Panel(string objectName, Transform parent)
    {
        RectTransform rect = Rect(objectName, parent, 0.055f, 0.07f, 0.945f, 0.79f);
        rect.gameObject.AddComponent<Image>().color = new Color(0.018f, 0.032f, 0.070f, 0.88f);
        return rect;
    }

    static RectTransform Rect(string objectName, Transform parent, float xMin, float yMin, float xMax, float yMax)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.layer = parent.gameObject.layer;
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        return rect;
    }

    Text Label(Transform parent, string objectName, string value, float xMin, float yMin, float xMax, float yMax, int size, TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        Text label = Rect(objectName, parent, xMin, yMin, xMax, yMax).gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.text = value;
        label.color = new Color(0.88f, 0.93f, 0.98f, 1);
        label.alignment = alignment;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.supportRichText = false;
        label.raycastTarget = false;
        return label;
    }

    Button Button(Transform parent, string objectName, string caption, float xMin, float yMin, float xMax, float yMax, UnityAction action)
    {
        RectTransform rect = Rect(objectName, parent, xMin, yMin, xMax, yMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.055f, 0.30f, 0.46f, 1f);
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.30f, 0.88f, 1f, 1f);
        outline.effectDistance = new Vector2(2f, -2f);
        outline.useGraphicAlpha = false;
        Shadow shadow = rect.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.02f, 0.05f, 0.92f);
        shadow.effectDistance = new Vector2(3f, -3f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(action);
        button.onClick.AddListener(() => GameEventBus.Publish(new UiClick(objectName)));
        Text captionText = Label(rect, "Label", caption, 0.03f, 0.05f, 0.97f, 0.95f, 14, TextAnchor.MiddleCenter);
        captionText.fontStyle = FontStyle.Bold;
        captionText.resizeTextForBestFit = true;
        captionText.resizeTextMinSize = 10;
        captionText.resizeTextMaxSize = 14;
        return button;
    }

    static ScrollRect RowsScroll(Transform panel, string objectName, float xMin, float yMin, float xMax, float yMax, out RectTransform content)
    {
        RectTransform root = Rect(objectName, panel, xMin, yMin, xMax, yMax);
        root.gameObject.AddComponent<Image>().color = new Color(0.018f, 0.03f, 0.06f, 0.82f);
        ScrollRect scroll = root.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 35;
        RectTransform viewport = Rect("Viewport", root, 0, 0, 1, 1);
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        content = Rect("Content", viewport, 0, 1, 1, 1);
        content.pivot = new Vector2(0.5f, 1);
        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport;
        scroll.content = content;
        return scroll;
    }

    static RectTransform Row(Transform parent, string objectName)
    {
        RectTransform rect = Rect(objectName, parent, 0, 1, 1, 1);
        rect.gameObject.AddComponent<Image>().color = new Color(0.045f, 0.065f, 0.12f, 0.90f);
        LayoutElement layout = rect.gameObject.AddComponent<LayoutElement>();
        layout.minHeight = 80;
        layout.preferredHeight = 80;
        layout.flexibleHeight = 0;
        return rect;
    }

    static void ClearRows(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            GameObject row = parent.GetChild(i).gameObject;
            row.SetActive(false);
            Destroy(row);
        }
    }

    static void RebuildRows(RectTransform content, ScrollRect scroll)
    {
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scroll.StopMovement();
        scroll.verticalNormalizedPosition = 1;
    }

    void OnDestroy()
    {
        GameText.Changed -= RefreshLocalizedNavigation;
        if (ui != null && ui.inventory != null) ui.inventory.RosterChanged -= OnRosterChanged;
        if (party != null) party.PartyChanged -= OnPartyChanged;
        ReleaseIselPreview();
    }
}
