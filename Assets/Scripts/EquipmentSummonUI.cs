using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// Runtime-built equipment altar. It shares the Altar page with hero summons
/// and keeps both modes visually exclusive so buttons never overlap.
public sealed class EquipmentSummonUI : MonoBehaviour
{
    GachaUI owner;
    Font font;
    GameObject selectorRoot, resultsRoot;
    RectTransform content;
    ScrollRect scroll;
    Text status;
    Button heroModeButton, equipmentModeButton, pullOneButton, pullTenButton;
    EquipmentDetailsUI details;
    public EquipmentSummonCeremony Ceremony { get; private set; }
    SummonSpendConfirmation confirmation;
    Canvas canvas;
    public int LastPullCount { get; private set; }
    public bool ConfirmationBusy=>confirmation!=null&&confirmation.Busy;
    bool executing;
    public void PullFromSelection(int count)=>Pull(count);
    public void ClosePresentation(){Ceremony?.Close();confirmation?.Close();details?.Hide();}
    public void HideLegacyControls()
    {selectorRoot.SetActive(false);resultsRoot.SetActive(false);pullOneButton.gameObject.SetActive(false);pullTenButton.gameObject.SetActive(false);}
    bool pageVisible, equipmentMode;

    public void Initialize(GachaUI ui, Canvas canvas)
    {
        owner = ui;
        this.canvas=canvas;
        font = ui.gemsText.font;
        RectTransform selector = Rect("AltarModeSelector", canvas.transform, 0.055f, 0.735f, 0.945f, 0.79f);
        selectorRoot = selector.gameObject;
        heroModeButton = Button(selector, "HeroMode", "HERÓIS", 0, 0, 0.49f, 1, () => owner.SetAltarMode(false));
        equipmentModeButton = Button(selector, "EquipmentMode", "EQUIPAMENTOS", 0.51f, 0, 1, 1, () => owner.SetAltarMode(true));

        RectTransform panel = Rect("EquipmentSummonResults", canvas.transform, 0.055f, 0.19f, 0.945f, 0.72f);
        resultsRoot = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.040f, 0.070f, 1);
        Label(panel, "Heading", "ARSENAL DO NEXUS  •  [F]–[S] NO GACHA  •  [Z] FORA DA INVOCAÇÃO", 0.025f, 0.875f, 0.975f, 0.975f, 15, TextAnchor.MiddleCenter);

        RectTransform scrollRoot = Rect("EquipmentScroll", panel, 0.02f, 0.12f, 0.98f, 0.86f);
        scrollRoot.gameObject.AddComponent<Image>().color = new Color(0.018f, 0.030f, 0.052f, 1);
        scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false; scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 35;
        RectTransform viewport = Rect("Viewport", scrollRoot, 0, 0, 1, 1);
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        content = Rect("Content", viewport, 0, 1, 1, 1);
        content.pivot = new Vector2(0.5f, 1);
        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8; layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlWidth = true; layout.childControlHeight = true;
        layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport; scroll.content = content;
        status = Label(panel, "Status", "O arsenal aguarda uma ordem de invocação.", 0.025f, 0.01f, 0.975f, 0.105f, 12, TextAnchor.MiddleCenter);

