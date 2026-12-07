using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V1201DomainChecks
{
    static int checks,errors;static string folder;
    static void Check(bool value,string text){checks++;if(!value)throw new InvalidOperationException(text);}
    static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors++;}
    public static void RunBatch()
    {
        folder="Docs/0.120.1/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        string before=JsonUtility.ToJson(GameSaveService.Current);float time=Time.timeScale;Application.logMessageReceived+=Log;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated store required");
            int core=(int)typeof(GachaDomainChecks).GetMethod("RunAll",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            var old=typeof(V120DomainChecks);string previous=folder+"/Regression120";Directory.CreateDirectory(previous);
            old.GetField("folder",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,previous);old.GetField("checks",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,0);
            foreach(string method in new[]{"Health","Placement","Numbers","PreviousRegression"})old.GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            File.WriteAllText(previous+"/result.txt","PASS "+old.GetField("checks",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)+" existing v120 assertions, unchanged expectations; v119 subset saved below. No historical Docs restored.");
            // The core/regressions deliberately create and develop isolated campaigns.
            // Query purity is measured around this feature, not around those command tests.
            string queryBefore=JsonUtility.ToJson(GameSaveService.Current);int randomBefore=GameSaveService.Current.randomState;
            File.WriteAllText(folder+"/fixture-scope.txt","Core and prior regressions may mutate their isolated fixtures. Refinement query snapshot is taken AFTER those tests; outer fixture restored in finally. No personal store used.");
            Resources();HealthTiming();Placement();Numbers();
            int localization=V047LocalizationChecks.ValidateAll();
            Check(Time.timeScale==time&&queryBefore==JsonUtility.ToJson(GameSaveService.Current)&&randomBefore==GameSaveService.Current.randomState,"Queries changed campaign/time/RNG");Check(errors==0,"Runtime errors logged");
            File.WriteAllText(folder+"/result.txt","PASS "+checks+" refinement assertions; core="+core+"; localization="+localization+"; regressions recorded separately. Not historical whole-suite/build/device certification.");
            try{new EconomyRobustnessBuildGate().OnPreprocessBuild(null);File.WriteAllText(folder+"/build-readiness.txt","Gate unexpectedly ready; inspect before player build.");}
            catch(UnityEditor.Build.BuildFailedException e){File.WriteAllText(folder+"/build-readiness.txt","[pendente] "+e.Message+"\nHistorical dependencies remain missing; never restored: Docs/0.45.4/golden-baseline.json, Docs/0.71.0/economy-golden.txt, Docs/0.56.0/time-to-floor-golden.txt");}
            EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{Application.logMessageReceived-=Log;JsonUtility.FromJsonOverwrite(before,GameSaveService.Current);}
    }
    static void Resources()
    {
        var node=new GameObject("Resource geometry",typeof(RectTransform),typeof(Image));
        try
        {
            var image=node.GetComponent<Image>();image.rectTransform.anchorMin=new Vector2(.02f,.2f);image.rectTransform.anchorMax=new Vector2(.98f,.4f);var display=new CombatResourceReadout(image);
            foreach(float amount in new[]{0,25,50,100,-10,200}){display.Sample(amount,100);Check(Mathf.Abs(image.rectTransform.anchorMax.x-Mathf.Lerp(.02f,.98f,Mathf.Clamp01(amount/100)))<.00001f,"Resource ignores fraction without sprite");Check(image.type==Image.Type.Simple&&!image.raycastTarget,"Resource input/sprite dependency");}
            display.Sample(100,0);Check(image.fillAmount==0&&image.rectTransform.anchorMax.x==.02f,"Zero capacity looks full");
            Check(CombatResourceReadout.Ratio(float.NaN,10)==0&&CombatResourceReadout.Ratio(2,float.NaN)==0,"Invalid resource ratio");
        }
        finally{UnityEngine.Object.DestroyImmediate(node);}
    }
    static void HealthTiming()
    {
        var key=new object();float expected=.4f+.6f*Mathf.Exp(-9f*.38f);
        foreach(int rate in new[]{20,30,60,120})
        {
            var health=new CombatHealthLossState();health.Sample(key,100,100,false,0,true);health.Sample(key,40,100,false,.1f,true);
            for(int f=1;f<=rate*.6f;f++)health.Sample(key,40,100,false,.1f+f/(float)rate,true);
            Check(Mathf.Abs(health.Current-.4f)<.00001f&&Mathf.Abs(health.Trail-expected)<.00002f,"Health easing depends on frame rate "+rate);
            float edge=health.Trail;health.Sample(key,40,100,false,.7f,true);Check(Mathf.Abs(edge-health.Trail)<.00002f,"Pause advances band");
            health.Sample(key,60,100,false,.7f,true);Check(!health.Visible&&health.Current==.6f,"Heal retained false recovery");
        }
    }
    static void Placement()
    {
        var bounds=new Rect(-500,-300,1000,600);var occupied=new Rect[32];var excluded=new[]{new Rect(-500,210,1000,90)};
        foreach(float scale in new[]{.8f,1f,1.5f})
        {
            int n=0;for(int i=0;i<32;i++)if(CombatNumberReadability.TryLocal(Vector2.zero,new Vector2(64,40)*scale,bounds,occupied,n,excluded,1,out var offset))
            {var r=new Rect(offset-new Vector2(64,40)*scale*.5f,new Vector2(64,40)*scale);Check(offset.sqrMagnitude<=CombatNumberReadability.MaximumOffset*CombatNumberReadability.MaximumOffset,"Detached from victim");Check(CombatNumberReadability.Fits(r,bounds,occupied,n,excluded,1),"Collision with facts/HUD");occupied[n++]=r;}
            Check(n>0&&n<32,"Local limit ignored");
        }
        Check(CombatNumberReadability.Duration(CombatFxKind.Critical,.85f)>CombatNumberReadability.Duration(CombatFxKind.Normal,.85f),"No important-event rhythm");
        Check(CombatNumberReadability.Scale(CombatFxKind.Critical,0,true)==1,"Reduced motion still scales");
    }
    static void Numbers()
    {
        var node=new GameObject("Stable semantic numbers");var fx=node.AddComponent<CombatPresentationController>();var profile=UnityEngine.Resources.Load<CombatFxProfile>("CombatPresentation/Profile");var original=profile.numberFont.material;
        fx.Initialize(null,profile,false);fx.BeginValidationSampling();fx.BindForValidation(null,new MissionRun{phase=MissionPhase.Active},null);
        try
        {
            fx.NumberForValidation(Vector3.zero,8,CombatFxKind.Normal);var first=node.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[0];Vector2 initial=first.rectTransform.anchoredPosition;
            fx.NumberForValidation(Vector3.zero,20,CombatFxKind.Critical);
            Check(!first.gameObject.activeInHierarchy||(first.rectTransform.anchoredPosition-initial).sqrMagnitude<.0001f,"Existing number jumps to another lane");
            Check(profile.numberFont.material==original,"Mutated shared font asset");
            bool semantic=false;foreach(var text in node.GetComponentsInChildren<TMPro.TextMeshProUGUI>())if(text.name=="Meaning"&&text.text==GameText.Get("combat1201.number.critical"))semantic=true;
            Check(semantic,"Missing localized meaning");fx.ResetPresentation();Check(fx.ActiveNumbers==0,"Pool reset leak");
        }
        finally{UnityEngine.Object.DestroyImmediate(node);}
    }
}
