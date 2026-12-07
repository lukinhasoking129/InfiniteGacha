using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatHudView
{
    public void Layout()
    {
        if(root==null)return;float w=root.rect.width,h=root.rect.height;if(w<10||h<10)return;
        lastSize=root.rect.size;lastFont=PlayerAccessibility.FontPercent;lastCanvasScale=root.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
        float fontScale=lastFont/100f,size=preferences.size/100f;
        ApplyCombatTextSizes(fontScale);
        float density=Screen.dpi>0?Mathf.Max(1,Screen.dpi/160f):1;
        int labelLines=GameText.Locale==GameText.PseudoLocale?3:2;
        float cell=Mathf.Max(50,34*fontScale+18,48*density/root.GetComponentInParent<Canvas>().rootCanvas.scaleFactor,labelLines*Mathf.Ceil(17*fontScale)*1.2f+14)*size*Mathf.Max(1,PlayerAccessibility.TouchButtonPercent/100f),pad=12,gap=6;
        float left=Mathf.Clamp(w*.18f,230,290),right=Mathf.Clamp(w*.29f,340,520);
        float pauseWidth=Mathf.Max(cell*1.4f,pause.GetComponentInChildren<Text>().preferredWidth+20),optionsWidth=Mathf.Max(cell*1.5f,modePlate.Find("Options").GetComponentInChildren<Text>().preferredWidth+20);
        bool stackedMode=right-pauseWidth-optionsWidth-32<120*fontScale;
        float top=cell+8+(stackedMode?30*fontScale:0);
        Place(target,10,0,w*.25f-20,1);float targetNumberHeight=25*fontScale;top=Mathf.Max(top,target.preferredHeight+targetNumberHeight+26);
        Place(objectivePlate,pad,pad,w*.37f,top);
        Place(objective,10,4,objectivePlate.rect.width-20,top-8);
        Place(targetPlate,w*.39f,pad,w*.25f,top);Place(target,10,3,targetPlate.rect.width-20,top-targetNumberHeight-21);Place(targetHealth,10,top-targetNumberHeight-2,targetPlate.rect.width-20,targetNumberHeight);
        Place(targetTrack,10,top-targetNumberHeight-15,targetPlate.rect.width-20,8);
        Place(modePlate,w-right-pad,pad,right,top);
        Place(mode,10,0,right-pauseWidth-optionsWidth-32,top);
        Place(pause,right-optionsWidth-pauseWidth-16,7,pauseWidth,cell);
        var optionsButton=modePlate.Find("Options");Place(optionsButton as RectTransform,right-optionsWidth-8,7,optionsWidth,cell);
        if(stackedMode)
        {
            Place(mode,10,0,right-20,30*fontScale);
            Place(pause,10,30*fontScale,(right-26)/2,cell);
            Place(optionsButton as RectTransform,16+(right-26)/2,30*fontScale,(right-26)/2,cell);
        }
        float orderStart=Mathf.Max(32*fontScale,orderLabel.preferredHeight+10),actionStart=Mathf.Max(36*fontScale,identity.preferredHeight+10);
        float commandsHeight=cell*2+Mathf.Max(orderStart,actionStart)+gap+10;
        float rowHeight=(preferences.details?86:70)*fontScale;
        float rosterHeight=Mathf.Min(h-commandsHeight-top-pad*4,5*(rowHeight+gap)+12);
        Place(roster,pad,top+pad*2,left,rosterHeight);
        float rosterY=0;foreach(var entry in rows){if(!entry.Value.root.gameObject.activeSelf)continue;
            float vitalsTop=30*fontScale+12;
            Place(entry.Value.state,8,vitalsTop,left-28,Mathf.Max(1,rowHeight-vitalsTop));
            float actualHeight=Mathf.Max(rowHeight,entry.Value.state.preferredHeight+vitalsTop+6);
            Place(entry.Value.root,6,rosterY,left-12,actualHeight);rosterY+=actualHeight+gap;
            Place(entry.Value.label,8,4,left-28,24*fontScale);Place(entry.Value.health.transform.parent as RectTransform,8,30*fontScale,left-28,7);
            LayoutRowReadability(entry.Value,fontScale,left-12,actualHeight);
            Place(entry.Value.state,8,vitalsTop,left-28,actualHeight-vitalsTop);}
        Place(rosterContent,0,0,left,rosterY);
        float commandsWidth=touch?w*.59f:w-right-pad*3;
        Place(commands,touch?w*.205f:pad,h-commandsHeight-pad,commandsWidth,commandsHeight);
        Place(orderLabel,10,3,commandsWidth-20,orderStart-6);
        float feedbackHeight=Mathf.Max(25*fontScale,feedback.preferredHeight+4);
        Place(feedback,10,-feedbackHeight-4,commandsWidth-20,feedbackHeight);
        float bw=(commandsWidth-20-gap*3)/4;
        for(int i=0;i<8;i++)
        {
            int shortcut=System.Array.IndexOf(preferences.shortcuts,i);
            bool quick=!touch;
            orderButtons[i].transform.SetParent(quick?commands:palette,false);
            int slot=touch&&quick?shortcut:i;
            if(quick)Place(orderButtons[i],10+(slot%4)*(bw+gap),orderStart+(slot/4)*(cell+gap),bw,cell);
        }
        allOrders.gameObject.SetActive(touch);
        if(touch){Place(allOrders,10,orderStart+cell+gap,commandsWidth-20,cell);
            for(int i=0;i<4;i++)Place(quickButtons[i],10+i*(bw+gap),orderStart,bw,cell);}
        float paletteWidth=Mathf.Min(w*.66f,900),pbw=(paletteWidth-20-gap*3)/4;
        Place(palette,(w-paletteWidth)/2,h-commandsHeight-cell*2-30,paletteWidth,cell*2+20);
        for(int i=0;i<8;i++)if(orderButtons[i].transform.parent==palette)
            Place(orderButtons[i],10+(i%4)*(pbw+gap),10+(i/4)*(cell+gap),pbw,cell);
        Place(actions,w-right-pad,h-commandsHeight-pad,right,commandsHeight);
        Place(identity,10,3,right-20,actionStart-6);
        float abw=(right-26)/2;
        Place(attack,10,actionStart,abw,cell);Place(skill,16+abw,actionStart,abw,cell);
        Place(automatic,10,actionStart+6+cell,abw,cell);Place(formationToggle,16+abw,actionStart+6+cell,abw,cell);
        float formationHeight=Mathf.Max(25*fontScale,formationLabel.preferredHeight+4);
        Place(formationLabel,10,-formationHeight-4,right-20,formationHeight);
        if(touch)
        {
            float aw=w*.18f,ah=cell*4+actionStart+formationHeight+20;
            Place(actions,w*.81f,h-ah-pad,aw,ah);Place(identity,6,0,aw-12,actionStart-6);
            Place(attack,6,actionStart,aw-12,cell);Place(skill,6,actionStart+4+cell,aw-12,cell);
            Place(automatic,6,actionStart+8+cell*2,aw-12,cell);Place(formationToggle,6,actionStart+12+cell*3,aw-12,cell);
            Place(formationLabel,6,ah-formationHeight,aw-12,formationHeight);
        }
        Place(formations,w-right-pad,h-commandsHeight-cell*4-50,right,cell*4+30);
        for(int i=0;i<4;i++)Place(formationButtons[i],10,10+i*(cell+4),right-20,cell);
        Place(critical,pad+left+10,top+pad*2,w-left-right-pad*4,64*fontScale);
        LayoutQuickInspection(w,h,fontScale,top,left);
        foreach(var button in orderButtons)LayoutOrderGraphics(button,fontScale);
        if(touch)foreach(var button in quickButtons)LayoutOrderGraphics(button,fontScale);
        palette.SetAsLastSibling();formations.SetAsLastSibling();
    }
    void ApplyCombatTextSizes(float fontScale)
    {
        foreach(var t in root.GetComponentsInChildren<Text>(true))
        {
            int baseSize=t==quickName?22:t==quickState?18:t==quickWarning||t==feedback||t==identity||t==formationLabel||t.name=="Vitals"?15:t==objective||t==orderLabel||t==critical?18:17;
            t.fontSize=Mathf.RoundToInt(baseSize*fontScale);t.resizeTextForBestFit=false;
        }
    }
    public void Refresh(MissionRun value,bool isPaused,string cameraFocus)
    {
        run=value;paused=isPaused;focusId=cameraFocus;replay=controller.IsReplayPlayback;if(run==null)return;
        bool active=run.phase==MissionPhase.Active&&!run.choosingRoute&&!run.awaitingRoomChoice;
        if(lastSize!=root.rect.size||lastFont!=PlayerAccessibility.FontPercent||!Mathf.Approximately(lastCanvasScale,root.GetComponentInParent<Canvas>().rootCanvas.scaleFactor))Layout();
        int signature=(int)run.order+(int)run.formation*16+(paused?128:0)+(replay?256:0)+(controller.AutomaticControl?512:0)+(active?1024:0)+GameSaveService.Current.tacticsResearchLevel*2048;
        if(signature!=lastDiscreteSignature)
        {
        lastDiscreteSignature=signature;
        Set(mode,T(replay?"replay":paused?"paused":controller.AutomaticControl?"auto":"manual")+(replay&&paused?" · "+T("paused"):""));
        Set(pause.GetComponentInChildren<Text>(),T(paused?"resume":"pause"));pause.interactable=active;
        Set(orderLabel,T("currentOrder",GameText.Arg("order",OrderLabel(run.order))));
        for(int i=0;i<8;i++)
        {
            string block=CombatHudState.OrderBlock(GameSaveService.Current,run,replay,(SquadOrder)i);
            // Locked entries stay touchable to explain the reason; execution is revalidated.
            Set(orderButtons[i].GetComponentInChildren<Text>(),OrderLabel((SquadOrder)i));StyleOrder(orderButtons[i],i,block!=null,run.order==(SquadOrder)i);
            orderButtons[i].GetComponent<Image>().color=run.order==(SquadOrder)i?new Color(.12f,.31f,.36f,.97f):block==null?Normal:new Color(.10f,.12f,.14f,.96f);
        }
        if(touch)for(int i=0;i<4;i++)
        {
            var source=orderButtons[preferences.shortcuts[i]];
            Set(quickButtons[i].GetComponentInChildren<Text>(),source.GetComponentInChildren<Text>().text);
            quickButtons[i].GetComponent<Image>().color=source.GetComponent<Image>().color;
            StyleOrder(quickButtons[i],preferences.shortcuts[i],CombatHudState.OrderBlock(GameSaveService.Current,run,replay,(SquadOrder)preferences.shortcuts[i])!=null,run.order==(SquadOrder)preferences.shortcuts[i]);
        }
        for(int i=0;i<4;i++)Set(formationButtons[i].GetComponentInChildren<Text>(),(run.formation==(SquadFormation)i?"✓ ":"")+GameText.LocalizeLiteral(MissionSimulation.FormationName((SquadFormation)i))+
            (CombatHudState.FormationBlock(GameSaveService.Current,run,replay,(SquadFormation)i)==null?"":" · "+T("locked")));
        Set(formationLabel,T("currentFormation",GameText.Arg("formation",GameText.LocalizeLiteral(MissionSimulation.FormationName(run.formation)))));
        Set(automatic.GetComponentInChildren<Text>(),T(controller.AutomaticControl?"useManual":"useAuto"));automatic.interactable=active&&!replay;
        }
        var controlled=MissionSimulation.Controlled(run);
        bool actionsReady=active&&!paused&&!controller.AutomaticControl&&!replay&&!TowerChoicePopup.BlocksInput&&!NexusCompanionUI.BlocksWorldInput;
        attack.interactable=actionsReady&&controlled!=null;
        float cost=controlled!=null&&controlled.abilityResource==SkillResourceType.Mana?Mathf.Max(1,controlled.abilityManaCost):0;
        skill.interactable=actionsReady&&controlled!=null&&controlled.hasAbility&&controlled.skillCooldown<=0&&controlled.mana>=cost&&controlled.energy>=10;
        if(Time.unscaledTime>=feedbackUntil&&!string.IsNullOrEmpty(feedback.text))Set(feedback,"");
        RefreshImmediateHealth();
        if(Time.unscaledTime<nextVitals)return;nextVitals=Time.unscaledTime+.1f;
        RefreshQuickInspection();
        Set(identity,T(controller.AutomaticControl?"aiControls":"controls",GameText.Arg("name",controlled?.name??"—")));
        Set(skill.GetComponentInChildren<Text>(),controlled==null||!controlled.hasAbility?T("noSkill"):GameText.LocalizeLiteral(controlled.abilityName)+"\n"+(controlled.skillCooldown>0?
            T("cooldown",GameText.Arg("seconds",controlled.skillCooldown.ToString("0.0"))):controlled.mana<cost?T("noMana"):controlled.energy<10?T("noEnergy"):
            T("skillCost",GameText.Arg("mana",cost),GameText.Arg("energy",10))));
        Set(objective,CombatHudState.ObjectiveStatus(run));
        CombatUnit urgent=null;bool changed=false;
        foreach(var unit in run.heroes)
        {
            if(!rows.TryGetValue(unit.id,out var row))
            {
                row=new Row();row.root=Plate("Participant"+unit.id,rosterContent);row.label=Caption("Name",row.root,17);row.state=Caption("Vitals",row.root,15);
                var bar=Plate("HP",row.root);row.health=Plate("Fill",bar).GetComponent<Image>();row.health.color=new Color(.43f,.78f,.62f);
                row.health.rectTransform.anchorMin=Vector2.zero;row.health.rectTransform.anchorMax=Vector2.one;row.readout=new CombatHealthReadout(row.health);
                BuildRowReadability(row);
                var id=unit.id;row.button=row.root.gameObject.AddComponent<Button>();row.button.onClick.AddListener(()=>ShowQuickParticipant(id));rows.Add(id,row);changed=true;
            }
            bool deployed=TowerChallengeRules.IsDeployed(run,unit);
            string condition=CombatHudState.Condition(unit);
            if(urgent==null&&deployed&&(unit.nearDeath||unit.bleeding||unit.refusalTime>0))urgent=unit;
        }
        foreach(var entry in rows)entry.Value.root.gameObject.SetActive(run.heroes.Exists(u=>u.id==entry.Key));
        Set(critical,urgent==null||urgent.nearDeath&&MortalityRules.Enabled(run)?"":urgent.name+" · "+T(CombatHudState.Condition(urgent))+(urgent.nearDeath?" · "+Mathf.CeilToInt(urgent.bleedOutTime)+"s":""));
        if(changed)Layout();
        RefreshImmediateHealth();
    }
}
