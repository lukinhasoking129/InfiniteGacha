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
        Label(heading, "Title", hero.displayName.ToUpperInvariant() + "  •  FEITOS E TÍTULOS", font,
            new Vector2(0, .46f), new Vector2(.75f, 1), 28, Accent);
        Label(heading, "Slots", "TÍTULOS EQUIPADOS  " + (hero.equippedTitleIds?.Count ?? 0) + "/" + FeatRules.TitleSlots(hero),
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
            bool equipped = hero.equippedTitleIds != null && hero.equippedTitleIds.Contains(definition.id);
            RectTransform row = Node("Feat_" + definition.id, content, Vector2.zero, Vector2.one);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 92;
            row.gameObject.AddComponent<Image>().color = unlocked ? new Color(.09f, .17f, .22f, 1) : new Color(.05f, .09f, .13f, 1);
            string scope = definition.scope == "account" ? "CONTA" : "HERÓI";
            string line = (unlocked ? "◆ " : "◇ ") + definition.name + "  ·  " + scope + "  ·  " +
                Math.Min(progress?.count ?? 0, definition.target) + "/" + definition.target;
            Label(row, "Name", line, font, new Vector2(.02f, .50f), new Vector2(.74f, .94f), 20, unlocked ? Accent : new Color(.62f, .69f, .76f));
            Label(row, "Effect", Effect(definition), font, new Vector2(.02f, .06f), new Vector2(.74f, .52f), 17, Color.white);
            string captured = definition.id;
            Button toggle = Button(row, "Equip", equipped ? "REMOVER" : "EQUIPAR", font,
                new Vector2(.77f, .14f), new Vector2(.985f, .86f), () =>
                {
                    if (!FeatRules.EquipTitle(save, hero, captured, out string message)) return;
                    GameSaveService.Save();
                    Show(hero, save, modal, font);
                });
            toggle.interactable = unlocked && hero.isAlive && save.activeMission == null;
            toggle.GetComponent<Image>().color = equipped ? new Color(.36f, .27f, .12f, 1) : new Color(.10f, .30f, .36f, 1);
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
        switch (definition.effect)
        {
            case "attackCategory": return "Dano contra " + CategoryName(definition.category) + " +" + definition.value + "%";
            case "guardCategory": return "Dano recebido de " + CategoryName(definition.category) + " -" + definition.value + "%";
            case "attack": return "Ataque +" + definition.value;
            case "defense": return "Defesa +" + definition.value;
            case "focus": return "Foco +" + definition.value;
            case "speed": return "Velocidade +" + definition.value + "%";
            case "morale": return "Moral inicial +" + definition.value;
            case "maxEnergy": return "Energia máxima +" + definition.value;
            case "social": return "Aprovação do Mestre +" + definition.value + " ao voltar de missão";
            default: return "Efeito indisponível";
        }
    }

    static string CategoryName(string category)
    {
        if (category == "Draconid") return "draconídeos";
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
