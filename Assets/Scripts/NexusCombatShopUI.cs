using UnityEngine;

public sealed partial class NexusNavigationUI
{
    GameObject combatShopPanel;
    CombatShopView combatShopView;
    string combatShopHeroId;
    public CombatShopView ShopView => combatShopView;

    void BuildCombatShopUI(Transform canvas)
    {
        // One local compact header replaces the legacy title/resource/tab rails.
        // Help/settings still open their official shared panels.
        var panel = RosterUiElements.Rect("CombatShop", canvas);
        panel.anchorMin = new Vector2(.02f, .02f); panel.anchorMax = new Vector2(.98f, .985f);
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        panel.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(.018f, .027f, .053f, .98f);
        combatShopPanel = panel.gameObject;
        combatShopView = panel.gameObject.AddComponent<CombatShopView>();
        combatShopView.Initialize(font, canvas.GetComponent<Canvas>(), () =>
        { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); ui.currency.RefreshFromSave(); }, CloseCombatShop, false,
            () => NexusCompanionUI.Instance?.ShowHelp(), () => ui.StartupUI.OpenInGameSettings());
        combatShopPanel.SetActive(false);
    }
    void OpenCombatShop() => Show(NexusPage.CombatShop);
    void HideCombatShop()
    {
        if (combatShopPanel != null && combatShopPanel.activeSelf) NexusCompanionUI.Instance?.EmbedInBase(false);
        if (combatShopView != null) combatShopView.Hide(); if (combatShopPanel != null) combatShopPanel.SetActive(false);
    }
    void CloseCombatShop() => Show(NexusPage.Nexus);
    HeroInstance CombatShopHero() => CombatShopProjection.Find(GameSaveService.Current, combatShopView?.RecipientId);
    void RefreshCombatShop()
    {
        if (combatShopView == null) return;
        NexusCompanionUI.Instance?.EmbedInBase(true);
        if (!string.IsNullOrEmpty(combatShopHeroId)) { combatShopView.SelectHero(combatShopHeroId); combatShopHeroId = null; }
        combatShopView.RefreshData();
    }
    // All existing entry points route through the same conscious review.
    void BuyCombatShopBook(CombatShopBook book) { if (book == null) return; combatShopView.SelectTab(false); combatShopView.SelectProduct(book.id); combatShopView.ReviewPurchase(); }
    void BuyCombatShopGift(CombatShopGift gift) { if (gift == null) return; combatShopView.SelectTab(true); combatShopView.SelectProduct(gift.id); combatShopView.ReviewPurchase(); }
}
