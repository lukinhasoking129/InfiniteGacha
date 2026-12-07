using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class TeamPreparationView
{
    GameObject modal; RectTransform dialog; int pendingTeam = -1, reviewFrame, dialogRevision; string pendingHero;
    RectTransform Dialog(string name, string title)
    {
        CloseDialog(); var root = RosterUiElements.Rect(name, canvas.transform); RosterUiElements.Stretch(root); modal = root.gameObject;
        root.gameObject.AddComponent<SummonUiScope>(); ui.Plate(root, new Color(.006f,.012f,.025f,.86f));
        var inset = RosterUiElements.Rect("SafeArea", root); RosterUiElements.Stretch(inset, 22); inset.gameObject.AddComponent<SafeAreaInset>();
        dialog = ui.Stack("Dialog", inset, false, 20); RosterUiElements.Stretch(dialog); ui.Plate(dialog, Panel);
        if (!GameInput.TouchMode)
        {
            bool large = name == "TeamCandidates" || ui.FontSize > 28;
            dialog.anchorMin = new Vector2(large ? .09f : .23f,large ? .08f : .20f);
            dialog.anchorMax = new Vector2(large ? .91f : .77f,large ? .92f : .80f);
        }
        var heading = Row("DialogHeading", dialog); Flex(ui.Text("Title", heading, title, ui.FontSize + 4, true).transform);
        var cancel = Action("CancelTeamDialog", heading, T("cancel"), CloseDialog, 145); EventSystem.current?.SetSelectedGameObject(cancel.gameObject);
        ui.Scroll("TeamDialogScroll", dialog, out var rows); UiPopupLayer.Show(modal); return rows;
    }
    public void CloseDialog()
    {
        candidateScroll = null; candidateRows.Clear(); pendingTeam = -1; pendingHero = null;
        dialogRevision++;
        if (modal != null) { modal.SetActive(false); Destroy(modal); modal = null; }
    }
    void Choice(string title, IList<string> values, Action<int> choose)
    {
        var rows = Dialog("TeamChoice", title);
        for (int i = 0; i < values.Count; i++) { int index = i; ui.Button("TeamChoice" + i, rows, values[i], () => choose(index)); }
    }
    public void OpenDuty()
    {
        if (Selected == null || !TeamPreparationProjection.Editable(Save, viewedTeam)) return;
        string id = SelectedId; int team = viewedTeam; var options = (HeroSquadDuty[])Enum.GetValues(typeof(HeroSquadDuty));
        var labels = new List<string>(); foreach (var d in options) labels.Add(GameText.Get("roster68.duty." + d));
        Choice(T("duty"), labels, i =>
        {
            if (team != party.ActiveTeamIndex || TeamPreparationProjection.Find(Save, id) == null || !TeamPreparationProjection.Editable(Save, team)) { CloseDialog(); SetStatus(T("changed")); return; }
            CloseDialog(); party.SetDuty(id, options[i], out var message); SetStatus(GameText.LocalizeLiteral(message)); RefreshData();
        }); pendingTeam = team; pendingHero = id;
    }
    public void ReviewRemoval()
    {
        var hero = Selected; if (hero == null || !TeamPreparationProjection.Editable(Save, viewedTeam)) return;
        string id = hero.instanceId, equipmentState = TeamPreparationProjection.EquipmentSignature(hero); int team = viewedTeam;
        if (!TeamPreparationProjection.HasEquipment(hero)) { CommitRemoval(team, id, equipmentState); return; }
        var rows = Dialog("TeamRemoveConfirmation", T("removeHeading", GameText.Arg("hero", hero.displayName)));
        ui.Text("RemovalConsequence", rows, T("removeConsequence")).color = Warning;
        ui.Text("RemovedHero", rows, hero.displayName + " · " + hero.Stars + " · " + T("level", GameText.Arg("level", hero.level)), ui.FontSize + 2, true);
        foreach (EquipmentSlot slot in new[] { EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor })
        { var item = EquipmentGachaRules.Find(Save, TeamPreparationProjection.EquipmentId(hero, slot)); if (item != null) ui.Text("ReleasedItem", rows, T("slot." + slot) + " — " + item.displayName); }
        reviewFrame = Time.frameCount; pendingTeam = team; pendingHero = id;
        int token = dialogRevision;
        ui.Button("ConfirmTeamRemoval", dialog, T("confirmRemove"), () => { if (token == dialogRevision && pendingHero == id && Time.frameCount > reviewFrame) CommitRemoval(team, id, equipmentState); });
    }
    void CommitRemoval(int team, string id, string signature)
    {
        var h = TeamPreparationProjection.Find(Save, id);
        if (h == null || team != party.ActiveTeamIndex || !party.Contains(id) || !TeamPreparationProjection.Editable(Save, team) || signature != TeamPreparationProjection.EquipmentSignature(h))
        { CloseDialog(); SetStatus(T("changed")); RefreshData(); return; }
        CloseDialog(); party.Toggle(id, out string message); selected[team] = null; SetStatus(GameText.LocalizeLiteral(message)); RefreshData();
    }
    public void OpenRename()
    {
        if (viewedTeam != party.ActiveTeamIndex || Save.activeMission != null || GameSaveService.WriteProtected) return;
        int team = viewedTeam; var rows = Dialog("TeamRename", T("rename"));
        var input = ui.Input("PartyName", rows, T("nameHint"), _ => {}); input.characterLimit = 24; input.SetTextWithoutNotify(Save.partyPresets[team].name);
        ui.Button("ConfirmTeamRename", dialog, T("saveName"), () =>
        { if (party.ActiveTeamIndex != team || Save.activeMission != null || GameSaveService.WriteProtected) { CloseDialog(); SetStatus(T("changed")); return; } string name = input.text; CloseDialog(); party.RenameTeam(name, out var message); SetStatus(GameText.LocalizeLiteral(message)); RefreshData(); }); pendingTeam = team;
    }
    public void ReviewRest()
    {
        if (!prepare || members.Count == 0 || Save.activeMission != null || GameSaveService.WriteProtected) return;
        int team = party.ActiveTeamIndex, day = Save.campaignDay; string ids = string.Join("|", Save.partyHeroIds);
        var rows = Dialog("TeamRestConfirmation", T("rest")); ui.Text("RestConsequences", rows, T("restConsequences")).color = Warning;
        ui.Text("RestTeam", rows, TeamPreparationProjection.TeamName(Save, team), ui.FontSize + 2, true);
        reviewFrame = Time.frameCount; pendingTeam = team;
        int token = dialogRevision;
        ui.Button("ConfirmTeamRest", dialog, T("confirmRest"), () =>
        {
            if (token != dialogRevision || pendingTeam != team || Time.frameCount <= reviewFrame) return;
            if (party.ActiveTeamIndex != team || Save.campaignDay != day || string.Join("|", Save.partyHeroIds) != ids || Save.activeMission != null || GameSaveService.WriteProtected) { CloseDialog(); SetStatus(T("changed")); return; }
            CloseDialog(); rest?.Invoke(); RefreshData();
        });
    }
    public void OpenDemand()
    { var h = Selected; if (h == null) return; var rows = Dialog("TeamDemand", GameText.Get("demand66.teamHelp")); ui.Text("DemandProgress", rows, HeroDemandText.Full(Save, h)); }
    public void OpenAllDemands()
    {
        var rows = Dialog("TeamDemands", GameText.Get("demand66.teamHelp")); bool any = false;
        foreach (var h in members) if (h.deploymentRefusalActive)
        { any = true; ui.Text("DemandHero", rows, h.displayName, ui.FontSize + 2, true); ui.Text("DemandProgress", rows, HeroDemandText.Full(Save, h)).color = Warning; }
        if (!any) ui.Text("NoDemands", rows, T("readiness", GameText.Arg("count", 0)));
    }
    void OpenSecondary()
    {
        if (Selected == null || viewedTeam != party.ActiveTeamIndex) return;
        string id = SelectedId; int team = viewedTeam; var rows = Dialog("TeamSecondaryActions", T("more"));
        ui.Text("DuelWarning", rows, T("duelWarning"));
        ui.Button("TeamHonorDuel", rows, T("honorDuel"), () => { CloseDialog(); if (party.ActiveTeamIndex == team && party.Contains(id)) duel?.Invoke(id); });
        ui.Button("TeamSynthesisDuel", rows, T("synthesisDuel"), () =>
        {
            var body = Dialog("TeamDuelStakeReview", T("synthesisDuel")); ui.Text("DuelStakeConsequence", body, T("duelStakeWarning")).color = Warning; reviewFrame = Time.frameCount;
            ui.Button("ConfirmDuelStake", dialog, T("confirmDuelStake"), () => { if (Time.frameCount <= reviewFrame) return; CloseDialog(); if (party.ActiveTeamIndex == team && party.Contains(id)) duel?.Invoke("stake:" + id); });
        });
    }
    public void OpenPreferences()
    {
        var rows = Dialog("TeamVisualOptions", T("view"));
        ui.Button("TeamCardMode", rows, T(preferences.compact ? "cards" : "list"), () => { preferences.compact = !preferences.compact; PreferenceChanged(); });
        ui.Button("TeamCardSize", rows, T("size"), () => Choice(T("size"), new[] { T("small"), T("medium"), T("large") }, i => { preferences.size = i; PreferenceChanged(); }));
        ui.Button("TeamConditionFields", rows, T(preferences.showCondition ? "hideCondition" : "showCondition"), () => { preferences.showCondition = !preferences.showCondition; PreferenceChanged(); });
        ui.Button("TeamDetailedCondition", rows, T(preferences.detailedCondition ? "compactCondition" : "detailedCondition"), () => { preferences.detailedCondition = !preferences.detailedCondition; PreferenceChanged(); });
        ui.Button("TeamSummaryVisibility", rows, T(preferences.showSummary ? "hideSummary" : "showSummary"), () => { preferences.showSummary = !preferences.showSummary; PreferenceChanged(); });
        ui.Button("RestoreTeamView", rows, T("restore"), () => { preferences = new TeamPresentationPreferences(); PreferenceChanged(); });
    }
    void PreferenceChanged() { SchedulePreferences(); FlushPreferences(); Rebuild(); OpenPreferences(); }
}
