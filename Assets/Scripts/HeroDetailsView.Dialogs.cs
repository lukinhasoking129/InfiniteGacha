using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class HeroDetailsView
{
    EquipmentDetailsUI equipmentRecord;
    void OpenSectionMenu()
    {
        var rows = OpenDialog("DetailsTouchSectionDialog", T("section." + Section));
        foreach (HeroDetailsSection section in Enum.GetValues(typeof(HeroDetailsSection)))
        { var selected = section; ui.Button("TouchSection" + section, rows, (Section == section ? "✓ " : "") + T("section." + section), () => { CloseDialog(); SelectSection(selected); }); }
    }
    RectTransform OpenDialog(string id, string title)
    {
        CloseDialog(); var root = RosterUiElements.Rect(id, transform);
        RosterUiElements.Stretch(root); ui.Plate(root, new Color(.010f, .016f, .031f, 1));
        dialog = root.gameObject; root.gameObject.AddComponent<SummonUiScope>();
        var safeRoot = RosterUiElements.Rect("SafeArea", root); RosterUiElements.Stretch(safeRoot, 28); safeRoot.gameObject.AddComponent<SafeAreaInset>();
        var stack = ui.Stack("DialogLayout", safeRoot, false, 18); RosterUiElements.Stretch(stack);
        var headerRow = ui.Stack("DialogHeader", stack, true); ui.RowSize(headerRow);
        var label = Line(headerRow, "DialogTitle", title, true); RosterUiElements.Size(label.transform, -1, 0, 1);
        var back = ui.Button("CloseDetailsDialog", headerRow, T("back"), CloseDialog, 190);
        var scroll = ui.Scroll("DialogScroll", stack, out var rows);
        UiPopupLayer.Show(root.gameObject); EventSystem.current?.SetSelectedGameObject(back.gameObject);
        return rows;
    }
    public void CloseDialog()
    { if (dialog != null) { dialog.SetActive(false); Destroy(dialog); dialog = null; } }
    void OpenSkillCategories()
    {
        var rows = OpenDialog("DetailsSkillCategoryDialog", T("categories"));
        ui.Button("AllSkillCategories", rows, T("all"), () => { skillCategory = ""; skillPage = 0; CloseDialog(); FillSkills(); });
        var seen = new SortedSet<string>(StringComparer.Ordinal);
        if (projection.Hero.abilities != null) foreach (var skill in projection.Hero.abilities) if (skill != null && !string.IsNullOrEmpty(skill.category)) seen.Add(skill.category);
        foreach (var category in seen)
        { string selected = category; ui.Button("SkillCategory" + category, rows, GameText.LocalizeLiteral(category), () => { skillCategory = selected; skillPage = 0; CloseDialog(); FillSkills(); }); }
    }
    void OpenSkill(HeroSkillInstance skill)
    {
        var rows = OpenDialog("DetailsSkillDialog", skill.displayName);
        Value(rows, "level", skill.level); Line(rows, "Activation", T(skill.activeCombat ? "active" : "passive"));
        Line(rows, "Effect", SkillDescription(skill));
        if (skill.activeCombat)
        {
            if (skill.resourceType == SkillResourceType.Mana) Value(rows, "manaCost", skill.manaCost);
            if (skill.cooldownSeconds > 0) Value(rows, "cooldown", T("seconds", GameText.Arg("value", skill.cooldownSeconds)));
            if (skill.durationSeconds > 0) Value(rows, "duration", T("seconds", GameText.Arg("value", skill.durationSeconds)));
            if (!string.IsNullOrEmpty(skill.afterEffectName)) Value(rows, "afterEffect", skill.afterEffectName + "  ·  " + T("seconds", GameText.Arg("value", skill.afterEffectDurationSeconds)) + "  ·  −" + skill.afterEffectPenaltyPercent + "%");
        }
        if (skill.inheritedBySynthesis && !string.IsNullOrEmpty(skill.inheritedFromHero)) Value(rows, "inheritedFrom", skill.inheritedFromHero);
        if (preferences.showSecondary)
        {
            if (!string.IsNullOrEmpty(skill.lineage)) Value(rows, "lineage", GameText.LocalizeLiteral(skill.lineage));
            if (!string.IsNullOrEmpty(skill.developmentTendency)) Value(rows, "developmentTendency", GameText.LocalizeLiteral(skill.developmentTendency));
        }
        if (skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Count > 0)
        { Line(rows, "AssimilatedHeading", T("assimilated"), true); foreach (string name in skill.assimilatedAbilityNames) Line(rows, "Assimilated", GameText.LocalizeLiteral(name)); }
    }
    void OpenEquipmentRecord(EquipmentInstance item)
    {
        if (equipmentRecord == null)
        {
            equipmentRecord = gameObject.AddComponent<EquipmentDetailsUI>();
            equipmentRecord.Initialize(GetComponentInParent<Canvas>().rootCanvas, ui.Font, "HeroEquipmentRecord");
        }
        var hero=projection.Hero;
        var slot=item.kind==EquipmentKind.Armor?EquipmentSlot.Armor:hero.storedSecondaryWeaponId==item.instanceId?EquipmentSlot.StoredSecondary:hero.equippedOffHandId==item.instanceId?EquipmentSlot.OffHand:EquipmentSlot.MainHand;
        equipmentRecord.Show(item,new EquipmentDetailsContext {readOnly=true,origin="hero",heroId=hero.instanceId,slot=slot});
    }
    void OpenPreferences()
    {
        var rows = OpenDialog("DetailsPresentationDialog", T("view"));
        Preference(rows, "compactOverview", preferences.compactOverview, () => preferences.compactOverview = !preferences.compactOverview);
        Preference(rows, "compactSkills", preferences.compactSkills, () => preferences.compactSkills = !preferences.compactSkills);
        Preference(rows, "showSecondary", preferences.showSecondary, () => preferences.showSecondary = !preferences.showSecondary);
        Line(rows, "PortraitSize", T("portraitSize"), true);
        foreach (int size in new[] { 0, 1, 2 })
        { int selected = size; ui.Button("PortraitSize" + size, rows, (preferences.portraitSize == size ? "✓ " : "") + T("size." + size), () => { preferences.portraitSize = selected; preferences.Save(); Layout(); OpenPreferences(); }); }
        ui.Button("RestoreHeroDetailsPresentation", rows, T("restore"), () => { HeroDetailsPreferences.Restore(); preferences = HeroDetailsPreferences.Read(); RefreshData(); OpenPreferences(); });
    }
    void Preference(Transform parent, string id, bool on, Action toggle)
    { ui.Button("DetailsPreference" + id, parent, (on ? "✓ " : "○ ") + T(id), () => { toggle(); preferences.Save(); RefreshData(); OpenPreferences(); }); }
    void OpenActions()
    {
        var rows = OpenDialog("DetailsActionsDialog", T("actions"));
        if (projection.ReadOnly) { Line(rows, "ReadOnlyContext", T("readOnly")); return; }
        var navigationUI = FindObjectOfType<GachaUI>()?.NavigationUI;
        var favorite = ui.Button("DetailsFavorite", rows, T(source.isFavorite ? "unfavorite" : "favorite"), () => { navigationUI?.ToggleFavoriteFromDetails(source.instanceId); CloseDialog(); RefreshData(); });
        favorite.interactable = GameSaveService.Current.activeMission == null;
        var manage = ui.Button("DetailsManageTeam", rows, T("manageTeam"), () => OpenExistingPage(NexusPage.Party));
        manage.interactable = owner.DetailsNavigationAllowed;
        bool editable = TeamPreparationProjection.Editable(GameSaveService.Current, projection.Team);
        var duties = ui.Button("DetailsChangeDuty", rows, T("changeDuty"), () => OpenDuties()); duties.interactable = editable;
        var leader = ui.Button("DetailsMakeLeader", rows, T(projection.Leader ? "leader" : "makeLeader"), () => { navigationUI?.SetLeadershipFromDetails(source.instanceId); CloseDialog(); RefreshData(); }); leader.interactable = editable && !projection.Leader;
        Line(rows, "ActionsContext", T("actionsContext"));
    }
    void OpenDuties()
    {
        var rows = OpenDialog("DetailsDutyDialog", T("changeDuty"));
        foreach (HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty)))
        { var selected = duty; ui.Button("DetailsDuty" + duty, rows, GameText.Get("roster68.duty." + duty), () => { FindObjectOfType<GachaUI>()?.NavigationUI?.SetDutyFromDetails(source.instanceId, selected); CloseDialog(); RefreshData(); }); }
    }
    void OpenExistingPage(NexusPage page)
    {
        if (projection.ReadOnly || !owner.DetailsNavigationAllowed) return;
        var navigationUI = FindObjectOfType<GachaUI>()?.NavigationUI; int team = projection.Team; string id = source.instanceId;
        owner.Hide(); navigationUI?.Show(page);
        if (page == NexusPage.Party && team >= 0) { navigationUI?.TeamsView?.BrowseTeam(team); navigationUI?.TeamsView?.SelectHero(id); }
        if (page == NexusPage.Preparation && team == GameSaveService.Current.activePartyIndex) navigationUI?.PreparationView?.SelectHero(id);
    }
}
