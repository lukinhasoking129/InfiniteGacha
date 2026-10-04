using System;
using System.IO;
using System.Reflection;
using System.Collections;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEditor;

/// Read-only v073 binary vs v074 on the SAME personal replay records.
public static class V074LegacyReplayChecks
{
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            string path=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low/DefaultCompany/InfiniteGacha/infinite_gacha_save.json";
            string bytes=File.ReadAllText(path);var personal=JsonUtility.FromJson<GameSaveData>(bytes);
            var old=Assembly.LoadFile(File.ReadAllText("Docs/0.74.0/legacy-comparison-assembly-path.txt").Trim());
            var runtime=typeof(GameSaveData).Assembly;
            old.GetType("LegacyJsonBridge").GetField("Decode").SetValue(null,new Func<Type,string,object>((target,json)=>Copy(JsonUtility.FromJson(json,runtime.GetType(target.FullName)),target)));
            old.GetType("LegacyJsonBridge").GetField("Encode").SetValue(null,new Func<object,bool,string>((value,pretty)=>MissionSimulation.LegacyCompositionJson(JsonUtility.ToJson(Copy(value,runtime.GetType(value.GetType().FullName)),pretty))));
            Type saveType=old.GetType("GameSaveData"),rules=old.GetType("MissionReplayRules"),recordType=old.GetType("MissionReplayRecord");
            old.GetType("GameSaveService").GetField("current",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Copy(personal,saveType));
            MethodInfo create=rules.GetMethod("CreatePlayback"),step=rules.GetMethod("StepPlayback"),hash=rules.GetMethod("Checksum");int checks=0,preexisting=0;
            using(var csv=new SimulationCsv("Docs/0.74.0/replay-before-after.csv","id","expected","before_hash","after_hash","before_finished","after_finished","unchanged","recorded_match"))
            foreach(var record in personal.missionReplays)
            {
                object[] args={Copy(record,recordType),null,null};object prior=create.Invoke(null,args);object oldCursor=args[1];
                var current=MissionReplayRules.CreatePlayback(record,out var cursor,out _);if(prior==null||current==null)throw new InvalidOperationException("Replay cannot be decoded "+record.replayId);
                int ticks=0;while((bool)step.Invoke(null,new[]{prior,oldCursor})&&ticks++<100000){}
                ticks=0;while(MissionReplayRules.StepPlayback(current,cursor)&&ticks++<100000){}
                int before=(int)hash.Invoke(null,new[]{prior}),after=MissionReplayRules.Checksum(current);
                bool finished=(bool)oldCursor.GetType().GetField("finished").GetValue(oldCursor);bool unchanged=before==after&&finished==cursor.finished;
                csv.Row(record.replayId,record.finalChecksum,before,after,finished,cursor.finished,unchanged,cursor.checksumMatches);
                if(!unchanged)throw new InvalidOperationException("Historical replay regression "+record.replayId);
                checks++;if(!cursor.checksumMatches)preexisting++;
            }
            if(File.ReadAllText(path)!=bytes)throw new InvalidOperationException("Personal file changed");
            File.WriteAllText("Docs/0.74.0/replay-comparison-result.txt","PASS "+checks+" unchanged replays; "+preexisting+" recorded-checksum mismatches already present in checkpoint v073. Read-only.\n");
            Debug.Log("V074_LEGACY_REPLAY_PASS "+checks+"; preexisting="+preexisting);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static object Copy(object source,Type target)
    {
        if(source==null)return null;
        if(target.IsEnum)return Enum.ToObject(target,Convert.ToInt32(source));
        if(target==source.GetType())return source;
        if(target.IsArray)
        {
            var input=(Array)source;var output=Array.CreateInstance(target.GetElementType(),input.Length);
            for(int i=0;i<input.Length;i++)output.SetValue(Copy(input.GetValue(i),target.GetElementType()),i);return output;
        }
        if(typeof(IList).IsAssignableFrom(target))
        {
            var output=(IList)Activator.CreateInstance(target);Type element=target.GetGenericArguments()[0];
            foreach(object item in (IList)source)output.Add(Copy(item,element));return output;
        }
        object result=FormatterServices.GetUninitializedObject(target);
        foreach(var field in target.GetFields(BindingFlags.Public|BindingFlags.Instance))
        {
            var original=source.GetType().GetField(field.Name);if(original!=null)field.SetValue(result,Copy(original.GetValue(source),field.FieldType));
        }
        return result;
    }
}
