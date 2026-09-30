using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class V063ModularGameplayCaptures
{
    const string Key="V063.VisualGameplay.Active";
    const string Folder="Docs/0.63.0/Captures/";
    static bool started,done;
    static int exitCode;
    static double deadline;
    static V063ModularGameplayCaptures()
    {
        if(SessionState.GetBool(Key,false))
        {
            deadline=EditorApplication.timeSinceStartup+150;
            EditorApplication.update+=Tick;
        }
    }
    public static void Run()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Key,true);
        deadline=EditorApplication.timeSinceStartup+150;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if(done&&!EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Key);EditorApplication.update-=Tick;
            EditorApplication.Exit(exitCode);return;
        }
        if(deadline>0&&EditorApplication.timeSinceStartup>deadline){Finish(false,"timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(ui==null||ui.NavigationUI==null||ui.Expedition==null)return;
        started=true;ui.StartCoroutine(Safe(Capture(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(true)
        {
            object current=null;bool more;
            try{more=work.MoveNext();if(more)current=work.Current;}
            catch(Exception error){Debug.LogException(error);Finish(false,error.Message);yield break;}
        if(!more){Finish(true,"Nexus Dwarf/Fae and combat Dwarf/Fae/Rider");yield break;}
            yield return current;
        }
    }
    static IEnumerator Capture(GachaUI ui)
    {
        yield return null;
        var save=GameSaveService.Current;save.heroes.Clear();save.partyHeroIds.Clear();
        var dwarf=ModularCharacterChecks.ReviewHero(false);dwarf.race=HeroRace.Dwarf;dwarf.visualSeed=6300101;
        var rider=ModularCharacterChecks.ReviewHero(true);rider.race=HeroRace.Human;rider.visualSeed=6300202;
        var fae=ModularCharacterChecks.ReviewHero(true);fae.race=HeroRace.Fae;fae.visualSeed=6300302;
        string suffix=Guid.NewGuid().ToString("N");dwarf.instanceId+="-d-"+suffix;rider.instanceId+="-r-"+suffix;fae.instanceId+="-f-"+suffix;
        foreach(var hero in new[]{dwarf,rider,fae})
        {
            hero.trust=95;hero.morale=95;hero.courage=95;hero.teamwork=95;
            hero.temperament=HeroTemperament.Disciplined;
            save.heroes.Add(hero);save.partyHeroIds.Add(hero.instanceId);
        }
        save.activeMission=null;save.missionInProgress=false;save.tutorialCompleted=true;
        save.combatControlMode=CombatControlMode.Automatic;
        var canvas=ui.gemsText.GetComponentInParent<Canvas>();
        canvas.transform.Find("StartupScreen").gameObject.SetActive(false);
        ui.inventory.NotifyProgressChanged();
        ui.NavigationUI.Show(NexusPage.Nexus);yield return null;yield return null;
        Directory.CreateDirectory(Folder);
        var world=UnityEngine.Object.FindObjectOfType<NexusWorldView>();
        Require(world!=null&&world.ResidentCount>=3,"Nexus residents not present");
        var nexusDwarf=UnityEngine.Object.FindObjectsOfType<ModularCharacterView>()
            .FirstOrDefault(view=>view.Profile.seed==dwarf.visualSeed);
        var nexusFae=UnityEngine.Object.FindObjectsOfType<ModularCharacterView>()
            .FirstOrDefault(view=>view.Profile.seed==fae.visualSeed);
        Require(nexusDwarf!=null,"Dwarf did not use modular kit in Nexus");
        Require(nexusFae!=null,"Fae did not use modular kit in Nexus");
        world.CaptureFrame(Path.GetFullPath(Folder+"Nexus-Dwarf-v063.png"));
        CaptureClose(world.AudioCamera,nexusDwarf.transform.position+Vector3.up*.8f,4.7f,
            -nexusDwarf.transform.forward+Vector3.up*.28f,
            Folder+"Nexus-Dwarf-close-v063.png");
        CaptureClose(world.AudioCamera,nexusFae.transform.position+Vector3.up*.9f,5.0f,
            -nexusFae.transform.forward+Vector3.up*.28f,
            Folder+"Nexus-Fae-close-v063.png");
        ui.Expedition.StartOrResume();yield return null;yield return null;
        Require(ui.Expedition.Run!=null,"Mission not started");
        var mounted=ui.Expedition.Run.heroes.FirstOrDefault(unit=>unit.id==rider.instanceId);
        Require(mounted!=null,"Rider combat unit missing");
        mounted.mounted=true;mounted.mountType="Cavalo de Campanha";
        ui.Expedition.AcceptBriefing();ui.Expedition.PauseForBriefing();
        yield return new WaitForSecondsRealtime(.6f);
        var modular=UnityEngine.Object.FindObjectsOfType<ModularCharacterView>();
        Require(modular.Any(view=>view.Profile.seed==dwarf.visualSeed),"Dwarf did not use modular kit in combat");
        Require(modular.Any(view=>view.Profile.seed==fae.visualSeed),"Fae did not use modular kit in combat");
        Require(modular.Any(view=>view.Profile.seed==rider.visualSeed&&view.IsMounted),"Rider did not use mounted kit in combat");
        Require(UnityEngine.Object.FindObjectOfType<ModularMountVisual>()!=null,"Authored horse not present in combat");
        ui.Expedition.CaptureArenaFrame(Path.GetFullPath(Folder+"Combat-Dwarf-Rider-v063.png"));
        var combatDwarf=modular.First(view=>view.Profile.seed==dwarf.visualSeed);
        var combatFae=modular.First(view=>view.Profile.seed==fae.visualSeed);
        var combatRider=modular.First(view=>view.Profile.seed==rider.visualSeed&&view.IsMounted);
        CaptureClose(ui.Expedition.AudioCamera,
            (combatDwarf.transform.position+combatRider.transform.position)*.5f+Vector3.up*.9f,
            6.5f,-combatDwarf.transform.forward+Vector3.up*.38f,
            Folder+"Combat-Dwarf-Rider-close-v063.png");
        CaptureClose(ui.Expedition.AudioCamera,combatFae.transform.position+Vector3.up*.9f,
            5.3f,-combatFae.transform.forward+Vector3.up*.34f,
            Folder+"Combat-Fae-close-v063.png");
        File.WriteAllText(Folder+"/gameplay-index.txt",
            "Unity 2022.3.62f3 player in Editor, URP camera; real GachaDemo NexusWorldView and ExpeditionArenaView captures.\n"+
            "Dwarf male visual seed 6300101; Human female rider 6300202; Fae female 6300302; mount Cavalo de Campanha.\n"+
            "Wide captures: NexusWorldView.CaptureFrame and ExpeditionArenaView.CaptureArenaFrame. Close captures: same live scene cameras temporarily reframed at 1024x1024, 36 degree FOV.\n"+
            "Combat scene paused before its first simulation tick for unobstructed model review; validation session flag, personal save untouched. Screen dimensions are in PNG headers.\n");
    }
    static void CaptureClose(Camera camera,Vector3 focus,float distance,Vector3 direction,string path)
    {
        Require(camera!=null,"Live scene camera missing for close capture");
        var previousTarget=camera.targetTexture;
        var previousPosition=camera.transform.position;
        var previousRotation=camera.transform.rotation;
        float previousFov=camera.fieldOfView;
        var previousActive=RenderTexture.active;
        var texture=new RenderTexture(1024,1024,24,RenderTextureFormat.ARGB32);
        var frame=new Texture2D(1024,1024,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=texture;camera.fieldOfView=36f;
            camera.transform.position=focus+direction.normalized*distance;
            camera.transform.LookAt(focus);
            camera.Render();RenderTexture.active=texture;
            frame.ReadPixels(new Rect(0,0,1024,1024),0,0,false);frame.Apply(false,false);
            File.WriteAllBytes(path,frame.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active=previousActive;camera.targetTexture=previousTarget;
            camera.fieldOfView=previousFov;camera.transform.SetPositionAndRotation(previousPosition,previousRotation);
            UnityEngine.Object.Destroy(texture);UnityEngine.Object.Destroy(frame);
        }
    }
    static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    static void Finish(bool passed,string message)
    {
        Debug.Log("V063_GAMEPLAY_CAPTURE_"+(passed?"PASS ":"FAIL ")+message);
        exitCode=passed?0:1;done=true;
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
