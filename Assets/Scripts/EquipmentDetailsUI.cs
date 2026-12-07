using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// Full equipment record. The preview is assembled from UI geometry so every
/// persistent item has a recognizable silhouette without external textures.
public sealed class EquipmentDetailsUI : MonoBehaviour
{
    GameObject root;
    RectTransform preview;
    Text nameText, rarityText, recordText, bonusText, appearanceText, descriptionText;
    Button improveButton, maintenanceButton, rankUpButton;
    EquipmentInstance shownItem;
    Action changed;
    Font font;
    EquipmentDetailsView modern;
    public EquipmentDetailsView DetailsView => modern;
    public bool Visible=>root!=null&&root.activeInHierarchy;
    public void ShowFromSummon(EquipmentInstance item)
    { if(modern!=null){Show(item,new EquipmentDetailsContext {origin="summon"});return;} Show(item); }
    // Consultation from a read-only hero context cannot expose maintenance,
    // improvement or rank-up on a detached item.
    public void ShowReadOnly(EquipmentInstance item)
    {
        if (item == null) return;
        if(modern!=null){Show(item,new EquipmentDetailsContext {readOnly=true,origin="consultation"});return;}
        Show(JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item)));
        improveButton.interactable = maintenanceButton.interactable = rankUpButton.interactable = false;
    }
    void Update()
    {
        if (!Visible || !Input.GetKeyDown(KeyCode.Escape) || UiPopupLayer.LastClosedFrame == Time.frameCount) return;
        var own = root.GetComponent<Canvas>();
        foreach (var canvas in own.rootCanvas.GetComponentsInChildren<Canvas>())
            if (canvas.isActiveAndEnabled && canvas.overrideSorting && canvas.sortingOrder > own.sortingOrder &&
                (modern==null||!canvas.transform.IsChildOf(modern.transform))) return;
        if(modern==null||!modern.Back())Hide();
    }
    void OnDestroy() { if (root != null) Destroy(root); }

    public void Initialize(Canvas canvas, Font sourceFont, string rootName = "EquipmentDetails", Action onChanged = null)
    {
        font = sourceFont;
        changed = onChanged;
        RectTransform overlay = Rect(rootName, canvas.transform, 0, 0, 1, 1);
        root = overlay.gameObject;
        Image shade = overlay.gameObject.AddComponent<Image>();
        shade.color = new Color(0.006f, 0.013f, 0.025f, 1f);

        // The isolated baseline method is the only opt-in for the prior record.
        if(!GameSaveService.IsValidationSession || !Array.Exists(Environment.GetCommandLineArgs(),a=>a=="V111BaselineChecks.RunBatch"||a=="V111PlayModeChecks.RunBaselineBatch"))
        {
            modern=root.AddComponent<EquipmentDetailsView>();modern.Initialize(this,sourceFont);
            root.SetActive(false);UiPopupLayer.Install(root);return;
        }

        RectTransform panel = Rect("Record", overlay, 0.045f, 0.055f, 0.955f, 0.945f);
        Image panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = new Color(0.025f, 0.045f, 0.075f, 1f);
        Outline panelOutline = panel.gameObject.AddComponent<Outline>();
        panelOutline.effectColor = new Color(0.22f, 0.60f, 0.78f, 0.9f);
        panelOutline.effectDistance = new Vector2(2, -2);

        nameText = Label(panel, "Name", "EQUIPAMENTO", 0.035f, 0.845f, 0.75f, 0.965f, 28);
        nameText.fontStyle = FontStyle.Bold;
        nameText.resizeTextForBestFit = true;
        nameText.resizeTextMinSize = 17;
        nameText.resizeTextMaxSize = 28;
        Button(panel, "Close", "FECHAR  ×", 0.79f, 0.86f, 0.965f, 0.95f, Hide);

        RectTransform previewCard = Rect("PreviewCard", panel, 0.035f, 0.16f, 0.39f, 0.82f);
        Image previewBackground = previewCard.gameObject.AddComponent<Image>();
        previewBackground.color = new Color(0.012f, 0.025f, 0.043f, 1f);
        preview = Rect("GeneratedAppearance", previewCard, 0.10f, 0.08f, 0.90f, 0.92f);
        rarityText = Label(panel, "Rarity", "", 0.035f, 0.055f, 0.39f, 0.145f, 20, TextAnchor.MiddleCenter);
        rarityText.fontStyle = FontStyle.Bold;

        recordText = Label(panel, "RecordData", "", 0.43f, 0.61f, 0.965f, 0.82f, 15);
        bonusText = Label(panel, "Bonuses", "", 0.43f, 0.48f, 0.965f, 0.60f, 17);
        bonusText.fontStyle = FontStyle.Bold;
        appearanceText = Label(panel, "AppearanceText", "", 0.43f, 0.265f, 0.965f, 0.47f, 14);
        descriptionText = Label(panel, "DescriptionText", "", 0.43f, 0.13f, 0.965f, 0.255f, 14);
        improveButton = Button(panel, "ImproveEquipment", "MELHORAR +1", 0.40f, 0.045f, 0.58f, 0.12f, ImproveShown);
        maintenanceButton = Button(panel, "MaintainEquipment", "MANUTENÇÃO", 0.60f, 0.045f, 0.78f, 0.12f, MaintainShown);
        rankUpButton = Button(panel, "RankUpEquipment", "SUBIR RANK", 0.80f, 0.045f, 0.965f, 0.12f, RankUpShown);
        root.SetActive(false);
        UiPopupLayer.Install(root);
    }

    public void Show(EquipmentInstance item)
    {
        if (root == null || item == null) return;
        if(modern!=null){Show(item,new EquipmentDetailsContext {origin="inventory"});return;}
        shownItem = item;
        for (int i = preview.childCount - 1; i >= 0; i--)
        {
            GameObject old = preview.GetChild(i).gameObject;
            old.SetActive(false);
            Destroy(old);
        }
        EquipmentAppearanceView.Build(preview, item);
        Color rarity = EquipmentAppearanceView.RankColor(item.rank);
        nameText.text = item.displayName;
        nameText.color = rarity;
        rarityText.text = EquipmentGachaRules.RankTag(item) + (item.enhancementLevel > 0 ? "  •  MELHORIA +" + item.enhancementLevel : "");
        rarityText.color = rarity;
        recordText.text = "REGISTRO DO NEXUS\n" +
            "TIPO  " + EquipmentGachaRules.KindText(item) + "\n" +
            "STATUS  " + EquipmentGachaRules.StatusText(GameSaveService.Current, item) + "\n" +
            "CONDIÇÃO  " + EquipmentGachaRules.PhysicalConditionText(item) + "\n" +
            "ESTADO  " + item.condition + "\n" +
            "ORIGEM  " + item.origin + "\n" +
            "MATERIAL  " + item.material;
        bonusText.text = "ATRIBUTOS\n" + EquipmentGachaRules.BonusText(item);
        appearanceText.text = "APARÊNCIA\n" + item.appearance;
        descriptionText.text = "DESCRIÇÃO\n" + item.description;
        var access=FeatureAvailabilityRules.For(GameSaveService.Current,GatedFeature.Reinforcement);
        bool usable=GameSaveService.Current.activeMission==null;
        FeatureAvailabilityUI.Apply(improveButton,"MELHORAR +1",access,usable);
        FeatureAvailabilityUI.Apply(maintenanceButton,"MANUTENÇÃO",access,usable);
        FeatureAvailabilityUI.Apply(rankUpButton,"SUBIR RANK",access,usable);
        UiPopupLayer.Show(root);
    }

    public void Show(EquipmentInstance item,EquipmentDetailsContext context)
    {if(root==null||item==null)return;if(modern==null){Show(item);return;}UiPopupLayer.Show(root);modern.Show(item,context);}
    public void NotifyChanged() => changed?.Invoke();

    void ImproveShown()
    {
        if (shownItem == null) return;
        string message;
        bool success = EquipmentGachaRules.TryImprove(GameSaveService.Current, shownItem.instanceId, out message);
        if (GameSaveService.Current != null) GameSaveService.Current.nexusEventText = message;
        if (success)
        {
            GameSaveService.Save();
            changed?.Invoke();
            Show(shownItem);
        }
        else if (descriptionText != null) descriptionText.text = "MELHORIA INDISPONÍVEL\n" + message + "\n\n" + shownItem.description;
    }

    void MaintainShown()
    {
        if (shownItem == null) return;
        string message;
        bool success = EquipmentGachaRules.TryMaintain(GameSaveService.Current, shownItem.instanceId, out message);
        if (GameSaveService.Current != null) GameSaveService.Current.nexusEventText = message;
        if (success)
        {
            GameSaveService.Save();
            changed?.Invoke();
            Show(shownItem);
        }
        else if (descriptionText != null) descriptionText.text = "MANUTENÇÃO INDISPONÍVEL\n" + message + "\n\n" + shownItem.description;
    }

    void RankUpShown()
    {
        if (shownItem == null) return;
        bool success = EquipmentGachaRules.TryRankUp(GameSaveService.Current, shownItem.instanceId, out string message);
        if (GameSaveService.Current != null) GameSaveService.Current.nexusEventText = message;
        if (success)
        {
            GameSaveService.Save();
            changed?.Invoke();
            Show(shownItem);
        }
        else if (descriptionText != null) descriptionText.text = "ASCENSÃO INDISPONÍVEL\n" + message + "\n\n" + shownItem.description;
    }

    public void Hide()
    {
        if(root!=null&&root.activeSelf)modern?.Closed();
        if (root != null) root.SetActive(false);
    }

    RectTransform Rect(string name, Transform parent, float xMin, float yMin, float xMax, float yMax)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.layer = parent.gameObject.layer;
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        return rect;
    }

    Text Label(Transform parent, string name, string value, float xMin, float yMin, float xMax, float yMax, int size,
        TextAnchor alignment = TextAnchor.MiddleLeft)
    {
        Text label = Rect(name, parent, xMin, yMin, xMax, yMax).gameObject.AddComponent<Text>();
        label.font = font;
        label.text = value;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = new Color(0.86f, 0.92f, 0.98f, 1f);
        label.raycastTarget = false;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        return label;
    }

    Button Button(Transform parent, string name, string caption, float xMin, float yMin, float xMax, float yMax, UnityAction action)
    {
        RectTransform rect = Rect(name, parent, xMin, yMin, xMax, yMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.36f, 0.09f, 0.11f, 1f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(action);
        Text text = Label(rect, "Label", caption, 0.04f, 0.05f, 0.96f, 0.95f, 15, TextAnchor.MiddleCenter);
        text.fontStyle = FontStyle.Bold;
        return button;
    }
}

