param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$log=Join-Path $projectRoot 'Logs/p12-audio-generation.log'
$arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod AudioPlaceholderBuilder.RunBatch -logFile `"$log`""
$process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
$process.WaitForExit()
if($process.ExitCode -ne 0){throw "Audio generation failed. See $log"}
Write-Output 'Original audio catalog and WAVs generated.'
