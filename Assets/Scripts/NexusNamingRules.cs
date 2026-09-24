using System;

/// <summary>
/// The Master's domain is deliberately called only the Waiting Room until the
/// tenth floor acknowledges it. The persisted true name is deterministic, so a
/// migrated campaign never changes identity between loads.
/// </summary>
public static class NexusNamingRules
{
    static readonly string[] Names =
    {
        "ASTRION", "LUMEN VHAL", "CAELUM", "NOCTIS ARC", "ELYS NERA",
        "CALDRIS", "AURELION", "VÉSPERA", "THAUMERIS", "SERAPHIS"
    };

    public static void EnsureName(GameSaveData save)
    {
        if (save == null || !string.IsNullOrWhiteSpace(save.waitingRoomName)) return;
        int seed = save.worldSeed == int.MinValue ? int.MaxValue : Math.Abs(save.worldSeed);
        save.waitingRoomName = "NEXUS " + Names[seed % Names.Length];
    }

    public static bool IsRevealed(GameSaveData save) => save != null && save.highestTowerFloor >= 10;

    public static string DisplayName(GameSaveData save)
    {
        if (save == null || !IsRevealed(save)) return "SALA DE ESPERA";
        EnsureName(save);
        return save.waitingRoomName;
    }

    public static string RevealMessage(GameSaveData save)
    {
        EnsureName(save);
        return "A Sala de Espera reconheceu o Mestre. Seu nome verdadeiro foi revelado: " + save.waitingRoomName + ".";
    }
}