public static class EquipmentAppearanceView
{
    public static void Build(Transform parent, EquipmentInstance item)
    {
        if (parent == null || item == null) return;
        Color rarity = RankColor(item.rank);
        Color[] palette = {
            new Color(0.55f, 0.62f, 0.68f, 1f), new Color(0.30f, 0.50f, 0.62f, 1f),
            new Color(0.56f, 0.32f, 0.25f, 1f), new Color(0.36f, 0.50f, 0.32f, 1f),
            new Color(0.58f, 0.50f, 0.28f, 1f), new Color(0.44f, 0.32f, 0.58f, 1f)
        };
        uint seed = unchecked((uint)item.appearanceSeed);
        Color body = palette[(int)(seed % (uint)palette.Length)];
        Color light = Color.Lerp(body, Color.white, 0.35f);
        Color dark = Color.Lerp(body, Color.black, 0.55f);

        Shape(parent, "Backdrop", 0, 0, 1, 1, new Color(0.014f, 0.035f, 0.055f, 1f));
        Shape(parent, "Aura", 0.08f, 0.08f, 0.92f, 0.92f, Color.Lerp(new Color(0.02f, 0.04f, 0.06f, 1f), rarity, 0.16f));
        for (int i = 0; i < 3; i++)
        {
            float x = 0.18f + i * 0.25f;
            Shape(parent, "NexusMark" + i, x, 0.14f, x + 0.035f, 0.86f,
                new Color(rarity.r, rarity.g, rarity.b, 0.16f), i % 2 == 0 ? 24f : -24f);
        }

        if (item.kind == EquipmentKind.Weapon) BuildWeapon(parent, item.weapon, body, light, dark, rarity, seed);
        else BuildArmor(parent, item.armor, body, light, dark, rarity, seed);
    }

