using UnityEngine;
using UnityEngine.UI;

public sealed partial class TowerMissionView
{
    void ActivityCard(string id,string title,string description,GatedFeature feature,int destination)
    {
        var access=FeatureAvailabilityRules.For(Save,feature);
        var block=ui.Stack("Activity_"+id,auxiliaryContent,false,14);ui.Plate(block,new Color(.024f,.043f,.065f));
        var line=ui.Stack("ActivityHeading",block,true);ui.RowSize(line);
        var label=ui.Text("ActivityTitle",line,title,ui.FontSize+3,true);RosterUiElements.Size(label.transform,-1,-1,2);
        var button=ui.Button("Open"+id,line,T("consult"),()=>{if(OpenActivity!=null)OpenActivity(destination);else dungeons?.Invoke();},Mathf.Max(120,ui.FontSize*6));
        button.interactable=access.available;
        ui.Text("ActivityDescription",block,description,ui.FontSize-2);
        string state=access.available?T("availableInPlanner"):access.requirement;
        if(feature==GatedFeature.Farm&&Save.dungeons?.farm?.active==true)
            state=TeamPreparationProjection.TeamName(Save,Save.dungeons.farm.teamIndex)+" · "+GameText.Get("access84.active");
        if(feature==GatedFeature.Exploration&&id=="Exploration"&&Save.dungeons!=null)
            state+=" · "+T("travellingCount",GameText.Arg("count",Save.dungeons.assignments.Count));
        ui.Text("ActivityState",block,state,ui.FontSize-3).color=access.available?ui.Accent:new Color(1,.75f,.47f);
    }
    void BuildKnownRoute(MissionRun run)
    {
        var strip=ui.Stack("KnownRoute",auxiliaryContent,false,12);ui.Plate(strip,new Color(.025f,.045f,.07f));
        ui.Text("RouteTitle",strip,T("knownRoute"),ui.FontSize+2,true);
        if(run.nodes!=null)foreach(var node in run.nodes)
            if(node.completed)ui.Text("VisitedNode"+node.id,strip,T("visitedStage",GameText.Arg("depth",node.depth),
                GameText.Arg("room",GameText.LocalizeLiteral(TowerRules.RoomName(node.roomType)))),ui.FontSize-3);
        ui.Text("DecisionPrompt",strip,T("nextDecision"),ui.FontSize,true).color=ui.Accent;
    }
}
