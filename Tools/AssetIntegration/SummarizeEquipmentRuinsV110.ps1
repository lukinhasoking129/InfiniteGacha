param()
$ErrorActionPreference='Stop'
$summaryProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$summaryDocs=Join-Path $summaryProject 'Docs/0.110.0'
$summaryOut=Join-Path $summaryDocs ('FinalReports/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $summaryOut){throw 'Never overwrite a final evidence index.'}
New-Item -ItemType Directory -Path $summaryOut|Out-Null
$summaryAll=@(Get-ChildItem -LiteralPath (Join-Path $summaryDocs 'HostChecks') -Directory|Sort-Object Name|ForEach-Object {
    $summaryResultFile=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $summaryResultFile){
        $summaryResult=Get-Content -LiteralPath $summaryResultFile -Raw|ConvertFrom-Json
        $summarySamples=Import-Csv -LiteralPath (Join-Path $_.FullName 'host.csv')
        [pscustomobject]@{Method=$summaryResult.Method;Folder=$_.FullName;Passed=($summaryResult.ExitCode -eq 0 -and -not $summaryResult.StopReason);ExitCode=$summaryResult.ExitCode;StopReason=$summaryResult.StopReason;Seconds=$summaryResult.ElapsedSeconds;PeakCommit=($summarySamples|ForEach-Object {[int]$_.CommitPercent}|Measure-Object -Maximum).Maximum;PeakPrivateMiB=($summarySamples|ForEach-Object {[int]$_.UnityPrivateMB}|Measure-Object -Maximum).Maximum;Log=$summaryResult.Log}
    }
})
$summaryLatest=@($summaryAll|Group-Object Method|ForEach-Object {$_.Group|Select-Object -Last 1})
$summaryAll|Export-Csv -LiteralPath (Join-Path $summaryOut 'all-attempts.csv') -NoTypeInformation -Encoding utf8
$summaryLatest|Export-Csv -LiteralPath (Join-Path $summaryOut 'latest-methods.csv') -NoTypeInformation -Encoding utf8
$summaryReports=@(Get-ChildItem -LiteralPath $summaryDocs -File -Filter 'regression-*.json'|Sort-Object Name|ForEach-Object {Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json})
$summaryPrior=Get-Content -LiteralPath (Join-Path $summaryProject 'Docs/0.109.0/FinalReports/20261014-105826/failure-signatures.json') -Raw|ConvertFrom-Json
$summaryCoverage=@($summaryReports|ForEach-Object {$_.Methods}|Group-Object Method|ForEach-Object {$_.Group|Select-Object -Last 1})
$summaryExpected=($summaryReports|Measure-Object Expected -Maximum).Maximum
$summaryNotReached=@()
# The prior sealed index contains its exact 163 names (executed + not reached).
# Inherit names ONLY, add the three new registered methods and require the
# count to match the current runner. Never infer methods from unused branches.
$summaryPriorIndex=Get-Content -LiteralPath (Join-Path $summaryProject 'Docs/0.109.0/FinalReports/20261014-105826/regression-consolidated.json') -Raw|ConvertFrom-Json
$summaryMethods=@(@($summaryPriorIndex.Methods.Method)+@($summaryPriorIndex.NotReachedInRegisteredSeries)+@('V110DomainChecks.RunBatch','V110PlayModeChecks.RunBatch','V110PlayModeChecks.RunArenaBatch')|Sort-Object -Unique)
if($summaryMethods.Count -ne $summaryExpected){throw 'Registered name count does not match runner; do not invent coverage.'}
$summaryNotReached=@($summaryMethods|Where-Object {$_ -notin $summaryCoverage.Method})
$summaryRecorded=@($summaryLatest|Where-Object {$_.Method -in $summaryMethods})
$summaryFailures=@($summaryLatest|Where-Object {-not $_.Passed}|ForEach-Object {
    $summaryFailure=$_
    $summaryLines=@(Select-String -LiteralPath $_.Log -Pattern '^InvalidOperationException:|^(NullReferenceException|ArgumentException|IOException):|^[A-Z0-9_]+_(SCENE_)?FAIL |error CS[0-9]'|ForEach-Object {$_.Line.Trim()}|Select-Object -First 8)
    $summaryOld=@($summaryPrior|Where-Object {$_.Method -eq $summaryFailure.Method}|Select-Object -First 1)
    $summaryMatch=$false
    if($summaryOld.Count){foreach($summaryLine in $summaryLines){if($summaryLine -in $summaryOld[0].Signatures){$summaryMatch=$true}}}
    [pscustomobject]@{Method=$_.Method;Interrupted=[bool]$_.StopReason;StopReason=$_.StopReason;Signatures=$summaryLines;SameV109Signature=$summaryMatch;Log=$_.Log}
})
$summaryFailures|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $summaryOut 'failure-signatures.json') -Encoding utf8
$summaryFinal=[pscustomobject]@{Version='0.110.0';Expected=$summaryExpected;Covered=$summaryCoverage.Count;Passed=@($summaryCoverage|Where-Object {$_.Passed}).Count;NotReached=$summaryNotReached;CoverageListComplete=($summaryCoverage.Count+$summaryNotReached.Count -eq $summaryExpected);AllRecordedRegisteredCovered=$summaryRecorded.Count;AllRecordedRegisteredPassed=@($summaryRecorded|Where-Object {$_.Passed}).Count;NotRecorded=@($summaryMethods|Where-Object {$_ -notin $summaryRecorded.Method});Scope='Formal series plus separately indexed current specific V110 attempts; not whole-project/mobile certification.';Methods=$summaryCoverage;LatestIsolatedAttempts=$summaryLatest;Failures=$summaryFailures;RestorationCertified=@($summaryReports|Where-Object {-not $_.RestorationCertified}).Count -eq 0}
$summaryFinal|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $summaryOut 'regression-consolidated.json') -Encoding utf8
Write-Output "Evidence index: $summaryOut"
