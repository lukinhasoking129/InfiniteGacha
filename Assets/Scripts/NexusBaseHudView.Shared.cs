using UnityEngine;

public sealed partial class NexusBaseHudView
{
    bool sharedChrome;
    float sharedTop,sharedBottom;
    GameObject specificModal;
    public void UseSharedChrome(float top,float bottom)
    {
        sharedChrome=true; sharedTop=top; sharedBottom=bottom;
        ApplySharedChrome();
    }
    void ApplySharedChrome()
    {
        if(!sharedChrome || header==null)return;
        header.gameObject.SetActive(false); utilities.gameObject.SetActive(false); dock.gameObject.SetActive(false);
        shortcuts[0].transform.SetParent(cameraTools,false);
        RosterUiElements.Size(shortcuts[0].transform,Target,0,1);
        bool tutorialSynthesis=FtueRules.Active(GameSaveService.Current) && GameSaveService.Current.ftue.step==FtueStep.Synthesis;
        shortcuts[2].transform.SetParent(tutorialSynthesis?cameraTools:menuRows,false);
        float toolsWidth=16;
        foreach(var button in cameraTools.GetComponentsInChildren<UnityEngine.UI.Button>())
        {
            float width=Mathf.Max(Target,button.GetComponentInChildren<UnityEngine.UI.Text>().preferredWidth+56);
            RosterUiElements.Size(button.transform,Target,width);toolsWidth+=width+8;
        }
        var max=cameraTools.anchorMax; max.x=Mathf.Min(.985f,cameraTools.anchorMin.x+toolsWidth/Mathf.Max(1,layoutSize.x));cameraTools.anchorMax=max;
        float height=goals.rect.height;
        goals.offsetMin=new Vector2(goals.offsetMin.x,-sharedTop-height-4); goals.offsetMax=new Vector2(goals.offsetMax.x,-sharedTop-4);
        float cameraHeight=cameraTools.rect.height;
        cameraTools.offsetMin=new Vector2(cameraTools.offsetMin.x,sharedBottom+8); cameraTools.offsetMax=new Vector2(cameraTools.offsetMax.x,sharedBottom+cameraHeight+8);
        LayoutNavigationPolish();
    }
    public void OpenSpecificMenu()
    {
        if(!gameObject.activeInHierarchy)return;
        CloseTransient(); specificModal=SummonUiElements.Modal("BaseSpecificTools",canvas);
        specificModal.AddComponent<SummonUiScope>();
        var safe=RosterUiElements.Rect("Safe",specificModal.transform);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var card=ui.Stack("BaseToolsCard",safe,false,16);ui.Plate(card);
        Place(card,new Vector2(.16f,.18f),new Vector2(.84f,.82f),Vector2.zero,Vector2.zero);
        var close=ui.Button("CloseBaseSpecificTools",card,T("close"),CloseSpecificMenu);
        UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(close.gameObject);
        ui.Scroll("BaseToolsScroll",card,out var rows);
        ui.Button("OpenConstructionFromMenu",rows,T("build"),()=>{CloseSpecificMenu();shortcuts[0].onClick.Invoke();});
        var synthesis=ui.Button("OpenSynthesisFromMenu",rows,T("synthesis"),()=>
        {
            var current=GameSaveService.Current;
            if(current.pendingSynthesisReceipt==null && !FeatureAvailabilityRules.For(current,GatedFeature.Synthesis).available)return;
            if(current.pendingSynthesisReceipt==null && !owner.NavigationUI.RequireTutorialAction("Synthesis"))return;
            CloseSpecificMenu();shortcuts[2].onClick.Invoke();
        });
        var access=FeatureAvailabilityRules.For(GameSaveService.Current,GatedFeature.Synthesis);
        if(GameSaveService.Current.pendingSynthesisReceipt!=null)access=new FeatureAvailability(true);
        FeatureAvailabilityUI.Apply(synthesis,T("synthesis"),access);
        if(stories.gameObject.activeSelf)ui.Button("OpenStoriesFromMenu",rows,T("stories"),()=>{CloseSpecificMenu();stories.onClick.Invoke();});
        ui.Button("BaseHudPreferences",rows,T("personalize"),()=>{CloseSpecificMenu();Options();});
    }
    void CloseSpecificMenu()
    {
        if(specificModal==null)return;specificModal.SetActive(false);Destroy(specificModal);specificModal=null;
    }
}
