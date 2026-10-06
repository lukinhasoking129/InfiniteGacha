using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Class medallion used by summon and roster cards.</summary>
public static class HeroClassBadgeUI
{
    public static void Build(Transform parent, HeroInstance hero, Font font, Vector2 anchorMin, Vector2 anchorMax, Color rarity)
    {
        if (parent == null) return;
        Transform old = parent.Find("ClassEmblem");
        if (old != null) UnityEngine.Object.Destroy(old.gameObject);
        GameObject root = new GameObject("ClassEmblem", typeof(RectTransform), typeof(Image));
        root.layer = parent.gameObject.layer;
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Image outer = root.GetComponent<Image>();
        outer.color = Color.Lerp(new Color(0.035f, 0.025f, 0.022f, 1f), rarity, 0.45f);
        outer.raycastTarget = false;
        Outline outline = root.AddComponent<Outline>();
        outline.effectColor = new Color(rarity.r, rarity.g, rarity.b, 1f);
        outline.effectDistance = new Vector2(2f, -2f);

        Image inner = Shape(root.transform, "MedallionField", 0.15f, 0.15f, 0.85f, 0.85f,
            new Color(0.018f, 0.022f, 0.035f, 1f));
        inner.rectTransform.localRotation = Quaternion.Euler(0, 0, 45f);
        Image north = Shape(root.transform, "North", 0.47f, 0.57f, 0.53f, 0.89f, rarity);
        Image south = Shape(root.transform, "South", 0.47f, 0.11f, 0.53f, 0.43f, rarity);
        Image west = Shape(root.transform, "West", 0.11f, 0.47f, 0.43f, 0.53f, rarity);
        Image east = Shape(root.transform, "East", 0.57f, 0.47f, 0.89f, 0.53f, rarity);
        north.rectTransform.localRotation = south.rectTransform.localRotation = Quaternion.Euler(0, 0, 0);
        west.rectTransform.localRotation = east.rectTransform.localRotation = Quaternion.Euler(0, 0, 0);
        Text symbol = Rect("ClassCode", root.transform, 0.18f, 0.18f, 0.82f, 0.82f).gameObject.AddComponent<Text>();
        symbol.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        symbol.text = Code(hero); symbol.alignment = TextAnchor.MiddleCenter; symbol.fontStyle = FontStyle.Bold;
        symbol.fontSize = 12; symbol.resizeTextForBestFit = true; symbol.resizeTextMinSize = 7; symbol.resizeTextMaxSize = 14;
        symbol.color = Color.white; symbol.raycastTarget = false;
        root.transform.SetAsLastSibling();
    }

    public static string Code(HeroInstance hero)
    {
        string value = hero == null ? "Novato" : HeroRosterQuery.Class(hero);
        string lower = value.ToLowerInvariant();
        if (lower.Contains("novat")) return "N";
        if (lower.Contains("aprendiz")) return "A";
        if (lower.Contains("mago") || lower.Contains("arc") || lower.Contains("feit")) return "M";
        if (lower.Contains("arque") || lower.Contains("atir") || lower.Contains("bated")) return "R";
        if (lower.Contains("guard") || lower.Contains("escud")) return "G";
        if (lower.Contains("curand") || lower.Contains("sacer") || lower.Contains("suport")) return "+";
        if (lower.Contains("espad") || lower.Contains("duel") || lower.Contains("lance")) return "V";
        if (hero != null && !hero.isCombatant) return "C";
        return string.IsNullOrWhiteSpace(value) ? "?" : value.Substring(0, 1).ToUpperInvariant();
    }

    static Image Shape(Transform parent, string name, float x0, float y0, float x1, float y1, Color color)
    {
        Image image = Rect(name, parent, x0, y0, x1, y1).gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false; return image;
    }

    static RectTransform Rect(string name, Transform parent, float x0, float y0, float x1, float y1)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.layer = parent.gameObject.layer; obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }
}
