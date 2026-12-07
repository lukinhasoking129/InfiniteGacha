using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    sealed class TutorialShortcut
    {
        public Button button;
        public NexusPage? page;
        public string action, caption, captionKey;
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
    void RememberTutorialShortcut(Button button, NexusPage? destination = null, string action = null, string captionKey = null)
    {
        tutorialShortcuts.Add(new TutorialShortcut { button = button, page = destination, action = action,
            caption = button.GetComponentInChildren<Text>().text, captionKey = captionKey });
    }
    public void RefreshTutorialIndicators()
    {
        string[] keys = { "nav.summon", "nav.heroes", "nav.items", "nav.party", "nav.base", "nav.prepare", "nav.tower", "nav.shop" };
        var save = GameSaveService.Current;
        if (sharedNavigation != null) sharedNavigation.RefreshDestinations();
        for (int i = 0; i < tabs.Length; i++)
        {
            if (sharedNavigation != null) break; // Shared buttons have compact locks; explanation lives in More/gate.
            if (tabs[i] == null) continue;
            bool locked = !TutorialNavigationRules.Allows(save, (NexusPage)i);
            FeatureAvailabilityUI.Apply(tabs[i],GameText.Get(keys[i])+(i==3 && !locked?"  "+party.Count+"/5":""),
                new FeatureAvailability(!locked,TutorialUnlockCondition(save)),allowContinuation:locked);
            if (locked) tabs[i].GetComponent<Image>().color = new Color(.12f,.14f,.19f,1);
        }
        foreach (var shortcut in tutorialShortcuts)
        {
            bool locked = shortcut.page.HasValue ? !TutorialNavigationRules.Allows(save, shortcut.page.Value) :
                !TutorialNavigationRules.AllowsAction(save, shortcut.action);
            var access=locked?new FeatureAvailability(false,TutorialUnlockCondition(save)):
                shortcut.action=="Synthesis"?FeatureAvailabilityRules.For(save,GatedFeature.Synthesis):new FeatureAvailability(true);
            FeatureAvailabilityUI.Apply(shortcut.button,string.IsNullOrEmpty(shortcut.captionKey)?GameText.LocalizeLiteral(shortcut.caption):GameText.Get(shortcut.captionKey),access,allowContinuation:locked);
        }
    }
    static string TutorialUnlockCondition(GameSaveData save) => GameText.Get("access84.tutorialStep",GameText.Arg("step",
        FtueRules.Active(save)?GameText.Get(FtueContent.Lesson(save.ftue.step).titleKey):GameText.Get("access84.legacy."+TutorialRules.Stage(save))));
    bool RequireTutorialBuilding(NexusBuildingState building)
    {
        if (building == null) return true;
        if (building.type == NexusBuildingType.Temple) return RequireTutorialAction("Synthesis");
        if (building.type == NexusBuildingType.TrainingGround) return RequireTutorialAction("Training");
        NexusPage? page = BuildingDestination(building.type);
        return page.HasValue ? RequireTutorialPage(page.Value) : RequireTutorialAction("Facilities");
    }
}
