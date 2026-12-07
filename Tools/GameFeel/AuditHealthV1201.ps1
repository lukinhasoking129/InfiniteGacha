param([switch]$Begin)
$ErrorActionPreference='Stop'
$refineRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$refineFolder=Join-Path $refineRoot 'Docs/0.120.1/Preservation'
$refineBefore=Join-Path $refineFolder 'before.json'
$refineAllowed=@('Assets/Scripts/CombatHudView.cs','Assets/Scripts/CombatHudView.Layout.cs','Assets/Scripts/CombatHudView.Health.cs','Assets/Scripts/ExpeditionArenaView.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.NumberLayout.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Events.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Observer.cs','Assets/Scripts/CombatPresentation/CombatHealthReadout.cs','Assets/Scripts/CombatPresentation/CombatHealthLossState.cs','Assets/Scripts/CombatPresentation/CombatHealthLossGraphic.cs','Assets/Scripts/GachaUI.cs','Assets/Resources/Localization/pt-BR.json','Assets/Resources/Localization/en.json')
# Explicit scope addition: same controller's post-pose layout call, no new global.
$refineAllowed+='Assets/Scripts/CombatPresentation/CombatPresentationController.cs'
if($Begin){
 if(Test-Path -LiteralPath $refineBefore){throw 'Reference exists; never overwrite'}
 New-Item -ItemType Directory -Path $refineFolder | Out-Null
 foreach($refineRelative in $refineAllowed){$refineFile=Join-Path $refineRoot $refineRelative;if(Test-Path -LiteralPath $refineFile){$refineCopy=Join-Path $refineFolder ('Originals/'+$refineRelative);New-Item -ItemType Directory -Path (Split-Path $refineCopy) -Force|Out-Null;Copy-Item -LiteralPath $refineFile -Destination $refineCopy}}
 $refineFiles=[Collections.Generic.List[string]]::new()
 foreach($refineDir in @('Assets/Scripts','Assets/Art','Assets/Resources','Assets/Materials/Characters','Assets/Audio','Tools/Blender','Tools/URP')){if(Test-Path -LiteralPath (Join-Path $refineRoot $refineDir)){Get-ChildItem -LiteralPath (Join-Path $refineRoot $refineDir) -Recurse -File|ForEach-Object {$refineFiles.Add($_.FullName)}}}
 foreach($refineFile in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',(Join-Path $refineRoot 'Docs/Source/Mecanicas_a_gerar.docx'))){if(Test-Path -LiteralPath $refineFile){$refineFiles.Add($refineFile)}}
 @(foreach($refineFile in $refineFiles){[pscustomobject]@{Path=$refineFile;SHA256=(Get-FileHash -LiteralPath $refineFile).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath $refineBefore -Encoding utf8
 Write-Output ('Current reference: '+$refineFiles.Count+' hashes; no historical Docs restored');return
}
$refineAllowedFull=@($refineAllowed|ForEach-Object {[IO.Path]::GetFullPath((Join-Path $refineRoot $_))})
$refineEntries=@(Get-Content -LiteralPath $refineBefore -Raw|ConvertFrom-Json)
$refineChanged=@(foreach($refineEntry in $refineEntries){$refineActual=if(Test-Path -LiteralPath $refineEntry.Path){(Get-FileHash -LiteralPath $refineEntry.Path).Hash}else{$null};if($refineActual -ne $refineEntry.SHA256){[pscustomobject]@{Path=$refineEntry.Path;Before=$refineEntry.SHA256;After=$refineActual}}})
$refineReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$refineEntries.Count;FeatureEdits=@($refineChanged|Where-Object {$_.Path -in $refineAllowedFull});Unexpected=@($refineChanged|Where-Object {$_.Path -notin $refineAllowedFull});Scope='Current inventoried scripts, protected assets/tools, resources/audio, mechanics DOCX and personal saves; not whole disk. New sources reported in release notes.'}
$refineReport|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $refineFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'.json')) -Encoding utf8
$refineReport|Format-List
if($refineReport.Unexpected.Count){throw 'Unexpected change; investigate, never reset other work'}
