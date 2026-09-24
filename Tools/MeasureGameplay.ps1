param([string]$Version='0.45.3',[switch]$Reference,[switch]$Quick,[string]$Output='')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$runStamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
if(-not $Output){$Output=Join-Path $projectRoot "Docs/$Version/Measurements-$runStamp"}
$Output=[IO.Path]::GetFullPath($Output)
$executable=Join-Path $projectRoot "Builds/InfiniteGacha-v$Version-Windows/InfiniteGacha.exe"
$mode=if($Reference){'reference'}else{'optimized'}
if(-not (Test-Path -LiteralPath $executable)){throw "Build Windows missing: $executable"}
if(Test-Path -LiteralPath (Join-Path $Output "Windows-player-$mode.json")){throw "Existing measurement preserved: $Output ($mode). Choose a new output folder."}
New-Item -ItemType Directory -Force -Path (Join-Path $projectRoot 'Logs') | Out-Null
$playerLog=Join-Path $projectRoot "Logs/v$($Version.Replace('.',''))-player-$mode-$runStamp.log"
$extra=if($Reference){' -performanceReference'}else{''}
if($Quick){$extra+=' -performanceQuick'}
# Hidden player with explicit full-game offscreen render and nonempty capture checks.
# This measures rendering throughput, not window presentation/vsync FPS.
$arguments="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -v0452-performance -performanceOutput `"$Output`"$extra -logFile `"$playerLog`""
$player=Start-Process -FilePath $executable -WorkingDirectory $projectRoot -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $player.WaitForExit(900000)){Stop-Process -Id $player.Id; throw "Performance probe timed out: $playerLog"}
if($player.ExitCode -ne 0){throw "Performance probe failed: $playerLog"}
if(-not (Select-String -LiteralPath $playerLog -Pattern 'V0452_PERFORMANCE_PASS')){throw 'Probe did not report completion'}
Write-Output "Measured $mode. Report: $Output"
