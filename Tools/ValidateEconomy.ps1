param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe',
    [string]$Version='0.57.0',[switch]$FullSuite,[switch]$Build,[switch]$Soak,[switch]$RecordTimingBaseline,[string]$Output='')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if(-not $Output){$Output=Join-Path $projectRoot "Docs/Economy/v$Version/Soak-$(Get-Date -Format 'yyyyMMdd-HHmmss')"}
New-Item -ItemType Directory -Force -Path (Join-Path $projectRoot 'Logs') | Out-Null
if($FullSuite){& (Join-Path $PSScriptRoot 'ValidateVisualSlice.ps1') -Version $Version -SkipBuild:(!$Build)}
else {
    $log=Join-Path $projectRoot "Logs/v$($Version.Replace('.',''))-economy-ci.log"
    $args="-batchmode -nographics -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod V056DomainChecks.RunBatch -logFile `"$log`""
    if($RecordTimingBaseline){$args+=' -economyTimingRecord'}
    $process=Start-Process -FilePath $Unity -ArgumentList $args -WindowStyle Hidden -PassThru
    if(-not $process.WaitForExit(900000)){Stop-Process -Id $process.Id; throw 'Headless suite exceeded 15 min'}
    if($process.ExitCode -ne 0){throw "Economia/robustez reprovada: $log"}
    if($Build){
        $args="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod InfiniteGachaBuild.BuildWindowsBatch -logFile `"$(Join-Path $projectRoot "Logs/v$($Version.Replace('.',''))-economy-build.log")`""
        $process=Start-Process -FilePath $Unity -ArgumentList $args -WindowStyle Hidden -PassThru
        if(-not $process.WaitForExit(900000)){Stop-Process -Id $process.Id; throw 'Windows build timeout'}
        if($process.ExitCode -ne 0){throw 'Windows build failed'}
    }
}
if($Soak){
    $executable=Join-Path $projectRoot "Builds/InfiniteGacha-v$Version-Windows/InfiniteGacha.exe"
    if(-not (Test-Path -LiteralPath $executable)){throw 'Windows build missing; use -Build first.'}
    if(Test-Path -LiteralPath (Join-Path $Output 'soak-result.json')){throw 'Existing soak preserved; choose a new Output.'}
    New-Item -ItemType Directory -Force -Path $Output | Out-Null
    $args="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -performanceP21 -robustnessSoak -soakOutput `"$Output`" -logFile `"$(Join-Path $Output 'player.log')`""
    $process=Start-Process -FilePath $executable -WorkingDirectory $projectRoot -ArgumentList $args -WindowStyle Hidden -PassThru
    if(-not $process.WaitForExit(5400000)){Stop-Process -Id $process.Id; throw 'Soak did not finish within 90 min.'}
    $report=Join-Path $Output 'soak-result.json'
    if($process.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $report)){throw "Soak failed; see $Output"}
    $result=Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
    if(-not $result.passed -or -not $result.completeHour){throw "One-hour memory/object budget failed: $report"}
    Write-Output "Sessão real de $($result.seconds) segundos aprovada. Relatório: $report"
}
$evidenceFolder=Join-Path $projectRoot "Docs/Economy/v$Version"
$evidence=Get-Content -LiteralPath (Join-Path $evidenceFolder 'result.json') -Raw | ConvertFrom-Json
if(-not $evidence.passed){throw 'Resultado headless não aprovado; confira result.json.'}
$risks=@(Import-Csv -LiteralPath (Join-Path $evidenceFolder 'softlocks.csv') | Where-Object observed -eq 'REGISTERED_NOT_FIXED')
$blocked=@(Import-Csv -LiteralPath (Join-Path $evidenceFolder 'campaigns.csv') | Where-Object result -eq 'BLOCKED')
Write-Output "$($evidence.checks) verificações aprovadas em $([Math]::Round($evidence.seconds,2)) s neste host."
Write-Output "$($risks.Count) riscos conhecidos registrados; $($blocked.Count) campanhas bloqueadas. Consulte SIMULACAO.md antes de concluir algo sobre o balanceamento."
Write-Output "Economia/robustez aprovada. CSVs: Docs/Economy/v$Version. Softlocks registrados não equivalem a resolvidos."
