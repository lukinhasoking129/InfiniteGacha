using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

/// Supplement to the complete existing HUD interaction fixture, not a replacement.
public static class V0961PlayModeChecks
{
    public static int Validate(GachaUI owner)
    {
        int count=0;
        Action<bool,string> check=(ok,why)=>{count++;if(!ok)throw new InvalidOperationException(why);};
        var hud=owner.NavigationUI.BaseHud; var world=owner.NavigationUI.AudioWorldView;
        var before=JsonUtility.ToJson(GameSaveService.Current);
        var size=world.ViewportResolution;int allocations=world.ViewportReallocations;
        for(int i=0;i<20;i++)world.RefreshViewport();
        check(world.ViewportResolution==size && world.ViewportReallocations==allocations,"Stable viewport reallocates");
        check(before==JsonUtility.ToJson(GameSaveService.Current),"Viewport changes save");
        var labels=owner.NavigationUI.AudioWorldView.GetComponentsInChildren<TextMesh>(true);
        foreach(var label in labels) if(label.name=="ResidentLabel") check(!label.GetComponent<Renderer>().enabled,"Rotated resident label remains visible");
        var controls=hud.GetComponentsInChildren<Button>(true);
        var observe=Array.Find(controls,b=>b.name=="BaseObserve");
        check(observe.GetComponentInChildren<Text>().text==NexusBaseHudView.T("observe"),"Ambiguous observe caption");
        observe.onClick.Invoke();check(hud.Reduced,"HUD did not hide");
        check(observe.gameObject.activeInHierarchy,"Restore HUD control disappeared");
        V096PlayModeChecks.CapturePolishState(owner,"hud-reduced");
        observe.onClick.Invoke();check(!hud.Reduced,"HUD did not restore");
        check(Array.Find(controls,b=>b.name=="WorldStories").transform.parent.name=="BaseMoreNavigation","Stories detached from More");
        var hidden=hud.transform.Find("BaseCameraTools/BaseRotateCamera");check(!hidden.gameObject.activeSelf,"Camera toolbar not consolidated");
        world.SetHudResidentLabel(GameSaveService.Current.heroes[0]);world.SetHudBuildingLabels(true);
        check(world.VisibleHudLabelCount<=12,"Unbounded labels");
        V096PlayModeChecks.CapturePolishState(owner,"screen-labels");
        world.ClearHudResidentLabel();world.SetHudBuildingLabels(false);
        var dialogue=owner.GetComponent<WorldDialogueController>();bool wasEnabled=dialogue.enabled;
        var s=GameSaveService.Current;var oldStory=s.story;var oldWorld=s.worldIdentity;int oldVersion=s.worldIdentityVersion;
        try
        {
            dialogue.enabled=false;s.story=new StoryProgress{schemaVersion=1};s.worldIdentity=WorldIdentityRules.Generate(s.worldSeed);s.worldIdentityVersion=1;
            hud.RefreshState();
            var more=Array.Find(controls,b=>b.name=="BaseMore");more.onClick.Invoke();
            var stories=Array.Find(controls,b=>b.name=="WorldStories");check(stories.gameObject.activeInHierarchy && dialogue.CanOpenLog,"Generated-world stories inaccessible");
            V096PlayModeChecks.CapturePolishState(owner,"more-navigation");
            stories.onClick.Invoke();check(dialogue.Visible,"Stories entry does not open official log");
            V096PlayModeChecks.CapturePolishState(owner,"stories");dialogue.Close();
            s.tutorialCompleted=false;s.ftue=new FtueState();
            check(!dialogue.CanOpenLog,"Stories bypass tutorial");s.tutorialCompleted=true;s.ftue=null;
        }
        finally { dialogue.Close();s.story=oldStory;s.worldIdentity=oldWorld;s.worldIdentityVersion=oldVersion;dialogue.enabled=wasEnabled;hud.CloseTransient(); }
        return count + V0961LayoutChecks.Validate(owner);
    }
}
