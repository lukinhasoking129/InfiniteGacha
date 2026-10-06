using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Profiling;

[InitializeOnLoad]
public static class ModularGameplayChecks
{
    const string Key="V044.Play.Active";static bool started,done;static int code;static double deadline;
    static ModularGameplayChecks(){if(SessionState.GetBool(Key,false)){deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;}}
    public static void Run()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required.");
        SessionState.SetBool(Key,true);deadline=EditorApplication.timeSinceStartup+120;EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if(done&&!EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(deadline>0&&EditorApplication.timeSinceStartup>deadline){Finish(false,"Visual gameplay test timed out");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.NavigationUI==null||ui.Expedition==null)return;
        started=true;ui.StartCoroutine(Safe(Check(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(true)
        {
            object next=null;bool more;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Nexus, cards, equipment, combat, return and local profile");yield break;}yield return next;
        }
    }
    static void Finish(bool passed,string message){Debug.Log("V044_GAMEPLAY_"+(passed?"PASS ":"FAIL ")+message);code=passed?0:1;done=true;if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
    static IEnumerator Check(GachaUI ui)
    {
        yield return null;
        var save=GameSaveService.Current;save.heroes.Clear();save.partyHeroIds.Clear();
        var male=ModularCharacterChecks.ReviewHero(false);var female=ModularCharacterChecks.ReviewHero(true);
        // No previous validation portrait may mask a capture regression.
        string runId=Guid.NewGuid().ToString("N");male.instanceId+="-"+runId;female.instanceId+="-"+runId;
        foreach(var h in new[]{male,female}){h.trust=95;h.morale=95;h.courage=95;h.teamwork=95;h.temperament=HeroTemperament.Disciplined;save.heroes.Add(h);save.partyHeroIds.Add(h.instanceId);}
        save.activeMission=null;save.missionInProgress=false;save.tutorialCompleted=true;save.combatControlMode=CombatControlMode.Automatic;
        var canvas=ui.gemsText.GetComponentInParent<Canvas>();canvas.transform.Find("StartupScreen").gameObject.SetActive(false);
        ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Nexus);yield return null;yield return null;
        string folder="Docs/Visual-v044/Captures/";Directory.CreateDirectory(folder);
        var world=UnityEngine.Object.FindObjectOfType<NexusWorldView>();Require(world!=null&&world.ResidentCount>=2,"Two Nexus residents");
        var nexusViews=UnityEngine.Object.FindObjectsOfType<ModularCharacterView>();Require(nexusViews.Length>=2,"FBX avatars are active in Nexus");
        world.CaptureFrame(Path.GetFullPath(folder+"Nexus-gameplay.png"));
        ui.NavigationUI.Show(NexusPage.Heroes);yield return null;yield return null;
        var cards=UnityEngine.Object.FindObjectsOfType<HeroRosterCardView>();Require(cards.Length>=2,"Roster cards");
        for(int wait=0;wait<cards.Length+2;wait++)yield return null;
        Require(cards.All(c=>c.Portrait.texture!=null),"Cards captured from actual models");
        GachaUiSmokeChecks.CaptureFullCanvas(canvas,Path.GetFullPath(folder+"Cards-gameplay.png"));
        var roster=ui.NavigationUI.HeroCollection;roster.Select(cards[0].Hero);roster.ToggleSelectedModel();yield return null;
        Require(roster.SelectedModel!=null&&roster.SelectedModel.instance.GetComponentInChildren<ModularCharacterView>()!=null,"Card flip uses FBX model");roster.ToggleSelectedModel();
        Texture old=HeroCardPortraitService.LoadCurrent(male);male.weapon=HeroWeapon.Bow;
        Require(HeroCardPortraitService.LoadCurrent(male)==old,"Card remains immutable after gear change");
        ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        var live=UnityEngine.Object.FindObjectsOfType<ModularCharacterView>().First(v=>v.Profile.seed==male.visualSeed);live.RefreshEquipment();Require(live.VisibleWeapon==HeroWeapon.Bow,"Nexus updates equipped weapon without respawn");
        male.weapon=HeroWeapon.Spear;female.weapon=HeroWeapon.Axe;female.offHandWeapon=HeroWeapon.None;
        live.RefreshEquipment();Require(live.VisibleWeapon==HeroWeapon.Spear,"New polearm FBX updates in Nexus");
        ui.Expedition.StartOrResume();yield return null;yield return null;
        Require(ui.Expedition.Run!=null,"Mission started");ui.Expedition.AcceptBriefing();yield return new WaitForSecondsRealtime(.6f);
        Require(UnityEngine.Object.FindObjectsOfType<ModularCharacterView>().Length>=2,"FBX heroes rendered in combat");
        Require(UnityEngine.Object.FindObjectsOfType<ModularCharacterView>().Any(v=>v.VisibleWeapon==HeroWeapon.Spear),"Polearm remains modular in mission");
        ui.Expedition.CaptureArenaFrame(Path.GetFullPath(folder+"Combat-gameplay.png"));GachaUiSmokeChecks.CaptureFullCanvas(canvas,Path.GetFullPath(folder+"Combat-HUD.png"));
        // Whole running game, editor/D3D11. Do not present these as target-GPU benchmarks.
        var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1);
        var draw=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count",1);
        var passes=ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count",1);
        var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);
        var gpu=ProfilerRecorder.StartNew(ProfilerCategory.Render,"GPU Frame Time",1);
        var times=new List<float>();long maxGc=0,maxDraw=0,maxPass=0,maxCpu=0,maxGpu=0;float until=Time.realtimeSinceStartup+5;
        while(Time.realtimeSinceStartup<until)
        {
            yield return null;times.Add(Time.unscaledDeltaTime*1000);
            maxGc=Math.Max(maxGc,gc.LastValue);maxDraw=Math.Max(maxDraw,draw.LastValue);maxPass=Math.Max(maxPass,passes.LastValue);maxCpu=Math.Max(maxCpu,cpu.LastValue);maxGpu=Math.Max(maxGpu,gpu.LastValue);
        }
        gc.Dispose();draw.Dispose();passes.Dispose();cpu.Dispose();gpu.Dispose();times.Sort();
        File.WriteAllText("Docs/Visual-v044/gameplay-profile.txt","Environment: Unity editor, D3D11, "+SystemInfo.graphicsDeviceName+"\nResolution: "+Screen.width+"x"+Screen.height+"\nFrames: "+times.Count+"\nMedian frame ms: "+times[times.Count/2]+"\nP95 frame ms: "+times[(int)(times.Count*.95f)]+"\nPeak draw calls: "+maxDraw+"\nPeak SetPass: "+maxPass+"\nPeak GC bytes/frame (whole game): "+maxGc+"\nPeak CPU ns: "+maxCpu+"\nPeak GPU ns (0=unavailable): "+maxGpu+"\nAllocated memory: "+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()+"\nGameObjects (active): "+UnityEngine.Object.FindObjectsOfType<Transform>().Length+"\nTarget GTX1060/RX580 performance NOT certified.\n");
        save.testMode=true;ui.Expedition.Retreat();ui.Expedition.ReturnToNexus();yield return null;yield return null;Require(!ui.Expedition.ArenaOpen,"Returned from mission to Nexus");
    }
    static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
}
