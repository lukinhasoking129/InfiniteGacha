param(
 [Parameter(Mandatory=$true)][string]$SeriesReport,
 [string]$Version='0.111.1',
 [ValidatePattern('^[0-9]{8}-[0-9]{6}$')][string]$SinceStamp='20261015-110600'
)
$ErrorActionPreference='Stop'
$refinementRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$refinementFolder=Join-Path $refinementRoot "Docs/$Version"
$refinementRegistry=Get-Content -LiteralPath $SeriesReport -Raw|ConvertFrom-Json
$refinementKnown=@($refinementRegistry.Methods.Method)+@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch','V056DomainChecks.RunBatch','V111DomainChecks.RunBatch','V1111DomainChecks.RunBatch','V111PlayModeChecks.RunBatch','V111PlayModeChecks.RunIntegrationBatch','InfiniteGachaBuild.BuildWindowsBatch')
$refinementKnown=@($refinementKnown|Sort-Object -Unique)
$refinementRuns=@(Get-ChildItem -LiteralPath (Join-Path $refinementFolder 'HostChecks') -Directory|Where-Object {$_.Name.Substring(0,15) -ge $SinceStamp}|ForEach-Object {
 $refinementResult=Join-Path $_.FullName 'result.json'
 if(Test-Path -LiteralPath $refinementResult){[pscustomobject]@{Stamp=$_.Name.Substring(0,15);Evidence=$refinementResult;Run=(Get-Content -LiteralPath $refinementResult -Raw|ConvertFrom-Json)}}
})
$refinementOutcomes=@(foreach($refinementMethod in $refinementKnown){
 $refinementLatest=$refinementRuns|Where-Object {$_.Run.Method -eq $refinementMethod}|Sort-Object Stamp -Descending|Select-Object -First 1
 $refinementStatus=if(-not $refinementLatest){'NOT_RUN'}elseif($refinementLatest.Run.StopReason){'INTERRUPTED'}elseif($refinementLatest.Run.ExitCode -eq 0){'PASS'}else{'FAIL'}
 [pscustomobject]@{Method=$refinementMethod;Status=$refinementStatus;Evidence=$refinementLatest.Evidence;Stamp=$refinementLatest.Stamp;ExitCode=$refinementLatest.Run.ExitCode;StopReason=$refinementLatest.Run.StopReason;Log=$refinementLatest.Run.Log}
})
$refinementComplete=$refinementRegistry.Covered -eq $refinementRegistry.Expected
$refinementSummary=[pscustomobject]@{
 Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');SeriesReport=[IO.Path]::GetFullPath($SeriesReport)
 Scope='Current-version native series and explicit retakes only. Status counts apply to enumerated methods; an interrupted series leaves unlisted methods unvalidated. Not device certification, human input or universal performance.'
 SourceExpected=$refinementRegistry.Expected;SourceCovered=$refinementRegistry.Covered;SourceSeriesComplete=$refinementComplete
 UnlistedFromSeries=($refinementRegistry.Expected-$refinementRegistry.Covered)
 EnumeratedMethods=$refinementKnown.Count
 Passed=@($refinementOutcomes|Where-Object Status -eq 'PASS').Count;Failed=@($refinementOutcomes|Where-Object Status -eq 'FAIL').Count
 Interrupted=@($refinementOutcomes|Where-Object Status -eq 'INTERRUPTED').Count;NotRun=@($refinementOutcomes|Where-Object Status -eq 'NOT_RUN').Count
 AllNativePassed=($refinementComplete -and @($refinementOutcomes|Where-Object Status -ne 'PASS').Count -eq 0)
 RestorationCertified=$refinementRegistry.RestorationCertified;Methods=$refinementOutcomes
 SafetyInterruptionHistory=@($refinementRuns|Where-Object {$_.Run.StopReason}|Select-Object Stamp,Evidence,@{N='Reason';E={$_.Run.StopReason}})
}
$refinementOutput=Join-Path $refinementFolder ('consolidated-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
if(Test-Path -LiteralPath $refinementOutput){throw 'Never overwrite an existing consolidation.'}
$refinementSummary|ConvertTo-Json -Depth 7|Set-Content -LiteralPath $refinementOutput -Encoding utf8
Write-Output "$refinementOutput : $($refinementSummary.Passed) PASS; $($refinementSummary.Failed) FAIL; $($refinementSummary.Interrupted) interrupted; $($refinementSummary.NotRun) not run; $($refinementSummary.UnlistedFromSeries) unlisted from series."
