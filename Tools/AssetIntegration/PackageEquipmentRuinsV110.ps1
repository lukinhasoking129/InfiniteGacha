param()
$ErrorActionPreference='Stop'
$equipmentRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.110.0'
$equipmentProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$equipmentCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$equipmentOut=Join-Path $equipmentRoot 'Packages/Build'
if(Test-Path -LiteralPath $equipmentOut){throw 'Package evidence already exists; never overwrite.'}
if((Get-PSDrive C).Free -lt 10GB){throw 'Disk reserve breached.'}
$equipmentPrepared=@(Get-Content -LiteralPath (Join-Path $equipmentRoot 'Prepared/receipts.json') -Raw|ConvertFrom-Json)
if($equipmentPrepared.Count -ne 4){throw 'Expected exactly four prepared assets.'}
New-Item -ItemType Directory -Path $equipmentOut|Out-Null
$equipmentSummary=[Collections.Generic.List[object]]::new()
foreach($equipmentAsset in $equipmentPrepared){
    $equipmentName=$equipmentAsset.name
    if($equipmentName -notin 'ShortSword','LongSword','Musket','RuinsPillar'){throw 'Unexpected package name.'}
    if((Get-FileHash -LiteralPath $equipmentAsset.output).Hash.ToLowerInvariant() -ne $equipmentAsset.sha256){throw 'Prepared GLB changed.'}
    $equipmentPolicy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=4;minDimensionMeters=.005}
    $equipmentMetadata=[ordered]@{category=if($equipmentName -eq 'RuinsPillar'){'environment_prop'}else{'weapon'};
        description='Owner-supplied exact short sword, long sword, musket or ruins pillar; presentation only.';
        provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner (Meshy Pro user attestation)';
            notes="Authorized ZIP AB2CF0B44350B87AF599836028E7A106A36EF16FCED2056622422D31A0D130CC. Original FBX $($equipmentAsset.sourceSha256) and four 2K PBR maps preserved. Inspected Blender4.4.3: one static UV mesh, no armature/animation. Original LOD0 topology/UV preserved, split normals transformed, uniform scale $($equipmentAsset.uniformScale), reviewed axis $($equipmentAsset.sourceAxis)/direction $($equipmentAsset.sourceDirection), grip fraction $($equipmentAsset.gripFraction), length/height $($equipmentAsset.lengthMeters)m; LOD1 .45/LOD2 .18. CPU shape review is not Unity/GPU/artistic approval. No paid/provider call. Original generation prompts, model version and provider task receipts unknown, not invented; ZIP folder IDs are provenance identifiers only. License based on user's Meshy Pro attestation, not independent account/source-image rights audit."};policy=$equipmentPolicy}
    $equipmentRequest=Join-Path $equipmentOut ($equipmentName+'-metadata.json')
    $equipmentPolicyFile=Join-Path $equipmentOut ($equipmentName+'-policy.json')
    $equipmentMetadata|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $equipmentRequest -Encoding utf8NoBOM
    $equipmentPolicy|ConvertTo-Json -Depth 3|Set-Content -LiteralPath $equipmentPolicyFile -Encoding utf8NoBOM
    $equipmentInspection=& $equipmentCli asset inspect $equipmentAsset.output --output-dir "$equipmentRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "GLB inspection failed: $equipmentName"}
    $equipmentInspection|Set-Content -LiteralPath (Join-Path $equipmentOut ($equipmentName+'-inspect.json')) -Encoding utf8NoBOM
    $equipmentStatic=($equipmentInspection|ConvertFrom-Json).data
    if($equipmentStatic.meshCount -ne 3 -or $equipmentStatic.animationCount -ne 0 -or $equipmentStatic.hasSkin){throw 'Expected three static LOD meshes and no animation.'}
    $equipmentValidation=& $equipmentCli asset validate $equipmentAsset.output --request $equipmentPolicyFile --output-dir "$equipmentRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Asset policy failed: $equipmentName"}
    $equipmentValidation|Set-Content -LiteralPath (Join-Path $equipmentOut ($equipmentName+'-validate.json')) -Encoding utf8NoBOM
    $equipmentBuild=& $equipmentCli package build $equipmentAsset.output --name "Meshy-$equipmentName" --package-version '0.110.0' --license 'LicenseRef-Meshy-Pro' --request $equipmentRequest --output-dir "$equipmentRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Package failed: $equipmentName"}
    $equipmentBuild|Set-Content -LiteralPath (Join-Path $equipmentOut ($equipmentName+'-result.json')) -Encoding utf8NoBOM
    $equipmentPackage=($equipmentBuild|ConvertFrom-Json).data.packagePath
    $equipmentVerify=& $equipmentCli package verify $equipmentPackage --output-dir "$equipmentRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Package integrity failed: $equipmentName"}
    $equipmentVerify|Set-Content -LiteralPath (Join-Path $equipmentOut ($equipmentName+'-verify.json')) -Encoding utf8NoBOM
    $equipmentPlan=& $equipmentCli vendor admit $equipmentPackage --project $equipmentProject --destination "Vendor/MeshyEquipmentRuinsV110/$equipmentName" --output-dir "$equipmentRoot/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Admission plan failed: $equipmentName"}
    $equipmentPlan|Set-Content -LiteralPath (Join-Path $equipmentOut ($equipmentName+'-admission-plan.json')) -Encoding utf8NoBOM
    $equipmentSummary.Add([pscustomobject]@{Name=$equipmentName;Package=$equipmentPackage;Triangles=$equipmentStatic.triangleCount;LODs=$equipmentAsset.lodTriangles;HasSkin=$equipmentStatic.hasSkin;Plan=($equipmentPlan|ConvertFrom-Json).data})
    Write-Output "$equipmentName inspected, policy/closed hash roster verified; admission NOT executed."
}
$equipmentSummary|ConvertTo-Json -Depth 9|Set-Content -LiteralPath (Join-Path $equipmentOut 'summary.json') -Encoding utf8NoBOM
$equipmentSummary|Select-Object Name,Triangles,LODs,HasSkin|ConvertTo-Json -Depth 4
