using UnityEngine;

public sealed partial class NexusNavigationUI
{
    NexusGlobalNavigationView sharedNavigation;
    bool hasShownPage;
    public NexusGlobalNavigationView SharedNavigation => sharedNavigation;
    public string NavigationUnlockCondition() => TutorialUnlockCondition(GameSaveService.Current);
    void InitializeSharedNavigation(Canvas canvas)
    {
        var root=RosterUiElements.Rect("SharedNavigation",canvas.transform); RosterUiElements.Stretch(root);
        sharedNavigation=root.gameObject.AddComponent<NexusGlobalNavigationView>(); sharedNavigation.Initialize(ui,this,canvas);
        navigationRoot=root.gameObject;
        for(int i=0;i<tabs.Length;i++)tabs[i]=sharedNavigation.Destination((NexusPage)i);
    }
    public void RefreshGlobalResources() => sharedNavigation?.RefreshResources();
    void RefreshSharedNavigation()
    {
        sharedNavigation?.SetPage(CurrentPage); sharedNavigation?.RefreshResources(); sharedNavigation?.Layout();
        sharedNavigation?.transform.SetAsLastSibling();
        ui.gemsText.gameObject.SetActive(false); title?.gameObject.SetActive(false);
        var header=ui.gemsText.GetComponentInParent<Canvas>().transform.Find("GlobalHeaderPanel"); if(header!=null)header.gameObject.SetActive(false);
        NexusCompanionUI.Instance?.EmbedInBase(true);
        if(baseHud!=null)baseHud.UseSharedChrome(NexusPageRegion.Top,NexusPageRegion.Bottom);
    }
}
