param([switch]$Begin)
$ErrorActionPreference='Stop'
$weaponRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$weaponFolder=Join-Path $weaponRoot 'Docs/0.117.0/Preservation'
$weaponBaseline=Join-Path $weaponFolder 'before.json'
$weaponEditable=@('Assets/Scripts/CombatPresentation/CombatPresentationController.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Events.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Observer.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Particles.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs','Assets/Scripts/ExpeditionArenaView.cs','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset')
if($Begin){
    if(Test-Path -LiteralPath $weaponBaseline){throw 'Current baseline exists; do not overwrite.'}
    New-Item -ItemType Directory -Path $weaponFolder | Out-Null
    foreach($weaponPath in $weaponEditable){$weaponCopy=Join-Path $weaponFolder ('Originals/'+$weaponPath);New-Item -ItemType Directory -Path (Split-Path $weaponCopy) -Force|Out-Null;Copy-Item -LiteralPath (Join-Path $weaponRoot $weaponPath) -Destination $weaponCopy}
    $weaponFiles=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($weaponDir in @('Assets/Scripts','Assets/Art','Assets/Resources','Assets/Materials/Characters','Tools/Blender','Tools/URP')){
        if(-not(Test-Path -LiteralPath (Join-Path $weaponRoot $weaponDir))){continue}
        Get-ChildItem -LiteralPath (Join-Path $weaponRoot $weaponDir) -Recurse -File|ForEach-Object {
            $weaponRelative=$_.FullName.Substring($weaponRoot.Length+1).Replace('\','/')
            if($weaponRelative -notin $weaponEditable){[void]$weaponFiles.Add($_.FullName)}
        }
    }
    foreach($weaponSave in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json','Docs/Source/Mecanicas_a_gerar.docx')){
        $weaponFull=if([IO.Path]::IsPathRooted($weaponSave)){$weaponSave}else{Join-Path $weaponRoot $weaponSave};if(Test-Path -LiteralPath $weaponFull){[void]$weaponFiles.Add([IO.Path]::GetFullPath($weaponFull))}
    }
    @(foreach($weaponFile in $weaponFiles){[pscustomobject]@{Path=$weaponFile;SHA256=(Get-FileHash -LiteralPath $weaponFile).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath $weaponBaseline -Encoding utf8
    Write-Output "Current preservation baseline: $($weaponFiles.Count) hashes. No historical Docs restored.";return
}
$weaponEntries=@(Get-Content -LiteralPath $weaponBaseline -Raw|ConvertFrom-Json)
$weaponChanges=@(foreach($weaponEntry in $weaponEntries){$weaponActual=if(Test-Path -LiteralPath $weaponEntry.Path){(Get-FileHash -LiteralPath $weaponEntry.Path).Hash}else{$null};if($weaponActual -ne $weaponEntry.SHA256){[pscustomobject]@{Path=$weaponEntry.Path;Before=$weaponEntry.SHA256;After=$weaponActual}}})
$weaponReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$weaponEntries.Count;Changed=$weaponChanges;Scope='Current inventoried scripts, protected art/tools, Resources/models/materials, mechanics DOCX and existing personal saves; not a whole-disk audit.'}
$weaponOutput=Join-Path $weaponFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'.json');if(Test-Path -LiteralPath $weaponOutput){throw 'Receipt exists'}
$weaponReport|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $weaponOutput -Encoding utf8;$weaponReport|Format-List
if($weaponChanges.Count){throw 'Preservation mismatch; inspect without overwriting.'}
