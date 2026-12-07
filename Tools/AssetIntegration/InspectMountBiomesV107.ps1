param([ValidatePattern('^[A-Za-z0-9-]+$')][string]$Attempt='First')
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
if(-not(Test-Path -LiteralPath (Join-Path $sourceRoot 'source-receipts.json'))){throw 'Organizar e verificar fontes primeiro.'}
foreach($record in (Get-Content -LiteralPath (Join-Path $sourceRoot 'raw-inventory.json') -Raw|ConvertFrom-Json)){
    if((Get-FileHash -LiteralPath $record.Path).Hash -ne $record.SHA256){throw 'Fonte extraída mudou; não inspecionar um mapeamento antigo.'}
}
$resultRoot=Join-Path $sourceRoot ('Inspection/'+$Attempt)
$inspectionPath=Join-Path $resultRoot 'fbx-inspection.json'
# The existing inspector is generic: all copied FBXs, UVs, weights, bones and actions.
# It neither normalizes nor exports meshes, and does not infer clips from a rig.
& (Join-Path $PSScriptRoot 'InvokeGuardedBlender.ps1') -Script (Join-Path $PSScriptRoot 'InspectMeshyCreaturesV106.py') -ScriptArguments @($sourceRoot,$inspectionPath) -Output $resultRoot -TimeoutSeconds 300
$records=Get-Content -LiteralPath $inspectionPath -Raw|ConvertFrom-Json
if(@($records).Count -ne 17){throw 'Número de FBXs inesperado; revisar as fontes antes de preparar.'}
$records|ForEach-Object{[pscustomobject]@{Source=$_.source;Meshes=@($_.meshes).Count;Triangles=($_.meshes|Measure-Object triangles -Sum).Sum;Bones=(@($_.armatures|ForEach-Object{$_.bones})).Count;Actions=$_.actions}}|ConvertTo-Json -Depth 5
