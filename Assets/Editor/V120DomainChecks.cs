using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V120DomainChecks
{
    static int checks,errors;static string folder,firstError;
    static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;if(firstError==null)firstError=text;}}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        folder="Docs/0.120.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        string before=JsonUtility.ToJson(GameSaveService.Current);float scale=Time.timeScale;Application.logMessageReceived+=Log;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");
            int core=(int)typeof(GachaDomainChecks).GetMethod("RunAll",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            File.WriteAllText(folder+"/core.txt","PASS "+core+" existing pure checks. No historical outputs regenerated.");
            Health();Placement();Numbers();PreviousRegression();
            int localization=V047LocalizationChecks.ValidateAll();
            File.WriteAllText(folder+"/localization.txt","PASS "+localization+" existing localization checks; no historical Docs output. EN additions require human review.");
            var missing=new StringBuilder();foreach(string path in new[]{"Docs/0.45.4/golden-baseline.json","Docs/0.71.0/economy-golden.txt","Docs/0.56.0/time-to-floor-golden.txt"})if(!File.Exists(path))missing.AppendLine(path);
            bool rejected=false;try{new EconomyRobustnessBuildGate().OnPreprocessBuild(null);}catch(UnityEditor.Build.BuildFailedException e){rejected=true;File.WriteAllText(folder+"/build-readiness.txt","[pendente] Real existing build gate rejects current source: "+e.Message+"\nHistorical dependencies absent (never restored):\n"+missing);}
            Check(rejected,"Unexpected build readiness; inspect before attempting a player build");
            Check(Time.timeScale==scale,"Changed global time scale");Check(errors==0,"Logged errors: "+errors+" "+firstError);
            File.WriteAllText(folder+"/result.txt","PASS "+checks+" checks plus "+core+" existing core checks; previous targeted regression recorded separately. Not entire historical suite/build/device certification.");
            Debug.Log("V120_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{Application.logMessageReceived-=Log;JsonUtility.FromJsonOverwrite(before,GameSaveService.Current);}
    }
    static void Health()
    {
        var s=new CombatHealthLossState();var id=new object();s.Sample(id,100,100,false,0,true);
        Check(s.Current==1&&!s.Visible,"Initial/reused full health trails");s.Sample(id,70,100,false,.1f,true);
        Check(s.Current==.7f&&s.Trail==1&&s.Visible,"Official HP delayed by band");
        float trail=s.Trail;for(int i=0;i<20;i++)s.Sample(id,70,100,false,.1f,true);
        Check(s.Trail==trail,"Paused display advances loss");s.Sample(id,50,100,false,.2f,true);Check(s.Current==.5f&&s.Trail==1,"Consecutive damage forgotten");
        s.Sample(id,65,100,false,.25f,true);Check(s.Current==.65f&&!s.Visible,"Heal retains false recoverable life");
        s.Sample(id,30,100,false,.3f,true);s.Sample(id,30,150,false,.35f,true);Check(s.Current==.2f&&!s.Visible,"Max HP change creates false loss");
        s.Sample(id,1,150,false,.4f,true);Check(s.Current==1f/150&&s.Visible,"Critical HP hidden");
        s.Sample(id,0,150,false,.45f,true);Check(s.Current==0&&!s.Visible,"Down state still looks alive");
        s.Sample(id,50,100,false,.5f,true);s.Sample(new object(),90,100,false,.55f,true);Check(s.Current==.9f&&!s.Visible,"Target/reuse leaked old band");
        s.Sample(id,100,100,false,1,true);
        bool converged=false;
        for(int i=1;i<=24;i++){s.Sample(id,100-i*3,100,false,1+i*.05f,true);Check(Mathf.Abs(s.Current-(100-i*3)/100f)<.000001f&&s.Trail>=s.Current&&s.Trail<=1,"Repeated HP not factual/bounded: "+i+" "+s.Current+" "+s.Trail);converged|=!s.Visible;}
        Check(converged,"Consecutive hits renewed hold without bound");
        s.Sample(id,20,100,false,3,true);s.Sample(id,10,100,false,3.1f,false);Check(!s.Visible&&s.Current==.1f,"Effects disabled retained animated band");
        s.Sample(id,5,100,true,3.2f,true);Check(!s.Visible,"Dead band remains");s.Clear();Check(s.Current==0&&s.Trail==0,"Clear leaks state");
        string save=JsonUtility.ToJson(GameSaveService.Current);
        for(int rate=1;rate<=3;rate++)for(int j=0;j<1000;j++)
        {int hp=100-j%100;s.Sample(id,hp,100,false,j*.01f*rate,true);Check(Mathf.Abs(s.Current-hp/100f)<.000001f,"Accelerated replay/sample changes HP");}
        Check(save==JsonUtility.ToJson(GameSaveService.Current),"Readout mutates save/RNG");
    }
    static void Placement()
    {
        var occupied=new Rect[32];var excluded=new[]{new Rect(-500,-300,170,600),new Rect(-500,210,1000,90)};
        foreach(float font in new[]{.8f,1f,1.5f})
        {
            int count=0;var bounds=new Rect(-500,-300,1000,600);
            for(int i=0;i<32;i++)if(CombatNumberPlacement.TryPlace(new Vector2(0,-160),new Vector2(82,36)*font,bounds,occupied,count,excluded,excluded.Length,out Rect r))
            {
                Check(bounds.Contains(r.min)&&bounds.Contains(r.max),"Outside safe bounds");for(int j=0;j<count;j++)Check(!r.Overlaps(occupied[j]),"Overlapping numbers");foreach(var e in excluded)Check(!r.Overlaps(e),"Numbers cover essential HUD");occupied[count++]=r;
            }
            Check(count>=4,"Placement hides every simultaneous fact");
        }
        Check(!CombatNumberPlacement.TryPlace(Vector2.zero,new Vector2(1001,50),new Rect(0,0,1000,600),occupied,0,excluded,0,out _),"Oversized text clips silently");
    }
    static void Numbers()
    {
        var node=new GameObject("V120 fixed number pool");var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);fx.BeginValidationSampling();
        var run=new MissionRun{phase=MissionPhase.Active};run.heroes.Add(new CombatUnit{id="a",hp=100,maxHp=100});run.enemies.Add(new CombatUnit{id="b",hp=100,maxHp=100,enemy=true});fx.BindForValidation(null,run,null);
        try
        {
            fx.TickForValidation(.01f);int produced=fx.ProducedNumbers;
            GameEventBus.Publish(new HeroHit(1,"a","b",10));GameEventBus.Publish(new CriticalHit(1,"a","b",10));run.enemies[0].hp=90;fx.TickForValidation(.01f);
            Check(fx.ProducedNumbers==produced+1&&fx.ProcessedHits==1,"Hit+critical duplicated number");
            foreach(var t in node.GetComponentsInChildren<TMPro.TextMeshProUGUI>())if(t.name.StartsWith("Damage"))Check(t.text=="! -10","Critical prefix lost");
            for(int i=0;i<100;i++)fx.NumberForValidation(Vector3.zero,i,CombatFxKind.Normal);
            int active=fx.ActiveNumbers;Check(active<=fx.Profile.pcNumbers-3&&fx.DroppedNumbers>0,"Routine saturation consumed reserve");
            produced=fx.ProducedNumbers;fx.NumberForValidation(Vector3.zero,16,CombatFxKind.Critical);fx.NumberForValidation(Vector3.zero,8,CombatFxKind.Heal);fx.NumberForValidation(Vector3.zero,0,CombatFxKind.NoDamage);
            Check(fx.ProducedNumbers>=produced+2,"Important facts dropped behind routine saturation");
            var rects=fx.NumberRectsForValidation();for(int i=0;i<rects.Length;i++)for(int j=0;j<i;j++)Check(!rects[i].Overlaps(rects[j]),"Native number layout overlap");
            // Exercise eviction without UpdateNumbers recounting the slots: diagnostics must
            // remain exact even inside one event drain, not just on the following frame.
            var number=typeof(CombatPresentationController).GetMethod("Number",BindingFlags.NonPublic|BindingFlags.Instance);
            for(int i=0;i<8;i++)number.Invoke(fx,new object[]{Vector3.zero,8,CombatFxKind.Heal,0});
            for(int i=0;i<8;i++)number.Invoke(fx,new object[]{Vector3.zero,18,CombatFxKind.Critical,0});
            Check(fx.EvictedRoutineNumbers>0&&fx.ActiveNumbers==fx.Profile.pcNumbers,"Eviction double-counted a pool slot before update");
            float clock=fx.TimeSource.Clock;fx.TickForValidation(.2f,true);Check(fx.TimeSource.Clock==clock,"Pause advanced numbers");
            fx.ResetPresentation();Check(fx.ActiveNumbers==0&&fx.VisibleNumbers==0,"Exit/pool reuse retained numbers");
        }
        finally{typeof(CombatPresentationController).GetMethod("Unsubscribe",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(fx,null);UnityEngine.Object.DestroyImmediate(node);}
    }
    static void PreviousRegression()
    {
        // Existing checks, unchanged expectations. Redirect their output, not their baselines.
        var type=typeof(V119DomainChecks);string dest=folder+"/Regression119";Directory.CreateDirectory(dest);
        type.GetField("folder",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,dest);type.GetField("checks",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,0);
        foreach(string name in new[]{"Catalog","Routing","Pool","Refinement","Determinism","PreviousSave"})
        {var method=type.GetMethod(name,BindingFlags.NonPublic|BindingFlags.Static);Check(method!=null,"Existing check missing "+name);method.Invoke(null,null);}
        File.WriteAllText(dest+"/result.txt","PASS "+type.GetField("checks",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)+" existing v119 assertions, unchanged expectations, current output only.");
    }
}
