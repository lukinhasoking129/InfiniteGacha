using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    readonly List<HeroInstance> preparationMembers = new List<HeroInstance>(PartySelection.Capacity);
    readonly Button[] preparationTeams = new Button[PartyManager.TeamCount];
    readonly Button[] preparationMemberButtons = new Button[PartySelection.Capacity];
    readonly Text[] preparationMemberNames = new Text[PartySelection.Capacity];
    readonly Text[] preparationMemberDuties = new Text[PartySelection.Capacity];
    GameObject preparationEmpty;
    Text preparationTeamHeading, preparationEmptyText;
    ScrollRect preparationTeamScroll;
    RectTransform preparationTeamRows;
    Button preparationPrevious, preparationNext, preparationFormTeam;

    void BuildPreparationTeams(Transform panel)
    {
        var tabsRoot = Rect("PreparationTeams", panel, .03f, .88f, .97f, .98f);
        var layout = tabsRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 10; layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;
        for (int i = 0; i < preparationTeams.Length; i++)
        {
            int team = i;
            var button = Button(tabsRoot, "PreparationTeam" + (i + 1), "", 0, 0, 1, 1, () => SwitchPreparationTeam(team));
            var size = button.gameObject.AddComponent<LayoutElement>(); size.minHeight = 48; size.flexibleWidth = 1;
            preparationTeams[i] = button;
        }
        preparationTeamHeading = Label(panel, "PreparationTeamHeading", "", .53f, .725f, .97f, .75f, 15);
        preparationTeamHeading.resizeTextForBestFit = true;
        preparationTeamHeading.resizeTextMinSize = 12; preparationTeamHeading.resizeTextMaxSize = 15;
        preparationTeamScroll = RowsScroll(panel, "PreparationTeamRows", .53f, .465f, .97f, .725f, out preparationTeamRows);
        for (int i = 0; i < preparationMemberButtons.Length; i++)
        {
            int slot = i;
            var row = Row(preparationTeamRows, "PreparationMember" + (i + 1));
            var size = row.GetComponent<LayoutElement>(); size.minHeight = size.preferredHeight = 72;
            var button = Button(row, "SelectPreparationMember" + (i + 1), "", 0, 0, 1, 1, () => SelectPreparationMember(slot));
            preparationMemberButtons[i] = button;
            button.GetComponentInChildren<Text>().gameObject.SetActive(false);
            preparationMemberNames[i] = Label(button.transform, "Hero", "", .04f, .48f, .96f, .95f, 16);
            preparationMemberNames[i].resizeTextForBestFit = true;
            preparationMemberNames[i].resizeTextMinSize = 12; preparationMemberNames[i].resizeTextMaxSize = 16;
            preparationMemberDuties[i] = Label(button.transform, "Duty", "", .04f, .06f, .96f, .47f, 14);
        }
        var empty = Rect("PreparationEmptyTeam", panel, .53f, .465f, .97f, .725f);
        preparationEmpty = empty.gameObject;
        empty.gameObject.AddComponent<Image>().color = new Color(.12f, .09f, .055f, 1);
        preparationEmptyText = Label(empty, "EmptyTeamWarning", "", .04f, .08f, .96f, .92f, 17, TextAnchor.MiddleCenter);
        BuildPreparationLeadership(panel);
    }

    void SwitchPreparationTeam(int index)
    {
        HideEquipmentSelection(); preparedHeroId = null;
        party.SwitchTeam(index, out string message);
        ui.Expedition.SetMessage(message); RefreshPreparation(); UpdateTabs();
    }

    void SelectPreparationMember(int slot)
    {
        RefreshPreparationMembers();
        if (slot < 0 || slot >= preparationMembers.Count) return;
        HideEquipmentSelection(); preparedHeroId = preparationMembers[slot].instanceId; RefreshPreparation();
    }

    void RefreshPreparationMembers() => PreparationTeamRoster.Fill(preparationMembers, ui.inventory.Heroes, party.MemberIds);

    bool CanPrepareHero(string id) => GameSaveService.Current.activeMission == null && party.Contains(id) &&
        ui.inventory.FindByInstanceId(id)?.isAlive == true;

    void RefreshPreparationTeams()
    {
        var save = GameSaveService.Current;
        preparationPrevious.GetComponentInChildren<Text>().text = GameText.Get("prepare69.previous");
        preparationNext.GetComponentInChildren<Text>().text = GameText.Get("prepare69.next");
        restButton.GetComponentInChildren<Text>().text = GameText.Get("prepare69.rest");
        for (int i = 0; i < preparationTeams.Length; i++)
        {
            var button = preparationTeams[i];
            button.GetComponentInChildren<Text>().text = GameText.Get("prepare69.team", GameText.Arg("team", i + 1));
            button.interactable = save.activeMission == null;
            button.GetComponent<Image>().color = i == party.ActiveTeamIndex ? new Color(.11f, .38f, .49f, 1) : new Color(.06f, .13f, .20f, 1);
        }
        preparationTeamHeading.text = GameText.Get("prepare69.heading", GameText.Arg("team", party.ActiveTeamIndex + 1),
            GameText.Arg("name", save.partyPresets[party.ActiveTeamIndex].name), GameText.Arg("count", preparationMembers.Count));
        bool empty = preparationMembers.Count == 0;
        preparationEmpty.SetActive(empty); preparationTeamScroll.gameObject.SetActive(!empty);
        preparationEmptyText.text = GameText.Get("prepare69.empty", GameText.Arg("team", party.ActiveTeamIndex + 1));
        preparationPrevious.interactable = preparationNext.interactable = preparationMembers.Count > 1;
        preparationFormTeam.GetComponentInChildren<Text>().text = GameText.Get(empty ? "prepare69.formTeam" : "prepare69.editTeam");
        for (int i = 0; i < preparationMemberButtons.Length; i++)
        {
            var button = preparationMemberButtons[i]; var row = button.transform.parent.gameObject;
            row.SetActive(i < preparationMembers.Count);
            if (i >= preparationMembers.Count) continue;
            var hero = preparationMembers[i]; row.name = "PreparationHero_" + hero.instanceId;
            preparationMemberNames[i].text = GameText.Get("prepare69.hero", GameText.Arg("hero", hero.displayName), GameText.Arg("level", hero.level)) +
                (i == 0 ? GameText.Get("prepare80.leaderMark") : "");
            preparationMemberDuties[i].text = GameText.Get("prepare69.duty", GameText.Arg("duty", GameText.Get("roster68.duty." + hero.squadDuty)));
            button.GetComponent<Image>().color = hero.instanceId == preparedHeroId ? new Color(.11f, .38f, .49f, 1) : new Color(.055f, .15f, .23f, 1);
        }
        if (equipmentSelectionPanel.activeSelf && !CanPrepareHero(equipmentSelectionHeroId)) HideEquipmentSelection();
        LayoutRebuilder.ForceRebuildLayoutImmediate(preparationTeamRows);
        RefreshPreparationLeadership();
    }

    void RestPreparationTeam()
    {
        RefreshPreparationMembers();
        if (preparationMembers.Count == 0) { RefreshPreparation(); return; }
        ui.Expedition.RestActiveTeam(); RefreshPreparation();
    }
}
