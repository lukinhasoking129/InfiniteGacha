using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V097PlayModeChecks
{
    static void PreparePortraits(GameSaveData save)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        // QA-only creation of these isolated fixtures' first photograph. Never
        // the player's portraits; shop browsing itself only calls LoadCurrent.
        var node = new GameObject("ShopFixturePhotograph", typeof(RectTransform), typeof(RawImage));
        try { foreach (var hero in save.heroes) HeroCardPortraitService.GetOrCapture(hero, node.GetComponent<RawImage>(), 256, 1); }
        finally { Object.Destroy(node); }
    }
    static IEnumerator AdditionalStates(CombatShopView view, GachaUI ui)
    {
        var save = GameSaveService.Current; var hero = save.heroes[0];
        ((HeroRosterPreferences)typeof(CombatShopView).GetField("pickerPrefs", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(view)).filter.Clear();
        save.partyPresets.Clear(); save.partyPresets.Add(new PartyPresetState { name = "QA", heroIds = new System.Collections.Generic.List<string> { hero.instanceId } });
        view.OpenHeroPicker(); yield return null;
        ClickShop("RecipientFilters", -1); yield return null;
        ClickShop("RecipientTeam", -1); yield return null;
        ClickShop("ShopChoice_1", -1); yield return null;
        Check(view.ActiveRecipientViews == 1, "Free recipient team filter includes assigned hero");
        if (ui != null) Capture(ui, "Recipient-FreeFilter", 1920, 1080);
        view.CancelPurchase(); yield return null;
        view.OpenFilters(); yield return null;
        if (ui != null) Capture(ui, "Filters", 1920, 1080);
        view.CancelPurchase(); yield return null;
        view.OpenPreferences(); yield return null;
        if (ui != null) Capture(ui, "Presentation", 1920, 1080);
        view.CancelPurchase(); yield return null;
        view.SelectTab(false); view.SelectProduct("composure_1"); yield return null;
        int funds = save.gems; save.gems = 0; view.RefreshData();
        Check(view.Session.Blocked(save) == "balance", "Insufficient balance state");
        if (ui != null) Capture(ui, "InsufficientBalance", 1920, 1080);
        save.gems = funds;
        var original = JsonUtility.ToJson(hero);
        HeroSkillRules.Ensure(hero);
        while (hero.abilities.Count < HeroSkillRules.SkillCapacity(hero)) hero.abilities.Add(new HeroSkillInstance { displayName = "QA " + hero.abilities.Count, level = 1 });
        view.RefreshData(); Check(view.Session.Blocked(save) == "capacity", "Capacity state");
        if (ui != null) Capture(ui, "CapacityReached", 1920, 1080);
        save.heroes[0] = JsonUtility.FromJson<HeroInstance>(original); hero = save.heroes[0];
        hero.receivedGiftIds.Add("guardian_charm"); view.SelectTab(true); view.SelectProduct("guardian_charm"); yield return null;
        Check(view.Session.Blocked(save) == "received", "Unique received state");
        if (ui != null) Capture(ui, "UniqueReceived", 1920, 1080);
        save.heroes[0] = JsonUtility.FromJson<HeroInstance>(original);
        bool accepted = false, rejected = false;
        // Execute actual UI transactions on isolated accounts to cover both
        // results; no live-user preview or prediction of the next gift.
        for (int seed = 1; seed <= 20 && (!accepted || !rejected); seed++)
        {
            var fixture = V097DomainChecks.Fixture(seed); save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.giftSequence = 0;
            view.SelectHero("receiver"); view.SelectTab(true); view.SelectProduct("wildflowers"); yield return null;
            view.ReviewPurchase(); yield return null; view.ConfirmPurchase(); yield return null;
            Check(view.Receipt != null && save.giftSequence == 1, "Gift outcome fixture failed");
            if (view.Receipt.accepted) accepted = true; else rejected = true;
            if (ui != null) Capture(ui, view.Receipt.accepted ? "GiftAccepted" : "GiftRefused", 1920, 1080);
            view.CancelPurchase(); yield return null;
        }
        Check(accepted && rejected, "UI does not cover accepted and refused paid gifts");
        save.heroes.Clear(); save.heroes.AddRange(V097DomainChecks.Fixture().heroes); PreparePortraits(save);
        view.SelectHero("receiver"); view.SelectTab(false);
    }
}
