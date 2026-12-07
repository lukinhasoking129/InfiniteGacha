using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V101DomainChecks
{
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture()
    {
        var s = V069DomainChecks.Fixture(); var h = s.heroes[0];
        h.displayName = "Ari Valença"; h.growthRevealed = h.potentialRevealed = false;
        h.traits.Add(new HeroTraitInstance { displayName = "SECRET_TRAIT", isRevealed = false });
        h.aptitudes.Add(new HeroAptitudeInstance { displayName = "SECRET_APTITUDE", isRevealed = false });
        var book = CombatShopRules.All.First(b => b.id == "swimming_1");
        h.abilities.Add(new HeroSkillInstance { skillId = "inspection", displayName = book.skillName, level = 2, category = book.category, description = book.description,
            assimilatedAbilityNames = new System.Collections.Generic.List<string> { "Passo assimilado" } });
        h.stress = 23; h.trauma = 8; h.fatigue = 19; h.deploymentRefusalActive = true; h.deploymentDemandType = "Training"; h.deploymentDemandTarget = h.trainingSessions + 3;
        s.activeMission = null; return s;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation isolation required");
            checks = 0; var s = Fixture(); string before = JsonUtility.ToJson(s); int rng = s.randomState;
            foreach (var h in s.heroes) for (int i = 0; i < 10; i++)
            {
                var p = new HeroDetailsProjection(s, h, i % 2 == 0);
                Check(!ReferenceEquals(p.Hero, h), "Hero not detached");
                Check(p.ReadOnly == (i % 2 == 0 || !h.isAlive), "Context permissions");
                Check(p.Team == HeroRosterProjection.TeamIndex(s, h.instanceId), "Team mismatch");
                Check(p.Attributes[0] == HeroIdentityRules.TotalStrength(JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(h))), "Total strength duplicated");
                p.Skills("", ""); p.Demand(s); string growth = p.Growth, potential = p.Potential;
            }
            Check(before == JsonUtility.ToJson(s) && rng == s.randomState, "Projection mutated campaign/RNG");
            var first = new HeroDetailsProjection(s, s.heroes[0], false);
            Check(first.Growth == HeroDetailsView.T("hidden") && first.Potential == HeroDetailsView.T("hidden"), "Hidden progression revealed");
            Check(first.Leader, "First persisted member not marked leader");
            Check(!first.TeamLabel.Contains("Equipe 1 — Equipe 1"), "Duplicate default team name");
            Check(first.Skills("NATACAO", "").Count == 1 && first.Skills("natação", "Mobilidade").Count == 1, "Accent/case/category search");
            Check(first.Skills("Passo assimilado", "").Count == 0, "Assimilated component offered as independent ability");
            Check(first.Demand(s).Contains((s.heroes[0].trainingSessions + 3).ToString()), "Demand target absent");
            var copy = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(s.heroes[0]));
            Check(new HeroDetailsProjection(s, copy, false).ReadOnly, "Disconnected copy acquired edit permissions");
            copy.isAlive = false; Check(new HeroDetailsProjection(s, copy, false).ReadOnly, "Memorial editable");
            var legacy = new HeroInstance { instanceId = "legacy", attack = 23, focus = 18, defense = 14, strength = 0, intelligence = 0, resistance = 0 };
            string old = JsonUtility.ToJson(legacy); var fallback = new HeroDetailsProjection(s, legacy, true);
            Check(fallback.Attributes[0] > 0 && old == JsonUtility.ToJson(legacy), "Legacy numerical fallback modifies source");
            Check(string.IsNullOrEmpty(fallback.Hero.background) && !fallback.Hero.potentialRevealed, "Consultation invents biography/reveal");
            Check(GameSaveData.LatestVersion == 46, "Unneeded save format bump");
            foreach (var e in GameText.ReadDocument("pt-BR").entries.Where(e => e.key.StartsWith("details101.")))
            { Check(GameText.HasKey(e.key, "en"), "EN missing " + e.key); Check(!string.IsNullOrEmpty(e.text), "Empty label " + e.key); }
            var preferences = HeroDetailsPreferences.Read(); preferences.compactSkills = false; preferences.portraitSize = 2; preferences.Save();
            Check(!HeroDetailsPreferences.Read().compactSkills && HeroDetailsPreferences.Read().portraitSize == 2, "Preferences not persisted");
            HeroDetailsPreferences.Restore(); Check(HeroDetailsPreferences.Read().compactSkills, "Defaults not restored");
            Check(before == JsonUtility.ToJson(s), "Preferences changed campaign");
            ReloadPreviousEnvelope();
            Directory.CreateDirectory("Docs/0.101.0"); File.WriteAllText("Docs/0.101.0/domain-result.txt", "PASS " + checks + "\nPure projection, hidden data, equipment totals, stable membership, disconnected contexts, search, preferences and schema.");
            Debug.Log("V101_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void ReloadPreviousEnvelope()
    {
        // Prior release uses the same envelope46. Exercise the official disk
        // reload path in a disposable store; never open the personal save.
        var previous = V069DomainChecks.Fixture(); string before = JsonUtility.ToJson(previous);
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var loaded = GameSaveService.Current;
            Check(loaded.saveVersion == 46, "Previous envelope changed version");
            Check(loaded.gold == previous.gold && loaded.gems == previous.gems && loaded.randomState == previous.randomState, "Reload lost balances/RNG");
            Check(loaded.heroes.Select(h => h.instanceId).SequenceEqual(previous.heroes.Select(h => h.instanceId)), "Reload lost hero IDs");
            Check(loaded.equipmentInventory.Select(e => e.instanceId).SequenceEqual(previous.equipmentInventory.Select(e => e.instanceId)), "Reload lost equipment IDs");
            Check(loaded.partyPresets.SelectMany(p => p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p => p.heroIds)), "Reload lost teams");
            Check(loaded.selectedTowerFloor == previous.selectedTowerFloor, "Reload lost selected tower floor");
            string reloaded = JsonUtility.ToJson(loaded);
            foreach (var hero in loaded.heroes) new HeroDetailsProjection(loaded, hero, true).Skills("", "");
            Check(reloaded == JsonUtility.ToJson(loaded), "Sheet changes reloaded prior save");
        }
        Check(before == JsonUtility.ToJson(previous), "Reload modified source fixture");
    }
}
