using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject resourceCapacityModal;
    Text resourceCapacityText;
    void BuildResourceCapacity(Transform canvas)
    {
        var root = Rect("ResourceCapacityModal", canvas, 0, 0, 1, 1);
        resourceCapacityModal = root.gameObject;
        root.gameObject.AddComponent<Image>().color = new Color(.01f,.02f,.035f,1);
        var modal = root.gameObject.AddComponent<Canvas>(); modal.overrideSorting = true; modal.sortingOrder = 400;
        root.gameObject.AddComponent<GraphicRaycaster>();
        Label(root, "CapacityHeading", GameText.Get("items70.capacityTitle"), .10f,.77f,.90f,.90f, 24);
        resourceCapacityText = Label(root, "CapacityExplanation", "", .10f,.30f,.90f,.75f, 20);
        Button(root, "OpenStorageBuilding", GameText.Get("items70.storageLink"), .10f,.12f,.48f,.24f, OpenStorageCapacity);
        Button(root, "CloseCapacity", GameText.Get("items70.back"), .52f,.12f,.90f,.24f, HideResourceCapacity);
        root.gameObject.SetActive(false);
    }
    public void ShowResourceCapacity()
    {
        var save = GameSaveService.Current; if (resourceCapacityModal == null) return;
        int capacity = NexusEconomyRules.MaterialsCapacity(save);
        resourceCapacityText.text = GameText.Get("items70.capacityExplanation", GameText.Arg("materials", save.nexusMaterials), GameText.Arg("capacity", capacity)) +
            "\n\n" + GameText.Get(save.nexusMaterials >= capacity ? "items70.capacityFull" : "items70.capacityAvailable");
        resourceCapacityModal.transform.SetAsLastSibling(); resourceCapacityModal.SetActive(true);
    }
    void HideResourceCapacity() { if (resourceCapacityModal != null) resourceCapacityModal.SetActive(false); }
    void OpenStorageCapacity()
    {
        HideResourceCapacity(); Show(NexusPage.Nexus);
        if (CurrentPage != NexusPage.Nexus) return;
        var save = GameSaveService.Current;
        var storage = NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) ?? NexusBaseRules.FindFirst(save, NexusBuildingType.Forge);
        if (storage != null) nexusWorldView?.FocusResourceBuilding(storage.instanceId);
        else
        {
            ToggleConstructionCatalog();
            if (baseToast != null) baseToast.text = GameText.Get("items70.buildArsenal");
        }
    }
}
