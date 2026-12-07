param()
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
$archiveNames=@('RIG do lobo.zip','Pacote Minas.zip','Pacote Lobo.zip','Pacote Planicie.zip','Pacote Floresta.zip')
if(Test-Path -LiteralPath $sourceRoot){throw 'Destino de fontes já existe; não sobrescrever.'}
$sourceFiles=@(foreach($name in $archiveNames){Get-Item -LiteralPath (Join-Path 'C:/Users/Usuario/Downloads' $name)})
$expandedBytes=0L
foreach($file in $sourceFiles){
    $zip=[IO.Compression.ZipFile]::OpenRead($file.FullName)
    try{
        $expandedBytes+=($zip.Entries|Measure-Object Length -Sum).Sum
        foreach($entry in $zip.Entries){
            if($entry.FullName -match '(^|[/\\])\.\.([/\\]|$)|^[A-Za-z]:|^[/\\]'){throw 'Caminho inseguro no ZIP.'}
            if(($entry.ExternalAttributes -shr 16 -band 0xF000) -eq 0xA000){throw 'Link simbólico no ZIP.'}
            if(-not $entry.FullName.EndsWith('/') -and [IO.Path]::GetExtension($entry.FullName) -notin '.fbx','.png'){throw 'Payload inesperado no ZIP.'}
        }
    }finally{$zip.Dispose()}
}
$requiredBytes=($sourceFiles|Measure-Object Length -Sum).Sum+$expandedBytes
if($expandedBytes -gt 1GB -or (Get-PSDrive C).Free-$requiredBytes -lt 10GB){throw 'Orçamento/reserva de disco indisponível.'}
New-Item -ItemType Directory -Path (Join-Path $sourceRoot 'Archives'),(Join-Path $sourceRoot 'Raw')|Out-Null
$receipts=[Collections.Generic.List[object]]::new()
foreach($file in $sourceFiles){
    $digest=(Get-FileHash -LiteralPath $file.FullName).Hash
    $copy=Join-Path $sourceRoot ('Archives/'+$file.Name)
    Copy-Item -LiteralPath $file.FullName -Destination $copy
    if((Get-FileHash -LiteralPath $copy).Hash -ne $digest){throw 'Hash da cópia de ZIP divergiu.'}
    $rawRoot=[IO.Path]::GetFullPath((Join-Path $sourceRoot ('Raw/'+[IO.Path]::GetFileNameWithoutExtension($file.Name))))
    New-Item -ItemType Directory -Path $rawRoot|Out-Null
    $zip=[IO.Compression.ZipFile]::OpenRead($copy)
    try{
        foreach($entry in $zip.Entries){
            $target=[IO.Path]::GetFullPath((Join-Path $rawRoot $entry.FullName))
            if(-not $target.StartsWith($rawRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Extração escaparia do destino autorizado.'}
            if($entry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $target -Force|Out-Null;continue}
            if(Test-Path -LiteralPath $target){throw 'Entrada duplicada; não sobrescrever.'}
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($target)) -Force|Out-Null
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,$target,$false)
        }
        $receipts.Add([pscustomobject]@{Source=$file.FullName;Copy=$copy;SHA256=$digest;ArchiveBytes=$file.Length;ExpandedBytes=($zip.Entries|Measure-Object Length -Sum).Sum;Entries=$zip.Entries.Count;RawRoot=$rawRoot})
    }finally{$zip.Dispose()}
}
$specs=@(
    @{Name='WolfMount';Archive='RIG do lobo';Folder='01a1354f-29dc-712c-a847-3dbdf23f4744';File='Meshy_AI_Character_output.fbx';Category='creature';Use='Existing wolf mount and mount opportunities only';Reference='Concept/Mount/Wolf.png'},
    @{Name='ForestTree';Archive='Pacote Floresta';Folder='01a13543-9def-7395-871e-999fb4adab9f';File='Meshy_AI_model.fbx';Category='environment';Use='Existing forest vegetation presentation';Reference='Concept/World/Forest/Tree.png'},
    @{Name='ForestLog';Archive='Pacote Floresta';Folder='01a13545-21b2-76cb-8b2a-60bd3dfe1672';File='Meshy_AI_model.fbx';Category='environment';Use='Forest decoration, without new collision/gameplay';Reference='Concept/World/Forest/Log.png'},
    @{Name='PlainsGrass';Archive='Pacote Planicie';Folder='01a13549-0eb1-75ef-83b4-ac4974d128ba';File='Meshy_AI_model.fbx';Category='environment';Use='Existing plains grass presentation';Reference='Concept/World/Plains/grass.png'},
    @{Name='PlainsRocks';Archive='Pacote Planicie';Folder='01a13547-344c-777a-9bd5-5f7dec4115be';File='Meshy_AI_model.fbx';Category='environment';Use='Existing plains rock presentation, preserve logical footprint';Reference='Concept/World/Plains/stone.png'},
    @{Name='MineCrystal';Archive='Pacote Minas';Folder='01a1354c-1d62-74d7-85f1-4e2d714a05c4';File='Meshy_AI_model.fbx';Category='environment';Use='Existing cavern/mines crystal presentation';Reference='Concept/World/Mines/Crystal.png'},
    @{Name='MineCart';Archive='Pacote Minas';Folder='01a1354d-0cd7-749c-883f-2cfe3e35db42';File='Meshy_AI_model.fbx';Category='environment';Use='Mine decoration, no transport/cargo mechanic';Reference='Concept/World/Mines/Kart.png'},
    @{Name='MineTower';Archive='Pacote Minas';Folder='01a1354a-1238-733f-b1db-9673f336271e';File='Meshy_AI_model.fbx';Category='environment';Use='Mine decoration, no new installation/climb/vision mechanic';Reference='Concept/World/Mines/Tower.png'}
)
$assets=@(foreach($spec in $specs){
    $folder=Join-Path $sourceRoot ('Raw/'+$spec.Archive+'/'+$spec.Folder)
    $model=Join-Path $folder $spec.File
    $colorCandidates=@(Get-ChildItem -LiteralPath $folder -File|Where-Object{$_.Name -eq 'Meshy_AI_texture_0.png' -or $_.Name -like '*_texture.png'})
    if($colorCandidates.Count -ne 1 -or -not(Test-Path -LiteralPath $model)){throw 'Mapeamento fonte/texture ambíguo.'}
    $maps=[ordered]@{BaseColor=$colorCandidates[0].FullName;Normal=(Join-Path $folder 'Meshy_AI_texture_0_normal.png');Metallic=(Join-Path $folder 'Meshy_AI_texture_0_metallic.png');Roughness=(Join-Path $folder 'Meshy_AI_texture_0_roughness.png')}
    foreach($mapPath in $maps.Values){if(-not(Test-Path -LiteralPath $mapPath)){throw 'Mapa PBR ausente.'}}
    [pscustomobject]@{Name=$spec.Name;SourceModel=$model;SourceSHA256=(Get-FileHash -LiteralPath $model).Hash;Textures=$maps;Category=$spec.Category;IntendedUse=$spec.Use;ReferencePath=('C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/'+$spec.Reference);ExpectedRig=($spec.Name -eq 'WolfMount');InspectionCompleted=$false;PreparedGLB=(Join-Path $sourceRoot ('Prepared/'+$spec.Name+'/'+$spec.Name+'.glb'));PlannedVendor=('Vendor/MeshyBiomesV107/'+$spec.Name)}
})
$rawInventory=@(Get-ChildItem -LiteralPath (Join-Path $sourceRoot 'Raw') -Recurse -File|ForEach-Object{[pscustomobject]@{Path=$_.FullName;Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})
$rig=$assets|Where-Object{$_.Name -eq 'WolfMount'}
$wolfTextureFolder=Join-Path $sourceRoot 'Raw/Pacote Lobo/01a13542-23ee-7470-8a24-83b3fd951835'
$wolfMatches=@(foreach($map in $rig.Textures.GetEnumerator()){
    $other=if($map.Key -eq 'BaseColor'){Join-Path $wolfTextureFolder 'Meshy_AI_Saddleback_Sentinel_1013125154_texture.png'}else{Join-Path $wolfTextureFolder ([IO.Path]::GetFileName($map.Value))}
    [pscustomobject]@{Channel=$map.Key;RigSHA256=(Get-FileHash -LiteralPath $map.Value).Hash;UnriggedSHA256=(Get-FileHash -LiteralPath $other).Hash}
})
if(@($wolfMatches|Where-Object{$_.RigSHA256 -ne $_.UnriggedSHA256}).Count){throw 'Texturas do rig não correspondem ao lobo fornecido.'}
$receipts|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $sourceRoot 'source-receipts.json') -Encoding utf8NoBOM
$assets|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $sourceRoot 'asset-specs.json') -Encoding utf8NoBOM
$rawInventory|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $sourceRoot 'raw-inventory.json') -Encoding utf8NoBOM
$wolfMatches|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $sourceRoot 'wolf-texture-match.json') -Encoding utf8NoBOM
[pscustomobject]@{Archives=$receipts.Count;ArchiveBytes=($sourceFiles|Measure-Object Length -Sum).Sum;ExpandedBytes=$expandedBytes;RawFiles=$rawInventory.Count;FBX=@($rawInventory|Where-Object{$_.Path.EndsWith('.fbx')}).Count;ModelsMapped=$assets.Count;WolfMapsMatch=$true;BlenderExecuted=$false;PackagesCreated=0;UnityExecuted=$false;Destination=$sourceRoot}|ConvertTo-Json
