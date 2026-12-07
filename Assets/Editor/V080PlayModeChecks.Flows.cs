using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public static partial class V080PlayModeChecks
{
    static IEnumerator Preparation(GachaUI ui)
    {
        var save = GameSaveService.Current; ui.NavigationUI.Show(NexusPage.Preparation); yield return null; yield return null;
        Capture(ui, "Preparacao-antes");
        var hero = ui.Party.MemberAt(0); var other = ui.Party.MemberAt(1);
        int rng = save.randomState; var seen = new System.Collections.Generic.HashSet<HeroSquadDuty>();
        HeroSquadDuty initial = hero.squadDuty;
        for (int i = 0; i < 7; i++)
        {
            seen.Add(hero.squadDuty); Click("PreparationDuty", i % 2 == 0 ? 0 : -1); yield return null;
            Click("TeamChoice" + (((int)initial + i + 1) % 7)); yield return null;
            Check(hero.squadDuty == (HeroSquadDuty)(((int)initial + i + 1) % 7), "Duty button failed");
            Check(Named("PreparationHero_" + hero.instanceId).GetComponentsInChildren<Text>().Single(t => t.name == "Duty").text.Contains(GameText.Get("roster68.duty." + hero.squadDuty)), "Duty label stale");
        }
        Check(seen.Count == 7 && hero.squadDuty == initial && save.randomState == rng, "Seven duties/RNG regression");
        Click("PreparationDuty"); yield return null; Click("TeamChoice" + (((int)initial + 1) % 7)); yield return null; Capture(ui, "Preparacao-funcao-manual");
        Click("PreparationHero_" + other.instanceId, -1); yield return null; Capture(ui, "Preparacao-escolher-lider");
        Click("PreparationMakeLeader", 0); yield return null;
        Check(ui.Party.MemberAt(0).instanceId == other.instanceId && save.partyHeroIds[0] == other.instanceId, "Leader change did not persist");
        Check(!Named("PreparationMakeLeader").interactable && GameObject.Find("PreparedName").GetComponent<Text>().text.Contains(other.displayName), "Leader button/selection state incorrect");
        Capture(ui, "Preparacao-lider-definido");
        string before = Digest(save), expected = HeroRelationshipRules.LeaderSuggestion(save, 0);
        Click("PreparationLeaderSuggestion", -1); yield return null;
        Check(GameObject.Find("PreparationSuggestionModal") != null && GameObject.Find("SuggestionText").GetComponent<Text>().text == GameText.LocalizeLiteral(expected), "Suggestion hidden/wrong team");
        Check(before == Digest(save), "Suggestion changed state"); Capture(ui, "Preparacao-sugestao-lider");
        Click("ClosePreparationSuggestion"); yield return null;
        Click("PreparationTeam2"); yield return null;
        Check(save.activePartyIndex == 1 && ui.Party.MemberAt(0).instanceId != other.instanceId, "Team switch stale");
        var second = ui.Party.MemberAt(0); var duty = second.squadDuty; Click("PreparationDuty"); yield return null;
        Click("TeamChoice" + (((int)duty + 1) % 7)); yield return null;
        Check(second.squadDuty != duty && hero.squadDuty == (HeroSquadDuty)(((int)initial + 1) % 7), "Duty altered wrong team");
        Click("PreparationTeam3"); yield return null;
        Check(!Named("PreparationDuty").interactable && !Named("PreparationMakeLeader").interactable && !Named("PreparationLeaderSuggestion").interactable, "Empty team controls allowed");
        Click("PreparationTeam1"); yield return null;
        save.activeMission = new MissionRun(); ui.NavigationUI.Show(NexusPage.Preparation); yield return null;
        Check(!Named("PreparationDuty").interactable && !Named("PreparationMakeLeader").interactable, "Active mission permits changes");
        save.activeMission = null; ui.NavigationUI.Show(NexusPage.Preparation); yield return null;
        GameText.SetLocale("en", false); Capture(ui, "Preparation-EN");
        GameText.SetLocale(GameText.PseudoLocale, false); Capture(ui, "Preparacao-pseudo"); GameText.SetLocale("pt-BR", false);
    }
    static IEnumerator Repeats(GachaUI ui, EquipmentSummonUI equipment)
    {
        var save = GameSaveService.Current; ui.NavigationUI.Show(NexusPage.Altar); ui.SetAltarMode(false); yield return null;
        foreach (int count in new[] { 1, 10 })
        {
            if (count == 1) ui.OnPullOnce(); else ui.OnPullTen();
            Check(ui.Ceremony.Busy, "Gold initial summon failed"); ui.Ceremony.SkipAll(); yield return null;
            for (int i = 0; i < 3; i++)
            {
                int gold = save.gold, pulls = save.totalPulls;
                if (i == 2) ui.RequestRepeatHeroSummon(); else Click("SummonAgain", i == 0 ? 0 : -1);
                yield return null;
                Check(GameObject.Find("ConfirmSummon") == null && save.totalPulls == pulls + count && save.gold == gold - ui.costPerPull * count, "Gold hero repeat modal/cost/count");
                Check(ui.LastHeroSummonTier == SummonTier.Standard && ui.LastHeroSummonCount == count && ui.Ceremony.Busy, "Gold repeat changed altar");
                if (i == 0 && count == 1) Capture(ui, "Herois-ouro-repeticao-direta");
                Click("SkipAll"); yield return null;
                if (i == 0 && count == 1) Capture(ui, "Herois-ouro-resultado-sem-confirmacao");
            }
            int balance = save.gold; save.gold = 0; string before = Digest(save); ui.RequestRepeatHeroSummon();
            Check(before == Digest(save) && ui.Ceremony.Busy && GameObject.Find("ConfirmSummon") == null, "Insufficient gold mutated hero result");
            Check(GameObject.Find("CeremonySubtitle").GetComponent<Text>().text == GameText.Get("summon.repeat.insufficient"), "Hero repeat failure hidden behind ceremony");
            save.gold = balance; ui.currency.RefreshFromSave(); ui.Ceremony.Close(); yield return null;
        }
        foreach (var tier in new[] { SummonTier.Advanced, SummonTier.Premium })
        {
            if (tier == SummonTier.Advanced) ui.OnPullAdvanced(); else ui.OnPullPremium();
            ui.Ceremony.SkipAll(); yield return null;
            int cost = tier == SummonTier.Advanced ? GachaUI.AdvancedCost : GachaUI.PremiumCost;
            for (int i = 0; i < 3; i++)
            {
                string before = Digest(save); int gems = save.gems, pulls = save.totalPulls;
                if (i == 2) ui.RequestRepeatHeroSummon(); else Click("SummonAgain", i % 2 == 0 ? 0 : -1);
                yield return null;
                Check(GameObject.Find("ConfirmSummon") != null && before == Digest(save), "Gem repeat bypassed confirmation");
                string expense = GameObject.Find("Expense").GetComponent<Text>().text;
                Check(expense.Contains(cost.ToString()) && expense.Contains(GameText.Get("summon.repeat.gems")), "Exact gem cost missing");
                if (i == 0)
                {
                    Capture(ui, "Herois-gemas-confirmacao-" + tier); Click("CancelSummon"); yield return null;
                    Check(before == Digest(save), "Cancel spent gems"); Click("SummonAgain"); yield return null;
                }
                var confirm = Named("ConfirmSummon"); Click(confirm); confirm.onClick.Invoke(); yield return null;
                Check(save.gems == gems - cost && save.totalPulls == pulls + 1 && ui.LastHeroSummonTier == tier, "Gem repeat double charged/wrong tier");
                ui.Ceremony.SkipAll(); yield return null;
            }
            Click("SummonAgain"); yield return null; int reserve = save.gems; save.gems = 0; int countBefore = save.totalPulls;
            Click("ConfirmSummon"); yield return null;
            Check(save.gems == 0 && save.totalPulls == countBefore && GameObject.Find("Expense").GetComponent<Text>().text.Contains(cost.ToString()), "Gem TOCTOU protection/price failed");
            Click("CancelSummon"); yield return null; save.gems = reserve; ui.currency.RefreshFromSave(); ui.Ceremony.Close(); yield return null;
        }
        ui.SetAltarMode(true); yield return null;
        foreach (int count in new[] { 1, 10 })
        {
            Click(ui.SummonHub!=null?(count==1?"SummonPullOne":"SummonPullTen"):(count == 1 ? "PullEquipmentOnce" : "PullEquipmentTen")); yield return null;
            Check(GameObject.Find("PersistentGuide") == null && GameObject.Find("InGameSettings") == null, "Companion covers item ceremony");
            Click("SkipAll"); yield return null;
            for (int i = 0; i < 3; i++)
            {
                int gold = save.gold, pulls = save.totalEquipmentPulls;
                if (i == 2) equipment.RequestRepeat(); else Click("SummonAgain", i % 2 == 0 ? 0 : -1);
                yield return null;
                Check(GameObject.Find("ConfirmSummon") == null && save.gold == gold - count * EquipmentGachaRules.CostPerPull && save.totalEquipmentPulls == pulls + count, "Gold item repeat modal/cost/count");
                Check(equipment.LastPullCount == count && equipment.Ceremony.Busy, "Item repeat changed amount/missing scene");
                if (i == 0 && count == 1) Capture(ui, "Itens-ouro-repeticao-direta");
                Click("SkipAll"); yield return null;
                if (i == 0 && count == 1) Capture(ui, "Itens-ouro-resultado-sem-confirmacao");
            }
            int balance = save.gold; save.gold = 0; string before = Digest(save); equipment.RequestRepeat();
            Check(before == Digest(save) && equipment.Ceremony.Busy && GameObject.Find("ConfirmSummon") == null, "Insufficient item gold spent/opened modal");
            Check(GameObject.Find("CeremonySubtitle").GetComponent<Text>().text == GameText.Get("summon.repeat.insufficient"), "Item repeat failure hidden behind ceremony");
            save.gold = balance; ui.currency.RefreshFromSave(); equipment.Ceremony.Close(); yield return null;
        }
    }
}
