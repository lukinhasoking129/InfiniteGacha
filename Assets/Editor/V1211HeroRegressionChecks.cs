using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// Existing expectations, only output destinations redirected to the current release.
public static class V1211HeroRegressionChecks
{
    static int errors;static string first;
    static void Observe(string text,string trace,LogType type)
    {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){errors++;if(first==null)first=text;}}
    public static void RunBatch()
    {
        string folder="Docs/0.121.1/Regression/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        errors=0;first=null;Application.logMessageReceived+=Observe;
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                int count120=Run(typeof(V120DomainChecks),folder+"/V120",new[]{"Health","Placement","Numbers","PreviousRegression"});
                int count1201=Run(typeof(V1201DomainChecks),folder+"/V1201",new[]{"Resources","HealthTiming","Placement","Numbers"});
                int localization=V047LocalizationChecks.ValidateAll();
                if(errors!=0)throw new InvalidOperationException("Logged errors: "+errors+" "+first);
                File.WriteAllText(folder+"/result.txt","PASS existing v120="+count120+"; v1201="+count1201+"; localization="+localization+
                    ". V119 audio/presentation/replay ON-OFF floors1/2/5/20, batching1/2/3 recorded in V120/Regression119. Existing expectations unchanged, current output only. See its save.txt for absent previous release fixture. Not full historical suite or build.");
            }
            EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{Application.logMessageReceived-=Observe;}
    }
    static int Run(Type type,string folder,string[] methods)
    {
        Directory.CreateDirectory(folder);
        const BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
        type.GetField("folder",flags).SetValue(null,folder);type.GetField("checks",flags).SetValue(null,0);
        foreach(string method in methods)type.GetMethod(method,flags).Invoke(null,null);
        int count=(int)type.GetField("checks",flags).GetValue(null);
        File.WriteAllText(folder+"/result.txt","PASS "+count+" existing assertions, no altered expectations.");return count;
    }
}
