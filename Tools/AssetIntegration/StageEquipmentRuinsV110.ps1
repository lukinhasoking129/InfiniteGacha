param()
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$equipmentRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.110.0'
$equipmentArchive='C:/Users/Usuario/Downloads/Meshy_AI_assets_20261014_141257.zip'
$equipmentExpected='AB2CF0B44350B87AF599836028E7A106A36EF16FCED2056622422D31A0D130CC'
if(Test-Path -LiteralPath $equipmentRoot){throw 'New source destination already exists; never overwrite.'}
if((Get-FileHash -LiteralPath $equipmentArchive).Hash -ne $equipmentExpected){throw 'Authorized archive changed.'}
$equipmentZip=[IO.Compression.ZipFile]::OpenRead($equipmentArchive)
try {
    $equipmentExpanded=0L
    $equipmentNames=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($equipmentEntry in $equipmentZip.Entries){
        if($equipmentEntry.FullName -match '(^|[/\\])\.\.([/\\]|$)|^[A-Za-z]:|^[/\\]' -or -not $equipmentNames.Add($equipmentEntry.FullName)){throw 'Unsafe or duplicate ZIP path.'}
        if(($equipmentEntry.ExternalAttributes -shr 16 -band 0xF000) -eq 0xA000){throw 'ZIP symlink is not allowed.'}
        if($equipmentEntry.FullName.EndsWith('/')){continue}
        if([IO.Path]::GetExtension($equipmentEntry.FullName) -notin '.fbx','.png'){throw 'Unexpected executable or unsupported ZIP payload.'}
        $equipmentExpanded+=$equipmentEntry.Length
    }
    $equipmentRequired=$equipmentExpanded+(Get-Item -LiteralPath $equipmentArchive).Length
    if($equipmentExpanded -gt 512MB -or (Get-PSDrive C).Free-$equipmentRequired -lt 10GB){throw 'Disk reserve would be breached.'}
    New-Item -ItemType Directory -Path (Join-Path $equipmentRoot 'Archives'),(Join-Path $equipmentRoot 'Raw')|Out-Null
    $equipmentCopy=Join-Path $equipmentRoot ('Archives/'+[IO.Path]::GetFileName($equipmentArchive))
    Copy-Item -LiteralPath $equipmentArchive -Destination $equipmentCopy
    if((Get-FileHash -LiteralPath $equipmentCopy).Hash -ne $equipmentExpected){throw 'Archive copy verification failed.'}
    $equipmentRaw=[IO.Path]::GetFullPath((Join-Path $equipmentRoot 'Raw'))
    foreach($equipmentEntry in $equipmentZip.Entries){
        $equipmentTarget=[IO.Path]::GetFullPath((Join-Path $equipmentRaw $equipmentEntry.FullName))
        if(-not $equipmentTarget.StartsWith($equipmentRaw+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Extraction target escaped the authorized directory.'}
        if($equipmentEntry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $equipmentTarget -Force|Out-Null;continue}
        if(Test-Path -LiteralPath $equipmentTarget){throw 'Never overwrite an extracted payload.'}
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($equipmentTarget)) -Force|Out-Null
        [IO.Compression.ZipFileExtensions]::ExtractToFile($equipmentEntry,$equipmentTarget,$false)
    }
} finally {$equipmentZip.Dispose()}
$equipmentInventory=@(Get-ChildItem -LiteralPath (Join-Path $equipmentRoot 'Raw') -Recurse -File|ForEach-Object {
    [pscustomobject]@{Path=$_.FullName;Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}
})
if($equipmentInventory.Count -ne 24 -or @($equipmentInventory|Where-Object Path -Like '*.fbx').Count -ne 8){throw 'Archive inventory differs from inspected source.'}
$equipmentReferences=@('Concept/Weapons/short sword.png','Concept/Weapons/long sword.png','Concept/Weapons/mosquete.png','Concept/World/Ruins/Pillar.png')
$equipmentReferenceRows=@(foreach($equipmentReference in $equipmentReferences){
    $equipmentPath=Join-Path 'C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha' $equipmentReference
    [pscustomobject]@{Path=$equipmentPath;SHA256=(Get-FileHash -LiteralPath $equipmentPath).Hash;Use='Private comparison only; not copied into Assets/build.'}
})
[pscustomobject]@{Source=$equipmentArchive;Copy=$equipmentCopy;SHA256=$equipmentExpected;ExpandedBytes=$equipmentExpanded;RawFiles=24;FBX=8;References=$equipmentReferenceRows;License='LicenseRef-Meshy-Pro';LicenseEvidence='User supplied assets and stated Meshy Pro rights; account/source rights not independently audited.';Scope='Authorized local production only. No project admission or Unity launch.';BlenderExecuted=$false;Mapping='Pending geometric inspection, do not infer from promotional file names.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $equipmentRoot 'source-receipts.json') -Encoding utf8NoBOM
$equipmentInventory|ConvertTo-Json -Depth 3|Set-Content -LiteralPath (Join-Path $equipmentRoot 'raw-inventory.json') -Encoding utf8NoBOM
Write-Output "Copied and verified archive and 24 source files: $equipmentRoot"
