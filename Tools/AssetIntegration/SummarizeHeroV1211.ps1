$ErrorActionPreference='Stop'
$taskReport='Docs/0.121.1/metrics-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json'
if(Test-Path -LiteralPath $taskReport){throw 'New metrics destination required.'}
$taskSamples=@(Get-ChildItem -LiteralPath 'Docs/0.121.1/HostChecks' -Recurse -Filter 'host.csv'|ForEach-Object {Import-Csv -LiteralPath $_.FullName})
$taskChecks=@(Get-ChildItem -LiteralPath 'Docs/0.121.1/HostChecks' -Recurse -Filter 'result.json'|ForEach-Object {Get-Content -Raw -LiteralPath $_.FullName|ConvertFrom-Json})
$taskPrivate=@($taskSamples|ForEach-Object {if($_.UnityPrivateMB){[double]$_.UnityPrivateMB}elseif($_.PrivateMB){[double]$_.PrivateMB}})
[pscustomobject]@{
 Scope='Sampled current Unity/Blender validation runs, including failed fixtures. Not continuous peak, GPU/player/mobile FPS, whole-game allocation or perceptual certification.'
 Samples=$taskSamples.Count
 MaximumObservedCommitPercent=($taskSamples|ForEach-Object {[double]$_.CommitPercent}|Measure-Object -Maximum).Maximum
 MinimumObservedAvailableMB=($taskSamples|ForEach-Object {[double]$_.AvailableMB}|Measure-Object -Minimum).Minimum
 MaximumObservedOwnedProcessPrivateMB=($taskPrivate|Measure-Object -Maximum).Maximum
 GuardStops=@($taskChecks|Where-Object {$_.StopReason}).Count
 FailedAttempts=@($taskChecks|Where-Object {$_.ExitCode -ne 0}).Count
 CurrentDocsBytes=(Get-ChildItem -LiteralPath 'Docs/0.121.1' -Recurse -File|Measure-Object Length -Sum).Sum
 EditorCandidatesBytes=(Get-ChildItem -LiteralPath 'Assets/Editor/HeroCandidatesV1211' -Recurse -File|Measure-Object Length -Sum).Sum
 HistoricalGoldenStillAbsent=@('Docs/0.45.4/golden-baseline.json','Docs/0.71.0/economy-golden.txt','Docs/0.56.0/time-to-floor-golden.txt'|Where-Object {-not (Test-Path -LiteralPath $_)})
}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath $taskReport -Encoding utf8
Get-Content -LiteralPath $taskReport
