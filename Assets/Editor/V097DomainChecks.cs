using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V097DomainChecks
{
    static int checks;
    static void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException(why); }
    public static GameSaveData Fixture(int seed = 41)
    {
        var save = V095DomainChecks.Fixture(seed); save.gold = 1000000; save.gems = 100000;
        save.ftue = null; save.tutorialCompleted = true; save.activeMission = null;
        return save;
    }
    static GameSaveData Clone(GameSaveData s)
    { var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s)); copy.activeMission = null; return copy; }
    public static void RunAssertions(string outputRoot = "Docs/0.97.0")
    {
        checks = 0; GameText.Initialize(null);
        Check(CombatShopRules.All.Count == 11 && CombatShopRules.Gifts.Count == 8, "Catalog unexpectedly expanded");
        var projection = new CombatShopProjection(); var preferences = new CombatShopPreferences();
        var pure = Fixture(); pure.heroes[0].abilities = null; pure.heroes[0].receivedGiftIds = null; pure.heroes[0].identityVersion = 0;
        string before = JsonUtility.ToJson(pure);
        for (int i = 0; i < 20; i++)
        {
            projection.SetHero(pure.heroes[0]); projection.Fill(pure, preferences);
            foreach (var product in projection.Catalog) projection.State(pure, product);
            CombatShopPreferences.Read(pure);
            Check(before == JsonUtility.ToJson(pure), "Browsing normalizes live hero/save");
        }
        bool accepted = false, rejected = false;
        foreach (var p in projection.Catalog)
            for (int seed = 1; seed <= 20; seed++)
            {
                var expected = Fixture(seed); var actual = Clone(expected);
                bool expectedAccepted = true;
                bool ok = p.IsGift ? CombatShopRules.BuyGift(expected, expected.heroes[0], p.Gift, out _, out expectedAccepted) : CombatShopRules.Buy(expected, expected.heroes[0], p.Book, out _);
                var transaction = new CombatShopSession(); transaction.SelectHero(actual.heroes[0].instanceId); transaction.SelectProduct(p.Id);
                string reviewed = JsonUtility.ToJson(actual);
                Check(transaction.Review(actual), "Cannot review " + p.Id);
                Check(reviewed == JsonUtility.ToJson(actual), "Review mutates " + p.Id);
                Check(transaction.Commit(actual, out var receipt, out _) == ok, "Command outcome differs " + p.Id);
                Check(JsonUtility.ToJson(expected) == JsonUtility.ToJson(actual), "Rules/state changed " + p.Id + " seed " + seed);
                Check(receipt != null && receipt.accepted == expectedAccepted && receipt.price == p.Price, "Receipt not actual outcome");
                reviewed = JsonUtility.ToJson(actual); Check(!transaction.Commit(actual, out _, out _) && reviewed == JsonUtility.ToJson(actual), "Duplicate charge");
                if (p.IsGift) { accepted |= expectedAccepted; rejected |= !expectedAccepted; Check(actual.gold == 1000000 - p.Price && actual.giftSequence == 1, "Gift did not debit exactly once"); }
                else Check(actual.gems == 100000 - p.Price && HeroSkillRules.HasLearnedAbility(actual.heroes[0], p.Book.skillName), "Book not learned/charged");
                foreach (var s in receipt.skills) Check(actual.heroes[0].abilities.Exists(a => a != null && s == a.displayName + " · " + a.level), "Receipt shows consumed intermediate skill");
            }
        Check(accepted && rejected, "Sample did not cover paid acceptance and refusal");
        var hiddenBefore = CombatShopProjection.Copy(Fixture().heroes[0]);
        hiddenBefore.aptitudes = new List<HeroAptitudeInstance> { new HeroAptitudeInstance { displayName = "Hidden fixture aptitude", level = 3, isRevealed = false } };
        var hiddenAfter = CombatShopProjection.Copy(hiddenBefore); hiddenAfter.aptitudes[0].level++;
        var hiddenReceipt = CombatShopReceipt.Create(hiddenBefore, hiddenAfter, projection.Product("masterwork_tools"), true);
        Check(hiddenReceipt.hiddenAptitudeChanged && hiddenReceipt.aptitudes.Count == 0, "Receipt leaks hidden aptitude identity/level");
        Check(!hiddenAfter.aptitudes[0].isRevealed && hiddenAfter.aptitudes[0].level == 4, "Receipt changes hidden aptitude state");
        hiddenAfter.aptitudes[0].isRevealed = true;
        var visibleReceipt = CombatShopReceipt.Create(hiddenBefore, hiddenAfter, projection.Product("masterwork_tools"), true);
        Check(!visibleReceipt.hiddenAptitudeChanged && visibleReceipt.aptitudes.Count == 1, "Revealed aptitude change omitted");
        foreach (string change in new[] { "balance", "hero", "product", "dead", "mission", "tutorial", "unique", "learned", "save", "cancel" })
        {
            var save = Fixture(); var t = new CombatShopSession();
            t.SelectHero("receiver"); t.SelectProduct(change == "unique" ? "guardian_charm" : "riding_1"); Check(t.Review(save), "Stale fixture review");
            switch (change)
            {
                case "balance": save.gems = 0; break;
                case "hero": t.SelectHero("material"); break;
                case "product": t.SelectProduct("composure_1"); break;
                case "dead": save.heroes[0].isAlive = false; break;
                case "mission": save.activeMission = new MissionRun(); break;
                case "tutorial": save.tutorialCompleted = false; save.tutorialStage = 0; break;
                case "unique": save.heroes[0].receivedGiftIds.Add("guardian_charm"); break;
                case "learned": HeroSkillRules.AddDevelopedAbility(save.heroes[0], "Hipismo Iniciante", "Mobilidade", "Fixture", "Fixture"); break;
                case "save": save = Clone(save); break;
                case "cancel": t.Cancel(); break;
            }
            before = JsonUtility.ToJson(save); Check(!t.Commit(save, out _, out _) && before == JsonUtility.ToJson(save), "Stale/canceled purchase executed: " + change);
        }
        var regular = Fixture(); projection.SetHero(regular.heroes[0]); projection.Fill(regular, preferences);
        Check(projection.Results.Count == 11 && projection.Results.All(p => !p.IsGift), "Mixed tabs");
        preferences.books.category = "Exploração"; projection.Fill(regular, preferences); Check(projection.Results.Count == 3, "Category filter");
        preferences.books.ClearFilters(); preferences.books.search = "resistencia a dor"; projection.Fill(regular, preferences); Check(projection.Results.Count == 1 && projection.Results[0].Id == "pain_resistance_1", "Accent search");
        preferences.gifts = true; preferences.presents.giftType = 1; projection.Fill(regular, preferences); Check(projection.Results.Count == 2, "Unique functional filter");
        preferences.presents.ClearFilters(); preferences.presents.order = CombatShopOrder.Price; projection.Fill(regular, preferences);
        Check(projection.Results[0].Price == 600 && projection.Results.Last().Price == 18000, "Numeric price order");
        regular.heroes[0].receivedGiftIds.Add("guardian_charm"); projection.SetHero(regular.heroes[0]); Check(projection.State(regular, projection.Product("guardian_charm")) == "received", "Unique remains buyable");
        var cap = Fixture(); var h = cap.heroes[0]; HeroSkillRules.Ensure(h);
        while (h.abilities.Count < HeroSkillRules.SkillCapacity(h)) h.abilities.Add(new HeroSkillInstance { displayName = "Fixture " + h.abilities.Count, level = 1 });
        projection.SetHero(h); Check(projection.State(cap, projection.Product("riding_1")) == "capacity", "Capacity ignored");
        var fusion = new HeroSkillInstance { displayName = "Fixture combination", fusionDepth = 1, assimilatedAbilityNames = new List<string> { "Hipismo Iniciante" }, level = 1 };
        h.abilities.Clear(); h.abilities.Add(fusion); projection.SetHero(h); Check(projection.State(cap, projection.Product("riding_1")) == "learned", "Assimilated component buyable");
        var legacy = Clone(Fixture()); legacy.combatShopPreferences = null; before = JsonUtility.ToJson(legacy);
        var restored = CombatShopPreferences.Read(legacy); Check(before == JsonUtility.ToJson(legacy) && restored.books.size == 1 && GameSaveData.LatestVersion == 46, "Legacy migration resets data/schema");
        restored.books.search = "riding"; restored.presents.search = "flowers"; restored.presents.compact = true; legacy.combatShopPreferences = restored;
        var loaded = Clone(legacy); Check(loaded.gold == legacy.gold && loaded.gems == legacy.gems && loaded.randomState == legacy.randomState && loaded.combatShopPreferences.books.search == "riding" && loaded.combatShopPreferences.presents.search == "flowers", "Preferences lose progress/context");
        var heroQuery = new HeroRosterQuery(); var heroPrefs = new HeroRosterPreferences(); regular.heroes[1].isAlive = false;
        heroQuery.Fill(regular.heroes, regular, heroPrefs); Check(heroQuery.Results.Count == 1 && heroQuery.Results[0].instanceId == "receiver", "Dead recipient visible");
        var selected = new CombatShopSession(); selected.SelectHero("receiver"); regular.heroes.Reverse(); Check(CombatShopProjection.Find(regular, selected.HeroId).displayName == "Ária", "List order redirects recipient");
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        {
            GameText.SetLocale(locale, false);
            foreach (var p in projection.Catalog) Check(!p.Name.StartsWith("shop97.") && !p.Description.StartsWith("shop97."), "Missing product translation");
            foreach (var key in new[] { "offerWarning", "confirmation", "buyTeach", "balance", "state.changed", "unverifiedEffect", "hiddenFunctionalChange" }) Check(!CombatShopView.T(key).StartsWith("shop97."), "Missing UI translation");
        }
        GameText.SetLocale("pt-BR", false);
        Directory.CreateDirectory(outputRoot); File.WriteAllText(outputRoot + "/domain-result.txt", "PASS " + checks + "\n11 books + 8 gifts over 20 seeds; exact official state; pure queries/cancel; stale/duplicate; acceptance/refusal; filters; legacy preferences; locales.\n");
    }
    public static void RunBatch()
    {
        try { if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated save required"); RunAssertions(); EditorApplication.Exit(0); }
        catch (Exception e) { Directory.CreateDirectory("Docs/0.97.0"); File.WriteAllText("Docs/0.97.0/domain-result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void RunRegressionBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated save required");
            RunAssertions();
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
            int legacy = (int)typeof(GachaDomainChecks).GetMethod("RunAll", flags).Invoke(null, null);
            var golden = typeof(V0454GoldenMasterChecks).GetMethod("Capture", flags).Invoke(null, null);
            typeof(V0454GoldenMasterChecks).GetMethod("Compare", flags).Invoke(null, new[] { golden });
            File.WriteAllText("Docs/0.97.0/regression-result.txt", "PASS legacy=" + legacy + "\nHistorical golden compare passed. This is a subset, not the full versioned suite.\n"); EditorApplication.Exit(0);
        }
        catch (Exception e) { File.WriteAllText("Docs/0.97.0/regression-result.txt", "FAIL\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
