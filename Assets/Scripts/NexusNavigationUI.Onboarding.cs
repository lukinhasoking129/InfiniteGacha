using UnityEngine;

public sealed partial class NexusNavigationUI
{
    public void BeginGuidedConstruction()
    {
        if (!RequireTutorialAction("Build")) return;
        Show(NexusPage.Nexus);
        if (nexusWorldView != null) nexusWorldView.BeginPlacement(NexusBuildingType.Temple);
    }
    public void OpenGuidedSynthesis()
    {
        if (!RequireTutorialAction("Synthesis")) return;
        Show(NexusPage.Nexus);
        if (party.Count > 0) nexusHeroId = party.MemberAt(0).instanceId;
        OpenSynthesisTemple();
    }
    public void RefreshAfterGuidedAction(string message)
    {
        ShowNexusMessage(message);
    }
}
