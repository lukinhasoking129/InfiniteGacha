using UnityEngine;

public partial class GachaUI
{
    public SummonCeremony Ceremony { get; private set; }
    SummonArchiveUI summonArchive;
    void InitializeSummonExperience(Canvas canvas)
    {
        if(canvas==null)return;
        // Reserve a distinct utility row below the existing hero/equipment selector.
        if(resultsView!=null)SetRect(resultsView.transform as RectTransform,new Vector2(.055f,.19f),new Vector2(.945f,.62f));
        Ceremony=gameObject.AddComponent<SummonCeremony>();Ceremony.Initialize(canvas);
        summonArchive=gameObject.AddComponent<SummonArchiveUI>();summonArchive.Initialize(canvas,gacha);
    }
    void RefreshSummonExperience(bool visible)
    {
        if(summonArchive!=null)summonArchive.SetVisible(visible);
        if(!visible&&Ceremony!=null)Ceremony.Close();
    }
}
