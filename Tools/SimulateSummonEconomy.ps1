param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$p23Root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$p23Log=Join-Path $p23Root 'Logs/p23-economy.log'
$p23Args="-batchmode -projectPath `"$p23Root`" -infiniteGachaValidation -executeMethod SummonEconomyProjection.RunBatch -logFile `"$p23Log`""
$p23Process=Start-Process -FilePath $Unity -ArgumentList $p23Args -WindowStyle Hidden -PassThru
$p23Process.WaitForExit()
if($p23Process.ExitCode-ne 0){throw "Economia: erro; veja $p23Log"}
Write-Output (Join-Path $p23Root 'Docs/Economy/GEMAS.md')
