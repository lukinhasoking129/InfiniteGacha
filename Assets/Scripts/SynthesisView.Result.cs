using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class SynthesisView
{
    Image transferGauge;
    RectTransform Dialog(string name, string title)
    {
        CloseModal(); var root = RosterUiElements.Rect(name, transform); RosterUiElements.Stretch(root);
        ui.Plate(root, new Color(.008f, .013f, .025f, .97f)); modal = root.gameObject;
        var safe = RosterUiElements.Rect("SafeArea", root); RosterUiElements.Stretch(safe, 20); safe.gameObject.AddComponent<SafeAreaInset>();
        var frame = ui.Stack("Dialog", safe, false, 20); RosterUiElements.Stretch(frame);
        var header = CompactRow("Heading", frame);
        RosterUiElements.Size(ui.Text("Title", header, title, ui.FontSize + 4, true).transform, -1, -1, 1);
        Action("CancelSynthesis", header, T("cancel"), () => { session.Cancel(); CloseModal(); Refresh(); }, false);
        ui.Scroll("DialogScroll", frame, out var rows); UiPopupLayer.Show(modal); return rows;
    }
    void CloseModal()
    {
        pickerOpen = false;
        if (modal == null) return;
        modal.SetActive(false); Destroy(modal); modal = null; candidateCards.Clear(); pickerScroll = null;
    }
    void OpenConfirmation()
    {
        var rows = Dialog("SynthesisConfirmation", T("confirmTitle"));
        ui.Text("FinalReview", rows, T("finalReview"), ui.FontSize - 1).color = Warning;
        var pair = ui.Stack("ConfirmParticipants", rows, true);
        pair.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
        Participant(pair, SynthesisProjection.Find(Save, session.ReceiverId), false, false, true);
        TransferLink(pair);
        var donor = SynthesisProjection.Find(Save, session.DonorId); Participant(pair, donor, true, false, true);
        BuildPreview(rows);
        ui.Text("EquipmentAtConfirmation", rows, T("equipment"));
        ui.Text("BondAtConfirmation", rows, T("personalBond"));
        // Confirmation stays accessible while the review body scrolls.
        var actions = CompactRow("ConfirmActions", rows.parent.parent.parent);
        var fixedLoss = ui.Text("FixedConfirmationLoss", actions, T("loss", GameText.Arg("hero", donor.displayName)), ui.FontSize - 2);
        fixedLoss.color = Warning; FlexiblePanel(fixedLoss.rectTransform, 1);
        var cancel = Action("CancelIrreversibleSynthesis", actions, T("cancel"), () => { session.Cancel(); CloseModal(); }, false);
        var accept = Action("ConfirmIrreversibleSynthesis", actions, T("confirm", GameText.Arg("hero", donor.displayName)), Confirm, true);
        accept.GetComponent<Image>().color = new Color(.36f, .17f, .16f);
        // Opening clicks cannot carry through. Keyboard default is non-destructive.
        accept.gameObject.AddComponent<SynthesisConfirmationDelay>().Initialize(accept);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cancel.gameObject);
    }
    void OpenConsequences()
    {
        var rows = Dialog("SynthesisConsequences", T("consequences"));
        Section(rows, "possibilities"); ui.Text("FullCompatibility", rows, T("compatibility"));
        ui.Text("FullGrowthHint", rows, T("growthHint")); Divider(rows);
        ui.Text("EquipmentDestination", rows, T("equipment")); ui.Text("PersonalBond", rows, T("personalBond"));
        ui.Text("SocialWarning", rows, T("socialHint")); ui.Text("Protected", rows, T("protections"));
        ui.Text("SeparateOperations", rows, T("separate"));
    }
    void OpenPreferences()
    {
        var rows = Dialog("SynthesisPresentation", T("presentation"));
        void Toggle(string key, bool value, System.Action change)
        { ui.Button("SynthesisPreference_" + key, rows, T(key) + " · " + GameText.Get(value ? "roster91.on" : "roster91.off"), () => { change(); Persist(); OpenPreferences(); }); }
        Toggle("quick", prefs.quick, () => prefs.quick = !prefs.quick);
        Toggle("detailed", prefs.detailed, () => prefs.detailed = !prefs.detailed);
        Toggle("list", prefs.selector.compact, () => prefs.selector.compact = !prefs.selector.compact);
        ui.Button("SynthesisSize", rows, T("size"), () => Choice(T("size"), new[] { GameText.Get("roster91.size.0"), GameText.Get("roster91.size.1"), GameText.Get("roster91.size.2") }, v => { prefs.selector.size = v; Persist(); OpenPreferences(); }));
        ui.Text("PreferencesSafety", rows, T("preferencesSafety"));
        ui.Button("RestoreSynthesisPresentation", rows, T("restore"), () => { prefs = new SynthesisPresentationPreferences(); Persist(); CloseModal(); Refresh(); });
    }
}

/// Only arms pointer/keyboard confirmation after the opening gesture has ended.
public sealed class SynthesisConfirmationDelay : MonoBehaviour
{
    Button button;
    float ready;
    public void Initialize(Button target) { button = target; ready = Time.unscaledTime + .3f; button.interactable = false; }
    void Update()
    {
        if (button == null || Time.unscaledTime < ready || Input.GetMouseButton(0) || Input.touchCount > 0 || Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter) || Input.GetKey(KeyCode.Space)) return;
        button.interactable = true; enabled = false;
    }
}
