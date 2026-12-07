param([ValidatePattern('^[A-Za-z0-9-]+$')][string]$Attempt='Build',[string[]]$Names=@('Goblin','Werewolf','Mantis','Beetle','Ogre','Horse'))
$ErrorActionPreference='Stop'
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$creatureOut=Join-Path $creatureSource "Packages/$Attempt"
if(Test-Path -LiteralPath $creatureOut){throw 'Never overwrite package evidence.'}
$creaturePrepared=Get-Content -LiteralPath (Join-Path $creatureSource 'Prepared-v3/receipts.json') -Raw|ConvertFrom-Json
$creatureArchives=Get-Content -LiteralPath (Join-Path $creatureSource 'source-receipts.json') -Raw|ConvertFrom-Json
if(@($creaturePrepared).Count -ne 6){throw 'Expected six inspected, prepared creatures.'}
New-Item -ItemType Directory -Path $creatureOut | Out-Null
$creatureSummary=[Collections.Generic.List[object]]::new()
foreach($creatureEntry in $creaturePrepared|Where-Object {$_.name -in $Names}){
    $creatureName=$creatureEntry.name
    $creatureModel=$creatureEntry.output
    if((Get-FileHash -LiteralPath $creatureModel).Hash -ne $creatureEntry.sha256){throw 'Prepared model integrity mismatch.'}
    $creaturePolicy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=3;minDimensionMeters=.01}
    $creatureMetadata=[ordered]@{category='creature';
        description='User supplied skinned reference model; existing game presentation only. Motion integration not certified.';
        provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner, Meshy Pro user attestation';
            notes="Original archives preserved with hashes $($creatureArchives.Sha256 -join ', '). Rig FBX SHA256 $($creatureEntry.sourceSha256). Source Bone_### skeleton retained; $($creatureEntry.sourceBones) source joints. Supplied Scene action is a single reference frame, NOT locomotion/attack clips. Source mesh/UV/rig orientation preserved, 2K PBR, LOD1 .45/LOD2 .18 with maximum four normalized influences. Blender4.4.3; generation prompt, model version and paid-provider task receipts not provided, not invented. User permits commercial game use; account/source rights not independently audited. No paid call. Engine import, skin poses, retargeting and GPU validation pending."};
        policy=$creaturePolicy}
    $creatureMetadataPath=Join-Path $creatureOut "$creatureName-metadata.json"
    $creaturePolicyPath=Join-Path $creatureOut "$creatureName-policy.json"
    $creatureMetadata|ConvertTo-Json -Depth 8|Set-Content -LiteralPath $creatureMetadataPath -Encoding utf8NoBOM
    $creaturePolicy|ConvertTo-Json -Depth 4|Set-Content -LiteralPath $creaturePolicyPath -Encoding utf8NoBOM
    $creatureInspection=& $creatureCli asset inspect $creatureModel --output-dir "$creatureSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Inspection failed: $creatureName"}
    $creatureInspection|Set-Content -LiteralPath (Join-Path $creatureOut "$creatureName-inspect.json") -Encoding utf8NoBOM
    $creatureInspectData=($creatureInspection|ConvertFrom-Json).data
    if(-not $creatureInspectData.hasSkin -or $creatureInspectData.animationCount -ne 0 -or $creatureInspectData.meshCount -ne 3){throw 'Skinned/reference-only LOD contract failed.'}
    $creatureValidation=& $creatureCli asset validate $creatureModel --request $creaturePolicyPath --output-dir "$creatureSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Validation failed: $creatureName"}
    $creatureValidation|Set-Content -LiteralPath (Join-Path $creatureOut "$creatureName-validate.json") -Encoding utf8NoBOM
    $creatureBuild=& $creatureCli package build $creatureModel --name "Meshy-$creatureName" --package-version '0.106.0' --license 'LicenseRef-Meshy-Pro' --request $creatureMetadataPath --output-dir "$creatureSource/Workspace" --json
    $creatureBuildExit=$LASTEXITCODE
    $creatureBuild|Set-Content -LiteralPath (Join-Path $creatureOut "$creatureName-result.json") -Encoding utf8NoBOM
    if($creatureBuildExit -ne 0){throw "Package failed: $creatureName"}
    $creaturePackage=($creatureBuild|ConvertFrom-Json).data.packagePath
    $creatureVerify=& $creatureCli package verify $creaturePackage --output-dir "$creatureSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Package hash verification failed: $creatureName"}
    $creatureVerify|Set-Content -LiteralPath (Join-Path $creatureOut "$creatureName-verify.json") -Encoding utf8NoBOM
    # Plan only: actual project admission still requires a separate confirmation.
    $creaturePlan=& $creatureCli vendor admit $creaturePackage --project $creatureProject --destination "Vendor/MeshyCreaturesV106/$creatureName" --output-dir "$creatureSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Admission plan failed: $creatureName"}
    $creaturePlan|Set-Content -LiteralPath (Join-Path $creatureOut "$creatureName-admission-plan.json") -Encoding utf8NoBOM
    $creatureSummary.Add([pscustomobject]@{Name=$creatureName;Package=$creaturePackage;HasSkin=$creatureInspectData.hasSkin;Triangles=$creatureInspectData.triangleCount;AnimationCount=$creatureInspectData.animationCount;Plan=($creaturePlan|ConvertFrom-Json).data})
    Write-Output "$creatureName packaged and verified; admission NOT executed."
}
$creatureSummary|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $creatureOut 'summary.json') -Encoding utf8NoBOM
$creatureSummary|Select-Object Name,Package,HasSkin,Triangles,AnimationCount|ConvertTo-Json -Depth 4
