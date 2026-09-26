using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// Shared UI-only helpers; no campaign state or randomness.
public static class SummonUiElements
{
    public static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var node = new GameObject(name, typeof(RectTransform));
        node.layer = parent.gameObject.layer;
        node.transform.SetParent(parent, false);
        RectTransform rect = node.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, min, max);
        return rect;
    }
    public static Image Plate(string name, Transform parent, Vector2 min, Vector2 max, Color color)
    {
        Image image = Rect(name, parent, min, max).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }
    public static Text Label(string name, Transform parent, Vector2 min, Vector2 max, string value, int size = 22)
    {
        Text text = Rect(name, parent, min, max).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.color = new Color(.91f,.94f,.97f);
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = size;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 12; text.resizeTextMaxSize = size;
        text.raycastTarget = false; text.text = value;
        return text;
    }
    public static Button Button(string name, Transform parent, Vector2 min, Vector2 max, string value, UnityAction action)
    {
        Image plate = Plate(name, parent, min, max, new Color(.06f,.17f,.22f,.98f));
        Button button = plate.gameObject.AddComponent<Button>();
        button.targetGraphic = plate;
        button.onClick.AddListener(action);
        Label("Label", plate.transform, new Vector2(.025f,.08f), new Vector2(.975f,.92f),value,20);
        return button;
    }
    public static GameObject Modal(string name, Canvas canvas)
    {
        Image root = Plate(name, canvas.transform, Vector2.zero, Vector2.one, new Color(.006f,.012f,.028f,1));
        Canvas modal = root.gameObject.AddComponent<Canvas>();
        modal.overrideSorting = true; modal.sortingOrder = 250;
        root.gameObject.AddComponent<GraphicRaycaster>();
        root.transform.SetAsLastSibling();
        return root.gameObject;
    }
}
