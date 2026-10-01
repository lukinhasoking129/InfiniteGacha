using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    sealed class TutorialShortcut
    {
        public Button button;
        public NexusPage? page;
        public string action, caption;
    }
    readonly List<TutorialShortcut> tutorialShortcuts = new List<TutorialShortcut>();
    public bool RequireTutorialPage(NexusPage destination)
    {
        if (TutorialNavigationRules.Allows(GameSaveService.Current, destination)) return true;
        ui.GetComponent<FtueController>()?.ShowNavigationGate(); return false;
    }
    public bool RequireTutorialAction(string action)
    {
        if (TutorialNavigationRules.AllowsAction(GameSaveService.Current, action)) return true;
        ui.GetComponent<FtueController>()?.ShowNavigationGate(); return false;
    }
    void RememberTutorialShortcut(Button button, NexusPage? destination = null, string action = null)
    {
        tutorialShortcuts.Add(new TutorialShortcut { button = button, page = destination, action = action,
            caption = button.GetComponentInChildren<Text>().text });
    }
    public void RefreshTutorialIndicators()
    {
        string[] keys = { "nav.summon", "nav.heroes", "nav.items", "nav.party", "nav.base", "nav.prepare", "nav.tower", "nav.shop" };
        var save = GameSaveService.Current;
        for (int i = 0; i < tabs.Length; i++)
        {
            if (tabs[i] == null) continue;
            bool locked = !TutorialNavigationRules.Allows(save, (NexusPage)i);
            tabs[i].GetComponentInChildren<Text>().text = GameText.Get(keys[i]) +
                (locked ? "\n" + GameText.Get("tutorial67.locked") : i == 3 ? "  " + party.Count + "/5" : "");
            if (locked) tabs[i].GetComponent<Image>().color = new Color(.12f,.14f,.19f,1);
        }
        foreach (var shortcut in tutorialShortcuts)
        {
            bool locked = shortcut.page.HasValue ? !TutorialNavigationRules.Allows(save, shortcut.page.Value) :
                !TutorialNavigationRules.AllowsAction(save, shortcut.action);
            shortcut.button.GetComponentInChildren<Text>().text = GameText.LocalizeLiteral(shortcut.caption) +
                (locked ? "\n" + GameText.Get("tutorial67.locked") : "");
        }
    }
    bool RequireTutorialBuilding(NexusBuildingState building)
    {
        if (building == null) return true;
        if (building.type == NexusBuildingType.Temple) return RequireTutorialAction("Synthesis");
        if (building.type == NexusBuildingType.TrainingGround) return RequireTutorialAction("Training");
        NexusPage? page = BuildingDestination(building.type);
        return page.HasValue ? RequireTutorialPage(page.Value) : RequireTutorialAction("Facilities");
    }
}
