using System.Collections.Generic;
using UnityEngine;

public enum SummonTier { Standard, Advanced, Premium }

public class GachaSystem : MonoBehaviour
{
    [Header("Dados")]
    public GachaPool pool;
    // Immutable historical benchmark cohorts opt out explicitly; production defaults on.
    [System.NonSerialized] public bool composeNewContent = true;
    [System.NonSerialized] public bool coherentNewContent = true;

    [Header("Pity")]
    public int pityThreshold = 0; // altar comum não distribui ★4/★5 nem possui garantia excepcional
    public int advancedPityThreshold = 300;
    private int pullsSinceLastLegendary = 0;
    private int advancedPullsSinceLegendary = 0;

    private DeterministicRandom random;
    private ProceduralHeroGenerator heroGenerator;

    public int PullsSinceLastLegendary => pullsSinceLastLegendary;
    public int AdvancedPullsSinceLastLegendary => advancedPullsSinceLegendary;

    void Awake()
    {
        if (pool != null) pool.Recalculate();

        GameSaveData save = GameSaveService.Current;
        pullsSinceLastLegendary = Mathf.Max(0, save.pullsSinceLastLegendary);
        advancedPullsSinceLegendary = Mathf.Max(0, save.advancedPullsSinceLegendary);
        random = new DeterministicRandom(save.randomState);
        heroGenerator = new ProceduralHeroGenerator(random);
    }

    public bool CanPull(int count)
    {
        if (count <= 0 || pool == null || pool.entries == null)
            return false;

        pool.Recalculate();
        return pool.totalWeight > 0f;
    }

    public List<HeroInstance> Pull(int count, bool advanced = false)
    {
        return Pull(count, advanced ? SummonTier.Advanced : SummonTier.Standard);
    }

    public List<HeroInstance> Pull(int count, SummonTier tier)
    {
        var results = new List<HeroInstance>();
        if (!CanPull(count))
        {
            Debug.LogWarning("GachaSystem: pool ausente ou sem entradas validas.");
            return results;
        }

        GameSaveData save = GameSaveService.Current;
        GameEventBus.Publish(new SummonStarted(tier, count));
        NexusBuildingState portal = NexusBaseRules.FindFirst(save, NexusBuildingType.Altar);
        int portalLevel = portal == null ? 0 : Mathf.Max(1, portal.level);
        int initialPity = advancedPullsSinceLegendary;

        for (int i = 0; i < count; i++)
        {
            bool advanced = tier != SummonTier.Standard;
            bool forceLegendary = advanced && advancedPityThreshold > 0 && advancedPullsSinceLegendary + 1 >= advancedPityThreshold;
            bool guaranteeTwoStars = tier == SummonTier.Standard && count >= 10 && i == count - 1 && !results.Exists(hero => hero != null && hero.starGrade >= 2);
            CharacterData chosen = guaranteeTwoStars ? RollAtLeastUncommon() : RollOnce(forceLegendary, tier, portalLevel);
            if (chosen == null)
                break;

            int sequence = save.totalPulls + results.Count + 1;
            HeroInstance hero = heroGenerator.Generate(chosen, sequence, tier);
            var occupiedNames = new List<HeroInstance>(save.heroes);
            occupiedNames.AddRange(results);
            heroGenerator.AvoidRepeatedName(hero, occupiedNames, sequence);
            SummonBannerRules.Apply(save, hero, sequence);
            WorldGenerationRules.AssignRace(save, hero);
            if (coherentNewContent) SummonCoherenceRules.Prepare(hero, tier, unchecked(random.State ^ sequence * 7919));
            if (composeNewContent)
            {
                ComposedIdentityRules.Install(hero,save);
                if (string.IsNullOrEmpty(hero.namedRoleId)) ComposedIdentityRules.AvoidRepeatedName(hero,occupiedNames,save.worldSeed);
            }
            EquipmentGachaRules.GrantStartingEquipment(save, hero, unchecked(random.State ^ sequence * 48611));
            HeroSkillRules.ApplySummonLevelRoll(hero, unchecked(random.State ^ sequence * 65537), tier);
            if (coherentNewContent) SummonCoherenceRules.Complete(hero);
            results.Add(hero);
            GameEventBus.Publish(new SummonRevealed(hero.instanceId, hero.starGrade));

            if (advanced)
            {
                if (chosen.rarity == Rarity.Legendary) advancedPullsSinceLegendary = 0;
                else advancedPullsSinceLegendary++;
            }
            else
            {
                if (chosen.rarity == Rarity.Legendary) pullsSinceLastLegendary = 0;
                else pullsSinceLastLegendary++;
            }
        }

        save.totalPulls += results.Count;
        HeroRelationshipRules.LinkSummonSequence(save, results, random);
        SummonJournalRules.Record(save, results, tier, initialPity);
        SaveState();
        return results;
    }

