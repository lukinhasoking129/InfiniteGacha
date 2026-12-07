$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$taskOutput=Join-Path $taskRoot 'Docs/0.113.0/suite-plan.json'
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite a suite plan'}
$taskRegistered=Get-Content -LiteralPath (Join-Path $taskRoot 'Docs/0.111.0/regression-20261014-211705.json') -Raw | ConvertFrom-Json
$taskHistorical=Get-Content -LiteralPath $taskRegistered.HistoricalRegistry -Raw | ConvertFrom-Json
$taskMapping=@{}
foreach($taskEntry in $taskHistorical.Methods){$taskMapping[$taskEntry.Method]=[bool]$taskEntry.NoGraphics}
# Explicit recent graphics fixtures; do not silently run GPU authoring checks headless.
$taskGraphics=@('V105IntegrationChecks.RunBatch','V108DemoSceneChecks.RunBatch','V109AuthoringChecks.RunBatch')
$taskMethods=@($taskRegistered.Methods.Method)+@('V111PlayModeChecks.RunIntegrationBatch','V1111DomainChecks.RunBatch')
$taskJobs=@(foreach($taskMethod in ($taskMethods|Select-Object -Unique)){
    if($taskMethod -eq 'InfiniteGachaBuild.BuildWindowsBatch'){continue}
    $taskNoGraphics=if($taskMapping.ContainsKey($taskMethod)){$taskMapping[$taskMethod]}else{
        ($taskMethod -notmatch 'PlayMode|CombatHud|IntegrationChecks|DemoSceneChecks|AuthoringChecks') -or $taskMethod -match 'Headless'
    }
    if($taskMethod -in $taskGraphics){$taskNoGraphics=$false}
    [pscustomobject]@{Method=$taskMethod;NoGraphics=$taskNoGraphics}
})
[pscustomobject]@{Version='0.113.0';SourceRegistry=$taskRegistered.HistoricalRegistry;PreviousSeries='Docs/0.111.0/regression-20261014-211705.json';
    Scope='Historical registered tests through 0.111.1; specific V113 jobs recorded separately. No historic PASS inherited.';Methods=$taskJobs} |
    ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskOutput -Encoding utf8
Write-Output "Prepared $($taskJobs.Count) methods. No Unity launched."
