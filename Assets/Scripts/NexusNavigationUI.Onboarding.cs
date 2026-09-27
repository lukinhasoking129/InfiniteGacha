using UnityEngine;

public sealed partial class NexusNavigationUI
{
    public void BeginGuidedConstruction()
    {
        Show(NexusPage.Nexus);
        if (nexusWorldView != null) nexusWorldView.BeginPlacement(NexusBuildingType.Temple);
    }
    public void OpenGuidedSynthesis()
    {
        Show(NexusPage.Nexus);
        if (party.Count > 0) nexusHeroId = party.MemberAt(0).instanceId;
        OpenSynthesisTemple();
    }
    public void RefreshAfterGuidedAction(string message)
    {
        ShowNexusMessage(message);
    }
}
