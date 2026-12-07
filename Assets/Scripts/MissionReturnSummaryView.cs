using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Scrollable, safe-area mission receipt. No reward or development mutation.
public sealed partial class MissionReturnSummaryView : MonoBehaviour
{
    public static bool AnyVisible => active != null && active.Visible;
    static MissionReturnSummaryView active;
    MissionReturnSummary receipt;
    Action<MissionReturnSummary> continueAction;
    RectTransform rows;
    Text title, subtitle;
    Button continueButton;
    AnimeUiTheme theme;
    public bool Visible => gameObject.activeInHierarchy;
    public MissionReturnSummary Receipt => receipt;
    public static MissionReturnSummaryView Create(Canvas canvas, Action<MissionReturnSummary> onContinue)
    {
        var root = SummonUiElements.Modal("MissionReturnSummary", canvas);
        var view = root.AddComponent<MissionReturnSummaryView>();
        view.continueAction = onContinue; view.Build(); root.SetActive(false); return view;
    }
    public void Show(MissionReturnSummary value)
    {
        if(receipt!=value && rows!=null){rows.anchoredPosition=Vector2.zero;expandedHeroDescriptions.Clear();}
        detailedReturn=TowerPresentationPreferences.Read(GameSaveService.Current).detailedResult;
        receipt = value; active = this; UiPopupLayer.Show(gameObject);
        GameText.Changed -= Refresh; GameText.Changed += Refresh; Refresh();
        PlayerAccessibility.Changed-=Refresh;PlayerAccessibility.Changed+=Refresh;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }
    public void Hide() { gameObject.SetActive(false); GameText.Changed -= Refresh;PlayerAccessibility.Changed-=Refresh; if (active == this) active = null; }
    void OnDestroy() { GameText.Changed -= Refresh;PlayerAccessibility.Changed-=Refresh; if (active == this) active = null; }
    void Build()
    {
        gameObject.AddComponent<SummonUiScope>();
        theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        GetComponent<UiPopupLayer>().Backdrop.color = new Color(.006f, .012f, .028f, .98f);
        var safe = SummonUiElements.Rect("ReturnSafeArea", transform, Vector2.zero, Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        var panel = SummonUiElements.Plate("ReturnPanel", safe, new Vector2(.06f,.04f), new Vector2(.94f,.96f),
            theme != null ? theme.ink : new Color(.012f,.020f,.045f,1));
        var group = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        group.padding = new RectOffset(24,24,20,20); group.spacing = 12;
        group.childControlHeight = group.childControlWidth = true; group.childForceExpandHeight = false;
        title = Label("ReturnTitle", panel.transform, "", 30);
        subtitle = Label("ReturnActivity", panel.transform, "", 22);
        BuildReturnControls(panel.transform);
        var scrollNode = SummonUiElements.Rect("ReturnScroll", panel.transform, Vector2.zero, Vector2.one);
        scrollNode.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
        var viewport = SummonUiElements.Plate("ReturnViewport", scrollNode, Vector2.zero, Vector2.one, new Color(.025f,.045f,.074f,1));
        viewport.gameObject.AddComponent<RectMask2D>();
        rows = SummonUiElements.Rect("ReturnRows", viewport.transform, new Vector2(0,1), Vector2.one);
        rows.pivot = new Vector2(.5f,1);
        var list = rows.gameObject.AddComponent<VerticalLayoutGroup>(); list.spacing = 12;
        list.padding = new RectOffset(18,18,14,14); list.childControlHeight = list.childControlWidth = true; list.childForceExpandHeight = false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = scrollNode.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false;
        scroll.viewport = viewport.rectTransform; scroll.content = rows;
        continueButton = SummonUiElements.Button("ContinueMissionReturn", panel.transform, Vector2.zero, Vector2.one, "", () =>
        { GameEventBus.Publish(new UiConfirm()); continueAction?.Invoke(receipt); });
        var size = continueButton.gameObject.AddComponent<LayoutElement>();
        float scale = GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
        size.preferredHeight = size.minHeight = GameInput.TouchMode ? Mathf.Max(72, 48 * Mathf.Max(160, Screen.dpi) / 160 / Mathf.Max(.1f,scale)) : 72;
        continueButton.GetComponentInChildren<Text>().fontSize = 22;
        continueButton.GetComponentInChildren<Text>().resizeTextForBestFit=false;
        continueButton.gameObject.AddComponent<RosterButtonLabelSizer>().Caption=continueButton.GetComponentInChildren<Text>();
        var navigation = continueButton.navigation; navigation.mode = Navigation.Mode.None; continueButton.navigation = navigation;
        AnimeUiPolish.AddVisibleFrame(continueButton.transform, theme != null ? theme.nexusAccent : new Color(.22f,.86f,1));
    }
    void Refresh()
    {
        if (receipt == null) return;
        Vector2 priorScroll = rows.anchoredPosition;
        title.text = GameText.Get("missionReturn." + (receipt.victory ? "victory" : "returned"));
        title.fontSize=Mathf.RoundToInt(30*PlayerAccessibility.FontPercent/100f);subtitle.fontSize=Mathf.RoundToInt(22*PlayerAccessibility.FontPercent/100f);
        subtitle.text = GameText.Get("missionReturn." + receipt.activityKey, GameText.Arg("floor", receipt.floor));
        RefreshReturnControls();
        continueButton.GetComponentInChildren<Text>().text = GameText.Get("missionReturn.continue");
        continueButton.GetComponentInChildren<Text>().fontSize=Mathf.RoundToInt(22*PlayerAccessibility.FontPercent/100f);
        foreach (Transform child in rows) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        Label("RewardsHeading", rows, GameText.Get("missionReturn.rewards"), 24);
        BuildRewardGrid();
        int rewardRows = 0;
        rewardRows += Reward("gold", receipt.gold, MissionRewardIcon.Kind.Gold);
        rewardRows += Reward("gems", receipt.gems, MissionRewardIcon.Kind.Gem);
        rewardRows += Reward("materials", receipt.materials, MissionRewardIcon.Kind.Material);
        rewardRows += Reward("refund", receipt.refundedGold, MissionRewardIcon.Kind.Gold);
        rewardRows += Reward("supplies", receipt.supplies, MissionRewardIcon.Kind.Material);
        rewardRows += Reward("essence", receipt.essence, MissionRewardIcon.Kind.Gem);
        rewardRows += Reward("seals", receipt.seals, MissionRewardIcon.Kind.Gem);
        rewardRows += Reward("cores", receipt.cores, MissionRewardIcon.Kind.Gem);
        foreach (var item in receipt.loot)
        {
            RewardRow(item.equipment ? item.itemName : RankedMaterialRules.MaterialLabel(item.materialKind),
                item.quantity, item.equipment ? MissionRewardIcon.Kind.Item : MissionRewardIcon.Kind.Material); rewardRows++;
        }
        if (rewardRows == 0) Label("NoRewards", rows, GameText.Get("missionReturn.noRewards"), 21);
        Label("DevelopmentHeading", rows, CombatHudView.T("participantsChanged"), 24);
        if (receipt.heroes.Count == 0) Label("NoHeroChanges", rows, GameText.Get("missionReturn.noNews"), 22);
        foreach (var hero in receipt.heroes)BuildChangedHero(hero);
        Canvas.ForceUpdateCanvases(); LayoutRebuilder.ForceRebuildLayoutImmediate(rows);
        rows.anchoredPosition = priorScroll;
    }
    int Reward(string key, int quantity, MissionRewardIcon.Kind icon)
    { if (quantity <= 0) return 0; RewardRow(GameText.Get("missionReturn." + key), quantity, icon); return 1; }
    void RewardRow(string name, int quantity, MissionRewardIcon.Kind kind)
    {
        var row = SummonUiElements.Rect("RewardRow", rewardGrid, Vector2.zero, Vector2.one);
        var group = row.gameObject.AddComponent<HorizontalLayoutGroup>(); group.spacing = 14;
        group.padding=new RectOffset(12,12,10,10);row.gameObject.AddComponent<Image>().color=new Color(.045f,.08f,.12f,1);
        group.childControlHeight = group.childControlWidth = true; group.childForceExpandWidth = false;
        var icon = SummonUiElements.Rect("RewardIcon", row, Vector2.zero, Vector2.one);
        icon.gameObject.AddComponent<LayoutElement>().preferredWidth = 40;
        var graphic = icon.gameObject.AddComponent<MissionRewardIcon>(); graphic.kind = kind;
        graphic.color = kind == MissionRewardIcon.Kind.Gold ? new Color(.95f,.77f,.36f) : new Color(.42f,.82f,.94f);
        graphic.raycastTarget = false;
        var label = Label("RewardLabel", row, name + "  +" + quantity, 22);
        label.GetComponent<LayoutElement>().flexibleWidth = 1;
    }
    static Text Label(string name, Transform parent, string value, int size)
    {
        var text = SummonUiElements.Label(name, parent, Vector2.zero, Vector2.one, value, size);
        text.alignment = TextAnchor.MiddleLeft; text.resizeTextForBestFit = false;
        text.fontSize = Mathf.RoundToInt(size * PlayerAccessibility.FontPercent / 100f);
        text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
        text.gameObject.AddComponent<LayoutElement>().minHeight = text.fontSize * 1.6f;
        return text;
    }
}
