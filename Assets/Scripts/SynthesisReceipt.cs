using System;
using System.Collections.Generic;

[Serializable]
public sealed class SynthesisChange
{
    public string key, name, detail;
    public int before, after;
}

/// A single presentation receipt from actual committed snapshots. No formula or
/// message parsing. Deleted on acknowledgement; not a permanent synthesis log.
[Serializable]
public sealed class SynthesisReceipt
{
    public string receiverId, receiverName, donorName, donorPortrait;
    // Temporary portrait identity only; never inserted back into the hero inventory.
    public HeroInstance donorAppearance;
    public int donorStars, donorLevel, experienceTransferred;
    public List<SynthesisChange> changes = new List<SynthesisChange>();
    public List<SynthesisChange> skills = new List<SynthesisChange>();
    public List<SynthesisChange> traits = new List<SynthesisChange>();
    public List<SynthesisChange> social = new List<SynthesisChange>();
    public static SynthesisReceipt Create(HeroInstance before, HeroInstance after, HeroInstance donor, int xp, List<HeroInstance> cohort, GameSaveData save)
    {
        var r = new SynthesisReceipt { receiverId = after.instanceId, receiverName = after.displayName, donorName = donor.displayName,
            donorStars = donor.starGrade, donorLevel = donor.level, donorPortrait = donor.cardPortraitFileName,
            donorAppearance = SynthesisProjection.Copy(donor), experienceTransferred = xp };
        r.Add("strength", before.strength, after.strength); r.Add("intelligence", before.intelligence, after.intelligence);
        r.Add("resistance", before.resistance, after.resistance); r.Add("agility", before.agility, after.agility);
        if (before.potentialRevealed || after.potentialRevealed) r.Add("potential", before.potential, after.potential);
        r.Add("level", before.level, after.level); r.Add("experience", before.experience, after.experience);
        r.Add("stress", before.stress, after.stress); r.Add("trauma", before.trauma, after.trauma); r.Add("trust", before.trust, after.trust);
        r.Add("approval", before.masterApproval, after.masterApproval);
        r.Add("mentalState", (int)before.mentalState, (int)after.mentalState);
        foreach (var s in after.abilities ?? new List<HeroSkillInstance>())
        {
            if (s == null) continue;
            var old = before.abilities?.Find(x => x != null && x.skillId == s.skillId);
            if (old != null && old.level == s.level && old.displayName == s.displayName) continue;
            string kind = s.fusionDepth > (old?.fusionDepth ?? 0) ? "combined" : old != null ? "evolved" : s.inheritedBySynthesis ? "inherited" : "developed";
            string components = s.assimilatedAbilityNames == null ? "" : string.Join(", ", s.assimilatedAbilityNames);
            r.skills.Add(new SynthesisChange { key = kind, name = s.displayName, before = old?.level ?? 0, after = s.level,
                detail = (s.description ?? "") + (components.Length == 0 ? "" : "\n" + components) });
        }
        foreach (var t in after.traits ?? new List<HeroTraitInstance>())
            if (t != null && t.isRevealed && before.traits?.Find(x => x != null && x.traitId == t.traitId && x.isRevealed) == null)
                r.traits.Add(new SynthesisChange { key = "trait", name = t.displayName, detail = t.description });
        if (cohort != null) foreach (var old in cohort)
        {
            var now = SynthesisProjection.Find(save, old.instanceId);
            if (now == null || now.instanceId == after.instanceId) continue;
            if (old.trust != now.trust) r.social.Add(new SynthesisChange { key = "trust", name = now.displayName, before = old.trust, after = now.trust });
            if (old.stress != now.stress) r.social.Add(new SynthesisChange { key = "stress", name = now.displayName, before = old.stress, after = now.stress });
            if (old.trauma != now.trauma) r.social.Add(new SynthesisChange { key = "trauma", name = now.displayName, before = old.trauma, after = now.trauma });
            if (old.masterApproval != now.masterApproval) r.social.Add(new SynthesisChange { key = "approval", name = now.displayName, before = old.masterApproval, after = now.masterApproval });
        }
        return r;
    }
    void Add(string key, int before, int after) { if (before != after) changes.Add(new SynthesisChange { key = key, before = before, after = after }); }
}

[Serializable]
public sealed class SynthesisPresentationPreferences
{
    public HeroRosterPreferences selector = new HeroRosterPreferences { grouping = RosterGrouping.None };
    public bool quick, detailed = true;
    public void Normalize() { if (selector == null) selector = new HeroRosterPreferences(); selector.Normalize(); selector.grouping = RosterGrouping.None; }
    public static SynthesisPresentationPreferences Read(GameSaveData save)
    { var p = save.synthesisPresentation ?? new SynthesisPresentationPreferences(); p.Normalize(); return p; }
}
