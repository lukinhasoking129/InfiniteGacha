using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Complete equipment collection. The Altar shows recent summons; this page
/// shows every persistent item and allows category, subtype and order filters.
public sealed partial class NexusNavigationUI
{
    GameObject equipmentInventoryPanel;
    Text equipmentInventoryCount, equipmentCategoryCaption, equipmentTypeCaption, equipmentOrderCaption;
    ScrollRect equipmentInventoryScroll;
    RectTransform equipmentInventoryRows;
    Button equipmentTypeButton, equipmentCraftingButton, cargoCraftingButton;
    EquipmentDetailsUI equipmentInventoryDetails;
    int equipmentCategoryFilter, equipmentSubtypeFilter, equipmentInventoryOrder;
    ItemInventoryView itemCollection;
    public ItemInventoryView ItemCollection => itemCollection;

    void BuildEquipmentInventory(Transform canvas)
    {
        if (GameSaveService.IsValidationSession && Array.Exists(Environment.GetCommandLineArgs(), arg => arg == "-items92Baseline"))
        { BuildEquipmentInventoryLegacy(canvas); return; }
        var panel=RosterUiElements.Rect("EquipmentInventory",canvas);RosterUiElements.Stretch(panel);
        equipmentInventoryPanel=panel.gameObject;
        equipmentInventoryDetails=gameObject.AddComponent<EquipmentDetailsUI>();
        equipmentInventoryDetails.Initialize(canvas.GetComponent<Canvas>(),font,"EquipmentInventoryDetails",RefreshEquipmentInventory);
        itemCollection=panel.gameObject.AddComponent<ItemInventoryView>();
        itemCollection.Initialize(canvas.GetComponent<Canvas>(),font,item=>equipmentInventoryDetails.Show(item),OpenDetails,
            (hero,item,slot)=>{ui.Expedition.EquipItem(hero,item,slot);itemCollection.SetMessage(ui.Expedition.LastMessage);},
            (hero,slot)=>{ui.Expedition.UnequipItem(hero,slot);itemCollection.SetMessage(ui.Expedition.LastMessage);},RouteItemAction);
        BuildResourceCapacity(canvas);BuildCraftingUI(canvas);BuildPotionUI(canvas);
    }

    void BuildEquipmentInventoryLegacy(Transform canvas)
    {
        RectTransform panel = Panel("EquipmentInventory", canvas);
        equipmentInventoryPanel = panel.gameObject;
        Button category = Button(panel, "CategoryFilter", "CATEGORIA: TODOS", 0.03f, 0.78f, 0.33f, 0.885f, CycleEquipmentCategory);
        equipmentCategoryButton = category;
        equipmentCategoryCaption = category.GetComponentInChildren<Text>();
        equipmentTypeButton = Button(panel, "TypeFilter", "TIPO: TODOS", 0.35f, 0.78f, 0.65f, 0.885f, CycleEquipmentSubtype);
        equipmentTypeCaption = equipmentTypeButton.GetComponentInChildren<Text>();
        Button order = Button(panel, "EquipmentOrder", "ORDEM: RANK", 0.67f, 0.78f, 0.97f, 0.885f, CycleEquipmentOrder);
        equipmentOrderButton = order;
        equipmentOrderCaption = order.GetComponentInChildren<Text>();
        equipmentInventoryCount = Label(panel, "Count", "", 0.03f, 0.70f, 0.97f, 0.775f, 13);
        equipmentInventoryScroll = RowsScroll(panel, "EquipmentRows", 0.03f, 0.14f, 0.97f, 0.695f, out equipmentInventoryRows);
        equipmentInventoryDetails = gameObject.AddComponent<EquipmentDetailsUI>();
        equipmentInventoryDetails.Initialize(canvas.GetComponent<Canvas>(), font, "EquipmentInventoryDetails", RefreshEquipmentInventory);
        equipmentCraftingButton = Button(panel, "OpenCrafting", "⚒ FABRICAR", 0.03f, 0.008f, 0.25f, 0.12f, OpenCrafting);
        cargoCraftingButton = Button(panel, "CraftCargo", "COSTURAR BOLSA", 0.27f, 0.008f, 0.56f, 0.12f, CraftLeatherWaistBag);
        BuildMaterialInventory(panel);
        BuildResourceCapacity(canvas);
        BuildCraftingUI(canvas);
        BuildPotionUI(canvas);
    }

    void CycleEquipmentCategory()
    {
        equipmentCategoryFilter = (equipmentCategoryFilter + 1) % 3;
        equipmentSubtypeFilter = 0;
        RefreshEquipmentInventory();
    }

