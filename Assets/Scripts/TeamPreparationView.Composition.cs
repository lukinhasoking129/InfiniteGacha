using UnityEngine;
using UnityEngine.UI;

public sealed partial class TeamPreparationView
{
    void BuildComposition(RectTransform layout)
    {
        var header = Row("TeamHeader", layout);
        heading = ui.Text("Heading", header, "", ui.FontSize + 7, true); Flex(heading.transform, 2);
        if (help != null) Action("TeamHelp", header, T("help"), () => help?.Invoke(), 100);
        if (settings != null) Action("TeamSettings", header, NexusBaseHudView.T("settings"), () => settings?.Invoke(), 110);
        Action("TeamViewOptions", header, T("view"), OpenPreferences, 155);
        Action("TeamBack", header, T("back"), () => exit?.Invoke(), 155);
        var tabs = Row("TeamSelector", layout);
        for (int i = 0; i < PartyManager.TeamCount; i++)
        { int index = i; teamTabs.Add(ui.Button((prepare ? "PreparationTeam" : "Team") + (i + 1), tabs, "", () => BrowseTeam(index))); }
        var bar = Row("TeamIdentity", layout); var titles = ui.Stack("Identity", bar); Flex(titles, 2);
        titles.GetComponent<VerticalLayoutGroup>().spacing = 2;
        identity = ui.Text("TeamName", titles, "", ui.FontSize + 3, true);
        active = ui.Text("TeamActiveState", titles, "", ui.FontSize - 3);
        activate = Action("ActivateViewedTeam", bar, T("activate"), () => ActivateTeam(viewedTeam), 260);
        rename = Action("RenameTeam", bar, T("rename"), OpenRename, 135); rename.gameObject.SetActive(!prepare);
        Action(prepare ? "PartySubtab" : "BackPreparation", bar, T(prepare ? "editTeam" : "prepareTeam"), () => edit?.Invoke(), 205);
        body = ui.Stack("TeamBody", layout, !TouchStrip); RosterUiElements.Size(body).flexibleHeight = 1;
        var collection = ui.Stack("Participants", body);
        if (TouchStrip) RosterUiElements.Size(collection, Mathf.Max(198,ui.FontSize*7+20));
        else { Flex(collection, prepare ? 1 : 2.5f); collection.GetComponent<LayoutElement>().flexibleHeight = 1; }
        var collectionHeading = Row("ParticipantsHeading", collection);
        Flex(ui.Text("MembersHeading", collectionHeading, T("members"), ui.FontSize - 3, true).transform);
        add = Action("ChooseHeroes", collectionHeading, T("add"), OpenCandidates, 150); add.gameObject.SetActive(!prepare);
        if (TouchStrip)
        {
            collectionHeading.gameObject.SetActive(false);
            var previous = Action("PreviousTeamMember",collection,"‹",()=>StepMember(-1),ui.Target);
            var next = Action("NextTeamMember",collection,"›",()=>StepMember(1),ui.Target);
            SetStripArrow(previous,false); SetStripArrow(next,true);
        }
        memberScroll = ui.Scroll("PreparationTeamRows", collection, out memberContent, false);
        if (TouchStrip)
        {
            memberScroll.vertical = false; memberScroll.horizontal = true; memberScroll.verticalScrollbar.gameObject.SetActive(false); memberScroll.verticalScrollbar = null;
            memberScroll.viewport.offsetMin = new Vector2(ui.Target+8,0); memberScroll.viewport.offsetMax = new Vector2(-ui.Target-8,0);
            memberContent.anchorMin = memberContent.anchorMax = new Vector2(0,1);
        }
        empty = ui.Text("PreparationEmptyTeam", collection, "", ui.FontSize);
        if (TouchStrip)
        {
            // The scroll background also receives raycasts. Its siblings must
            // not cover the explicit navigation buttons at the strip edges.
            collection.Find("PreviousTeamMember").SetAsLastSibling();
            collection.Find("NextTeamMember").SetAsLastSibling();
        }
        var detail = ui.Stack("SelectedParticipant", body, false, 14);
        ui.Plate(detail, new Color(.035f,.052f,.076f)); Flex(detail, prepare ? 3.6f : 1.2f); detail.GetComponent<LayoutElement>().flexibleHeight = 1;
        var detailHead = Row("DetailsHeading", detail);
        Flex(ui.Text("SelectedHeading", detailHead, T(prepare ? "selected" : "manage"), ui.FontSize - 3, true).transform);
        Action("TeamHeroDetails", detailHead, T("details"), ShowDetails, 130);
        ui.Scroll("ParticipantDetails", detail, out var detailContent);
        details = ui.Stack("ParticipantReadOnly", detailContent);
        var actions = ui.Stack("PreparationLeadership", detailContent, false, 6);
        var functions = Row("MemberActions", actions);
        duty = ui.Button("PreparationDuty", functions, T("duty"), OpenDuty);
        if (!prepare) ui.Button("TeamSecondaryActions", functions, T("more"), OpenSecondary);
        var leaders = Row("LeaderActions", actions);
        leader = ui.Button("PreparationMakeLeader", leaders, T("makeLeader"), MakeLeader);
        suggestion = ui.Button("PreparationLeaderSuggestion", leaders, T("suggestion"), () => suggest?.Invoke());
        var removal = ui.Stack("RemovalArea", detailContent, false, 8);
        removal.gameObject.SetActive(!prepare);
        ui.Text("RemovalHint", removal, T("removeHint"), ui.FontSize - 3).color = Muted;
        remove = ui.Button("RemoveTeamMember", removal, T("remove"), ReviewRemoval);
        remove.GetComponent<Image>().color = new Color(.15f,.067f,.074f);
        // One footer owns context, notices and navigation. Hiding optional
        // summary text never hides the return/rest actions or a critical demand.
        var bottom = Row("ReadinessSummary", layout);
        var info = ui.Stack("NextActivity", bottom); Flex(info, 2); info.GetComponent<VerticalLayoutGroup>().spacing = 2;
        context = ui.Text("ActivityContext", info, "", ui.FontSize - 3); context.color = Muted;
        readiness = ui.Stack("SummaryText", info);
        summary = ui.Text("TeamReadiness", readiness, "", ui.FontSize - 3);
        status = ui.Text("TeamStatus", info, "", ui.FontSize - 3); status.gameObject.SetActive(false);
        Action("TeamAllDemands", bottom, T("demands"), OpenAllDemands, 155);
        restAction = Action("Rest", bottom, T("rest"), ReviewRest, 200); restAction.gameObject.SetActive(prepare);
        Action("ReturnToActivity", bottom, T("returnActivity"), () => returnActivity?.Invoke(), 225);
    }
    void SetStripArrow(Button button, bool right)
    {
        button.GetComponent<LayoutElement>().ignoreLayout = true;
        var rect=(RectTransform)button.transform; rect.anchorMin=rect.anchorMax=new Vector2(right?1:0,.5f);
        rect.pivot=new Vector2(right?1:0,.5f); rect.sizeDelta=new Vector2(ui.Target,ui.Target); rect.anchoredPosition=Vector2.zero;
    }
    void StepMember(int direction)
    {
        int index = members.FindIndex(h=>h.instanceId==SelectedId);
        if (members.Count == 0) return;
        index = Mathf.Clamp(index+direction,0,members.Count-1); SelectHero(members[index].instanceId);
        memberScroll.horizontalNormalizedPosition = members.Count == 1 ? 0 : index/(float)(members.Count-1);
    }
    void BuildParticipantSummary(HeroInstance hero, HeroInstance copy)
    {
        ui.Text("PreparedName", details, hero.displayName, ui.FontSize + 4, true);
        if (prepare)
        {
            var line = Row("SelectedIdentity", details);
            Flex(ui.Text("HeroIdentity", line, hero.Stars + " · " + T("level", GameText.Arg("level", hero.level)) + " · " + GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)), ui.FontSize - 2).transform);
            Flex(ui.Text("Duty", line, T("assignedDuty", GameText.Arg("duty", GameText.Get("roster68.duty." + hero.squadDuty))) + (members[0].instanceId == hero.instanceId ? " · " + T("leader") : ""), ui.FontSize - 2).transform);
        }
        var stats = Row("Attributes", details);
        AddStat(stats, "FOR", HeroIdentityRules.TotalStrength(copy)); AddStat(stats, "INT", HeroIdentityRules.TotalIntelligence(copy));
        AddStat(stats, "RES", HeroIdentityRules.TotalResistance(copy)); AddStat(stats, "AGI", HeroIdentityRules.TotalAgility(copy));
        var condition = Row("Condition", details);
        Flex(ui.Text("Health", condition, T("health",GameText.Arg("hp",hero.currentHealth),GameText.Arg("max",hero.maxHealth)),ui.FontSize-3).transform);
        Flex(ui.Text("Fatigue", condition, T("fatigue",GameText.Arg("value",hero.fatigue)),ui.FontSize-3).transform);
        if (hero.injuryDays > 0) ui.Text("Injury",details,T("injury",GameText.Arg("days",hero.injuryDays)),ui.FontSize-2).color = Warning;
        if (preferences.detailedCondition)
            ui.Text("MentalCondition", details,T("mental",GameText.Arg("state",GameText.LocalizeLiteral(MentalStateRules.StateName(hero.mentalState))),GameText.Arg("stress",hero.stress),GameText.Arg("trauma",hero.trauma)),ui.FontSize-2);
    }
    void AddStat(Transform parent, string label, int value)
    {
        var cell = ui.Stack("Stat_"+label,parent,false,6); Flex(cell);
        cell.GetComponent<VerticalLayoutGroup>().spacing = 0;
        ui.Plate(cell,new Color(.043f,.068f,.085f));
        ui.Text("Value",cell,value.ToString(),ui.FontSize+2,true).color = ui.Accent;
        ui.Text("Label",cell,GameText.LocalizeLiteral(label),ui.FontSize-4).color = Muted;
    }
    void BuildEquipmentGrid(HeroInstance hero)
    {
        var first = Row("EquipmentPair1", details); BuildSlot(first,hero,EquipmentSlot.MainHand); BuildSlot(first,hero,EquipmentSlot.OffHand);
        var second = Row("EquipmentPair2", details); BuildSlot(second,hero,EquipmentSlot.StoredSecondary); BuildSlot(second,hero,EquipmentSlot.Armor);
    }
}
