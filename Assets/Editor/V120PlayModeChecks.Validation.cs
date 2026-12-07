using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static partial class V120PlayModeChecks
{
    static IEnumerator ValidateCandidate(GameObject host,GameObject node,ExpeditionController controller,ExpeditionArenaView arena,CombatPresentationController fx,MissionRun run,Camera camera,Canvas canvas,Canvas overlay)
    {
        var hud=arena.CombatHud;var root=node.transform.Find("ExpeditionScreen/CombatHud102");var hero=run.heroes[1];
        var row=root.Find("Participants/Content/Participant"+hero.id);var fill=row.Find("HP/Fill").GetComponent<Image>();
        var numberRoot=fx.transform.Find("CombatFxOverlay/Numbers");
        typeof(CombatHudView).GetField("nextVitals",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(hud,Time.unscaledTime+1000);
        hero.hp=55;string logical=JsonUtility.ToJson(run);int rng=GameSaveService.Current.randomState;hud.Refresh(run,false,hero.id);
        Check(Mathf.Abs(fill.rectTransform.anchorMax.x-.55f)<.00001f,"HP waited for .1s text throttle");
        Check(row.Find("Vitals").GetComponent<Text>().text.Contains("55/100"),"HP text delayed");
        hero.hp=12;hud.Refresh(run,false,hero.id);var band=row.Find("HP/RecentLifeLost").GetComponent<CombatHealthLossGraphic>();
        Check(band.enabled&&band.GetComponent<CanvasRenderer>()!=null&&band.maskable&&!band.raycastTarget,"Band missing/clipping/input contract");
        Check(Mathf.Approximately(fill.fillAmount,.12f),"Critical HP hidden by delayed bar");
        float edge=band.rectTransform.anchorMax.x;fx.TickForValidation(.2f,true);hud.Refresh(run,true,hero.id);
        Check(edge==band.rectTransform.anchorMax.x,"Paused loss moves");hero.hp=24;hud.Refresh(run,true,hero.id);Check(Mathf.Approximately(fill.fillAmount,.24f)&&!band.enabled,"Healing delayed/retains old lost HP");
        hero.hp=5;hero.maxHp=200;hud.Refresh(run,true,hero.id);Check(!band.enabled&&Mathf.Abs(fill.fillAmount-.025f)<.00001f,"Capacity change invented loss");
        hero.hp=0;hero.nearDeath=true;hud.Refresh(run,true,hero.id);Check(!band.enabled&&fill.fillAmount==0&&row.Find("Vitals").GetComponent<Text>().text.Contains("0/200"),"Down state hidden");
        Check(rng==GameSaveService.Current.randomState,"Band consumed campaign RNG");
        var target=root.Find("Target/TargetHealth").GetComponent<Text>();run.selectedEnemyId=run.enemies[4].id;hud.Refresh(run,true,hero.id);
        Check(target.text.Contains(run.enemies[4].hp.ToString()),"Target header shows prior target HP");
        string before=JsonUtility.ToJson(GameSaveService.Current);hud.Refresh(run,true,hero.id);Check(before==JsonUtility.ToJson(GameSaveService.Current),"HUD health query mutates campaign");
        int n=fx.ProducedNumbers;hero.maxHp=300;hero.hp=100;fx.TickForValidation(.05f);Check(fx.ProducedNumbers==n,"Max HP generated false healing number");
        fx.ResetPresentation();var point=arena.PresentationPosition(run.heroes[2])+Vector3.up*2.25f;
        fx.NumberForValidation(point,10,CombatFxKind.Normal);
        var p=arena.AudioCamera.WorldToViewportPoint(point);var screen=arena.PresentationViewportToScreen(p);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(numberRoot as RectTransform,screen,overlay.worldCamera,out Vector2 expected);
        var placements=fx.NumberRectsForValidation();Check(placements.Length==1&&Vector2.Distance(placements[0].center,expected)<200,"Number detached from fitted arena target");
        var eventNode=new GameObject("V120 test EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));var events=eventNode.GetComponent<EventSystem>();
        try
        {
            var button=row.GetComponent<Button>();events.SetSelectedGameObject(button.gameObject);
            ExecuteEvents.Execute(button.gameObject,new BaseEventData(events),ExecuteEvents.submitHandler);
            Check(root.Find("QuickParticipant").gameObject.activeSelf,"Keyboard consultation missing");hud.CloseQuickPanels();
            ExecuteEvents.Execute(button.gameObject,new PointerEventData(events){pointerId=14,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
            Check(root.Find("QuickParticipant").gameObject.activeSelf,"Touch-like pointer consultation missing");hud.CloseQuickPanels();
            // Real Save.Upgrade requires the explicit mission-presence flag. Keep the controlled
            // capture tape unchanged; command tests now use a valid live isolated campaign.
            GameSaveService.Current.missionInProgress=true;
            int dispatched=hud.CommandsDispatched;var feedback=root.Find("Commands/Feedback").GetComponent<Text>();hud.SendOrder(SquadOrder.Advance);
            Check(hud.CommandsDispatched==dispatched+1&&feedback.text.StartsWith("✓"),"Accepted command not acknowledged");
            Check(ReferenceEquals(controller.Run,run)&&GameSaveService.Current.missionInProgress,"Official save discarded invalid command fixture");
            hud.SendOrder(SquadOrder.Retreat);Check(hud.CommandsDispatched==dispatched+1&&feedback.text.StartsWith("×"),"Rejected order shows success");
            hud.SendFormation(SquadFormation.Wedge);Check(run.formation==SquadFormation.Wedge&&feedback.text.StartsWith("✓"),"Accepted formation not acknowledged");
            before=JsonUtility.ToJson(GameSaveService.Current);hud.SendFormation((SquadFormation)999);Check(before==JsonUtility.ToJson(GameSaveService.Current)&&feedback.text.StartsWith("×"),"Invalid formation accepted/shows success");
            var orderButton=root.Find(TouchReview?"Commands/Quick0":"Commands/Order1").GetComponent<Button>();int gestures=hud.CommandsDispatched;
            ExecuteEvents.Execute(orderButton.gameObject,new PointerEventData(events){pointerId=15,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
            Check(hud.CommandsDispatched==gestures+1,"One pointer gesture duplicated/failed command");
            var playback=typeof(ExpeditionController).GetField("playbackRun",BindingFlags.Instance|BindingFlags.NonPublic);playback.SetValue(controller,run);
            try{before=JsonUtility.ToJson(GameSaveService.Current);hud.SendOrder(SquadOrder.Advance);hud.SendFormation(SquadFormation.Line);Check(before==JsonUtility.ToJson(GameSaveService.Current)&&feedback.text.StartsWith("×"),"Replay accepts command/shows success");}
            finally{playback.SetValue(controller,null);}
            foreach(int batch in new[]{1,2,3})for(int i=0;i<8;i++)
            {
                for(int sub=0;sub<batch;sub++)hero.hp=100-(i*batch+sub)*3;
                fx.TickForValidation(.05f);hud.Refresh(run,false,hero.id);
                Check(Mathf.Abs(fill.fillAmount-(100-(i*batch+batch-1)*3)/300f)<.00001f,"Batched replay-like HP mismatch "+batch);
            }
            Check(hero.hp==31,"Readout changed official HP");
            var save=GameSaveService.Current;bool motion=save.accessibilityReduceMotion;save.accessibilityReduceMotion=true;
            hero.hp=28;hud.Refresh(run,false,hero.id);Check(!band.enabled&&Mathf.Approximately(fill.fillAmount,28f/300),"Reduced motion hides HP/keeps loss animation");save.accessibilityReduceMotion=motion;
            var prefs=save.combatPresentation??(save.combatPresentation=new CombatPresentationPreferences());bool enabled=prefs.enabled;prefs.enabled=false;
            hero.hp=25;hud.Refresh(run,false,hero.id);Check(!band.enabled&&Mathf.Approximately(fill.fillAmount,25f/300),"Effects off hides official HP/keeps animated band");prefs.enabled=enabled;
            hero.nearDeath=false;hero.bleedOutTime=0;
            yield return CaptureMatrix(node,arena,fx,run,camera,canvas,overlay);
            int transforms=root.GetComponentsInChildren<Transform>(true).Length;
            for(int cycle=0;cycle<4;cycle++)
            {
                hud.ReleaseMission();yield return Frame();hud.Refresh(run,false,hero.id);yield return Frame();
                Check(root.GetComponentsInChildren<Transform>(true).Length==transforms,"HUD repeated reuse grows objects/listeners");
                var fresh=root.Find("Participants/Content/Participant"+hero.id+"/HP/RecentLifeLost").GetComponent<CombatHealthLossGraphic>();Check(!fresh.enabled,"Reused row retains previous damage");
            }
            int cameras=UnityEngine.Object.FindObjectsOfType<Camera>(true).Length,renderTextures=Resources.FindObjectsOfTypeAll<RenderTexture>().Length;
            var timer=System.Diagnostics.Stopwatch.StartNew();long allocated=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<200;i++)hud.Refresh(run,true,hero.id);
            long bytes=GC.GetAllocatedBytesForCurrentThread()-allocated;timer.Stop();
            File.WriteAllText(Folder+"/metrics.txt","200 unchanged paused HUD refresh calls: "+timer.Elapsed.TotalMilliseconds+" ms, thread allocations="+bytes+" bytes; NOT render/frame/FPS timing. HUD transforms="+transforms+"; observed all-scene cameras="+cameras+"; loaded RenderTextures="+renderTextures+"; visible numbers="+fx.VisibleNumbers+"; emitted="+fx.ProducedNumbers+"; dropped="+fx.DroppedNumbers+"; layoutCulled="+fx.LayoutCulledNumbers+"; evicted="+fx.EvictedRoutineNumbers+". No shipping-device certification.");
            arena.Close();fx.ResetPresentation();yield return Frame();Check(!arena.Visible&&fx.ActiveNumbers==0,"Exit leaves numbers/arena active");
        }
        finally{UnityEngine.Object.DestroyImmediate(eventNode);GameInput.ForceTouchForTests=false;}
    }
    static IEnumerator CaptureMatrix(GameObject node,ExpeditionArenaView arena,CombatPresentationController fx,MissionRun run,Camera camera,Canvas canvas,Canvas overlay)
    {
        string locale=GameText.Locale;int font=GameSaveService.Current.accessibilityFontPercent;var old=camera.targetTexture;
        Directory.CreateDirectory(Folder+"/Layouts");
        try
        {
            foreach(var size in TouchReview?new[]{new Vector2Int(1600,900),new Vector2Int(2360,1640)}:new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(1600,900),new Vector2Int(2360,1640)})
            {
                CaptureLayout(arena,fx,run,camera,canvas,overlay,size.x,size.y,"pt-BR-100");yield return Frame();
            }
            foreach(string language in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(language,false);GameSaveService.Current.accessibilityFontPercent=150;
                CaptureLayout(arena,fx,run,camera,canvas,overlay,1366,768,language+"-150");yield return Frame();
            }
            GameText.SetLocale("pt-BR",false);GameSaveService.Current.accessibilityFontPercent=80;
            CaptureLayout(arena,fx,run,camera,canvas,overlay,1366,768,"pt-BR-80");yield return Frame();
        }
        finally{camera.targetTexture=old;GameSaveService.Current.accessibilityFontPercent=font;GameText.SetLocale(locale,false);}
    }
    static void CaptureLayout(ExpeditionArenaView arena,CombatPresentationController fx,MissionRun run,Camera camera,Canvas canvas,Canvas overlay,int w,int h,string label)
    {
        var prior=camera.targetTexture;var rt=WorldRenderTarget.Create(w,h,"V120 layout only");var image=new Texture2D(w,h,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=rt;canvas.scaleFactor=overlay.scaleFactor=Mathf.Sqrt(w/1920f*h/1080f);Canvas.ForceUpdateCanvases();arena.CombatHud.Layout();arena.RenderState(run,true);fx.TickForValidation(.01f,true);Canvas.ForceUpdateCanvases();
            if(Folder.StartsWith("Docs/0.120.1/",StringComparison.Ordinal))fx.CompleteWeaponMotionForValidation();
            camera.Render();WorldTextureReadback.Into(rt,image);
            File.WriteAllBytes(Folder+"/Layouts/"+label+"-"+w+"x"+h+".jpg",image.EncodeToJPG(88));
            var textAudit=new System.Text.StringBuilder();
            foreach(var text in canvas.GetComponentsInChildren<Text>())if(text.preferredHeight>text.rectTransform.rect.height+1)
                textAudit.AppendLine(text.transform.parent.name+"/"+text.name+": preferred="+text.preferredHeight+" available="+text.rectTransform.rect.height+" text="+text.text.Replace('\n',' '));
            File.WriteAllText(Folder+"/Layouts/"+label+"-"+w+"x"+h+"-text-audit.txt",textAudit.ToString());
            foreach(var graphic in arena.CombatHud.GetComponentsInChildren<CombatHealthLossGraphic>(true))Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer");
            var boxes=fx.NumberRectsForValidation();for(int i=0;i<boxes.Length;i++)for(int j=0;j<i;j++)Check(!boxes[i].Overlaps(boxes[j]),"Numbers overlap at "+w);
        }
        finally{camera.targetTexture=prior;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }
}
