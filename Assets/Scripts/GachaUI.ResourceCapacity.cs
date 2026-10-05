using UnityEngine;

public partial class GachaUI
{
    void RefreshCurrencyCapacityLink(GameSaveData save)
    {
        if (gemsText == null) return;
        gemsText.raycastTarget = false;
        gemsText.color = new Color(.90f,.94f,1);
    }
}
