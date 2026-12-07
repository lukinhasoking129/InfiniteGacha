using UnityEngine;
using UnityEngine.UI;

public sealed partial class MissionReturnSummaryView
{
    bool detailedReturn;Text creditLabel;Button returnDetailToggle;
    void BuildReturnControls(Transform panel)
    {
        var ui=new RosterUiElements(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),GetComponentInParent<Canvas>().rootCanvas);
        var controls=ui.Stack("ReceiptControls",panel,true);ui.RowSize(controls);
        creditLabel=ui.Text("AlreadyCredited",controls,TowerMissionView.T("paidRewards"),ui.FontSize-2);creditLabel.color=new Color(.58f,.81f,.76f);RosterUiElements.Size(creditLabel.transform,-1,-1,2);
        returnDetailToggle=ui.Button("ResultDetailLevel",controls,CombatHudView.T("showSkillDescriptions"),()=>
        {detailedReturn=!detailedReturn;if(!GameSaveService.WriteProtected){var preference=TowerPresentationPreferences.Read(GameSaveService.Current);preference.detailedResult=detailedReturn;GameSaveService.Current.towerPresentation=preference;GameSaveService.Save();}Refresh();},380);
    }
    void RefreshReturnControls()
    {
        creditLabel.text=TowerMissionView.T("paidRewards");returnDetailToggle.GetComponentInChildren<Text>().text=CombatHudView.T(detailedReturn?"hideSkillDescriptions":"showSkillDescriptions");
        creditLabel.fontSize=Mathf.RoundToInt(19*PlayerAccessibility.FontPercent/100f);returnDetailToggle.GetComponentInChildren<Text>().fontSize=Mathf.RoundToInt(21*PlayerAccessibility.FontPercent/100f);
    }
    void AddHeroInspection(Transform block,string id,bool died)
    {
        if(died){Label("MemorialHint",block,TowerMissionView.T("memorialAccess"),18);return;}
        var live=TeamPreparationProjection.Find(GameSaveService.Current,id);if(live==null)return;
        var ui=new RosterUiElements(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),GetComponentInParent<Canvas>().rootCanvas);
        ui.Button("HeroDetails",block,TowerMissionView.T("heroDetails"),()=>
        {var h=TeamPreparationProjection.Find(GameSaveService.Current,id);if(h!=null)HeroPreviewPanel.Instance?.ShowReadOnly(h);});
    }
    void AddConditionChanges(Transform block,MissionHeroChange hero)
    {
        if(!hero.conditionCaptured)return;
        Condition(block,"health",hero.oldHealth,hero.newHealth);
        Condition(block,"fatigueLabel",hero.oldFatigue,hero.newFatigue);
        Condition(block,"stressLabel",hero.oldStress,hero.newStress);
        Condition(block,"traumaLabel",hero.oldTrauma,hero.newTrauma);
        if(hero.oldMental!=hero.newMental)Label("MentalChange",block,TowerMissionView.T("conditionChanged",GameText.Arg("condition",TowerMissionView.T("mental")),
            GameText.Arg("before",GameText.LocalizeLiteral(MentalStateRules.StateName(hero.oldMental))),GameText.Arg("after",GameText.LocalizeLiteral(MentalStateRules.StateName(hero.newMental)))),20);
        if(hero.oldInjury!=hero.newInjury)Label("InjuryChange",block,TowerMissionView.T("conditionChanged",GameText.Arg("condition",TowerMissionView.T("injury")),
            GameText.Arg("before",GameText.LocalizeLiteral(NexusRules.InjuryName(hero.oldInjury))),GameText.Arg("after",GameText.LocalizeLiteral(NexusRules.InjuryName(hero.newInjury)))),20);
    }
    void Condition(Transform block,string key,int before,int after)
    {if(before!=after)Label("ConditionChange",block,TowerMissionView.T("conditionChanged",GameText.Arg("condition",TowerMissionView.T(key)),GameText.Arg("before",before),GameText.Arg("after",after)),20);}
}
