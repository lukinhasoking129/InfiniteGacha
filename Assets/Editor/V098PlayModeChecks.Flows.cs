using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static partial class V098PlayModeChecks
{
    static Button Named(string name) => GameObject.Find(name)?.GetComponent<Button>();
    static void Click(string name, int pointer = -1) => Click(Named(name),pointer);
    static void Click(Button b, int pointer = -1)
    {
        string name=b==null?"absent":b.name; Check(b != null && b.interactable && b.gameObject.activeInHierarchy, "Missing/disabled " + name);
        Canvas.ForceUpdateCanvases();
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left };
        if (SessionState.GetBool(Graphics,false))
        {
            var scroll=b.GetComponentInParent<ScrollRect>();
            if(scroll != null)
            {
                var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,b.transform);
                float delta=bounds.min.y<scroll.viewport.rect.yMin ? scroll.viewport.rect.yMin-bounds.min.y+4 : bounds.max.y>scroll.viewport.rect.yMax ? scroll.viewport.rect.yMax-bounds.max.y-4 : 0;
                var position=scroll.content.anchoredPosition;position.y=Mathf.Clamp(position.y+delta,0,Mathf.Max(0,scroll.content.rect.height-scroll.viewport.rect.height));scroll.content.anchoredPosition=position;scroll.velocity=Vector2.zero;
                Canvas.ForceUpdateCanvases();
            }
            var canvas=b.GetComponentInParent<Canvas>().rootCanvas;
            data.position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==b.gameObject,"Occluded "+name+" · first hit: "+(hits.Count==0?"none":hits[0].gameObject.name));
        }
        ExecuteEvents.Execute(b.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Submit(string name)
    {
        var b=Named(name);Check(b!=null && b.interactable && b.gameObject.activeInHierarchy,"Keyboard target unavailable "+name);
        EventSystem.current.SetSelectedGameObject(b.gameObject);
        ExecuteEvents.Execute(b.gameObject,new BaseEventData(EventSystem.current),ExecuteEvents.submitHandler);
    }
    static IEnumerator Exercise(GachaUI owner)
    {
        var s = GameSaveService.Current; var fixture = V069DomainChecks.Fixture();
        s.heroes.Clear(); s.heroes.AddRange(fixture.heroes); s.partyPresets = fixture.partyPresets; s.activePartyIndex = 0; s.partyHeroIds = s.partyPresets[0].heroIds;
        s.equipmentInventory = fixture.equipmentInventory; s.teamPresentation = null; s.testMode = false;
        owner.Party.Initialize(owner.inventory); owner.inventory.NotifyProgressChanged();
        if (SessionState.GetBool(Graphics, false))
        {
            var image = new GameObject("TemporaryPortraitTarget", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            foreach (var h in s.heroes) { if (HeroCardPortraitService.LoadCurrent(h) == null) HeroCardPortraitService.GetOrCapture(h, image, 256, 1); yield return null; }
            UnityEngine.Object.Destroy(image.gameObject);
        }
        var nav = owner.NavigationUI; nav.Show(NexusPage.Party); yield return null; yield return null;
        var teams = nav.TeamsView; var prep = nav.PreparationView; Check(teams != null && prep != null, "New screens missing");
        string snapshot = JsonUtility.ToJson(s);
        teams.BrowseTeam(1); Check(s.activePartyIndex == 0 && snapshot == JsonUtility.ToJson(s), "Browsing switches team or mutates save");
        Check(teams.Members.Select(h => h.instanceId).SequenceEqual(s.partyPresets[1].heroIds), "Wrong viewed members");
        Capture(owner,"ViewOnlyTeam",1920,1080); yield return null; yield return null;
        teams.ActivateTeam(1); Check(s.activePartyIndex == 1 && ReferenceEquals(s.partyHeroIds, s.partyPresets[1].heroIds), "Explicit activation not official");
        teams.BrowseTeam(0); teams.ActivateTeam(0); yield return null;
        Capture(owner, "Teams", 1920, 1080);
        yield return null; yield return null;
        string id = s.partyHeroIds[1]; teams.SelectHero(id);
        int rng = s.randomState;
        foreach (HeroSquadDuty d in Enum.GetValues(typeof(HeroSquadDuty)))
        { teams.OpenDuty(); yield return null; if (d == HeroSquadDuty.Support) CaptureOverlay(owner,"DutySelection"); if((int)d==3)Submit("TeamChoice"+(int)d);else Click("TeamChoice" + (int)d, (int)d % 2 == 0 ? -1 : 1); yield return null; Check(s.heroes.Find(h => h.instanceId == id).squadDuty == d, "Direct duty " + d); }
        Check(s.randomState == rng, "Duty consumed RNG"); teams.MakeLeader(); Check(s.partyHeroIds[0] == id, "Leader not first official ID");
        Click("PreparationLeaderSuggestion"); yield return null; Check(GameObject.Find("PreparationSuggestionModal") != null, "Suggestion inaccessible"); CaptureOverlay(owner,"LeaderSuggestion"); Click("ClosePreparationSuggestion");
        teams.OpenRename(); yield return null; GameObject.Find("PartyName").GetComponent<InputField>().text = "Guardiões"; CaptureOverlay(owner,"Rename"); Click("ConfirmTeamRename");
        Check(s.partyPresets[0].name == "Guardiões", "Rename not official");
        teams.OpenCandidates(); yield return null; Check(GameObject.Find("TeamCandidates") != null && teams.ActiveCandidateViews < s.heroes.Count + 1, "Candidates missing/unpooled");
        GameObject.Find("SearchTeamCandidate").GetComponent<InputField>().text = s.heroes[4].displayName.ToUpperInvariant(); yield return null; CaptureOverlay(owner,"Candidates");
        Click("AddTeamCandidate", 1); yield return null; Check(s.partyHeroIds.Contains(s.heroes[4].instanceId), "Contextual add failed");
        teams.Hide(); // Flush the explicitly edited search preference before the pure-query snapshot.
        snapshot = JsonUtility.ToJson(s); teams.OpenCandidates(); yield return null; teams.AddCandidate(s.heroes[2].instanceId);
        Check(snapshot == JsonUtility.ToJson(s) && s.partyPresets[1].heroIds.Contains(s.heroes[2].instanceId), "Silently transferred hero"); teams.CloseDialog();
        nav.Show(NexusPage.Preparation); yield return null;
        snapshot = JsonUtility.ToJson(s); prep.RefreshData(); prep.SelectHero(s.partyHeroIds[0]); Check(snapshot == JsonUtility.ToJson(s), "Prepare consultation changes save");
        Check(prep.Members.All(h => s.partyHeroIds.Contains(h.instanceId)) && prep.Members.All(h => h.isAlive), "Preparation mixed roster");
        Capture(owner, "Preparation", 1920, 1080);
        yield return null; yield return null;
        var comparisonItem=new EquipmentInstance {instanceId="v098-compare",kind=EquipmentKind.Weapon,weapon=HeroWeapon.Dagger,displayName="Adaga da comparação",rank=EquipmentRank.D,rankVersion=1,strengthBonus=8};
        EquipmentGachaRules.EnsureCondition(comparisonItem);s.equipmentInventory.Add(comparisonItem);
        snapshot=JsonUtility.ToJson(s); Click("MainHand"); yield return null;
        Check(GameObject.Find("EquipmentSelection") != null,"Gear picker missing"); CaptureOverlay(owner,"EquipmentPicker");
        var comparisonRow=GameObject.Find("SelectEquipment_"+comparisonItem.instanceId);
        Check(comparisonRow!=null,"Explicit comparison candidate not visible");
        var choice=comparisonRow.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name=="Choose" && b.interactable);
        Check(choice!=null,"Comparison was silently skipped");Click(choice,1);yield return null;
        Check(GameObject.Find("EquipmentChangeConfirm")!=null,"Comparison inaccessible");
        Canvas.ForceUpdateCanvases();
        var comparisonLayout=GameObject.Find("EquipmentChangeConfirm").transform.Find("ComparisonSafeArea/Comparison") as RectTransform;
        Check(comparisonLayout!=null && comparisonLayout.GetComponent<SafeAreaInset>()==null && comparisonLayout.parent.GetComponent<SafeAreaInset>()!=null,"Safe area owns comparison card anchors instead of its wrapper");
        Check(GameInput.TouchMode || comparisonLayout.rect.width<((RectTransform)comparisonLayout.parent).rect.width*.8f && comparisonLayout.anchorMin.x>.1f && comparisonLayout.anchorMax.x<.9f,"Desktop comparison expands to full screen after opening");
        Check(EquipmentChangePreview.TryCreate(s,prep.SelectedId,comparisonItem.instanceId,EquipmentSlot.MainHand,out var expectedComparison,out _) && GameObject.Find("AttributeComparison").GetComponent<Text>().text==expectedComparison.ComparisonText(),"Displayed comparison differs from authoritative projection");
        CaptureOverlay(owner,"EquipmentComparison"); Click("CancelEquipmentChange"); yield return null;
        Click("Keep"); yield return null; Check(snapshot==JsonUtility.ToJson(s),"Gear consultation/cancel mutated save");
        prep.BrowseTeam(2); yield return null; Check(s.activePartyIndex == 2 && prep.Members.Count == 0 && prep.SelectedId == null, "Empty-team fallback");
        int day = s.campaignDay; prep.ReviewRest(); Check(s.campaignDay == day && GameObject.Find("TeamRestConfirmation") == null, "Empty team can rest");
        Capture(owner, "EmptyPreparation", 1920, 1080); yield return null; yield return null;
        Click("PartySubtab"); yield return null; Check(nav.CurrentPage == NexusPage.Party, "Edit detours to inventory");
        teams.BrowseTeam(0); teams.ActivateTeam(0); nav.Show(NexusPage.Preparation); yield return null;
        prep.ReviewRest(); yield return null; Click("CancelTeamDialog"); Check(s.campaignDay == day, "Canceled rest advances time");
        prep.ReviewRest(); yield return null; Click("ConfirmTeamRest"); yield return null; Check(s.campaignDay == day + 1, "Rest official time incorrect");
        nav.Show(NexusPage.Party); yield return null; teams.SelectHero(id);
        var hero = s.heroes.Find(h => h.instanceId == id); var item = new EquipmentInstance { instanceId = "v098-equip", kind = EquipmentKind.Weapon, weapon = HeroWeapon.Dagger, displayName = "Adaga de teste", rank = EquipmentRank.D, rankVersion = 1 };
        s.equipmentInventory.Add(item); Check(EquipmentGachaRules.Equip(s, id, item.instanceId, EquipmentSlot.MainHand, out _), "Removal gear fixture"); teams.RefreshData();
        int count = s.equipmentInventory.Count; teams.ReviewRemoval(); yield return null;
        Check(GameObject.Find("TeamRemoveConfirmation") != null, "Gear consequence missing"); CaptureOverlay(owner,"RemovalConfirmation"); Click("CancelTeamDialog"); Check(s.partyHeroIds.Contains(id), "Cancel removes member");
        teams.ReviewRemoval(); yield return null; Click("ConfirmTeamRemoval", 1); yield return null;
        Check(!s.partyHeroIds.Contains(id) && hero.equippedMainHandId == null && count == s.equipmentInventory.Count && EquipmentGachaRules.Find(s,item.instanceId) != null, "Removal loses/duplicates equipment");
        s.activeMission = new MissionRun(); teams.RefreshData(); int active = s.activePartyIndex; teams.ActivateTeam(1); Check(s.activePartyIndex == active, "Mission permits team switch"); s.activeMission = null;
        nav.Show(NexusPage.Mission); nav.Show(NexusPage.Preparation); yield return null; Click("ReturnToActivity"); yield return null; Check(nav.CurrentPage == NexusPage.Mission, "Mission return lost");
        nav.Show(NexusPage.Party); yield return null;
        teams.OpenPreferences(); yield return null; CaptureOverlay(owner,"Personalization"); teams.CloseDialog();
        nav.Show(NexusPage.Mission); nav.OpenDungeonActivities(); yield return null;
        if (GameObject.Find("PrepareDungeonTeam") != null)
        { Click("PrepareDungeonTeam"); yield return null; Check(nav.CurrentPage==NexusPage.Preparation,"Dungeon preparation missing"); Click("ReturnToActivity"); yield return null; Check(DungeonManagementView.ActiveView!=null,"Dungeon context lost"); DungeonManagementView.ActiveView.Hide(); }
        nav.Show(NexusPage.Preparation); yield return null;
        var refusing=prep.Members[0];refusing.deploymentRefusalActive=true;refusing.deploymentDemandType="Trust";refusing.masterApproval=31;refusing.deploymentDemandTarget=53;prep.RefreshData();
        snapshot=JsonUtility.ToJson(s);prep.OpenAllDemands();yield return null;
        Check(GameObject.Find("TeamDemands")!=null && GameObject.Find("DemandProgress").GetComponent<Text>().text.Contains("31") && GameObject.Find("DemandProgress").GetComponent<Text>().text.Contains("53"),"Demand current/target absent");
        CaptureOverlay(owner,"TrustDemand");prep.CloseDialog();Check(snapshot==JsonUtility.ToJson(s),"Demand rerolled");refusing.deploymentRefusalActive=false;prep.RefreshData();
        if (SessionState.GetBool(Graphics, false) && !SessionState.GetBool("V098.Preview", false)) {yield return Matrix(owner);yield return FullTeamEdges(owner);}
        SessionState.EraseBool("V098.Preview");
    }
    static void CaptureOverlay(GachaUI owner,string name)
    {
        if (!SessionState.GetBool(Graphics,false))return;
        System.IO.Directory.CreateDirectory(Output+"/Captures");
        GachaUiSmokeChecks.CaptureFullCanvas(owner.gemsText.GetComponentInParent<Canvas>(),Output+"/Captures/"+name+"-native.png");
    }
    static IEnumerator Matrix(GachaUI owner)
    {
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        {
            GameText.SetLocale(locale, false);
            foreach (int percent in new[] { 80, 100, 150 })
            {
                GameSaveService.Current.accessibilityFontPercent = percent;
                foreach (NexusPage page in new[] { NexusPage.Party, NexusPage.Preparation })
                {
                    owner.NavigationUI.Show(page); yield return null;
                    foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1366,768), new Vector2Int(1920,1080), new Vector2Int(2560,1440), new Vector2Int(3840,2160), new Vector2Int(2560,1080), new Vector2Int(2340,1080), new Vector2Int(2360,1640) })
                        Capture(owner, page + "-" + locale + "-font" + percent, size.x, size.y);
                }
            }
        }
        GameSaveService.Current.accessibilityFontPercent = 100; GameText.SetLocale("pt-BR", false);
    }
    static IEnumerator FullTeamEdges(GachaUI owner)
    {
        var s=GameSaveService.Current;var h=TeamPreparationProjection.Detached(s.heroes[0]);
        h.instanceId="v098-full-team";h.displayName="Integrante extra da fixture";h.equippedMainHandId=h.equippedOffHandId=h.storedSecondaryWeaponId=h.equippedArmorId=null;s.heroes.Add(h);
        owner.inventory.NotifyProgressChanged();
        foreach(var candidate in s.heroes)
            if(owner.Party.Count<PartySelection.Capacity && owner.Party.TeamForHero(candidate.instanceId)<0)Check(owner.Party.Toggle(candidate.instanceId,out _),"Full team fixture add failed");
        Check(owner.Party.Count==PartySelection.Capacity,"Full team fixture is not five");
        foreach(var member in owner.Party.MemberIds.Select(id=>TeamPreparationProjection.Find(s,id)))
        {member.deploymentRefusalActive=true;member.deploymentDemandType="Trust";member.masterApproval=31;member.deploymentDemandTarget=53;}
        s.partyPresets[s.activePartyIndex].outOfControl=true;s.accessibilityFontPercent=150;GameText.SetLocale(GameText.PseudoLocale,false);
        foreach(var page in new[]{NexusPage.Party,NexusPage.Preparation})
        {
            owner.NavigationUI.Show(page);yield return null;
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(2560,1080),new Vector2Int(2340,1080)})Capture(owner,page+"-FiveMembers-FiveDemands-font150",size.x,size.y);
        }
        s.accessibilityFontPercent=100;GameText.SetLocale("pt-BR",false);
    }
}