    void CycleEquipmentSubtype()
    {
        equipmentSubtypeFilter = EquipmentInventoryFilter.NextSubtype(equipmentCategoryFilter, equipmentSubtypeFilter);
        RefreshEquipmentInventory();
    }

    void CycleEquipmentOrder()
    {
        equipmentInventoryOrder = (equipmentInventoryOrder + 1) % 3;
        RefreshEquipmentInventory();
    }

    void RefreshEquipmentInventory()
    {
        if(itemCollection!=null){itemCollection.RefreshData();return;}
        if (equipmentInventoryRows == null) return;
        GameSaveData save = GameSaveService.Current;
        List<EquipmentInstance> items = save.equipmentInventory == null
            ? new List<EquipmentInstance>() : save.equipmentInventory.FindAll(MatchesEquipmentFilter);
        if (equipmentInventoryOrder == 0)
        {
            items.Sort((a, b) =>
            {
                int rank = b.rank.CompareTo(a.rank);
                if (rank != 0) return rank;
                int modifier = b.rankModifier.CompareTo(a.rankModifier);
                if (modifier != 0) return modifier;
                int enhancement = b.enhancementLevel.CompareTo(a.enhancementLevel);
                return enhancement != 0 ? enhancement : string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase);
            });
        }
        else if (equipmentInventoryOrder == 1) items.Reverse();
        else items.Sort((a, b) => string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase));

        equipmentCategoryCaption.text = "CATEGORIA: " + (equipmentCategoryFilter == 1 ? "ARMAS" : equipmentCategoryFilter == 2 ? "ARMADURAS" : "TODOS");
        equipmentTypeButton.interactable = equipmentCategoryFilter != 0;
        equipmentTypeCaption.text = GameText.Get(equipmentCategoryFilter == 0 ? "items70.chooseCategory" : "items70.subtype",
            GameText.Arg("value", EquipmentSubtypeCaption()));
        equipmentTypeButton.GetComponent<Image>().color = equipmentCategoryFilter == 0 ? new Color(.04f,.07f,.11f) : new Color(.10f,.30f,.39f);
        equipmentOrderCaption.text = "ORDEM: " + new[] { "RANK", "RECENTES", "NOME" }[equipmentInventoryOrder];
        int total = save.equipmentInventory == null ? 0 : save.equipmentInventory.Count;
        int cargoCount = save.cargoItems == null ? 0 : save.cargoItems.Count;
        equipmentInventoryCount.text = GameText.Get("items70.equipmentCount", GameText.Arg("total", total), GameText.Arg("cargo", cargoCount), GameText.Arg("count", items.Count));
        if (equipmentCraftingButton != null)
        {
            FeatureAvailabilityUI.Apply(equipmentCraftingButton,"⚒ FABRICAR",FeatureAvailabilityRules.For(save,GatedFeature.Crafting),save.activeMission==null);
        }
        if (cargoCraftingButton != null)
        {
            FeatureAvailabilityUI.Apply(cargoCraftingButton,"COSTURAR BOLSA",FeatureAvailabilityRules.For(save,GatedFeature.Cargo),save.activeMission==null);
        }

        ClearRows(equipmentInventoryRows);
        if (items.Count == 0 && cargoCount == 0)
        {
            RectTransform empty = Row(equipmentInventoryRows, "EmptyEquipmentInventory");
            Label(empty, "Text", total == 0 ? "Sua coleção está vazia. Use ouro em INVOCAR para obter equipamentos."
                : "Nenhum equipamento corresponde aos filtros escolhidos.", 0.04f, 0.08f, 0.96f, 0.92f, 14, TextAnchor.MiddleCenter);
        }
        else foreach (EquipmentInstance item in items) AddEquipmentInventoryRow(item);
        if (equipmentCategoryFilter == 0 && save.cargoItems != null)
            foreach (CargoItemInstance cargo in save.cargoItems) AddCargoInventoryRow(cargo);
        RebuildRows(equipmentInventoryRows, equipmentInventoryScroll);
        ShowItemsSection(showingMaterials);
    }

    void CraftLeatherWaistBag()
    {
        bool changed = CargoItemRules.TryCraftLeatherWaistBag(GameSaveService.Current, out string message);
        if (changed) { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); }
        RefreshEquipmentInventory();
        if(itemCollection!=null)itemCollection.SetMessage(message);
        else equipmentInventoryCount.text += "\n" + message;
    }

    void AddCargoInventoryRow(CargoItemInstance cargo)
    {
        if (cargo == null) return;
        RectTransform row = Row(equipmentInventoryRows, "Cargo_" + cargo.instanceId);
        LayoutElement layout = row.GetComponent<LayoutElement>();
        layout.minHeight = layout.preferredHeight = 82;
        Color accent = new Color(0.72f, 0.46f, 0.23f, 1f);
        row.GetComponent<Image>().color = Color.Lerp(new Color(0.045f, 0.07f, 0.11f, 1f), accent, 0.16f);
        Outline outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = accent; outline.effectDistance = new Vector2(1f, -1f);
        Text rank = Label(row, "Rank", "[" + cargo.rank + "]", 0.03f, 0.15f, 0.13f, 0.85f, 18, TextAnchor.MiddleCenter);
        rank.color = accent; rank.fontStyle = FontStyle.Bold;
        Label(row, "Name", cargo.displayName, 0.15f, 0.52f, 0.67f, 0.92f, 14);
        Label(row, "Capacity", "CARGA • 3 consumíveis pequenos OU 1 médio • 2 itens gerais • proteção " + cargo.protectionPercent + "%",
            0.15f, 0.08f, 0.78f, 0.52f, 11);
        HeroInstance owner = GameSaveService.Current.heroes.Find(hero => hero != null && hero.equippedCargoId == cargo.instanceId);
        Label(row, "Owner", owner == null ? "DISPONÍVEL" : "COM " + owner.displayName.ToUpperInvariant(),
            0.80f, 0.15f, 0.975f, 0.85f, 11, TextAnchor.MiddleCenter);
    }

    bool MatchesEquipmentFilter(EquipmentInstance item)
    {
        return EquipmentInventoryFilter.Matches(item, equipmentCategoryFilter, equipmentSubtypeFilter);
    }

    string EquipmentSubtypeCaption()
    {
        return EquipmentInventoryFilter.Caption(equipmentCategoryFilter, equipmentSubtypeFilter);
    }

    void AddEquipmentInventoryRow(EquipmentInstance item)
    {
        RectTransform row = Row(equipmentInventoryRows, "InventoryEquipment_" + item.instanceId);
        LayoutElement layout = row.GetComponent<LayoutElement>();
        layout.minHeight = layout.preferredHeight = 92;
        Color rankColor = EquipmentAppearanceView.RankColor(item.rank);
        row.GetComponent<Image>().color = Color.Lerp(new Color(0.045f, 0.07f, 0.11f, 1f), rankColor, 0.13f);
        Outline outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = rankColor; outline.effectDistance = new Vector2(1f, -1f);
        RectTransform icon = Rect("Appearance", row, 0.012f, 0.10f, 0.09f, 0.90f);
        EquipmentAppearanceView.Build(icon, item);
        Text rank = Label(row, "Rank", EquipmentGachaRules.RankTag(item), 0.10f, 0.15f, 0.18f, 0.85f, 19, TextAnchor.MiddleCenter);
        rank.fontStyle = FontStyle.Bold; rank.color = rankColor;
        Label(row, "Name", item.displayName + (item.enhancementLevel > 0 ? "  +" + item.enhancementLevel : ""), 0.19f, 0.59f, 0.67f, 0.94f, 14);
        Label(row, "Type", EquipmentGachaRules.KindText(item) + "  •  " + EquipmentGachaRules.BonusText(item), 0.19f, 0.30f, 0.72f, 0.60f, 11);
        Label(row, "Status", EquipmentGachaRules.StatusText(GameSaveService.Current, item), 0.19f, 0.04f, 0.72f, 0.30f, 10);
        Button(row, "Details", "DETALHES", 0.75f, 0.20f, 0.975f, 0.80f, () => equipmentInventoryDetails.Show(item));
    }

    void HideEquipmentInventoryDetails()
    {
        itemCollection?.HidePopups();
        if (equipmentInventoryDetails != null) equipmentInventoryDetails.Hide();
    }

    void RouteItemAction(string action)
    {
        switch(action)
        {
            case "craft":OpenCrafting();break;
            case "bag":case "bagRecipe":itemCollection.OpenBagConfirmation();break;
            case "bagCommit":CraftLeatherWaistBag();break;
            case "alchemy":OpenPotionCrafting();break;
            case "prepare":Show(NexusPage.Preparation);break;
            case "memorial":OpenMemorialHall();break;
            default:Show(NexusPage.Nexus);ShowNexusMessage(GameText.Get("items92."+(action=="advancement"?"advancementHint":"baseHint")));break;
        }
    }
}
