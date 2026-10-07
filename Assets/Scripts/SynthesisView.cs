using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Creation-time themed presentation. No campaign RNG, per-card models or
/// periodic global polish. Rules and persistence are delegated to the host.
public sealed partial class SynthesisView : MonoBehaviour
{
    RosterUiElements ui;
    Canvas canvas;
    Action<bool, string> finished;
    Action closed;
    RectTransform layout, bodyRows, donorSlot;
    Text status;
    Button review, receiverDetails, presentationOptions, skipPresentation, newSynthesis;
    GameObject modal;
    SynthesisPresentationPreferences prefs;
    SynthesisReceipt receipt;
    readonly SynthesisSession session = new SynthesisSession();
    bool initialized, presenting, preferencesDirty, resultNotSaved;
    float until, lastWidth, savePreferencesAt;
    public bool ManualClock;
    public SynthesisSession Session => session;
    public SynthesisReceipt Receipt => receipt;
    public static string T(string key, params TextArgument[] args) => GameText.Get("synthesis95." + key, args);
    GameSaveData Save => GameSaveService.Current;
    public void Initialize(Font font, Canvas target, Action<bool, string> action, Action exit)
    {
        canvas = target; finished = action; closed = exit; ui = new RosterUiElements(font, canvas);
        prefs = SynthesisPresentationPreferences.Read(Save); gameObject.AddComponent<SummonUiScope>();
        UiPopupLayer.Install(gameObject); initialized = true;
        GameText.Changed += Rebuild; PlayerAccessibility.Changed += Rebuild;
        Rebuild(); gameObject.SetActive(false);
    }
    public void Open(string receiver = null)
    {
        prefs = SynthesisPresentationPreferences.Read(Save);
        receipt = Save.pendingSynthesisReceipt;
        session.New(SynthesisProjection.Find(Save, receiver)?.isAlive == true ? receiver : null);
        presenting = false; UiPopupLayer.Show(gameObject); Refresh();
    }
    public void Choose(bool material) { if (receipt == null && !presenting) OpenPicker(material); }
    public void Select(string id, bool material)
    {
        string reason = SynthesisProjection.Blocked(Save, SynthesisProjection.Find(Save, id), material, session.ReceiverId);
        if (reason != null) { status.text = T(reason); return; }
        session.Select(id, material); CloseModal(); Refresh();
    }
    public void Review()
    {
        if (receipt != null || presenting) return;
        if (GameSaveService.WriteProtected) { status.text = T("saveBlocked"); return; }
        if (!session.Review(Save)) { status.text = T(session.Blocked(Save) ?? "changed"); return; }
        OpenConfirmation();
    }
    public void Confirm()
    {
        if (receipt != null || presenting) return;
        if (GameSaveService.WriteProtected) { session.Cancel(); CloseModal(); status.text = T("saveBlocked"); return; }
        if (!session.Commit(Save, out var result, out string message))
        { CloseModal(); Refresh(); status.text = string.IsNullOrEmpty(message) ? T("changed") : GameText.LocalizeLiteral(message); return; }
        receipt = result; CloseModal(); GameEventBus.Publish(new UiConfirm("synthesize_hero"));
        // Host saves the receipt AND the committed operation before animation begins.
        finished?.Invoke(true, T("completed", GameText.Arg("hero", result.receiverName)));
        resultNotSaved = !GameSaveService.LastSaveSucceeded;
        presenting = GameSaveService.LastSaveSucceeded && !PlayerAccessibility.ReduceMotion;
        until = Time.unscaledTime + (prefs.quick ? .45f : 1.6f); Refresh();
    }
    public void Skip() { presenting = false; Refresh(); }
    public void NewSynthesis()
    {
        if (presenting) return;
        string id = receipt?.receiverId ?? session.ReceiverId;
        if (!AcknowledgeReceipt()) return;
        receipt = null; session.New(SynthesisProjection.Find(Save, id)?.isAlive == true ? id : null); Refresh();
    }
    public void Close()
    {
        if (receipt != null && !AcknowledgeReceipt()) return;
        receipt = null; session.New(); presenting = false; CloseModal(); gameObject.SetActive(false); closed?.Invoke();
    }
    public void Hide() { session.Cancel(); CloseModal(); gameObject.SetActive(false); }
    bool AcknowledgeReceipt()
    {
        var pending = Save.pendingSynthesisReceipt; Save.pendingSynthesisReceipt = null;
        GameSaveService.Save();
        if (GameSaveService.LastSaveSucceeded) return true;
        Save.pendingSynthesisReceipt = pending; resultNotSaved = true; status.text = T("saveFailed"); return false;
    }
    void Persist() { SchedulePreferences(); FlushPreferences(); }
    void SchedulePreferences()
    { Save.synthesisPresentation = prefs; preferencesDirty = true; savePreferencesAt = Time.unscaledTime + .35f; }
    void FlushPreferences()
    { if (!preferencesDirty) return; preferencesDirty = false; GameSaveService.Save(); }
    void ShowDetails(HeroInstance hero)
    {
        if (hero == null) return;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.ShowReadOnly(hero);
        else status.text = GameText.Get("roster68.unavailable");
    }
    void Rebuild()
    {
        if (!initialized) return;
        bool wasPicker = pickerOpen, material = pickerMaterial;
        CloseModal(); ui = new RosterUiElements(ui.Font, canvas);
        if (layout != null) { layout.parent.gameObject.SetActive(false); Destroy(layout.parent.gameObject); }
        var safe = RosterUiElements.Rect("SafeArea", transform); RosterUiElements.Stretch(safe, 14); safe.gameObject.AddComponent<SafeAreaInset>();
        layout = ui.Stack("ChamberLayout", safe, false, 16); RosterUiElements.Stretch(layout);
        var header = ui.Stack("Header", layout, true); ui.RowSize(header);
        var heading = ui.Text("Title", header, T("title"), ui.FontSize + 7, true); RosterUiElements.Size(heading.transform, -1, -1, 1);
        presentationOptions = ui.Button("Presentation", header, T("presentation"), OpenPreferences, Mathf.Max(200, ui.FontSize * 10));
        ui.Button("Close", header, T("back"), Close, Mathf.Max(160, ui.FontSize * 8));
        var contentScroll = ui.Scroll("SynthesisReviewScroll", layout, out bodyRows);
        contentScroll.scrollSensitivity = 40;
        status = ui.Text("Status", layout, "");
        var footer = ui.Stack("Footer", layout, true); ui.RowSize(footer);
        review = ui.Button("Commit", footer, T("review"), Review);
        skipPresentation = ui.Button("SkipSynthesisPresentation", footer, T("skip"), Skip);
        newSynthesis = ui.Button("NewSynthesis", footer, T("new"), NewSynthesis);
        receiverDetails = ui.Button("ReceiverDetails", footer, T("details"), () => ShowDetails(SynthesisProjection.Find(Save, receipt?.receiverId ?? session.ReceiverId)));
        lastWidth = ((RectTransform)transform).rect.width; Refresh();
        if (wasPicker) OpenPicker(material);
        else if (session.Confirming) OpenConfirmation();
    }
    static void Clear(Transform root)
    { for (int i = root.childCount - 1; i >= 0; i--) { var child = root.GetChild(i); child.gameObject.SetActive(false); Destroy(child.gameObject); } }
    public void Refresh()
    {
        if (!initialized) return; Clear(bodyRows);
        review.gameObject.SetActive(receipt == null); review.interactable = session.Blocked(Save) == null;
        skipPresentation.gameObject.SetActive(presenting);
        newSynthesis.gameObject.SetActive(receipt != null && !presenting);
        receiverDetails.interactable = !presenting && SynthesisProjection.Find(Save, receipt?.receiverId ?? session.ReceiverId) != null;
        presentationOptions.interactable = !presenting;
        status.text = "";
        if (receipt != null)
        {
            BuildResult();
            if (resultNotSaved && !GameSaveService.LastSaveSucceeded) status.text = T("saveFailed");
            else resultNotSaved = false;
            return;
        }
        bool wide = !GameInput.TouchMode && ((RectTransform)transform).rect.width >= 1100;
        var columns = ui.Stack("SelectionAndReview", bodyRows, wide);
        var participants = ui.Stack("Participants", columns, true);
        RosterUiElements.Size(participants, -1, -1, 1);
        Participant(participants, SynthesisProjection.Find(Save, session.ReceiverId), false, true);
        donorSlot = Participant(participants, SynthesisProjection.Find(Save, session.DonorId), true, true);
        var preview = ui.Stack("Preview", columns, false, 16); ui.Plate(preview, new Color(.026f, .038f, .064f));
        RosterUiElements.Size(preview, -1, -1, 1); BuildPreview(preview);
        if (NexusBaseRules.FindFirst(Save, NexusBuildingType.Temple) == null) status.text = T("building");
    }
    RectTransform Participant(Transform parent, HeroInstance hero, bool material, bool actions)
    {
        var card = ui.Stack(material ? "DonorStone" : "ReceiverStone", parent, false, 14);
        ui.Plate(card, new Color(.035f, .046f, .072f)); RosterUiElements.Size(card, -1, -1, 1);
        var label = ui.Text("Role", card, T(material ? receipt == null ? "donor" : "consumed" : "receiver"), 0, true);
        label.color = material ? new Color(.96f, .67f, .56f) : new Color(.6f, .87f, .93f);
        var portraitSlot = RosterUiElements.Rect("PortraitSlot", card); RosterUiElements.Size(portraitSlot, ui.FontSize * 8.5f);
        var portrait = RosterUiElements.Rect("Portrait", portraitSlot).gameObject.AddComponent<RawImage>();
        portrait.raycastTarget = false; RosterUiElements.Stretch(portrait.rectTransform);
        portrait.texture = hero == null ? null : HeroCardPortraitService.LoadCurrent(hero);
        portrait.color = portrait.texture == null ? new Color(.08f, .12f, .2f) : Color.white;
        var aspect = portrait.gameObject.AddComponent<AspectRatioFitter>(); aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = portrait.texture == null ? .8f : (float)portrait.texture.width / portrait.texture.height;
        var name = ui.Text("Hero", card, hero?.displayName ?? T("unselected"), ui.FontSize + 2, true);
        if (hero != null)
        {
            name.color = ui.Rarity(hero.starGrade);
            ui.Text("StarsLevel", card, hero.Stars + " · " + T("levelValue", GameText.Arg("level", hero.level)));
            ui.Text("Class", card, GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)));
            int team = HeroRosterProjection.TeamIndex(Save, hero.instanceId);
            ui.Text("TeamDuty", card, TeamLabel(team) + (team >= 0 ? " · " + GameText.Get("roster68.duty." + hero.squadDuty) : ""));
        }
        if (actions)
        {
            ui.Button(material ? "Choose" : "ChooseReceiver", card, T("choose"), () => Choose(material));
            var details = ui.Button(material ? "DonorDetails" : "ParticipantDetails", card, T("details"), () => ShowDetails(hero)); details.interactable = hero != null;
        }
        return card;
    }
    string TeamLabel(int team)
    {
        if (team < 0) return GameText.Get("roster91.free");
        string name = Save.partyPresets != null && team < Save.partyPresets.Count ? Save.partyPresets[team].name : "";
        return HeroRosterLayout.IsDefaultTeamName(name, team + 1) ? GameText.Get("roster91.teamNumber", GameText.Arg("number", team + 1)) :
            GameText.Get("roster91.team", GameText.Arg("number", team + 1), GameText.Arg("name", name));
    }
    void Section(Transform rows, string key) { var t = ui.Text("Section_" + key, rows, T(key), ui.FontSize + 2, true); t.color = new Color(.73f, .85f, .9f); }
    void Delta(Transform rows, string key, int before, int after)
    { ui.Text("Delta_" + key, rows, T("delta", GameText.Arg("label", T(key)), GameText.Arg("before", before), GameText.Arg("after", after), GameText.Arg("delta", (after >= before ? "+" : "") + (after - before)))); }
    void BuildPreview(Transform rows)
    {
        var p = SynthesisProjection.Create(Save, SynthesisProjection.Find(Save, session.ReceiverId), SynthesisProjection.Find(Save, session.DonorId));
        if (p == null) { Section(rows, "start"); ui.Text("EmptyHint", rows, T("emptyHint")); return; }
        Section(rows, "guaranteed"); Delta(rows, "strength", p.receiver.strength, p.receiver.strength + p.transfer.strength);
        Delta(rows, "intelligence", p.receiver.intelligence, p.receiver.intelligence + p.transfer.intelligence);
        Delta(rows, "resistance", p.receiver.resistance, p.receiver.resistance + p.transfer.resistance);
        Delta(rows, "agility", p.receiver.agility, p.receiver.agility + p.transfer.agility);
        if (p.receiver.potentialRevealed) Delta(rows, "potential", p.receiver.potential, Mathf.Min(100, p.receiver.potential + p.transfer.potential));
        ui.Text("TransferredExperience", rows, T("xpGain", GameText.Arg("xp", p.experience)));
        ui.Text("LevelVariation", rows, T("growthHint"));
        Section(rows, "possibilities"); ui.Text("SkillChance", rows, T("chance", GameText.Arg("skill", p.skillChance), GameText.Arg("trait", p.traitChance)));
        ui.Text("Compatibility", rows, T("compatibility"));
        Section(rows, "consequences"); ui.Text("Loss", rows, T("loss", GameText.Arg("hero", p.donor.displayName)));
        ui.Text("Mental", rows, T("mental", GameText.Arg("stress", p.stress), GameText.Arg("trauma", p.trauma)));
        ui.Button("ReviewMore", rows, T("more"), OpenConsequences);
    }
    void LateUpdate()
    {
        if (!initialized) return;
        if (preferencesDirty && Time.unscaledTime >= savePreferencesAt) FlushPreferences();
        if (presenting && !ManualClock)
        {
            float t = Mathf.Clamp01((until - Time.unscaledTime) / (prefs.quick ? .45f : 1.6f));
            if (donorSlot != null) donorSlot.GetComponent<CanvasGroup>().alpha = t;
            if (transferGauge != null) transferGauge.fillAmount = 1 - t;
            if (t <= 0) Skip();
        }
        float width = ((RectTransform)transform).rect.width;
        if (Mathf.Abs(width - lastWidth) > 10) Rebuild();
        if (pickerOpen && pickerScroll != null && Mathf.Abs(pickerScroll.viewport.rect.width - 16 - pickerWidth) > 2) ReflowCandidates();
    }
    void OnDisable() { FlushPreferences(); session.Cancel(); CloseModal(); }
    void OnDestroy() { GameText.Changed -= Rebuild; PlayerAccessibility.Changed -= Rebuild; }
}
