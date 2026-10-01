param([string]$Version='0.68.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80){throw 'Host memory reserve exceeded; no check launched.'}
# Compile the actual read-only projection and pure cache-key policy in a small
# managed harness. DTOs are test doubles, NOT Unity/save-migration validation.
$heroSource=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/HeroInstance.cs') -Raw
$heroSource+="`n"+(Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/WorldGenerationRules.cs') -Raw)
$enumSource=''
foreach($name in @('HeroSquadDuty','HeroRace')){
    $match=[regex]::Match($heroSource,"public enum $name\s*\{[^}]*\}")
    if(-not $match.Success){throw "Enum not found: $name"};$enumSource+=$match.Value+"`n"
}
$projection=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/HeroRosterProjection.cs') -Raw
$policy=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Scripts/HeroPortraitRevision.cs') -Raw
$policy=$policy.Substring(0,$policy.IndexOf('    // Rebuild the old photograph'))+"}`n"
$projection=[regex]::Replace($projection,'(?m)^using .*;\r?\n','')
$policy=[regex]::Replace($policy,'(?m)^using .*;\r?\n','')
$harness=@'
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
public sealed class HeroInstance {
    public string instanceId,displayName,origin,heroClassName,cardPortraitFileName;
    public HeroSquadDuty squadDuty; public HeroRace race; public int starGrade=1,cardPortraitStar;
}
public sealed class PartyPresetState { public List<string> heroIds=new List<string>(); }
public sealed class GameSaveData { public List<PartyPresetState> partyPresets=new List<PartyPresetState>(); }
public static class RosterLightChecks {
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
    public static int Run(){
        var save=new GameSaveData();save.partyPresets.Add(new PartyPresetState());save.partyPresets.Add(new PartyPresetState());
        var heroes=new List<HeroInstance>();var rows=new List<HeroInstance>();
        for(int i=0;i<8;i++)heroes.Add(new HeroInstance{instanceId="id"+i,displayName="hero"+i,
            origin="origin"+i,heroClassName="Novato",squadDuty=HeroRosterProjection.Duties[i%HeroRosterProjection.Duties.Length],
            race=HeroRosterProjection.Races[i],starGrade=i%3+1});
        save.partyPresets[0].heroIds.AddRange(new[]{"id0","id3"});save.partyPresets[1].heroIds.AddRange(new[]{"id1","id4"});
        for(int sort=0;sort<3;sort++){
            HeroRosterProjection.Fill(rows,heroes,save,-1,-1,sort,"");Check(rows.Count==8,"Count");
            Check(rows.Take(2).All(h=>HeroRosterProjection.TeamIndex(save,h.instanceId)==0),"Team 1 mixed");
            Check(rows.Skip(2).Take(2).All(h=>HeroRosterProjection.TeamIndex(save,h.instanceId)==1),"Team 2 mixed");
            Check(rows.Skip(4).All(h=>HeroRosterProjection.TeamIndex(save,h.instanceId)==-1),"Free mixed");
            Check(HeroRosterProjection.StartsSection(rows,save,0,0)&&HeroRosterProjection.StartsSection(rows,save,2,0)&&HeroRosterProjection.StartsSection(rows,save,4,0),"Headings");
            Check(!HeroRosterProjection.StartsSection(rows,save,1,0)&&HeroRosterProjection.StartsSection(rows,save,1,1),"Paged headings");
            Check(HeroRosterProjection.SectionCount(rows,save,-1)==4,"Free count");
        }
        Check(heroes[0].instanceId=="id0"&&heroes[7].instanceId=="id7","Inventory reordered");
        for(int i=0;i<HeroRosterProjection.Duties.Length;i++){
            HeroRosterProjection.Fill(rows,heroes,save,i,-1,0,"");Check(rows.Count>0&&rows.All(h=>h.squadDuty==HeroRosterProjection.Duties[i]),"Duty "+i);
            Check(HeroRosterProjection.NextFilter(i,HeroRosterProjection.Duties.Length)==(i+1==HeroRosterProjection.Duties.Length?-1:i+1),"Duty cycle");
        }
        for(int i=0;i<HeroRosterProjection.Races.Length;i++){
            HeroRosterProjection.Fill(rows,heroes,save,-1,i,0,"");Check(rows.Count==1&&rows[0].race==HeroRosterProjection.Races[i],"Race "+i);
        }
        HeroRosterProjection.Fill(rows,heroes,save,0,0,0," ORIGIN0 ");Check(rows.Count==1,"Combined search");
        HeroRosterProjection.Fill(rows,heroes,save,-1,-1,0,"Novato");Check(rows.Count==8,"Class search");
        HeroRosterProjection.Fill(rows,heroes,save,-1,-1,0,"none");Check(rows.Count==0,"Empty search");
        var hero=heroes[0];hero.cardPortraitStar=1;hero.cardPortraitFileName="id0_star1.png";
        Check(!HeroPortraitRevision.IsCurrent(hero,true),"Old PNG accepted");
        string path=HeroPortraitRevision.FileName(hero,true);Check(path!=hero.cardPortraitFileName,"Overwrite legacy");
        hero.cardPortraitFileName=path;Check(HeroPortraitRevision.IsCurrent(hero,true),"Current rejected");
        Check(!HeroPortraitRevision.IsCurrent(hero,false),"Fallback mistaken for kit");
        hero.starGrade++;Check(!HeroPortraitRevision.IsCurrent(hero,true)&&HeroPortraitRevision.FileName(hero,true)!=path,"Star invalidation");
        hero.instanceId="unsafe/name:<>";Check(Path.GetFileName(HeroPortraitRevision.FileName(hero,true))==HeroPortraitRevision.FileName(hero,true),"Unsafe key");
        return checks;
    }
}
'@
Add-Type -TypeDefinition ($harness+"`n"+$enumSource+"`n"+$projection+"`n"+$policy)
$count=[RosterLightChecks]::Run()
$pt=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/HeroRoster/pt-BR.json') -Raw | ConvertFrom-Json
$en=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/HeroRoster/en.json') -Raw | ConvertFrom-Json
foreach($doc in @($pt,$en)){
    if($doc.schemaVersion -ne 1){throw 'Unexpected table schema'}
    if(@($doc.entries.key | Group-Object | Where-Object Count -gt 1).Count -gt 0){throw 'Duplicate localization key'}
}
if((Compare-Object $pt.entries.key $en.entries.key)){throw 'PT/EN key mismatch'}
foreach($entry in $pt.entries){
    $translated=$en.entries | Where-Object key -eq $entry.key
    $argsPt=@([regex]::Matches($entry.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    $argsEn=@([regex]::Matches($translated.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    if(($argsPt -join '|') -ne ($argsEn -join '|')){throw "Named argument mismatch: $($entry.key)"}
}
$folder=Join-Path $projectRoot "Docs/$Version";New-Item -ItemType Directory -Path $folder -Force | Out-Null
$result=[pscustomobject]@{Status='PASS';ManagedProjectionAndKeyChecks=$count;DutyFilters=[HeroRosterProjection]::Duties.Length;
    RaceFilters=[HeroRosterProjection]::Races.Length;LocalizedKeys=$pt.entries.Count;
    Scope='Actual projection/key source with DTO doubles, JSON key/argument validation. NOT Unity PlayMode, capture, migration or build.'}
$result | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $folder 'lightweight-results.json') -Encoding utf8
$result | Format-List
