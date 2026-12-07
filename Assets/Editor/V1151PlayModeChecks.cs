using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static partial class V1151PlayModeChecks
{
    const string Active="V1151.Active", Report="V1151.Report", Part="V1151.Part";
    static IEnumerator task; static IDisposable isolated; static int checks,exit;
    static bool ended; static string error; static double deadline;
    static string Folder=>SessionState.GetString(Report,"Docs/0.115.1/Captures");
    static V1151PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()=>Start(0);
    public static void RunBladesBatch()=>Start(1);
    static void Start(int part)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetInt(Part,part);SessionState.SetString(Report,"Docs/0.115.1/Captures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){task=null;ended=false;checks=exit=0;error=null;deadline=EditorApplication.timeSinceStartup+240;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string message,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))error=message;}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(ended)return;
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Fixture timeout");return;}
        if(!EditorApplication.isPlaying)return;
        try{if(task==null){isolated=GameSaveService.OpenIsolatedValidationStore();task=Sequence(Run());}if(!task.MoveNext())Finish(true,"Windows PlayMode held-frame captures, not new animation or device certification.");}
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Finish(bool success,string reason)
    {
        if(ended)return;ended=true;exit=success?0:1;(task as IDisposable)?.Dispose();task=null;isolated?.Dispose();isolated=null;
        Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static IEnumerator Sequence(IEnumerator source)
    {
        try{while(source.MoveNext()){if(source.Current is IEnumerator child){var nested=Sequence(child);try{while(nested.MoveNext())yield return nested.Current;}finally{(nested as IDisposable)?.Dispose();}}else yield return source.Current;}}
        finally{(source as IDisposable)?.Dispose();}
    }
    static IEnumerator Frame(){int start=Time.frameCount;while(Time.frameCount==start)yield return null;}
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);string campaign=JsonUtility.ToJson(GameSaveService.Current);
        int cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length,registry=GameRenderPipeline.RegisteredCameraCount;
        var weapons=SessionState.GetInt(Part,0)==0?new[]{HeroWeapon.Shield,HeroWeapon.Katana,HeroWeapon.Wakizashi}:new[]{HeroWeapon.Dao,HeroWeapon.Nodachi,HeroWeapon.Scimitar,HeroWeapon.Falchion,HeroWeapon.Jian,HeroWeapon.Rapier,HeroWeapon.Pistol};
        foreach(var weapon in weapons)foreach(bool female in new[]{false,true})
        {
            var unit=V115DomainChecks.Sample(weapon);unit.gender=female?HeroGender.Feminino:HeroGender.Masculino;
            var avatar=ProceduralAvatarFactory.Build(unit,null,29);
            try
            {
                avatar.GetComponent<ModularCharacterView>().enabled=false;avatar.GetComponent<ProceduralAvatarMotion>().enabled=false;
                foreach(var lod in avatar.GetComponentsInChildren<LODGroup>(true))if(lod.enabled)lod.ForceLOD(0);
                yield return Frame();yield return CaptureWeapon(avatar,weapon,female);
            }
            finally{UnityEngine.Object.DestroyImmediate(avatar);}
            yield return Frame();GC.Collect();var unload=Resources.UnloadUnusedAssets();while(!unload.isDone)yield return null;
        }
        // A compatible compact blade in the opposite hand must be inspected separately.
        if(SessionState.GetInt(Part,0)==0)
        {
            var unit=V115DomainChecks.Sample(HeroWeapon.Sword);unit.offHandWeapon=HeroWeapon.Wakizashi;
            var avatar=ProceduralAvatarFactory.Build(unit,null,29);
            try
            {
                avatar.GetComponent<ModularCharacterView>().enabled=false;avatar.GetComponent<ProceduralAvatarMotion>().enabled=false;
                foreach(var lod in avatar.GetComponentsInChildren<LODGroup>(true))if(lod.enabled)lod.ForceLOD(0);
                yield return CaptureWeapon(avatar,HeroWeapon.Wakizashi,false,"-OffHand");
            }
            finally{UnityEngine.Object.DestroyImmediate(avatar);}
        }
        yield return Frame();Check(campaign==JsonUtility.ToJson(GameSaveService.Current),"Capture changes campaign/RNG");
        Check(UnityEngine.Object.FindObjectsOfType<MeshyWeaponSocket>().Length==0,"Socket leak");
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras&&GameRenderPipeline.RegisteredCameraCount==registry,"Camera leak");
        Check(!Resources.FindObjectsOfTypeAll<RenderTexture>().Any(r=>r.name=="V1151Capture"),"RenderTexture leak");
    }
}
