using UnityEngine;
using UnityEngine.UI;

public sealed partial class FtueController
{
    void BuildGuide()
    {
        RectTransform layer = SummonUiElements.Rect("FtueLayer", canvas.transform, Vector2.zero, Vector2.one);
        Canvas overlay = layer.gameObject.AddComponent<Canvas>(); overlay.overrideSorting = true; overlay.sortingOrder = 220;
        layer.gameObject.AddComponent<GraphicRaycaster>();
        layer.gameObject.AddComponent<SafeAreaInset>();
        helpButton = SummonUiElements.Button("FtueHelp", layer, new Vector2(.84f,.905f), new Vector2(.985f,.985f), GameText.Get("ftue.help"), ShowCodex).gameObject;
        Image ribbon = SummonUiElements.Plate("FtueDock", layer, new Vector2(.32f,.89f), new Vector2(.81f,.99f), new Color(.012f,.032f,.060f,.98f));
        dock = ribbon.gameObject;
        dockTitle = SummonUiElements.Label("FtueDockTitle", ribbon.transform, new Vector2(.01f,.12f), new Vector2(.38f,.88f), "", 24);
        Button dockAction = SummonUiElements.Button("FtueAction", ribbon.transform, new Vector2(.40f,.12f), new Vector2(.70f,.88f), "", Primary);
        dockActionLabel = dockAction.GetComponentInChildren<Text>();
        dockExtra = SummonUiElements.Button("FtueSecondary", ribbon.transform, new Vector2(.72f,.12f), new Vector2(.98f,.88f), "", Secondary);
        dockExtraLabel = dockExtra.GetComponentInChildren<Text>();
        dock.SetActive(false);
        Image plate = SummonUiElements.Plate("FtueGuide", layer, new Vector2(.02f,.145f), new Vector2(.34f,.565f), new Color(.012f,.032f,.060f,.97f));
        guide = plate.gameObject;
        AnimeUiPolish.AddVisibleFrame(plate.rectTransform, new Color(.76f,.66f,.4f));
        var layout = guide.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(18,18,14,14); layout.spacing = 10;
        layout.childControlHeight = layout.childControlWidth = true; layout.childForceExpandHeight = false;
        title = FlowLabel(guide.transform, "FtueTitle", 40, 28);
        body = FlowLabel(guide.transform, "FtueBody", 94, 24);
        action = FlowButton(guide.transform, "FtueAction", "", Primary, out actionLabel);
        extra = FlowButton(guide.transform, "FtueSecondary", "", Secondary, out extraLabel);
        Text skipLabel;
        FlowButton(guide.transform, "FtueSkip", GameText.Get("tutorial67.skip"), ConfirmSkipTutorial, out skipLabel);
        guide.SetActive(false);
        SummonUiElements.Button("FtueCollapse", layer, new Vector2(.02f,.57f), new Vector2(.20f,.64f), GameText.Get("ftue.collapse"), () => { compact = !compact; Refresh(); });
    }
    Text FlowLabel(Transform parent, string id, int height, int size)
    {
        Text label = SummonUiElements.Label(id, parent, Vector2.zero, Vector2.one, "", size);
        label.alignment = TextAnchor.MiddleLeft;
        LayoutElement element = label.gameObject.AddComponent<LayoutElement>(); element.preferredHeight = height;
        return label;
    }
    Button FlowButton(Transform parent, string id, string value, UnityEngine.Events.UnityAction callback, out Text label)
    {
        Button button = SummonUiElements.Button(id, parent, Vector2.zero, Vector2.one, value, callback);
        button.gameObject.AddComponent<LayoutElement>().preferredHeight = 72;
        label = button.GetComponentInChildren<Text>();
        return button;
    }
    RectTransform NewModal(string id)
    {
        CloseModal();
        modal = SummonUiElements.Modal(id, canvas);
        modal.GetComponent<Canvas>().sortingOrder = 400;
        RectTransform safe = SummonUiElements.Rect("Safe", modal.transform, Vector2.zero, Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        return safe;
    }
    public void CloseModal()
    {
        if (modal != null) { modal.SetActive(false); Destroy(modal); modal = null; }
        Refresh();
    }
    public void ShowOpening()
    {
        GameSaveData save = GameSaveService.Current;
        if (save.ftue == null) return;
        RectTransform safe = NewModal("FtueOpening");
        RawImage art = SummonUiElements.Rect("OriginalRoomArt", safe, Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>();
        art.texture = Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1"); art.color = new Color(.38f,.43f,.51f); art.raycastTarget = false;
        SummonUiElements.Plate("TextBacking", safe, new Vector2(.16f,.27f), new Vector2(.84f,.76f), new Color(.01f,.025f,.05f,.93f));
        SummonUiElements.Label("OpeningTitle", safe, new Vector2(.20f,.61f), new Vector2(.80f,.72f), GameText.Get("ftue.open.title"), 42);
        SummonUiElements.Label("OpeningText", safe, new Vector2(.22f,.36f), new Vector2(.78f,.59f),
            GameText.Get(save.ftue.openingSlide == 0 ? "ftue.open.body" : "ftue.open.master"), 28);
        SummonUiElements.Button("FtueOpeningNext", safe, new Vector2(.36f,.12f), new Vector2(.64f,.23f), GameText.Get("ftue.next"), NextOpening);
        SummonUiElements.Button("FtueOpeningSkip", safe, new Vector2(.72f,.04f), new Vector2(.96f,.13f), GameText.Get("ftue.skipOpening"), () =>
        { save.ftue.openingSlide = 2; NextOpening(); });
        SummonUiElements.Button("FtueOpeningMetrics", safe, new Vector2(.04f,.04f), new Vector2(.34f,.13f),
            GameText.Get(save.ftue.metricsOptIn ? "ftue.metrics.on" : "ftue.metrics.off"), () =>
            { FtueRules.SetMetrics(save, !save.ftue.metricsOptIn); GameSaveService.Save(); ShowOpening(); });
        SummonUiElements.Button("TutorialSkip", safe, new Vector2(.39f,.04f), new Vector2(.66f,.13f), GameText.Get("tutorial67.skip"), ConfirmSkipTutorial);
    }
    public void NextOpening()
    {
        FtueState state = GameSaveService.Current.ftue;
        if (state == null) return;
        if (!FtuePlayerCommands.NextOpening(GameSaveService.Current)) { ShowOpening(); return; }
        CloseModal(); SaveRefresh();
    }
    public void ShowCodex()
    {
        RectTransform safe = NewModal("FtueCodex");
        SummonUiElements.Label("CodexTitle", safe, new Vector2(.08f,.85f), new Vector2(.88f,.96f), GameText.Get("ftue.codex"), 38);
        RectTransform list = SummonUiElements.Rect("LessonList", safe, new Vector2(.06f,.19f), new Vector2(.33f,.82f));
        Image back = list.gameObject.AddComponent<Image>(); back.color = new Color(.02f,.06f,.09f);
        ScrollRect scroll = list.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false;
        RectTransform viewport = SummonUiElements.Rect("Viewport", list, Vector2.zero, Vector2.one);
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = SummonUiElements.Rect("Content", viewport, new Vector2(0,1), Vector2.one);
        content.pivot = new Vector2(.5f,1);
        var stack = content.gameObject.AddComponent<VerticalLayoutGroup>(); stack.spacing = 8; stack.padding = new RectOffset(8,8,8,8);
        stack.childControlHeight = stack.childControlWidth = true; stack.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport; scroll.content = content;
        Text detail = SummonUiElements.Label("LessonDetail", safe, new Vector2(.39f,.32f), new Vector2(.92f,.78f), GameText.Get("ftue.open.body"), 30);
        foreach (FtueLesson lesson in FtueContent.Definition.lessons)
        {
            FtueLesson captured = lesson; Text ignored;
            FlowButton(content, lesson.id, GameText.Get(lesson.titleKey), () => detail.text = GameText.Get(captured.bodyKey), out ignored);
        }
        GameSaveData save = GameSaveService.Current;
        SummonUiElements.Button("FtueMetrics", safe, new Vector2(.39f,.19f), new Vector2(.92f,.29f),
            GameText.Get(save.ftue != null && save.ftue.metricsOptIn ? "ftue.metrics.on" : "ftue.metrics.off"), () =>
            { if (save.ftue != null) { FtueRules.SetMetrics(save, !save.ftue.metricsOptIn); GameSaveService.Save(); ShowCodex(); } });
        SummonUiElements.Button("FtueResume", safe, new Vector2(.39f,.06f), new Vector2(.66f,.16f), GameText.Get("ftue.resume"), () =>
        { if (save.ftue != null) save.ftue.skipped = false; CloseModal(); SaveRefresh(); });
        SummonUiElements.Button("FtueCodexClose", safe, new Vector2(.69f,.06f), new Vector2(.92f,.16f), GameText.Get("ftue.close"), CloseModal);
    }
    public void ShowDemoEnd()
    {
        RectTransform safe = NewModal("DemoEnd");
        SummonUiElements.Label("DemoTitle", safe, new Vector2(.12f,.74f), new Vector2(.88f,.91f), GameText.Get("ftue.demo.title"), 42);
        SummonUiElements.Label("DemoBody", safe, new Vector2(.20f,.32f), new Vector2(.80f,.69f), GameText.Get("ftue.demo.body"), 28);
        bool hasUrl = !string.IsNullOrWhiteSpace(FtueContent.Definition.wishlistUrl);
        SummonUiElements.Button("DemoWishlist", safe, new Vector2(.22f,.17f), new Vector2(.78f,.28f),
            GameText.Get(hasUrl ? "ftue.demo.wishlist" : "ftue.demo.interest"), () =>
            { if (hasUrl) Application.OpenURL(FtueContent.Definition.wishlistUrl); else if (GameSaveService.Current.ftue != null)
                { GameSaveService.Current.ftue.wishlistSaved = true; GameSaveService.Save(); } });
        SummonUiElements.Button("DemoClose", safe, new Vector2(.32f,.04f), new Vector2(.68f,.14f), GameText.Get("ftue.demo.replay"), CloseModal);
    }
}
