param()
$ErrorActionPreference='Stop'
$taskRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.115.0'
$taskProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$taskOut="$taskRoot/Packages"
if(Test-Path -LiteralPath $taskOut){throw 'Never overwrite package evidence.'}
if(-not (Test-Path Docs/0.115.0/Preservation/before.json)){throw 'Preservation baseline missing.'}
$taskAssets=@(Get-Content "$taskRoot/Prepared/receipts.json" -Raw | ConvertFrom-Json)
if($taskAssets.Count -ne 10 -or (Get-PSDrive C).Free -lt 10GB){throw 'Asset count/disk guard.'}
New-Item -ItemType Directory -Path $taskOut|Out-Null
function Invoke-LocalAsset([string[]]$Arguments,[string]$Receipt){
    $taskResult=& $taskCli @Arguments
    if($LASTEXITCODE -ne 0){throw "Local CLI failed: $Receipt"}
    $taskResult|Set-Content -LiteralPath "$taskOut/$Receipt.json" -Encoding utf8NoBOM
    return ($taskResult|ConvertFrom-Json).data
}
$taskRows=@(foreach($taskAsset in $taskAssets){
    $taskName=$taskAsset.name
    if($taskName -notin 'Shield','Katana','Wakizashi','Pistol','Jian','Dao','Nodachi','Rapier','Scimitar','Falcata'){throw 'Unknown asset.'}
    if((Get-FileHash -LiteralPath $taskAsset.output).Hash.ToLowerInvariant() -ne $taskAsset.sha256){throw 'Prepared file changed.'}
    $taskDestination="Vendor/MeshyTenWeaponsV115/$taskName"
    if(Test-Path -LiteralPath $taskDestination){throw 'Never overwrite vendor assets.'}
    $taskPolicy=[ordered]@{requireUVs=$true;requireNormals=$true;requireTangentsWithNormalMap=$true;requireBaseColorTexture=$true;maxTriangles=8000;maxMaterials=1;minTextureSize=2048;requirePowerOfTwoTextures=$true;maxDimensionMeters=6;minDimensionMeters=.005}
    $taskMetadata=[ordered]@{category=$taskAsset.category;description='Owner-supplied exact weapon/shield. Presentation only.';
        provenance=[ordered]@{origin='imported';provider='Meshy';author='Project owner, prior Meshy Pro attestation';
            notes="User requested ten exact weapon models from Meshy_AI_assets_20261020_211424.zip and Meshy_AI_assets_20261020_211401.zip on 20/10/2026. SHA256 archive-receipts.json and raw-inventory.json. Source FBX $($taskAsset.sourceSha256). Inspected Blender4.4.3 static UV mesh and four 2K PBR maps. Uniform scale $($taskAsset.uniformScale), reviewed origin $($taskAsset.orientedPivot), three LODs $($taskAsset.lodTriangles). No paid/API/provider call or upload. Prompts, provider task receipts and current account not independently audited; prior owner Meshy Pro license attestation. Geometry/material inspection is not Unity hand-fit or device certification."};policy=$taskPolicy}
    $taskPolicy|ConvertTo-Json|Set-Content "$taskOut/$taskName-policy.json" -Encoding utf8NoBOM
    $taskMetadata|ConvertTo-Json -Depth 5|Set-Content "$taskOut/$taskName-metadata.json" -Encoding utf8NoBOM
    $taskInspection=Invoke-LocalAsset @('asset','inspect',$taskAsset.output,'--output-dir',"$taskRoot/Workspace",'--json') "$taskName-inspect"
    if($taskInspection.meshCount -ne 3 -or $taskInspection.hasSkin -or $taskInspection.animationCount -ne 0){throw 'Static LOD contract.'}
    $null=Invoke-LocalAsset @('asset','validate',$taskAsset.output,'--request',"$taskOut/$taskName-policy.json",'--output-dir',"$taskRoot/Workspace",'--json') "$taskName-validate"
    $taskBuilt=Invoke-LocalAsset @('package','build',$taskAsset.output,'--name',"Meshy-$taskName",'--package-version','0.115.0','--license','LicenseRef-Meshy-Pro','--request',"$taskOut/$taskName-metadata.json",'--output-dir',"$taskRoot/Workspace",'--json') "$taskName-build"
    $null=Invoke-LocalAsset @('package','verify',$taskBuilt.packagePath,'--output-dir',"$taskRoot/Workspace",'--json') "$taskName-verify"
    $taskPlan=Invoke-LocalAsset @('vendor','admit',$taskBuilt.packagePath,'--project',$taskProject,'--destination',$taskDestination,'--output-dir',"$taskRoot/Workspace",'--json') "$taskName-plan"
    if($taskPlan.blockers.Count -ne 0){throw 'Admission blocker.'}
    [pscustomobject]@{Name=$taskName;Package=$taskBuilt.packagePath;Destination=$taskDestination;Plan=$taskPlan}
})
$taskRows|ConvertTo-Json -Depth 8|Set-Content "$taskOut/summary.json" -Encoding utf8NoBOM
foreach($taskRow in $taskRows){
    $null=Invoke-LocalAsset @('vendor','admit',$taskRow.Package,'--project',$taskProject,'--destination',$taskRow.Destination,'--confirm','--output-dir',"$taskRoot/Workspace",'--json') ($taskRow.Name+'-admitted')
    $null=Invoke-LocalAsset @('package','verify',"$taskProject/$($taskRow.Destination)",'--output-dir',"$taskRoot/Workspace",'--json') ($taskRow.Name+'-copied-verify')
    Write-Output "$($taskRow.Name): canonical package admitted and hashes verified."
}
