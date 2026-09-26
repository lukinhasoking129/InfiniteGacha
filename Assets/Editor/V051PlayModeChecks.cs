using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V051PlayModeChecks
{
    const string Active="V051.Play.Active";
    static bool started,finished;static int code;static double deadline;
    static V051PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Active,true);started=finished=false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){deadline=EditorApplication.timeSinceStartup+600;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(EditorApplication.timeSinceStartup>deadline){Finish(false,"timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        GachaUI ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(ui==null||ui.StartupUI==null||ui.NavigationUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(true)
        {
            bool more;object next=null;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception error){Debug.LogException(error);Finish(false,error.Message);yield break;}
            if(!more){Finish(true,"invocação/capturas concluídas");yield break;}yield return next;
        }
    }
    static void Assert(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    static IEnumerator Run(GachaUI ui)
    {
        Canvas canvas=ui.gemsText.GetComponentInParent<Canvas>();
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/0.51.0/Captures"));Directory.CreateDirectory(folder);
        string report=Path.Combine(folder,GameInput.TouchMode?"layout-TouchSim.csv":"layout-PC.csv");
        File.WriteAllText(report,"capture,texts_checked,truncated\n");
        GameSaveData save=GameSaveService.Current;save.tutorialCompleted=true;save.gems=2000;
        save.advancedPullsSinceLegendary=299;save.activeMission=null;save.missionInProgress=false;
        typeof(GachaSystem).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.gacha,null);
        ui.currency.RefreshFromSave();ui.StartupUI.DismissForAutomatedTest();ui.NavigationUI.Show(NexusPage.Altar);
        yield return null;yield return null;
        Canvas.ForceUpdateCanvases();
        Transform utilities=canvas.transform.Find("SummonUtilities"),selector=canvas.transform.Find("AltarModeSelector");
        Assert(utilities!=null&&selector!=null,"Altar utilities/selector missing");
        Assert((utilities as RectTransform).anchorMax.y<(selector as RectTransform).anchorMin.y,"Utilities cover altar mode selector");
        CaptureSet(canvas,folder,"Altar");
        ui.OnPullPremium();
        Assert(ui.Ceremony.Busy,"Paid summon did not open ceremony");
        Assert(save.gems==1000&&ui.gacha.AdvancedPullsSinceLastLegendary==0,"Premium payment/pity mismatch");
        HeroInstance actual=save.heroes[save.heroes.Count-1];Assert(actual.starGrade==5,"Guaranteed summon not ★5");
        int seed=save.randomState,total=save.totalPulls,history=save.summonHistory.Count;
        ui.Ceremony.SkipAll();yield return null;
        Assert(seed==save.randomState&&total==save.totalPulls&&history==save.summonHistory.Count,"Skip changed result/RNG");
        ui.Ceremony.Close();
        var samples=new List<HeroInstance>();
        for(int stars=1;stars<=7;stars++)
        {
            HeroInstance hero=ModularCharacterChecks.ReviewHero(stars%2==0);
            hero.starGrade=stars;hero.instanceId="p23-review-"+stars;hero.cardPortraitStar=0;
            samples.Add(hero);
            ui.Ceremony.Begin(new[]{hero});
            // Freeze the presentation clock, not the simulation; render known points of its actual timeline.
            ui.Ceremony.ManualClock=true;
            yield return null;ui.Ceremony.Evaluate(.30f);CaptureSet(canvas,folder,"Silhueta-"+stars);
            ui.Ceremony.Evaluate(.65f);yield return null;CaptureSet(canvas,folder,"Revelacao-"+stars);
            ui.Ceremony.Evaluate(1f);yield return null;CaptureSet(canvas,folder,"Carta-"+stars);
            SummonHeroCard card=UnityEngine.Object.FindObjectOfType<SummonHeroCard>();
            Assert(card!=null&&card.Hero==hero,"Revealed wrong card");
            var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left};
            ExecuteEvents.Execute(card.GetComponentInChildren<SummonCardPortraitClick>().gameObject,pointer,ExecuteEvents.pointerClickHandler);
            yield return null;Assert(card.ShowingModel,"Portrait click/touch did not create 3D back");
            Capture(canvas,Path.Combine(folder,"Verso-"+stars+(GameInput.TouchMode?"-TouchSim":"-PC")+".png"),1280,720);
            card.Flip();Assert(!card.ShowingModel,"Card front did not restore");
            ui.Ceremony.ManualClock=false;ui.Ceremony.Close();
        }
        while(samples.Count<10)samples.Add(samples[samples.Count%7]);
        samples[0].relationshipCircleId=samples[1].relationshipCircleId="p23-linked-fixture";
        ui.Ceremony.Begin(samples);ui.Ceremony.SkipAll();yield return null;
        Assert(UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().Length==10,"x10 row missing cards");
        CaptureSet(canvas,folder,"Fileira-x10");
        Button focusBest=Array.Find(UnityEngine.Object.FindObjectsOfType<Button>(),button=>button.name=="FocusBest");
        Assert(focusBest!=null,"Best-result access missing");focusBest.onClick.Invoke();
        ScrollRect resultScroll=UnityEngine.Object.FindObjectOfType<SummonHeroCard>().GetComponentInParent<ScrollRect>();
        Assert(resultScroll.horizontalNormalizedPosition>0,"Best-result button did not scroll to highest rarity");
        CaptureSet(canvas,folder,"MelhorResultado");ui.Ceremony.Close();
        save.accessibilityReduceMotion=true;ui.Ceremony.Begin(new[]{samples[0]});
        Assert(Mathf.Approximately(ui.Ceremony.Duration,1.3f),"Reduced-flash pacing not applied");
        ui.Ceremony.Evaluate(.65f);CaptureSet(canvas,folder,"FlashesReduzidos");ui.Ceremony.Close();save.accessibilityReduceMotion=false;
        Assert(seed==save.randomState&&total==save.totalPulls,"Presentation altered campaign RNG/pulls");
        SummonArchiveUI archive=UnityEngine.Object.FindObjectOfType<SummonArchiveUI>();
        archive.ShowRates();yield return null;CaptureSet(canvas,folder,"Probabilidades");archive.Close();
        archive.ShowHistory();yield return null;CaptureSet(canvas,folder,"Historico");archive.Close();
        archive.ShowAlbum();yield return null;CaptureSet(canvas,folder,"Album");archive.Close();
        ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        Assert(!ui.Ceremony.Busy,"Return to Nexus left ceremony active");
        Debug.Log("[V051 PlayMode] PASSOU: pagamento real, garantia, skip, 7 apresentações, verso 3D, x10, taxas/histórico/álbum e RNG invariável. "+(GameInput.TouchMode?"TouchSim":"PC"));
    }
    static void Finish(bool success,string message)
    {if(finished)return;finished=true;code=success?0:1;Debug.Log("[V051 PlayMode] "+message);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
}
