param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskDocs=Join-Path $taskRoot 'Docs/0.118.0'
$taskOut=Join-Path $taskDocs ('Delivery/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOut){throw 'Never overwrite evidence'}
New-Item -ItemType Directory -Path $taskOut|Out-Null
$taskPaths=@(
 'Assets/Scripts/Audio/GameAudioManager.cs','Assets/Scripts/Audio/GameAudioManager.Mix.cs',
 'Assets/Scripts/Audio/GameAudioManager.Music.cs','Assets/Scripts/Audio/GameAudioManager.Lifecycle.cs',
 'Assets/Scripts/Audio/GameAudioEventRouter.cs','Assets/Scripts/Audio/GameAudioEventRouter.Contacts.cs',
 'Assets/Scripts/Audio/GameAudioMappings.cs','Assets/Scripts/Audio/GameAudioCatalog.cs',
 'Assets/Scripts/Audio/GameAudioMixPolicy.cs','Assets/Scripts/Audio/GameAudioWorldObserver.cs',
 'Assets/Scripts/Audio/GameAudio.Validation.cs','Assets/Scripts/Audio/HeroAudioReactionView.cs',
 'Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset',
 'Assets/Editor/V118DomainChecks.cs','Assets/Editor/V118DomainChecks.Pool.cs',
 'Assets/Editor/V118PlayModeChecks.cs','Assets/Editor/V118PlayModeChecks.Capture.cs',
 'Assets/Editor/V118PlayModeChecks.Fixture.cs','Assets/Editor/V118PlayModeChecks.Lifecycle.cs',
 'Tools/GameFeel/AuditAudioV118.ps1','Tools/GameFeel/EncodeAudioReviewV118.py','Tools/GameFeel/FinalizeAudioV118.ps1',
 'README.md','CHECKLIST.md','Docs/Decisions.md','Docs/Audio/AUDIO_BIBLE.md','RELEASE_NOTES-v0.118.0.md',
 'Docs/Requests/gamefeel03-audio-contact-signals-v118.md')
$taskPaths+=@(Get-ChildItem -LiteralPath $taskDocs -File -Filter '*.md'|ForEach-Object {$_.FullName.Substring($taskRoot.Length+1).Replace('\','/')})
@(foreach($taskPath in $taskPaths){
 $taskFull=Join-Path $taskRoot $taskPath
 if(-not(Test-Path -LiteralPath $taskFull)){throw "Missing delivery file $taskPath"}
 [pscustomobject]@{Path=$taskPath;Bytes=(Get-Item -LiteralPath $taskFull).Length;SHA256=(Get-FileHash -LiteralPath $taskFull).Hash}
 $taskMeta=$taskFull+'.meta';if(Test-Path -LiteralPath $taskMeta){[pscustomobject]@{Path=$taskPath+'.meta';Bytes=(Get-Item -LiteralPath $taskMeta).Length;SHA256=(Get-FileHash -LiteralPath $taskMeta).Hash}}
})|Export-Csv -LiteralPath (Join-Path $taskOut 'files.csv') -NoTypeInformation -Encoding utf8
$taskRuns=@(Get-ChildItem -LiteralPath (Join-Path $taskDocs 'HostChecks') -Directory|ForEach-Object {
 $taskResult=Join-Path $_.FullName 'result.json';$taskHost=Join-Path $_.FullName 'host.csv'
 if(Test-Path -LiteralPath $taskResult){
  $taskRecord=Get-Content -LiteralPath $taskResult -Raw|ConvertFrom-Json
  $taskSamples=@(if(Test-Path -LiteralPath $taskHost){Import-Csv -LiteralPath $taskHost})
  [pscustomobject]@{Run=$_.Name;Method=$taskRecord.Method;ExitCode=$taskRecord.ExitCode;StopReason=$taskRecord.StopReason;Seconds=$taskRecord.ElapsedSeconds;
   PeakCommit=($taskSamples.CommitPercent|Measure-Object -Maximum).Maximum;PeakProcessPrivateMB=($taskSamples.UnityPrivateMB|Measure-Object -Maximum).Maximum;
   MinimumFreeGiB=(@($taskSamples|ForEach-Object {[double]::Parse($_.FreeGiB.Replace(',','.'),[Globalization.NumberStyles]::Float,[Globalization.CultureInfo]::InvariantCulture)})|Measure-Object -Minimum).Minimum}
 }
})
$taskMissing=@('Docs/0.45.4/golden-baseline.json','Docs/0.71.0/economy-golden.txt','Docs/0.56.0/time-to-floor-golden.txt')
$taskReport=[pscustomobject]@{
 Utc=[DateTime]::UtcNow.ToString('o');Branch=(git -C $taskRoot branch --show-current);Version='0.118.0';SaveFormat=46
 Hardware=[pscustomobject]@{CPU=(Get-CimInstance Win32_Processor).Name;GPU=(Get-CimInstance Win32_VideoController).Name;Driver=(Get-CimInstance Win32_VideoController).DriverVersion;PhysicalGiB=[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB,2);OS=(Get-CimInstance Win32_OperatingSystem).Caption}
 HostRuns=$taskRuns
 Audio=[pscustomobject]@{Provenance='Original local synthesis, provisional. No external assets.';CapturedMixer='Unity AudioRenderer, stereo48000; real arena/avatars, controlled typed facts, NOT a full battle.';Video=Get-Content -LiteralPath (Join-Path $taskDocs 'Video-final-20261021-audio/media.json') -Raw|ConvertFrom-Json;Budget='24 desktop/12 mobile pooled one-shots +2 music +1 ambience. Mobile-device performance NOT validated.'}
 AbsentHistoricalDependencies=@(foreach($taskPath in $taskMissing){[pscustomobject]@{Path=$taskPath;Exists=Test-Path -LiteralPath (Join-Path $taskRoot $taskPath)}})
 Scope='Current evidence only. No historical Docs restored, no replacement golden, no build bypass. Guard process memory is not audio-only memory. No FPS/P95/native audio CPU/latency/human intelligibility/device certification.'
}
$taskReport|ConvertTo-Json -Depth 12|Set-Content -LiteralPath (Join-Path $taskOut 'metrics.json') -Encoding utf8
Write-Output "Delivery manifest: $taskOut"
