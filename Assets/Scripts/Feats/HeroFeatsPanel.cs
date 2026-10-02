using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// A compact, touch-safe subpage of the existing hero details modal.
public static class HeroFeatsPanel
{
    const string RootName = "HeroFeatsPanel";
    static readonly Color Ink = new Color(0.025f, 0.043f, 0.070f, 1f);
    static readonly Color Accent = new Color(0.37f, 0.78f, 0.86f);
    static readonly Dictionary<int, List<GameObject>> hiddenControls = new Dictionary<int, List<GameObject>>();

    public static void Hide(Transform modal)
    {
        Transform root = modal == null ? null : modal.Find(RootName);
        if (root != null) root.gameObject.SetActive(false);
        if (modal != null && hiddenControls.TryGetValue(modal.GetInstanceID(), out List<GameObject> hidden))
        {
            foreach (GameObject control in hidden) if (control != null) control.SetActive(true);
            hiddenControls.Remove(modal.GetInstanceID());
        }
    }

    public static void Show(HeroInstance hero, GameSaveData save, Transform modal, Font font)
    {
        if (hero == null || save == null || modal == null || font == null) return;
        Transform previous = modal.Find(RootName);
        if (previous != null)
        {
            previous.name = "HeroFeatsPanel_Retired";
            previous.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(previous.gameObject);
        }
        RectTransform root = Node(RootName, modal, Vector2.zero, Vector2.one);
        root.gameObject.AddComponent<SafeAreaInset>();
        root.gameObject.AddComponent<Image>().color = Ink;
        RectTransform heading = Node("Heading", root, new Vector2(.055f, .82f), new Vector2(.94f, .96f));
        Label(heading, "Title", hero.displayName.ToUpperInvariant() + "  •  " + GameText.Get("feats.heading"), font,
            new Vector2(0, .46f), new Vector2(.75f, 1), 28, Accent);
        Label(heading, "Status", GameText.Get("feats.summary", GameText.Arg("count", FeatRules.ActiveTitleCount(save, hero))),
            font, new Vector2(0, 0), new Vector2(.75f, .52f), 20, Color.white);
        Button close = Button(heading, "Close", "VOLTAR", font, new Vector2(.79f, .14f), new Vector2(1, .88f), () => Hide(modal));
        close.GetComponent<Image>().color = new Color(.16f, .32f, .40f, 1);

        RectTransform viewport = Node("Viewport", root, new Vector2(.055f, .08f), new Vector2(.94f, .80f));
        viewport.gameObject.AddComponent<Image>().color = new Color(.025f, .067f, .10f, 1);
        viewport.gameObject.AddComponent<RectMask2D>();
        ScrollRect scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 35;
        scroll.viewport = viewport;
        RectTransform content = Node("Entries", viewport, new Vector2(0, 1), new Vector2(1, 1));
        content.pivot = new Vector2(.5f, 1);
        content.anchoredPosition = Vector2.zero;
        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 7; layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlHeight = true; layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;

        foreach (FeatDefinition definition in FeatRules.All)
        {
            FeatProgress progress = FeatRules.Progress(save, hero, definition);
            bool unlocked = progress != null && progress.unlocked;
            RectTransform row = Node("Feat_" + definition.id, content, Vector2.zero, Vector2.one);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 92;
            row.gameObject.AddComponent<Image>().color = unlocked ? new Color(.09f, .17f, .22f, 1) : new Color(.05f, .09f, .13f, 1);
            string scope = GameText.Get(definition.scope == "account" ? "feats.scope.account" : "feats.scope.hero");
            string line = (unlocked ? "◆ " : "◇ ") + definition.name + "  ·  " + scope + "  ·  " +
                Math.Min(progress?.count ?? 0, definition.target) + "/" + definition.target;
            Label(row, "Name", line, font, new Vector2(.02f, .58f), new Vector2(.98f, .98f), 20, unlocked ? Accent : new Color(.62f, .69f, .76f));
            int gemReward = GemIncomeRules.FeatReward(definition);
            Label(row, "Status", GameText.Get(unlocked ? "feats.active" : "feats.locked") +
                (gemReward > 0 && !unlocked ? " · " + GameText.Get("production71.featReward", GameText.Arg("gems", gemReward)) : ""),
                font, new Vector2(.02f, .32f), new Vector2(.98f, .58f), 15, unlocked ? Accent : Color.gray);
            Label(row, "Effect", Effect(definition), font, new Vector2(.02f, .02f), new Vector2(.98f, .32f), 17, Color.white);
        }
        if (!hiddenControls.ContainsKey(modal.GetInstanceID()))
        {
            var hidden = new List<GameObject>();
            foreach (Transform child in modal)
            {
                if (child == root || !child.gameObject.activeSelf) continue;
                hidden.Add(child.gameObject);
                child.gameObject.SetActive(false);
            }
            hiddenControls.Add(modal.GetInstanceID(), hidden);
        }
        root.SetAsLastSibling();
    }

    static string Effect(FeatDefinition definition)
    {
        string effect = definition.condition == "mounted" ? "mountedSpeed" : definition.effect;
        return GameText.Get("feats.effect." + effect, GameText.Arg("value", FeatRules.PermanentValue(definition)),
            GameText.Arg("category", CategoryName(definition.category)));
    }

    static string CategoryName(string category)
    {
        if (category == "Draconid") return GameText.Get("feats.category.draconid");
        return Enum.TryParse(category, out WorldEnemyArchetype archetype) ?
            WorldGenerationRules.EnemyFamilyName(archetype) : category;
    }

    static RectTransform Node(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    static Text Label(Transform parent, string name, string value, Font font, Vector2 min, Vector2 max, int size, Color color)
    {
        Text text = Node(name, parent, min, max).gameObject.AddComponent<Text>();
        text.font = font; text.fontSize = size; text.text = value; text.color = color;
        text.alignment = TextAnchor.MiddleLeft; text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 11; text.resizeTextMaxSize = size; text.raycastTarget = false;
        return text;
    }

    static Button Button(Transform parent, string name, string value, Font font, Vector2 min, Vector2 max, Action action)
    {
        RectTransform rect = Node(name, parent, min, max);
        Image image = rect.gameObject.AddComponent<Image>(); image.color = new Color(.1f, .3f, .36f, 1);
        Button button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image;
        button.onClick.AddListener(() => action());
        Text label = Label(rect, "Text", value, font, Vector2.zero, Vector2.one, 19, Color.white);
        label.alignment = TextAnchor.MiddleCenter;
        return button;
    }
}
