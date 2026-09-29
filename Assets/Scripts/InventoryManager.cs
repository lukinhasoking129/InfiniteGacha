using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private List<HeroInstance> heroes = new List<HeroInstance>();

    public IReadOnlyList<HeroInstance> Heroes => heroes;
    public event Action RosterChanged;
    public void NotifyProgressChanged() => RosterChanged?.Invoke();

    void Awake()
    {
        heroes = GameSaveService.Current.heroes ?? new List<HeroInstance>();
        GameSaveService.Current.heroes = heroes;
    }

    void Start()
    {
        GachaSystem gacha = FindObjectOfType<GachaSystem>();
        if (gacha != null)
            BindDefinitions(gacha.pool);
    }

    public bool Add(HeroInstance hero)
    {
        if (hero == null || string.IsNullOrWhiteSpace(hero.instanceId) || Has(hero.instanceId))
            return false;
        string capacityMessage;
        if (!NexusEconomyRules.CanReceiveHeroes(GameSaveService.Current, 1, out capacityMessage)) return false;

        heroes.Add(hero);
        HeroProgressionRules.Register(GameSaveService.Current, hero);
        Save();
        RosterChanged?.Invoke();
        return true;
    }

    public int AddRange(IEnumerable<HeroInstance> newHeroes)
    {
        if (newHeroes == null) return 0;

        int added = 0;
        foreach (HeroInstance hero in newHeroes)
        {
            if (NexusEconomyRules.HeroSlotsAvailable(GameSaveService.Current) <= 0) break;
            if (hero == null || string.IsNullOrWhiteSpace(hero.instanceId) || Has(hero.instanceId))
                continue;

            heroes.Add(hero);
            HeroProgressionRules.Register(GameSaveService.Current, hero);
            added++;
        }

        if (added > 0)
        {
            Save();
            RosterChanged?.Invoke();
        }

        return added;
    }

    public bool Has(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;

        foreach (HeroInstance hero in heroes)
        {
            if (hero != null && (hero.instanceId == id || hero.sourceCharacterId == id))
                return true;
        }

        return false;
    }

    public HeroInstance FindByInstanceId(string instanceId)
    {
        foreach (HeroInstance hero in heroes)
        {
            if (hero != null && hero.instanceId == instanceId)
                return hero;
        }

        return null;
    }

    public void BindDefinitions(GachaPool pool)
    {
        if (pool == null || pool.entries == null) return;

        foreach (HeroInstance hero in heroes)
        {
            if (hero == null) continue;

            foreach (GachaPool.Entry entry in pool.entries)
            {
                if (entry.character != null && entry.character.characterId == hero.sourceCharacterId)
                {
                    hero.BindDefinition(entry.character);
                    break;
                }
            }
        }
    }

    public List<HeroInstance> GetLivingHeroes()
    {
        var living = new List<HeroInstance>();
        foreach (HeroInstance hero in heroes)
        {
            if (hero != null && hero.isAlive)
                living.Add(hero);
        }
        return living;
    }

    private void Save()
    {
        GameSaveService.Current.heroes = heroes;
        GameSaveService.Save();
    }
}
