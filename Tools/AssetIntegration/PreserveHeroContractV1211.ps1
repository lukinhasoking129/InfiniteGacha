param([ValidateSet('Before','After')][string]$Phase='Before')
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskDir=Join-Path $taskRoot 'Docs/0.121.1/Preservation'
$taskAllowed=@('Assets/Scripts/Visuals/ModularCharacterDefinition.cs','Assets/Scripts/Visuals/ModularCharacterView.cs','Assets/Scripts/Visuals/CharacterVisualProfile.cs','Assets/Scripts/ModularSkinnedAttachments.cs','Assets/Scripts/ModularWardrobeCatalog.cs','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset')
if($Phase -eq 'Before'){
 if(Test-Path -LiteralPath $taskDir){throw 'New snapshot destination required.'}
 New-Item -ItemType Directory -Path $taskDir | Out-Null
 $taskExisting=@(Get-Content -Raw -LiteralPath (Join-Path $taskRoot 'Docs/0.121.0/Preservation/before.json')|ConvertFrom-Json)
 $taskPaths=@($taskExisting|ForEach-Object {$_.Path})+@($taskAllowed|ForEach-Object {Join-Path $taskRoot $_})
 $taskManifest=@(foreach($taskPath in ($taskPaths|Sort-Object -Unique)){[pscustomobject]@{Path=$taskPath;SHA256=(Get-FileHash -LiteralPath $taskPath).Hash}})
 foreach($taskRelative in $taskAllowed){
  $taskCopy=Join-Path "$taskDir/Originals" $taskRelative
  New-Item -ItemType Directory -Path (Split-Path -Parent $taskCopy) -Force | Out-Null
  Copy-Item -LiteralPath (Join-Path $taskRoot $taskRelative) -Destination $taskCopy
 }
 $taskManifest|ConvertTo-Json -Depth 3|Set-Content -LiteralPath "$taskDir/before.json" -Encoding utf8
 'Before snapshot saved; no originals changed.'
}else{
 $taskReceipt=Join-Path $taskDir ('after-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
 if(Test-Path -LiteralPath $taskReceipt){throw 'New receipt required.'}
 $taskBefore=@(Get-Content -Raw -LiteralPath "$taskDir/before.json"|ConvertFrom-Json)
 $taskAllowedFull=@($taskAllowed|ForEach-Object {[IO.Path]::GetFullPath((Join-Path $taskRoot $_))})
 $taskChanges=@(foreach($taskEntry in $taskBefore){
  $taskActual=if(Test-Path -LiteralPath $taskEntry.Path){(Get-FileHash -LiteralPath $taskEntry.Path).Hash}else{$null}
  if($taskActual -ne $taskEntry.SHA256){[pscustomobject]@{Path=$taskEntry.Path;Before=$taskEntry.SHA256;After=$taskActual;Allowed=$taskAllowedFull -contains [IO.Path]::GetFullPath($taskEntry.Path)}}
 })
 $taskSourceRoot=[IO.Path]::GetFullPath((Join-Path $taskRoot '../AssetSources/Meshy-v0.121.0'))
 $taskSourceCount=0
 $taskSourceChanges=@(foreach($taskManifest in @('raw-inventory.json','Rigs-r01/inventory.json')){
  foreach($taskSource in @(Get-Content -Raw -LiteralPath (Join-Path $taskSourceRoot $taskManifest)|ConvertFrom-Json)){
   $taskSourceCount++;if((Get-FileHash -LiteralPath $taskSource.Path).Hash -ne $taskSource.SHA256){$taskSource.Path}
  }
 })
 $taskArchives=@(foreach($taskSpec in @(
  @('Pacote Roupas.zip','35A3560B3CD8E46D0099FD32E07BFE405911DFBDD55A5F7B1601C619FB469515'),
  @('Pacote heroi.zip','3438C871D94DBF3718730061F200B7842FB3249D2AE695BB2B4A11FE53F0AA9A'),
  @('Meshy_AI_assets_20261022_174344.zip','36FDF8BA8D09C6FFCD3D4B90D4D4765E83A56C19420080C2D60E4BBE819DC4C5'))){
  [pscustomobject]@{Name=$taskSpec[0];SHA256=(Get-FileHash -LiteralPath (Join-Path 'C:/Users/Usuario/Downloads' $taskSpec[0])).Hash;Expected=$taskSpec[1]}
 })
 [pscustomobject]@{Inventoried=$taskBefore.Count;Changes=$taskChanges;Unexpected=@($taskChanges|Where-Object {-not $_.Allowed});SourceCount=$taskSourceCount;SourceChanges=$taskSourceChanges;Archives=$taskArchives;Scope='Current snapshot, seven explicitly scoped runtime/version files may change. Three and only three protected scripts authorized by owner. New files not part of this inventory. No historical Docs restored.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $taskReceipt -Encoding utf8
 if(@($taskChanges|Where-Object {-not $_.Allowed}).Count -or $taskSourceChanges.Count -or @($taskArchives|Where-Object {$_.SHA256 -ne $_.Expected}).Count){throw 'Unexpected changes; inspect without resetting user files.'}
 "Preservation verified; authorized changes=$($taskChanges.Count), unexpected=0, sources=$taskSourceCount, archives=3."
}
