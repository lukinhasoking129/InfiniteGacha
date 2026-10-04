using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Gameplay entry integration. Graphics are opt-in; headless runs never claim screenshots.</summary>
[InitializeOnLoad]
public static class V073PlayModeChecks
{
    const string Flag="V073.Play.Active",Graphics="V073.Play.Graphics";
    static bool started,finished;static int checks,code;static double deadline;static string failure;
    static V073PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated save required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+200;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Check(bool condition,string text){checks++;if(!condition)throw new InvalidOperationException(text);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying)
        {SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.StartupUI==null||ui.NavigationUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){UnityEngine.Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"BeginPlacement uses shared planner; six unrelated facilities, both recipes and suggested preview confirmation");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save=GameSaveService.Current;var fixture=V073DomainChecks.Fixture();
        save.tutorialCompleted=true;if(save.ftue!=null)save.ftue.skipped=true;save.activeMission=null;save.story=null;
        save.nexusBuildings=fixture.nexusBuildings;save.nexusLayoutVersion=NexusBaseRules.CurrentLayoutVersion;
        save.settlement=fixture.settlement;save.gems=save.nexusMaterials=10000;save.facilityPerformanceResearchLevel=0;
        var core=NexusBaseRules.FindFirst(save,NexusBuildingType.NexusCore);core.level=3;
        var root=V059DomainChecks.Add(save,NexusBuildingType.Forge,-3,-3,2);
        ui.StartupUI.DismissForAutomatedTest();ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        var world=UnityEngine.Object.FindObjectOfType<NexusWorldView>();Check(world!=null,"Missing Nexus world");
        foreach(string id in new[]{"Inn","Altar","Temple","TrainingGround","Inn","Inn"})
        {
            int prior=save.nexusBuildings.Count;world.BeginPlacement(id);yield return null;
            Check(save.nexusBuildings.Count==prior+1&&!world.IsEditing,"normal build entry did not auto-place "+id);
            Check(NexusBaseRules.FusionReservations(save).Exists(p=>p.rootId==root.instanceId),"world entry boxed Arsenal in");
        }
        Capture(ui,"Automatic-six-buildings");
        foreach(string id in new[]{"Smithy","Carpentry","ReinforcementFacility"})
        {world.BeginPlacement(id);yield return null;Check(NexusBaseRules.FindFirst(save,(NexusBuildingType)Enum.Parse(typeof(NexusBuildingType),id))!=null,"annex entry failed "+id);}
        Check(NexusBaseRules.CanFuseEquipmentWorkshop(save,root.instanceId,out _),"world-built equipment complex cannot fuse");Capture(ui,"Automatic-equipment-ready");
        Check(NexusBaseRules.TryFuseEquipmentWorkshop(save,root.instanceId,out _),"world-built workshop fusion failed");
        world.RefreshBase(save,save.heroes);yield return null;Capture(ui,"Automatic-workshop");
        save.facilityPerformanceResearchLevel=2;
        world.BeginPlacement("MagicResearchLaboratory");yield return null;
        Check(world.IsEditing&&world.PreviewValid,"suggested modern preview invalid");ConfirmSuggestion(world);yield return null;
        var research=NexusBaseRules.FindFirst(save,NexusBuildingType.MagicResearchLaboratory);Check(research!=null,"manual confirm lost suggestion");research.level=2;
        foreach(string id in new[]{"Library","AlchemyLaboratory"})
        {world.BeginPlacement(id);yield return null;Check(world.PreviewValid,"missing reserved preview "+id);ConfirmSuggestion(world);yield return null;}
        Check(NexusBaseRules.CanFuseMagicHall(save,research.instanceId,out _),"suggested magic complex cannot fuse");Capture(ui,"Automatic-magic-ready");
    }
    static void Capture(GachaUI ui,string name)
    {if(SessionState.GetBool(Graphics,false)){Directory.CreateDirectory("Docs/0.73.0/Captures");GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(),Path.GetFullPath("Docs/0.73.0/Captures/"+name+".png"));}}
    static void ConfirmSuggestion(NexusWorldView world)
    {
        // Headless cannot raycast the GPU texture. Pin the suggested ghost only; use the real public commit.
        typeof(NexusWorldView).GetField("previewPinned",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(world,true);
        world.ConfirmEditing();
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.73.0");
        File.WriteAllText("Docs/0.73.0/"+(SessionState.GetBool(Graphics,false)?"ui-checks.txt":"headless-scene-checks.txt"),(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        UnityEngine.Debug.Log("V073_SCENE_"+(success?"PASS ":"FAIL ")+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
