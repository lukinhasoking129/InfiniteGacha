param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$taskReport=Join-Path $taskRoot ('Docs/0.108.0/regression-'+$taskStamp+'.json')
if(Test-Path -LiteralPath $taskReport){throw 'Never overwrite a report.'}
$taskJobs=@(
    [pscustomobject]@{Method='V108DemoSceneChecks.RunBatch';NoGraphics=$false},
    [pscustomobject]@{Method='V056DomainChecks.RunBatch';NoGraphics=$true},
    [pscustomobject]@{Method='InfiniteGachaBuild.BuildWindowsBatch';NoGraphics=$false}
)
$taskResults=[Collections.Generic.List[object]]::new()
try {
    foreach($taskJob in $taskJobs){
        try {
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $taskRoot -Method $taskJob.Method -Version '0.108.0' -NoGraphics:$taskJob.NoGraphics -TimeoutSeconds 900
            $taskResults.Add([pscustomobject]@{Method=$taskJob.Method;Passed=$true;Reason=$null})
        } catch {
            $taskResults.Add([pscustomobject]@{Method=$taskJob.Method;Passed=$false;Reason=$_.Exception.Message});throw
        }
    }
} finally {
    [pscustomobject]@{Version='0.108.0';Utc=[DateTime]::UtcNow.ToString('o');Expected=$taskJobs.Count;Covered=$taskResults.Count;Methods=@($taskResults);Scope='Final explicit subset: native demo scene plus refreshed economy hash and Windows build. Does not erase historical failures or certify devices.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $taskReport -Encoding utf8NoBOM
}
