param()
$ErrorActionPreference='Stop'
$renderRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$renderBaseline=Get-Content -LiteralPath (Join-Path $renderRoot 'Docs/0.105.0/Preservation/before.json') -Raw | ConvertFrom-Json
$renderProtected='^Assets/(Art/|Scripts/Visuals/|Resources/ManhwaCharacter[.]shader$|Materials/Characters/|Resources/(EnvironmentMeshyV103|EquipmentMeshyV104)/)|^Tools/(Blender|URP)/|^Vendor/'
$renderCompared=[Collections.Generic.List[object]]::new()
foreach($renderFile in $renderBaseline.Files){
    $renderPath=[IO.Path]::GetFullPath($renderFile.Path)
    if(-not $renderPath.StartsWith($renderRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Baseline path outside project.'}
    $renderRelative=$renderPath.Substring($renderRoot.Length+1).Replace('\','/')
    $renderPresent=Test-Path -LiteralPath $renderPath
    $renderHash=if($renderPresent){(Get-FileHash -LiteralPath $renderPath).Hash}else{$null}
    $renderCompared.Add([pscustomobject]@{Path=$renderRelative;ProtectedOrCanonical=($renderRelative -match $renderProtected);Present=$renderPresent;Unchanged=($renderHash -eq $renderFile.Hash);Before=$renderFile.Hash;After=$renderHash})
}
$renderSaves=@(foreach($renderFile in $renderBaseline.Personal){
    $renderPresent=Test-Path -LiteralPath $renderFile.Path
    $renderHash=if($renderPresent){(Get-FileHash -LiteralPath $renderFile.Path).Hash}else{$null}
    [pscustomobject]@{Path=$renderFile.Path;Present=$renderPresent;Unchanged=($renderHash -eq $renderFile.Hash);Before=$renderFile.Hash;After=$renderHash}
})
$renderViolations=@($renderCompared|Where-Object {$_.ProtectedOrCanonical -and -not $_.Unchanged})
$renderReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Personal=$renderSaves;ProtectedCompared=@($renderCompared|Where-Object ProtectedOrCanonical).Count;ProtectedViolations=$renderViolations;AuthorizedRenderingDiffs=@($renderCompared|Where-Object {-not $_.ProtectedOrCanonical -and -not $_.Unchanged});Files=@($renderCompared);Scope='Current baseline only; not retroactive certification of earlier tasks.'}
$renderReport|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $renderRoot 'Docs/0.105.0/Preservation/final.json') -Encoding utf8
[pscustomobject]@{SavesUnchanged=(@($renderSaves|Where-Object {-not $_.Unchanged}).Count -eq 0);ProtectedCompared=$renderReport.ProtectedCompared;ProtectedViolations=$renderViolations.Count;AuthorizedRenderingDiffs=$renderReport.AuthorizedRenderingDiffs.Count}|ConvertTo-Json
if($renderViolations.Count -gt 0 -or @($renderSaves|Where-Object {-not $_.Unchanged}).Count -gt 0){throw 'Preservation mismatch; inspect final.json. Do not restore personal data automatically.'}
