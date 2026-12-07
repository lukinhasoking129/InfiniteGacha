param([string]$Version='0.99.0')
$ErrorActionPreference='Stop'
$towerRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$towerChecks=[Collections.Generic.List[object]]::new()
function Assert-TowerSource([bool]$Passed,[string]$Name){
    $towerChecks.Add([pscustomobject]@{Check=$Name;Passed=$Passed;Scope='Static source/JSON only'})
    if(-not $Passed){throw "Source check failed: $Name"}
}
function Read-TowerSource([string]$Relative){Get-Content -LiteralPath (Join-Path $towerRoot $Relative) -Raw -Encoding UTF8}
$towerPt=Read-TowerSource 'Assets/Resources/Localization/TowerRemake/pt-BR.json'|ConvertFrom-Json
$towerEn=Read-TowerSource 'Assets/Resources/Localization/TowerRemake/en.json'|ConvertFrom-Json
$towerKeys=@($towerPt.entries|ForEach-Object key)
Assert-TowerSource ($towerPt.schemaVersion -eq 1 -and $towerEn.schemaVersion -eq 1) 'Localization schema'
Assert-TowerSource ((@($towerKeys|Select-Object -Unique)).Count -eq $towerKeys.Count) 'Unique PT keys'
Assert-TowerSource ((@($towerEn.entries|ForEach-Object key|Select-Object -Unique)).Count -eq $towerEn.entries.Count) 'Unique EN keys'
Assert-TowerSource ((Compare-Object ($towerKeys|Sort-Object) (@($towerEn.entries|ForEach-Object key)|Sort-Object)).Count -eq 0) 'PT/EN key parity'
foreach($towerEntry in $towerPt.entries){
    $towerTranslation=@($towerEn.entries|Where-Object {$_.key -ceq $towerEntry.key})
    Assert-TowerSource ($towerTranslation.Count -eq 1 -and -not [string]::IsNullOrWhiteSpace($towerTranslation[0].text)) ('EN text '+$towerEntry.key)
    $towerArgs=@([regex]::Matches($towerEntry.text,'\{[A-Za-z][A-Za-z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
    $towerEnArgs=@([regex]::Matches($towerTranslation[0].text,'\{[A-Za-z][A-Za-z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
    Assert-TowerSource ((Compare-Object $towerArgs $towerEnArgs).Count -eq 0) ('Named arguments '+$towerEntry.key)
}
$towerFiles=@('TowerPresentationProjection.cs','TowerMissionView.cs','TowerMissionView.Pages.cs','TowerChoicePopup.cs','TowerModalInputShield.cs','TowerReplayArchiveView.cs','TowerDeploymentPresentation.cs','NexusNavigationUI.TowerRemake.cs','ExpeditionArenaView.TowerHudRemake.cs','MissionReturnSummaryView.TowerRemake.cs')|ForEach-Object {Join-Path $towerRoot ('Assets/Scripts/'+$_)}
$towerFiles+=@('DungeonManagementView.TowerRemake.cs','DungeonRowHeight.cs')|ForEach-Object {Join-Path $towerRoot ('Assets/Scripts/Dungeons/'+$_)}
$towerFiles+=@('TowerFloorCardView.cs','TowerCardGridLayout.cs','TowerHeroSummaryRow.cs','TowerMissionView.Teams.cs','TowerMissionView.Activities.cs','TowerMissionView.Dossier.cs','TowerReplayArchiveView.Details.cs','MissionReturnSummaryView.Composition.cs','MissionReturnSummaryView.cs','NexusExpeditionUI.Dungeons.cs')|ForEach-Object {Join-Path $towerRoot ('Assets/Scripts/'+$_)}
$towerFiles+=@('DungeonManagementView.cs','DungeonManagementView.Layout.cs','DungeonManagementView.Pages.cs')|ForEach-Object {Join-Path $towerRoot ('Assets/Scripts/Dungeons/'+$_)}
$towerFiles+=Get-ChildItem -LiteralPath (Join-Path $towerRoot 'Assets/Editor') -Filter 'V099*.cs'|ForEach-Object FullName
foreach($towerFile in $towerFiles){
    Assert-TowerSource (Test-Path -LiteralPath ($towerFile+'.meta')) ('Stable meta '+[IO.Path]::GetFileName($towerFile))
    $towerSource=Get-Content -LiteralPath $towerFile -Raw -Encoding UTF8
    # Structural delimiter sanity only. This is explicitly NOT a C# compiler.
    $towerLex=[regex]::Replace($towerSource,'(?s)/\*.*?\*/|//[^\r\n]*|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|''(?:\\.|[^''\\])*''','')
    $towerStack=[Collections.Generic.Stack[char]]::new()
    foreach($towerChar in $towerLex.ToCharArray()){
        if($towerChar -in '{','(','['){$towerStack.Push($towerChar)}
        if($towerChar -in '}',')',']'){
            Assert-TowerSource ($towerStack.Count -gt 0) ('Delimiter open '+[IO.Path]::GetFileName($towerFile))
            $towerOpen=$towerStack.Pop()
            if(-not (($towerOpen -eq '{' -and $towerChar -eq '}') -or ($towerOpen -eq '(' -and $towerChar -eq ')') -or ($towerOpen -eq '[' -and $towerChar -eq ']'))){throw "Unmatched delimiter in $towerFile"}
        }
    }
    Assert-TowerSource ($towerStack.Count -eq 0) ('Balanced delimiters '+[IO.Path]::GetFileName($towerFile))
    foreach($towerMatch in [regex]::Matches($towerSource,'\bT\("([A-Za-z.]+)"')){
        Assert-TowerSource ($towerKeys -ccontains ('tower99.'+$towerMatch.Groups[1].Value)) ('Literal key '+$towerMatch.Groups[1].Value)
    }
}
$towerProjection=Read-TowerSource 'Assets/Scripts/TowerPresentationProjection.cs'
Assert-TowerSource ($towerProjection -notmatch 'new DeterministicRandom|UnityEngine.Random|MissionSimulation.Create|MissionSimulation.Step|\.Upgrade\(') 'Projection has no RNG/simulation/migration calls'
Assert-TowerSource ($towerProjection -match 'PreEntryIntel\(copy, floor\)' -and $towerProjection -match 'copy.activeMission = new MissionRun') 'Known dossier and selected-floor reward use isolated descriptors'
$towerView=Read-TowerSource 'Assets/Scripts/TowerMissionView.cs'
Assert-TowerSource ($towerView -match 'for\(int i=0;i<10;i\+\+\)' -and $towerView -notmatch 'RenderTexture|CreateHeroPreview') 'Ten reused cells without model/RenderTexture per entry'
$towerPopup=Read-TowerSource 'Assets/Scripts/TowerChoicePopup.cs'
Assert-TowerSource ($towerPopup -match 'consumed = true; Close\(\);' -and $towerPopup -match 'Time.unscaledTime <= opened' -and $towerPopup -match 'string reason = validate') 'Single-use/stale-state/opener guards present'
$towerDungeon=Read-TowerSource 'Assets/Scripts/Dungeons/DungeonManagementView.cs'
Assert-TowerSource ($towerDungeon -notmatch 'DungeonActivityRules.Now\(|DungeonActivityRules.Rotation\(|DailyFarmRules.Tick\(|DailyFarmRules.Accrue\(') 'Dungeon display neither writes clock nor credits farm'
Assert-TowerSource ($towerDungeon -match 'RefreshDuration\(\)' -and $towerDungeon -notmatch 'var tabs=Row\("DungeonTabs"') 'Planner controls update duration without scrolling navigation'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/Dungeons/DungeonManagementView.Pages.cs') -match 'pageSignatures' -and (Read-TowerSource 'Assets/Scripts/Dungeons/DungeonManagementView.Pages.cs') -match 'SelectPageRoot') 'Planner retains page controls'
Assert-TowerSource ($towerView -match 'index==2\).*archive\?\.Invoke' -and $towerView -match 'TowerFloorCardView') 'Real floor cards and direct recording archive'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/TowerHeroSummaryRow.cs') -match 'LoadCurrent' -and (Read-TowerSource 'Assets/Scripts/TowerHeroSummaryRow.cs') -notmatch 'GetOrCapture|CreateHeroPreview') 'Review uses only persistent portrait'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/MissionReturnSummaryView.Composition.cs') -match 'AddConditionChanges' -and (Read-TowerSource 'Assets/Scripts/MissionReturnSummaryView.Composition.cs') -notmatch 'GoldReward|GemReward|Synthesize|Accrue') 'Receipt shows actual losses without settling again'
$towerController=Read-TowerSource 'Assets/Scripts/ExpeditionController.cs'
$towerReplaySection=[regex]::Match($towerController,'(?s)public void StartReplay.*?(?=    void StopReplay)').Value
Assert-TowerSource ($towerReplaySection -notmatch 'UpgradeSave|GameSaveService.Save' -and $towerReplaySection -match 'FromJson<MissionReplayRecord>') 'Playback receives a detached record; no upgrade/save on watch'
Assert-TowerSource ($towerController -match 'bool blocked = TowerChoicePopup.BlocksInput' -and $towerController -match 'automatic \|\| blocked \? Vector2.zero') 'Popup shields logical input without adding pause'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/NexusNavigationUI.TowerRemake.cs') -match 'BuildReplayLibrary\(canvas\)') 'Replay archive survives Tower child rebuild'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/Localization/GameText.cs') -match 'Localization/TowerRemake/') 'Localization resource registered'
Assert-TowerSource ((Read-TowerSource 'Assets/Scripts/GameSaveData.cs') -match 'LatestVersion = 46;' ) 'Save envelope remains 46'
$towerHashes=@{
    'Assets/Scripts/TowerRules.cs'='28CDC98D92F8BD11B7D120855218D274CB18C18FAC16FF2434667D3748EE7508'
    'Assets/Scripts/CampaignRules.cs'='2CC6C17A7DD79EE260DBFBE8373E51F2C29382F4DAE5410E78B10C436E077FDB'
    'Assets/Scripts/MissionSimulation.cs'='EB8C5F0A38DFF262DEBAA72FEFACD0A32A66443AAF429CFF008BC243D0A667B7'
    'Docs/Source/Mecanicas_a_gerar.docx'='2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D'
    'Assets/Scripts/ExpeditionArenaView.TowerHudRemake.cs'='BC4C591A01BA5FB8C4C82554795919CC2290E0B0B70FC31F811DF5B9B66A952F'
    'Assets/Scripts/ExpeditionArenaView.cs'='3509C7EEC3C061F8A0B4E0EADD0C7D613247848078B1BD9D3D25F0108D5009F6'
    'Assets/Scripts/TowerChallenges/TowerEncounterHud.cs'='6839AD8CEB9A3B2E43681BDC842C2AA2740C2E62AD17B84305CCD45626F1749A'
}
foreach($towerPair in $towerHashes.GetEnumerator()){Assert-TowerSource ((Get-FileHash -LiteralPath (Join-Path $towerRoot $towerPair.Key)).Hash -eq $towerPair.Value) ('Unchanged baseline hash '+$towerPair.Key)}
$towerReport=Join-Path $towerRoot "Docs/$Version/source-result.json"
New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($towerReport)) -Force|Out-Null
[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Scope='Static source/JSON only; NOT compilation, Unity tests, golden replay, graphics, performance or device certification';Count=$towerChecks.Count;Keys=$towerKeys.Count;Checks=@($towerChecks)}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $towerReport -Encoding UTF8
Write-Output ("PASS {0} static checks; {1} paired localization keys. Unity/build NOT certified. {2}" -f $towerChecks.Count,$towerKeys.Count,$towerReport)
