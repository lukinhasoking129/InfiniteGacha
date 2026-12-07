using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V100DomainChecks
{
    static int checks;
    static void Check(bool value,string reason) { checks++; if(!value)throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            GameText.Initialize(null); var s=V069DomainChecks.Fixture(); string original=JsonUtility.ToJson(s);
            var bad=new NexusNavigationPreferences { shortcuts=new[]{-1,1,1,999,7}, expanded=true };
            string before=JsonUtility.ToJson(bad); var normalized=NexusNavigationPreferences.Sanitize(bad);
            Check(before==JsonUtility.ToJson(bad),"Preference read mutates its source");
            Check(Array.IndexOf(normalized.shortcuts,4)>=0 && normalized.shortcuts.Length==3,"Base/unique/valid shortcut recovery");
            normalized.Toggle(4); Check(Array.IndexOf(normalized.shortcuts,4)>=0,"Base can be hidden");
            normalized.Toggle(6); normalized.Move(6,-1); Check(Array.IndexOf(normalized.shortcuts,6)==2,"Explicit order ignored");
            var legacy=new NexusHudPreferences { expanded=true, shortcuts=new[]{2,7,0,5,3,4,1,6} };
            before=JsonUtility.ToJson(legacy);var migrated=NexusNavigationPreferences.FromLegacy(legacy);
            Check(before==JsonUtility.ToJson(legacy),"Legacy Base presentation altered during migration");
            Check(migrated.expanded && migrated.shortcuts[0]==6 && Array.IndexOf(migrated.shortcuts,4)>=0,"Legacy explicit order lost");
            Check(NexusNavigationPreferences.Key(true)!=NexusNavigationPreferences.Key(false),"Touch overwrites mouse presentation");
            foreach(int page in NexusNavigationPreferences.Destinations) Check(Enum.IsDefined(typeof(NexusPage),page),"Invented destination");
            Check(new HashSet<int>(NexusNavigationPreferences.Destinations).Count==8,"Complete menu excludes teams or another route");
            for(int i=0;i<1000;i++)
            {
                var roundTrip=JsonUtility.FromJson<NexusNavigationPreferences>(JsonUtility.ToJson(migrated));
                Check(JsonUtility.ToJson(migrated)==JsonUtility.ToJson(NexusNavigationPreferences.Sanitize(roundTrip)),"Presentation serialization unstable");
                migrated.Toggle(i%8); migrated.Move(i%8,i%2==0?1:-1);
                Check(Array.IndexOf(migrated.shortcuts,4)>=0,"Repeated customization strands player");
            }
            foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            { GameText.SetLocale(locale,false);Check(!NexusGlobalNavigationView.T("more").Contains("navigation100."),"Localization not integrated"); }
            Check(original==JsonUtility.ToJson(s),"Consultation changes save, economy, team or RNG");
            Check(GameSaveData.LatestVersion==46,"Unneeded save envelope bump");
            Directory.CreateDirectory("Docs/0.100.0");File.WriteAllText("Docs/0.100.0/domain-result.txt","PASS "+checks+"\nPresentation preferences and read-only regression. Not UI/device/GPU certification.");EditorApplication.Exit(0);
        }
        catch(Exception e){Directory.CreateDirectory("Docs/0.100.0");File.WriteAllText("Docs/0.100.0/domain-result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
