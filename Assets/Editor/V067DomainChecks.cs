using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V067DomainChecks
{
    static int checks;
    static void Check(bool pass, string message) { checks++; if (!pass) throw new InvalidOperationException(message); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            using (GameSaveService.OpenFreshAccountValidationStore(810))
            {
                Check(!GameSaveService.HasSaveOnDisk, "Fresh slot not empty");
                GameSaveService.StartNewGame(); var save = GameSaveService.Current;
                Check(GameSaveService.HasSaveOnDisk && FtueRules.Active(save) && save.ftue.step == FtueStep.Opening, "Production new game bypassed FTUE");
                Check(save.worldIdentity != null && save.mortalityRulesVersion == MortalityRules.CurrentVersion, "Test is not using production initialization");
                Check(TutorialRules.Stage(save) == TutorialStage.Completed && TutorialNavigationRules.Pending(save), "Legacy flag bypasses modern gate");
                foreach (FtueStep step in Enum.GetValues(typeof(FtueStep)))
                {
                    save.ftue.step = step; string before = JsonUtility.ToJson(save);
                    Check(TutorialNavigationRules.Allows(save, NexusPage.Nexus), "Base inaccessible");
                    foreach (NexusPage page in Enum.GetValues(typeof(NexusPage))) TutorialNavigationRules.Allows(save, page);
                    foreach (string action in new[] { "Build", "Synthesis", "Training", "HeroSummon", "ItemSummon", "Facilities" }) TutorialNavigationRules.AllowsAction(save, action);
                    Check(JsonUtility.ToJson(save) == before, "Gate reading mutated save/RNG");
                    Check(TutorialNavigationRules.Allows(save, NexusPage.Mission) == (step >= FtueStep.FirstFloor), "Tower opened before party lesson");
                    Check(TutorialNavigationRules.Allows(save, NexusPage.Heroes) == (step >= FtueStep.Party), "Roster gate wrong");
                }
                save.ftue.step = FtueStep.Summon; int rng = save.randomState, gems = save.gems, gold = save.gold;
                Check(!TutorialNavigationRules.AllowsAction(save, "HeroSummon"), "Paid summons can consume starter budget before introduction");
                TutorialNavigationRules.SkipExplicitly(save);
                Check(!TutorialNavigationRules.Pending(save) && save.ftue.skipped && save.ftue.step == FtueStep.Summon, "Skip lost resume point");
                Check(rng == save.randomState && gems == save.gems && gold == save.gold && save.heroes.Count == 1, "Skip grants rewards/rerolls");
                foreach (NexusPage page in Enum.GetValues(typeof(NexusPage))) Check(TutorialNavigationRules.Allows(save, page), "Skip leaves page locked");
                GameSaveService.Save(); string original = JsonUtility.ToJson(save);
                GameSaveService.Reload(); Check(JsonUtility.ToJson(GameSaveService.Current) == original, "Reload lost skip/progress/assets");
                GameSaveService.Current.ftue.skipped = false;
                Check(TutorialNavigationRules.Pending(GameSaveService.Current), "Resume does not restore gates");
            }
            var legacy = new GameSaveData { tutorialCompleted = false, tutorialStage = (int)TutorialStage.AdvancedSummon };
            Check(TutorialNavigationRules.Pending(legacy) && TutorialNavigationRules.Allows(legacy, NexusPage.Altar) && !TutorialNavigationRules.Allows(legacy, NexusPage.Mission), "Legacy prologue path broken");
            TutorialNavigationRules.SkipExplicitly(legacy); Check(!TutorialNavigationRules.Pending(legacy), "Legacy skip unavailable");
            var veteran = V054DomainChecks.NewFixture(810); veteran.ftue.skipped = true;
            string old = JsonUtility.ToJson(veteran); veteran.Upgrade();
            foreach (NexusPage page in Enum.GetValues(typeof(NexusPage))) Check(TutorialNavigationRules.Allows(veteran, page), "Existing explicitly skipped account locked");
            Check(veteran.saveVersion == GameSaveData.LatestVersion, "Save schema unnecessarily changed");
            foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e => e.key.StartsWith("tutorial67.")))
            { Check(GameText.HasKey(entry.key, "en"), "Missing EN " + entry.key); Check(!entry.text.Contains("<"), "Unsafe gate text"); }
            Check(old.Contains("\"ftue\""), "Previous-format migration fixture lacks existing guide");
            Directory.CreateDirectory("Docs/0.67.0"); File.WriteAllText("Docs/0.67.0/domain-result.txt", "PASS " + checks);
            Debug.Log("V067_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
