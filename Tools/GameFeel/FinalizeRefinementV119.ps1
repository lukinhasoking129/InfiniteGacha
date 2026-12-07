$ErrorActionPreference='Stop'
$reviewRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$reviewDocs=Join-Path $reviewRoot 'Docs/0.119.0'
$reviewOutput=Join-Path $reviewDocs ('Delivery/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $reviewOutput){throw 'Never overwrite receipts'}
New-Item -ItemType Directory -Path $reviewOutput|Out-Null
$reviewPaths=@('Assets/Scripts/ExpeditionArenaView.PresentationContact.cs','Assets/Scripts/Audio/GameAudioManager.cs','Assets/Scripts/Audio/GameAudioManager.Mix.cs','Assets/Scripts/Audio/GameAudioManager.Layers.cs','Assets/Scripts/Audio/GameAudioLayerLibrary.cs','Assets/Scripts/Audio/GameAudioCatalog.cs','Assets/Scripts/Audio/GameAudioMixPolicy.cs','Assets/Scripts/Audio/GameAudioEventRouter.Contacts.cs','Assets/Scripts/Audio/GameAudioEventRouter.Presentation.cs','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset','Assets/Resources/Audio/GameFeel119Layers.asset','README.md','CHECKLIST.md','Docs/Decisions.md','Docs/Licenses.md','RELEASE_NOTES-v0.119.0.md','Docs/Requests/gamefeel123-pose-signals-v119.md')
$reviewPaths+=@('ContactPolicy','Events','Impacts','ImpactCamera','WeaponMotion')|ForEach-Object{'Assets/Scripts/CombatPresentation/CombatPresentationController.'+$_+'.cs'}
$reviewPaths+='Assets/Scripts/CombatPresentation/CombatPresentationController.cs'
$reviewPaths+='Assets/Audio/GameFeel119.meta'
$reviewPaths+=@('Assets/Editor/Audio/AudioCatalogValidator.cs','Assets/Editor/Audio/AudioCatalogValidator.Layers.cs')
$reviewPaths+=@(Get-ChildItem -LiteralPath (Join-Path $reviewRoot 'Assets/Editor') -File -Filter '*119*.cs'|ForEach-Object{$_.FullName.Substring($reviewRoot.Length+1).Replace('\','/')})
foreach($reviewDirectory in @('Assets/Audio/GameFeel119','Assets/Editor/Audio','Tools/GameFeel')){
 $reviewPaths+=@(Get-ChildItem -LiteralPath (Join-Path $reviewRoot $reviewDirectory) -File|Where-Object{-not $_.Name.EndsWith('.meta') -and ($_.Name -match '119' -or $reviewDirectory -eq 'Assets/Audio/GameFeel119')}|ForEach-Object{$_.FullName.Substring($reviewRoot.Length+1).Replace('\','/')})
}
$reviewPaths+=@(Get-ChildItem -LiteralPath $reviewDocs -File -Filter '*.md'|ForEach-Object{$_.FullName.Substring($reviewRoot.Length+1).Replace('\','/')})
@(foreach($reviewPath in ($reviewPaths|Sort-Object -Unique)){
 $reviewFull=Join-Path $reviewRoot $reviewPath;if(-not(Test-Path -LiteralPath $reviewFull)){throw "Missing $reviewPath"}
 [pscustomobject]@{Path=$reviewPath;Bytes=(Get-Item -LiteralPath $reviewFull).Length;SHA256=(Get-FileHash -LiteralPath $reviewFull).Hash}
 if(-not $reviewPath.EndsWith('.meta') -and (Test-Path -LiteralPath ($reviewFull+'.meta'))){[pscustomobject]@{Path=$reviewPath+'.meta';Bytes=(Get-Item -LiteralPath ($reviewFull+'.meta')).Length;SHA256=(Get-FileHash -LiteralPath ($reviewFull+'.meta')).Hash}}
})|Export-Csv -LiteralPath (Join-Path $reviewOutput 'files.csv') -NoTypeInformation -Encoding utf8
$reviewRuns=@(Get-ChildItem -LiteralPath (Join-Path $reviewDocs 'HostChecks') -Directory|ForEach-Object{
 if(Test-Path -LiteralPath ($_.FullName+'/result.json')){
  $reviewResult=Get-Content -LiteralPath ($_.FullName+'/result.json') -Raw|ConvertFrom-Json
  $reviewSamples=@(Import-Csv -LiteralPath ($_.FullName+'/host.csv'))
  $reviewLog=Join-Path $_.FullName 'unity.log'
  $reviewErrors=if(Test-Path -LiteralPath $reviewLog){@(Select-String -LiteralPath $reviewLog -Pattern '^\S*Exception:|error CS[0-9]+:').Count}else{$null}
  [pscustomobject]@{Run=$_.Name;Method=$reviewResult.Method;ExitCode=$reviewResult.ExitCode;LoggedExceptionOrCompilerLines=$reviewErrors;StopReason=$reviewResult.StopReason;Seconds=$reviewResult.ElapsedSeconds;PeakCommit=($reviewSamples.CommitPercent|Measure-Object -Maximum).Maximum;PeakPrivateMiB=($reviewSamples.UnityPrivateMB|Measure-Object -Maximum).Maximum}
 }
})
$reviewMetrics=[pscustomobject]@{
 Utc=[DateTime]::UtcNow.ToString('o');Branch=(git -C $reviewRoot branch --show-current);Version='0.119.0';SaveFormat=46
 Hardware=[pscustomobject]@{CPU=(Get-CimInstance Win32_Processor).Name;GPU=(Get-CimInstance Win32_VideoController).Name;Driver=(Get-CimInstance Win32_VideoController).DriverVersion;PhysicalGiB=[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB,2);OS=(Get-CimInstance Win32_OperatingSystem).Caption}
 HostRuns=$reviewRuns
 Media=@(Get-ChildItem -LiteralPath $reviewDocs -Recurse -File -Filter media.json|ForEach-Object{Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json})
 MissingHistorical=@(foreach($reviewMissing in @('Docs/0.45.4/golden-baseline.json','Docs/0.71.0/economy-golden.txt','Docs/0.56.0/time-to-floor-golden.txt')){[pscustomobject]@{Path=$reviewMissing;Exists=Test-Path -LiteralPath (Join-Path $reviewRoot $reviewMissing)}})
 Scope='Current119 only; no historical restoration/golden/build bypass. Unity process memory is not audio-only memory. Native arena/mixer controlled-fact A/B, low720p20fps; NOT full battle, FPS/P95, DSP CPU/latency, human hearing or device certification.'
}
$reviewMetrics|ConvertTo-Json -Depth 14|Set-Content -LiteralPath (Join-Path $reviewOutput 'metrics.json') -Encoding utf8
Write-Output "Current delivery manifest/metrics: $reviewOutput"
