using System;
using UnityEngine;

public enum CombatShopOrder { Name, Price, Category, Availability }
[Serializable]
public sealed class CombatShopTabPreferences
{
    public string search = "", category = "", selectedId = "";
    public bool availableOnly, affordableOnly, unlearnedOnly, compact, grouped, secondary = true, descending;
    public int giftType = -1, size = 1;
    public float scroll = 1;
    public CombatShopOrder order = CombatShopOrder.Name;
    public void ClearFilters() { search = category = ""; availableOnly = affordableOnly = unlearnedOnly = false; giftType = -1; }
    public void Normalize()
    {
        search = search ?? ""; category = category ?? ""; selectedId = selectedId ?? "";
        size = Math.Max(0, Math.Min(2, size)); giftType = Math.Max(-1, Math.Min(1, giftType)); scroll = Mathf.Clamp01(scroll);
        if (!Enum.IsDefined(typeof(CombatShopOrder), order)) order = CombatShopOrder.Name;
    }
}
[Serializable]
public sealed class CombatShopPreferences
{
    public int schemaVersion = 1;
    public bool gifts;
    public CombatShopTabPreferences books = new CombatShopTabPreferences(), presents = new CombatShopTabPreferences();
    public CombatShopTabPreferences Current => gifts ? presents : books;
    // Normalize a detached DTO, never the save while browsing.
    public static CombatShopPreferences Read(GameSaveData save)
    {
        var value = save?.combatShopPreferences;
        var copy = value == null ? new CombatShopPreferences() : JsonUtility.FromJson<CombatShopPreferences>(JsonUtility.ToJson(value));
        if (copy == null || copy.schemaVersion != 1) copy = new CombatShopPreferences();
        if (copy.books == null) copy.books = new CombatShopTabPreferences();
        if (copy.presents == null) copy.presents = new CombatShopTabPreferences();
        copy.books.Normalize(); copy.presents.Normalize(); return copy;
    }
}