    public static Color RankColor(EquipmentRank rank)
    {
        switch (rank)
        {
            case EquipmentRank.E: return new Color(0.35f, 0.82f, 0.43f, 1f);
            case EquipmentRank.D: return new Color(0.24f, 0.62f, 1f, 1f);
            case EquipmentRank.C: return new Color(0.38f, 0.82f, 0.95f, 1f);
            case EquipmentRank.B: return new Color(0.68f, 0.35f, 1f, 1f);
            case EquipmentRank.A: return new Color(1f, 0.52f, 0.18f, 1f);
            case EquipmentRank.S: return new Color(1f, 0.82f, 0.20f, 1f);
            case EquipmentRank.Z: return new Color(0.92f, 0.98f, 1f, 1f);
            default: return new Color(0.70f, 0.75f, 0.80f, 1f);
        }
    }

    static void BuildWeapon(Transform parent, HeroWeapon weapon, Color body, Color light, Color dark, Color rarity, uint seed)
    {
        float tilt = seed % 2 == 0 ? -7f : 7f;
        RectTransform group = Empty("WeaponSilhouette", parent, 0.12f, 0.08f, 0.88f, 0.92f);
        group.localEulerAngles = new Vector3(0, 0, tilt);
        if (weapon == HeroWeapon.Sword || weapon == HeroWeapon.ShortSword || weapon == HeroWeapon.LongSword || weapon == HeroWeapon.Dagger)
        {
            float bladeBottom = weapon == HeroWeapon.Dagger ? 0.42f : weapon == HeroWeapon.ShortSword ? 0.36f : 0.29f;
            float bladeTop = weapon == HeroWeapon.LongSword ? 0.84f : weapon == HeroWeapon.Dagger ? 0.70f : 0.78f;
            float bladeWidth = weapon == HeroWeapon.Dagger ? 0.055f : weapon == HeroWeapon.LongSword ? 0.075f : 0.08f;
            Shape(group, "Blade", 0.5f - bladeWidth / 2, bladeBottom, 0.5f + bladeWidth / 2, bladeTop, light);
            Shape(group, "Edge", 0.50f, bladeBottom + 0.02f, 0.5f + bladeWidth * 0.35f, bladeTop - 0.01f, Color.Lerp(light, rarity, 0.32f));
            Shape(group, "Tip", 0.445f, bladeTop - 0.04f, 0.555f, bladeTop + 0.07f, light, 45f);
            Shape(group, "Guard", weapon == HeroWeapon.Dagger ? 0.39f : 0.31f, bladeBottom - 0.04f,
                weapon == HeroWeapon.Dagger ? 0.61f : 0.69f, bladeBottom + 0.02f, rarity);
            Shape(group, "Grip", 0.47f, 0.12f, 0.53f, bladeBottom - 0.03f, dark);
            Shape(group, "Pommel", 0.455f, 0.08f, 0.545f, 0.17f, rarity, 45f);
        }
        else if (weapon == HeroWeapon.Spear || weapon == HeroWeapon.ShortSpear)
        {
            bool compact = weapon == HeroWeapon.ShortSpear;
            Shape(group, "Shaft", 0.475f, compact ? 0.20f : 0.09f, 0.525f, 0.70f, dark);
            Shape(group, "Binding", 0.44f, 0.62f, 0.56f, 0.68f, rarity);
            Shape(group, "Head", 0.42f, 0.67f, 0.58f, compact ? 0.80f : 0.84f, light, 45f);
            Shape(group, "Core", 0.48f, 0.69f, 0.52f, compact ? 0.78f : 0.82f, Color.Lerp(light, rarity, 0.45f));
        }
        else if (weapon == HeroWeapon.Bow)
        {
            Shape(group, "UpperArc", 0.37f, 0.50f, 0.44f, 0.82f, body, -19f);
            Shape(group, "LowerArc", 0.37f, 0.18f, 0.44f, 0.50f, body, 19f);
            Shape(group, "Handle", 0.40f, 0.43f, 0.48f, 0.57f, dark);
            Shape(group, "String", 0.61f, 0.19f, 0.625f, 0.81f, light);
            Shape(group, "Arrow", 0.29f, 0.485f, 0.72f, 0.515f, rarity);
            Shape(group, "ArrowHead", 0.68f, 0.455f, 0.75f, 0.545f, rarity, 45f);
        }
        else if (weapon == HeroWeapon.Crossbow)
        {
            Shape(group, "Stock", 0.46f, 0.12f, 0.54f, 0.72f, dark);
            Shape(group, "LeftArm", 0.19f, 0.58f, 0.50f, 0.66f, body, -12f);
            Shape(group, "RightArm", 0.50f, 0.58f, 0.81f, 0.66f, body, 12f);
            Shape(group, "String", 0.24f, 0.50f, 0.76f, 0.515f, light);
            Shape(group, "Bolt", 0.48f, 0.36f, 0.52f, 0.82f, rarity);
            Shape(group, "BoltHead", 0.455f, 0.77f, 0.545f, 0.86f, rarity, 45f);
        }
        else if (weapon == HeroWeapon.Mace || weapon == HeroWeapon.Warhammer)
        {
            Shape(group, "Handle", 0.465f, 0.10f, 0.535f, 0.68f, dark);
            if (weapon == HeroWeapon.Mace)
            {
                Shape(group, "MaceHead", 0.38f, 0.64f, 0.62f, 0.84f, body, 45f);
                Shape(group, "FlangeA", 0.30f, 0.71f, 0.70f, 0.77f, rarity);
                Shape(group, "FlangeB", 0.47f, 0.57f, 0.53f, 0.91f, rarity);
            }
            else
            {
                Shape(group, "HammerHead", 0.28f, 0.65f, 0.72f, 0.82f, body);
                Shape(group, "HammerFace", 0.22f, 0.63f, 0.34f, 0.84f, light);
                Shape(group, "HammerBack", 0.66f, 0.69f, 0.80f, 0.78f, rarity);
            }
        }
        else if (weapon == HeroWeapon.Axe)
        {
            Shape(group, "Handle", 0.465f, 0.09f, 0.535f, 0.78f, dark);
            Shape(group, "AxeCore", 0.43f, 0.66f, 0.57f, 0.82f, body);
            Shape(group, "AxeBlade", 0.25f, 0.62f, 0.48f, 0.86f, light, -12f);
            Shape(group, "AxeEdge", 0.22f, 0.63f, 0.29f, 0.85f, rarity, -12f);
        }
        else if (weapon == HeroWeapon.Shield)
        {
            Shape(group, "ShieldBody", 0.25f, 0.18f, 0.75f, 0.80f, body);
            Shape(group, "ShieldTop", 0.22f, 0.68f, 0.78f, 0.88f, light, 45f);
            Shape(group, "ShieldBoss", 0.40f, 0.40f, 0.60f, 0.60f, rarity, 45f);
            Shape(group, "ShieldBandV", 0.47f, 0.22f, 0.53f, 0.76f, dark);
            Shape(group, "ShieldBandH", 0.29f, 0.47f, 0.71f, 0.53f, dark);
        }
        else
        {
            Shape(group, "Staff", 0.465f, 0.09f, 0.535f, 0.68f, dark);
            Shape(group, "Head", 0.39f, 0.62f, 0.61f, 0.84f, rarity, 45f);
            Shape(group, "Core", 0.455f, 0.69f, 0.545f, 0.78f, light, 45f);
            Shape(group, "Band", 0.42f, 0.26f, 0.58f, 0.32f, body);
        }
    }

