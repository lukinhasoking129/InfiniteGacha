param([string]$Version='0.69.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80){throw 'Memory reserve exceeded; no check launched.'}
# Actual production selection and rest method bodies; DTOs and external rest
# dependencies are doubles. This does NOT execute Unity or certify a build.
$roster=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/PreparationTeamRoster.cs') -Raw
$party=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/PartySelection.cs') -Raw
$manager=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/PartyManager.cs') -Raw
$heroSource=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/HeroInstance.cs') -Raw
$dutyEnum=[regex]::Match($heroSource,'public enum HeroSquadDuty\s*\{[^}]*\}').Value
$rules=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/CampaignRules.cs') -Raw
$first=$rules.IndexOf('    public static bool Rest(GameSaveData save, out string message)')
$last=$rules.IndexOf('    public static bool StartMission(GameSaveData save, out string message)')
if($first -lt 0 -or $last -le $first){throw 'Rest source boundaries changed; inspect harness.'}
$rest=$rules.Substring($first,$last-$first)
$roster=[regex]::Replace($roster,'(?m)^using .*;\r?\n','')
$party=[regex]::Replace($party,'(?m)^using .*;\r?\n','')
$manager=[regex]::Replace($manager,'(?m)^using .*;\r?\n','')
$harness=@'
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace UnityEngine { public class MonoBehaviour {} }
public enum InjuryType { None, Wound }
public enum NexusFacility { Inn, Refectory }
public sealed class HeroInstance {
    public string instanceId, displayName; public bool isAlive=true,isCombatant=true;
    public HeroSquadDuty squadDuty;
    public int currentHealth=10,maxHealth=20,injuryDays=2,injurySeverity=2,fatigue=50,morale=50,stress=10,trauma=10;
    public InjuryType injuryType=InjuryType.Wound;
}
public sealed class GameSaveData {
    public List<HeroInstance> heroes=new List<HeroInstance>(); public List<string> partyHeroIds=new List<string>();
    public List<PartyPresetState> partyPresets=new List<PartyPresetState>(); public int activePartyIndex;
    public object activeMission; public int campaignDay=1;
    public void Upgrade(){}
}
public sealed class PartyPresetState { public string name; public List<string> heroIds; }
public static class GameSaveService { public static GameSaveData Current; public static void Save(){} }
public sealed class InventoryManager {
    public IReadOnlyList<HeroInstance> Heroes; public InventoryManager(IReadOnlyList<HeroInstance> heroes){Heroes=heroes;}
    public event Action RosterChanged;
    public void Notify(){if(RosterChanged!=null)RosterChanged();}
}
public static class HeroDeploymentRules { public static bool IsTeamLocked(GameSaveData save,int index,out string message){message="";return false;} }
public static class HeroIdentityRules { public static string SquadDutyName(HeroSquadDuty duty){return duty.ToString();} }
public static class TutorialRules { public static void RecordPartyFormation(GameSaveData save){} }
public static class GameText {
    public static string GetSource(string key){return key;} public static object Arg(string name,object value){return value;}
}
public static class HeroProgressionRules { public static void RefreshDelayedOptions(GameSaveData save){} }
public static class NexusRules {
    public static int RestRecoveryDays(GameSaveData save){return 1;}
    public static int FacilityLevel(GameSaveData save,NexusFacility kind){return 1;}
    public static string ResolveDailyEvent(GameSaveData save){return "day event";}
}
public static class TrainingFacilityRules { public static bool CanUseAcceleratedHealing(GameSaveData save,HeroInstance hero){return true;} }
public static class MentalStateRules { public static void Refresh(HeroInstance hero){} }
public static class RecoveryExperimentRules { public static string ResolveAutonomousChoices(GameSaveData save,IReadOnlyList<string> resting){return "";} }
public static class CampaignEventText { public static string Source(string key,GameSaveData save,object hero,params object[] args){return key;} }
public static partial class CampaignRules {
    static HeroInstance Find(GameSaveData save,string id){return save.heroes.FirstOrDefault(h=>h!=null && h.instanceId==id);}
}
public static class PreparationLightChecks {
    static int count; static void Check(bool value,string reason){count++;if(!value)throw new Exception(reason);}
    public static int Run(){
        var save=new GameSaveData(); for(int i=0;i<8;i++)save.heroes.Add(new HeroInstance{instanceId="id"+i,displayName="hero"+i});
        var teams=new[]{new List<string>{"id1","id0"},new List<string>{"id2","id3"},new List<string>(),new List<string>{"id4"},new List<string>()};
        var rows=new List<HeroInstance>();
        for(int i=0;i<5;i++){
            save.partyHeroIds=teams[i];PreparationTeamRoster.Fill(rows,save.heroes,save.partyHeroIds);
            Check(rows.Select(h=>h.instanceId).SequenceEqual(teams[i]),"Team order/count "+i);
            Check(rows.All(h=>PreparationTeamRoster.Contains(teams[i],h.instanceId)),"Free hero listed");
            Check(rows.All(h=>h.instanceId!="id5" && h.instanceId!="id6" && h.instanceId!="id7"),"Inventory fallback");
        }
        PreparationTeamRoster.Fill(rows,save.heroes,teams[0]);
        Check(PreparationTeamRoster.Move(rows,"id1",1).instanceId=="id0","Next");
        Check(PreparationTeamRoster.Move(rows,"id1",-1).instanceId=="id0","Previous wrap");
        Check(PreparationTeamRoster.Move(rows,"id0",1).instanceId=="id1","Next wrap");
        Check(PreparationTeamRoster.Selected(rows,"id7").instanceId=="id1","Free stale selection");
        PreparationTeamRoster.Fill(rows,save.heroes,teams[1]);
        Check(PreparationTeamRoster.Selected(rows,"id0").instanceId=="id2","Cross-team stale selection");
        PreparationTeamRoster.Fill(rows,save.heroes,teams[2]);
        Check(rows.Count==0 && PreparationTeamRoster.Selected(rows,"id0")==null,"Empty fallback");
        Check(PreparationTeamRoster.Move(rows,"id0",1)==null,"Empty carousel");
        Check(!PreparationTeamRoster.Contains(null,"id0") && !PreparationTeamRoster.Contains(teams[0],null),"Null ID check");
        save.heroes[0].isAlive=false;
        PreparationTeamRoster.Fill(rows,save.heroes,new List<string>{"id1","id1","id0","missing",null});
        Check(rows.Count==1 && rows[0].instanceId=="id1","Dead/duplicate/missing");save.heroes[0].isAlive=true;
        PreparationTeamRoster.Fill(rows,null,teams[0]);Check(rows.Count==0,"Null inventory");
        var selection=new PartySelection(save.heroes,teams[0]);
        PreparationTeamRoster.Fill(rows,save.heroes,selection.MemberIds);
        Check(rows.Select(h=>h.instanceId).SequenceEqual(selection.MemberIds),"PartySelection IDs differ");
        Check(selection.TryRemove("id1",out _),"Remove fixture");
        PreparationTeamRoster.Fill(rows,save.heroes,selection.MemberIds);Check(rows.Count==1 && rows[0].instanceId=="id0","Removed remains");
        save.partyHeroIds=teams[1];int day=save.campaignDay;
        Check(CampaignRules.RestActiveTeam(save,out _),"Team rest");
        Check(save.heroes.Where(h=>teams[1].Contains(h.instanceId)).All(h=>h.fatigue==0 && h.currentHealth==20 && h.injuryDays==1),"Selected not rested");
        Check(save.heroes.Where(h=>!teams[1].Contains(h.instanceId)).All(h=>h.fatigue==50 && h.currentHealth==10 && h.injuryDays==2 && h.stress==10 && h.trauma==10),"Other heroes rested");
        Check(save.campaignDay==day+1,"Day advancement");
        save.partyHeroIds=teams[2];day=save.campaignDay;
        Check(!CampaignRules.RestActiveTeam(save,out _) && save.campaignDay==day,"Empty advanced day");
        save.partyHeroIds=new List<string>{"missing"};Check(!CampaignRules.RestActiveTeam(save,out _),"Missing admitted");
        save.heroes[0].isAlive=false;save.partyHeroIds=new List<string>{"id0"};Check(!CampaignRules.RestActiveTeam(save,out _),"Dead admitted");save.heroes[0].isAlive=true;
        save.partyHeroIds=teams[1];save.activeMission=new object();day=save.campaignDay;
        Check(!CampaignRules.RestActiveTeam(save,out _) && save.campaignDay==day,"Mission rest");save.activeMission=null;
        Check(!CampaignRules.RestActiveTeam(null,out _),"Null save");
        Check(CampaignRules.Rest(save,out _) && save.heroes.All(h=>h.fatigue==0),"Legacy global rest");
        Check(save.heroes.Select(h=>h.instanceId).SequenceEqual(Enumerable.Range(0,8).Select(i=>"id"+i)),"Inventory reordered");
        // Real PartyManager methods with engine/persistence/deployment doubles:
        // prove selection identity and notification, not just array filtering.
        foreach(var ids in teams)save.partyPresets.Add(new PartyPresetState{name="Team",heroIds=ids});
        save.activePartyIndex=0;save.partyHeroIds=teams[0];GameSaveService.Current=save;
        var manager=new PartyManager();var inventory=new InventoryManager(save.heroes);manager.Initialize(inventory);
        int notices=0;manager.PartyChanged+=()=>notices++;
        Check(manager.SwitchTeam(1,out _),"Manager switch");
        Check(save.activePartyIndex==1 && Object.ReferenceEquals(save.partyHeroIds,teams[1]),"Mission active IDs detached");
        PreparationTeamRoster.Fill(rows,inventory.Heroes,manager.MemberIds);
        Check(rows.Select(h=>h.instanceId).SequenceEqual(teams[1]),"Manager projection did not reload");
        Check(notices==1,"Refresh event absent");
        Check(manager.SwitchTeam(2,out _),"Empty team switch");
        PreparationTeamRoster.Fill(rows,inventory.Heroes,manager.MemberIds);Check(rows.Count==0,"Empty team manager fallback");
        Check(!manager.SwitchTeam(2,out _),"Already active changed");
        save.activeMission=new object();Check(!manager.SwitchTeam(1,out _) && save.activePartyIndex==2,"Mission manager changed");save.activeMission=null;
        Check(manager.SwitchTeam(3,out _),"Single member team");
        PreparationTeamRoster.Fill(rows,inventory.Heroes,manager.MemberIds);Check(rows.Count==1 && rows[0].instanceId=="id4","Single member projection");
        Check(manager.Toggle("id4",out _),"Remove active member");
        PreparationTeamRoster.Fill(rows,inventory.Heroes,manager.MemberIds);Check(rows.Count==0,"Removed active still prepared");
        return count;
    }
}
'@
Add-Type -TypeDefinition ($harness+"`n"+$dutyEnum+"`n"+$roster+"`n"+$party+"`n"+$manager+"`npublic static partial class CampaignRules {`n"+$rest+"`n}")
$count=[PreparationLightChecks]::Run()
$pt=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/Preparation/pt-BR.json') -Raw | ConvertFrom-Json
$en=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/Preparation/en.json') -Raw | ConvertFrom-Json
foreach($doc in @($pt,$en)){
    if($doc.schemaVersion -ne 1 -or @($doc.entries.key | Group-Object | Where-Object Count -gt 1).Count -gt 0){throw 'Invalid table schema/duplicate keys'}
}
if(Compare-Object $pt.entries.key $en.entries.key){throw 'PT/EN key mismatch'}
foreach($entry in $pt.entries){
    $translation=$en.entries | Where-Object key -eq $entry.key
    $ptArgs=@([regex]::Matches($entry.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    $enArgs=@([regex]::Matches($translation.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    if(($ptArgs -join '|') -ne ($enArgs -join '|')){throw "Named arguments differ: $($entry.key)"}
}
$hero=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/HeroInstance.cs') -Raw
$duties=[regex]::Match($hero,'public enum HeroSquadDuty\s*\{([^}]*)\}').Groups[1].Value.Split(',') | ForEach-Object {($_ -split '=')[0].Trim()} | Where-Object {$_}
$dutyPt=(Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/HeroRoster/pt-BR.json') -Raw | ConvertFrom-Json).entries.key
$dutyEn=(Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/HeroRoster/en.json') -Raw | ConvertFrom-Json).entries.key
foreach($duty in $duties){if("roster68.duty.$duty" -notin $dutyPt -or "roster68.duty.$duty" -notin $dutyEn){throw "Missing assigned-duty translation: $duty"}}
$folder=Join-Path $projectRoot "Docs/$Version";New-Item -ItemType Directory -Path $folder -Force | Out-Null
$result=[pscustomobject]@{Status='PASS';Checks=$count;Teams=5;LocalizedKeys=$pt.entries.Count;DutyTranslations=$duties.Count;
    Scope='Actual PreparationTeamRoster, PartySelection, PartyManager and CampaignRules rest source; engine/DTO/dependency doubles. NOT Unity PlayMode, golden, migration or player build.'}
$result | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $folder 'lightweight-results.json') -Encoding utf8
$result | Format-List
