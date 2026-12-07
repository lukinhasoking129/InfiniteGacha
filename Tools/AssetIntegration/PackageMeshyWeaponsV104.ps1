param([ValidateSet('Build','Admit')][string]$Phase='Build')
$ErrorActionPreference='Stop'
$taskSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.104.0'
$taskProject='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha'
$taskCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$taskFolder=Join-Path $taskProject "Docs/0.104.0/Packages/$Phase"
if(Test-Path -LiteralPath $taskFolder){throw 'Do not overwrite evidence'}
New-Item -ItemType Directory -Path $taskFolder -Force | Out-Null
$taskReceipts=Get-Content -Raw -LiteralPath "$taskSource/Prepared-v2/receipts.json" | ConvertFrom-Json
foreach($taskEntry in $taskReceipts){
    $taskName=$taskEntry.name
    if($Phase -eq 'Build'){
        $taskRequest=[ordered]@{category='weapon';description='User Meshy Pro model; presentation only; six exact types, not every family variant';
            provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner (user attestation)';
                notes="Source SHA256 $($taskEntry.sourceSha256). User supplied archives 617DBF656B60061D9D90AA78F431200050FC690ACFB891FD2D5FEF710ABD2859 and BD1D94686C3B329D8803DACFDC8E71D7389FAF4C697600000A181C1817055D16, verified again in Recycle Bin after original paths disappeared. Originals not restored or deleted. Meshy Pro commercial-use attestation; source rights/account not audited. Original prompts, model version and provider task ids unknown, not invented. Existing UV/LOD0 preserved. Grip-centred metres, axis per visual inspection, 2K PBR, LOD1 .45/LOD2 .18; no paid call."};
            policy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=2;minDimensionMeters=.005}}
        $taskRequestFile=Join-Path $taskFolder "$taskName-request.json"
        $taskRequest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $taskRequestFile -Encoding utf8NoBOM
        $taskResult=& $taskCli package build "$taskSource/Prepared-v2/$taskName/$taskName.glb" --name "Meshy-$taskName" --package-version '0.104.0' --license 'LicenseRef-Meshy-Pro' --request $taskRequestFile --output-dir "$taskSource/Workspace" --json
        if($LASTEXITCODE -ne 0){throw "Package failed: $taskName"}
        $taskResult | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-result.json") -Encoding utf8NoBOM
        $taskPackage=($taskResult | ConvertFrom-Json).data.packagePath
        & $taskCli package verify $taskPackage --output-dir "$taskSource/Workspace" --json | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-verify.json") -Encoding utf8NoBOM
        if($LASTEXITCODE -ne 0){throw "Integrity failed: $taskName"}
        $taskPlan=& $taskCli vendor admit $taskPackage --project $taskProject --destination "Vendor/MeshyWeaponsV104/$taskName" --output-dir "$taskSource/Workspace" --json
        if($LASTEXITCODE -ne 0){throw "Plan failed: $taskName"}
        $taskPlan | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-admission-plan.json") -Encoding utf8NoBOM
        $taskPlan | ConvertFrom-Json | ForEach-Object {$_.data} | ConvertTo-Json -Depth 5
    }else{
        $taskPackage=(Get-Content -Raw "$taskProject/Docs/0.104.0/Packages/Build/$taskName-result.json" | ConvertFrom-Json).data.packagePath
        & $taskCli package verify $taskPackage --output-dir "$taskSource/Workspace" --json | Out-Null
        if($LASTEXITCODE -ne 0){throw 'Integrity changed; stop'}
        & $taskCli vendor admit $taskPackage --project $taskProject --destination "Vendor/MeshyWeaponsV104/$taskName" --output-dir "$taskSource/Workspace" --confirm --json | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-result.json") -Encoding utf8NoBOM
        if($LASTEXITCODE -ne 0){throw "Admission failed: $taskName"}
        & $taskCli package verify "$taskProject/Vendor/MeshyWeaponsV104/$taskName" --output-dir "$taskSource/Workspace" --json | Set-Content -LiteralPath (Join-Path $taskFolder "$taskName-copied-verify.json") -Encoding utf8NoBOM
        if($LASTEXITCODE -ne 0){throw "Copied integrity failed: $taskName"}
        Write-Output "$taskName admitted and verified"
    }
}
