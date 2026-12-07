using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    TowerChoicePopup combatChoices;Button ordersDirect,vitalsDirect;
    void BuildTowerHudRemake(RectTransform root)
    {
        root.gameObject.AddComponent<SummonUiScope>();
        combatChoices=gameObject.AddComponent<TowerChoicePopup>();combatChoices.Initialize(root.GetComponentInParent<Canvas>().rootCanvas,font);
        var widgets=new RosterUiElements(font,root.GetComponentInParent<Canvas>().rootCanvas);
        var dock=widgets.Stack("MissionActionDock",root,true,8);
        dock.anchorMin=new Vector2(.018f,0);dock.anchorMax=new Vector2(.77f,0);dock.offsetMin=new Vector2(0,10);dock.offsetMax=new Vector2(0,widgets.Target+26);
        dock.gameObject.AddComponent<Image>().color=new Color(.016f,.029f,.047f,.97f);
        if(GameInput.TouchMode)
        {
            dock.anchorMax=new Vector2(.98f,0);
            foreach(string id in new[]{"MobileOrderPrevious","MobileFormation","MobileOrderNext"})
            {var old=mobileControls.transform.Find(id);if(old!=null)old.gameObject.SetActive(false);}
            formationButton.gameObject.SetActive(true);
        }
        foreach(var b in new[]{attackButton,skillButton,formationButton})
        {
            b.transform.SetParent(dock,false);RosterUiElements.Size(b.transform,widgets.Target,-1,1);
            var label=b.GetComponentInChildren<Text>();label.resizeTextForBestFit=false;label.fontSize=widgets.FontSize-2;
            b.GetComponent<Image>().color=new Color(.038f,.068f,.097f,1);
        }
        ordersDirect=widgets.Button("ChooseOrder",dock,TowerMissionView.T("orders"),ShowOrders);
        vitalsDirect=widgets.Button("InspectParticipants",dock,TowerMissionView.T("participants"),ShowParticipants);
        formationButton.onClick.RemoveAllListeners();formationButton.onClick.AddListener(ShowFormations);
        foreach(var b in orderButtons)b.gameObject.SetActive(false);
        foreach(string id in new[]{"CommandDockPanel","CombatControlsPanel","Controls","SkillHint"})
        {var obsolete=root.Find(id);if(obsolete!=null)obsolete.gameObject.SetActive(false);}
        // Briefing text scrolls rather than shrinking to 11px. The same objective
        // and Enter command remain authoritative; no preview simulation is run.
        UiPopupLayer.Install(briefingPanel);
        briefingPanel.AddComponent<TowerModalInputShield>();
        if(mobileIntelPanel!=null){UiPopupLayer.Install(mobileIntelPanel);mobileIntelPanel.AddComponent<TowerModalInputShield>();}
        var viewport=RosterUiElements.Rect("BriefingScroll",briefingPanel.transform);
        viewport.anchorMin=new Vector2(.08f,.23f);viewport.anchorMax=new Vector2(.92f,.81f);viewport.offsetMin=viewport.offsetMax=Vector2.zero;
        viewport.gameObject.AddComponent<Image>().color=Color.clear;viewport.gameObject.AddComponent<RectMask2D>();
        var content=widgets.Stack("BriefingContent",viewport,false);content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);
        content.offsetMin=content.offsetMax=Vector2.zero;content.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        briefingText.transform.SetParent(content,false);RosterUiElements.Size(briefingText.transform);
        briefingText.resizeTextForBestFit=false;briefingText.fontSize=widgets.FontSize;briefingText.verticalOverflow=VerticalWrapMode.Overflow;
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;scroll.content=content;
    }
    void ShowOrders()
    {
        var run=controller.Run;if(run==null||controller.IsReplayPlayback||run.phase!=MissionPhase.Active)return;
        combatChoices.Open(TowerMissionView.T("orders"));
        foreach(SquadOrder order in Enum.GetValues(typeof(SquadOrder)))
        {
            var selected=order;bool available=TacticsResearchRules.IsOrderUnlocked(GameSaveService.Current,order)&&
                (order!=SquadOrder.Retreat||DailyDungeonRules.AllowsVoluntaryExit(run));
            combatChoices.Choice("Order"+(int)order,GameText.LocalizeLiteral(MissionSimulation.OrderName(order)),()=>controller.SetOrder(selected),available);
        }
    }
    void ShowFormations()
    {
        var run=controller.Run;if(run==null||controller.IsReplayPlayback||run.phase!=MissionPhase.Active)return;
        combatChoices.Open(TowerMissionView.T("formations"));
        foreach(SquadFormation formation in Enum.GetValues(typeof(SquadFormation)))
        {var selected=formation;combatChoices.Choice("Formation"+(int)formation,GameText.LocalizeLiteral(MissionSimulation.FormationName(formation)),
            ()=>controller.SelectFormation(selected),TacticsResearchRules.IsFormationUnlocked(GameSaveService.Current,formation));}
    }
    void ShowParticipants()
    {
        var run=controller.Run;if(run==null)return;combatChoices.Open(TowerMissionView.T("participants"));
        foreach(var unit in run.heroes)
        {var id=unit.id;combatChoices.Choice("Vital"+id,unit.name+" · HP "+unit.hp+"/"+unit.maxHp,()=>ShowVitals(id));}
    }
    void ShowVitals(string id)
    {
        var unit=controller.Run?.heroes?.Find(h=>h!=null&&h.id==id);if(unit==null)return;
        combatChoices.Open(unit.name);
        combatChoices.Message(TowerMissionView.T("vitals",GameText.Arg("hp",unit.hp),GameText.Arg("max",unit.maxHp),GameText.Arg("mana",(int)unit.mana),
            GameText.Arg("energy",(int)unit.energy),GameText.Arg("sanity",(int)unit.sanity)));
        combatChoices.Message(unit.dead?GameText.Get("combat.vitals.dead"):unit.nearDeath?TowerMissionView.T("nearDeath",GameText.Arg("seconds",(int)Math.Ceiling(unit.bleedOutTime))):
            unit.bleeding?GameText.Get("combat.vitals.bleeding"):GameText.LocalizeLiteral(MentalStateRules.StateName(unit.mentalState)));
        if(unit.combatInjury!=CombatInjury.None)combatChoices.Message(GameText.LocalizeLiteral(MissionSimulation.CombatInjuryName(unit.combatInjury)));
        combatChoices.Choice("CameraFocus",TowerMissionView.T("cameraFocus"),()=>SetCameraFocus(id),!unit.dead&&unit.hp>0&&TowerChallengeRules.IsDeployed(controller.Run,unit));
    }
    void RefreshTowerHudRemake(MissionRun run)
    {
        if(ordersDirect==null)return;
        ordersDirect.interactable=run.phase==MissionPhase.Active&&!controller.IsReplayPlayback;
        ordersDirect.GetComponentInChildren<Text>().text=TowerMissionView.T("orders")+"\n"+GameText.LocalizeLiteral(MissionSimulation.OrderName(run.order));
        vitalsDirect.GetComponentInChildren<Text>().text=TowerMissionView.T("participants");
    }
}
