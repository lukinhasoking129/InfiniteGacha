using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusGlobalNavigationView
{
    int openedFrame=-1;
    GameObject priorFocus;
    void NewModal(string name,string caption)
    {
        CloseModal(); openedFrame=Time.frameCount; priorFocus=EventSystem.current?.currentSelectedGameObject;
        modal=SummonUiElements.Modal(name,canvas); modal.AddComponent<SummonUiScope>();
        var safeRect=RosterUiElements.Rect("MenuSafeArea",modal.transform); RosterUiElements.Stretch(safeRect); safeRect.gameObject.AddComponent<SafeAreaInset>();
        var card=ui.Stack("NavigationMenuCard",safeRect,false,16); ui.Plate(card,new Color(.018f,.032f,.05f,.99f));
        card.anchorMin=new Vector2(GameInput.TouchMode?.08f:.24f,.09f); card.anchorMax=new Vector2(GameInput.TouchMode?.92f:.76f,.91f); card.offsetMin=card.offsetMax=Vector2.zero;
        var heading=ui.Stack("MenuHeading",card,true); ui.RowSize(heading);
        heading.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        RosterUiElements.Size(ui.Text("Title",heading,caption,ui.FontSize+4,true).transform,-1,0,1);
        modalClose=ui.Button("CloseNavigationMenu",heading,T("close"),CloseModal,Mathf.Max(ui.Target,ui.FontSize*5));
        ui.Scroll("MenuScroll",card,out menuRows);
        EventSystem.current?.SetSelectedGameObject(modalClose.gameObject);
    }
    public void OpenMenu()
    {
        if(!CanNavigate())return; NewModal("GlobalNavigationMenu",T("destinations"));
        foreach(int id in NexusNavigationPreferences.Destinations)
        {
            var row=ui.Stack("DestinationRow"+id,menuRows); destinations[id].transform.SetParent(row,false);
            if(id==3)ui.Text("TeamsExplanation",row,T("teamsHint"),ui.FontSize-2);
            RosterUiElements.Size(destinations[id].transform,ui.Target);
            if(!TutorialNavigationRules.Allows(GameSaveService.Current,(NexusPage)id))
                ui.Text("UnlockCondition",row,navigation.NavigationUnlockCondition(),ui.FontSize-2);
        }
        ui.Button("PersonalizeNavigation",menuRows,T("personalize"),OpenOptions);
        // Base-only commands remain owned by the Base HUD, not fabricated destinations.
        if(page==NexusPage.Nexus) ui.Button("BaseSpecificTools",menuRows,T("baseTools"),()=>{CloseModal();navigation.BaseHud?.OpenSpecificMenu();});
    }
    public void OpenOptions()
    {
        NewModal("NavigationPreferences",T("personalize"));
        ui.Text("PresentationOnly",menuRows,T("presentationOnly"));
        ui.Button("NavigationCompact",menuRows,T("compact"),()=>{prefs.expanded=false;StorePreferences();OpenOptions();});
        ui.Button("NavigationExpanded",menuRows,T("expanded"),()=>{prefs.expanded=true;StorePreferences();OpenOptions();});
        ui.Button("NavigationIdentity",menuRows,T(prefs.identity?"hideIdentity":"showIdentity"),()=>{prefs.identity=!prefs.identity;StorePreferences();OpenOptions();});
        foreach(int id in NexusNavigationPreferences.Destinations)
        {
            int value=id; int index=System.Array.IndexOf(prefs.shortcuts,id);
            var row=ui.Stack("ShortcutPreference"+id,menuRows,true); ui.RowSize(row);
            var name=ui.Text("Name",row,GameText.Get(Keys[id])+(index<0?"":" · "+(index+1)),ui.FontSize,true); RosterUiElements.Size(name.transform,-1,0,1);
            var toggle=ui.Button("PinDestination"+id,row,T(index<0?"pin":"unpin"),()=>{prefs.Toggle(value);StorePreferences();OpenOptions();},ui.FontSize*7);
            toggle.interactable=id!=4;
            ui.Button("EarlierDestination"+id,row,"↑",()=>{prefs.Move(value,-1);StorePreferences();OpenOptions();},ui.Target).interactable=index>0;
            ui.Button("LaterDestination"+id,row,"↓",()=>{prefs.Move(value,1);StorePreferences();OpenOptions();},ui.Target).interactable=index>=0 && index<prefs.shortcuts.Length-1;
        }
        ui.Button("RestoreNavigationDefaults",menuRows,T("restore"),()=>{prefs=new NexusNavigationPreferences();StorePreferences();OpenOptions();});
    }
    void StorePreferences()
    {
        prefs=NexusNavigationPreferences.Sanitize(prefs);
        if(GameSaveService.IsValidationSession)isolatedPrefs[GameInput.TouchMode?1:0]=prefs;
        prefs.Write(GameInput.TouchMode,GameSaveService.IsValidationSession);
    }
    void ResourceDetails()
    {
        if(!CanNavigate())return; NewModal("NavigationResourceDetails",T("resources"));
        var s=GameSaveService.Current;
        ui.Text("ExactGold",menuRows,NexusBaseHudView.T("gold",GameText.Arg("value",s.gold)));
        ui.Text("ExactGems",menuRows,NexusBaseHudView.T("gems",GameText.Arg("value",s.gems)));
        ui.Text("GoldWithoutCap",menuRows,T("goldNoCap"));
        ui.Text("BaseProgress",menuRows,NexusHudProjection.Progress(s));
        ui.Text("ResidentCapacity",menuRows,NexusBaseHudView.T("capacity",GameText.Arg("living",NexusHousingRules.LivingCount(s)),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(s))));
        ui.Button("OpenNavigationMaterials",menuRows,T("materials"),()=>{CloseModal();navigation.OpenHudMaterials();});
    }
    public void CloseModal()
    {
        if(modal==null)return;
        foreach(var button in destinations) if(button!=null && button.transform.IsChildOf(modal.transform))button.transform.SetParent(parking,false);
        modal.SetActive(false); Destroy(modal); modal=null; menuRows=null;
        if(priorFocus!=null && priorFocus.activeInHierarchy)EventSystem.current?.SetSelectedGameObject(priorFocus);
        if(initialized)Layout();
    }
}
