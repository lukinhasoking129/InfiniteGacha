using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class CombatShopView
{
    RectTransform dialogFrame;
    RectTransform Dialog(string name, string title, bool headerCancel = true)
    {
        CloseModal(); var root = RosterUiElements.Rect(name, canvas.transform); RosterUiElements.Stretch(root);
        root.gameObject.AddComponent<SummonUiScope>(); ui.Plate(root, new Color(.006f, .012f, .025f, .97f)); modal = root.gameObject;
        var safe = RosterUiElements.Rect("SafeArea", root); RosterUiElements.Stretch(safe, 22); safe.gameObject.AddComponent<SafeAreaInset>();
        dialogFrame = ui.Stack("Dialog", safe, false, 22); RosterUiElements.Stretch(dialogFrame);
        ui.Plate(dialogFrame, Panel);
        if (Wide) { dialogFrame.anchorMin = new Vector2(.15f, .06f); dialogFrame.anchorMax = new Vector2(.85f, .94f); }
        var heading = Row("DialogHeading", dialogFrame); Flex(ui.Text("Title", heading, title, ui.FontSize + 5, true).transform);
        if (headerCancel) Action("CloseShopDialog", heading, T("cancel"), () => { session.Cancel(); CloseModal(); }, 150);
        ui.Scroll("DialogBody", dialogFrame, out var rows); UiPopupLayer.Show(modal); return rows;
    }
    void CloseModal()
    {
        pickerOpen = false; pickerScroll = null; pickerCards.Clear();
        modalRebuild = null;
        if (modal == null) return; modal.SetActive(false); Destroy(modal); modal = null;
    }
    public void OpenProductDetails()
    {
        session.Cancel(); var p = projection.Product(session.ProductId); if (p == null) return;
        var rows = Dialog("ShopProductDetails", p.Name); BuildProductDetails(rows, p, true);
        modalRebuild = OpenProductDetails;
        var action = ui.Button("ReviewShopProduct", dialogFrame, PurchaseLabel(p), ReviewPurchase);
        action.interactable = projection.State(Save, p) == "available";
    }
    void OpenConfirmation()
    {
        var p = projection.Product(session.ProductId); if (p == null) return;
        var rows = Dialog("ShopConfirmation", T("confirmation"), false); confirmFrame = Time.frameCount;
        if (Wide) { dialogFrame.anchorMin = new Vector2(.24f, .19f); dialogFrame.anchorMax = new Vector2(.76f, .81f); }
        modalRebuild = () => { if (session.Confirming) OpenConfirmation(); };
        var participants = ui.Stack("ReviewedParticipants", rows, true, 10); ui.Plate(participants, new Color(.05f,.082f,.11f));
        participants.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var icon = RosterUiElements.Rect("ReviewedGlyph", participants); RosterUiElements.Size(icon, 92, 92);
        var glyph = icon.gameObject.AddComponent<CombatShopGlyph>(); glyph.Bind(p); glyph.color = p.IsGift ? Warning : ui.Accent; glyph.raycastTarget = false;
        var identity = ui.Stack("ReviewedIdentity", participants); Flex(identity);
        ui.Text("ReviewedProduct", identity, p.Name, ui.FontSize + 3, true);
        ui.Text("ReviewedHero", identity, T("toHero", GameText.Arg("hero", projection.Hero.displayName)), ui.FontSize, true);
        var portraitRoot = RosterUiElements.Rect("ReviewedPortrait", participants); RosterUiElements.Size(portraitRoot, 92, 74);
        var portrait = RosterUiElements.Rect("Photograph", portraitRoot); RosterUiElements.Stretch(portrait);
        var fit = portrait.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = .8f;
        var photograph = portrait.gameObject.AddComponent<RawImage>(); photograph.texture = recipientPortrait.texture; photograph.raycastTarget = false;
        photograph.color = photograph.texture != null ? Color.white : Color.clear;
        ui.Text("Expense", rows, Cost(p), ui.FontSize + 3, true).color = p.IsGift ? Warning : ui.Accent;
        int funds = p.IsGift ? Save.gold : Save.gems;
        ui.Text("BalanceBeforeAfter", rows, T("balanceChange", GameText.Arg("before", funds), GameText.Arg("after", funds - p.Price)));
        ui.Text("Effect", rows, !p.IsGift && !CombatShopProjection.EffectVerified(p.Id) ? T("unverifiedEffect") : p.Description);
        ui.Text("Consequence", rows, T(p.IsGift ? "offerWarning" : "directLearning")).color = Warning;
        var actions = Row("ConfirmActions", dialogFrame);
        var cancel = ui.Button("CancelShopPurchase", actions, T("cancel"), CancelPurchase);
        var confirm = ui.Button("ConfirmShopPurchase", actions, PurchaseLabel(p), ConfirmPurchase);
        confirm.GetComponent<Image>().color = Selected; confirm.gameObject.AddComponent<SynthesisConfirmationDelay>().Initialize(confirm);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cancel.gameObject);
    }
    void Choice(string title, string[] names, Action<int> selected)
    {
        var rows = Dialog("ShopChoice", title);
        modalRebuild = () => Choice(title, names, selected);
        for (int i = 0; i < names.Length; i++) { int n = i; ui.Button("ShopChoice_" + i, rows, names[i], () => selected(n)); }
    }
    void Toggle(Transform rows, string key, bool value, Action change)
    { ui.Button("ShopOption_" + key, rows, T(key) + " · " + GameText.Get(value ? "roster91.on" : "roster91.off"), () => { change(); SchedulePreferences(); RefreshData(); OpenFilters(); }); }
    public void OpenFilters()
    {
        session.Cancel(); var rows = Dialog("ShopFiltersDialog", T("filters")); var f = prefs.Current;
        modalRebuild = OpenFilters;
        var categories = new List<string> { "" }; var labels = new List<string> { T("all") };
        foreach (var p in projection.Catalog) if (p.IsGift == prefs.gifts && !categories.Contains(p.Category)) { categories.Add(p.Category); labels.Add(p.CategoryName); }
        ui.Button("ShopCategoryFilter", rows, T("category") + " · " + (f.category == "" ? T("all") : T("category." + f.category)), () => Choice(T("category"), labels.ToArray(), i => { f.category = categories[i]; SchedulePreferences(); RefreshData(); OpenFilters(); }));
        Toggle(rows, "availableOnly", f.availableOnly, () => f.availableOnly = !f.availableOnly);
        Toggle(rows, "affordableOnly", f.affordableOnly, () => f.affordableOnly = !f.affordableOnly);
        if (!prefs.gifts) Toggle(rows, "unlearnedOnly", f.unlearnedOnly, () => f.unlearnedOnly = !f.unlearnedOnly);
        else ui.Button("GiftTypeFilter", rows, T("giftType") + " · " + T(f.giftType < 0 ? "all" : f.giftType == 1 ? "functional" : "social"), () => Choice(T("giftType"), new[] { T("all"), T("social"), T("functional") }, i => { f.giftType = i - 1; SchedulePreferences(); RefreshData(); OpenFilters(); }));
        ui.Button("ApplyShopFilters", dialogFrame, T("apply"), () => { prefs.Current.scroll = 1; CloseModal(); RefreshData(); });
    }
    public void OpenOrder()
    {
        session.Cancel();
        var rows = Dialog("ShopOrder", T("sort"));
        modalRebuild = OpenOrder;
        foreach (CombatShopOrder order in Enum.GetValues(typeof(CombatShopOrder)))
        { var o = order; ui.Button("ShopOrder_" + o, rows, T("order." + o), () => { prefs.Current.order = o; SchedulePreferences(); CloseModal(); RefreshData(); }); }
        ui.Button("ShopOrderDirection", rows, GameText.Get(prefs.Current.descending ? "roster91.descending" : "roster91.ascending"), () => { prefs.Current.descending = !prefs.Current.descending; SchedulePreferences(); CloseModal(); RefreshData(); });
    }
    public void OpenPreferences()
    {
        session.Cancel(); var rows = Dialog("ShopPresentation", T("view")); var f = prefs.Current;
        modalRebuild = OpenPreferences;
        void Option(string key, bool value, Action change)
        { ui.Button("ShopPreference_" + key, rows, T(key) + " · " + GameText.Get(value ? "roster91.on" : "roster91.off"), () => { change(); SchedulePreferences(); RebuildLayout(); OpenPreferences(); }); }
        Option("compact", f.compact, () => f.compact = !f.compact);
        Option("grouped", f.grouped, () => f.grouped = !f.grouped);
        Option("secondary", f.secondary, () => f.secondary = !f.secondary);
        ui.Button("ShopEntrySize", rows, T("size"), () => Choice(T("size"), new[] { GameText.Get("roster91.size.0"), GameText.Get("roster91.size.1"), GameText.Get("roster91.size.2") }, i => { f.size = i; SchedulePreferences(); RebuildLayout(); OpenPreferences(); }));
        ui.Text("PreferencesScope", rows, T("preferencesScope"));
        ui.Button("RestoreShopPreferences", rows, T("restore"), () => { prefs = new CombatShopPreferences(); SchedulePreferences(); CloseModal(); RebuildLayout(); });
    }
    string FilterSummary()
    {
        var f = prefs.Current; var items = new List<string>();
        if (f.category != "") items.Add(T("category." + f.category));
        if (f.availableOnly) items.Add(T("availableOnly")); if (f.affordableOnly) items.Add(T("affordableOnly"));
        if (!prefs.gifts && f.unlearnedOnly) items.Add(T("unlearnedOnly"));
        if (prefs.gifts && f.giftType >= 0) items.Add(T(f.giftType == 1 ? "functional" : "social"));
        return items.Count == 0 ? T("browseHint") : string.Join(" · ", items);
    }
    void RefreshFilterTags()
    {
        Clear(filterTags); var f = prefs.Current; int count = 0;
        void Tag(string caption, Action remove)
        { count++; ui.Button("RemoveShopFilter", filterTags, T("removeFilter", GameText.Arg("filter", caption)), () => { remove(); QueryChanged(); }); }
        if (f.category != "") Tag(T("category." + f.category), () => f.category = "");
        if (f.availableOnly) Tag(T("availableOnly"), () => f.availableOnly = false);
        if (f.affordableOnly) Tag(T("affordableOnly"), () => f.affordableOnly = false);
        if (!prefs.gifts && f.unlearnedOnly) Tag(T("unlearnedOnly"), () => f.unlearnedOnly = false);
        if (prefs.gifts && f.giftType >= 0) Tag(T(f.giftType == 1 ? "functional" : "social"), () => f.giftType = -1);
        filterTags.gameObject.SetActive(count > 0); chips.gameObject.SetActive(false);
    }
    void OpenResult()
    {
        var r = receipt; if (r == null) return;
        var rows = Dialog("ShopResult", T(!r.gift ? "learnedResult" : r.accepted ? "acceptedResult" : "rejectedResult"));
        if (Wide) { dialogFrame.anchorMin = new Vector2(.18f, .25f); dialogFrame.anchorMax = new Vector2(.82f, .75f); }
        var close = dialogFrame.Find("DialogHeading/CloseShopDialog").GetComponent<Button>();
        close.GetComponentInChildren<Text>().text = "×"; RosterUiElements.Size(close.transform, ui.Target, ui.Target);
        modalRebuild = OpenResult;
        ui.Text("ResultHero", rows, r.heroName, ui.FontSize + 5, true);
        var p = projection.Product(r.productId); ui.Text("ResultProduct", rows, p.Name, ui.FontSize + 3, true);
        ui.Text("Debit", rows, T("debited", GameText.Arg("cost", Cost(p))));
        if (!r.gift)
        {
            foreach (var s in r.skills)
            { int split = s.LastIndexOf(" · ", StringComparison.Ordinal); ui.Text("ActualSkill", rows, split < 0 ? GameText.LocalizeLiteral(s) : GameText.LocalizeLiteral(s.Substring(0, split)) + " · " + T("level", GameText.Arg("level", s.Substring(split + 3)))); }
            if (r.assimilated.Count > 0) ui.Text("Assimilated", rows, T("assimilated", GameText.Arg("names", string.Join(", ", r.assimilated.ConvertAll(GameText.LocalizeLiteral)))));
            if (r.skills.Count == 0) ui.Text("FinalSkillState", rows, T("finalSkillState"));
        }
        else
        {
            ui.Text("GiftDecision", rows, T(r.accepted ? "acceptedExplanation" : "rejectedExplanation")).color = r.accepted ? ui.Accent : Warning;
            if (r.approvalBefore != r.approvalAfter) ui.Text("Approval", rows, T("approval") + " " + r.approvalBefore + " → " + r.approvalAfter);
            if (r.trustBefore != r.trustAfter) ui.Text("Trust", rows, T("trust") + " " + r.trustBefore + " → " + r.trustAfter);
            if (r.willBefore != r.willAfter) ui.Text("Willpower", rows, T("willpower") + " " + r.willBefore + " → " + r.willAfter);
            foreach (var a in r.aptitudes) ui.Text("Aptitude", rows, GameText.LocalizeLiteral(a.name) + " " + a.before + " → " + a.after);
            if (r.hiddenAptitudeChanged) ui.Text("HiddenFunctionalChange", rows, T("hiddenFunctionalChange"));
            if (r.accepted && p.Gift.uniqueFunctional && r.willBefore == r.willAfter && r.aptitudes.Count == 0 && !r.hiddenAptitudeChanged) ui.Text("NoFunctionalChange", rows, T("noFunctionalChange"));
        }
        if (!GameSaveService.LastSaveSucceeded)
        { ui.Text("SaveError", rows, T("saveFailed")).color = Warning; ui.Button("RetryShopSave", rows, T("retrySave"), () => { GameSaveService.Save(); CloseModal(); OpenResult(); }); }
        var actions = Row("ResultActions", dialogFrame);
        ui.Button("ResultHeroDetails", actions, T("heroDetails"), () => ShowHeroDetails(CombatShopProjection.Find(Save, r.heroId)));
        ui.Button("ContinueShop", actions, T("continue"), () => { CloseModal(); RefreshData(); });
        ui.Button("ResultBackBase", actions, T("back"), Close);
    }
}
