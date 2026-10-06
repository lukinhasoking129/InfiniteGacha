using UnityEngine;
using UnityEngine.UI;

public sealed partial class HeroRosterView
{
    PreviewRenderer.PreviewHandle liveModel;
    RawImage selectedPortrait;
    RectTransform drawerRows;
    bool managementOpen;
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
        var identityRow=ui.Stack("SelectedIdentityRow",parent,true);RosterUiElements.Size(identityRow,Mathf.Max(124,ui.FontSize*5.5f));
        identityRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var portraitRoot=RosterUiElements.Rect("SelectedPortrait",identityRow);RosterUiElements.Size(portraitRoot,-1,110);
        selectedPortrait=RosterUiElements.Rect("PortraitImage",portraitRoot).gameObject.AddComponent<RawImage>();selectedPortrait.raycastTarget=false;
        RosterUiElements.Stretch(selectedPortrait.rectTransform);var aspect=selectedPortrait.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        selectedPortrait.texture=HeroCardPortraitService.LoadCurrent(hero);
        selectedPortrait.color=selectedPortrait.texture==null ? new Color(.16f,.21f,.29f) : Color.white;
        var identity=SummaryText(identityRow,"Identity",T("identity",GameText.Arg("race",GameText.Get("roster68.race."+hero.race)),GameText.Arg("class",GameText.LocalizeLiteral(HeroRosterQuery.Class(hero))),GameText.Arg("stars",hero.starGrade),GameText.Arg("level",hero.level)));
        RosterUiElements.Size(identity.transform,-1,0,1);identity.alignment=TextAnchor.MiddleLeft;
        var primary=ui.Stack("HeroPrimaryActions",parent,true);ui.RowSize(primary);
        ui.Button("FlipSelectedHero",primary,T("view3DShort"),ToggleModel);
        var sheet=ui.Button("OpenFullHeroDetails",primary,T("detailsShort"),()=>{ReleaseModel();CloseDrawer();details(hero);});
        sheet.GetComponent<Image>().color=new Color(.12f,.26f,.34f);
        SummaryText(parent,"Membership",TeamLabel(query.Team(hero))+(query.Team(hero)>=0 ? "\n"+GameText.Get("roster68.duty."+hero.squadDuty) : ""));
        // Existing attribute helpers migrate legacy fields. Run only on an isolated copy.
        var projected=JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
        RenderAttributeTiles(parent,projected);
        SummaryText(parent,"EquipmentHeading",T("equipmentHeading"),true);
        SummaryText(parent,"Equipment",T("equipment",GameText.Arg("weapon",ItemName(string.IsNullOrEmpty(hero.equippedMainHandId) ? hero.equippedWeaponId : hero.equippedMainHandId)),GameText.Arg("armor",ItemName(hero.equippedArmorId))));
        SummaryText(parent,"Condition",T("conditionSummary",GameText.Arg("hp",hero.currentHealth),GameText.Arg("max",hero.maxHealth),GameText.Arg("fatigue",hero.fatigue),GameText.Arg("stress",hero.stress),GameText.Arg("state",GameText.LocalizeLiteral(MentalStateRules.StateName(hero.mentalState)))));
        if(hero.deploymentRefusalActive)
        {
            SummaryText(parent,"DeploymentDemandWarning",HeroDemandText.Full(GameSaveService.Current,hero));
            ui.Button("DemandHelp",parent,GameText.Get("demand66.help"),()=>{CloseDrawer();demand?.Invoke(hero);});
        }
        ui.Button("ManageSelectedHero",parent,T(managementOpen ? "hideActions" : "manage"),()=>{managementOpen=!managementOpen;RefreshSummary();});
        var actions=ui.Stack("HeroManagementActions",parent);actions.gameObject.SetActive(managementOpen);
        RenderManagement(actions,hero);
    }
    public void EnsureManagementActions(){if(!managementOpen){managementOpen=true;RefreshSummary();}}
    void RenderManagement(Transform parent,HeroInstance hero)
    {
        ui.Button("SelectActiveRosterTeam",parent,T("selectTeam",GameText.Arg("number",party.ActiveTeamIndex+1)),()=>
        {
            var teams=new System.Collections.Generic.List<Choice>();
            for(int i=0;i<PartyManager.TeamCount;i++)teams.Add(new Choice(i,TeamLabel(i)));
            OpenChoice(T("teamFilter"),teams,value=>{party.SwitchTeam(value,out string result);SetMessage(result);RefreshData();},null);
        });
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
    void RenderAttributeTiles(Transform parent,HeroInstance hero)
    {
        var row=ui.Stack("AttributeTiles",parent,true);var rowSize=RosterUiElements.Size(row);rowSize.minHeight=Mathf.Max(68,ui.FontSize*3.3f);
        var keys=new[]{"strength","intelligence","resistance","agility"};
        var values=new[]{HeroIdentityRules.TotalStrength(hero),HeroIdentityRules.TotalIntelligence(hero),HeroIdentityRules.TotalResistance(hero),HeroIdentityRules.TotalAgility(hero)};
        for(int i=0;i<keys.Length;i++)
        {
            var tile=ui.Stack("Attribute_"+keys[i],row,false,4);RosterUiElements.Size(tile,-1,0,1);tile.GetComponent<VerticalLayoutGroup>().spacing=0;
            ui.Plate(tile,new Color(.065f,.08f,.11f));
            var label=ui.Text("AttributeLabel",tile,T("attribute."+keys[i]),ui.FontSize-2);label.alignment=TextAnchor.MiddleCenter;
            var labelSize=RosterUiElements.Size(label.transform);labelSize.minHeight=ui.FontSize*1.3f;
            var number=ui.Text("AttributeValue",tile,values[i].ToString(),ui.FontSize+3,true);number.alignment=TextAnchor.MiddleCenter;RosterUiElements.Size(number.transform,ui.FontSize*1.6f);
        }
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
