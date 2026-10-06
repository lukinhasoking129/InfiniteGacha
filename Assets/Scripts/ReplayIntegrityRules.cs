using UnityEngine;

public enum ReplayIntegrity { Pending, Verified, LegacyUnverifiable, MissingChecksum, Mismatch }

/// A historical divergence is evidence, not permission to replace its checksum.
public static class ReplayIntegrityRules
{
    public static ReplayIntegrity Verify(MissionRun run, MissionReplayRecord record)
    {
        if (record == null || record.finalChecksum == 0) return ReplayIntegrity.MissingChecksum;
        if (MissionReplayRules.Checksum(run) == record.finalChecksum) return ReplayIntegrity.Verified;
        return record.integrityVersion == 0 ? ReplayIntegrity.LegacyUnverifiable : ReplayIntegrity.Mismatch;
    }
    public static string Description(MissionReplayPlaybackCursor cursor)
    {
        if(cursor == null || !cursor.finished) return GameText.Get("replay90.pending");
        return GameText.Get("replay90." + cursor.integrity.ToString());
    }
    public static bool RecordedSnapshotValid(MissionReplayRecord record)
    {
        if(record == null || record.integrityVersion != 1 || string.IsNullOrEmpty(record.finalStateJson)) return false;
        try { return MissionReplayRules.Checksum(JsonUtility.FromJson<MissionRun>(record.finalStateJson)) == record.finalChecksum; }
        catch { return false; }
    }
}
