param()
$ErrorActionPreference='Stop'
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureArchives=@('Meshy_AI_assets_20261012_223032.zip','Meshy_AI_assets_20261012_223125.zip','Meshy_AI_assets_20261012_223259.zip','Meshy_AI_assets_20261012_223308.zip')
if(Test-Path -LiteralPath $creatureSource){throw 'Never overwrite an existing source workspace.'}
if((Get-PSDrive C).Free -lt 10GB){throw 'Keep the standard 10GiB reserve for this task.'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
New-Item -ItemType Directory -Path (Join-Path $creatureSource 'Archives'),(Join-Path $creatureSource 'Raw') | Out-Null
$creatureRecords=[Collections.Generic.List[object]]::new()
foreach($creatureName in $creatureArchives){
    $creatureOriginal=Join-Path 'C:/Users/Usuario/Downloads' $creatureName
    $creatureCopy=Join-Path $creatureSource "Archives/$creatureName"
    Copy-Item -LiteralPath $creatureOriginal -Destination $creatureCopy
    $creatureDigest=(Get-FileHash -LiteralPath $creatureOriginal).Hash
    if((Get-FileHash -LiteralPath $creatureCopy).Hash -ne $creatureDigest){throw 'Archive copy integrity mismatch.'}
    $creatureRoot=[IO.Path]::GetFullPath((Join-Path $creatureSource ('Raw/'+[IO.Path]::GetFileNameWithoutExtension($creatureName))))
    New-Item -ItemType Directory -Path $creatureRoot | Out-Null
    $creatureZip=[IO.Compression.ZipFile]::OpenRead($creatureCopy)
    try {
        if(($creatureZip.Entries|Measure-Object Length -Sum).Sum -gt 1GB){throw 'Unexpected expanded archive budget.'}
        foreach($creatureEntry in $creatureZip.Entries){
            $creatureTarget=[IO.Path]::GetFullPath((Join-Path $creatureRoot $creatureEntry.FullName))
            if(-not $creatureTarget.StartsWith($creatureRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Archive path escapes its explicit destination.'}
            if($creatureEntry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $creatureTarget -Force | Out-Null;continue}
            if([IO.Path]::GetExtension($creatureTarget) -notin @('.fbx','.png')){throw 'Unexpected archive payload type.'}
            if(Test-Path -LiteralPath $creatureTarget){throw 'Duplicate archive destination.'}
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($creatureTarget)) -Force | Out-Null
            [IO.Compression.ZipFileExtensions]::ExtractToFile($creatureEntry,$creatureTarget,$false)
        }
    } finally {$creatureZip.Dispose()}
    $creatureRecords.Add([pscustomobject]@{Source=$creatureOriginal;Copy=$creatureCopy;Sha256=$creatureDigest;Extracted=$creatureRoot})
}
$creatureRecords|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $creatureSource 'source-receipts.json') -Encoding utf8
$creatureRecords|ConvertTo-Json -Depth 4
