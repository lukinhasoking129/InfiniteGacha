param([switch]$Begin)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskFolder=Join-Path $taskRoot 'Docs/0.115.1/Preservation'
$taskBefore=Join-Path $taskFolder 'before.json'
if($Begin){
    if(Test-Path -LiteralPath $taskBefore){throw 'Preservation baseline already exists.'}
    New-Item -ItemType Directory -Path $taskFolder -Force | Out-Null
    $taskPaths=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($taskEntry in (Get-Content -LiteralPath (Join-Path $taskRoot 'Docs/0.115.0/Preservation/before.json') -Raw | ConvertFrom-Json)){
        [void]$taskPaths.Add($taskEntry.Path)
    }
    foreach($taskDirectory in @('Assets/Resources/TenWeaponsMeshyV115','Vendor/MeshyTenWeaponsV115')){
        Get-ChildItem -LiteralPath (Join-Path $taskRoot $taskDirectory) -Recurse -File | ForEach-Object {[void]$taskPaths.Add($_.FullName)}
    }
    $taskRows=@(foreach($taskPath in $taskPaths){[pscustomobject]@{Path=$taskPath;SHA256=(Get-FileHash -LiteralPath $taskPath).Hash}})
    $taskRows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $taskBefore -Encoding utf8
    foreach($taskFile in @('Assets/Scripts/MeshyWeaponSocket.cs','Assets/Scripts/MeshyWeaponPresentation.cs','Assets/Scripts/GachaUI.cs','Assets/Editor/InfiniteGachaBuild.cs','ProjectSettings/ProjectSettings.asset','README.md')){
        $taskCopy=Join-Path $taskFolder ('Originals/'+$taskFile)
        New-Item -ItemType Directory -Path (Split-Path $taskCopy) -Force | Out-Null
        Copy-Item -LiteralPath (Join-Path $taskRoot $taskFile) -Destination $taskCopy
    }
    Write-Output "Preserved $($taskRows.Count) hashes and six edited-file snapshots."
    return
}
$taskOutput=Join-Path $taskFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite an audit.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskRows=@(foreach($taskEntry in (Get-Content -LiteralPath $taskBefore -Raw | ConvertFrom-Json)){
    $taskActual=if(Test-Path -LiteralPath $taskEntry.Path){(Get-FileHash -LiteralPath $taskEntry.Path).Hash}else{$null}
    [pscustomobject]@{Path=$taskEntry.Path;Before=$taskEntry.SHA256;After=$taskActual;Unchanged=($taskActual -eq $taskEntry.SHA256)}
})
$taskRows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $taskOutput 'hashes.json') -Encoding utf8
$taskSummary=[pscustomobject]@{Checked=$taskRows.Count;Unchanged=@($taskRows|Where-Object Unchanged).Count;Changed=@($taskRows|Where-Object {-not $_.Unchanged}).Count;Scope='Prior inventoried protected/rules/saves plus all V115 native assets and canonical packages; not the whole disk.'}
$taskSummary | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $taskOutput 'result.json') -Encoding utf8
$taskSummary | Format-List
if($taskSummary.Changed){throw 'Preservation mismatch.'}
