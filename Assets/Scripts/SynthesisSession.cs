using System;
using System.Collections.Generic;

/// Transaction guard shared by all chamber entry points. The rules remain the
/// only writer of gameplay; UI snapshots describe their actual result.
public sealed class SynthesisSession
{
    public string ReceiverId { get; private set; }
    public string DonorId { get; private set; }
    public bool Confirming { get; private set; }
    public bool Executing { get; private set; }
    string stamp;
    public void Select(string id, bool material)
    { Cancel(); if (material) DonorId = id; else { ReceiverId = id; if (DonorId == id) DonorId = null; } }
    public void New(string receiver = null) { Cancel(); ReceiverId = receiver; DonorId = null; }
    public void Cancel() { Confirming = false; stamp = null; }
    public string Blocked(GameSaveData save)
    {
        // Unity's inline JSON can recreate an empty receipt after a null field.
        // Only an identified, committed result blocks a new review.
        if (!string.IsNullOrEmpty(save?.pendingSynthesisReceipt?.receiverId)) return "pending";
        return SynthesisProjection.Blocked(save, SynthesisProjection.Find(save, ReceiverId), false, null) ??
            SynthesisProjection.Blocked(save, SynthesisProjection.Find(save, DonorId), true, ReceiverId);
    }
    public bool Review(GameSaveData save)
    {
        if (Executing || Blocked(save) != null) return false;
        stamp = SynthesisProjection.Stamp(save, ReceiverId, DonorId); Confirming = true; return true;
    }
    public bool Commit(GameSaveData save, out SynthesisReceipt receipt, out string message)
    {
        receipt = null; message = "";
        if (Executing || !Confirming) return false;
        string reason = Blocked(save);
        if (reason != null || stamp != SynthesisProjection.Stamp(save, ReceiverId, DonorId))
        { Cancel(); message = SynthesisView.T(reason ?? "changed"); return false; }
        Executing = true; Cancel();
        try
        {
            var receiver = SynthesisProjection.Copy(SynthesisProjection.Find(save, ReceiverId));
            var donor = SynthesisProjection.Copy(SynthesisProjection.Find(save, DonorId));
            int xp = HeroIdentityRules.AdjustExperience(receiver, NexusRules.SynthesisExperience(save, donor));
            var cohort = new List<HeroInstance>();
            foreach (var h in save.heroes) if (h != null && h.isAlive) cohort.Add(SynthesisProjection.Copy(h));
            if (!NexusRules.Synthesize(save, ReceiverId, DonorId, out message)) return false;
            receipt = SynthesisReceipt.Create(receiver, SynthesisProjection.Find(save, ReceiverId), donor, xp, cohort, save);
            save.pendingSynthesisReceipt = receipt; DonorId = null; return true;
        }
        finally { Executing = false; }
    }
}
