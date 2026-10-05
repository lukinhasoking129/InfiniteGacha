using UnityEngine;

/// Campaign jobs continue whether Nexus or Tower presentation is open; replay snapshots are never touched.
public sealed class DungeonActivityRunner : MonoBehaviour
{
    float next;
    GachaUI owner;
    public void Initialize(GachaUI ui) { owner=ui; Settle(false); }
    void Update()
    {
        if(Time.unscaledTime<next)return;next=Time.unscaledTime+5;
        Settle(false);
    }
    // Mobile suspends Update: account for elapsed UTC on BOTH departure and return.
    void OnApplicationPause(bool paused){next=0;Settle(true);}
    void OnApplicationFocus(bool focused){next=0;Settle(true);}
    void OnApplicationQuit()=>Settle(true);
    void Settle(bool persist)
    {
        var save=GameSaveService.Current;
        if(GameSaveService.WriteProtected || !DungeonActivityRules.Enabled(save))return;
        bool changed=DungeonActivityRules.Accrue(save,DungeonActivityRules.Clock);
        if(changed || persist)GameSaveService.Save();
        if(changed)
        {
            owner?.currency?.RefreshFromSave();
            owner?.NavigationUI?.RefreshDungeonProgress();
            DungeonManagementView.ActiveView?.RefreshFarmProgress();
        }
    }
}
