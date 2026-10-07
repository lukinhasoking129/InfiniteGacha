using UnityEngine;
using UnityEngine.UI;

public partial class HeroPreviewPanel
{
    Button sheetWeaponButton, sheetArmorButton;
    Text sheetEquipmentHint;
    void BuildEquipmentActions()
    {
        if (sheetWeaponButton != null || panelRoot == null || statsText == null) return;
        sheetWeaponButton = EquipmentAction("SheetWeapon", "items70.changeWeapon", .055f, .245f, EquipmentSlot.MainHand);
        sheetArmorButton = EquipmentAction("SheetArmor", "items70.changeArmor", .26f, .46f, EquipmentSlot.Armor);
        var hint = new GameObject("SheetEquipmentHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        hint.transform.SetParent(panelRoot.transform, false);
        SetRect((RectTransform)hint.transform, new Vector2(.055f, .01f), new Vector2(.46f, .065f));
        sheetEquipmentHint = hint.GetComponent<Text>(); sheetEquipmentHint.font = statsText.font;
        sheetEquipmentHint.fontSize = 12; sheetEquipmentHint.alignment = TextAnchor.MiddleCenter;
        sheetEquipmentHint.color = new Color(.73f, .81f, .9f); sheetEquipmentHint.raycastTarget = false;
    }
    Button EquipmentAction(string name, string key, float left, float right, EquipmentSlot slot)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        root.transform.SetParent(panelRoot.transform, false);
        SetRect((RectTransform)root.transform, new Vector2(left, .07f), new Vector2(right, .14f));
        var image = root.GetComponent<Image>(); image.color = new Color(.09f, .24f, .34f);
        AnimeUiPolish.AddVisibleFrame((RectTransform)root.transform, new Color(.35f, .73f, .86f));
        var button = root.GetComponent<Button>(); button.targetGraphic = image;
        button.onClick.AddListener(() => FindObjectOfType<GachaUI>()?.NavigationUI?.OpenHeroEquipmentDetails(currentData, slot));
        var textRoot = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textRoot.transform.SetParent(root.transform, false);
        SetRect((RectTransform)textRoot.transform, Vector2.zero, Vector2.one);
        var label = textRoot.GetComponent<Text>(); label.font = statsText.font; label.text = GameText.Get(key);
        label.fontSize = 14; label.alignment = TextAnchor.MiddleCenter; label.color = Color.white; label.raycastTarget = false;
        return button;
    }
    void RefreshEquipmentActions()
    {
        BuildEquipmentActions(); if (sheetWeaponButton == null) return;
        var save = GameSaveService.Current; bool enabled = !readOnlyDetails && EquipmentChangePreview.CanEdit(save, currentData?.instanceId);
        sheetWeaponButton.interactable = sheetArmorButton.interactable = enabled;
        sheetWeaponButton.GetComponentInChildren<Text>().text = GameText.Get("items70.changeWeapon");
        sheetArmorButton.GetComponentInChildren<Text>().text = GameText.Get("items70.changeArmor");
        sheetEquipmentHint.text = readOnlyDetails ? SynthesisView.T("readOnly") : GameText.Get(save.activeMission != null ? "items70.missionLocked" :
            enabled ? "items70.compareHint" : "items70.teamRequired");
    }
    public void RefreshEquipmentDetails(string heroId)
    {
        if (Visible && currentData != null && currentData.instanceId == heroId)
        { bool fromSummon = summonDetails; Show(currentData); summonDetails = fromSummon; }
    }
}
