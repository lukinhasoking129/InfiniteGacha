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
        var header = ui.Stack("Heading", frame, true); ui.RowSize(header);
        RosterUiElements.Size(ui.Text("Title", header, title, ui.FontSize + 4, true).transform, -1, -1, 1);
        ui.Button("CancelSynthesis", header, T("cancel"), () => { session.Cancel(); CloseModal(); Refresh(); }, 220);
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
        var pair = ui.Stack("ConfirmParticipants", rows, true);
        Participant(pair, SynthesisProjection.Find(Save, session.ReceiverId), false, false);
        var donor = SynthesisProjection.Find(Save, session.DonorId); Participant(pair, donor, true, false);
        ui.Text("IrreversibleWarning", rows, T("loss", GameText.Arg("hero", donor.displayName)), ui.FontSize + 2, true).color = new Color(.99f, .75f, .61f);
        BuildPreview(rows);
        ui.Text("EquipmentAtConfirmation", rows, T("equipment"));
        ui.Text("BondAtConfirmation", rows, T("personalBond"));
        // Confirmation stays accessible while the review body scrolls.
        var actions = ui.Stack("ConfirmActions", rows.parent.parent.parent, true); ui.RowSize(actions);
        var cancel = ui.Button("CancelIrreversibleSynthesis", actions, T("cancel"), () => { session.Cancel(); CloseModal(); });
        var accept = ui.Button("ConfirmIrreversibleSynthesis", actions, T("confirm", GameText.Arg("hero", donor.displayName)), Confirm);
        accept.GetComponent<Image>().color = new Color(.36f, .17f, .16f);
        // Opening clicks cannot carry through. Keyboard default is non-destructive.
        accept.gameObject.AddComponent<SynthesisConfirmationDelay>().Initialize(accept);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cancel.gameObject);
    }
    void OpenConsequences()
    {
        var rows = Dialog("SynthesisConsequences", T("consequences"));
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
    void BuildResult()
    {
        Section(bodyRows, presenting ? "transfer" : "result");
        var pair = ui.Stack("ResultParticipants", bodyRows, true);
        Participant(pair, SynthesisProjection.Find(Save, receipt.receiverId), false, false);
        if (receipt.donorAppearance != null) donorSlot = Participant(pair, receipt.donorAppearance, true, false);
        else
        {
            donorSlot = ui.Stack("ConsumedHero", pair, false, 18); ui.Plate(donorSlot, new Color(.06f, .035f, .047f));
            RosterUiElements.Size(donorSlot, -1, -1, 1);
            ui.Text("Consumed", donorSlot, T("consumed"), 0, true);
            ui.Text("DonorName", donorSlot, receipt.donorName, ui.FontSize + 3, true);
            ui.Text("DonorRank", donorSlot, new string('★', Mathf.Clamp(receipt.donorStars, 1, 7)) + " · " + T("levelValue", GameText.Arg("level", receipt.donorLevel)));
        }
        donorSlot.gameObject.AddComponent<CanvasGroup>();
        ui.Text("PermanentLoss", donorSlot, T("loss", GameText.Arg("hero", receipt.donorName)));
        if (presenting)
        {
            var track = RosterUiElements.Rect("TransferTrack", bodyRows); RosterUiElements.Size(track, 10);
            ui.Plate(track, new Color(.08f, .13f, .19f));
            var energy = RosterUiElements.Rect("TransferEnergy", track); RosterUiElements.Stretch(energy);
            transferGauge = ui.Plate(energy, new Color(.5f, .75f, .86f)); transferGauge.type = Image.Type.Filled;
            transferGauge.fillMethod = Image.FillMethod.Horizontal; transferGauge.fillAmount = 0; transferGauge.raycastTarget = false;
            ui.Text("TransferDescription", bodyRows, T("transferHint")); return;
        }
        Section(bodyRows, "actualChanges"); ui.Text("ActualExperience", bodyRows, T("xpGain", GameText.Arg("xp", receipt.experienceTransferred)));
        foreach (var c in receipt.changes)
            if (c.key == "mentalState") ui.Text("ActualMentalState", bodyRows, T("mentalChange",
                GameText.Arg("before", T("state." + (MentalState)c.before)), GameText.Arg("after", T("state." + (MentalState)c.after))));
            else Delta(bodyRows, c.key, c.before, c.after);
        Section(bodyRows, "skills");
        if (receipt.skills.Count == 0) ui.Text("NoSkillInherited", bodyRows, T("noSkills"));
        foreach (var s in receipt.skills)
        {
            ui.Text("Skill_" + s.key, bodyRows, T(s.key) + " · " + GameText.LocalizeLiteral(s.name) + " · " + T("levelValue", GameText.Arg("level", s.after)), 0, true);
            if (prefs.detailed) ui.Text("SkillEffect", bodyRows, GameText.LocalizeLiteral(s.detail));
        }
        foreach (var t in receipt.traits)
        { ui.Text("InheritedTrait", bodyRows, T("trait") + " · " + GameText.LocalizeLiteral(t.name)); if (prefs.detailed) ui.Text("TraitDescription", bodyRows, GameText.LocalizeLiteral(t.detail)); }
        foreach (var c in receipt.social) ui.Text("SocialChange", bodyRows, c.name + " · " + T(c.key) + " " + c.before + " → " + c.after);
        ui.Text("NoRepetition", bodyRows, T("newHint"));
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
