param([ValidateSet('Plan','Build','Admit')][string]$Phase='Plan')
$ErrorActionPreference='Stop'
$taskSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.103.0'
$taskProject='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha'
$taskCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$taskNames=@('Wall','TreeBroadleaf','TreeEvergreen','Rocks','Well')
$taskFolder=Join-Path $taskProject "Docs/0.103.0/Packages/$Phase"
if(Test-Path -LiteralPath $taskFolder){throw 'Never overwrite phase evidence.'}
New-Item -ItemType Directory -Path $taskFolder -Force | Out-Null
$taskReceipts=Get-Content -Raw -LiteralPath "$taskSource/Prepared-v2/receipts.json" | ConvertFrom-Json
foreach($taskName in $taskNames){
    $taskEntry=$taskReceipts | Where-Object name -eq $taskName
    $taskRequest=[ordered]@{category=if($taskName -eq 'Wall'){'architecture'}elseif($taskName.StartsWith('Tree')){'foliage'}else{'environment_prop'};
        description='User-supplied Meshy Pro environment; read-only campaign presentation';
        provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner (user attestation)';sourceUri='file:///C:/Users/Usuario/Downloads/Meshy_AI_assets_20261010_204954.zip';
            notes="Source FBX SHA256 $($taskEntry.sourceSha256); archive EB6B7CD2E0BE700AB3ECDD3419F2BC1605EB0D34A21F5ED585C63CF84099F70B. User confirms Meshy Pro/use. Original prompt, provider task id and model version not supplied, not invented. Derived 2048 PBR/base pivot/metres; LOD0 source triangles retained; LOD1 45%, LOD2 18%. Blender4.4.3, scripts Tools/AssetIntegration. License conditional on source rights; no account verification."};
        policy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=4;minDimensionMeters=0.01}}
    $taskRequestFile=Join-Path $taskFolder "$taskName-request.json"
    $taskRequest | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $taskRequestFile -Encoding utf8NoBOM
    if($Phase -ne 'Admit'){
        $taskArguments=@('package','build',"$taskSource/Prepared-v2/$taskName/$taskName.glb",'--name',"Meshy-$taskName",'--package-version','0.103.0','--license','LicenseRef-Meshy-Pro','--request',$taskRequestFile,'--output-dir',"$taskSource/Workspace",'--json')
        if($Phase -eq 'Plan'){$taskArguments+='--dry-run'}
        $taskResult=& $taskCli @taskArguments
        if($LASTEXITCODE -ne 0){throw "$taskPhase package failed for $taskName"}
        $taskResult | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-result.json") -Encoding utf8NoBOM
        $taskParsed=$taskResult | ConvertFrom-Json
        if(-not $taskParsed.ok){throw "Package failed for $taskName"}
        if($Phase -eq 'Plan'){
            $taskParsed.data | Select-Object sourcePath,destination,destinationExists,license,validation | ConvertTo-Json -Depth 5
        }else{
            $taskPackage=$taskParsed.data.packagePath
            $taskVerified=& $taskCli package verify $taskPackage --output-dir "$taskSource/Workspace" --json
            if($LASTEXITCODE -ne 0){throw "Package verification failed: $taskName"}
            $taskVerified | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-verify.json") -Encoding utf8NoBOM
            $taskPlan=& $taskCli vendor admit $taskPackage --project $taskProject --destination "Vendor/MeshyEnvironmentV103/$taskName" --output-dir "$taskSource/Workspace" --json
            if($LASTEXITCODE -ne 0){throw "Admission planning failed: $taskName"}
            $taskPlan | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-admission-plan.json") -Encoding utf8NoBOM
            $taskPlan | ConvertFrom-Json | ForEach-Object {$_.data} | ConvertTo-Json -Depth 6
        }
    }else{
        $taskBuilt=Get-Content -Raw -LiteralPath "$taskProject/Docs/0.103.0/Packages/Build/$taskName-result.json" | ConvertFrom-Json
        $taskPackage=$taskBuilt.data.packagePath
        & $taskCli package verify $taskPackage --output-dir "$taskSource/Workspace" --json | Out-Null
        if($LASTEXITCODE -ne 0){throw 'Pre-admission integrity failed'}
        $taskResult=& $taskCli vendor admit $taskPackage --project $taskProject --destination "Vendor/MeshyEnvironmentV103/$taskName" --output-dir "$taskSource/Workspace" --confirm --json
        if($LASTEXITCODE -ne 0){throw "Admission failed: $taskName"}
        $taskResult | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-result.json") -Encoding utf8NoBOM
        $taskCopied=& $taskCli package verify "$taskProject/Vendor/MeshyEnvironmentV103/$taskName" --output-dir "$taskSource/Workspace" --json
        if($LASTEXITCODE -ne 0){throw "Copied package failed verification: $taskName"}
        $taskCopied | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-copied-verify.json") -Encoding utf8NoBOM
        Write-Output "$taskName admitted and verified."
    }
}
