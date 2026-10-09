using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatShopView
{
    static readonly Color Panel = new Color(.025f, .04f, .065f, .98f), Selected = new Color(.10f, .23f, .29f);
    static readonly Color Muted = new Color(.64f, .73f, .81f), Warning = new Color(.96f, .75f, .55f);
    bool Wide => ((RectTransform)transform).rect.width >= 1400 * ui.FontSize / 21f && !GameInput.TouchMode;
    bool HasFilters => !string.IsNullOrEmpty(prefs.Current.search) || !string.IsNullOrEmpty(prefs.Current.category) ||
        prefs.Current.availableOnly || prefs.Current.affordableOnly || (!prefs.gifts && prefs.Current.unlearnedOnly) || (prefs.gifts && prefs.Current.giftType >= 0);
    static string PurchaseLabel(CombatShopProduct p) => T(p.IsGift ? "buyOfferCost" : "buyTeachCost", GameText.Arg("cost", Cost(p)));
    RectTransform Row(string name, Transform parent)
    {
        var r = ui.Stack(name, parent, true); ui.RowSize(r);
        r.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false; return r;
    }
    static void Flex(Transform t, float amount = 1) => RosterUiElements.Size(t, -1, 0, amount);
    static void Clear(Transform t)
    { for (int i = t.childCount - 1; i >= 0; i--) { var g = t.GetChild(i).gameObject; g.SetActive(false); Destroy(g); } }
    Button Action(string name, Transform parent, string label, UnityEngine.Events.UnityAction callback, float width = 170)
    { return ui.Button(name, parent, label, callback, Mathf.Max(width, ui.FontSize * 7)); }
    public void RebuildLayout() => RebuildLayoutCore(false);
    void RebuildForViewport() => RebuildLayoutCore(true);
    void RebuildLayoutCore(bool preserveDialog)
    {
        if (!initialized || rebuilding) return; rebuilding = true;
        bool confirm = session.Confirming; var reopen = preserveDialog ? modalRebuild : null;
        CloseModal(); if (!preserveDialog) session.Cancel();
        if (layout != null) { layout.parent.gameObject.SetActive(false); Destroy(layout.parent.gameObject); }
        cards.Clear(); groupHeaders.Clear(); ui = new RosterUiElements(ui.Font, canvas);
        var safe = RosterUiElements.Rect("ShopSafeArea", transform); RosterUiElements.Stretch(safe, 12); safe.gameObject.AddComponent<SafeAreaInset>();
        layout = ui.Stack("ShopLayout", safe, false, 12); RosterUiElements.Stretch(layout); ui.Plate(layout, Panel);
        layout.GetComponent<VerticalLayoutGroup>().spacing = 8;
        var heading = Row("Header", layout); Flex(ui.Text("Title", heading, T("title"), ui.FontSize + 5, true).transform);
        balance = ui.Text("Balance", heading, "", ui.FontSize - 1); Flex(balance.transform, 1.2f);
        balance.gameObject.SetActive(!sharedCurrency);
        if (help != null) Action("ShopHelp", heading, NexusLivingContent.Name, () => help(), 95);
        if (settings != null) Action("ShopSettings", heading, GameText.Get("base96.settings"), () => settings(), 110);
        Action("CloseCombatShop", heading, T("back"), Close, 160);
        var tabs = Row("TabsAndRecipient", layout);
        var modes = ui.Stack("ShopModes", tabs); RosterUiElements.Size(modes, -1, Mathf.Max(220, ui.FontSize * 13));
        var modeButtons = Row("ModeButtons", modes);
        booksTab = ui.Button("ShopBooks", modeButtons, T("books"), () => SelectTab(false));
        giftsTab = ui.Button("ShopGifts", modeButtons, T("gifts"), () => SelectTab(true));
        resultCount = ui.Text("ResultsCount", modes, "", ui.FontSize - 3); resultCount.color = Muted;
        var recipient = ui.Stack("RecipientCard", tabs, true, 10); Flex(recipient, 2); ui.Plate(recipient, new Color(.05f,.082f,.11f));
        recipient.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var portraitRoot = RosterUiElements.Rect("RecipientPortrait", recipient); RosterUiElements.Size(portraitRoot, 88, 74);
        ui.Plate(portraitRoot, new Color(.02f,.035f,.055f));
        var portrait = RosterUiElements.Rect("PortraitImage", portraitRoot); RosterUiElements.Stretch(portrait);
        recipientPortrait = portrait.gameObject.AddComponent<RawImage>(); recipientPortrait.raycastTarget = false;
        var fit = portrait.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = .8f;
        var identity = ui.Stack("RecipientInfo", recipient); Flex(identity, 2); identity.GetComponent<VerticalLayoutGroup>().spacing = 2;
        ui.Text("RecipientLabel", identity, T("recipient"), ui.FontSize - 4).color = Muted;
        recipientText = ui.Text("RecipientIdentity", identity, "", ui.FontSize + 2, true);
        recipientMeta = ui.Text("RecipientMeta", identity, "", ui.FontSize - 3); recipientMeta.color = Muted;
        var recipientActions = ui.Stack("RecipientActions", recipient); RosterUiElements.Size(recipientActions, -1, Mathf.Max(120, ui.FontSize * 6));
        ui.Button("ChooseShopRecipient", recipientActions, T("changeHero"), OpenHeroPicker);
        ui.Button("ShopHeroDetails", recipientActions, T("heroDetails"), () => ShowHeroDetails(CombatShopProjection.Find(Save, session.HeroId)));
        var tools = Row("Tools", layout);
        search = ui.Input("SearchShop", tools, T("search"), value => { prefs.Current.search = value; QueryChanged(); });
        search.SetTextWithoutNotify(prefs.Current.search);
        filterButton = Action("ShopFilters", tools, T("filters"), OpenFilters, 125);
        orderButton = Action("ShopSort", tools, T("sort"), OpenOrder, 150);
        Action("ShopVisualOptions", tools, T("view"), OpenPreferences, 160);
        clearFilters = Action("ClearShopFilters", tools, T("clear"), () => { prefs.Current.ClearFilters(); search.SetTextWithoutNotify(""); QueryChanged(); }, 145);
        chips = ui.Text("ActiveFilters", layout, "", ui.FontSize - 3); chips.color = Muted;
        filterTags = Row("RemovableFilterTags", layout);
        var collection = ui.Stack("CollectionAndInspection", layout, true); var le = RosterUiElements.Size(collection); le.flexibleHeight = 1;
        var left = ui.Stack("Collection", collection); Flex(left, 2); left.GetComponent<LayoutElement>().flexibleHeight = 1;
        catalogScroll = ui.Scroll("ShopCatalog", left, out catalogContent, false);
        catalogScroll.onValueChanged.AddListener(_ => { if (suppressScroll) return; prefs.Current.scroll = catalogScroll.verticalNormalizedPosition; SchedulePreferences(); });
        empty = ui.Text("EmptyCatalog", left, "", ui.FontSize); empty.gameObject.SetActive(false);
        detailPanel = ui.Stack("ProductInspection", collection, false, 14).gameObject; ui.Plate((RectTransform)detailPanel.transform, new Color(.035f, .057f, .082f));
        Flex(detailPanel.transform, 1); detailPanel.GetComponent<LayoutElement>().flexibleHeight = 1;
        var detailHeader = Row("InspectionHeader", detailPanel.transform); Flex(ui.Text("InspectionTitle", detailHeader, T("inspection"), ui.FontSize, true).transform);
        collapse = Action("CollapseShopInspection", detailHeader, "×", () => { collapsed = true; RefreshDetails(); ReflowProducts(); }, 50);
        RosterUiElements.Size(collapse.transform, ui.Target, ui.Target);
        ui.Scroll("InspectionScroll", detailPanel.transform, out detailRows);
        buy = ui.Button("ReviewShopPurchase", detailPanel.transform, T("review"), ReviewPurchase); buy.GetComponent<Image>().color = Selected;
        footer = Row("Footer", layout);
        status = ui.Text("ShopStatus", footer, "", ui.FontSize - 2); Flex(status.transform, 3);
        inspect = Action("InspectShopProduct", footer, T("inspection"), OpenProductDetails, Mathf.Max(190, ui.FontSize * 12));
        lastWidth = ((RectTransform)transform).rect.width; lastScale = canvas.scaleFactor; lastTouch = GameInput.TouchMode; rebuilding = false;
        if (!preserveDialog) session.SelectProduct(prefs.Current.selectedId); RefreshData();
        if (confirm && !preserveDialog) SetStatus(T("state.changed"));
        reopen?.Invoke();
    }
    public void ReflowProducts()
    {
        if (catalogScroll == null) return;
        suppressScroll = true; Canvas.ForceUpdateCanvases();
        float width = Mathf.Max(260, catalogScroll.viewport.rect.width - 20);
        bool compact = (prefs.Current.compact || ui.FontSize > 26) && width >= 650;
        float entryWidth = (prefs.Current.size == 0 ? 180 : prefs.Current.size == 2 ? 285 : 220) + ui.FontSize * 1.8f;
        int columns = compact ? 1 : Mathf.Max(1, Mathf.FloorToInt((width + 12) / entryWidth));
        float cellWidth = (width - 12 * (columns - 1)) / columns;
        float cellHeight = ui.Target;
        foreach (var p in projection.Results)
        {
            if (!cards.TryGetValue(p.Id, out var card))
            { var root = RosterUiElements.Rect("ShopProduct_" + p.Id, catalogContent); card = root.gameObject.AddComponent<CombatShopProductCard>(); card.Initialize(ui, compact, SelectProduct, prefs.Current.size); cards.Add(p.Id, card); }
            card.Bind(p, projection.State(Save, p), session.ProductId == p.Id, prefs.Current.secondary);
            cellHeight = Mathf.Max(cellHeight, card.MeasureHeight(cellWidth) + prefs.Current.size * 8);
        }
        float y = 8; int column = 0, headerIndex = 0; string prior = null;
        foreach (var c in cards.Values) c.gameObject.SetActive(false);
        foreach (var h in groupHeaders) h.gameObject.SetActive(false);
        foreach (var p in projection.Results)
        {
            if (prefs.Current.grouped && prior != p.Category)
            {
                if (column > 0) { y += cellHeight + 12; column = 0; }
                if (headerIndex == groupHeaders.Count) groupHeaders.Add(ui.Text("CategoryHeading", catalogContent, "", ui.FontSize - 1, true).rectTransform);
                var h = groupHeaders[headerIndex++]; h.gameObject.SetActive(true); h.GetComponent<Text>().text = p.CategoryName; Place(h, 8, y, width, ui.FontSize * 2); y += ui.FontSize * 2 + 8;
                prior = p.Category;
            }
            var card = cards[p.Id];
            card.gameObject.SetActive(true); card.Bind(p, projection.State(Save, p), session.ProductId == p.Id, prefs.Current.secondary);
            Place((RectTransform)card.transform, 8 + column * (cellWidth + 12), y, cellWidth, cellHeight);
            if (++column == columns) { column = 0; y += cellHeight + 12; }
        }
        if (column > 0) y += cellHeight + 12;
        catalogContent.sizeDelta = new Vector2(0, y + 8); Canvas.ForceUpdateCanvases(); catalogScroll.verticalNormalizedPosition = prefs.Current.scroll; suppressScroll = false;
    }
    static void Place(RectTransform r, float x, float y, float w, float h)
    { r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h); }
    void QueryChanged()
    { session.Cancel(); prefs.Current.scroll = 1; receipt = null; SchedulePreferences(); RefreshData(); }
    void RefreshDetails()
    {
        var p = projection.Product(session.ProductId);
        detailPanel.SetActive(Wide && p != null && !collapsed); inspect.gameObject.SetActive(p != null && (!Wide || collapsed)); RefreshFooter();
        if (p == null) return;
        Clear(detailRows); BuildProductDetails(detailRows, p);
        buy.GetComponentInChildren<Text>().text = PurchaseLabel(p);
        buy.interactable = projection.State(Save, p) == "available";
    }
    void BuildProductDetails(Transform rows, CombatShopProduct p, bool allowHeroDetails = false)
    {
        var iconRow = ui.Stack("DetailGlyphRow", rows, true); iconRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var icon = RosterUiElements.Rect("DetailGlyph", iconRow); RosterUiElements.Size(icon, 100, 100);
        var g = icon.gameObject.AddComponent<CombatShopGlyph>(); g.Bind(p); g.color = p.IsGift ? Warning : ui.Accent; g.raycastTarget = false;
        var identity = ui.Stack("DetailIdentity", iconRow); Flex(identity);
        ui.Text("ProductName", identity, p.Name, ui.FontSize + 4, true); ui.Text("ProductCategory", identity, p.CategoryName, ui.FontSize - 2).color = Muted;
        ui.Text("EffectHeading", rows, T("effect"), ui.FontSize - 2, true).color = ui.Accent;
        ui.Text("ProductDescription", rows, !p.IsGift && !CombatShopProjection.EffectVerified(p.Id) ? T("unverifiedEffect") : p.Description);
        ui.Text("SituationHeading", rows, T("forRecipient"), ui.FontSize - 2, true).color = ui.Accent;
        if (projection.Hero != null) ui.Text("Destination", rows, projection.Hero.displayName, ui.FontSize, true);
        if (allowHeroDetails && projection.Hero != null) ui.Button("ProductHeroDetails", rows, T("heroDetails"), () => ShowHeroDetails(CombatShopProjection.Find(Save, session.HeroId)));
        ui.Text("ProductState", rows, T("state." + projection.State(Save, p)), ui.FontSize - 1);
        if (!p.IsGift && projection.Hero != null) ui.Text("Capacity", rows, T("skillCapacity", GameText.Arg("count", projection.SkillCount), GameText.Arg("capacity", projection.SkillCapacity)));
        if (p.IsGift)
        {
            ui.Text("GiftKind", rows, T(p.Gift.uniqueFunctional ? "functional" : "social"));
            if (p.Id == "masterwork_tools")
                ui.Text("NoFunctionalBenefit", rows, T("noApplicableAptitude")).color = Warning;
        }
        // Refusal remains permanently visible, never behind the disclosure.
        if (p.IsGift) ui.Text("OperationKind", rows, T("offerWarning")).color = Warning;
        if (!p.IsGift) ui.Button("ShopMoreDetails", rows, T(expandedDetails ? "less" : "more"), () =>
        { expandedDetails = !expandedDetails; if (modal != null) OpenProductDetails(); else RefreshDetails(); });
        if (expandedDetails && !p.IsGift) ui.Text("OperationKind", rows, T("directLearning")).color = Muted;
        ui.Text("Price", rows, Cost(p), ui.FontSize + 2, true).color = p.IsGift ? Warning : ui.Accent;
    }
    string TeamLabel(int team)
    {
        if (team < 0) return GameText.Get("roster91.free");
        string name = Save.partyPresets != null && team < Save.partyPresets.Count ? Save.partyPresets[team]?.name : "";
        return HeroRosterLayout.IsDefaultTeamName(name, team + 1) ? GameText.Get("roster91.teamNumber", GameText.Arg("number", team + 1)) : GameText.Get("roster91.team", GameText.Arg("number", team + 1), GameText.Arg("name", name));
    }
}
