using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class TowerMissionView
{
    RectTransform dossierBlocks;readonly List<RectTransform> dossierLines=new List<RectTransform>();string visibleDossier;
    void BuildDossierBlocks()
    {dossierLines.Clear();visibleDossier=null;dossierBlocks=ui.Stack("KnownDossierBlocks",detailContent);}
    void RefreshDossierBlocks(string text)
    {
        if(text==visibleDossier)return;visibleDossier=text;
        // These are display boundaries in the official report, NOT a new knowledge rule.
        string[] lines=(text??"").Split('\n');
        for(int i=0;i<lines.Length;i++)
        {
            if(i>=dossierLines.Count)
            {
                var block=ui.Stack("KnownFact"+i,dossierBlocks,false,10);ui.Plate(block,new Color(.023f,.043f,.066f));
                ui.Text("FactTitle",block,"",ui.FontSize-3,true).color=ui.Accent;ui.Text("FactText",block,"",ui.FontSize-2);dossierLines.Add(block);
            }
            var host=dossierLines[i];host.gameObject.SetActive(true);var title=host.Find("FactTitle").GetComponent<Text>();var detail=host.Find("FactText").GetComponent<Text>();
            int marker=lines[i].IndexOf('•');bool hasHeading=marker>0&&marker<55;
            title.gameObject.SetActive(hasHeading);title.text=hasHeading?lines[i].Substring(0,marker).Trim():"";detail.text=hasHeading?lines[i].Substring(marker+1).Trim():lines[i];
        }
        for(int i=lines.Length;i<dossierLines.Count;i++)dossierLines[i].gameObject.SetActive(false);
    }
    void BuildRouteChoices(MissionRun run,List<TowerNode> available)
    {
        var choices=RosterUiElements.Rect("AvailableRouteCards",auxiliaryContent);var grid=choices.gameObject.AddComponent<TowerCardGridLayout>();grid.minimumWidth=280;
        foreach(var node in available)
        {
            int id=node.id;var block=ui.Stack("RouteOption"+id,choices,false,14);ui.Plate(block,new Color(.035f,.06f,.09f));
            ui.Text("Stage",block,T("stage",GameText.Arg("depth",node.depth)),ui.FontSize-3).color=ui.Accent;
            ui.Text("Room",block,GameText.LocalizeLiteral(TowerRules.RoomName(node.roomType)),ui.FontSize+5,true);
            ui.Text("KnownDescription",block,GameText.LocalizeLiteral(TowerRules.RoomDescription(node.roomType)),ui.FontSize-2);
            ui.Button("TowerNode_"+id,block,T("chooseRoute"),()=>
            {if(Save.activeMission!=run||!TowerRules.AvailableNodes(run).Exists(n=>n.id==id)){SetStatus(T("stateChanged"));return;}room?.Invoke(id);RefreshData();});
        }
    }
}
