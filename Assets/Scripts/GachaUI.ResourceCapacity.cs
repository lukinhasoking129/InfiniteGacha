using UnityEngine;
using UnityEngine.UI;

public partial class GachaUI
{
    Button currencyCapacityButton;
    void RefreshCurrencyCapacityLink(GameSaveData save)
    {
        if (gemsText == null) return;
        if (currencyCapacityButton == null)
        {
            currencyCapacityButton = gemsText.GetComponent<Button>() ?? gemsText.gameObject.AddComponent<Button>();
            currencyCapacityButton.targetGraphic = gemsText;
            currencyCapacityButton.onClick.AddListener(() => NavigationUI?.ShowResourceCapacity());
        }
        gemsText.raycastTarget = true;
        gemsText.color = save.gold >= NexusEconomyRules.GoldCapacity(save) ? new Color(1f,.79f,.48f) : new Color(.90f,.94f,1);
    }
}
