using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class TeamPresentationPreferences
{
    public int version = 1;
    public bool compact, showCondition = true, showSummary = true, detailedCondition, availableCandidatesOnly;
    public int size = 1;
    public HeroRosterPreferences candidates = new HeroRosterPreferences { compact = true, grouping = RosterGrouping.None };
    public static TeamPresentationPreferences Read(GameSaveData save)
    {
        // Inline JSON may instantiate absent/null classes with version zero.
        // Defaults belong to a detached UI projection, never to a save repair.
        var source = save?.teamPresentation;
        var copy = source == null || source.version != 1 ? new TeamPresentationPreferences() :
            JsonUtility.FromJson<TeamPresentationPreferences>(JsonUtility.ToJson(source));
        copy.Normalize(); return copy;
    }
    public void Normalize()
    { version = 1; size = Math.Max(0, Math.Min(2, size)); if (candidates == null) candidates = new HeroRosterPreferences(); candidates.Normalize(); candidates.grouping = RosterGrouping.None; }
}

/// View-only team projection. No normalization, refusal roll, equipment change or time advance.
public static class TeamPreparationProjection
{
    public static HeroInstance Find(GameSaveData save, string id) => string.IsNullOrEmpty(id) ? null : save?.heroes?.Find(h => h != null && h.isAlive && h.instanceId == id);
    public static void Fill(List<HeroInstance> output, GameSaveData save, int team)
    { output.Clear(); if (save?.partyPresets == null || team < 0 || team >= save.partyPresets.Count) return; PreparationTeamRoster.Fill(output, save.heroes, save.partyPresets[team]?.heroIds); }
    public static HeroInstance Detached(HeroInstance hero)
    { if (hero == null) return null; var copy = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero)); HeroIdentityRules.UpgradeHero(copy); return copy; }
    public static string TeamName(GameSaveData save, int team)
    {
        string name = save?.partyPresets != null && team >= 0 && team < save.partyPresets.Count ? save.partyPresets[team]?.name : "";
        return HeroRosterLayout.IsDefaultTeamName(name, team + 1) || string.IsNullOrWhiteSpace(name) ?
            GameText.Get("roster91.teamNumber", GameText.Arg("number", team + 1)) :
            GameText.Get("roster91.team", GameText.Arg("number", team + 1), GameText.Arg("name", name));
    }
    public static bool Editable(GameSaveData save, int team) => save != null && !GameSaveService.WriteProtected &&
        save.activeMission == null && team == save.activePartyIndex && !HeroDeploymentRules.IsTeamLockedReadOnly(save, team);
    public static bool HasEquipment(HeroInstance h) => h != null && (!string.IsNullOrEmpty(h.equippedMainHandId) || !string.IsNullOrEmpty(h.equippedOffHandId) || !string.IsNullOrEmpty(h.storedSecondaryWeaponId) || !string.IsNullOrEmpty(h.equippedArmorId));
    public static string EquipmentId(HeroInstance h, EquipmentSlot slot) => h == null ? null : slot == EquipmentSlot.MainHand ? h.equippedMainHandId : slot == EquipmentSlot.OffHand ? h.equippedOffHandId : slot == EquipmentSlot.StoredSecondary ? h.storedSecondaryWeaponId : h.equippedArmorId;
    public static string EquipmentSignature(HeroInstance h) => string.Join("|", new[] { h?.equippedMainHandId, h?.equippedOffHandId, h?.storedSecondaryWeaponId, h?.equippedArmorId });
}
