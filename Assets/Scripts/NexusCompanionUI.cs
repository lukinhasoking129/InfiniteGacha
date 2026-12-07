using UnityEngine;
using UnityEngine.UI;

/// Permanent, touch-accessible presentation chrome; event listeners only read gameplay.
public sealed class NexusCompanionUI : MonoBehaviour
{
    GachaUI owner; Canvas canvas; GameObject layer, panel, toast;
    Text toastText, helpCaption, settingsCaption; float until; int observedPlaza;
    RectTransform helpRect, settingsRect, toastRect, toastDismiss; bool arenaLayout;
    Vector2 layoutSize; Rect layoutSafe; bool layoutTouch; int layoutPercent;
    bool firstDeathSeen;
    bool embeddedInBase;
    public void EmbedInBase(bool value) { embeddedInBase = value; RefreshSharedControls(owner?.Expedition?.ArenaOpen == true); }
    void RefreshSharedControls(bool arena)
    {
        bool local = embeddedInBase && !arena;
        helpRect?.gameObject.SetActive(!local && !arena); settingsRect?.gameObject.SetActive(!local && !arena);
        owner?.NavigationUI?.BaseHud?.SetSharedControlsOccluded(arena);
    }
    PreviewRenderer.PreviewHandle preview;
    readonly NexusNoticeInbox inbox = new NexusNoticeInbox();
    public bool HelpVisible => panel != null && panel.activeSelf;
    public int PendingNotices => inbox.Count;
    public static NexusCompanionUI Instance { get; private set; }
    public static bool BlocksWorldInput => MissionReturnSummaryView.AnyVisible || ReturnHubUI.Instance?.Visible == true || Instance != null &&
        (Instance.HelpVisible || Instance.owner?.StartupUI?.InGameSettingsVisible == true ||
        Instance.owner?.Expedition?.ArenaOpen != true && (Instance.owner?.NavigationUI?.SharedNavigation?.ModalVisible == true || Instance.owner?.NavigationUI?.BaseHud?.ModalVisible == true));
    public void Initialize(GachaUI ui, Canvas target)
    {
        owner = ui; canvas = target; Instance = this;
        observedPlaza = NexusBaseRules.CoreLevel(GameSaveService.Current);
        firstDeathSeen = GameSaveService.Current.heroMemorials?.Count > 0;
        var root = SummonUiElements.Rect("NexusCompanionLayer", canvas.transform, Vector2.zero, Vector2.one);
        root.gameObject.AddComponent<SafeAreaInset>();
        var overlay = root.gameObject.AddComponent<Canvas>(); overlay.overrideSorting = true; overlay.sortingOrder = 330;
        root.gameObject.AddComponent<GraphicRaycaster>(); layer = root.gameObject;
        // Density-aware placement is applied in Update; no hover/keyboard required.
        var help = SummonUiElements.Button("PersistentGuide", root, new Vector2(.825f,.905f), new Vector2(.90f,.985f), "", ShowHelp);
        helpRect = (RectTransform)help.transform;
        helpCaption = help.GetComponentInChildren<Text>();
        settingsCaption = SummonUiElements.Button("InGameSettings", root, new Vector2(.912f,.905f), new Vector2(.987f,.985f), "",
            () => { CloseHelp(); owner.StartupUI.OpenInGameSettings(); }).GetComponentInChildren<Text>();
        settingsRect = (RectTransform)settingsCaption.transform.parent;
        var backing = SummonUiElements.Plate("PlazaToast", root, new Vector2(.31f,.72f), new Vector2(.79f,.86f), new Color(.014f,.038f,.068f,.98f));
        toast = backing.gameObject; toastRect=backing.rectTransform;
        toastText = SummonUiElements.Label("NexusPlazaToastText", backing.transform, new Vector2(.04f,.05f), new Vector2(.83f,.95f), "", 23);
        toastDismiss=(RectTransform)SummonUiElements.Button("NexusPlazaToastDismiss", backing.transform, new Vector2(.85f,.12f), new Vector2(.98f,.88f), "×", () => toast.SetActive(false)).transform;
        toast.SetActive(false); GameText.Changed += RefreshLanguage; RefreshLanguage();
        GameEventBus.Subscribe<BuildingCompleted>(Built); GameEventBus.Subscribe<BuildingUpgraded>(Upgraded); GameEventBus.Subscribe<HeroDied>(Died);
    }
    void RefreshLanguage()
    {
        if (helpCaption != null) helpCaption.text = "✦\n" + NexusLivingContent.Name;
        if (settingsCaption != null) settingsCaption.text = GameText.Get("living.settings");
        if (HelpVisible) ShowHelp();
    }
    public void ShowHelp()
    {
        if (owner.StartupUI.Visible) return;
        CloseHelp(); owner.GetComponent<FtueController>()?.OccludeGuide(true);
        panel = SummonUiElements.Modal("PersistentGuideHelp", canvas);
        panel.GetComponent<UiPopupLayer>().Backdrop.color = new Color(.006f,.012f,.028f,.48f);
        var safe = SummonUiElements.Rect("Safe", panel.transform, Vector2.zero, Vector2.one); safe.gameObject.AddComponent<SafeAreaInset>();
        bool touch=GameInput.TouchMode;
        var card = SummonUiElements.Plate("GuideCard", safe, touch?new Vector2(.07f,.045f):new Vector2(.19f,.18f), touch?new Vector2(.93f,.955f):new Vector2(.81f,.85f), new Color(.014f,.038f,.068f,.99f));
        AnimeUiPolish.AddVisibleFrame(card.rectTransform,new Color(.54f,.78f,.85f));
        var portrait = SummonUiElements.Rect("GuideAvatar", card.transform, new Vector2(.03f,.77f), new Vector2(.20f,.95f)).gameObject.AddComponent<RawImage>();
        portrait.raycastTarget = false;
        if (PreviewRenderer.Instance != null) preview = PreviewRenderer.Instance.CreateIselPreview(portrait, 192);
        SummonUiElements.Label("GuideTitle", card.transform, new Vector2(.22f,.78f), new Vector2(.95f,.95f),
            GameText.Get("living.help", GameText.Arg("guide", NexusLivingContent.Name)), 28);
        string tip = inbox.Latest.key == null ? GameText.Get(NexusLivingContent.Tip(GameSaveService.Current, owner.NavigationUI.CurrentPage)) : Present(inbox.Latest);
        float row=NexusCompanionLayout.HelpRow(Screen.safeArea.height,Screen.dpi,touch,PlayerAccessibility.TouchButtonPercent);
        var viewport=SummonUiElements.Rect("GuideTipViewport",card.transform,new Vector2(.08f,.1f+row*2),new Vector2(.92f,.74f));
        viewport.gameObject.AddComponent<Image>().color=Color.clear;viewport.gameObject.AddComponent<RectMask2D>();
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;
        var content=SummonUiElements.Rect("GuideTipContent",viewport,new Vector2(0,1),Vector2.one);content.pivot=new Vector2(.5f,1);
        var context=content.gameObject.AddComponent<Text>();context.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");context.fontSize=25;
        context.color=new Color(.91f,.94f,.97f);context.alignment=TextAnchor.UpperLeft;context.text=tip;context.raycastTarget=false;
        context.gameObject.name="ContextTip";content.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;scroll.content=content;
        SummonUiElements.Button("GuideCodex", card.transform, new Vector2(.08f,.075f+row), new Vector2(.92f,.075f+row*2), GameText.Get("ftue.codex"), () =>
        { CloseHelp(); owner.GetComponent<FtueController>()?.ShowCodex(); });
        SummonUiElements.Button("GuideContext", card.transform, new Vector2(.08f,.05f), new Vector2(.52f,.05f+row), GameText.Get("living.context"), () =>
        { inbox.Push(new NexusNoticeInbox.Notice { key = NexusLivingContent.Tip(GameSaveService.Current, owner.NavigationUI.CurrentPage) }); ShowHelp(); });
        SummonUiElements.Button("GuideClose", card.transform, new Vector2(.56f,.05f), new Vector2(.92f,.05f+row), GameText.Get("ftue.close"), CloseHelp);
    }
    public void CloseHelp()
    {
        if (preview != null && PreviewRenderer.Instance != null) PreviewRenderer.Instance.ReleasePreview(preview); preview = null;
        if (panel != null) { panel.SetActive(false); Destroy(panel); panel = null; }
        if (owner != null) owner.GetComponent<FtueController>()?.OccludeGuide(false);
    }
    void Built(BuildingCompleted value)
    {
        var save = GameSaveService.Current; string name = "";
        if (save.nexusBuildings.Count > 0) name = NexusBuildingCatalog.Get(save.nexusBuildings[save.nexusBuildings.Count - 1]).name;
        inbox.Push(new NexusNoticeInbox.Notice { key = "living.built", subject = name });
    }
    void Upgraded(BuildingUpgraded value)
    {
        if (value.type != NexusBuildingType.NexusCore || value.level <= observedPlaza) return;
        observedPlaza = value.level;
        inbox.Push(new NexusNoticeInbox.Notice { key = "living.plaza", level = value.level });
    }
    void Died(HeroDied value)
    {
        if (firstDeathSeen || owner.Expedition.IsReplayPlayback) return; firstDeathSeen = true;
        string name = GameSaveService.Current.heroes.Find(h => h != null && h.instanceId == value.heroId)?.displayName ?? value.heroId;
        inbox.Push(new NexusNoticeInbox.Notice { key = "living.death", subject = name });
    }
    string Present(NexusNoticeInbox.Notice note) => note.key == "living.plaza" ? NexusLivingContent.PlazaNotice(GameSaveService.Current, note.level) :
        GameText.Get(note.key, GameText.Arg("subject", note.subject));
    void Update()
    {
        if (owner == null || owner.StartupUI == null) return;
        bool playing = !owner.StartupUI.Visible && !owner.SummonPresentationBusy && owner.GetComponent<FtueController>()?.ModalVisible != true;
        bool arena = owner.Expedition.ArenaOpen;
        if (arenaLayout != arena || layoutSize.x != Screen.width || layoutSize.y != Screen.height || layoutSafe != Screen.safeArea || layoutTouch != GameInput.TouchMode || layoutPercent != PlayerAccessibility.TouchButtonPercent)
        {
            RefreshSharedControls(arena);
            arenaLayout = arena;layoutSize=new Vector2(Screen.width,Screen.height);layoutSafe=Screen.safeArea;layoutTouch=GameInput.TouchMode;layoutPercent=PlayerAccessibility.TouchButtonPercent;
            // Combat already owns the top-right pause/retreat cluster; don't cover it.
            float pixels=NexusCompanionLayout.MinimumPixels(Screen.dpi,layoutTouch,layoutPercent);
            NexusCompanionLayout.Corners(layoutSafe.width,layoutSafe.height,pixels,arena,layoutTouch,out var guide,out var settings);
            NexusCompanionLayout.Place(helpRect,guide);NexusCompanionLayout.Place(settingsRect,settings);
            float toastWidth=layoutTouch?.72f:.48f,toastHeight=Mathf.Max(.14f,(pixels+20)/Mathf.Max(1,layoutSafe.height));
            NexusCompanionLayout.Place(toastRect,new Rect((1-toastWidth)/2,.86f-toastHeight,toastWidth,toastHeight));
            float closeWidth=Mathf.Max(.13f,pixels/Mathf.Max(1,layoutSafe.width*toastWidth)),closeHeight=Mathf.Max(.76f,pixels/Mathf.Max(1,layoutSafe.height*toastHeight));
            NexusCompanionLayout.Place(toastDismiss,new Rect(.98f-closeWidth,(1-closeHeight)/2,closeWidth,closeHeight));
            var textMax=toastText.rectTransform.anchorMax;textMax.x=.95f-closeWidth;toastText.rectTransform.anchorMax=textMax;
            if(!arena)owner.NavigationUI.ReserveCompanionHeader(guide.xMin-.015f,layoutTouch&&guide.yMin<.89f);
        }
        layer.SetActive(playing);
        if (!playing || HelpVisible || owner.GetComponent<FtueController>()?.ModalVisible == true) return;
        if (toast.activeSelf && Time.unscaledTime >= until) toast.SetActive(false);
        if (!toast.activeSelf && !owner.Expedition.ArenaOpen && inbox.Pop(out var note))
        { toastText.text = Present(note); toast.SetActive(true); until = Time.unscaledTime + NexusLivingContent.Data.toastSeconds; }
    }
    void OnDestroy()
    {
        GameEventBus.Unsubscribe<BuildingCompleted>(Built); GameEventBus.Unsubscribe<BuildingUpgraded>(Upgraded); GameEventBus.Unsubscribe<HeroDied>(Died);
        GameText.Changed -= RefreshLanguage; CloseHelp(); if (layer != null) Destroy(layer); if (Instance == this) Instance = null;
    }
}
