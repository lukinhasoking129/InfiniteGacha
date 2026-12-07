using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Reuses the same actual v120 arena, facts, camera and untouched assertions.
/// Only the evidence destination and additive refinement tests differ.
public static class V1201PlayModeChecks
{
    static int checks;
    static int frameChecks;
    static StringBuilder numberTrace;
    static readonly Dictionary<int,Vector2> stableOffsets=new Dictionary<int,Vector2>();
    public static void RunBatch()=>Begin(false);
    public static void RunTouchBatch()=>Begin(true);
    static void Begin(bool touch)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        string path="Docs/0.120.1/Comparison/"+(touch?"Touch":"Candidate")+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(path);
        SessionState.SetBool("V120.Active",true);SessionState.SetBool("V120.Active.Candidate",true);SessionState.SetBool("V120.Active.Touch",touch);SessionState.SetString("V120.Active.Output",path);
        typeof(V120PlayModeChecks).GetMethod("Subscribe",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Check(bool value,string text){checks++;if(!value)throw new InvalidOperationException(text);}
    public static void RecordFrame(CombatPresentationController fx,int frame)
    {
        if(frame==0){frameChecks=0;stableOffsets.Clear();numberTrace=new StringBuilder("frame,visible,cumulativeCulled,maxLocalOffset\n");}
        float maximum=0;var boxes=fx.NumberRectsForValidation();
        for(int i=0;i<boxes.Length;i++)for(int j=0;j<i;j++)
        {frameChecks++;if(boxes[i].Overlaps(boxes[j]))throw new InvalidOperationException("Visible numbers overlap at frame "+frame);}
        var slots=(Array)typeof(CombatPresentationController).GetField("numbers",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(fx);
        foreach(var slot in slots)
        {
            var type=slot.GetType();if((float)type.GetField("life").GetValue(slot)<=0||!(bool)type.GetField("placed").GetValue(slot)||(bool)type.GetField("suppressed").GetValue(slot))continue;
            var offset=(Vector2)type.GetField("offset").GetValue(slot);int serial=(int)type.GetField("lane").GetValue(slot);maximum=Mathf.Max(maximum,offset.magnitude);
            frameChecks++;if(offset.magnitude>CombatNumberReadability.MaximumOffset+.01f)throw new InvalidOperationException("Number beyond recipient neighbourhood");
            if(stableOffsets.TryGetValue(serial,out var original)){frameChecks++;if((offset-original).sqrMagnitude>.001f)throw new InvalidOperationException("Number changes lane while visible");}
            else stableOffsets.Add(serial,offset);
        }
        numberTrace.AppendLine(frame+","+boxes.Length+","+fx.LayoutCulledNumbers+","+maximum.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
        if(frame==159)File.WriteAllText(SessionState.GetString("V120.Active.Output","")+"/number-layout.csv",numberTrace.ToString());
    }
    public static IEnumerator Validate(GameObject node,ExpeditionController controller,ExpeditionArenaView arena,CombatPresentationController fx,MissionRun run,Camera camera,Canvas canvas,Canvas overlay)
    {
        checks=0;string folder=SessionState.GetString("V120.Active.Output","");
        arena.Open(run);fx.BindForValidation(arena,run,arena.AudioCamera);yield return null;
        var hero=run.heroes[1];hero.dead=hero.nearDeath=false;hero.hp=50;hero.maxHp=100;hero.mana=0;hero.maxMana=80;hero.energy=0;hero.maxEnergy=100;
        arena.RenderState(run,false);Canvas.ForceUpdateCanvases();
        var raw=(RawImage)typeof(ExpeditionArenaView).GetField("image",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(arena);
        var vitals=raw.transform.Find("Vitals_"+hero.id);var mana=vitals.Find("Mana").GetComponent<Image>();var energy=vitals.Find("Energy").GetComponent<Image>();
        Check(mana.fillAmount==0&&Mathf.Approximately(mana.rectTransform.anchorMax.x,.02f),"Zero MP drawn full");
        Check(energy.fillAmount==0&&Mathf.Approximately(energy.rectTransform.anchorMax.x,.02f),"Zero energy drawn full");
        hero.mana=40;hero.energy=25;arena.RenderState(run,false);
        Check(Mathf.Abs(mana.rectTransform.anchorMax.x-.5f)<.00001f&&Mathf.Abs(energy.rectTransform.anchorMax.x-.26f)<.00001f,"Partial resources geometry wrong");
        string logical=JsonUtility.ToJson(GameSaveService.Current);
        var root=node.transform.Find("ExpeditionScreen/CombatHud102");var target=root.Find("Target/TargetHP/Fill").GetComponent<Image>();var selected=run.enemies.Find(x=>x.id==run.selectedEnemyId);
        Check(selected!=null&&Mathf.Abs(target.fillAmount-CombatResourceReadout.Ratio(selected.hp,selected.maxHp))<.00001f,"Target bar stale/false");
        hero.hp=0;hero.nearDeath=true;arena.RenderState(run,true);Canvas.ForceUpdateCanvases();
        var glyph=root.Find("Participants/Content/Participant"+hero.id+"/StateGlyph").GetComponent<Text>();Check(glyph.text=="!","Incapacitation glyph absent");
        Check(!mana.gameObject.activeSelf&&!energy.gameObject.activeSelf,"Secondary resources still suggest life in down state");
        Capture(folder,"NearDeath",camera);
        hero.nearDeath=false;hero.dead=true;arena.RenderState(run,true);Canvas.ForceUpdateCanvases();Check(glyph.text=="×"&&!vitals.gameObject.activeSelf,"Death indistinct from alive");Capture(folder,"Dead",camera);
        hero.dead=false;hero.hp=50;arena.RenderState(run,false);
        var hud=arena.CombatHud;hud.SendOrder(SquadOrder.Advance);
        Check(root.GetComponentInChildren<CombatCommandCue>(true)!=null,"No local command cue");
        bool accepted=false;foreach(var cue in root.GetComponentsInChildren<CombatCommandCue>(true))accepted|=cue.enabled&&cue.Accepted;Check(accepted,"Accepted command lacks local response");Canvas.ForceUpdateCanvases();Capture(folder,"Accepted",camera);
        hud.SendOrder(SquadOrder.Retreat);bool refused=false;foreach(var cue in root.GetComponentsInChildren<CombatCommandCue>(true))refused|=cue.enabled&&!cue.Accepted;Check(refused,"Refusal uses accepted cue/none");Canvas.ForceUpdateCanvases();Capture(folder,"Refused",camera);
        hud.ReleaseMission();yield return null;foreach(var cue in root.GetComponentsInChildren<CombatCommandCue>(true))Check(!cue.enabled,"Cue leaked across mission release");
        arena.Close();fx.ResetPresentation();
        File.WriteAllText(folder+"/refinement-result.txt","PASS "+checks+" additive checks: actual resource geometry, target, states, accepted/refused cue and release; frame layout assertions="+frameChecks+" (0 when touch capture has no video frames). Not device certification.");
    }
    static void Capture(string folder,string label,Camera camera)
    {
        var target=camera.targetTexture;if(target==null)return;var pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
        try{camera.Render();WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(folder+"/Refinement-"+label+".jpg",pixels.EncodeToJPG(90));}
        finally{UnityEngine.Object.DestroyImmediate(pixels);}
    }
}
