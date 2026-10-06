using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

// Creation-time theme. No hierarchy scanner or timer. Original code-native UI.
public sealed class RosterUiElements
{
    public readonly Font Font;
    public readonly float Target;
    public readonly int FontSize;
    public readonly AnimeUiTheme Theme;
    public Color Ink => Theme != null ? Theme.ink : new Color(.018f, .027f, .053f, .98f);
    public Color Accent => Theme != null ? Theme.nexusAccent : new Color(.28f, .84f, 1);
    public RosterUiElements(Font font, Canvas canvas)
    {
        Font = font; Theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        var save = GameSaveService.Current;
        FontSize = Mathf.RoundToInt(21 * Mathf.Clamp(save?.accessibilityFontPercent ?? 100, 80, 150) / 100f);
        float density = GameInput.TouchMode && Screen.dpi > 0 ? Mathf.Max(1, Screen.dpi / 160f) : 1;
        Target = Mathf.Max(50, 48 * density / Mathf.Max(.1f, canvas.scaleFactor)) * Mathf.Clamp(save?.accessibilityTouchButtonPercent ?? 100, 100, 150) / 100f;
    }
    public static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false); return (RectTransform)go.transform;
    }
    public static void Stretch(RectTransform rect, float inset = 0)
    { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.one * inset; rect.offsetMax = -Vector2.one * inset; }
    public static LayoutElement Size(Transform rect, float height = -1, float width = -1, float flex = 0)
    {
        var e = rect.GetComponent<LayoutElement>(); if (e == null) e = rect.gameObject.AddComponent<LayoutElement>();
        e.minHeight = e.preferredHeight = height; e.minWidth = e.preferredWidth = width; e.flexibleWidth = flex; return e;
    }
    public RectTransform Stack(string name, Transform parent, bool horizontal = false, int padding = 0)
    {
        var rect = Rect(name, parent);
        HorizontalOrVerticalLayoutGroup group = horizontal ? (HorizontalOrVerticalLayoutGroup)rect.gameObject.AddComponent<HorizontalLayoutGroup>() : rect.gameObject.AddComponent<VerticalLayoutGroup>();
        group.padding = new RectOffset(padding, padding, padding, padding); group.spacing = 10;
        group.childControlHeight = group.childControlWidth = true; group.childForceExpandWidth = true; group.childForceExpandHeight = false;
        return rect;
    }
    public void RowSize(Transform row)
    {var element=Size(row);element.minHeight=Target;element.preferredHeight=-1;}
    public Text Text(string name, Transform parent, string value, int size = 0, bool bold = false)
    {
        var rect = Rect(name, parent); var t = rect.gameObject.AddComponent<Text>();
        t.font = Font; t.fontSize = size > 0 ? size : FontSize; t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        t.color = new Color(.90f, .94f, 1); t.supportRichText = false; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
        t.text = value; var element=Size(rect); element.minHeight=Mathf.Max(t.fontSize*1.5f,30); return t;
    }
    public Image Plate(RectTransform rect, Color? color = null)
    { var i = rect.gameObject.AddComponent<Image>(); i.color = color ?? Ink; return i; }
    public Button Button(string name, Transform parent, string value, UnityAction action, float width = -1)
    {
        var rect = Rect(name, parent); Size(rect, Target, width, width < 0 ? 1 : 0);
        var image = Plate(rect, new Color(.058f, .091f, .15f)); var b = rect.gameObject.AddComponent<Button>(); b.targetGraphic = image;
        var colors = b.colors; colors.normalColor = Color.white; colors.highlightedColor = new Color(.65f,.88f,1); colors.pressedColor = new Color(.32f,.68f,.84f); colors.selectedColor = new Color(.65f,.88f,1); colors.disabledColor = new Color(.5f,.5f,.5f,.6f); colors.fadeDuration = .08f; b.colors = colors;
        var navigation = b.navigation; navigation.mode = Navigation.Mode.Automatic; b.navigation = navigation;
        rect.gameObject.AddComponent<GameAudioUiEmitter>();
        var caption = Text("Label", rect, value, 0, true); caption.alignment = TextAnchor.MiddleCenter; Stretch(caption.rectTransform, 8);
        rect.gameObject.AddComponent<RosterButtonLabelSizer>().Caption=caption;
        b.onClick.AddListener(action); b.onClick.AddListener(() => GameEventBus.Publish(new UiClick(name)));
        return b;
    }
    public InputField Input(string name, Transform parent, string placeholder, UnityAction<string> changed)
    {
        var rect = Rect(name, parent); Size(rect, Mathf.Max(Target,FontSize*1.5f+24), -1, 1); var image = Plate(rect, new Color(.035f,.05f,.083f));
        var input = rect.gameObject.AddComponent<InputField>(); input.targetGraphic = image;
        input.textComponent = Text("InputText", rect, ""); Stretch(input.textComponent.rectTransform, 12);
        var hint = Text("Placeholder", rect, placeholder); hint.color = new Color(.61f,.69f,.79f); Stretch(hint.rectTransform, 12);
        input.placeholder = hint; input.characterLimit = 80; input.onValueChanged.AddListener(changed); return input;
    }
    public ScrollRect Scroll(string name, Transform parent, out RectTransform content, bool layout = true)
    {
        var root = Rect(name, parent); var e = Size(root); e.flexibleHeight = 1; e.flexibleWidth = 1;
        Plate(root, new Color(.014f,.022f,.042f,.6f)); var s = root.gameObject.AddComponent<ScrollRect>();
        var viewport = Rect("Viewport", root); Stretch(viewport); viewport.gameObject.AddComponent<RectMask2D>();
        // A slim mouse gutter; touch keeps a full hit target without a thick luminous thumb.
        float gutter=GameInput.TouchMode ? Target : 22;
        viewport.offsetMax=new Vector2(-gutter,0);
        content = layout ? Stack("Content", viewport, false, 10) : Rect("Content", viewport);
        content.anchorMin = new Vector2(0,1); content.anchorMax = Vector2.one; content.pivot = new Vector2(.5f,1); content.offsetMin = content.offsetMax = Vector2.zero;
        if (layout) content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        s.viewport = viewport; s.content = content; s.horizontal = false; s.movementType = ScrollRect.MovementType.Clamped; s.scrollSensitivity = 42;
        var barRoot = Rect("Scrollbar", root); barRoot.anchorMin = new Vector2(1,0); barRoot.anchorMax = Vector2.one; barRoot.offsetMin=new Vector2(-gutter,0);barRoot.offsetMax=Vector2.zero;
        Plate(barRoot, new Color(.08f,.12f,.18f,.15f)); var handle = Rect("Handle", barRoot); Stretch(handle);
        var thumb=Rect("Thumb",handle);thumb.anchorMin=new Vector2(.5f,0);thumb.anchorMax=new Vector2(.5f,1);thumb.offsetMin=new Vector2(-2,0);thumb.offsetMax=new Vector2(2,0);var hi = Plate(thumb,Color.Lerp(Accent,new Color(.45f,.55f,.65f),.65f));
        var bar = barRoot.gameObject.AddComponent<Scrollbar>(); bar.handleRect = handle; bar.targetGraphic = hi; bar.direction = Scrollbar.Direction.BottomToTop;
        s.verticalScrollbar = bar; s.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        return s;
    }
    public Color Rarity(int stars) => stars <= 2 ? Theme != null ? Theme.bronze : new Color(.7f,.42f,.23f) :
        stars <= 4 ? Theme != null ? Theme.silver : new Color(.72f,.8f,.88f) : stars <= 6 ? Theme != null ? Theme.gold : new Color(.94f,.75f,.35f) : Theme != null ? Theme.diamond : new Color(.4f,.9f,1);
}
