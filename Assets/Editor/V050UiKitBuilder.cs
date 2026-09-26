using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Creates editable project assets instead of keeping UI tokens in code.</summary>
public static class V050UiKitBuilder
{
    const string ThemePath = "Assets/Resources/UI/AnimeUiThemeP22.asset";
    const string PrefabFolder = "Assets/Resources/UI/Prefabs";

    [MenuItem("Infinite Gacha/P22/Rebuild UI Kit")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Resources/UI");
        Directory.CreateDirectory(PrefabFolder);
        AnimeUiTheme theme = AssetDatabase.LoadAssetAtPath<AnimeUiTheme>(ThemePath);
        if (theme == null)
        {
            theme = ScriptableObject.CreateInstance<AnimeUiTheme>();
            AssetDatabase.CreateAsset(theme, ThemePath);
        }
        Make("ActionButtonP22", theme, true, "AÇÃO");
        Make("FloatingPanelP22", theme, false, null);
        Make("HeroCardP22", theme, false, "NOME");
        Make("ThinBarP22", theme, false, null);
        Make("ModalP22", theme, false, "MISSÃO");
        Make("TabP22", theme, true, "ABA");
        Make("ListP22", theme, false, null);
        MakeVitalCard(theme);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[V050 UI Kit] Tema e 8 prefabs reutilizáveis disponíveis em Resources/UI.");
    }

    static void Make(string name, AnimeUiTheme theme, bool button, string caption)
    {
        GameObject root = NewRoot(name, theme.ink);
        if (button)
        {
            Button control = root.AddComponent<Button>();
            control.targetGraphic = root.GetComponent<Image>();
            ColorBlock states = control.colors;
            states.normalColor = Color.white;
            states.highlightedColor = new Color(.75f, 1f, 1f);
            states.pressedColor = new Color(.65f, .78f, 1f);
            states.selectedColor = new Color(.80f, .91f, 1f);
            states.disabledColor = new Color(.43f, .45f, .49f, .6f);
            control.colors = states;
            root.AddComponent<LayoutElement>().minHeight = theme.minimumTouchTarget;
        }
        if (name == "ListP22")
        {
            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            layout.spacing = theme.spacing;
            layout.childForceExpandHeight = false;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
        }
        if (!string.IsNullOrEmpty(caption)) AddLabel(root.transform, "Caption", caption, 16, Color.white);
        Save(root, name);
    }

    static void MakeVitalCard(AnimeUiTheme theme)
    {
        GameObject root = NewRoot("VitalCardP22", new Color(.035f, .075f, .115f, .87f));
        root.AddComponent<LayoutElement>().preferredHeight = 50;
        AddLabel(root.transform, "Name", "HERÓI", 13, Color.white);
        AddBar(root.transform, "Health", theme.health);
        AddBar(root.transform, "Mana", theme.mana);
        AddBar(root.transform, "Energy", theme.energy);
        Save(root, "VitalCardP22");
    }

    static GameObject NewRoot(string name, Color color)
    {
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        root.GetComponent<Image>().color = color;
        return root;
    }

    static void AddLabel(Transform parent, string name, string caption, int size, Color color)
    {
        GameObject child = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        child.transform.SetParent(parent, false);
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(.035f, .48f); rect.anchorMax = new Vector2(.98f, .94f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Text text = child.GetComponent<Text>();
        text.text = caption; text.fontSize = size; text.color = color;
        text.alignment = TextAnchor.MiddleLeft;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.raycastTarget = false;
    }

    static void AddBar(Transform parent, string name, Color color)
    {
        GameObject track = NewRoot(name + "Track", new Color(.005f, .017f, .025f, .9f));
        track.transform.SetParent(parent, false);
        RectTransform rect = track.GetComponent<RectTransform>();
        rect.anchorMin = name == "Health" ? new Vector2(.035f, .28f) :
            name == "Mana" ? new Vector2(.035f, .14f) : new Vector2(.79f, .14f);
        rect.anchorMax = name == "Health" ? new Vector2(.98f, .43f) :
            name == "Mana" ? new Vector2(.77f, .24f) : new Vector2(.98f, .24f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        GameObject fill = NewRoot(name + "Fill", color);
        fill.transform.SetParent(track.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
    }

    static void Save(GameObject source, string name)
    {
        PrefabUtility.SaveAsPrefabAsset(source, PrefabFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(source);
    }
}
