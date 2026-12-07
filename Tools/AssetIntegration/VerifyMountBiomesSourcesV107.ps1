param()
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$output=Join-Path $projectRoot ('Docs/0.107.0/Sources/'+(Get-Date -Format yyyyMMdd-HHmmss))
if(Test-Path -LiteralPath $output){throw 'Não sobrescrever resultado de verificação.'}
New-Item -ItemType Directory -Path $output|Out-Null
$script:checks=0
function Check([bool]$condition,[string]$message){
    if(-not $condition){
        [pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');PASSBeforeFailure=$script:checks;Failed=$message;Scope='Checks leves, não Blender/Unity'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $output 'failure.json') -Encoding utf8NoBOM
        throw $message
    }
    $script:checks++
}
$archives=Get-Content -LiteralPath (Join-Path $sourceRoot 'source-receipts.json') -Raw|ConvertFrom-Json
$inventory=Get-Content -LiteralPath (Join-Path $sourceRoot 'raw-inventory.json') -Raw|ConvertFrom-Json
$specs=Get-Content -LiteralPath (Join-Path $sourceRoot 'asset-specs.json') -Raw|ConvertFrom-Json
$texturePairs=Get-Content -LiteralPath (Join-Path $sourceRoot 'wolf-texture-match.json') -Raw|ConvertFrom-Json
Check (@($archives).Count -eq 5) 'Esperados cinco ZIPs.'
Check (@($inventory).Count -eq 53) 'Esperados53 arquivos extraídos.'
Check (@($inventory|Where-Object{$_.Path.EndsWith('.fbx')}).Count -eq 17) 'Esperados17 FBXs.'
Check (@($inventory|Where-Object{$_.Path.EndsWith('.png')}).Count -eq 36) 'Esperados36 PNGs.'
Check (@($specs).Count -eq 8) 'Esperados oito modelos mapeados.'
foreach($archive in $archives){
    Check ((Get-FileHash -LiteralPath $archive.Source).Hash -eq $archive.SHA256) 'ZIP original mudou.'
    Check ((Get-FileHash -LiteralPath $archive.Copy).Hash -eq $archive.SHA256) 'Cópia do ZIP divergiu.'
}
$pngSizes=[Collections.Generic.List[object]]::new()
foreach($file in $inventory){
    $resolved=[IO.Path]::GetFullPath($file.Path)
    Check ($resolved.StartsWith([IO.Path]::GetFullPath($sourceRoot+'/Raw/'),[StringComparison]::OrdinalIgnoreCase)) 'Fonte fora do destino contido.'
    Check ((Get-FileHash -LiteralPath $resolved).Hash -eq $file.SHA256) 'Hash da fonte extraída divergiu.'
    $header=[byte[]]::new(32)
    $input=[IO.FileStream]::new($resolved,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
    try{$read=$input.Read($header,0,$header.Length)}finally{$input.Dispose()}
    Check ($read -eq 32) 'Arquivo fonte menor que o header esperado.'
    if($resolved.EndsWith('.png')){
        Check ([Convert]::ToHexString($header[0..7]) -eq '89504E470D0A1A0A') 'Assinatura PNG inválida.'
        Check ([Text.Encoding]::ASCII.GetString($header[12..15]) -eq 'IHDR') 'IHDR PNG ausente.'
        $width=[int]($header[16]*16777216+$header[17]*65536+$header[18]*256+$header[19])
        $height=[int]($header[20]*16777216+$header[21]*65536+$header[22]*256+$header[23])
        Check ($width -gt 0 -and $height -gt 0 -and $width -le 8192 -and $height -le 8192) 'Dimensão PNG fora do orçamento de origem.'
        $pngSizes.Add([pscustomobject]@{Path=$resolved;Width=$width;Height=$height})
    }else{
        Check ([Text.Encoding]::ASCII.GetString($header[0..17]) -eq 'Kaydara FBX Binary') 'Assinatura FBX binário não reconhecida.'
    }
}
$plannedNames=@('WolfMount','ForestTree','ForestLog','PlainsGrass','PlainsRocks','MineCrystal','MineCart','MineTower')
foreach($spec in $specs){
    Check ($spec.Name -in $plannedNames) 'Nome planejado desconhecido.'
    Check ((Get-FileHash -LiteralPath $spec.SourceModel).Hash -eq $spec.SourceSHA256) 'Modelo mapeado mudou.'
    foreach($channel in 'BaseColor','Normal','Metallic','Roughness'){Check (Test-Path -LiteralPath $spec.Textures.$channel) 'Mapa PBR ausente.'}
    Check (-not $spec.InspectionCompleted) 'Não atribuir inspeção Blender não executada.'
    Check (-not(Test-Path -LiteralPath $spec.PreparedGLB)) 'GLB inesperado; não herdar evidência anterior.'
    Check (-not(Test-Path -LiteralPath (Join-Path $projectRoot $spec.PlannedVendor))) 'Admissão não autorizada nesta fase.'
}
Check (@($texturePairs).Count -eq 4) 'Esperados quatro mapas correspondentes do lobo.'
foreach($pair in $texturePairs){Check ($pair.RigSHA256 -eq $pair.UnriggedSHA256) 'Texturas do rig/lobo divergem.'}
foreach($name in 'StageMountBiomesV107','InspectMountBiomesV107','RecordMountBiomesPreservationV107','VerifyMountBiomesSourcesV107'){
    $tokens=$null;$errors=$null
    [void][Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot ($name+'.ps1')),[ref]$tokens,[ref]$errors)
    Check ($errors.Count -eq 0) 'Erro de parser no helper PowerShell.'
}
$hostMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
$result=[ordered]@{Utc=[DateTime]::UtcNow.ToString('o');PASS=$checks;Scope='Verificação leve: arquivos, hashes, assinaturas, dimensões PNG, mapeamento e parser; não Blender/Unity/GPU';Archives=5;ExtractedFiles=53;FBX=17;PNG=36;MappedAssets=8;PNGDimensions=@($pngSizes|Group-Object Width,Height|ForEach-Object{[pscustomobject]@{Dimensions=$_.Name;Count=$_.Count}});BlenderExecuted=$false;UnityExecuted=$false;PackagesCreated=0;CommitPercent=$hostMemory.PercentCommittedBytesInUse;AvailableMB=$hostMemory.AvailableMBytes;FreeDiskGiB=[Math]::Round((Get-PSDrive C).Free/1GB,2)}
$result|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'result.json') -Encoding utf8NoBOM
$pngSizes|Export-Csv -LiteralPath (Join-Path $output 'png-dimensions.csv') -NoTypeInformation -Encoding utf8NoBOM
$result|ConvertTo-Json -Depth 5
