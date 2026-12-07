param()
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
if(Test-Path -LiteralPath (Join-Path $sourceRoot 'Prepared')){throw 'Não sobrescrever derivados existentes.'}
& (Join-Path $PSScriptRoot 'InvokeGuardedBlender.ps1') -Script (Join-Path $PSScriptRoot 'PrepareMountBiomesV107.py') -ScriptArguments @($sourceRoot,(Join-Path $sourceRoot 'Prepared')) -Output (Join-Path $sourceRoot 'Preparation/First') -TimeoutSeconds 300
Get-Content -LiteralPath (Join-Path $sourceRoot 'Prepared/receipts.json') -Raw|ConvertFrom-Json|Select-Object name,lodTriangles,sourceBones,heightMeters,exportedAnimationClips|ConvertTo-Json -Depth 4
