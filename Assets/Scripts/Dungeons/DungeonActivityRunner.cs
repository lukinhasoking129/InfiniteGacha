using UnityEngine;

/// Campaign jobs continue whether Nexus or Tower presentation is open; replay snapshots are never touched.
public sealed class DungeonActivityRunner : MonoBehaviour
{
    float next;
    void Update()
    {
        if(Time.unscaledTime<next)return;next=Time.unscaledTime+5;
        if(DungeonActivityRules.Accrue(GameSaveService.Current,DungeonActivityRules.Clock))GameSaveService.Save();
    }
    void OnApplicationPause(bool paused){if(paused)Flush();}
    void OnApplicationFocus(bool focused){if(!focused)Flush();}
    void OnApplicationQuit()=>Flush();
    void Flush(){if(DungeonActivityRules.Enabled(GameSaveService.Current)){DungeonActivityRules.Accrue(GameSaveService.Current,DungeonActivityRules.Clock);GameSaveService.Save();}}
}
