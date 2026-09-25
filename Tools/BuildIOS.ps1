param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$log=Join-Path $projectRoot 'Logs/v048-ios-export.log'
New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null
$arguments="-batchmode -quit -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod V048MobileBuild.ExportIosXcodeBatch -logFile `"$log`""
$process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $process.WaitForExit(900000)){Stop-Process -Id $process.Id; throw 'Exportação iOS excedeu 15 minutos.'}
Write-Output "Unity exit $($process.ExitCode). Log: $log"
exit $process.ExitCode
