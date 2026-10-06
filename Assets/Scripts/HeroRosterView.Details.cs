using UnityEngine;
using UnityEngine.UI;

public sealed partial class HeroRosterView
{
    PreviewRenderer.PreviewHandle liveModel;
    RawImage selectedPortrait;
    RectTransform drawerRows;
    void ClearChildren(Transform root)
    { foreach(Transform child in root){child.gameObject.SetActive(false);Destroy(child.gameObject);} }
    void RefreshSummary()
    {
        if(summaryRows==null)return;
        bool restoreModel=liveModel!=null;
        ReleaseModel();selectedPortrait=null;ClearChildren(summaryRows);
        if(drawerRows!=null)
        {
            var drawerScroll=drawerRows.GetComponentInParent<ScrollRect>();
            float offset=drawerRows.anchoredPosition.y;
            ClearChildren(drawerRows);RenderSummary(drawerRows);
            ui.Button("CloseHeroSummary",drawerRows,T("close"),CloseDrawer);
            Canvas.ForceUpdateCanvases();
            drawerRows.anchoredPosition=new Vector2(0,Mathf.Clamp(offset,0,Mathf.Max(0,drawerRows.rect.height-drawerScroll.viewport.rect.height)));
        }
        else if(!drawer)RenderSummary(summaryRows);
        if(restoreModel && selected!=null && selectedPortrait!=null)ToggleModel();
    }
    Text SummaryText(Transform parent,string name,string text,bool heading=false)
    {
        var value=ui.Text(name,parent,text,heading ? ui.FontSize+3 : ui.FontSize,heading);
        var e=value.GetComponent<LayoutElement>();e.preferredHeight=-1;e.minHeight=32;
        return value;
    }
    void RenderSummary(Transform parent)
    {
        if(selected==null){SummaryText(parent,"SelectHint",T("selectHint"));return;}
        var hero=selected;
        SummaryText(parent,"SelectedName",hero.displayName,true);
        var portraitRoot=RosterUiElements.Rect("SelectedPortrait",parent);RosterUiElements.Size(portraitRoot,220);
        selectedPortrait=RosterUiElements.Rect("PortraitImage",portraitRoot).gameObject.AddComponent<RawImage>();selectedPortrait.raycastTarget=false;
        RosterUiElements.Stretch(selectedPortrait.rectTransform);var aspect=selectedPortrait.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        selectedPortrait.texture=HeroCardPortraitService.LoadCurrent(hero);
        selectedPortrait.color=selectedPortrait.texture==null ? new Color(.16f,.21f,.29f) : Color.white;
        ui.Button("FlipSelectedHero",parent,T("view3D"),ToggleModel);
        SummaryText(parent,"Identity",T("identity",GameText.Arg("race",GameText.Get("roster68.race."+hero.race)),GameText.Arg("class",GameText.LocalizeLiteral(HeroRosterQuery.Class(hero))),GameText.Arg("stars",hero.starGrade),GameText.Arg("level",hero.level)));
        SummaryText(parent,"Membership",TeamLabel(query.Team(hero))+(query.Team(hero)>=0 ? "\n"+GameText.Get("roster68.duty."+hero.squadDuty) : ""));
        ui.Button("SelectActiveRosterTeam",parent,T("selectTeam",GameText.Arg("number",party.ActiveTeamIndex+1)),()=>
        {
            var teams=new System.Collections.Generic.List<Choice>();
            for(int i=0;i<PartyManager.TeamCount;i++)teams.Add(new Choice(i,TeamLabel(i)));
            OpenChoice(T("teamFilter"),teams,value=>{party.SwitchTeam(value,out string result);SetMessage(result);RefreshData();},null);
        });
        // Existing attribute helpers migrate legacy fields. Run only on an isolated copy.
        var projected=JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
        SummaryText(parent,"Attributes",T("attributes",GameText.Arg("strength",HeroIdentityRules.TotalStrength(projected)),GameText.Arg("intelligence",HeroIdentityRules.TotalIntelligence(projected)),GameText.Arg("resistance",HeroIdentityRules.TotalResistance(projected)),GameText.Arg("agility",HeroIdentityRules.TotalAgility(projected))));
        SummaryText(parent,"Equipment",T("equipment",GameText.Arg("weapon",ItemName(string.IsNullOrEmpty(hero.equippedMainHandId) ? hero.equippedWeaponId : hero.equippedMainHandId)),GameText.Arg("armor",ItemName(hero.equippedArmorId))));
        SummaryText(parent,"Condition",T("conditionSummary",GameText.Arg("hp",hero.currentHealth),GameText.Arg("max",hero.maxHealth),GameText.Arg("fatigue",hero.fatigue),GameText.Arg("stress",hero.stress),GameText.Arg("state",GameText.LocalizeLiteral(MentalStateRules.StateName(hero.mentalState)))));
        if(hero.deploymentRefusalActive)
        {
            SummaryText(parent,"DeploymentDemandWarning",HeroDemandText.Full(GameSaveService.Current,hero));
            ui.Button("DemandHelp",parent,GameText.Get("demand66.help"),()=>{CloseDrawer();demand?.Invoke(hero);});
        }
        ui.Button("OpenFullHeroDetails",parent,T("details"),()=>{ReleaseModel();CloseDrawer();details(hero);});
        SummaryText(parent,"DetailsHint",T("detailsHint"));
        ui.Button("Favorite",parent,T(hero.isFavorite ? "unfavorite" : "favorite"),()=>favorite(hero.instanceId));
        int team=query.Team(hero);
        if(team>=0 && team!=party.ActiveTeamIndex)
            ui.Button("SelectHeroTeam",parent,T("selectTeam",GameText.Arg("number",team+1)),()=>{party.SwitchTeam(team,out string result);SetMessage(result);RefreshSummary();});
        else
        {
            ui.Button("ToggleParty",parent,T(team<0 ? "addTeam" : "removeTeam",GameText.Arg("number",party.ActiveTeamIndex+1)),()=>toggleMember(hero.instanceId));
            if(team>=0)
            {
                ui.Button("SetHeroDuty",parent,T("changeDuty"),()=>OpenChoice(T("changeDuty"),DutyOptions(false),value=>{party.SetDuty(hero.instanceId,(HeroSquadDuty)value,out string result);SetMessage(result);RefreshData();},null));
                var leader=ui.Button("MakeHeroLeader",parent,T(party.MemberAt(0)==hero ? "isLeader" : "makeLeader"),()=>{party.MakeLeader(hero.instanceId,out string result);SetMessage(result);});
                leader.interactable=party.MemberAt(0)!=hero;
                ui.Button("LeaderSuggestion",parent,T("suggestion"),()=>{CloseDrawer();leaderSuggestion();});
            }
        }
        SummaryText(parent,"ActiveTeamHint",T("activeTeamHint",GameText.Arg("number",party.ActiveTeamIndex+1)));
    }
    string ItemName(string id)
    {
        var item=GameSaveService.Current.equipmentInventory.Find(e=>e!=null && e.instanceId==id);
        return item==null ? T("none") : GameText.LocalizeLiteral(item.displayName);
    }
    void ToggleModel()
    {
        if(selected==null || selectedPortrait==null)return;
        if(liveModel!=null)
        { ReleaseModel(); selectedPortrait.texture=HeroCardPortraitService.LoadCurrent(selected);selectedPortrait.color=selectedPortrait.texture==null ? new Color(.16f,.21f,.29f) : Color.white;return; }
        if(PreviewRenderer.Instance==null || SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null){SetMessage(T("modelUnavailable"));return;}
        liveModel=PreviewRenderer.Instance.CreateHeroPreview(selected,selectedPortrait,512,1);
    }
    void ReleaseModel()
    {
        if(liveModel==null)return;
        PreviewRenderer.Instance?.ReleasePreview(liveModel);liveModel=null;
        if(selectedPortrait!=null && selected!=null)
        {selectedPortrait.texture=HeroCardPortraitService.LoadCurrent(selected);selectedPortrait.color=selectedPortrait.texture==null ? new Color(.16f,.21f,.29f) : Color.white;}
    }
    void OpenDrawer()
    {
        CloseDrawer();drawerRows=CreateModal("SelectedHeroDrawer",T("selected"),out drawerRoot);
        RenderSummary(drawerRows);ui.Button("CloseHeroSummary",drawerRows,T("close"),CloseDrawer);
    }
    void CloseDrawer()
    { ReleaseModel();drawerRows=null;if(drawerRoot!=null){selectedPortrait=null;drawerRoot.SetActive(false);Destroy(drawerRoot);drawerRoot=null;} }
}
