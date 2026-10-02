param()
$ErrorActionPreference='Stop'
$p23Root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method SummonEconomyProjection.RunBatch -Version 0.71.0 -NoGraphics -TimeoutSeconds 180
Write-Output 'CSVs: Docs/Economy/Projection-<UTC>; relatório autoral preservado:'
Write-Output (Join-Path $p23Root 'Docs/Economy/GEMAS.md')
