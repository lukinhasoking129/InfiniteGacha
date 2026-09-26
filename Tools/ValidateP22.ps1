param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$steps=@(
    @{Method='V0454GoldenMasterChecks.RunBatch';Name='golden';Extra=''},
    @{Method='V049DomainChecks.RunBatch';Name='render-domain';Extra=''},
    @{Method='V050VisualChecks.RunBatch';Name='visual-domain';Extra=''},
    @{Method='V050VisualPlayModeChecks.RunBatch';Name='desktop';Extra=''},
    @{Method='V050VisualPlayModeChecks.RunBatch';Name='touch';Extra='-v048TouchTest'},
    @{Method='InfiniteGachaBuild.BuildWindowsBatch';Name='windows';Extra=''}
)
$results=[Collections.Generic.List[object]]::new()
foreach($step in $steps) {
    $log=Join-Path $projectRoot ('Logs/p22-final-'+$step.Name+'.log')
    $arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $($step.Method) $($step.Extra) -logFile `"$log`""
    $process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
    $timedOut=-not $process.WaitForExit(900000)
    if($timedOut){Stop-Process -Id $process.Id}
    $code=if($timedOut){124}else{$process.ExitCode}
    $results.Add([pscustomobject]@{Method=$step.Method;Mode=$step.Name;ExitCode=$code;Log=$log})
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $projectRoot 'Docs/0.50.0/final-pass.json') -Encoding utf8
    Write-Output "$($step.Name): exit $code"
}
if(@($results | Where-Object ExitCode -ne 0).Count -gt 0){throw 'P22: falha; veja Docs/0.50.0/final-pass.json.'}
