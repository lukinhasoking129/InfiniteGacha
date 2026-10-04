using UnityEngine;

public sealed partial class FtueController
{
    public void ContinueTutorial()
    {
        CloseModal();
        if (!FtueRules.Active(GameSaveService.Current))
        { owner.NavigationUI.Show(TutorialNavigationRules.RecommendedPage(GameSaveService.Current)); return; }
        if (CurrentStep == FtueStep.Opening) { introShown = true; ShowOpening(); }
        else { compact = false; Refresh(); Primary(); }
    }
    string CurrentInstruction()
    {
        var save = GameSaveService.Current;
        if (!FtueRules.Active(save)) return GameText.LocalizeLiteral(TutorialRules.Guidance(save));
        if (PrologueFlowRules.Entry(save)) return GameText.Get("prologue77.entry.title") + "\n" + GameText.Get("prologue77.entry.body");
        var lesson = FtueContent.Lesson(save.ftue.step);
        return GameText.Get(lesson.titleKey) + "\n" + GameText.Get(lesson.bodyKey);
    }
    public void ShowNavigationGate()
    {
        if (!TutorialNavigationRules.Pending(GameSaveService.Current)) return;
        RectTransform safe = NewModal("TutorialNavigationGate");
        modal.GetComponent<UnityEngine.UI.Image>().color = new Color(.006f,.012f,.028f,.35f);
        SummonUiElements.Plate("Backing", safe, new Vector2(.18f,.19f), new Vector2(.82f,.83f), new Color(.012f,.032f,.060f,.98f));
        SummonUiElements.Label("GateTitle", safe, new Vector2(.23f,.70f), new Vector2(.77f,.79f), GameText.Get("tutorial67.gate.title"), 34);
        SummonUiElements.Label("GateInstruction", safe, new Vector2(.24f,.44f), new Vector2(.76f,.68f),
            GameText.Get("tutorial67.gate.body", GameText.Arg("step", CurrentInstruction())), 25);
        SummonUiElements.Button("TutorialContinue", safe, new Vector2(.26f,.33f), new Vector2(.74f,.42f), GameText.Get("tutorial67.continue"), ContinueTutorial);
        SummonUiElements.Button("TutorialSkip", safe, new Vector2(.26f,.22f), new Vector2(.55f,.31f), GameText.Get("tutorial67.skip"), ConfirmSkipTutorial);
        SummonUiElements.Button("TutorialGateBack", safe, new Vector2(.57f,.22f), new Vector2(.74f,.31f), GameText.Get("ftue.close"), CloseModal);
    }
    public void ConfirmSkipTutorial()
    {
        if (!TutorialNavigationRules.Pending(GameSaveService.Current)) return;
        RectTransform safe = NewModal("TutorialSkipConfirmation");
        SummonUiElements.Plate("Backing", safe, new Vector2(.18f,.26f), new Vector2(.82f,.77f), new Color(.012f,.032f,.060f,.98f));
        SummonUiElements.Label("SkipTitle", safe, new Vector2(.23f,.64f), new Vector2(.77f,.73f), GameText.Get("tutorial67.skip.title"), 34);
        SummonUiElements.Label("SkipExplanation", safe, new Vector2(.24f,.43f), new Vector2(.76f,.62f), GameText.Get("tutorial67.skip.body"), 26);
        SummonUiElements.Button("TutorialSkipCancel", safe, new Vector2(.24f,.30f), new Vector2(.49f,.40f), GameText.Get("tutorial67.skip.cancel"), () =>
        { CloseModal(); if (CurrentStep == FtueStep.Opening && FtueRules.Active(GameSaveService.Current)) ShowOpening(); });
        SummonUiElements.Button("TutorialSkipConfirm", safe, new Vector2(.51f,.30f), new Vector2(.76f,.40f), GameText.Get("tutorial67.skip.confirm"), () =>
        {
            TutorialNavigationRules.SkipExplicitly(GameSaveService.Current);
            CloseModal(); SaveRefresh(); owner.NavigationUI.RefreshTutorialIndicators(); owner.RefreshAfterEquipmentChange();
        });
    }
}
