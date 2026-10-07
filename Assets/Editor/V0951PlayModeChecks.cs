using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// Reuses the isolated transaction/touch/capture runner, adding visual composition assertions.
public static class V0951PlayModeChecks
{
    public static void RunBatch() => V095PlayModeChecks.RunPolishBatch();
    public static void RunHeadlessBatch() => V095PlayModeChecks.RunPolishHeadlessBatch();
    static void Check(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    public static void Preview(SynthesisView view)
    {
        string before = JsonUtility.ToJson(GameSaveService.Current);
        var all = view.GetComponentsInChildren<Transform>(true);
        Check(all.Any(t => t.name == "TransferSeal"), "Transfer composition absent");
        Check(view.GetComponentsInChildren<RosterCardFrameGraphic>().Length == 2, "Participant rarity frames absent");
        Check(view.GetComponentsInChildren<RosterMedallionGraphic>().Length == 2, "Class emblems absent");
        Check(!view.GetComponentsInChildren<Button>().Any(b => b.name == "ReceiverDetails"), "Duplicate ficha action in review footer");
        var toggle = view.GetComponentsInChildren<Button>().Single(b => b.name == "CompareAllAttributes");
        var content = all.Single(t => t.name == "CompareAllAttributesContent");
        toggle.onClick.Invoke(); Check(content.gameObject.activeSelf, "Full comparison does not expand");
        toggle.onClick.Invoke(); Check(!content.gameObject.activeSelf, "Full comparison does not collapse");
        Check(before == JsonUtility.ToJson(GameSaveService.Current), "Foldout consumes RNG/changes save");
        var fixedLoss = all.Single(t => t.name == "FooterSafety").GetComponent<Text>();
        Check(fixedLoss.text.Contains(SynthesisProjection.Find(GameSaveService.Current, view.Session.DonorId).displayName), "Fixed loss warning omits material name");
    }
    public static void Confirmation(SynthesisView view)
    {
        var all = view.GetComponentsInChildren<Transform>();
        Check(all.Any(t => t.name == "FixedConfirmationLoss"), "Loss warning scrolls away from confirmation");
        Check(view.GetComponentsInChildren<Button>().Count(b => b.name == "ConfirmIrreversibleSynthesis") == 1, "Duplicate execution button");
    }
    public static void Result(SynthesisView view)
    {
        var all = view.GetComponentsInChildren<Transform>();
        Check(all.Any(t => t.name == "ResultIdentity") && all.Any(t => t.name == "ResultChanges"), "Outcome not composed around recipient");
        Check(all.Single(t => t.name == "Loss").GetComponent<Text>().text.Contains(view.Receipt.donorName), "Outcome hides permanent loss");
        Check(SynthesisProjection.Find(GameSaveService.Current, view.Receipt.donorAppearance.instanceId) == null, "Consumed portrait resurrects material");
        Check(view.GetComponentsInChildren<Camera>(true).Length == 0, "Outcome creates a per-card camera");
    }
}
