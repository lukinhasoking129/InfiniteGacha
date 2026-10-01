using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V065DomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation required");
            for(int i=1;i<=7;i++)
            {
                Check(CeremonyFrame.Duration(i,true,false)<CeremonyFrame.Duration(i,false,false),"Item ceremony is not shorter");
                Check(CeremonyFrame.Duration(i,false,true)==1.3f,"Reduced hero pacing changed");
                Check(CeremonyFrame.RevealPoint(i,false)<.76f,"Reveal outside timeline");
                if(i>1)Check(CeremonyFrame.Duration(i,false,false)>CeremonyFrame.Duration(i-1,false,false),"Suspense not growing by rarity");
            }
            var previous=GameSaveService.Current;
            var field=typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);
            try
            {
                for(int seed=65010;seed<65030;seed++)
                {
                    var a=new GameSaveData{randomState=seed,equipmentRandomState=seed+7,gold=100000,tutorialCompleted=true};
                    var b=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(a));
                    int observed=0;Action<EquipmentSummonPresentationCue> listener=cue=>observed++;
                    Check(EquipmentGachaRules.Pull(a,10,out var ar,out _),"Equipment roll failed");
                    GameEventBus.Subscribe(listener);
                    try
                    {
                        Check(EquipmentGachaRules.Pull(b,10,out var br,out _),"Second equipment roll failed");
                        foreach(var item in br)GameEventBus.Publish(new EquipmentSummonPresentationCue(item.instanceId,item.rank,false));
                        Check(JsonUtility.ToJson(a)==JsonUtility.ToJson(b),"Item presentation altered awarded save/RNG");
                        Check(observed==10,"Item reveal event missing");
                    }
                    finally{GameEventBus.Unsubscribe(listener);}
                    b.Upgrade();
                    Check(b.totalEquipmentPulls==10&&b.recentEquipmentIds.Count==10,"Migration discarded recent items");
                    Check(b.equipmentRandomState==a.equipmentRandomState&&b.gold==a.gold,"Migration changed balance/RNG");
                }
                string personal=Path.Combine(Application.persistentDataPath,"infinite_gacha_save.json");
                var legacy=File.Exists(personal)?JsonUtility.FromJson<GameSaveData>(File.ReadAllText(personal)):null;
                if(legacy!=null)
                {
                    int gold=legacy.gold,gems=legacy.gems,pity=legacy.advancedPullsSinceLegendary,pulls=legacy.totalEquipmentPulls,heroes=legacy.heroes.Count;
                    field.SetValue(null,legacy);legacy.Upgrade();
                    Check(legacy.gold==gold&&legacy.gems==gems&&legacy.advancedPullsSinceLegendary==pity&&legacy.totalEquipmentPulls==pulls&&legacy.heroes.Count==heroes,"v064 save reset");
                }
            }
            finally{field.SetValue(null,previous);}
            Check(GameSaveData.LatestVersion==46,"Presentation raised save schema");
            var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Rendering/SummonStageGround.mat");
            Check(material!=null&&material.shader!=null&&material.GetTag("RenderPipeline",false)=="UniversalPipeline","Missing ground shader reference");
            foreach(string key in new[]{"summon.ceremony.again","summon.ceremony.details","summon.item.call","summon.repeat.expense"})
                Check(GameText.GetSource(key)!=key,"Missing source localization "+key);
            Directory.CreateDirectory("Docs/0.65.0");File.WriteAllText("Docs/0.65.0/domain-checks.txt","PASS "+checks+"\nPacing, presentation events, item determinism, previous-save migration, schema and serialized URP shader.\n");
            Debug.Log("V065_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
