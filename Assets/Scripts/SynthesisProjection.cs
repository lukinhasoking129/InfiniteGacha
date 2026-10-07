using System;
using UnityEngine;

/// Read-only consultation: legacy transfer normalizes identities, so it receives
/// isolated copies. Never calls Synthesize/TryInherit or rolls a future result.
public sealed class SynthesisProjection
{
    public HeroInstance receiver, donor;
    public SynthesisTransfer transfer;
    public int experience, skillChance, traitChance, stress, trauma;
    public static HeroInstance Copy(HeroInstance hero) => hero == null ? null : JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
    public static HeroInstance Find(GameSaveData save, string id) => string.IsNullOrEmpty(id) ? null : save?.heroes?.Find(h => h != null && h.instanceId == id);
    public static string Blocked(GameSaveData save, HeroInstance hero, bool material, string receiverId)
    {
        if (save == null || hero == null || Find(save, hero.instanceId) != hero || !hero.isAlive) return "missing";
        if (save.activeMission != null) return "mission";
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.Temple) == null) return "building";
        if (!TutorialNavigationRules.AllowsAction(save, "Synthesis")) return "tutorial";
        if (!material) return null;
        if (hero.instanceId == receiverId) return "same";
        if (hero.isFavorite) return "favorite";
        // Preserve the official domain restriction and its deliberate tutorial exception.
        if (TutorialRules.Stage(save) != TutorialStage.Synthesis && save.partyHeroIds != null && save.partyHeroIds.Contains(hero.instanceId)) return "team";
        return null;
    }
    public static SynthesisProjection Create(GameSaveData save, HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null || receiver.instanceId == donor.instanceId) return null;
        var p = new SynthesisProjection { receiver = Copy(receiver), donor = Copy(donor) };
        p.transfer = NexusRules.CalculateSynthesisTransfer(save, p.receiver, p.donor);
        var chamber = NexusBaseRules.FindFirst(save, NexusBuildingType.Temple);
        int level = chamber == null ? 0 : Math.Max(1, chamber.level);
        p.experience = HeroIdentityRules.AdjustExperience(p.receiver, NexusRules.SynthesisExperience(save, p.donor));
        // The official inheritance roll follows guaranteed potential transfer.
        var rollReceiver = Copy(p.receiver);
        rollReceiver.potential = Math.Min(100, rollReceiver.potential + p.transfer.potential);
        p.skillChance = Math.Min(40, HeroSkillRules.InheritanceChance(rollReceiver, p.donor) + Math.Max(0, level - 1) * 2);
        p.traitChance = Math.Min(25, HeroSkillRules.TraitInheritanceChance(rollReceiver, p.donor) + Math.Max(0, level - 1));
        int cost = NexusRules.SynthesisMentalCost(p.receiver, p.donor);
        p.stress = Math.Min(100, p.receiver.stress + cost) - p.receiver.stress;
        p.trauma = Math.Min(100, p.receiver.trauma + Math.Max(2, cost / 2)) - p.receiver.trauma;
        return p;
    }
    public static string Stamp(GameSaveData save, string receiver, string donor)
    {
        var chamber = NexusBaseRules.FindFirst(save, NexusBuildingType.Temple);
        return JsonUtility.ToJson(Find(save, receiver)) + "\n" + JsonUtility.ToJson(Find(save, donor)) + "\n" +
            JsonUtility.ToJson(save.activeMission) + "\n" + JsonUtility.ToJson(save.synthesisPresentation) + "\n" +
            string.Join("|", save.partyHeroIds ?? new System.Collections.Generic.List<string>()) + "\n" +
            JsonUtility.ToJson(new ReviewContext { teams = save.partyPresets, equipment = save.equipmentInventory }) + "\n" +
            (chamber == null ? "missing" : chamber.instanceId + ":" + chamber.level) + ":" + save.tutorialStage + ":" + save.tutorialCompleted +
            ":" + save.worldSeed + ":" + save.progressionRulesVersion + ":" + save.campaignDay;
    }
    [Serializable]
    sealed class ReviewContext
    {
        public System.Collections.Generic.List<PartyPresetState> teams;
        public System.Collections.Generic.List<EquipmentInstance> equipment;
    }
}