        pullOneButton = Button(canvas.transform, "PullEquipmentOnce", "INVOCAR EQUIP. ×1\n100 OURO", 0.29f, 0.055f, 0.485f, 0.145f, () => Pull(1));
        pullTenButton = Button(canvas.transform, "PullEquipmentTen", "INVOCAR EQUIP. ×10\n1000 OURO", 0.515f, 0.055f, 0.71f, 0.145f, () => Pull(10));
        details = gameObject.AddComponent<EquipmentDetailsUI>();
        details.Initialize(canvas, font);
        Ceremony=gameObject.AddComponent<EquipmentSummonCeremony>();Ceremony.Initialize(canvas,details,()=>owner.SummonHub?.Refresh());
        confirmation=gameObject.AddComponent<SummonSpendConfirmation>();
        ShowRecent();
        SetAltarState(false, false);
    }

    public void SetAltarState(bool visible, bool showEquipment)
    {
        pageVisible = visible;
        equipmentMode = showEquipment;
        if (selectorRoot != null) selectorRoot.SetActive(visible);
        if (resultsRoot != null) resultsRoot.SetActive(visible && showEquipment);
        if (pullOneButton != null) pullOneButton.gameObject.SetActive(visible && showEquipment);
        if (pullTenButton != null) pullTenButton.gameObject.SetActive(visible && showEquipment);
        if (heroModeButton != null) heroModeButton.GetComponent<Image>().color = !showEquipment ? SelectedColor() : NormalColor();
        if (equipmentModeButton != null) equipmentModeButton.GetComponent<Image>().color = showEquipment ? SelectedColor() : NormalColor();
        if ((!visible || !showEquipment) && details != null) details.Hide();
        if(!visible||!showEquipment){Ceremony?.Close();confirmation?.Close();}
        RefreshButtons();
        if (visible && showEquipment && content != null && content.childCount == 0) ShowRecent();
    }

    public void RefreshButtons()
    {
        if (owner == null || pullOneButton == null) return;
        pullOneButton.interactable = owner.currency != null && owner.currency.CanAffordGold(EquipmentGachaRules.CostPerPull);
        pullTenButton.interactable = owner.currency != null && owner.currency.CanAffordGold(EquipmentGachaRules.CostPerPull * 10);
    }

    public string Describe() => "Altar de equipamentos: modo=" + equipmentMode + ", visível=" + pageVisible +
        ", itens=" + (GameSaveService.Current.equipmentInventory == null ? 0 : GameSaveService.Current.equipmentInventory.Count) + "\n";

    void Pull(int count)
    {
        if(executing||owner.Ceremony.Busy)return;
        executing=true;try{PullCore(count);}finally{executing=false;}
    }
    void PullCore(int count)
    {
        if(!SummonSelectionProjection.ValidQuantity(true,SummonTier.Standard,count)||GameSaveService.Current.activeMission!=null)return;
        if (!owner.NavigationUI.RequireTutorialAction("ItemSummon")) return;
        if(Ceremony!=null&&Ceremony.Busy||confirmation!=null&&confirmation.Busy)return;
        List<EquipmentInstance> results;
        string message;
        if (!EquipmentGachaRules.Pull(GameSaveService.Current, count, out results, out message, true))
        {
            status.text = message;
            RefreshButtons();
            return;
        }
        GameSaveService.Save();
        owner.RefreshAfterEquipmentChange();
        if(owner.SummonHub==null)RefreshRows(results);
        status.text = message + " Selecione uma peça para ver os detalhes.";
        LastPullCount=count;
        Ceremony.Begin(results,RequestRepeat);
    }
    public void RequestRepeat()
    {
        if(LastPullCount<=0)return;
        int count=LastPullCount,cost=count*EquipmentGachaRules.CostPerPull;
        confirmation.Request(canvas,GameText.Get("summon.repeat.items",GameText.Arg("count",count)),cost,false,
            ()=>GameSaveService.Current.activeMission!=null?SummonHubView.T("mission"):!TutorialNavigationRules.AllowsAction(GameSaveService.Current,"ItemSummon")?GameText.LocalizeLiteral(TutorialRules.Guidance(GameSaveService.Current)):GameSaveService.Current.gold<cost?GameText.Get("summon.repeat.insufficient"):null,
            ()=>{Ceremony.Close();Pull(count);},message=>{status.text=message;Ceremony.ReportRepeatUnavailable(message);});
    }

    void ShowRecent()
    {
        if (content == null) return;
        GameSaveData save = GameSaveService.Current;
        var items = new List<EquipmentInstance>();
        if (save.recentEquipmentIds != null)
            foreach (string id in save.recentEquipmentIds)
            {
                EquipmentInstance item = EquipmentGachaRules.Find(save, id);
                if (item != null) items.Add(item);
            }
        if (items.Count == 0 && save.equipmentInventory != null)
            for (int i = Mathf.Max(0, save.equipmentInventory.Count - 10); i < save.equipmentInventory.Count; i++)
                if (save.equipmentInventory[i] != null) items.Add(save.equipmentInventory[i]);
        RefreshRows(items);
        if (items.Count == 0) status.text = "Use ouro para invocar armas e armaduras.";
    }

    void RefreshRows(List<EquipmentInstance> items)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject old = content.GetChild(i).gameObject;
            old.SetActive(false); Destroy(old);
        }
        if (items == null || items.Count == 0)
        {
            RectTransform empty = Row("EmptyEquipment");
            Label(empty, "Text", "NENHUM EQUIPAMENTO INVOCADO\nOuro é usado somente neste altar.", 0.04f, 0.08f, 0.96f, 0.92f, 14, TextAnchor.MiddleCenter);
        }
        else foreach (EquipmentInstance item in items) AddItemRow(item);
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scroll.StopMovement(); scroll.verticalNormalizedPosition = 1;
        RefreshButtons();
    }

    void AddItemRow(EquipmentInstance item)
    {
        RectTransform row = Row("Equipment_" + item.instanceId);
        Image image = row.GetComponent<Image>();
        Color rankColor = EquipmentAppearanceView.RankColor(item.rank);
        image.color = Color.Lerp(new Color(0.055f, 0.08f, 0.13f, 1), rankColor, 0.18f);
        Button rowButton = row.gameObject.AddComponent<Button>();
        rowButton.targetGraphic = image;
        rowButton.navigation = new Navigation { mode = Navigation.Mode.None };
        rowButton.onClick.AddListener(() => details.Show(item));
        Outline outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = rankColor; outline.effectDistance = new Vector2(2, -2);
        RectTransform icon = Rect("Appearance", row, 0.012f, 0.09f, 0.105f, 0.91f);
        EquipmentAppearanceView.Build(icon, item);
        Label(row, "Name", item.displayName, 0.125f, 0.57f, 0.70f, 0.94f, 15);
        Label(row, "Bonus", EquipmentGachaRules.BonusText(item), 0.125f, 0.27f, 0.78f, 0.57f, 11);
        Label(row, "Status", EquipmentGachaRules.StatusText(GameSaveService.Current, item), 0.125f, 0.04f, 0.78f, 0.28f, 10);
        Text stars = Label(row, "Rank", EquipmentGachaRules.RankTag(item) +
            (item.enhancementLevel > 0 ? "  +" + item.enhancementLevel : "") + "\nDETALHES", 0.79f, 0.12f, 0.975f, 0.88f, 16, TextAnchor.MiddleRight);
        stars.color = rankColor;
    }

    RectTransform Row(string name)
    {
        RectTransform row = Rect(name, content, 0, 1, 1, 1);
        row.gameObject.AddComponent<Image>().color = new Color(0.055f, 0.08f, 0.13f, 1);
        LayoutElement element = row.gameObject.AddComponent<LayoutElement>();
        element.minHeight = element.preferredHeight = 92; element.flexibleHeight = 0;
        return row;
    }

    RectTransform Rect(string name, Transform parent, float xMin, float yMin, float xMax, float yMax)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.layer = parent.gameObject.layer; obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        return rect;
    }

    Text Label(Transform parent, string name, string value, float xMin, float yMin, float xMax, float yMax, int size, TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        Text label = Rect(name, parent, xMin, yMin, xMax, yMax).gameObject.AddComponent<Text>();
        label.font = font; label.text = value; label.fontSize = size; label.alignment = alignment;
        label.color = new Color(0.88f, 0.93f, 0.98f, 1); label.raycastTarget = false;
        label.horizontalOverflow = HorizontalWrapMode.Wrap; label.verticalOverflow = VerticalWrapMode.Truncate;
        return label;
    }

    Button Button(Transform parent, string name, string caption, float xMin, float yMin, float xMax, float yMax, UnityAction action)
    {
        RectTransform rect = Rect(name, parent, xMin, yMin, xMax, yMax);
        Image image = rect.gameObject.AddComponent<Image>(); image.color = NormalColor();
        Button button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None }; button.onClick.AddListener(action);
        Text label = Label(rect, "Label", caption, 0.03f, 0.05f, 0.97f, 0.95f, 14, TextAnchor.MiddleCenter);
        label.fontStyle = FontStyle.Bold; label.resizeTextForBestFit = true; label.resizeTextMinSize = 9; label.resizeTextMaxSize = 14;
        return button;
    }

    static Color NormalColor() => new Color(0.09f, 0.28f, 0.39f, 1);
    static Color SelectedColor() => new Color(0.12f, 0.48f, 0.57f, 1);
}
