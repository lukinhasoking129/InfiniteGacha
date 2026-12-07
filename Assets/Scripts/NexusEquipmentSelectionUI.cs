using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Equipment selection for the Preparation page. Replaces blind cycling with
/// an ordered arsenal, current-item summary and direct attribute comparison.
public sealed partial class NexusNavigationUI
{
    GameObject equipmentSelectionPanel;
    Text equipmentSelectionTitle, equipmentCurrent, equipmentSelectionMessage;
    ScrollRect equipmentSelectionScroll;
    RectTransform equipmentSelectionRows;
    Button unequipSelectionButton;
    string equipmentSelectionHeroId;
    EquipmentSlot equipmentSelectionSlot;

    void BuildEquipmentSelection(Transform canvas)
    {
        if (BuildModernEquipmentPicker(canvas)) return;
        RectTransform panel = Panel("EquipmentSelection", canvas);
        equipmentSelectionPanel = panel.gameObject;
        Canvas modal = panel.gameObject.AddComponent<Canvas>();
        modal.overrideSorting = true; modal.sortingOrder = 380;
        panel.gameObject.AddComponent<GraphicRaycaster>();
        panel.GetComponent<Image>().color = new Color(0.012f, 0.026f, 0.046f, 1f);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.24f, 0.62f, 0.82f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);

