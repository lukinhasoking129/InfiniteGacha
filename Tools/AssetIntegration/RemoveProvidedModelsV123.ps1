param([ValidateSet('Plan','ApplyProject','ApplySources','Verify')][string]$Mode='Plan')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$sourceRoot=[IO.Path]::GetFullPath((Join-Path $projectRoot '../AssetSources'))
$evidence=Join-Path $projectRoot 'Docs/0.123.0'
$manifestPath=Join-Path $evidence 'removal-manifest.json'
$projectRelative=@(
    'Vendor/MeshyEnvironmentV103','Vendor/MeshyEnvironmentV1031','Vendor/MeshyWeaponsV104',
    'Vendor/MeshyCreaturesV106','Vendor/MeshyBiomesV107','Vendor/MeshyEquipmentRuinsV110',
    'Vendor/MeshyWeaponsSwampCityV114','Vendor/MeshyTenWeaponsV115',
    'Assets/Resources/EnvironmentMeshyV103','Assets/Resources/EquipmentMeshyV104',
    'Assets/Resources/CreaturesMeshyV106','Assets/Resources/BiomesMeshyV107',
    'Assets/Resources/EquipmentRuinsMeshyV110','Assets/Resources/WeaponsSwampCityMeshyV114',
    'Assets/Resources/TenWeaponsMeshyV115','Assets/Vendor/HeroModulesV1212',
    'Assets/Editor/HeroCandidatesV1211','Assets/AnimationSources/GoblinV113',
    'Assets/Resources/CreatureLodsV122','Docs/0.122.0/SourceGeometry','Docs/0.122.0/Prepared-r01'
)
$sourceRelative=@(
    'Meshy-v0.103.0','Meshy-v0.103.1','Meshy-v0.104.0','Meshy-v0.106.0','Meshy-v0.107.0',
    'Meshy-v0.110.0','Meshy-v0.114.0','Meshy-v0.115.0','Meshy-v0.121.0',
    'AnimationPrototypes/v0.112.0/Goblin','AnimationPrototypes/v0.112.1/Goblin',
    'AnimationPrototypes/v0.112.2/Goblin','AnimationPrototypes/v0.112.3/Goblin',
    'AnimationPrototypes/v0.112.4/Goblin'
)
function Checked-Path([string]$Base,[string]$Relative) {
    $baseFull=[IO.Path]::GetFullPath($Base).TrimEnd('\','/')
    $full=[IO.Path]::GetFullPath((Join-Path $baseFull $Relative))
    if(-not $full.StartsWith($baseFull+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) {
        throw "Target outside its explicit root: $full"
    }
    return $full
}
function Assert-NoLinks([string]$Path) {
    if(-not(Test-Path -LiteralPath $Path)){return}
    $item=Get-Item -LiteralPath $Path -Force
    if($item.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Linked target rejected: $Path"}
    if($item.PSIsContainer) {
        foreach($child in Get-ChildItem -LiteralPath $Path -Recurse -Force) {
            if($child.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Linked descendant rejected: $($child.FullName)"}
        }
    }
}
function Is-RemovedAsset([string]$Path) {
    $full=if([IO.Path]::IsPathRooted($Path)){[IO.Path]::GetFullPath($Path)}else{[IO.Path]::GetFullPath((Join-Path $projectRoot $Path))}
    foreach($relative in $projectRelative) {
        $root=Checked-Path $projectRoot $relative
        if($full.Equals($root,[StringComparison]::OrdinalIgnoreCase) -or
           $full.Equals($root+'.meta',[StringComparison]::OrdinalIgnoreCase) -or
           $full.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){return $true}
    }
    return $false
}
function External-References {
    Push-Location $projectRoot
    try {
        $found=@(& rg -l -F -f (Join-Path $evidence 'removed-guid-patterns.txt') Assets -g '*.asset' -g '*.prefab' -g '*.unity' -g '*.mat' -g '*.controller' -g '*.overrideController' -g '*.meta' -g '*.anim')
        if($LASTEXITCODE -gt 1){throw 'Reference scan failed'}
        return @($found | Where-Object { -not(Is-RemovedAsset $_) })
    } finally { Pop-Location }
}
function Remove-Exact([string]$Base,[string]$Relative) {
    $full=Checked-Path $Base $Relative
    Assert-NoLinks $full
    if(Test-Path -LiteralPath $full){Remove-Item -LiteralPath $full -Recurse -Force}
    $meta=$full+'.meta'
    if(Test-Path -LiteralPath $meta){Assert-NoLinks $meta;Remove-Item -LiteralPath $meta -Force}
    if((Test-Path -LiteralPath $full) -or (Test-Path -LiteralPath $meta)){throw "Removal incomplete: $full"}
}
if($Mode -eq 'Plan') {
    if(Test-Path -LiteralPath $manifestPath){throw 'Manifest already exists; do not overwrite the original inventory.'}
    New-Item -ItemType Directory -Path $evidence -Force | Out-Null
    $targets=[Collections.Generic.List[object]]::new()
    $guids=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($scope in @('project','sources')) {
        $base=if($scope -eq 'project'){$projectRoot}else{$sourceRoot}
        $relatives=if($scope -eq 'project'){$projectRelative}else{$sourceRelative}
        foreach($relative in $relatives) {
            $full=Checked-Path $base $relative
            Assert-NoLinks $full
            $files=if(Test-Path -LiteralPath $full){@(Get-ChildItem -LiteralPath $full -File -Recurse -Force)}else{@()}
            $meta=$full+'.meta'
            if(Test-Path -LiteralPath $meta){$files+=Get-Item -LiteralPath $meta}
            foreach($file in $files) {
                if($scope -eq 'project' -and $full.StartsWith((Join-Path $projectRoot 'Assets')+[IO.Path]::DirectorySeparatorChar) -and $file.Extension -eq '.meta') {
                    $match=[regex]::Match([IO.File]::ReadAllText($file.FullName),'(?m)^guid: ([a-f0-9]{32})\s*$')
                    if($match.Success){[void]$guids.Add($match.Groups[1].Value)}
                }
            }
            $targets.Add([pscustomobject]@{Scope=$scope;Relative=$relative;Path=$full;Files=$files.Count;Bytes=[long](($files|Measure-Object Length -Sum).Sum)})
        }
    }
    $guids | Sort-Object | Set-Content -LiteralPath (Join-Path $evidence 'removed-guids.txt') -Encoding utf8
    $guids | Sort-Object | ForEach-Object {'guid: '+$_} | Set-Content -LiteralPath (Join-Path $evidence 'removed-guid-patterns.txt') -Encoding utf8
    [pscustomobject]@{CreatedUtc=[DateTime]::UtcNow.ToString('o');Project=$projectRoot;SourceWorkspace=$sourceRoot;Targets=@($targets);Guids=$guids.Count;DistinctDesigns=56;OriginalDownloadsAndCheckpoints='preserved'} |
        ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $preserved=[Collections.Generic.List[object]]::new()
    foreach($root in @('Assets/Art','Assets/Scripts','Tools/Blender','Tools/URP','Assets/Materials/Characters')) {
        if(-not(Test-Path -LiteralPath (Join-Path $projectRoot $root))){continue}
        foreach($file in Get-ChildItem -LiteralPath (Join-Path $projectRoot $root) -File -Recurse) {
            if($file.FullName -in @((Join-Path $projectRoot 'Assets/Scripts/GachaUI.cs'),(Join-Path $projectRoot 'Assets/Scripts/MeshyWeaponPresentation.cs'))){continue}
            $preserved.Add([pscustomobject]@{Path=$file.FullName;Sha256=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash})
        }
    }
    $preserved | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $evidence 'preserved-files.json') -Encoding utf8
    $external=@(External-References)
    [pscustomobject]@{Targets=$targets.Count;Files=($targets|Measure-Object Files -Sum).Sum;Bytes=($targets|Measure-Object Bytes -Sum).Sum;RemovedGuids=$guids.Count;ExternalReferences=$external;PreservedFiles=$preserved.Count} |
        ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $evidence 'plan-summary.json') -Encoding utf8
    Get-Content -LiteralPath (Join-Path $evidence 'plan-summary.json')
    return
}
if(-not(Test-Path -LiteralPath $manifestPath)){throw 'Original removal inventory is required.'}
if($Mode -in @('ApplyProject','ApplySources')) {
    if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'An existing Unity/Blender process is active; no files removed.'}
    $external=@(External-References)
    if($external.Count -gt 0){throw ('Clear these asset references before deletion: '+($external -join ', '))}
    $base=if($Mode -eq 'ApplyProject'){$projectRoot}else{$sourceRoot}
    $relatives=if($Mode -eq 'ApplyProject'){$projectRelative}else{$sourceRelative}
    foreach($relative in $relatives){Remove-Exact $base $relative}
    [pscustomobject]@{Mode=$Mode;CompletedUtc=[DateTime]::UtcNow.ToString('o');Targets=$relatives.Count} |
        ConvertTo-Json | Set-Content -LiteralPath (Join-Path $evidence ($Mode+'.json')) -Encoding utf8
    Write-Output "$Mode completed: $($relatives.Count) explicit targets."
    return
}
$remaining=[Collections.Generic.List[string]]::new()
foreach($relative in $projectRelative){$full=Checked-Path $projectRoot $relative;if((Test-Path -LiteralPath $full) -or (Test-Path -LiteralPath ($full+'.meta'))){$remaining.Add($full)}}
foreach($relative in $sourceRelative){$full=Checked-Path $sourceRoot $relative;if(Test-Path -LiteralPath $full){$remaining.Add($full)}}
$changed=[Collections.Generic.List[string]]::new()
foreach($record in (Get-Content -LiteralPath (Join-Path $evidence 'preserved-files.json') -Raw|ConvertFrom-Json)) {
    if(-not(Test-Path -LiteralPath $record.Path) -or (Get-FileHash -LiteralPath $record.Path -Algorithm SHA256).Hash -ne $record.Sha256){$changed.Add($record.Path)}
}
$external=@(External-References)
$kit=[IO.File]::ReadAllText((Join-Path $projectRoot 'Assets/Resources/VisualDefinitions/ManhwaSlice.asset'))
$catalogClear=$kit -match '(?m)^  bodyVariants: \[\]\s*$' -and $kit -match '(?m)^  pieceMaterials: \[\]\s*$' -and $kit -notmatch 'hero1212\.'
$manifest=Get-Content -LiteralPath $manifestPath -Raw|ConvertFrom-Json
$pass=$remaining.Count -eq 0 -and $changed.Count -eq 0 -and $external.Count -eq 0 -and $catalogClear
[pscustomobject]@{Pass=$pass;Scope='Filesystem, serialized references and preservation hashes only; not Unity execution';RemainingTargets=@($remaining);UnexpectedPreservationChanges=@($changed);ExternalReferences=$external;HeroCatalogClear=$catalogClear;InventoriedFiles=($manifest.Targets|Measure-Object Files -Sum).Sum;RemovedBytes=if($remaining.Count -eq 0){($manifest.Targets|Measure-Object Bytes -Sum).Sum}else{$null};VerifiedUtc=[DateTime]::UtcNow.ToString('o')} |
    ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $evidence 'verification.json') -Encoding utf8
Get-Content -LiteralPath (Join-Path $evidence 'verification.json')
if(-not $pass){throw 'Removal verification failed.'}
