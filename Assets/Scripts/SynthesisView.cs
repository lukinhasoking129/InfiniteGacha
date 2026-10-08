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
    Action<string> headingChanged;
    RectTransform layout, bodyRows, donorSlot;
    Text status, phase, footerNote;
    ScrollRect reviewScroll;
    Button review, receiverDetails, presentationOptions, skipPresentation, newSynthesis;
    GameObject modal;
    SynthesisPresentationPreferences prefs;
    SynthesisReceipt receipt;
    readonly SynthesisSession session = new SynthesisSession();
    bool initialized, presenting, preferencesDirty, resultNotSaved, shown;
    float until, lastWidth, savePreferencesAt;
    public bool ManualClock;
    public SynthesisSession Session => session;
    public SynthesisReceipt Receipt => receipt;
    public static string T(string key, params TextArgument[] args) => GameText.Get("synthesis95." + key, args);
    GameSaveData Save => GameSaveService.Current;
    public void Initialize(Font font, Canvas target, Action<bool, string> action, Action exit, Action<string> heading = null)
    {
        canvas = target; finished = action; closed = exit; headingChanged = heading; ui = new RosterUiElements(font, canvas);
        prefs = SynthesisPresentationPreferences.Read(Save); gameObject.AddComponent<SummonUiScope>();
        UiPopupLayer.Install(gameObject); initialized = true;
        GameText.Changed += Rebuild; PlayerAccessibility.Changed += Rebuild;
        Rebuild(); gameObject.SetActive(false);
    }
    public void Open(string receiver = null)
    {
        shown = true;
        prefs = SynthesisPresentationPreferences.Read(Save);
        receipt = string.IsNullOrEmpty(Save.pendingSynthesisReceipt?.receiverId) ? null : Save.pendingSynthesisReceipt;
        session.New(SynthesisProjection.Find(Save, receiver)?.isAlive == true ? receiver : null);
        presenting = false; UiPopupLayer.Show(gameObject);
        if (reviewScroll != null) reviewScroll.verticalNormalizedPosition = 1;
        Refresh();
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
        until = Time.unscaledTime + (prefs.quick ? .45f : 1.6f);
        if (reviewScroll != null) reviewScroll.verticalNormalizedPosition = 1;
        Refresh();
    }
    public void Skip() { presenting = false; Refresh(); }
    public void NewSynthesis()
    {
        if (presenting) return;
        string id = receipt?.receiverId ?? session.ReceiverId;
        if (!AcknowledgeReceipt()) return;
        receipt = null; session.New(SynthesisProjection.Find(Save, id)?.isAlive == true ? id : null);
        if (reviewScroll != null) reviewScroll.verticalNormalizedPosition = 1;
        Refresh();
    }
    public void Close()
    {
        if (receipt != null && !AcknowledgeReceipt()) return;
        receipt = null; session.New(); presenting = false; shown = false; CloseModal(); gameObject.SetActive(false); closed?.Invoke();
    }
    public void Hide() { shown = false; session.Cancel(); CloseModal(); gameObject.SetActive(false); }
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
        var header = CompactRow("Header", layout);
        var titles = ui.Stack("Heading", header);
        FlexiblePanel(titles, 1);
        ui.Text("Title", titles, T("title"), ui.FontSize + 9, true);
        phase = ui.Text("SynthesisPhase", titles, "", ui.FontSize - 2); phase.color = Muted;
        presentationOptions = Action("Presentation", header, T("presentation"), OpenPreferences, false);
        Action("Close", header, T("back"), Close, false);
        var contentScroll = ui.Scroll("SynthesisReviewScroll", layout, out bodyRows);
        reviewScroll = contentScroll;
        contentScroll.scrollSensitivity = 40;
        status = ui.Text("Status", layout, "");
        var footer = CompactRow("Footer", layout);
        footerNote = ui.Text("FooterSafety", footer, T("reviewSafety"), ui.FontSize - 2); footerNote.color = Muted; FlexiblePanel(footerNote.rectTransform, 1);
        receiverDetails = Action("ReceiverDetails", footer, T("receiverDetails"), () => ShowDetails(SynthesisProjection.Find(Save, receipt?.receiverId ?? session.ReceiverId)), false);
        skipPresentation = Action("SkipSynthesisPresentation", footer, T("skip"), Skip, true);
        newSynthesis = Action("NewSynthesis", footer, T("new"), NewSynthesis, true);
        review = Action("Commit", footer, T("reviewAction"), Review, true);
        lastWidth = ((RectTransform)transform).rect.width; Refresh();
        if (wasPicker) OpenPicker(material);
        else if (session.Confirming) OpenConfirmation();
    }
    static void Clear(Transform root)
    { for (int i = root.childCount - 1; i >= 0; i--) { var child = root.GetChild(i); child.gameObject.SetActive(false); Destroy(child.gameObject); } }
    public void Refresh()
    {
        if (!initialized) return;
        float scrollPosition = reviewScroll == null ? 1 : reviewScroll.verticalNormalizedPosition;
        Clear(bodyRows); transferGauge = null;
        review.gameObject.SetActive(receipt == null); review.interactable = session.Blocked(Save) == null;
        skipPresentation.gameObject.SetActive(presenting);
        newSynthesis.gameObject.SetActive(receipt != null && !presenting);
        receiverDetails.interactable = !presenting && SynthesisProjection.Find(Save, receipt?.receiverId ?? session.ReceiverId) != null;
        receiverDetails.gameObject.SetActive(receipt != null && !presenting);
        presentationOptions.interactable = !presenting;
        phase.text = T(receipt != null ? presenting ? "phaseTransfer" : "phaseResult" : session.ReceiverId == null || session.DonorId == null ? "phaseSelect" : "phaseReview");
        if (shown && gameObject.activeInHierarchy) headingChanged?.Invoke(T(receipt == null ? "title" : "result"));
        var material = SynthesisProjection.Find(Save, session.DonorId);
        footerNote.text = receipt != null ? T("lossResult", GameText.Arg("hero", receipt.donorName)) : material != null ? T("loss", GameText.Arg("hero", material.displayName)) : T("reviewSafety");
        footerNote.color = receipt != null || material != null ? Warning : Muted;
        status.text = "";
        if (receipt != null)
        {
            BuildResult();
            if (resultNotSaved && !GameSaveService.LastSaveSucceeded) status.text = T("saveFailed");
            else resultNotSaved = false;
            RestoreReviewScroll(scrollPosition);
            return;
        }
        bool wide = WideReview;
        var columns = ui.Stack("SelectionAndReview", bodyRows, wide);
        var participants = ui.Stack("Participants", columns, true);
        participants.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
        FlexiblePanel(participants, 58);
        Participant(participants, SynthesisProjection.Find(Save, session.ReceiverId), false, true);
        TransferLink(participants);
        donorSlot = Participant(participants, SynthesisProjection.Find(Save, session.DonorId), true, true);
        var preview = ui.Stack("Preview", columns, false, 22); ui.Plate(preview, Panel);
        FlexiblePanel(preview, 42); BuildPreview(preview);
        if (NexusBaseRules.FindFirst(Save, NexusBuildingType.Temple) == null) status.text = T("building");
        RestoreReviewScroll(scrollPosition);
    }
    RectTransform Participant(Transform parent, HeroInstance hero, bool material, bool actions, bool compact = false)
    {
        var card = ui.Stack(material ? "DonorStone" : "ReceiverStone", parent, false, 16);
        ui.Plate(card, Panel); FlexiblePanel(card, 1);
        var label = ui.Text("Role", card, T(material ? receipt == null ? "materialShort" : "consumedShort" : "receiverShort"), 0, true);
        label.color = material ? Warning : ui.Accent;
        ui.Text("RoleFate", card, T(material ? receipt == null ? "willBeConsumed" : "permanentlyConsumed" : "willRemain"), ui.FontSize - 2).color = material ? Warning : Muted;
        var portraitSlot = RosterUiElements.Rect("PortraitSlot", card); RosterUiElements.Size(portraitSlot, PortraitHeight(compact));
        var frame = portraitSlot.gameObject.AddComponent<RosterCardFrameGraphic>(); frame.raycastTarget = false;
        frame.color = hero == null ? new Color(.24f, .32f, .4f) : ui.Rarity(hero.starGrade);
        var portrait = RosterUiElements.Rect("Portrait", portraitSlot).gameObject.AddComponent<RawImage>();
        portrait.raycastTarget = false; RosterUiElements.Stretch(portrait.rectTransform, 10);
        portrait.texture = hero == null ? null : HeroCardPortraitService.LoadCurrent(hero);
        portrait.color = portrait.texture == null ? new Color(.08f, .12f, .2f) : Color.white;
        var aspect = portrait.gameObject.AddComponent<AspectRatioFitter>(); aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = portrait.texture == null ? .8f : (float)portrait.texture.width / portrait.texture.height;
        ui.Text("Hero", card, hero?.displayName ?? T("unselected"), ui.FontSize + 4, true);
        if (hero != null)
        {
            ui.Text("StarsLevel", card, hero.Stars + " · " + T("levelValue", GameText.Arg("level", hero.level))).color = Color.Lerp(ui.Rarity(hero.starGrade), Color.white, .4f);
            ClassEmblem(portraitSlot, hero);
            ui.Text("Class", card, GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)), ui.FontSize - 1).color = Muted;
            int team = HeroRosterProjection.TeamIndex(Save, hero.instanceId);
            ui.Text("TeamDuty", card, TeamLabel(team) + (team >= 0 ? " · " + GameText.Get("roster68.duty." + hero.squadDuty) : ""), ui.FontSize - 2).color = Muted;
        }
        if (actions)
        {
            var row = CompactRow("ParticipantActions", card);
            var choose = ui.Button(material ? "Choose" : "ChooseReceiver", row, T(hero == null ? "chooseShort" : "change"), () => Choose(material)); Style(choose, false);
            var details = ui.Button(material ? "DonorDetails" : "ParticipantDetails", row, T("details"), () => ShowDetails(hero)); Style(details, false); details.interactable = hero != null;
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
    void OnDisable() { shown = false; FlushPreferences(); session.Cancel(); CloseModal(); }
    void OnDestroy() { GameText.Changed -= Rebuild; PlayerAccessibility.Changed -= Rebuild; }
}
