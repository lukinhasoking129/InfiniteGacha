using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// Only enabled by an explicit validation flag in a built player; never writes a campaign.
public sealed class FtueDemoSmokeProbe : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!Application.isEditor && GameSaveService.IsValidationSession &&
            Array.IndexOf(Environment.GetCommandLineArgs(),"-p14DemoSmoke")>=0)
            new GameObject("DemoSmokeProbe").AddComponent<FtueDemoSmokeProbe>();
    }
    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(2);
        bool ok=false; string message;
        GameSaveData save=GameSaveService.Current;
        int oldHighest=save.highestTowerFloor,oldSelected=save.selectedTowerFloor;
        try
        {
            if(!DemoBuildRules.Enabled)throw new InvalidOperationException("Demo build define absent");
            if(!GameSaveService.SavePath.Contains("DEMO"))throw new InvalidOperationException("Demo save not isolated");
            save.highestTowerFloor=10;save.selectedTowerFloor=11;
            if(CampaignRules.StartMission(save,out _) || save.activeMission!=null)throw new InvalidOperationException("Floor 11 gate failed in player");
            GachaUI ui=FindObjectOfType<GachaUI>();ui.StartupUI.DismissForAutomatedTest();ui.GetComponent<FtueController>().ShowDemoEnd();
            bool found=false;foreach(Button button in ui.gemsText.GetComponentInParent<Canvas>().GetComponentsInChildren<Button>())if(button.name=="DemoWishlist")found=true;
            if(!found)throw new InvalidOperationException("Demo end CTA not created");
            ok=true;message="PASS compiled demo flag, separate save directory, real floor 11 gate, end CTA. Device/human pacing not certified.";
        }
        catch(Exception error){message="FAIL "+error.Message;Debug.LogException(error);}
        finally{save.highestTowerFloor=oldHighest;save.selectedTowerFloor=oldSelected;}
        string[] args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-p14DemoOutput");
        if(index>=0 && index+1<args.Length){Directory.CreateDirectory(args[index+1]);File.WriteAllText(Path.Combine(args[index+1],"demo-player-smoke.txt"),message);}
        Debug.Log("P14_DEMO_SMOKE "+message);Application.Quit(ok?0:1);
    }
}
