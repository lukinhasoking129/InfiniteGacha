using System;
using UnityEngine;

public static class SummonSimulation
{
    public static void Run(string folder, EconomyTestBudgets budget, SimulationAssertions test)
    {
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/summons.csv", "altar", "samples", "natural_samples", "stars", "observed", "natural_observed", "expected_natural", "sigma", "pity_forced", "longest_pity", "magic_heroes", "cost_gold", "cost_gems"))
        {
            for (int tier = 0; tier < 3; tier++)
            {
                var save = SimulationContext.Fresh(560100 + tier * 997); context.Use(save);
                int[] observed = new int[5], natural = new int[5];
                int samples = 0, forced = 0, longest = 0, magic = 0;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                for (int i = 0; i < budget.summonsPerAltar; i++)
                {
                    bool pity = tier > 0 && save.advancedPullsSinceLegendary >= 299;
                    var heroes = context.Gacha.Pull(1, (SummonTier)tier);
                    test.Require(heroes.Count == 1, "Missing summon at " + tier + "/" + i);
                    var hero = heroes[0]; observed[hero.starGrade - 1]++;
                    if (pity) { forced++; test.Require(hero.starGrade == 5 && save.advancedPullsSinceLegendary == 0, "Pity guarantee/reset failed"); }
                    else { natural[hero.starGrade - 1]++; samples++; }
                    longest = Math.Max(longest, save.advancedPullsSinceLegendary);
                    if (hero.role == HeroRole.Arcanist) magic++;
                    test.Require(tier == 0 ? hero.starGrade <= 3 && hero.role != HeroRole.Arcanist : hero.starGrade >= 2, "Forbidden rarity or common magic");
                    test.Require(save.advancedPullsSinceLegendary < 300, "Shared guarantee exceeded");
                    // Survey measures generation, not housing. Journals/starting loot are pruned only in this fixture.
                    if (i % 100 == 99) { save.collectionJournal.Clear(); save.equipmentInventory.Clear(); }
                }
                int[] bins = SummonTransparencyRules.RarityCounts((SummonTier)tier, 1);
                for (int stars = 0; stars < 5; stars++)
                {
                    double p = bins[stars] / 10000d, expected = samples * p, sigma = Math.Sqrt(samples * p * (1 - p));
                    test.Require(Math.Abs(natural[stars] - expected) <= Math.Max(3, budget.summonSigmaLimit * sigma), "Rarity distribution outside statistical gate: " + tier + "/" + stars);
                    csv.Row((SummonTier)tier, budget.summonsPerAltar, samples, stars + 1, observed[stars], natural[stars], expected, sigma, forced, longest, magic,
                        tier == 0 ? (long)GachaUI.StandardCost * budget.summonsPerAltar : 0,
                        tier == 0 ? 0 : (long)(tier == 1 ? GachaUI.AdvancedCost : GachaUI.PremiumCost) * budget.summonsPerAltar);
                }
                Debug.Log("Summon survey " + (SummonTier)tier + ": " + budget.summonsPerAltar + " in " + watch.Elapsed.TotalSeconds.ToString("F2") + "s");
            }
            for (int tier = 0; tier < 3; tier++) for (int level = 1; level <= 10; level++)
            {
                int total = 0; foreach (int count in SummonTransparencyRules.RarityCounts((SummonTier)tier, level)) total += count;
                test.Require(total == 10000, "Exhaustive table is not 100% at portal " + level);
            }
            for (int seed = 560200; seed < 560300; seed++)
            {
                var save = SimulationContext.Fresh(seed); context.Use(save);
                test.Require(context.Gacha.Pull(10).Exists(h => h.starGrade >= 2), "Common x10 guarantee failed");
                save.advancedPullsSinceLegendary = 299; context.Use(save);
                test.Require(context.Gacha.Pull(1, SummonTier.Advanced)[0].starGrade == 5, "Shared advanced guarantee failed");
                save.advancedPullsSinceLegendary = 299; context.Use(save);
                test.Require(context.Gacha.Pull(1, SummonTier.Premium)[0].starGrade == 5, "Shared premium guarantee failed");
            }
            int sharedGuarantees = 0;
            using (var transitions = new SimulationCsv(folder + "/pity-transitions.csv", "seed", "altar", "counter_before", "counter_after", "stars", "service_reloaded"))
            for (int seed = 560400; seed < 560500; seed++)
            {
                var save = SimulationContext.Fresh(seed); save.advancedPullsSinceLegendary = 297; context.Use(save);
                var common = context.Gacha.Pull(1)[0];
                test.Require(save.advancedPullsSinceLegendary == 297, "Common altar changed shared gem guarantee");
                transitions.Row(seed, SummonTier.Standard, 297, save.advancedPullsSinceLegendary, common.starGrade, false);
                for (int step = 0; step < 3; step++)
                {
                    SummonTier tier = ((seed + step) & 1) == 0 ? SummonTier.Advanced : SummonTier.Premium;
                    int before = save.advancedPullsSinceLegendary;
                    if (step == 2)
                    {
                        // Recreate the real service from the persisted in-memory counter, not a new account.
                        context.Use(save);
                        test.Require(context.Gacha.AdvancedPullsSinceLastLegendary == before, "Guarantee lost while reloading altar service");
                    }
                    var hero = context.Gacha.Pull(1, tier)[0];
                    test.Require(save.advancedPullsSinceLegendary == (hero.starGrade == 5 ? 0 : before + 1), "Altar switch lost shared counter");
                    if (before == 299)
                    {
                        test.Require(hero.starGrade == 5 && save.advancedPullsSinceLegendary == 0, "Cross-altar guarantee failed");
                        sharedGuarantees++;
                    }
                    transitions.Row(seed, tier, before, save.advancedPullsSinceLegendary, hero.starGrade, step == 2);
                }
            }
            test.Require(sharedGuarantees >= 80, "Insufficient cross-altar guarantee coverage");
        }
    }
}
