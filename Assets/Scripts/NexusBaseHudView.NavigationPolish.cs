using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusBaseHudView
{
    Text objectiveHeading,objectiveAction;
    void InitializeNavigationPolish()
    {
        var button=goals.Find("BaseObjectives").GetComponent<Button>();
        objectiveHeading=ui.Text("ObjectiveHeading",button.transform,"",ui.FontSize-4);
        objectiveAction=ui.Text("ObjectiveAction",button.transform,"",ui.FontSize-3);
        objective.alignment=objectiveHeading.alignment=objectiveAction.alignment=TextAnchor.MiddleLeft;
        objectiveHeading.color=new Color(.65f,.75f,.80f);objectiveAction.color=new Color(.57f,.84f,.88f);
        button.GetComponent<RosterButtonLabelSizer>().enabled=false;
        cameraTools.GetComponent<Image>().color=Color.clear;
        shortcuts[0].GetComponent<Image>().color=new Color(.13f,.18f,.20f,.96f);
        foreach(var control in new[]{shortcuts[0],cameraTools.Find("BaseCameraMenu").GetComponent<Button>(),cameraTools.Find("BaseObserve").GetComponent<Button>()})
        {
            var content=control.gameObject.AddComponent<NexusNavigationButtonContent>();
            content.Label=control.GetComponentInChildren<Text>();content.Glyph=control.transform.Find("NavigationGlyph") as RectTransform;
            if(control!=shortcuts[0])control.GetComponent<Image>().color=new Color(.025f,.043f,.062f,.76f);
        }
    }
    void RefreshObjectivePolish(GameSaveData save)
    {
        if(objectiveHeading==null){objective.text=NexusHudProjection.NextChallenge(save);return;}
        int floor=NexusHudProjection.NextSpecialFloor(save);
        string value=floor>TowerRules.MaxFloor?GameText.Get("return.goal.complete"):NexusGlobalNavigationView.T("specialFloor",GameText.Arg("floor",floor));
        bool changed=objective.text!=value;
        objective.text=value;objectiveHeading.text=NexusGlobalNavigationView.T("nextObjective");objectiveAction.text=NexusGlobalNavigationView.T("viewGoals");
        if(changed)LayoutNavigationPolish();
    }
    void LayoutNavigationPolish()
    {
        if(objectiveHeading==null)return;
        var button=goals.Find("BaseObjectives").GetComponent<Button>();
        float w=Mathf.Min(layoutSize.x*.34f,360*Mathf.Max(1,observedFont/100f)),usable=Mathf.Max(1,w-32);
        int font=Mathf.RoundToInt(21*Mathf.Clamp(observedFont,80,150)/100f);
        objective.fontSize=font+4;objectiveHeading.fontSize=Mathf.Max(14,font-4);objectiveAction.fontSize=Mathf.Max(14,font-3);
        float headingHeight=TextHeight(objectiveHeading,usable),valueHeight=TextHeight(objective,usable),actionHeight=TextHeight(objectiveAction,usable);
        float h=headingHeight+valueHeight+actionHeight+36;
        GoalText(objectiveHeading.rectTransform,12,headingHeight);GoalText(objective.rectTransform,16+headingHeight,valueHeight);
        GoalText(objectiveAction.rectTransform,24+headingHeight+valueHeight,actionHeight);
        RosterUiElements.Size(button.transform,h);
        float total=(prefs.showObjectives?h+20:0)+(prefs.showActivities?Target+10:0);
        float top=sharedChrome?sharedTop:header.rect.height+24;
        Place(goals,new Vector2(.015f,1),new Vector2(.015f+w/Mathf.Max(1,layoutSize.x),1),new Vector2(0,-top-total-8),new Vector2(0,-top-8));
        if(sharedChrome)
        {
            shortcuts[0].transform.SetAsFirstSibling();cameraTools.GetComponent<HorizontalLayoutGroup>().spacing=12;
            foreach(var content in cameraTools.GetComponentsInChildren<NexusNavigationButtonContent>())content.Apply();
        }
    }
    static void GoalText(RectTransform rect,float y,float height)
    {
        rect.anchorMin=new Vector2(0,1);rect.anchorMax=Vector2.one;
        rect.offsetMin=new Vector2(16,-y-height);rect.offsetMax=new Vector2(-16,-y);
    }
}
