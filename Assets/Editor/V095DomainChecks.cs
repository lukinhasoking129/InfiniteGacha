using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V095DomainChecks
{
    static int checks;
    static void Check(bool test, string reason) { checks++; if (!test) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture(int seed = 41)
    {
        var save = new GameSaveData { worldSeed = seed, randomState = 912, equipmentRandomState = 317, tutorialCompleted = true, activeMission = null };
        save.nexusBuildings.Add(new NexusBuildingState { instanceId = "chamber", type = NexusBuildingType.Temple, level = 1 });
        save.heroes.Add(new HeroInstance { instanceId = "receiver", displayName = "Ária", visualSeed = seed, starGrade = 2, level = 1, strength = 20, intelligence = 12, resistance = 19, agility = 21, potential = 60, potentialRevealed = true, role = HeroRole.Vanguard, weapon = HeroWeapon.Sword, isAlive = true });
        save.heroes.Add(new HeroInstance { instanceId = "material", displayName = "Téo", visualSeed = seed * 3, starGrade = 2, level = 1, strength = 22, intelligence = 10, resistance = 23, agility = 19, potential = 50, role = HeroRole.Guardian, weapon = HeroWeapon.Shield, isAlive = true });
        foreach (var h in save.heroes) HeroIdentityRules.UpgradeHero(h);
        // Identity migration hides potential on untrained legacy records. This
        // isolated preview fixture deliberately covers the revealed-potential UI.
        save.heroes[0].potentialRevealed = true;
        HeroSkillRules.AddAbility(save.heroes[1], "Compostura básica", "Mentalidade", "Fixture isolada");
        return save;
    }
    public static void RunAssertions(string reportRoot = "Docs/0.95.0")
    {
        checks = 0;
        var save = Fixture(); var receiver = save.heroes[0]; var material = save.heroes[1];
        string untouched = JsonUtility.ToJson(save);
        var emptyReceiptSession = new SynthesisSession(); emptyReceiptSession.Select("receiver", false); emptyReceiptSession.Select("material", true);
        save.pendingSynthesisReceipt = new SynthesisReceipt();
        Check(emptyReceiptSession.Review(save), "Empty inline JSON receipt blocks a new review");
        save.pendingSynthesisReceipt = new SynthesisReceipt { receiverId = "receiver" };
        Check(!emptyReceiptSession.Review(save) && emptyReceiptSession.Blocked(save) == "pending", "Identified unacknowledged result bypassed");
        save.pendingSynthesisReceipt = null;
        for (int i = 0; i < 100; i++)
        {
            var p = SynthesisProjection.Create(save, receiver, material);
            Check(p != null && p.experience == HeroIdentityRules.AdjustExperience(SynthesisProjection.Copy(receiver), NexusRules.SynthesisExperience(save, material)), "EXP projection differs from official credit");
        }
        Check(untouched == JsonUtility.ToJson(save), "Preview mutates save/identity/RNG");
        Check(SynthesisProjection.Blocked(save, material, true, receiver.instanceId) == null, "Free material blocked");
        material.isFavorite = true; Check(SynthesisProjection.Blocked(save, material, true, receiver.instanceId) == "favorite", "Favorite bypass"); material.isFavorite = false;
        save.partyHeroIds.Add(material.instanceId); Check(SynthesisProjection.Blocked(save, material, true, receiver.instanceId) == "team", "Team bypass"); save.partyHeroIds.Clear();
        Check(SynthesisProjection.Blocked(save, receiver, true, receiver.instanceId) == "same", "Self material");
        save.nexusBuildings.Clear(); Check(SynthesisProjection.Blocked(save, material, true, receiver.instanceId) == "building", "Chamber bypass");
        for (int seed = 1; seed <= 60; seed++)
        {
            var expected = Fixture(seed); var actual = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(expected));
            // Mirror the official optional-mission presence flag after inline JSON.
            if (!actual.missionInProgress) actual.activeMission = null;
            Check(NexusRules.Synthesize(expected, "receiver", "material", out _), "Official fixture fails");
            var session = new SynthesisSession(); session.Select("receiver", false); session.Select("material", true);
            Check(session.Review(actual), "Review fails: " + session.Blocked(actual) + " seed=" + seed);
            Check(session.Commit(actual, out var receipt, out _) && receipt != null, "Confirmed operation fails");
            string snapshot = JsonUtility.ToJson(actual);
            Check(!session.Commit(actual, out _, out _) && snapshot == JsonUtility.ToJson(actual), "Duplicate confirmation");
            Check(session.DonorId == null && actual.heroes.Count == 1, "Consumed material remains selected");
            actual.pendingSynthesisReceipt = null;
            Check(JsonUtility.ToJson(expected) == JsonUtility.ToJson(actual), "Gameplay differs from official synthesis: seed " + seed);
            Check(receipt.changes.Exists(c => c.key == "stress") && receipt.donorName == "Téo", "Receipt hides consequence");
            foreach (var s in receipt.skills) Check(actual.heroes[0].abilities.Exists(a => a.displayName == s.name), "Receipt shows consumed intermediate skill");
        }
        save = Fixture(); var guarded = new SynthesisSession(); guarded.Select("receiver", false); guarded.Select("material", true);
        Check(guarded.Review(save), "Stale fixture cannot review"); save.heroes[1].isFavorite = true; untouched = JsonUtility.ToJson(save);
        Check(!guarded.Commit(save, out _, out _) && untouched == JsonUtility.ToJson(save), "Changed favorite lost");
        save.heroes[1].isFavorite = false; Check(guarded.Review(save), "New review fails"); guarded.Cancel(); untouched = JsonUtility.ToJson(save);
        Check(!guarded.Commit(save, out _, out _) && untouched == JsonUtility.ToJson(save), "Cancel executes");
        var preferences = new SynthesisPresentationPreferences { quick = true, detailed = false }; preferences.selector.compact = true; preferences.selector.filter.search = "aria";
        var legacy = JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":46,\"gold\":8123,\"gems\":412,\"randomState\":912}");
        legacy.synthesisPresentation = preferences;
        var roundTrip = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(legacy));
        Check(roundTrip.gold == 8123 && roundTrip.gems == 412 && roundTrip.randomState == 912 && GameSaveData.LatestVersion == 46, "Presentation migration changes progress");
        Check(roundTrip.synthesisPresentation.quick && roundTrip.synthesisPresentation.selector.filter.search == "aria", "Preferences lost");
        var retained = Fixture(); var transaction = new SynthesisSession(); transaction.Select("receiver", false); transaction.Select("material", true);
        Check(transaction.Review(retained) && transaction.Commit(retained, out _, out _), "Receipt fixture failed");
        var resumed = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(retained));
        Check(resumed.pendingSynthesisReceipt != null && resumed.pendingSynthesisReceipt.donorAppearance.displayName == "Téo" &&
            SynthesisProjection.Find(resumed, "material") == null, "Retained portrait restored a consumed hero or lost receipt");
        // Previous v0.94.1/envelope-46 wire shape: omit the two additive fields.
        var old = GameSaveService.Current; old.testMode = false; old.gold = 8123; old.gems = 412; old.randomState = 912;
        old.advancedPullsSinceLegendary = 299; old.synthesisPresentation = null; old.pendingSynthesisReceipt = null;
        string canonicalOld = JsonUtility.ToJson(old);
        string legacyJson = System.Text.RegularExpressions.Regex.Replace(JsonUtility.ToJson(old, true),
            @"\s*""(?:synthesisPresentation|pendingSynthesisReceipt)""\s*:\s*null\s*,", "");
        File.WriteAllText(GameSaveService.SavePath, legacyJson); GameSaveService.Reload();
        Check(canonicalOld == JsonUtility.ToJson(GameSaveService.Current), "Previous wire-format migration changes campaign state");
        GameSaveService.Current.synthesisPresentation = preferences; GameSaveService.Save(); GameSaveService.Reload();
        Check(GameSaveService.Current.synthesisPresentation.quick && GameSaveService.Current.gold == 8123 &&
            GameSaveService.Current.gems == 412 && GameSaveService.Current.advancedPullsSinceLegendary == 299, "Disk preference persistence resets balances/pity");
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        { GameText.SetLocale(locale, false); foreach (string key in new[] { "title", "receiver", "donor", "confirm", "loss", "chance", "changed", "noSkills" }) Check(!SynthesisView.T(key).StartsWith("synthesis95."), "Missing localized key " + key); }
        GameText.SetLocale("pt-BR", false);
        Directory.CreateDirectory(reportRoot); File.WriteAllText(Path.Combine(reportRoot, "domain-result.txt"), "PASS " + checks + "\nPure preview; official-state equality over 60 seeds; guard/duplicate/cancel; receipt; additive preferences/locales.\n");
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            using (GameSaveService.OpenIsolatedValidationStore()) { RunAssertions(); }
            Debug.Log("V095_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
