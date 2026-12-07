using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class DungeonManagementView
{
    RectTransform rowHost;ScrollRect pageScroll;Text budgetTotal;
    readonly Dictionary<int,RectTransform> pages=new Dictionary<int,RectTransform>();
    readonly Dictionary<int,string> pageSignatures=new Dictionary<int,string>();
    readonly List<Button> fixedTabs=new List<Button>();
    public int SelectedPage=>tab;
    public void SelectPage(int value)
    {if(value<0||value>4||save==null)return;selector?.Close();tab=value;Refresh();}
    void BuildFixedTabs(Transform panel)
    {
        var tabs=Row("FixedDungeonTabs",72,panel);
        foreach(int page in new[]{0,4,1,2,3})
        {int target=page;var b=DirectButton(tabs,"DungeonTab-"+page,"",()=>SelectPage(target));fixedTabs.Add(b);}
    }
    void RefreshFixedTabs()
    {
        int[] order={0,4,1,2,3};string[] keys={"gatherTab","exploreTab","farmTab","reportTab","weeklyName"};
        for(int i=0;i<order.Length;i++)
        {
            int page=order[i];var b=fixedTabs[i];b.GetComponent<Image>().color=page==tab?new Color(.10f,.25f,.30f):new Color(.03f,.05f,.08f);
            var feature=page==1||page==3?GatedFeature.Exploration:page==2?GatedFeature.Farm:page==4?GatedFeature.Weekly:GatedFeature.Daily;
            ApplyPlannerGate(b,DungeonText.Get(keys[page]),FeatureAvailabilityRules.For(save,feature));
            b.GetComponentInChildren<Text>().fontSize=Mathf.RoundToInt(22*PlayerAccessibility.FontPercent/100f);
        }
    }
    void ResetPages()
    {
        foreach(var p in pages.Values){p.gameObject.SetActive(false);Destroy(p.gameObject);}pages.Clear();pageSignatures.Clear();lastTab=-1;
        for(int i=0;i<tabScroll.Length;i++)tabScroll[i]=1;
    }
    void ApplyPlannerGate(Button button,string caption,FeatureAvailability availability,bool usable=true)
    {FeatureAvailabilityUI.Apply(button,caption,availability,usable);if(button!=null)button.GetComponentInChildren<Text>().resizeTextForBestFit=false;}
    void SelectPageRoot()
    {
        if(!pages.TryGetValue(tab,out var root))
        {
            root=Node("PlannerPage"+tab,rowHost);var list=root.gameObject.AddComponent<VerticalLayoutGroup>();list.spacing=10;list.childControlHeight=list.childControlWidth=true;list.childForceExpandHeight=false;
            pages.Add(tab,root);
        }
        foreach(var pair in pages)pair.Value.gameObject.SetActive(pair.Key==tab);rows=root;
    }
    bool PageNeedsBuild()
    {
        // No clock seconds or wallet edits in the signature: those update labels only.
        string signature=GameText.Locale+"|"+PlayerAccessibility.FontPercent+"|"+team+"|"+milestone+"|"+reportIndex+"|"+save.activePartyIndex+"|"+
            save.highestTowerFloor+"|"+save.gold+"|"+TowerPresentationProjection.DungeonRotation(save,false)+"|"+TowerPresentationProjection.DungeonRotation(save,true)+"|"+
            JsonUtility.ToJson(save.activeMission)+"|"+JsonUtility.ToJson(save.dungeons)+"|"+JsonUtility.ToJson(save.partyPresets);
        if(pageSignatures.TryGetValue(tab,out string prior)&&signature==prior&&rows.childCount>0)return false;
        pageSignatures[tab]=signature;return true;
    }
    void RefreshPlanLabel(string id,string text)
    {var label=rows.Find(id+"/Description")?.GetComponent<Text>();if(label!=null)label.text=text;}
    void RefreshDuration()
    {RefreshPlanLabel("ExplorationTime",DungeonText.Format("duration",GameText.Arg("minutes",minutes),GameText.Arg("max",ExplorationDelegationRules.MaxMinutes(save,milestone)),GameText.Arg("facts",ExplorationDelegationRules.KnownFacts(save,milestone))));}
    void BuildBudgetTotal()
    {budgetTotal=Label("BudgetTotal",rows,60);RefreshBudgetTotal();}
    void RefreshBudgetTotal()
    {
        if(tab!=1||budgetTotal==null)return;long total=0;
        foreach(string id in save.partyPresets[team].heroIds)if(wallets.TryGetValue(id,out int amount))total+=amount;
        budgetTotal.text=TowerMissionView.T("travelTotal",GameText.Arg("total",total));
    }
    void BuildCompactReport(ExplorationReturnReport report)
    {
        int gold=0,gems=0,refund=0,spent=0;foreach(var h in report.heroes){gold+=h.gold;gems+=h.gems;refund+=h.refunded;spent+=h.spent;}
        TextRow(DungeonText.Format("walletResult",GameText.Arg("spent",spent),GameText.Arg("refund",refund),GameText.Arg("gold",gold),GameText.Arg("gems",gems)),70);
        var ui=new RosterUiElements(font,GetComponentInParent<Canvas>().rootCanvas);
        foreach(var h in report.heroes)
        {
            var block=ui.Stack("ReportHero_"+h.heroId,rows,false,12);ui.Plate(block,new Color(.025f,.05f,.075f));
            var identity=RosterUiElements.Rect("Identity",block);var row=identity.gameObject.AddComponent<TowerHeroSummaryRow>();row.Initialize(ui);
            row.Bind(TeamPreparationProjection.Find(save,h.heroId),h.name,DungeonText.Get(h.outcomeKey),h.rare?DungeonText.Get("rare"):"");
            var details=ui.Stack("ActualReturn",block);
            ui.Text("WalletResult",details,DungeonText.Format("walletResult",GameText.Arg("spent",h.spent),GameText.Arg("refund",h.refunded),GameText.Arg("gold",h.gold),GameText.Arg("gems",h.gems)),ui.FontSize-3);
            if(h.materialCount>0)ui.Text("Material",details,RankedMaterialRules.MaterialLabel(h.material)+" ×"+h.materialCount,ui.FontSize-2);
            if(h.information>0)ui.Text("Information",details,DungeonText.Format("information",GameText.Arg("floor",h.information)),ui.FontSize-2);
            if(h.experience>0)ui.Text("Experience",details,"XP +"+h.experience,ui.FontSize-2);
            if(h.innerDungeonCompleted)ui.Text("InnerDungeon",details,DungeonText.Get("adventFuture")+(string.IsNullOrEmpty(h.equipmentName)?"":"\n"+h.equipmentName),ui.FontSize-2);
            if(h.jewels>0)ui.Text("Jewels",details,GameText.Get("material.UncutJewel.name")+" ×"+h.jewels,ui.FontSize-2);
        }
    }
}
