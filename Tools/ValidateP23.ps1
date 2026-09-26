param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe',[switch]$SkipBuild)
$ErrorActionPreference='Stop'
$p23Root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$p23Results=[Collections.Generic.List[object]]::new()
$p23Checks=@(
    @{method='V0454GoldenMasterChecks.RunBatch';name='golden';extra=''},
    @{method='V051DomainChecks.RunBatch';name='domain';extra=''},
    @{method='V051PlayModeChecks.RunBatch';name='desktop';extra=''},
    @{method='V051PlayModeChecks.RunBatch';name='touch';extra='-v048TouchTest'}
)
if(-not $SkipBuild){$p23Checks+=@{method='InfiniteGachaBuild.BuildWindowsBatch';name='windows-build';extra=''}}
foreach($p23Check in $p23Checks){
    $p23Log=Join-Path $p23Root ('Logs/p23-final-'+$p23Check.name+'.log')
    $p23Args="-batchmode -projectPath `"$p23Root`" -infiniteGachaValidation -executeMethod $($p23Check.method) $($p23Check.extra) -logFile `"$p23Log`""
    $p23Process=Start-Process -FilePath $Unity -ArgumentList $p23Args -WindowStyle Hidden -PassThru
    $p23Timeout=-not $p23Process.WaitForExit(900000)
    if($p23Timeout){Stop-Process -Id $p23Process.Id}
    $p23Code=if($p23Timeout){124}else{$p23Process.ExitCode}
    $p23Results.Add([pscustomobject]@{Method=$p23Check.method;Mode=$p23Check.name;ExitCode=$p23Code;Log=$p23Log})
    $p23Results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $p23Root 'Docs/0.51.0/final-pass.json') -Encoding utf8
    Write-Output "$($p23Check.name): exit $p23Code"
}
if(@($p23Results|Where-Object ExitCode -ne 0).Count-gt 0){throw 'P23 final pass failed; inspect logs.'}
