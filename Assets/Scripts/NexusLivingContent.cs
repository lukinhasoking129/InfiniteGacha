using System;
using UnityEngine;

[Serializable] public sealed class NexusLivingDefinition { public int schemaVersion; public string guideName; public float toastSeconds = 8; }
public static class NexusLivingContent
{
    static NexusLivingDefinition data;
    public static NexusLivingDefinition Data => data ?? (data = JsonUtility.FromJson<NexusLivingDefinition>(
        Resources.Load<TextAsset>("Content/v1/living-nexus").text));
    public static string Name => Data.guideName;
    public static string Tip(GameSaveData save, NexusPage page)
    {
        if (TutorialNavigationRules.Pending(save)) return "living.tip.tutorial";
        if (page == NexusPage.Heroes || page == NexusPage.Preparation || page == NexusPage.Party) return "living.tip.team";
        if (page == NexusPage.Equipment || page == NexusPage.CombatShop) return "living.tip.items";
        if (page == NexusPage.Mission) return save.highestTowerFloor >= 5 ? "living.tip.daily" : "living.tip.tower";
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.MemoryHall) != null) return "living.tip.memory";
        if (save.highestTowerFloor >= 5) return "living.tip.daily";
        return "living.tip.base";
    }
    public static string PlazaNotice(GameSaveData save, int level) => GameText.Get("living.plaza",
        GameText.Arg("level", level), GameText.Arg("cap", Math.Min(10, level + (SettlementRules.Enabled(save) ? 1 : 0))),
        GameText.Arg("sections", SettlementRules.SectionCount(save)));
}

/// Bounded presentation inbox, never saved and never a prerequisite for rules.
public sealed class NexusNoticeInbox
{
    public struct Notice { public string key, subject; public int level; }
    readonly Notice[] items = new Notice[8]; int head, count;
    public int Count => count;
    public Notice Latest { get; private set; }
    public void Push(Notice item)
    {
        Latest = item;
        for (int n = 0; n < count; n++)
        { int slot = (head + n) % items.Length; if (items[slot].key == item.key) { items[slot] = item; return; } }
        if (count == items.Length) { head = (head + 1) % items.Length; count--; }
        items[(head + count++) % items.Length] = item;
    }
    public bool Pop(out Notice notice)
    {
        notice = default; if (count == 0) return false;
        notice = items[head]; head = (head + 1) % items.Length; count--; return true;
    }
}
