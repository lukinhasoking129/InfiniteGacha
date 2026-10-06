using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject materialInventoryBody;
    Button itemsEquipmentTab, itemsMaterialsTab, equipmentCategoryButton, equipmentOrderButton;
    Text materialTypeCaption, materialRankCaption, materialUseCaption, materialStockCount;
    ScrollRect materialStockScroll;
    RectTransform materialStockRows;
    int materialTypeFilter = -1, materialRankFilter = -1, materialUseFilter = -1;
    bool showingMaterials;
    void BuildMaterialInventory(RectTransform panel)
    {
        itemsEquipmentTab = Button(panel, "ItemsEquipmentTab", GameText.Get("items70.equipmentTab"), .03f, .895f, .49f, .995f, () => ShowItemsSection(false));
        itemsMaterialsTab = Button(panel, "ItemsMaterialsTab", GameText.Get("items70.materialsTab"), .51f, .895f, .97f, .995f, () => ShowItemsSection(true));
        var body = Rect("MaterialInventoryBody", panel, 0, 0, 1, .89f); materialInventoryBody = body.gameObject;
        materialTypeCaption = Button(body, "MaterialTypeFilter", "", .03f, .85f, .33f, .98f, () =>
            { materialTypeFilter = HeroRosterProjection.NextFilter(materialTypeFilter, Enum.GetValues(typeof(MaterialStockType)).Length); RefreshMaterialInventory(); }).GetComponentInChildren<Text>();
        materialRankCaption = Button(body, "MaterialRankFilter", "", .35f, .85f, .65f, .98f, () =>
            { materialRankFilter = HeroRosterProjection.NextFilter(materialRankFilter, 9); RefreshMaterialInventory(); }).GetComponentInChildren<Text>();
        materialUseCaption = Button(body, "MaterialUseFilter", "", .67f, .85f, .97f, .98f, () =>
            { materialUseFilter = HeroRosterProjection.NextFilter(materialUseFilter, MaterialInventoryProjection.Uses.Length); RefreshMaterialInventory(); }).GetComponentInChildren<Text>();
        materialStockCount = Label(body, "MaterialStockCount", "", .03f, .71f, .97f, .84f, 13);
        materialStockScroll = RowsScroll(body, "MaterialStockRows", .03f, .14f, .97f, .70f, out materialStockRows);
        Button(body, "ResetMaterialFilters", GameText.Get("items70.resetFilters"), .03f, .01f, .40f, .12f, () =>
            { materialTypeFilter = materialRankFilter = materialUseFilter = -1; RefreshMaterialInventory(); });
        Button(body, "MaterialCapacityLink", GameText.Get("items70.storageLink"), .60f, .01f, .97f, .12f, OpenStorageCapacity);
        materialInventoryBody.SetActive(false);
    }
    void ShowItemsSection(bool materials)
    {
        if(itemCollection!=null){itemCollection.SetMaterials(materials);return;}
        showingMaterials = materials;
        materialInventoryBody.SetActive(materials);
        foreach (var control in new GameObject[] { equipmentCategoryButton.gameObject, equipmentTypeButton.gameObject,
            equipmentOrderButton.gameObject, equipmentInventoryCount.gameObject, equipmentInventoryScroll.gameObject,
            equipmentCraftingButton.gameObject, cargoCraftingButton.gameObject }) control.SetActive(!materials);
        itemsEquipmentTab.GetComponentInChildren<Text>().text = GameText.Get("items70.equipmentTab");
        itemsMaterialsTab.GetComponentInChildren<Text>().text = GameText.Get("items70.materialsTab");
        itemsEquipmentTab.GetComponent<Image>().color = materials ? new Color(.04f,.09f,.16f) : new Color(.10f,.28f,.36f);
        itemsMaterialsTab.GetComponent<Image>().color = materials ? new Color(.10f,.28f,.36f) : new Color(.04f,.09f,.16f);
        if (materials) RefreshMaterialInventory();
    }
    void RefreshMaterialInventory()
    {
        if(itemCollection!=null){itemCollection.RefreshData();return;}
        var save = GameSaveService.Current;
        var all = MaterialInventoryProjection.All(save);
        var rows = all.FindAll(r => MaterialInventoryProjection.Matches(r, materialTypeFilter, materialRankFilter, materialUseFilter));
        materialTypeCaption.text = GameText.Get("items70.typeFilter", GameText.Arg("value", GameText.Get(materialTypeFilter < 0 ? "items70.all" : "items70.type." + (MaterialStockType)materialTypeFilter)));
        materialRankCaption.text = GameText.Get("items70.rankFilter", GameText.Arg("value", materialRankFilter < 0 ? GameText.Get("items70.all") :
            materialRankFilter == 8 ? GameText.Get("items70.unranked") : ((EquipmentRank)materialRankFilter).ToString()));
        materialUseCaption.text = GameText.Get("items70.useFilter", GameText.Arg("value", GameText.Get(materialUseFilter < 0 ? "items70.all" : "items70.use." + MaterialInventoryProjection.Uses[materialUseFilter])));
        materialStockCount.text = GameText.Get("items70.stockCount", GameText.Arg("count", rows.Count), GameText.Arg("total", all.Count));
        ClearRows(materialStockRows);
        foreach (var entry in rows)
        {
            var row = Row(materialStockRows, "Stock_" + entry.id);
            row.GetComponent<LayoutElement>().minHeight = row.GetComponent<LayoutElement>().preferredHeight = 108;
            var name = Label(row, "MaterialName", entry.name + " [" + entry.rankLabel + "]", .025f,.62f,.78f,.94f, 15);
            name.fontStyle = FontStyle.Bold;
            Label(row, "Quantity", "×" + entry.quantity, .79f,.58f,.975f,.94f, 18, TextAnchor.MiddleRight);
            Label(row, "MaterialType", GameText.Get("items70.type." + entry.type), .025f,.35f,.975f,.62f, 12);
            Label(row, "RecipeUse", GameText.Get(entry.recipeKey), .025f,.04f,.975f,.35f, 12);
        }
        if (rows.Count == 0) Label(Row(materialStockRows, "EmptyMaterialStock"), "Empty", GameText.Get("items70.emptyStock"), .03f,.05f,.97f,.95f, 15);
        RebuildRows(materialStockRows, materialStockScroll);
    }
}