    static void BuildArmor(Transform parent, HeroArmor armor, Color body, Color light, Color dark, Color rarity, uint seed)
    {
        RectTransform group = Empty("ArmorSilhouette", parent, 0.08f, 0.08f, 0.92f, 0.92f);
        Shape(group, "Torso", 0.29f, 0.28f, 0.71f, 0.75f, body);
        Shape(group, "Waist", 0.34f, 0.20f, 0.66f, 0.32f, dark);
        Shape(group, "LeftShoulder", 0.17f, 0.61f, 0.34f, 0.75f, light, -10f);
        Shape(group, "RightShoulder", 0.66f, 0.61f, 0.83f, 0.75f, light, 10f);
        Shape(group, "Collar", 0.41f, 0.69f, 0.59f, 0.81f, dark, 45f);
        if (armor == HeroArmor.Cloth)
        {
            Shape(group, "SkirtLeft", 0.28f, 0.08f, 0.49f, 0.30f, body, 4f);
            Shape(group, "SkirtRight", 0.51f, 0.08f, 0.72f, 0.30f, body, -4f);
            Shape(group, "Sash", 0.27f, 0.39f, 0.73f, 0.46f, rarity, -8f);
        }
        else if (armor == HeroArmor.Leather)
        {
            Shape(group, "StrapA", 0.34f, 0.31f, 0.41f, 0.71f, dark, -23f);
            Shape(group, "StrapB", 0.58f, 0.31f, 0.65f, 0.71f, dark, 23f);
            Shape(group, "Buckle", 0.455f, 0.43f, 0.545f, 0.52f, rarity, 45f);
        }
        else
        {
            Shape(group, "ChestPlate", 0.35f, 0.46f, 0.65f, 0.69f, light);
            Shape(group, "PlateBandA", 0.31f, 0.37f, 0.69f, 0.42f, rarity);
            Shape(group, "PlateBandB", 0.32f, 0.29f, 0.68f, 0.34f, rarity);
            Shape(group, "Emblem", 0.455f, 0.51f, 0.545f, 0.60f, rarity, seed % 2 == 0 ? 45f : 0f);
        }
    }

    static RectTransform Empty(string name, Transform parent, float xMin, float yMin, float xMax, float yMax)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.layer = parent.gameObject.layer;
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        return rect;
    }

    static Image Shape(Transform parent, string name, float xMin, float yMin, float xMax, float yMax, Color color, float rotation = 0)
    {
        RectTransform rect = Empty(name, parent, xMin, yMin, xMax, yMax);
        rect.localEulerAngles = new Vector3(0, 0, rotation);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }
}
