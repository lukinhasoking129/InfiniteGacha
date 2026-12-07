param()
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$cli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$output=Join-Path $sourceRoot 'Packages/Build'
if(Test-Path -LiteralPath $output){throw 'Não sobrescrever recibos de pacotes.'}
$prepared=Get-Content -LiteralPath (Join-Path $sourceRoot 'Prepared/receipts.json') -Raw|ConvertFrom-Json
$archives=Get-Content -LiteralPath (Join-Path $sourceRoot 'source-receipts.json') -Raw|ConvertFrom-Json
if(@($prepared).Count -ne 8){throw 'Esperados oito derivados inspecionados.'}
New-Item -ItemType Directory -Path $output|Out-Null
$summary=[Collections.Generic.List[object]]::new()
foreach($asset in $prepared){
    $name=$asset.name
    if((Get-FileHash -LiteralPath $asset.output).Hash.ToLowerInvariant() -ne $asset.sha256){throw 'GLB preparado mudou.'}
    $policy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=4;minDimensionMeters=.01}
    $metadata=[ordered]@{category=if($name -eq 'WolfMount'){'creature'}elseif($name -in 'ForestTree','PlainsGrass'){'foliage'}else{'environment_prop'};
        description='User supplied wolf mount/biome prop, existing game presentation only. No new gameplay.';
        provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner, Meshy Pro user attestation';
            notes="Sources preserved; five archive hashes $($archives.SHA256 -join ', '). Source FBX $($asset.sourceSha256). Inspected Blender4.4.3; LOD0 topology/UV retained, static uniform height/base pivot, source wolf skin51 joints retained; reference-only action [2,2], no complete clips. LOD1 .45/LOD2 .18; PBR2K, maximum four skin influences. No provider call. Generation prompts/version/task receipts not supplied, not invented. Account/source-image rights not independently audited. Native Unity import/GPU/artistic review pending."};policy=$policy}
    $requestPath=Join-Path $output ($name+'-metadata.json')
    $policyPath=Join-Path $output ($name+'-policy.json')
    $metadata|ConvertTo-Json -Depth 7|Set-Content -LiteralPath $requestPath -Encoding utf8NoBOM
    $policy|ConvertTo-Json -Depth 4|Set-Content -LiteralPath $policyPath -Encoding utf8NoBOM
    $inspection=& $cli asset inspect $asset.output --output-dir "$sourceRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Falha de inspeção GLB: $name"}
    $inspection|Set-Content -LiteralPath (Join-Path $output ($name+'-inspect.json')) -Encoding utf8NoBOM
    $inspected=($inspection|ConvertFrom-Json).data
    if($inspected.meshCount -ne 3 -or $inspected.animationCount -ne 0 -or [bool]$inspected.hasSkin -ne ($name -eq 'WolfMount')){throw 'Contrato de LOD/skin/clips divergiu.'}
    $validation=& $cli asset validate $asset.output --request $policyPath --output-dir "$sourceRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Validação GLB falhou: $name"}
    $validation|Set-Content -LiteralPath (Join-Path $output ($name+'-validate.json')) -Encoding utf8NoBOM
    $build=& $cli package build $asset.output --name "Meshy-$name" --package-version '0.107.0' --license 'LicenseRef-Meshy-Pro' --request $requestPath --output-dir "$sourceRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Pacote falhou: $name"}
    $build|Set-Content -LiteralPath (Join-Path $output ($name+'-result.json')) -Encoding utf8NoBOM
    $package=($build|ConvertFrom-Json).data.packagePath
    $verified=& $cli package verify $package --output-dir "$sourceRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Roster canônico divergiu: $name"}
    $verified|Set-Content -LiteralPath (Join-Path $output ($name+'-verify.json')) -Encoding utf8NoBOM
    $plan=& $cli vendor admit $package --project $projectRoot --destination "Vendor/MeshyBiomesV107/$name" --output-dir "$sourceRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Plano de admissão falhou: $name"}
    $plan|Set-Content -LiteralPath (Join-Path $output ($name+'-admission-plan.json')) -Encoding utf8NoBOM
    $summary.Add([pscustomobject]@{Name=$name;Package=$package;Triangles=$inspected.triangleCount;HasSkin=$inspected.hasSkin;AnimationCount=$inspected.animationCount;Plan=($plan|ConvertFrom-Json).data})
    Write-Output "$name verified; admission NOT executed."
}
$summary|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'summary.json') -Encoding utf8NoBOM
$summary|Select-Object Name,Triangles,HasSkin,AnimationCount|ConvertTo-Json -Depth 3
