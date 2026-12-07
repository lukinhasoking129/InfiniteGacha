using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class TowerMissionView
{
    RectTransform teamRows;readonly List<RectTransform> teamBlocks=new List<RectTransform>();
    readonly List<List<TowerHeroSummaryRow>> participantRows=new List<List<TowerHeroSummaryRow>>();
    void BuildTeamReview()
    {
        teamBlocks.Clear();participantRows.Clear();teamRows=ui.Stack("TeamReview",detailContent);
        teamSummary=ui.Text("AdmissionNotice",teamRows,T("admissionFinal"),ui.FontSize-3);
    }
    void RefreshTeamReview()
    {
        int[] indices=TowerPresentationProjection.RequiredTeams(Save,selectedFloor);
        for(int i=0;i<indices.Length;i++)
        {
            if(i>=teamBlocks.Count)
            {
                var block=ui.Stack("ReviewGroup"+i,teamRows,false,8);ui.Plate(block,new Color(.025f,.045f,.073f));
                ui.Text("GroupName",block,"",ui.FontSize,true);teamBlocks.Add(block);participantRows.Add(new List<TowerHeroSummaryRow>());
            }
            var host=teamBlocks[i];host.gameObject.SetActive(true);var members=TowerPresentationProjection.Members(Save,indices[i]);
            host.Find("GroupName").GetComponent<Text>().text=TeamPreparationProjection.TeamName(Save,indices[i])+" · "+members.Count+"/"+PartySelection.Capacity;
            var pool=participantRows[i];
            for(int n=0;n<members.Count;n++)
            {
                if(n>=pool.Count){var root=RosterUiElements.Rect("Participant"+n,host);var item=root.gameObject.AddComponent<TowerHeroSummaryRow>();item.Initialize(ui);pool.Add(item);}
                var hero=members[n];pool[n].gameObject.SetActive(true);
                string meta=hero.Stars+" · "+GameText.Get("roster68.duty."+hero.squadDuty)+(n==0?" · "+T("leader"):"");
                if(preferences.showConditions)meta+="\n"+T("healthValue",GameText.Arg("current",hero.currentHealth),GameText.Arg("max",hero.maxHealth))+" · "+T("fatigue",GameText.Arg("value",hero.fatigue));
                string condition=hero.deploymentRefusalActive?HeroDemandText.Full(Save,hero):hero.currentHealth<=0?T("health"):hero.fatigue>=80?T("fatigue",GameText.Arg("value",hero.fatigue)):"";
                pool[n].Bind(hero,hero.displayName,meta,condition);
            }
            for(int n=members.Count;n<pool.Count;n++)pool[n].gameObject.SetActive(false);
        }
        for(int i=indices.Length;i<teamBlocks.Count;i++)teamBlocks[i].gameObject.SetActive(false);
        teamSummary.text=T("admissionFinal");
    }
}
