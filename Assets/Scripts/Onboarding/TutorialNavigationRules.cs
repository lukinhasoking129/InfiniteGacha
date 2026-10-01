/// <summary>Read-only gates: modern FTUE owns new accounts; legacy saves retain their prologue.</summary>
public static class TutorialNavigationRules
{
    public static bool Pending(GameSaveData save) => FtueRules.Active(save) ||
        save != null && !save.ftueCreated && TutorialRules.Stage(save) != TutorialStage.Completed;
    public static bool Allows(GameSaveData save, NexusPage page)
    {
        if (!Pending(save) || page == NexusPage.Nexus) return true;
        if (FtueRules.Active(save))
        {
            FtueStep step = save.ftue.step;
            switch (page)
            {
                case NexusPage.Altar: return step >= FtueStep.Summon;
                case NexusPage.Heroes:
                case NexusPage.Party:
                case NexusPage.Preparation: return step >= FtueStep.Party;
                case NexusPage.Mission: return step >= FtueStep.FirstFloor;
                case NexusPage.Equipment: return step >= FtueStep.Synthesis;
                case NexusPage.CombatShop: return step >= FtueStep.Climb;
                default: return false;
            }
        }
        TutorialStage stage = TutorialRules.Stage(save);
        switch (page)
        {
            case NexusPage.Altar: return stage >= TutorialStage.AdvancedSummon;
            case NexusPage.Heroes:
            case NexusPage.Party:
            case NexusPage.Preparation: return stage >= TutorialStage.PartyFormation;
            case NexusPage.Mission: return stage <= TutorialStage.VillageCombat || stage >= TutorialStage.FirstTowerFloor;
            default: return false;
        }
    }
    public static bool AllowsAction(GameSaveData save, string action)
    {
        if (!Pending(save)) return true;
        if (FtueRules.Active(save))
        {
            FtueStep step = save.ftue.step;
            switch (action)
            {
                case "Build": return step >= FtueStep.Construction;
                case "Synthesis": return step >= FtueStep.Synthesis;
                case "Training": return step >= FtueStep.Party;
                case "HeroSummon": return step >= FtueStep.Construction;
                case "ItemSummon": return step >= FtueStep.Synthesis;
                default: return step >= FtueStep.Climb;
            }
        }
        return action == "HeroSummon" && Allows(save, NexusPage.Altar) ||
            action == "Synthesis" && TutorialRules.Stage(save) == TutorialStage.Synthesis;
    }
    public static NexusPage RecommendedPage(GameSaveData save)
    {
        if (FtueRules.Active(save))
        {
            switch (save.ftue.step)
            {
                case FtueStep.Summon: return NexusPage.Altar;
                case FtueStep.Party: return NexusPage.Party;
                case FtueStep.FirstFloor:
                case FtueStep.Climb: return NexusPage.Mission;
                case FtueStep.Social: return NexusPage.Heroes;
                default: return NexusPage.Nexus;
            }
        }
        switch (TutorialRules.Stage(save))
        {
            case TutorialStage.BurningVillage:
            case TutorialStage.VillageCombat:
            case TutorialStage.FirstTowerFloor: return NexusPage.Mission;
            case TutorialStage.AdvancedSummon: return NexusPage.Altar;
            case TutorialStage.PartyFormation: return NexusPage.Party;
            default: return NexusPage.Nexus;
        }
    }
    public static void SkipExplicitly(GameSaveData save)
    {
        if (save == null) return;
        if (FtueRules.Active(save)) FtueRules.Skip(save);
        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        // No rewards, RNG draws or mission outcomes are granted by skipping.
    }
}
