param()
$ErrorActionPreference='Stop'
$equipmentProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$equipmentSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.110.0'
$equipmentCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$equipmentOutput=Join-Path $equipmentProject 'Docs/0.110.0/Admission'
if(Test-Path -LiteralPath $equipmentOutput){throw 'Admission evidence exists; never overwrite.'}
if(-not (Test-Path -LiteralPath (Join-Path $equipmentProject 'Docs/0.110.0/Preservation/before.json'))){throw 'Preservation baseline required.'}
$equipmentPackages=@(Get-Content -LiteralPath (Join-Path $equipmentSource 'Packages/Build/summary.json') -Raw|ConvertFrom-Json)
if($equipmentPackages.Count -ne 4){throw 'Unexpected package roster.'}
foreach($equipmentPackage in $equipmentPackages){
    if($equipmentPackage.Name -notin 'ShortSword','LongSword','Musket','RuinsPillar' -or $equipmentPackage.Plan.blockers.Count -ne 0){throw 'Unapproved asset or blocker.'}
    if(Test-Path -LiteralPath (Join-Path $equipmentProject ('Vendor/MeshyEquipmentRuinsV110/'+$equipmentPackage.Name))){throw 'Destination exists; do not overwrite.'}
}
if((Get-PSDrive C).Free -lt 10GB){throw 'Disk reserve breached.'}
New-Item -ItemType Directory -Path $equipmentOutput|Out-Null
foreach($equipmentPackage in $equipmentPackages){
    $equipmentName=$equipmentPackage.Name
    $equipmentVerified=& $equipmentCli package verify $equipmentPackage.Package --output-dir "$equipmentSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw 'Source package integrity changed; stop.'}
    $equipmentVerified|Set-Content -LiteralPath (Join-Path $equipmentOutput ($equipmentName+'-source-verify.json')) -Encoding utf8NoBOM
    $equipmentAdmission=& $equipmentCli vendor admit $equipmentPackage.Package --project $equipmentProject --destination "Vendor/MeshyEquipmentRuinsV110/$equipmentName" --output-dir "$equipmentSource/Workspace" --confirm --json
    if($LASTEXITCODE -ne 0){throw "Admission failed: $equipmentName"}
    $equipmentAdmission|Set-Content -LiteralPath (Join-Path $equipmentOutput ($equipmentName+'-result.json')) -Encoding utf8NoBOM
    $equipmentCopied=& $equipmentCli package verify "$equipmentProject/Vendor/MeshyEquipmentRuinsV110/$equipmentName" --output-dir "$equipmentSource/Workspace" --json
    if($LASTEXITCODE -ne 0){throw "Copied integrity failed: $equipmentName"}
    $equipmentCopied|Set-Content -LiteralPath (Join-Path $equipmentOutput ($equipmentName+'-copied-verify.json')) -Encoding utf8NoBOM
    Write-Output "$equipmentName admitted; copied roster verified. No Unity import yet."
}
