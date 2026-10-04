public sealed partial class ExpeditionController
{
    public void StartIntegratedPrologue()
    {
        if (!PrologueFlowRules.Start(GameSaveService.Current, out string message))
        { LastMessage = message; return; }
        if (Run == null) return;
        OpenNewRun(message);
    }
}
