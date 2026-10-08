using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// Agenda and read-only goals. Updates on opening/rotation, no hierarchy polish loop.
public sealed partial class ReturnHubUI : MonoBehaviour
{
    GachaUI owner;
    Canvas canvas;
    GameObject dock, modal;
    RectTransform content;
    Text goals, heading, feedback, buttonLabel;
    float poll;
    int screenWidth, screenHeight, tab, category, codexPage;
    bool weekly;
    GameSaveData observed;
    public bool Visible => modal != null && modal.activeSelf;
    public bool EmbeddedGoals { get; set; }
    public static ReturnHubUI Instance { get; private set; }
    public void Initialize(GachaUI ui, Canvas target)
    {
        owner = ui; canvas = target; Instance = this;
        var safe = SummonUiElements.Rect("ReturnGoalsLayer", target.transform, Vector2.zero, Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>(); dock = safe.gameObject;
        var root = SummonUiElements.Plate("ReturnGoalsDock", safe, new Vector2(.025f,.59f), new Vector2(.34f,.82f), new Color(.014f,.038f,.068f,.94f));
        AnimeUiPolish.AddVisibleFrame(root.rectTransform, new Color(.6f,.72f,.88f,.8f));
        goals = SummonUiElements.Label("ShortTermGoals", root.transform, new Vector2(.06f,.38f), new Vector2(.94f,.95f), "", 23);
        goals.alignment = TextAnchor.MiddleLeft;
        buttonLabel = SummonUiElements.Button("OpenReturnHub", root.transform, new Vector2(.05f,.03f), new Vector2(.95f,.34f), GameText.Get("return.open"), Open).GetComponentInChildren<Text>();
        GameText.Changed += Language; RefreshGoals(); dock.SetActive(false);
    }
    void Language() { RefreshGoals(); if (Visible) Render(); }
    void Update()
    {
        if (owner?.StartupUI == null) return;
        bool available = ReturnRules.Enabled(GameSaveService.Current) && !owner.StartupUI.Visible && !owner.Expedition.ArenaOpen && !(owner.Ceremony?.Busy ?? false) && !FtueRules.Active(GameSaveService.Current);
        dock.SetActive(!EmbeddedGoals && available && owner.NavigationUI.CurrentPage == NexusPage.Nexus && !Visible && !owner.NavigationUI.ReturnDockOccluded);
        if (!available) { if (Visible) Close(); return; }
        poll += Time.unscaledDeltaTime;
        if (poll < 1) return; poll = 0;
        var s = GameSaveService.Current;
        bool changed = !ReferenceEquals(observed, s); observed = s;
        bool rotation = ReturnRules.Refresh(s, DungeonActivityRules.Clock);
        if (changed || rotation || dock.activeSelf) RefreshGoals();
        if (rotation) { GameSaveService.Save(); if (Visible) Render(); }
        if (Visible && (screenWidth != Screen.width || screenHeight != Screen.height)) Render();
    }
    void RefreshGoals()
    {
        if (goals == null) return;
        var s = GameSaveService.Current;
        goals.text = ReturnGoals.Special(s) + "\n" + ReturnGoals.Building(s) + "\n" + ReturnGoals.Advance(s);
        buttonLabel.text = GameText.Get("return.open");
    }
    public void Open()
    {
        if (!ReturnRules.Enabled(GameSaveService.Current) || owner.StartupUI.Visible || owner.Expedition.ArenaOpen || FtueRules.Active(GameSaveService.Current)) return;
        ReturnRules.Refresh(GameSaveService.Current, DungeonActivityRules.Clock); ReturnCodex.Observe(GameSaveService.Current);
        GameSaveService.Save(); tab = 0; weekly = false; Render();
    }
    public void Close()
    { if (modal != null) { modal.SetActive(false); Destroy(modal); modal = null; } }
    void Render()
    {
        Close(); screenWidth = Screen.width; screenHeight = Screen.height;
        modal = SummonUiElements.Modal("ReturnHub", canvas);
        var safe = SummonUiElements.Rect("Safe", modal.transform, Vector2.zero, Vector2.one); safe.gameObject.AddComponent<SafeAreaInset>();
        var card = SummonUiElements.Plate("ReturnCard", safe, new Vector2(.055f,.04f), new Vector2(.945f,.96f), new Color(.014f,.038f,.068f,.99f));
        AnimeUiPolish.AddVisibleFrame(card.rectTransform, new Color(.58f,.73f,.9f));
        heading = SummonUiElements.Label("Title", card.transform, new Vector2(.035f,.88f), new Vector2(.75f,.985f), GameText.Get("return.title"), 32);
        heading.alignment = TextAnchor.MiddleLeft;
        SummonUiElements.Button("CloseReturnHub", card.transform, new Vector2(.8f,.88f), new Vector2(.965f,.985f), GameText.Get("ftue.close"), Close);
        string[] keys = { "return.tasks", "return.codex", "return.events", "return.telemetry" };
        for (int i = 0; i < keys.Length; i++)
        {
            int index = i; float x = .035f + i * .235f;
            var b = SummonUiElements.Button("ReturnTab" + i, card.transform, new Vector2(x,.755f), new Vector2(x + .225f,.865f), GameText.Get(keys[i]), () => { tab = index; Render(); });
            b.GetComponent<Image>().color = i == tab ? new Color(.16f,.28f,.38f) : new Color(.04f,.11f,.17f);
        }
        feedback = SummonUiElements.Label("ReturnFeedback", card.transform, new Vector2(.035f,.025f), new Vector2(.965f,.115f), "", 21);
        var viewport = SummonUiElements.Rect("ReturnScroll", card.transform, new Vector2(.035f,.13f), new Vector2(.965f,.74f));
        viewport.gameObject.AddComponent<Image>().color = new Color(.009f,.022f,.044f,.75f);
        viewport.gameObject.AddComponent<RectMask2D>(); var scroll = viewport.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false; scroll.viewport = viewport;
        content = SummonUiElements.Rect("Content", viewport, new Vector2(0,1), Vector2.one); content.pivot = new Vector2(.5f,1);
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>(); layout.spacing = 12; layout.padding = new RectOffset(12,12,12,12);
        layout.childControlHeight = layout.childControlWidth = true; layout.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        if (tab == 0) Tasks(); else if (tab == 1) Codex(); else if (tab == 2) Events(); else Telemetry();
    }
    RectTransform Row(string id, string title, string body, string action = null, Action click = null, bool enabled = true)
    {
        var row = SummonUiElements.Plate(id, content, Vector2.zero, Vector2.one, new Color(.03f,.08f,.13f,.98f)).rectTransform;
        var size = row.gameObject.AddComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = Mathf.Max(142, NexusCompanionLayout.MinimumPixels(Screen.dpi, GameInput.TouchMode, PlayerAccessibility.TouchButtonPercent) / Mathf.Max(.1f,canvas.scaleFactor) / .74f);
        float right = click == null ? .96f : .74f;
        var name = SummonUiElements.Label("Name", row, new Vector2(.025f,.56f), new Vector2(right,.95f), title, 24); name.alignment = TextAnchor.MiddleLeft;
        var description = SummonUiElements.Label("Body", row, new Vector2(.025f,.06f), new Vector2(right,.55f), body, 22); description.alignment = TextAnchor.MiddleLeft;
        if (click != null) SummonUiElements.Button(id + "Action", row, new Vector2(.77f,.13f), new Vector2(.98f,.87f), action, () => click()).interactable = enabled;
        return row;
    }
    static string Reward(ReturnReward r) => GameText.Get("return.reward", GameText.Arg("gems", r.gems), GameText.Arg("gold", r.gold), GameText.Arg("materials", r.materials));
    void Claim(Func<bool> claim)
    {
        bool ok = claim(); if (ok) { GameSaveService.Save(); owner.currency.RefreshFromSave(); }
        Render(); feedback.text = GameText.Get(ok ? "return.claimed" : "return.notReady");
    }
    void OnDestroy() { GameText.Changed -= Language; Close(); if (dock != null) Destroy(dock); if (Instance == this) Instance = null; }
}
