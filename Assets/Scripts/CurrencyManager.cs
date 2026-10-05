using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int gems;
    public int gold = 1000;

    public event Action<int> GemsChanged;
    public event Action<int> GoldChanged;
    public void RefreshFromSave()
    {
        gems = Mathf.Max(0, GameSaveService.Current.gems);
        gold = Mathf.Max(0, GameSaveService.Current.gold);
        GemsChanged?.Invoke(gems);
        GoldChanged?.Invoke(gold);
    }

    void Awake()
    {
        gems = Mathf.Max(0, GameSaveService.Current.gems);
        gold = Mathf.Max(0, GameSaveService.Current.gold);
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && GameSaveService.Current.gems >= amount;
    }

    public bool Spend(int amount)
    {
        SynchronizeBalances();
        if (amount < 0 || !CanAfford(amount)) return false;
        gems -= amount;
        GameEventBus.Publish(new GemSpent(amount, "summon"));
        Commit();
        return true;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        SynchronizeBalances();
        gems = Mathf.Max(0, gems + amount);
        Commit();
    }

    public bool CanAffordGold(int amount)
    {
        return amount >= 0 && GameSaveService.Current.gold >= amount;
    }

    public bool SpendGold(int amount)
    {
        SynchronizeBalances();
        if (amount < 0 || !CanAffordGold(amount)) return false;
        gold -= amount;
        Commit();
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        SynchronizeBalances();
        gold = Mathf.Max(0, gold + amount);
        Commit();
    }

    // Cached UI fields are not the ledger. Background jobs and rule transactions
    // can credit the save while another screen is open; never overwrite that credit.
    void SynchronizeBalances()
    {
        gems = Mathf.Max(0, GameSaveService.Current.gems);
        gold = Mathf.Max(0, GameSaveService.Current.gold);
    }

    private void Commit()
    {
        GameSaveService.Current.gems = gems;
        GameSaveService.Current.gold = gold;
        GameSaveService.Save();
        GemsChanged?.Invoke(gems);
        GoldChanged?.Invoke(gold);
    }
}
