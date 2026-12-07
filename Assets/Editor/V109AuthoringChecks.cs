using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V109AuthoringChecks
{
    const string Active="V109.Authoring.Active",Output="V109.Authoring.Output";
    static bool ended;static int step,frames,checks,code;static double deadline;
    static IDisposable store;static string before,error;
    static V109AuthoringChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        string folder="Docs/0.109.0/Authoring/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        SessionState.SetString(Output,folder);SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.OpenScene("Assets/Scenes/ModularWardrobeV109.unity");EditorApplication.EnterPlaymode();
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
            var demos=UnityEngine.Object.FindObjectsOfType<ModularWardrobeDemo>();Check(demos.Length==2,"Review scene actors missing");
            if(step==0)
            {
                store=GameSaveService.OpenIsolatedValidationStore();before=JsonUtility.ToJson(GameSaveService.Current);
                foreach(var demo in demos)
                {
                    var view=demo.GetComponent<ModularCharacterView>();Check(view!=null&&view.FaceAttachment!=null&&view.HairAttachment!=null,"Review Start missing socket");
                    Check((demo.topStyle==12)==(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)!=null),"Initial garment selection wrong");
                    demo.faceStyle=2;demo.hairStyle=2;demo.topStyle=demo.bottomStyle=demo.bootsStyle=0;demo.motion="Run";
                }
                step=1;frames=0;return;
            }
            if(step==1)
            {
                foreach(var demo in demos)
                {
                    var view=demo.GetComponent<ModularCharacterView>();Check(view.FaceAttachment==null&&view.HairAttachment==null,"Legacy sockets not restored");
                    Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)==null,"Legacy top not restored");
                    Check(view.Model.GetComponentsInChildren<Renderer>(true).Count(r=>r.name.StartsWith("Face2_")&&r.gameObject.activeSelf)==3,"Legacy face missing");
                    demo.faceStyle=6;demo.hairStyle=10;demo.topStyle=12;demo.bottomStyle=6;demo.bootsStyle=3;demo.motion="Slash";
                }
                step=2;frames=0;return;
            }
            foreach(var demo in demos)
            {
                var view=demo.GetComponent<ModularCharacterView>();Check(view.FaceAttachment!=null&&view.HairAttachment!=null,"Socket restoration failed");
                foreach(var slot in new[]{ModularAttachmentSlot.Top,ModularAttachmentSlot.Bottom,ModularAttachmentSlot.Boots})Check(view.GetSkinnedAttachment(slot)!=null,"Garment restoration failed: "+slot);
            }
            Check(before==JsonUtility.ToJson(GameSaveService.Current),"Review mutated campaign/RNG");
            Finish(true,"Actual native scene Start/Update and Inspector-equivalent visual style toggles. No device or physical input certification.");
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
