using System;
using System.Collections.Generic;

/// Read-only formatting projection of already computed deltas. No transfer formula or RNG.
public static class SynthesisDisplaySummary
{
    public static bool UseColumns(float width, int fontSize, bool touch) => !touch && width >= Math.Max(1180, fontSize * 62);
    public static float PortraitHeight(float height, int fontSize) => Math.Max(250, Math.Min(370, height * .43f - Math.Max(0, fontSize - 21) * 2));
    public static bool IsConsequence(string key) => key == "stress" || key == "trauma" || key == "trust" || key == "approval" || key == "mentalState";
    public static bool IsAdverse(SynthesisChange change) => change.key == "stress" || change.key == "trauma" ? change.after > change.before : change.after < change.before;
    public static List<SynthesisChange> PreviewChanges(SynthesisProjection preview, bool includeUnchanged = false)
    {
        var changes = new List<SynthesisChange>();
        if (preview == null) return changes;
        Add(changes, "strength", preview.receiver.strength, preview.transfer.strength, includeUnchanged);
        Add(changes, "intelligence", preview.receiver.intelligence, preview.transfer.intelligence, includeUnchanged);
        Add(changes, "resistance", preview.receiver.resistance, preview.transfer.resistance, includeUnchanged);
        Add(changes, "agility", preview.receiver.agility, preview.transfer.agility, includeUnchanged);
        if (preview.receiver.potentialRevealed)
            Add(changes, "potential", preview.receiver.potential, Math.Min(100, preview.receiver.potential + preview.transfer.potential) - preview.receiver.potential, includeUnchanged);
        return changes;
    }
    static void Add(List<SynthesisChange> values, string key, int before, int delta, bool includeUnchanged)
    { if (delta != 0 || includeUnchanged) values.Add(new SynthesisChange { key = key, before = before, after = before + delta }); }
}
