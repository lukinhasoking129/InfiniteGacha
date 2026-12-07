#if UNITY_EDITOR
using UnityEngine;

public sealed partial class GameAudioManager
{
    public void PumpCaptureForValidation()
    {
        if(!GameSaveService.IsValidationSession)throw new System.InvalidOperationException("Isolated capture required");
        appUnfocused=appPaused=silent=false;RefreshSuspension();UpdateMusic();UpdateVoiceMix();
    }
}
public sealed partial class GameAudioEventRouter
{
    ExpeditionArenaView validationArena;
    public void BindCaptureForValidation(ExpeditionArenaView arena){validationArena=arena;}
    public void PumpCaptureForValidation() { FlushContacts(); }
}
public sealed partial class GameAudioWorldObserver
{
    public void TickCaptureForValidation(MissionRun run,ExpeditionArenaView view)
    {
        arena=view;
        if(observed!=run){observed=run;System.Array.Clear(tracks,0,tracks.Length);}
        int index=0;foreach(var unit in run.heroes)Observe(unit,index++,run);
        foreach(var unit in run.enemies){if(index>=tracks.Length)break;Observe(unit,index++,run);}
        if(listener!=null)listener.transform.SetPositionAndRotation(view.PresentationPosition(run.heroes[0])+Vector3.up*2,view.AudioCamera.transform.rotation);
    }
}
#endif
