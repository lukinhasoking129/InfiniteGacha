using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static partial class V097PlayModeChecks
{
    static readonly List<string> metrics = new List<string>();
    static IEnumerator ExerciseShop(CombatShopView view, GachaUI ui)
    {
        Check(view != null, "Shop not integrated"); var s = GameSaveService.Current;
        s.testMode = false; s.tutorialCompleted = true; s.ftue = null; s.story = null; s.activeMission = null; s.gold = 1000000; s.gems = 100000;
        s.heroes.Clear(); s.heroes.AddRange(V097DomainChecks.Fixture().heroes); view.SelectTab(false);
        PreparePortraits(s);
        var originalHeroes = s.heroes.ConvertAll(CombatShopProjection.Copy);
        view.SelectHero("receiver"); yield return null; yield return null;
        V0971DomainChecks.CheckPresentation(view);
        // Presentation assertions rebuild the tabs synchronously. Native graphics
        // must register on a rendered frame before the next pointer raycast.
        yield return null; yield return null;
        if (ui != null)
        {
            Check(!GameObject.Find("PersistentGuide") && !GameObject.Find("InGameSettings"), "Duplicated shared helper controls over shop");
            string state = GameplaySnapshot(s);
            ClickShop("ShopHelp", -1); yield return null;
            Check(NexusCompanionUI.Instance.HelpVisible, "Shop help does not open official guide");
            Capture(ui, "ShopHelp", 1920, 1080); NexusCompanionUI.Instance.CloseHelp(); yield return null;
            ClickShop("ShopSettings", -1); yield return null;
            Check(ui.StartupUI.InGameSettingsVisible, "Shop settings does not open official settings");
            Capture(ui, "ShopSettings", 1920, 1080); ui.StartupUI.CloseInGameSettings(); yield return null;
            Check(view.isActiveAndEnabled && !ui.StartupUI.InGameSettingsVisible, "Settings return loses shop");
            AssertGameplay(state, s, "Help/settings consultation changes gameplay");
        }
        metrics.Clear(); metrics.Add("operation,elapsed_ms,managed_memory_bytes,active_recipient_views,scope");
        Measure(view, "refresh_catalog", view.RefreshData);
        Check(view.Products.Count == 11, "Books mixed with gifts");
        foreach (bool touch in new[] { false, true })
        {
            GameInput.ForceTouchForTests = touch; view.RebuildLayout(); yield return null;
            Measure(view, "books_tab_" + (touch ? "touch" : "mouse"), () => view.SelectTab(false));
            Measure(view, "product_selection_" + (touch ? "touch" : "mouse"), () => view.SelectProduct("riding_1")); yield return null;
            CheckCatalogBounds(view);
            if (ui != null)
            {
                string heroId = view.RecipientId, productId = view.Session.ProductId;
                float position = view.Preferences.Current.scroll; string snapshot = GameplaySnapshot(s);
                ClickShop(touch ? "ProductHeroDetails" : "ShopHeroDetails", touch ? 1 : -1); yield return null;
                Check(HeroPreviewPanel.Instance.Visible, "Recipient details not accessible");
                Capture(ui, "RecipientDetails", 1920, 1080);
                HeroPreviewPanel.Instance.Hide(); yield return null;
                Check(view.RecipientId == heroId && view.Session.ProductId == productId && Mathf.Abs(view.Preferences.Current.scroll - position) < .01f,
                    "Recipient details loses shop context");
                AssertGameplay(snapshot, s, "Read-only recipient details changes gameplay");
                if (touch) { view.CancelPurchase(); yield return null; }
            }
            if (ui != null) Capture(ui, "Books-" + (touch ? "TouchSim" : "PC"), 1920, 1080);
            string initial = GameplaySnapshot(s), fullBefore = JsonUtility.ToJson(s); int gems = s.gems;
            Measure(view, "review_" + (touch ? "touch" : "mouse"), view.ReviewPurchase); yield return null;
            Check(view.ConfirmationVisible, "Gem confirmation absent");
            Check(GameObject.Find("Expense").GetComponent<Text>().text.Contains("500"), "Wrong exact cost");
            GameText.SetLocale("en", false); Check(view.ConfirmationVisible, "Locale change loses reviewed context");
            PlayerAccessibility.SetFontPercent(125); Check(view.ConfirmationVisible, "Font change loses reviewed context");
            PlayerAccessibility.SetFontPercent(100); GameText.SetLocale("pt-BR", false);
            if (ui != null) Capture(ui, "GemConfirmation", 1920, 1080);
            yield return null; yield return null;
            if (touch) ClickShop("CancelShopPurchase", 1);
            else
            {
                var cancel = GameObject.Find("CancelShopPurchase");
                Check(cancel != null && EventSystem.current.currentSelectedGameObject == cancel, "Keyboard focus is not safe Cancel");
                ExecuteEvents.Execute(cancel, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            }
            yield return null; AssertGameplay(initial, s, "Cancel changes gameplay");
            if (fullBefore != JsonUtility.ToJson(s)) File.WriteAllText(OutputRoot + "/cancel-state-difference.txt", "Gameplay identical. Only combatShopPreferences excluded: intentional debounced UI preference persistence. Domain queries also tested against full JSON.\n");
            view.ReviewPurchase(); yield return new WaitForSecondsRealtime(.35f);
            ClickShop("ConfirmShopPurchase", touch ? 1 : -1); view.ConfirmPurchase(); yield return null;
            Check(s.gems == gems - 500 && HeroSkillRules.HasLearnedAbility(s.heroes[0], "Hipismo Iniciante"), "Book spend/learning");
            Check(!view.Session.Confirming && GameObject.Find("ShopResult") != null, "Result absent");
            GameText.SetLocale("en", false); Check(GameObject.Find("ShopResult") != null && !view.Session.Confirming, "Result locale change loses/repeats purchase");
            GameText.SetLocale("pt-BR", false);
            if (ui != null) Capture(ui, "BookLearned", 1920, 1080);
            yield return null; yield return null; // Recreated popup graphics need a native Canvas update before raycasting.
            ClickShop("ContinueShop", touch ? 1 : -1); yield return null;
            Check(GameObject.Find("CombatShop") != null, "Purchase closed shop");
            view.SelectProduct("composure_1"); yield return null; view.ReviewPurchase(); yield return null;
            int reserve = s.gems; s.gems = 0; string blocked = GameplaySnapshot(s);
            view.ConfirmPurchase(); AssertGameplay(blocked, s, "Stale balance charge"); s.gems = reserve;
            view.SelectTab(true); view.SelectProduct("wildflowers"); yield return null;
            initial = GameplaySnapshot(s); Measure(view, "product_details_" + (touch ? "touch" : "mouse"), view.OpenProductDetails); yield return null;
            AssertGameplay(initial, s, "Details preview mutates hero");
            view.CancelPurchase(); view.ReviewPurchase(); yield return null;
            Check(GameObject.Find("Consequence").GetComponent<Text>().text.Contains(GameText.Locale == "en" ? "refuse" : "recusar"), "Gift consequence absent");
            if (ui != null) Capture(ui, "GiftConfirmation", 1920, 1080);
            int gold = s.gold, sequence = s.giftSequence; yield return null; yield return null; yield return new WaitForSecondsRealtime(.35f);
            ClickShop("ConfirmShopPurchase", touch ? 1 : -1); view.ConfirmPurchase(); yield return null;
            Check(s.gold == gold - 600 && s.giftSequence == sequence + 1 && view.Receipt != null, "Gift duplicate/uncharged refusal");
            if (ui != null) Capture(ui, view.Receipt.accepted ? "GiftAccepted" : "GiftRefused", 1920, 1080);
            yield return null; yield return null;
            ClickShop("ContinueShop", touch ? 1 : -1); yield return null;
            // Separate fixtures for each input provider, not altering the real account.
            s.heroes.Clear(); s.heroes.AddRange(originalHeroes.ConvertAll(CombatShopProjection.Copy)); view.SelectHero("receiver");
        }
        GameInput.ForceTouchForTests = false;
        foreach (int count in new[] { 10, 50, 200, 500 })
        {
            var picker = (HeroRosterPreferences)typeof(CombatShopView).GetField("pickerPrefs", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(view);
            picker.filter.Clear();
            s.heroes.Clear();
            for (int i = 0; i < count; i++) s.heroes.Add(new HeroInstance { instanceId = "shop_" + i, displayName = "Fixture " + i, isAlive = true, starGrade = 1, level = 1 });
            Measure(view, "recipient_open_" + count, view.OpenHeroPicker); yield return null; yield return null;
            Check(view.ActiveRecipientViews < 20, "Recipient selector not virtualized");
            var scroll = GameObject.Find("ShopRecipients").GetComponent<ScrollRect>(); Measure(view, "recipient_scroll_" + count, () => scroll.verticalNormalizedPosition = 0); yield return null;
            Check(view.ActiveRecipientViews < 20, "Scroll creates every recipient");
            var input = GameObject.Find("SearchShopHero").GetComponent<InputField>(); Measure(view, "recipient_search_" + count, () => input.text = "Fixture " + count / 10); yield return null;
            view.CancelPurchase(); yield return null;
        }
        s.heroes.Clear(); s.heroes.AddRange(originalHeroes.ConvertAll(CombatShopProjection.Copy)); view.SelectHero("receiver"); view.SelectTab(false);
        yield return AdditionalStates(view, ui);
        int originalSize = view.Preferences.Current.size;
        view.Preferences.Current.size = 0; view.RebuildLayout(); yield return null;
        float smallIcon = view.GetComponentsInChildren<CombatShopGlyph>().First(g => g.name == "ProductGlyph").rectTransform.rect.width;
        view.Preferences.Current.size = 2; view.RebuildLayout(); yield return null;
        Check(view.GetComponentsInChildren<CombatShopGlyph>().First(g => g.name == "ProductGlyph").rectTransform.rect.width > smallIcon,
            "Entry size does not change actual icons");
        view.Preferences.Current.size = originalSize; view.RebuildLayout(); yield return null;
        view.Preferences.books.compact = true; view.Preferences.books.search = ""; view.Preferences.books.scroll = .5f; view.RebuildLayout(); yield return null;
        Check(view.Products.Count == 11 && view.Preferences.books.scroll <= .51f, "Layout loses scroll");
        foreach (var g in view.GetComponentsInChildren<Graphic>(true)) Check(g.GetComponent<CanvasRenderer>() != null, "Missing CanvasRenderer: " + g.name);
        int cameras = Resources.FindObjectsOfTypeAll<Camera>().Length, textures = Resources.FindObjectsOfTypeAll<RenderTexture>().Length;
        for (int i = 0; i < 20; i++) { view.SelectTab(i % 2 == 0); view.OpenPreferences(); view.CancelPurchase(); yield return null; }
        Check(Resources.FindObjectsOfTypeAll<Camera>().Length <= cameras && Resources.FindObjectsOfTypeAll<RenderTexture>().Length <= textures, "UI leaks cameras/RTs");
        if (ui != null)
        {
            // Fixture construction publishes real skill notices. Let those
            // transient notices finish before photographing the resting UI.
            yield return new WaitForSecondsRealtime(5.1f);
            Capture(ui, "Books-Compact", 1920, 1080);
            view.Preferences.books.compact = false; view.RebuildLayout(); yield return null;
            foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
            {
                GameText.SetLocale(locale, false);
                foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1366,768), new Vector2Int(1920,1080), new Vector2Int(2560,1440), new Vector2Int(3840,2160), new Vector2Int(2520,1080), new Vector2Int(2340,1080), new Vector2Int(2556,1179), new Vector2Int(2360,1640) })
                {
                    view.SelectTab(false); yield return null; Capture(ui, "Books-" + locale, size.x, size.y);
                    view.SelectTab(true); yield return null; Capture(ui, "Gifts-" + locale, size.x, size.y);
                }
            }
            PlayerAccessibility.SetFontPercent(150); yield return null; Capture(ui, "Font150-Pseudo", 1920, 1080); PlayerAccessibility.SetFontPercent(100);
        }
        GameText.SetLocale("pt-BR", false); Directory.CreateDirectory(OutputRoot); File.WriteAllLines(OutputRoot + "/ui-metrics.csv", metrics);
    }
    static string GameplaySnapshot(GameSaveData save)
    {
        var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        copy.combatShopPreferences = null; // Only debounced, intentional presentation preference persistence is excluded.
        return JsonUtility.ToJson(copy);
    }
    static void AssertGameplay(string before, GameSaveData save, string reason)
    {
        string after = GameplaySnapshot(save);
        if (before != after)
        {
            Directory.CreateDirectory(OutputRoot); File.WriteAllText(OutputRoot + "/failed-state-before.json", before);
            File.WriteAllText(OutputRoot + "/failed-state-after.json", after);
        }
        Check(before == after, reason);
    }
    static void Measure(CombatShopView view, string operation, System.Action action)
    { var watch = System.Diagnostics.Stopwatch.StartNew(); action(); watch.Stop(); metrics.Add(operation + "," + watch.Elapsed.TotalMilliseconds.ToString("F4", System.Globalization.CultureInfo.InvariantCulture) + "," + System.GC.GetTotalMemory(false) + "," + view.ActiveRecipientViews + ",Editor_call_not_player_frame_GC_unavailable"); }
    static void ClickShop(string name, int pointer)
    {
        var button = GameObject.Find(name)?.GetComponent<Button>(); Check(button != null && button.interactable, "Missing/disabled " + name);
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left };
        if (SessionState.GetBool(Graphics, false))
        {
            Canvas.ForceUpdateCanvases(); var c = button.GetComponentInParent<Canvas>().rootCanvas;
            data.position = RectTransformUtility.WorldToScreenPoint(c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera, button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject, "Popup occluded: " + name + " / " + string.Join(",", hits.Take(4).Select(h => h.gameObject.name)));
        }
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void ValidateShopLayout(CombatShopView view)
    {
        ValidateShopRoot(view.gameObject);
        foreach (string name in new[] { "ShopConfirmation", "ShopResult", "ShopFiltersDialog", "ShopPresentation", "ShopHeroPicker", "ShopProductDetails" })
        { var popup = GameObject.Find(name); if (popup != null) ValidateShopRoot(popup); }
    }
    static void CheckCatalogBounds(CombatShopView view)
    {
        var scroll = view.GetComponentsInChildren<ScrollRect>().First(s => s.name == "ShopCatalog");
        foreach (var card in view.GetComponentsInChildren<CombatShopProductCard>())
        {
            var r = (RectTransform)card.transform;
            Check(r.anchoredPosition.x >= 0 && r.anchoredPosition.x + r.rect.width <= scroll.viewport.rect.width + 1,
                "Inspection activation leaves card outside catalog viewport: " + card.name);
        }
    }
    static void ValidateShopRoot(GameObject root)
    {
        foreach (var t in root.GetComponentsInChildren<Text>())
        {
            if (string.IsNullOrEmpty(t.text)) continue;
            float h = t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text, t.GetGenerationSettings(t.rectTransform.rect.size)) / t.pixelsPerUnit;
            Check(h <= t.rectTransform.rect.height + 2, "Truncated " + t.name + " required=" + h + " actual=" + t.rectTransform.rect.height + " locale=" + GameText.Locale);
        }
        foreach (var b in root.GetComponentsInChildren<Button>()) Check(((RectTransform)b.transform).rect.height >= 48, "Touch target " + b.name);
    }
}
