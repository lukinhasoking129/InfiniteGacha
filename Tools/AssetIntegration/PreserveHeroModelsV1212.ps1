param([ValidateSet('Before','After')][string]$Phase='Before')
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskDir=Join-Path $taskRoot 'Docs/0.121.2/Preservation'
$taskAllowed=@('Assets/Scripts/Visuals/ModularCharacterDefinition.cs','Assets/Scripts/Visuals/ModularCharacterView.cs','Assets/Scripts/Visuals/CharacterVisualProfile.cs','Assets/Scripts/ModularSkinnedAttachments.cs','Assets/Scripts/ModularWardrobeCatalog.cs','Assets/Scripts/ModularHeroContracts.cs','Assets/Scripts/ModularHeroContractRules.cs','Assets/Scripts/ModularCharacterView.HeroModules.cs','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset','Assets/Resources/VisualDefinitions/ManhwaSlice.asset')
$taskAllowed+=@('Assets/Scripts/HeroPreviewPanel.cs','Assets/Scripts/HeroDetailsView.Sections.cs')
$taskAllowed+=@('Docs/Decisions.md','Docs/Licenses.md')
if($Phase -eq 'Before'){
 if(Test-Path -LiteralPath $taskDir){throw 'New snapshot required'}
 New-Item -ItemType Directory -Path $taskDir|Out-Null
 $taskPaths=@((Get-Content -Raw -LiteralPath (Join-Path $taskRoot 'Docs/0.121.1/Preservation/before.json')|ConvertFrom-Json)|ForEach-Object {$_.Path})+@($taskAllowed|ForEach-Object {Join-Path $taskRoot $_})
 $taskInventory=@(foreach($taskPath in ($taskPaths|Sort-Object -Unique)){[pscustomobject]@{Path=$taskPath;SHA256=(Get-FileHash -LiteralPath $taskPath).Hash}})
 foreach($taskRelative in $taskAllowed){$taskCopy=Join-Path "$taskDir/Originals" $taskRelative;New-Item -ItemType Directory -Path (Split-Path -Parent $taskCopy) -Force|Out-Null;Copy-Item -LiteralPath (Join-Path $taskRoot $taskRelative) -Destination $taskCopy}
 $taskInventory|ConvertTo-Json -Depth 4|Set-Content -LiteralPath "$taskDir/before.json" -Encoding utf8
 "Current state preserved: $($taskInventory.Count) paths."
}else{
 $taskReceipt=Join-Path $taskDir ('after-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
 if(Test-Path -LiteralPath $taskReceipt){throw 'New receipt required'}
 $taskBefore=Get-Content -Raw -LiteralPath "$taskDir/before.json"|ConvertFrom-Json
 $taskPermitted=@($taskAllowed|ForEach-Object {[IO.Path]::GetFullPath((Join-Path $taskRoot $_))})
 $taskChanges=@(foreach($taskEntry in $taskBefore){$taskActual=if(Test-Path -LiteralPath $taskEntry.Path){(Get-FileHash -LiteralPath $taskEntry.Path).Hash}else{$null};if($taskActual -ne $taskEntry.SHA256){[pscustomobject]@{Path=$taskEntry.Path;Before=$taskEntry.SHA256;After=$taskActual;Allowed=$taskPermitted -contains [IO.Path]::GetFullPath($taskEntry.Path)}}})
 [pscustomobject]@{Inventoried=$taskBefore.Count;Changes=$taskChanges;Unexpected=@($taskChanges|Where-Object {-not $_.Allowed});Scope='Current files preserved; only listed runtime/data/version files may change. Only three previously authorized protected scripts, no Art/Tools-Blender/shader/master edits.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $taskReceipt -Encoding utf8
 if(@($taskChanges|Where-Object {-not $_.Allowed}).Count){throw 'Unexpected changes: inspect, never reset.'}
 "PASS preservation, changes=$($taskChanges.Count), unexpected=0"
}
