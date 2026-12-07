param([switch]$Begin)
$ErrorActionPreference='Stop'
$impactRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Set-Location -LiteralPath $impactRoot
$impactFolder=Join-Path $impactRoot 'Docs/0.116.0/Preservation'
$impactBaseline=Join-Path $impactFolder 'before.json'
$impactEditable=@('Assets/Scripts/CombatPresentation/CombatPresentationController.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Events.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Particles.cs','Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs','Assets/Scripts/CombatPresentation/CombatFxProfile.cs','Assets/Scripts/ExpeditionArenaView.cs','Assets/Scripts/GachaUI.cs','Assets/Editor/InfiniteGachaBuild.cs','Assets/Editor/CombatPresentation/CombatFxProfileEditor.cs','ProjectSettings/ProjectSettings.asset')
if($Begin){
    if(Test-Path -LiteralPath $impactBaseline){throw 'Current-state baseline already exists; never overwrite it.'}
    New-Item -ItemType Directory -Path $impactFolder | Out-Null
    foreach($impactPath in $impactEditable){
        $impactCopy=Join-Path $impactFolder ('Originals/'+$impactPath)
        New-Item -ItemType Directory -Path (Split-Path $impactCopy) -Force | Out-Null
        Copy-Item -LiteralPath $impactPath -Destination $impactCopy
    }
    $impactPaths=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($impactDirectory in @('Assets/Scripts','Assets/Art','Assets/Materials/Characters','Tools/Blender','Tools/URP')){
        if(-not(Test-Path -LiteralPath $impactDirectory)){continue}
        Get-ChildItem -LiteralPath $impactDirectory -Recurse -File | ForEach-Object {
            $impactRelative=$_.FullName.Substring($impactRoot.Length+1).Replace('\','/')
            if($impactRelative -notin $impactEditable){[void]$impactPaths.Add($_.FullName)}
        }
    }
    foreach($impactPath in @('Assets/Resources/ManhwaCharacter.shader','Assets/Resources/CombatPresentation/Profile.asset','Assets/Resources/CombatPresentation/Particles.mat','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json')){
        if(Test-Path -LiteralPath $impactPath){[void]$impactPaths.Add([IO.Path]::GetFullPath($impactPath))}
    }
    @(foreach($impactPath in $impactPaths){[pscustomobject]@{Path=$impactPath;SHA256=(Get-FileHash -LiteralPath $impactPath).Hash}}) | ConvertTo-Json -Compress | Set-Content -LiteralPath $impactBaseline -Encoding utf8
    Write-Output "Current-state preservation: $($impactPaths.Count) hashes; ten small editable-file snapshots. No historical Docs restored."
    return
}
$impactChanges=@(foreach($impactEntry in (Get-Content -LiteralPath $impactBaseline -Raw|ConvertFrom-Json)){
    $impactActual=if(Test-Path -LiteralPath $impactEntry.Path){(Get-FileHash -LiteralPath $impactEntry.Path).Hash}else{$null}
    if($impactActual -ne $impactEntry.SHA256){[pscustomobject]@{Path=$impactEntry.Path;Before=$impactEntry.SHA256;After=$impactActual}}
})
$impactResult=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=@(Get-Content -LiteralPath $impactBaseline -Raw|ConvertFrom-Json).Count;Changed=$impactChanges;Scope='Current inventoried non-edited scripts/protected art/tools/materials plus existing personal saves and FX resources. Not a whole-disk audit.'}
$impactOutput=Join-Path $impactFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'.json')
if(Test-Path -LiteralPath $impactOutput){throw 'Audit evidence exists.'}
$impactResult|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $impactOutput -Encoding utf8
$impactResult|Format-List
if($impactChanges.Count){throw 'Preservation mismatch; inspect without overwriting anyone else.'}
