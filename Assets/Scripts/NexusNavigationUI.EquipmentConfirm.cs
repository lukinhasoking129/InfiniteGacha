using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    bool equipmentFromDetails;
    GameObject equipmentConfirmation;
    Text equipmentComparison, equipmentChangeTitle, equipmentChangeWarning;
    EquipmentChangePreview pendingEquipmentPreview;
    string pendingEquipmentId;
    int equipmentReviewFrame, equipmentSelectionTeam;

    bool CanSelectEquipment(string heroId) => !GameSaveService.WriteProtected && (equipmentFromDetails ?
        EquipmentChangePreview.CanEdit(GameSaveService.Current, heroId) : equipmentSelectionTeam == party.ActiveTeamIndex && CanPrepareHero(heroId));

    public void OpenHeroEquipmentDetails(HeroInstance hero, EquipmentSlot slot)
    {
        if (hero == null || equipmentSelectionPanel == null || !EquipmentChangePreview.CanEdit(GameSaveService.Current, hero.instanceId)) return;
        if (slot != EquipmentSlot.MainHand && slot != EquipmentSlot.OffHand && slot != EquipmentSlot.StoredSecondary && slot != EquipmentSlot.Armor) return;
        equipmentFromDetails = true;
        BeginEquipmentSelection(hero, slot);
    }
    public void CancelHeroEquipmentDetails(string id)
    { if (equipmentFromDetails && equipmentSelectionHeroId == id) HideEquipmentSelection(); }

    void BuildEquipmentConfirmation(Transform parent)
    {
        if (gearUi != null) { BuildModernEquipmentConfirmation(parent); return; }
        var root = Rect("EquipmentChangeConfirm", parent, 0, 0, 1, 1);
        equipmentConfirmation = root.gameObject;
        root.gameObject.AddComponent<Image>().color = new Color(.012f, .025f, .045f, 1);
        equipmentChangeTitle = Label(root, "ChangeHeading", "", .07f, .78f, .93f, .94f, 20);
        equipmentComparison = Label(root, "AttributeComparison", "", .12f, .32f, .88f, .76f, 22);
        equipmentComparison.supportRichText = true;
        equipmentChangeWarning = Label(root, "ChangeWarning", "", .07f, .21f, .93f, .32f, 13, TextAnchor.MiddleCenter);
        Button(root, "ConfirmEquipmentChange", GameText.Get("items70.confirm"), .52f, .06f, .93f, .18f, ConfirmEquipmentChange);
        Button(root, "CancelEquipmentChange", GameText.Get("items70.cancel"), .07f, .06f, .48f, .18f, HideEquipmentConfirmation);
        root.gameObject.SetActive(false);
    }
    void PreviewEquipmentChange(string heroId, string itemId)
    {
        if (heroId != equipmentSelectionHeroId || !CanSelectEquipment(heroId)) { HideEquipmentSelection(); return; }
        if (!EquipmentChangePreview.TryCreate(GameSaveService.Current, heroId, itemId, equipmentSelectionSlot,
            out var preview, out string message)) { equipmentSelectionMessage.text = GameText.LocalizeLiteral(message); return; }
        pendingEquipmentId = itemId; pendingEquipmentPreview = preview;
        equipmentReviewFrame = Time.frameCount;
        ShowEquipmentComparison(preview);
    }
    void ShowEquipmentComparison(EquipmentChangePreview preview)
    {
        RefreshComparisonIdentities(preview);
        var hero = ui.inventory.FindByInstanceId(equipmentSelectionHeroId);
        var item = EquipmentGachaRules.Find(GameSaveService.Current, pendingEquipmentId);
        equipmentChangeTitle.text = GameText.Get("items70.changeHeading", GameText.Arg("hero", hero.displayName),
            GameText.Arg("item", item == null ? GameText.Get("items70.remove") : item.displayName + " " + item.RankLabel));
        equipmentComparison.text = preview.ComparisonText();
        equipmentChangeWarning.text = GameText.Get(preview.offhandReleased ? "items70.offhandReleased" : "items70.noChangeUntilConfirm");
        UiPopupLayer.Show(equipmentConfirmation);
    }
    void ConfirmEquipmentChange()
    {
        if (pendingEquipmentPreview == null || equipmentConfirmation == null || !equipmentConfirmation.activeInHierarchy || Time.frameCount <= equipmentReviewFrame) return;
        if (!CanSelectEquipment(equipmentSelectionHeroId)) { HideEquipmentSelection(); return; }
        if (!EquipmentChangePreview.TryCreate(GameSaveService.Current, equipmentSelectionHeroId, pendingEquipmentId,
            equipmentSelectionSlot, out var current, out string message))
        { HideEquipmentConfirmation(); equipmentSelectionMessage.text = GameText.LocalizeLiteral(message); return; }
        if (!current.SameOutcome(pendingEquipmentPreview))
        {
            pendingEquipmentPreview = current; equipmentReviewFrame = Time.frameCount; ShowEquipmentComparison(current);
            equipmentChangeWarning.text = GameText.Get("items70.previewChanged"); return;
        }
        string itemId = pendingEquipmentId;
        HideEquipmentConfirmation();
        if (string.IsNullOrEmpty(itemId)) CommitUnequipSelectedSlot();
        else EquipFromSelection(equipmentSelectionHeroId, itemId);
    }
    void HideEquipmentConfirmation()
    { if (equipmentConfirmation != null) equipmentConfirmation.SetActive(false); pendingEquipmentPreview = null; pendingEquipmentId = null; }
}
