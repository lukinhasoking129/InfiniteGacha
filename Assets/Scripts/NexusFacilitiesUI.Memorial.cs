using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    MemorialHallView memorialHall;
    Button memorialEntryButton;
    public MemorialHallView MemorialHall => memorialHall;
    public void OpenMemorialHall()
    {
        if (!RequireTutorialAction("Facilities")) return;
        if (!MemorialRules.HasHall(GameSaveService.Current))
        {
            if (baseToast != null) baseToast.text = GameText.Get("lifecycle82.hallRequired");
            return;
        }
        if (baseContextPanel != null) baseContextPanel.SetActive(false);
        if (deathNoticePanel != null) deathNoticePanel.SetActive(false);
        if (memorialHall == null) memorialHall=MemorialHallView.Create(title.transform.parent,font);
        memorialHall.Show(GameSaveService.Current);
    }

    void RefreshMemorialAccess()
    {
        if (memorialEntryButton != null)
            memorialEntryButton.gameObject.SetActive(MemorialRules.HasHall(GameSaveService.Current));
    }
}