    private CharacterData RollOnce(bool forceLegendary, SummonTier tier, int portalLevel)
    {
        bool advanced = tier != SummonTier.Standard;
        if (pool == null || pool.entries.Count == 0) return null;

        if (forceLegendary)
        {
            var legendaryEntries = pool.entries.FindAll(entry =>
                entry.character != null &&
                entry.weight > 0f &&
                entry.character.rarity == Rarity.Legendary);

            if (legendaryEntries.Count > 0)
            {
                int index = random.Range(0, legendaryEntries.Count);
                return legendaryEntries[index].character;
            }
        }

        if (tier == SummonTier.Premium)
        {
            Rarity target = SummonRarityRules.PremiumRarity(random.Range(0, 10000), forceLegendary, portalLevel);
            var exact = pool.entries.FindAll(entry => entry.character != null && entry.weight > 0f && entry.character.rarity == target);
            if (exact.Count > 0) return exact[random.Range(0, exact.Count)].character;
        }
        else if (advanced)
        {
            // 2–5★: 87% / 12,55% / 0,4% / 0,05%. The rarity is selected first,
            // so ScriptableObject pool weights cannot accidentally distort it.
            int roll = random.Range(0, 10000);
            Rarity target = SummonRarityRules.AdvancedRarity(roll, forceLegendary, portalLevel);
            var exact = pool.entries.FindAll(entry => entry.character != null && entry.weight > 0f && entry.character.rarity == target);
            if (exact.Count > 0) return exact[random.Range(0, exact.Count)].character;
        }
        else
        {
            // O altar comum cria pessoas ★1–★3. Resultados ★4/★5 dependem da
            // invocação avançada ou de uma condição narrativa especial.
            Rarity target = SummonRarityRules.StandardRarity(random.Range(0, 10000), forceLegendary, portalLevel);
            var exact = pool.entries.FindAll(entry => entry.character != null && entry.weight > 0f && entry.character.rarity == target);
            if (exact.Count > 0) return exact[random.Range(0, exact.Count)].character;
        }

        float total = 0f;
        foreach (var entry in pool.entries)
            if (entry.character != null && entry.weight > 0f && ValidFallbackRarity(entry.character.rarity, advanced))
                total += entry.weight * AdvancedMultiplier(entry.character.rarity, advanced);
        if (total <= 0f) return null;
        float pick = random.Value01() * total;
        float acc = 0f;
        CharacterData lastValid = null;

        foreach (var entry in pool.entries)
        {
            if (entry.character == null || entry.weight <= 0f || !ValidFallbackRarity(entry.character.rarity, advanced))
                continue;

            lastValid = entry.character;
            acc += entry.weight * AdvancedMultiplier(entry.character.rarity, advanced);
            if (pick < acc)
                return entry.character;
        }

        return lastValid;
    }

    CharacterData RollAtLeastUncommon()
    {
        var uncommon = pool.entries.FindAll(entry => entry.character != null && entry.weight > 0f &&
            entry.character.rarity == Rarity.Uncommon);
        if (uncommon.Count > 0) return uncommon[random.Range(0, uncommon.Count)].character;
        var rare = pool.entries.FindAll(entry => entry.character != null && entry.weight > 0f &&
            entry.character.rarity == Rarity.Rare);
        return rare.Count > 0 ? rare[random.Range(0, rare.Count)].character : RollOnce(false, SummonTier.Standard, 1);
    }

    static bool ValidFallbackRarity(Rarity rarity, bool advanced)
    {
        return advanced
            ? (int)rarity >= (int)Rarity.Uncommon
            : (int)rarity <= (int)Rarity.Rare;
    }

    static float AdvancedMultiplier(Rarity rarity, bool advanced)
    {
        if (!advanced) return 1f;
        return rarity == Rarity.Legendary ? 12f : rarity == Rarity.Epic ? 4f : 1f;
    }

    void SaveState()
    {
        GameSaveData save = GameSaveService.Current;
        save.pullsSinceLastLegendary = pullsSinceLastLegendary;
        save.advancedPullsSinceLegendary = advancedPullsSinceLegendary;
        save.randomState = random.State;
        GameSaveService.Save();
    }
}
