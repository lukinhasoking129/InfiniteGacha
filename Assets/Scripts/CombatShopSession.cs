using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CombatShopReceipt
{
    public string heroId, heroName, productId;
    public bool gift, accepted, hiddenAptitudeChanged;
    public int price, approvalBefore, approvalAfter, trustBefore, trustAfter, willBefore, willAfter;
    public readonly List<string> skills = new List<string>();
    public readonly List<string> assimilated = new List<string>();
    public readonly List<CombatShopAptitudeChange> aptitudes = new List<CombatShopAptitudeChange>();
    public static CombatShopReceipt Create(HeroInstance before, HeroInstance after, CombatShopProduct product, bool accepted)
    {
        var r = new CombatShopReceipt { heroId = after.instanceId, heroName = after.displayName, productId = product.Id, gift = product.IsGift,
            accepted = accepted, price = product.Price, approvalBefore = before.masterApproval, approvalAfter = after.masterApproval,
            trustBefore = before.trust, trustAfter = after.trust, willBefore = before.willpower, willAfter = after.willpower };
        if (after.abilities != null) foreach (var a in after.abilities)
        {
            if (a == null) continue;
            var old = before.abilities?.Find(b => b != null && b.displayName == a.displayName);
            if (old == null || old.level != a.level) r.skills.Add(a.displayName + " · " + a.level);
        }
        if (after.abilities != null) foreach (var a in after.abilities)
            if (a?.assimilatedAbilityNames != null) foreach (var name in a.assimilatedAbilityNames)
                if (!r.assimilated.Contains(name) && (before.abilities == null || !before.abilities.Exists(b => b?.assimilatedAbilityNames != null && b.assimilatedAbilityNames.Contains(name)))) r.assimilated.Add(name);
        if (after.aptitudes != null) foreach (var a in after.aptitudes)
        {
            if (a == null) continue;
            var old = before.aptitudes?.Find(b => b != null && b.displayName == a.displayName);
            if (old == null || old.level == a.level) continue;
            if (!a.isRevealed) r.hiddenAptitudeChanged = true;
            else r.aptitudes.Add(new CombatShopAptitudeChange { name = a.displayName, before = old.level, after = a.level });
        }
        return r;
    }
}
public sealed class CombatShopAptitudeChange { public string name; public int before, after; }

/// One review -> one official command. No random preview or parallel commerce.
public sealed class CombatShopSession
{
    public string HeroId { get; private set; }
    public string ProductId { get; private set; }
    public bool Confirming { get; private set; }
    public bool Executing { get; private set; }
    GameSaveData reviewedSave;
    string stamp;
    readonly CombatShopProjection projection = new CombatShopProjection();
    public void SelectHero(string id) { Cancel(); HeroId = id; }
    public void SelectProduct(string id) { Cancel(); ProductId = id; }
    public void Cancel() { Confirming = false; reviewedSave = null; stamp = null; }
    public string Blocked(GameSaveData save)
    {
        var p = projection.Product(ProductId); if (p == null) return "noProduct";
        projection.SetHero(CombatShopProjection.Find(save, HeroId)); return projection.State(save, p) == "available" ? null : projection.State(save, p);
    }
    string Stamp(GameSaveData save)
    {
        var p = projection.Product(ProductId);
        return HeroId + "/" + ProductId + "/" + p?.Price + "/" + save.gold + "/" + save.gems + "/" + save.giftSequence + "/" +
            save.randomState + "/" + save.equipmentRandomState + "/" + JsonUtility.ToJson(CombatShopProjection.Find(save, HeroId));
    }
    public bool Review(GameSaveData save)
    { Cancel(); if (Executing || Blocked(save) != null) return false; reviewedSave = save; stamp = Stamp(save); Confirming = true; return true; }
    public bool Commit(GameSaveData save, out CombatShopReceipt receipt, out string reason)
    {
        receipt = null; reason = "changed"; if (!Confirming || Executing) return false;
        string blocked = Blocked(save);
        if (save != reviewedSave || blocked != null || stamp != Stamp(save)) { Cancel(); reason = blocked ?? "changed"; return false; }
        var p = projection.Product(ProductId); var hero = CombatShopProjection.Find(save, HeroId); var before = CombatShopProjection.Copy(projection.Hero);
        Executing = true; Cancel();
        try
        {
            bool accepted = true; string message;
            bool ok = p.IsGift ? CombatShopRules.BuyGift(save, hero, p.Gift, out message, out accepted) : CombatShopRules.Buy(save, hero, p.Book, out message);
            if (!ok) { reason = "changed"; return false; }
            receipt = CombatShopReceipt.Create(before, hero, p, accepted); reason = null; return true;
        }
        finally { Executing = false; }
    }
}
