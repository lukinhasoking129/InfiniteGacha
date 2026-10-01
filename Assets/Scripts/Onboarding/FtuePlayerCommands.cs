/// <summary>Explicit lesson acknowledgements shared by UI and headless playtest. Never sets a step arbitrarily.</summary>
public static class FtuePlayerCommands
{
    public static bool NextOpening(GameSaveData save)
    {
        if (!FtueRules.Active(save) || save.ftue.step != FtueStep.Opening) return false;
        if (++save.ftue.openingSlide < 2) return false;
        FtueRules.Advance(save); return true;
    }
    public static bool CompleteStarterReveal(GameSaveData save)
    {
        if (!FtueRules.Active(save) || save.ftue.step != FtueStep.Summon || !save.ftue.starterClaimed) return false;
        FtueRules.Advance(save); return true;
    }
    public static bool ReviewSkill(GameSaveData save)
    {
        if (!FtueRules.Active(save) || save.ftue.step != FtueStep.Skill || FtueRules.DiscoveredSkill(save, out _) == null) return false;
        save.ftue.skillReviewed = true; FtueRules.Tick(save, 0); return true;
    }
    public static bool ReviewSocial(GameSaveData save)
    {
        if (!FtueRules.Active(save) || save.ftue.step != FtueStep.Social) return false;
        save.ftue.socialReviewed = true; FtueRules.Tick(save, 0); return true;
    }
    public static bool CompleteHook(GameSaveData save)
    {
        if (!FtueRules.Active(save) || save.ftue.step != FtueStep.Hook) return false;
        FtueRules.Advance(save); return true;
    }
}
