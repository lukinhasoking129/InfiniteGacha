using UnityEngine;

public sealed partial class NexusNavigationUI
{
    MemorialHallView memorialHall;
    public MemorialHallView MemorialHall => memorialHall;
    public void OpenMemorialHall()
    {
        if (!RequireTutorialAction("Facilities")) return;
        if (baseContextPanel != null) baseContextPanel.SetActive(false);
        if (deathNoticePanel != null) deathNoticePanel.SetActive(false);
        if (memorialHall == null) memorialHall=MemorialHallView.Create(title.transform.parent,font);
        memorialHall.Show(GameSaveService.Current);
    }
}
