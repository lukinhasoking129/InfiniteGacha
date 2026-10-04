using UnityEngine;

public sealed partial class FtueController
{
    public void ShowPrologueTransition()
    {
        if (!PrologueFlowRules.Entry(GameSaveService.Current)) return;
        RectTransform safe = NewModal("FtuePrologueTransition");
        SummonUiElements.Plate("PrologueBacking", safe, new Vector2(.15f,.20f), new Vector2(.85f,.83f), new Color(.012f,.032f,.06f,.98f));
        SummonUiElements.Label("PrologueChapter", safe, new Vector2(.20f,.70f), new Vector2(.80f,.79f), GameText.Get("prologue77.entry.title"), 36);
        SummonUiElements.Label("PrologueStory", safe, new Vector2(.22f,.44f), new Vector2(.78f,.66f), GameText.Get("prologue77.transition"), 28);
        SummonUiElements.Button("PrologueBegin", safe, new Vector2(.23f,.30f), new Vector2(.77f,.41f), GameText.Get("prologue77.begin"), () =>
        { CloseModal(); owner.Expedition.StartIntegratedPrologue(); Refresh(); });
        SummonUiElements.Button("PrologueLater", safe, new Vector2(.23f,.22f), new Vector2(.49f,.29f), GameText.Get("ftue.close"), CloseModal);
        SummonUiElements.Button("PrologueSkip", safe, new Vector2(.51f,.22f), new Vector2(.77f,.29f), GameText.Get("tutorial67.skip"), ConfirmSkipTutorial);
    }
    public void ConfirmPrologueReplay()
    {
        RectTransform safe = NewModal("PrologueReplayConfirmation");
        SummonUiElements.Plate("ReplayBacking", safe, new Vector2(.18f,.26f), new Vector2(.82f,.77f), new Color(.012f,.032f,.06f,.98f));
        SummonUiElements.Label("ReplayTitle", safe, new Vector2(.23f,.64f), new Vector2(.77f,.73f), GameText.Get("prologue77.replay.title"), 34);
        SummonUiElements.Label("ReplayExplanation", safe, new Vector2(.24f,.43f), new Vector2(.76f,.62f), GameText.Get("prologue77.replay.body"), 26);
        SummonUiElements.Button("PrologueReplayCancel", safe, new Vector2(.24f,.30f), new Vector2(.49f,.40f), GameText.Get("ftue.close"), CloseModal);
        SummonUiElements.Button("PrologueReplayConfirm", safe, new Vector2(.51f,.30f), new Vector2(.76f,.40f), GameText.Get("prologue77.replay.action"), () =>
        { CloseModal(); owner.Expedition.StartTutorialReplay(); });
    }
}