        equipmentSelectionTitle = Label(panel, "Title", "ARSENAL", 0.03f, 0.885f, 0.75f, 0.975f, 21);
        equipmentSelectionTitle.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "VOLTAR", 0.79f, 0.895f, 0.97f, 0.965f, HideEquipmentSelection);
        equipmentCurrent = Label(panel, "Current", "", 0.03f, 0.755f, 0.97f, 0.875f, 14, TextAnchor.MiddleLeft);
        Label(panel, "Guide", "ORDENADO POR RANK E MODIFICADOR  •  COMPARE OS ATRIBUTOS ANTES DE EQUIPAR", 0.03f, 0.685f, 0.97f, 0.75f, 12, TextAnchor.MiddleCenter);
        equipmentSelectionScroll = RowsScroll(panel, "EquipmentRows", 0.03f, 0.16f, 0.97f, 0.68f, out equipmentSelectionRows);
        unequipSelectionButton = Button(panel, "Unequip", "REMOVER EQUIPAMENTO", 0.20f, 0.055f, 0.48f, 0.145f, UnequipSelectedSlot);
        Button(panel, "Keep", "MANTER E VOLTAR", 0.52f, 0.055f, 0.80f, 0.145f, HideEquipmentSelection);
        equipmentSelectionMessage = Label(panel, "Message", "", 0.03f, 0.005f, 0.97f, 0.05f, 11, TextAnchor.MiddleCenter);
        equipmentSelectionPanel.SetActive(false);
        BuildEquipmentConfirmation(panel);
    }

    void OpenEquipmentSelection(HeroInstance hero, EquipmentSlot slot)
    {
        if (hero == null || equipmentSelectionPanel == null || !CanPrepareHero(hero.instanceId)) return;
        equipmentFromDetails = false;
        BeginEquipmentSelection(hero, slot);
    }

    void BeginEquipmentSelection(HeroInstance hero, EquipmentSlot slot)
    {
        EnsureModernEquipmentStyle();
        HideEquipmentConfirmation();
        equipmentSelectionHeroId = hero.instanceId;
        equipmentSelectionSlot = slot;
        equipmentSelectionTeam = party.ActiveTeamIndex;
        if (gearSearch != null) gearSearch.SetTextWithoutNotify(""); gearFamily = 0;
        equipmentSelectionMessage.text = slot == EquipmentSlot.StoredSecondary
            ? GameText.Get("equipment79.storageHint")
            : TeamPreparationView.T("gearHint");
        RefreshEquipmentSelection();
        UiPopupLayer.Show(equipmentSelectionPanel);
    }

    void HideEquipmentSelection()
    {
        HideEquipmentConfirmation();
        if (gearFamilyModal != null) { gearFamilyModal.SetActive(false); Destroy(gearFamilyModal); gearFamilyModal = null; }
        if (equipmentSelectionPanel != null) equipmentSelectionPanel.SetActive(false);
    }

    void RefreshEquipmentSelection()
    {
        if (gearUi != null) { RefreshModernEquipmentPicker(); return; }
        if (equipmentSelectionRows == null) return;
        HeroInstance hero = ui.inventory.FindByInstanceId(equipmentSelectionHeroId);
        if (hero == null || !CanSelectEquipment(hero.instanceId))
        {
            HideEquipmentSelection();
            return;
        }
        GameSaveData save = GameSaveService.Current;
        string currentId = equipmentSelectionSlot == EquipmentSlot.MainHand ? hero.equippedMainHandId :
            equipmentSelectionSlot == EquipmentSlot.OffHand ? hero.equippedOffHandId :
            equipmentSelectionSlot == EquipmentSlot.StoredSecondary ? hero.storedSecondaryWeaponId : hero.equippedArmorId;
        EquipmentInstance current = EquipmentGachaRules.Find(save, currentId);
        List<EquipmentInstance> items = EquipmentGachaRules.AvailableFor(save, hero, equipmentSelectionSlot);
        string slot = EquipmentGachaRules.SlotName(equipmentSelectionSlot);
        equipmentSelectionTitle.text = slot + " DE " + hero.displayName.ToUpperInvariant();
        equipmentCurrent.text = current == null
            ? "ATUAL  •  SEM " + slot + "\nEscolha uma das " + items.Count + " peças disponíveis."
            : "ATUAL  •  " + EquipmentGachaRules.RankTag(current) + " " + current.displayName.ToUpperInvariant() +
              (current.enhancementLevel > 0 ? "  +" + current.enhancementLevel : "") + "\n" + EquipmentGachaRules.BonusText(current);
        unequipSelectionButton.interactable = current != null && save.activeMission == null;

        ClearRows(equipmentSelectionRows);
        if (items.Count == 0)
        {
            RectTransform empty = Row(equipmentSelectionRows, "EmptyEquipment");
            Label(empty, "Text", "Nenhuma peça disponível para este slot. Invoque equipamentos em INVOCAR ou libere uma peça usada por outro herói.",
                0.04f, 0.08f, 0.96f, 0.92f, 14, TextAnchor.MiddleCenter);
        }
        else
        {
            foreach (EquipmentInstance item in items) AddEquipmentSelectionRow(hero, current, item);
        }
        RebuildRows(equipmentSelectionRows, equipmentSelectionScroll);
    }

    void AddEquipmentSelectionRow(HeroInstance hero, EquipmentInstance current, EquipmentInstance item)
    {
        RectTransform row = Row(equipmentSelectionRows, "SelectEquipment_" + item.instanceId);
        LayoutElement layout = row.GetComponent<LayoutElement>();
        layout.minHeight = layout.preferredHeight = 96;
        bool equipped = current != null && current.instanceId == item.instanceId;
        Color rankColor = EquipmentAppearanceView.RankColor(item.rank);
        Image background = row.GetComponent<Image>();
        background.color = Color.Lerp(new Color(0.045f, 0.07f, 0.11f, 1f), rankColor, equipped ? 0.28f : 0.12f);
        Outline outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = rankColor;
        outline.effectDistance = new Vector2(equipped ? 3f : 1f, equipped ? -3f : -1f);

        RectTransform icon = Rect("Appearance", row, 0.012f, 0.10f, 0.09f, 0.90f);
        EquipmentAppearanceView.Build(icon, item);
        Text rank = Label(row, "Rank", EquipmentGachaRules.RankTag(item), 0.105f, 0.15f, 0.18f, 0.85f, 21, TextAnchor.MiddleCenter);
        rank.fontStyle = FontStyle.Bold;
        rank.color = rankColor;
        Label(row, "Name", item.displayName + (item.enhancementLevel > 0 ? "  +" + item.enhancementLevel : "") +
            (item.personalHeroId == hero.instanceId ? "  •  PESSOAL" : ""),
            0.195f, 0.58f, 0.64f, 0.94f, 14);
        Label(row, "Stats", EquipmentGachaRules.BonusText(item) + "  •  " +
            (item.kind == EquipmentKind.Weapon ? EquipmentGachaRules.HandednessText(item.weapon) : "ARMADURA"), 0.195f, 0.31f, 0.64f, 0.59f, 11);
        Label(row, "Comparison", GameText.Get(equipped ? "items70.currentPiece" : "items70.previewAction"), 0.195f, 0.04f, 0.64f, 0.31f, 10);
        Button personal = Button(row, "Personal", item.personalHeroId == hero.instanceId ? "DESVINCULAR" : "TORNAR PESSOAL",
            0.66f, 0.20f, 0.81f, 0.80f, () => TogglePersonalEquipment(hero.instanceId, item.instanceId));
        personal.interactable = GameSaveService.Current.activeMission == null;
        personal.GetComponentInChildren<Text>().resizeTextForBestFit = true;
        personal.GetComponentInChildren<Text>().resizeTextMinSize = 8;
        Button choose = Button(row, "Choose", equipped ? "EQUIPADO" : "EQUIPAR", 0.82f, 0.20f, 0.985f, 0.80f,
            () => PreviewEquipmentChange(hero.instanceId, item.instanceId));
        choose.interactable = !equipped && GameSaveService.Current.activeMission == null;
        choose.GetComponent<Image>().color = equipped ? new Color(0.12f, 0.42f, 0.30f, 1f) : Color.Lerp(new Color(0.09f, 0.28f, 0.39f, 1f), rankColor, 0.22f);
    }

    void EquipFromSelection(string heroId, string equipmentId)
    {
        if (!CanSelectEquipment(heroId)) { HideEquipmentSelection(); return; }
        ui.Expedition.EquipItem(heroId, equipmentId, equipmentSelectionSlot);
        HeroInstance hero = ui.inventory.FindByInstanceId(heroId);
        if (hero != null && (hero.equippedMainHandId == equipmentId || hero.equippedOffHandId == equipmentId ||
            hero.equippedArmorId == equipmentId || hero.storedSecondaryWeaponId == equipmentId))
        {
            equipmentSelectionMessage.text = ui.Expedition.LastMessage;
            RefreshPreparation();
            HideEquipmentSelection();
            HeroPreviewPanel.Instance?.RefreshEquipmentDetails(heroId);
        }
        else
        {
            equipmentSelectionMessage.text = ui.Expedition.LastMessage;
            RefreshEquipmentSelection();
        }
    }

    void TogglePersonalEquipment(string heroId, string equipmentId)
    {
        if (!CanSelectEquipment(heroId)) { HideEquipmentSelection(); return; }
        EquipmentInstance item = EquipmentGachaRules.Find(GameSaveService.Current, equipmentId);
        bool personal = item == null || item.personalHeroId != heroId;
        string message;
        bool changed = EquipmentGachaRules.SetPersonalEquipment(GameSaveService.Current, heroId, equipmentId, personal, out message);
        if (changed) GameSaveService.Save();
        equipmentSelectionMessage.text = message;
        RefreshEquipmentSelection();
        RefreshEquipmentInventory();
    }

    void UnequipSelectedSlot()
    {
        HeroInstance hero = ui.inventory.FindByInstanceId(equipmentSelectionHeroId);
        if (hero == null || !CanSelectEquipment(hero.instanceId)) { HideEquipmentSelection(); return; }
        PreviewEquipmentChange(hero.instanceId, null);
    }

    void CommitUnequipSelectedSlot()
    {
        HeroInstance hero = ui.inventory.FindByInstanceId(equipmentSelectionHeroId);
        if (hero == null || !CanSelectEquipment(hero.instanceId)) { HideEquipmentSelection(); return; }
        ui.Expedition.UnequipItem(hero.instanceId, equipmentSelectionSlot);
        equipmentSelectionMessage.text = ui.Expedition.LastMessage;
        RefreshPreparation();
        HideEquipmentSelection();
        HeroPreviewPanel.Instance?.RefreshEquipmentDetails(hero.instanceId);
    }
}
