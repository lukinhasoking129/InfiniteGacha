using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Local presentation island. Commerce, RNG and persistence remain in existing services.
public sealed partial class CombatShopView : MonoBehaviour
{
    RosterUiElements ui;
    Canvas canvas;
    Action purchased, exited;
    RectTransform layout, catalogContent, detailRows, footer;
    ScrollRect catalogScroll;
    Text balance, recipientText, recipientMeta, resultCount, empty, status, chips;
    RectTransform filterTags;
    RawImage recipientPortrait;
    Button booksTab, giftsTab, buy, inspect, collapse, clearFilters, filterButton, orderButton;
    InputField search;
    GameObject modal, detailPanel;
    readonly Dictionary<string, CombatShopProductCard> cards = new Dictionary<string, CombatShopProductCard>();
    readonly List<RectTransform> groupHeaders = new List<RectTransform>();
    readonly CombatShopProjection projection = new CombatShopProjection();
    readonly CombatShopSession session = new CombatShopSession();
    CombatShopPreferences prefs;
    CombatShopReceipt receipt;
    bool initialized, rebuilding, dirty, suppressScroll, collapsed, sharedCurrency, expandedDetails;
    Action help, settings;
    float saveAt, lastWidth, lastScale;
    bool lastTouch;
    Action modalRebuild;
    int confirmFrame;
    public CombatShopSession Session => session;
    public CombatShopPreferences Preferences => prefs;
    public CombatShopReceipt Receipt => receipt;
    public IReadOnlyList<CombatShopProduct> Products => projection.Results;
    public string RecipientId => session.HeroId;
    public bool ConfirmationVisible => session.Confirming && modal != null;
    GameSaveData Save => GameSaveService.Current;
    public static string T(string key, params TextArgument[] args) => GameText.Get("shop97." + key, args);
    public static string Cost(CombatShopProduct p) => T(p.IsGift ? "goldCost" : "gemCost", GameText.Arg("cost", p.Price));
    public void Initialize(Font font, Canvas target, Action purchase, Action exit, bool useSharedCurrency = false, Action showHelp = null, Action showSettings = null)
    {
        canvas = target; ui = new RosterUiElements(font, canvas); purchased = purchase; exited = exit; sharedCurrency = useSharedCurrency;
        help = showHelp; settings = showSettings;
        prefs = CombatShopPreferences.Read(Save); gameObject.AddComponent<SummonUiScope>(); initialized = true;
        GameText.Changed += RebuildForViewport; PlayerAccessibility.Changed += RebuildForViewport; RebuildLayout();
    }
    public void SelectHero(string id)
    {
        if (CombatShopProjection.Find(Save, id) == null) return;
        session.SelectHero(id); receipt = null; CloseModal(); RefreshData();
    }
    public void SelectProduct(string id)
    {
        var p = projection.Product(id); if (p == null || p.IsGift != prefs.gifts) return;
        session.SelectProduct(id); prefs.Current.selectedId = id; receipt = null; collapsed = false;
        SchedulePreferences(); RefreshData();
        if (!Wide) OpenProductDetails();
    }
    public void SelectTab(bool gifts)
    {
        session.Cancel(); CloseModal(); prefs.gifts = gifts; receipt = null;
        session.SelectProduct(prefs.Current.selectedId); SchedulePreferences(); RebuildLayout();
    }
    public void RefreshData()
    {
        if (!initialized || rebuilding) return;
        if (CombatShopProjection.Find(Save, session.HeroId) == null) session.SelectHero(null);
        projection.SetHero(CombatShopProjection.Find(Save, session.HeroId)); projection.Fill(Save, prefs);
        balance.text = T("balance", GameText.Arg("gems", Save.gems), GameText.Arg("gold", Save.gold));
        var hero = projection.Hero;
        recipientText.text = hero == null ? T("chooseRecipient") : hero.displayName;
        recipientMeta.text = hero == null ? T("recipientHint") : hero.Stars + " · " + T("level", GameText.Arg("level", hero.level)) + " · " +
            GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)) + " · " + TeamLabel(HeroRosterProjection.TeamIndex(Save, hero.instanceId)) +
            (HeroRosterProjection.TeamIndex(Save, hero.instanceId) < 0 ? "" : " · " + GameText.Get("roster68.duty." + hero.squadDuty)) +
            (prefs.gifts ? "" : " · " + T("skillCapacity", GameText.Arg("count", projection.SkillCount), GameText.Arg("capacity", projection.SkillCapacity)));
        recipientPortrait.texture = hero == null ? null : HeroCardPortraitService.LoadCurrent(hero);
        recipientPortrait.color = recipientPortrait.texture == null ? Color.clear : Color.white;
        resultCount.text = T(prefs.gifts ? "giftCount" : "bookCount", GameText.Arg("count", projection.Results.Count));
        if (!projection.Results.Exists(p => p.Id == session.ProductId)) session.SelectProduct(null);
        chips.text = FilterSummary();
        clearFilters.gameObject.SetActive(HasFilters);
        orderButton.GetComponentInChildren<Text>().text = T("order." + prefs.Current.order) + (prefs.Current.descending ? " ↓" : " ↑");
        filterButton.GetComponentInChildren<Text>().text = T("filters") + (HasFilters ? " •" : "");
        RefreshFilterTags();
        empty.gameObject.SetActive(projection.Results.Count == 0); empty.text = T("noResults");
        booksTab.GetComponent<Image>().color = prefs.gifts ? Panel : Selected;
        giftsTab.GetComponent<Image>().color = prefs.gifts ? Selected : Panel;
        RefreshDetails(); ReflowProducts();
    }
    public void ReviewPurchase()
    {
        if (GameSaveService.WriteProtected) { SetStatus(T("saveBlocked")); return; }
        if (!session.Review(Save)) { SetStatus(T("state." + (session.Blocked(Save) ?? "noProduct"))); return; }
        OpenConfirmation();
    }
    public void ConfirmPurchase()
    {
        if (!session.Confirming || Time.frameCount <= confirmFrame) return;
        if (GameSaveService.WriteProtected) { session.Cancel(); CloseModal(); SetStatus(T("saveBlocked")); return; }
        if (!session.Commit(Save, out var r, out var reason)) { CloseModal(); RefreshData(); SetStatus(T("state." + reason)); return; }
        receipt = r; CloseModal(); GameEventBus.Publish(new UiConfirm("combat_shop_purchase"));
        // Official save/roster notification happens before the visual result.
        purchased?.Invoke(); RefreshData(); OpenResult();
    }
    public void CancelPurchase() { session.Cancel(); CloseModal(); }
    public void Hide() { session.Cancel(); CloseModal(); FlushPreferences(); }
    public void ReflowForCapture() { RebuildForViewport(); Canvas.ForceUpdateCanvases(); }
    public void Close() { Hide(); exited?.Invoke(); }
    void ShowHeroDetails(HeroInstance hero) { if (hero != null && HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.ShowReadOnly(hero); }
    void SetStatus(string value) { status.text = value; RefreshFooter(); }
    void RefreshFooter() { if (footer != null) footer.gameObject.SetActive(inspect.gameObject.activeSelf || !string.IsNullOrEmpty(status.text)); }
    void SchedulePreferences()
    { dirty = true; saveAt = Time.unscaledTime + .4f; }
    void FlushPreferences()
    { if (!dirty || GameSaveService.WriteProtected) return; dirty = false; Save.combatShopPreferences = JsonUtility.FromJson<CombatShopPreferences>(JsonUtility.ToJson(prefs)); GameSaveService.Save(); }
    void Update()
    {
        if (!initialized) return;
        if (dirty && Time.unscaledTime >= saveAt) FlushPreferences();
        float width = ((RectTransform)transform).rect.width;
        if (Mathf.Abs(width - lastWidth) > 8 || Mathf.Abs(canvas.scaleFactor - lastScale) > .01f || lastTouch != GameInput.TouchMode) RebuildForViewport();
        if (pickerOpen && pickerScroll != null && Mathf.Abs(pickerWidth - pickerScroll.viewport.rect.width) > 4) ReflowPicker();
    }
    void OnDisable() { if (initialized) Hide(); }
    void OnDestroy() { GameText.Changed -= RebuildForViewport; PlayerAccessibility.Changed -= RebuildForViewport; }
}
