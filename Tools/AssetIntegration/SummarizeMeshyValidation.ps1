param([Parameter(Mandatory=$true)][string]$Regression,[string]$Output='Docs/0.103.0/validation-summary.json')
$ErrorActionPreference='Stop'
$taskCurrent=Get-Content -LiteralPath $Regression -Raw | ConvertFrom-Json
$taskPrevious=Get-Content -LiteralPath 'Docs/0.102.1/regression-final.json' -Raw | ConvertFrom-Json
$taskCheckLogs=@(Get-ChildItem -LiteralPath 'Docs/0.103.0/HostChecks' -Filter 'result.json' -Recurse -File|ForEach-Object {Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json})
function Read-FailureSignature([string]$Log) {
    if (-not $Log -or -not (Test-Path -LiteralPath $Log)) { return @() }
    return @(Select-String -LiteralPath $Log -Pattern '^\w*Exception:|(?:_|\b)FAIL\b|\[.*Checks.*\].*(failed|failure)' | ForEach-Object Line)
}
$taskFailures=@($taskCurrent.Methods|Where-Object {-not $_.Passed}|ForEach-Object {
    $taskFailed=$_
    $taskPrior=$taskPrevious.Methods|Where-Object {$_.Method -eq $taskFailed.Method}|Select-Object -First 1
    $taskEvidence=$taskCheckLogs|Where-Object {$_.Method -eq $taskFailed.Method}|Sort-Object Log -Descending|Select-Object -First 1
    $taskSignature=@(Read-FailureSignature $taskEvidence.Log)
    $taskPriorSignature=@(Read-FailureSignature $taskPrior.Evidence.Log)
    [pscustomobject]@{
        Method=$taskFailed.Method;Reason=$taskFailed.Reason
        FailedInPreviousVersion=($null -ne $taskPrior -and -not $taskPrior.Passed)
        Evidence=$taskEvidence;Signature=$taskSignature;PreviousSignature=$taskPriorSignature
        SameRecordedSignature=($taskSignature.Count -gt 0 -and (($taskSignature -join "`n") -eq ($taskPriorSignature -join "`n")))
    }
})
$taskHashes=@(
    'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json',
    'C:/Users/Usuario/Downloads/Meshy_AI_assets_20261010_204954.zip',
    'C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/Concept/Concept.zip'
)|ForEach-Object {Get-FileHash -LiteralPath $_ -Algorithm SHA256|Select-Object Path,Hash}
$taskExpectedHashes=@(
    '028027DC78732B056F277EC1176038E10040B80E30B658FBAE6E53688F3C4CD1',
    'EB6B7CD2E0BE700AB3ECDD3419F2BC1605EB0D34A21F5ED585C63CF84099F70B',
    'FAD364D27F83205D037CF04EC2C6BC4A6412C670316123684FA159D5A9BFD482'
)
$taskPreserved=$true
for ($taskIndex=0;$taskIndex -lt $taskHashes.Count;$taskIndex++) {
    $taskMatches=$taskHashes[$taskIndex].Hash -eq $taskExpectedHashes[$taskIndex]
    $taskHashes[$taskIndex]|Add-Member -NotePropertyName MatchesInitial -NotePropertyValue $taskMatches
    $taskPreserved=$taskPreserved -and $taskMatches
}
$taskBuild=$taskCheckLogs|Where-Object {$_.Method -eq 'InfiniteGachaBuild.BuildWindowsBatch'}|Sort-Object Log -Descending|Select-Object -First 1
$taskBuildLine=if($taskBuild){@(Select-String -LiteralPath $taskBuild.Log -Pattern '\[Build v0[.]103[.]0\]'|ForEach-Object {$_.Line})}else{@()}
[pscustomobject]@{
    Version='0.103.0';Utc=[DateTime]::UtcNow.ToString('o');Regression=$Regression
    Covered=$taskCurrent.Covered;Expected=$taskCurrent.Expected;Passed=@($taskCurrent.Methods|Where-Object {$_.Passed}).Count
    State=$taskCurrent.State
    RegressionFinished=($taskCurrent.Covered -eq $taskCurrent.Expected -and $taskCurrent.State -notlike 'Running*')
    Failures=$taskFailures;RestorationCertified=$taskCurrent.RestorationCertified
    Hashes=@($taskHashes);OriginalsUnchanged=$taskPreserved;Build=$taskBuild;BuildSummary=$taskBuildLine
    Domain=(Get-Content -LiteralPath 'Docs/0.103.0/domain-result.txt' -Raw)
    Scope='Windows Editor, isolated stores, recorded historical methods; not Android/iOS certification or player smoke'
} | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $Output -Encoding utf8
Get-Content -LiteralPath $Output
