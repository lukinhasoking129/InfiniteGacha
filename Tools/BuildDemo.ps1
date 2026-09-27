param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$log=Join-Path $projectRoot 'Logs/v0540-demo-build.log'
New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null
$arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod InfiniteGachaBuild.BuildDemoWindowsBatch -logFile `"$log`""
$process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $process.WaitForExit(1800000)){Stop-Process -Id $process.Id; throw 'Demo excedeu 30 minutos; confira o log.'}
Write-Output "Unity exit $($process.ExitCode). Log: $log"
exit $process.ExitCode
