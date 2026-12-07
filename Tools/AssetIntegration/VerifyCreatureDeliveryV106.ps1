param()
$ErrorActionPreference='Stop'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureCli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$creatureEvidence=Join-Path $creatureProject ('Docs/0.106.0/FinalIntegrity/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $creatureEvidence){throw 'Do not overwrite verification evidence.'}
New-Item -ItemType Directory -Path $creatureEvidence|Out-Null
$creatureReceipts=Get-Content -LiteralPath (Join-Path $creatureSource 'source-receipts.json') -Raw|ConvertFrom-Json
$creatureArchives=@(foreach($creatureReceipt in $creatureReceipts){
    $creatureOriginalHash=(Get-FileHash -LiteralPath $creatureReceipt.Source).Hash
    $creatureCopyHash=(Get-FileHash -LiteralPath $creatureReceipt.Copy).Hash
    if($creatureOriginalHash -ne $creatureReceipt.Sha256 -or $creatureCopyHash -ne $creatureReceipt.Sha256){throw 'Original/archive copy changed.'}
    [pscustomobject]@{Source=$creatureReceipt.Source;Copy=$creatureReceipt.Copy;Sha256=$creatureOriginalHash;Unchanged=$true}
})
$creatureArchives|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $creatureEvidence 'archives.json') -Encoding utf8
foreach($creatureName in @('Goblin','Werewolf','Mantis','Beetle','Ogre','Horse')){
    $creaturePackage=Join-Path $creatureProject "Vendor/MeshyCreaturesV106/$creatureName"
    & $creatureCli package verify $creaturePackage --output-dir "$creatureSource/Workspace" --json|Set-Content -LiteralPath (Join-Path $creatureEvidence ($creatureName+'.json')) -Encoding utf8NoBOM
    if($LASTEXITCODE -ne 0){throw "Admitted package integrity failure: $creatureName"}
}
Write-Output "Four original ZIPs/copies and six admitted packages unchanged. $creatureEvidence"
