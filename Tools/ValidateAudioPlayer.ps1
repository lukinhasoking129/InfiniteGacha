param([string]$Version='0.52.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$executable=Join-Path $projectRoot "Builds/InfiniteGacha-v$Version-Windows/InfiniteGacha.exe"
if(-not (Test-Path -LiteralPath $executable)){throw "Build missing: $executable"}
$folder=Join-Path $projectRoot "Docs/$Version"
$log=Join-Path $projectRoot "Logs/v$($Version.Replace('.',''))-audio-player.log"
$arguments="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -p12AudioSmoke -audioOutput `"$folder`" -logFile `"$log`""
$player=Start-Process -FilePath $executable -WorkingDirectory $projectRoot -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $player.WaitForExit(180000)){Stop-Process -Id $player.Id; throw "Audio runner timed out: $log"}
if($player.ExitCode -ne 0){throw "Audio output validation failed: $log"}
Write-Output "Audio output measured: $folder/audio-executable.csv"
