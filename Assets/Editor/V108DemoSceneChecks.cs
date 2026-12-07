using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V108DemoSceneChecks
{
    const string Active="V108.Demo.Active",Output="V108.Demo.Output";
    static bool ended;static int step,frames,checks,code;static double deadline;
    static IDisposable store;static string before,error;
    static V108DemoSceneChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        var folder="Docs/0.108.0/DemoScene/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        SessionState.SetString(Output,folder);SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.OpenScene("Assets/Scenes/ModularAttachmentsV108.unity");EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        ended=false;step=frames=checks=code=0;error=null;deadline=EditorApplication.timeSinceStartup+90;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))error=message;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying)
        {store?.Dispose();store=null;SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}
        if(!EditorApplication.isPlaying||ended||++frames<5)return;
        try
        {
            var demos=UnityEngine.Object.FindObjectsOfType<ModularAttachmentsDemo>();
            Check(demos.Length==2,"Demo actors missing");
            if(step==0)
            {
                store=GameSaveService.OpenIsolatedValidationStore();before=JsonUtility.ToJson(GameSaveService.Current);
                foreach(var demo in demos)
                {
                    var view=demo.GetComponent<ModularCharacterView>();Check(view!=null&&view.HairAttachment!=null&&view.GetSkinnedAttachment(ModularAttachmentSlot.Top)!=null,"Initial socket/shared top missing");
                    demo.hairStyle=2;demo.externalTop=false;demo.motion="Run";
                }
                step=1;frames=0;return;
            }
            if(step==1)
            {
                foreach(var demo in demos)
                {
                    var view=demo.GetComponent<ModularCharacterView>();Check(view.HairAttachment==null&&view.GetSkinnedAttachment(ModularAttachmentSlot.Top)==null,"Demo toggle failed");
                    Check(view.Model.GetComponentsInChildren<Renderer>(true).Count(r=>r.name.StartsWith("Hair2_")&&r.gameObject.activeSelf)==3,"Legacy hair not restored");
                    demo.hairStyle=10;demo.externalTop=true;demo.motion="Slash";
                }
                step=2;frames=0;return;
            }
            foreach(var demo in demos)
            {var view=demo.GetComponent<ModularCharacterView>();Check(view.HairAttachment!=null&&view.GetSkinnedAttachment(ModularAttachmentSlot.Top)!=null,"Demo restore failed");}
            Check(before==JsonUtility.ToJson(GameSaveService.Current),"Demo changed campaign/RNG");
            Finish(true,"Native scene Start/Update, Inspector-equivalent toggles, legacy fallback and isolated save purity. No physical device/input claim.");
        }
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Finish(bool passed,string reason)
    {
        if(ended)return;ended=true;code=passed?0:1;
        File.WriteAllText(SessionState.GetString(Output,"")+"/result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        EditorApplication.ExitPlaymode();
    }
}
