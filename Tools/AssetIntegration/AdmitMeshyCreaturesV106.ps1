param()
$ErrorActionPreference='Stop'
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$creatureOut=Join-Path $creatureSource 'Packages/Admit'
if(Test-Path -LiteralPath $creatureOut){throw 'Never overwrite admission evidence.'}
New-Item -ItemType Directory -Path $creatureOut|Out-Null
foreach($creatureName in @('Goblin','Werewolf','Mantis','Beetle','Ogre','Horse')){
    $creaturePhase=if($creatureName -eq 'Horse'){'Horse-category-fixed'}else{'Build'}
    $creaturePackage=(Get-Content -LiteralPath "$creatureSource/Packages/$creaturePhase/$creatureName-result.json" -Raw|ConvertFrom-Json).data.packagePath
    & $creatureCli package verify $creaturePackage --output-dir "$creatureSource/Workspace" --json|Set-Content -LiteralPath "$creatureOut/$creatureName-before-verify.json" -Encoding utf8NoBOM
    if($LASTEXITCODE -ne 0){throw 'Package bytes changed; stop.'}
    $creatureAdmit=& $creatureCli vendor admit $creaturePackage --project $creatureProject --destination "Vendor/MeshyCreaturesV106/$creatureName" --output-dir "$creatureSource/Workspace" --confirm --json
    $creatureExit=$LASTEXITCODE
    $creatureAdmit|Set-Content -LiteralPath "$creatureOut/$creatureName-result.json" -Encoding utf8NoBOM
    if($creatureExit -ne 0){throw "Admission failed: $creatureName"}
    & $creatureCli package verify "$creatureProject/Vendor/MeshyCreaturesV106/$creatureName" --output-dir "$creatureSource/Workspace" --json|Set-Content -LiteralPath "$creatureOut/$creatureName-copied-verify.json" -Encoding utf8NoBOM
    if($LASTEXITCODE -ne 0){throw 'Copied package integrity failure.'}
    Write-Output "$creatureName admitted and copied bytes verified."
}
