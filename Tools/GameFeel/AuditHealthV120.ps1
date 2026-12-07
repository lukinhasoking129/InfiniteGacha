param([switch]$Begin)
$ErrorActionPreference='Stop'
$healthRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$healthFolder=Join-Path $healthRoot 'Docs/0.120.0/Preservation'
$healthBaseline=Join-Path $healthFolder 'before.json'
$healthEditable=@('Assets/Scripts/CombatHudView.cs','Assets/Scripts/CombatHudView.Layout.cs','Assets/Scripts/ExpeditionArenaView.cs','Assets/Scripts/ExpeditionController.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Events.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Observe.cs','Assets/Scripts/GachaUI.cs')
if($Begin){
 if(Test-Path -LiteralPath $healthBaseline){throw 'Never overwrite a preservation reference'}
 New-Item -ItemType Directory -Path $healthFolder|Out-Null
 foreach($healthPath in $healthEditable){if(Test-Path -LiteralPath (Join-Path $healthRoot $healthPath)){$healthCopy=Join-Path $healthFolder ('Originals/'+$healthPath);New-Item -ItemType Directory -Path (Split-Path $healthCopy) -Force|Out-Null;Copy-Item -LiteralPath (Join-Path $healthRoot $healthPath) -Destination $healthCopy}}
 $healthFiles=[Collections.Generic.List[string]]::new()
 foreach($healthDir in @('Assets/Scripts','Assets/Art','Assets/Resources','Assets/Materials/Characters','Assets/Audio','Tools/Blender','Tools/URP')){
  if(Test-Path -LiteralPath (Join-Path $healthRoot $healthDir)){Get-ChildItem -LiteralPath (Join-Path $healthRoot $healthDir) -Recurse -File|ForEach-Object {$healthRelative=$_.FullName.Substring($healthRoot.Length+1).Replace('\','/');if($healthRelative -notin $healthEditable){$healthFiles.Add($_.FullName)}}}
 }
 foreach($healthSave in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json','Docs/Source/Mecanicas_a_gerar.docx')){$healthFull=if([IO.Path]::IsPathRooted($healthSave)){$healthSave}else{Join-Path $healthRoot $healthSave};if(Test-Path -LiteralPath $healthFull){$healthFiles.Add([IO.Path]::GetFullPath($healthFull))}}
 @(foreach($healthFile in $healthFiles){[pscustomobject]@{Path=$healthFile;SHA256=(Get-FileHash -LiteralPath $healthFile).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath $healthBaseline -Encoding utf8
 Write-Output "Preservation: $($healthFiles.Count) hashes; existing original sources copied; no historical Docs restored";return
}
$healthEntries=@(Get-Content -LiteralPath $healthBaseline -Raw|ConvertFrom-Json)
$healthChanges=@(foreach($healthEntry in $healthEntries){$healthActual=if(Test-Path -LiteralPath $healthEntry.Path){(Get-FileHash -LiteralPath $healthEntry.Path).Hash}else{$null};if($healthActual -ne $healthEntry.SHA256){[pscustomobject]@{Path=$healthEntry.Path;Before=$healthEntry.SHA256;After=$healthActual}}})
$healthAuthorized=@('Assets/Scripts/CombatPresentation/CombatPresentationController.Observer.cs','Assets/Scripts/ExpeditionArenaView.CombatHud.cs','Assets/Resources/Localization/pt-BR.json','Assets/Resources/Localization/en.json')|ForEach-Object {[IO.Path]::GetFullPath((Join-Path $healthRoot $_))}
$healthExpected=@($healthChanges|Where-Object {$_.Path -in $healthAuthorized})
$healthUnexpected=@($healthChanges|Where-Object {$_.Path -notin $healthAuthorized})
$healthReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$healthEntries.Count;AuthorizedFeatureEdits=$healthExpected;UnexpectedChanges=$healthUnexpected;Scope='Inventoried scripts, protected art/tools, Resources, audio, mechanics document and personal saves; explicitly listed additional HUD/observer/localization edits separated, not silently omitted. Not whole disk.'}
$healthReport|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $healthFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'.json')) -Encoding utf8
$healthReport|Format-List
if($healthUnexpected.Count){throw 'Preservation mismatch'}
