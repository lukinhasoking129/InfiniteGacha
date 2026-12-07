using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    CombatHudView combatHud;
    public CombatHudView CombatHud=>combatHud;
    void BuildCombatHud(RectTransform root)
    {
        combatChoices.ResponsiveTargets=true;
        foreach(string name in new[]{"Heading","MissionHeaderPanel","HeadingAccent","TacticalIntelPanel","SquadStatusPanel","SquadHeading","Team","ObjectiveIntelPanel",
            "Result","MissionStatusPanel","Status","MissionActionDock","Pause","Retreat","Return","CameraMode","RotateCamera","PreviousCameraFocus","CameraFocus","NextCameraFocus","ControlMode","EnemyIdentity","IntelToggle"})
        {var t=root.Find(name);if(t!=null)t.gameObject.SetActive(false);}
        if(mobileControls!=null)foreach(Transform t in mobileControls.transform)if(t.gameObject!=mobileJoystick)t.gameObject.SetActive(false);
        combatHud=gameObject.AddComponent<CombatHudView>();combatHud.Initialize(root,controller,font,ShowVitals,ShowCombatOptions,ShowParticipants,ShowCombatCamera,ShowCombatTargets);
        BuildCombatEnding(root);
    }
    void RefreshCombatHud(MissionRun run,bool paused)
    {
        combatHud.ShowEnemyNames=showEnemyIdentity;combatHud.Refresh(run,paused,cameraFocusHeroId);
        bool terminal=run.phase!=MissionPhase.Active;
        combatHud.SetTacticalVisible(!terminal);resultText.gameObject.SetActive(false);
        RefreshCombatEnding(run);
        if(mobileJoystick!=null)
        {
            mobileJoystick.SetActive(!terminal&&!controller.AutomaticControl&&!paused&&!controller.IsReplayPlayback&&!TowerChoicePopup.BlocksInput);
            SummonResultsView.Stretch(mobileJoystick.transform as RectTransform,new Vector2(.025f,.06f),new Vector2(.17f,.26f));
        }
    }
    void ShowCombatOptions()
    {
        combatChoices.Open(CombatHudView.T("options"));combatChoices.Message(CombatHudView.T("timeContinues")+"\n"+GameText.Get("combat120.lossLegend"));
        combatChoices.Choice("Participants",CombatHudView.T("participants"),ShowParticipants);
        combatChoices.Choice("Camera",CombatHudView.T("cameraOptions"),ShowCombatCamera);
        combatChoices.Choice("Targets",CombatHudView.T("targets"),ShowCombatTargets);
        combatChoices.Choice("Objective",CombatHudView.T("objectiveDetails"),()=>{combatChoices.Open(CombatHudView.T("objectiveDetails"));combatChoices.Message(MissionObjectiveRules.Dossier(controller.Run)+"\n"+MissionObjectiveRules.EnemyIntel(controller.Run));});
        combatChoices.Choice("Preferences",CombatHudView.T("customize"),ShowCombatPreferences);
        combatChoices.Choice("Help",GameText.Get("living.help",GameText.Arg("guide",NexusLivingContent.Name)),()=>NexusCompanionUI.Instance?.ShowHelp());
        combatChoices.Choice("Settings",GameText.Get("living.settings"),()=>GetComponent<GachaUI>().StartupUI.OpenInGameSettings());
        var run=controller.Run;
        if(run!=null&&(controller.IsReplayPlayback||DailyDungeonRules.AllowsVoluntaryExit(run)||GameSaveService.Current.testMode))
            combatChoices.Choice("Exit",CombatHudView.T("exit"),controller.Retreat);
    }
    void ShowCombatCamera()
    {
        combatChoices.Open(CombatHudView.T("cameraOptions"));
        combatChoices.Message(CombatHudView.T("cameraIsNotControl"));
        combatChoices.Choice("Mode",CombatHudView.T("cameraMode"),controller.ToggleCameraMode);
        combatChoices.Choice("Rotate",CombatHudView.T("rotate"),controller.RotateCamera);
        combatChoices.Choice("ZoomIn",CombatHudView.T("zoomIn"),()=>ZoomCamera(1));
        combatChoices.Choice("ZoomOut",CombatHudView.T("zoomOut"),()=>ZoomCamera(-1));
        foreach(var unit in controller.Run.heroes){var id=unit.id;combatChoices.Choice("Focus"+id,unit.name,()=>SetCameraFocus(id),unit.hp>0&&!unit.dead&&TowerChallengeRules.IsDeployed(controller.Run,unit));}
        combatChoices.Choice("Identity",CombatHudView.T("enemyIdentity"),ToggleEnemyIdentity);
    }
    void ShowCombatTargets()
    {
        combatChoices.Open(CombatHudView.T("targets"));
        int index=0;foreach(var unit in controller.Run.enemies)
        {if(unit.hp<=0)continue;var id=unit.id;combatChoices.Choice("Target"+id,showEnemyIdentity?unit.name:CombatHudView.T("unidentified")+" · "+(++index),()=>controller.SelectTarget(id),!controller.IsReplayPlayback);}
    }
    void ShowCombatPreferences()
    {
        combatChoices.Open(CombatHudView.T("customize"));var p=combatHud.Preferences;
        combatChoices.Choice("Density",CombatHudView.T("details"),()=>{p.details=!p.details;combatHud.SavePreferences();});
        combatChoices.Choice("Size100",CombatHudView.T("sizeNormal"),()=>{p.size=100;combatHud.SavePreferences();});
        combatChoices.Choice("Size130",CombatHudView.T("sizeLarge"),()=>{p.size=130;combatHud.SavePreferences();});
        for(int slot=0;slot<4;slot++){int index=slot;combatChoices.Choice("Shortcut"+slot,CombatHudView.T("shortcut",GameText.Arg("slot",slot+1)),()=>ShowCombatShortcut(index));}
        combatChoices.Choice("Restore",CombatHudView.T("restore"),combatHud.RestorePreferences);
    }
    void ShowCombatShortcut(int slot)
    {
        combatChoices.Open(CombatHudView.T("shortcut",GameText.Arg("slot",slot+1)));
        for(int i=0;i<8;i++){int order=i;combatChoices.Choice("PickOrder"+i,GameText.LocalizeLiteral(MissionSimulation.OrderName((SquadOrder)i)),()=>{
            var p=combatHud.Preferences;int previous=p.shortcuts[slot],other=System.Array.IndexOf(p.shortcuts,order);if(other>=0)p.shortcuts[other]=previous;p.shortcuts[slot]=order;combatHud.SavePreferences();});}
    }
}
