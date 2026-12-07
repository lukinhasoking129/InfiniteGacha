param([Parameter(Mandatory=$true)][string[]]$Reports)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskFrozen='D41C05B3A4D2A67C724CCCAB4D4A46E623B1DAA61073D545C90CF042D49AA573'
function Hash-TaskText([string]$Text){
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($Text)))
}
$taskText=[Text.StringBuilder]::new()
foreach($taskFolder in @('Assets/Scripts','Assets/Resources','Assets/Data','Assets/Editor/EconomyRobustness')){
    [string[]]$taskFiles=[IO.Directory]::GetFiles($taskFolder,'*',[IO.SearchOption]::AllDirectories)
    [Array]::Sort($taskFiles,[StringComparer]::Ordinal)
    foreach($taskFile in $taskFiles){
        if($taskFile.EndsWith('.cs',[StringComparison]::Ordinal) -or $taskFile.EndsWith('.json',[StringComparison]::Ordinal) -or $taskFile.EndsWith('.asset',[StringComparison]::Ordinal)){
            [void]$taskText.Append($taskFile.Replace('\','/')).Append((Hash-TaskText ([IO.File]::ReadAllText($taskFile))))
        }
    }
}
$taskCurrent=Hash-TaskText $taskText.ToString()
if($taskCurrent -ne $taskFrozen){throw "Runtime/data changed since frozen regression: $taskCurrent"}
$taskExpected=@((Get-Content "$taskRoot/Docs/0.114.0/suite-plan-r02.json" -Raw | ConvertFrom-Json).Methods.Method)+@('InfiniteGachaBuild.BuildWindowsBatch')
$taskExpected=@($taskExpected | Select-Object -Unique)
$taskLatest=@{}
$taskInputs=@(foreach($taskReport in $Reports){
    $taskAbsolute=[IO.Path]::GetFullPath($taskReport)
    $taskRun=Get-Content -LiteralPath $taskAbsolute -Raw | ConvertFrom-Json
    if($taskRun.Version -ne '0.114.0'){throw 'Unexpected version.'}
    foreach($taskMethod in $taskRun.Methods){
        if($taskMethod.Method -notin $taskExpected){throw "Unregistered result $($taskMethod.Method)"}
        $taskLatest[$taskMethod.Method]=[pscustomobject]@{
            Method=$taskMethod.Method;Passed=$taskMethod.Passed;Reason=$taskMethod.Reason
            Evidence=$taskMethod.Evidence;Report=$taskAbsolute
            State=if($taskMethod.Passed){'PASS'}elseif($taskMethod.Reason -match '^Unity check failed with exit 1[.]'){'FAIL'}else{'interrupted'}
        }
    }
    [pscustomobject]@{Report=$taskAbsolute;SHA256=(Get-FileHash -LiteralPath $taskAbsolute).Hash;Covered=$taskRun.Covered;Expected=$taskRun.Expected;RestorationCertified=$taskRun.RestorationCertified;PreservedPresentFiles=$taskRun.PreservedPresentFiles}
})
$taskRows=@(foreach($taskMethod in $taskExpected){if($taskLatest.ContainsKey($taskMethod)){$taskLatest[$taskMethod]}})
$taskOutput="$taskRoot/Docs/0.114.0/regression-consolidated-$([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')).json"
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite consolidated evidence.'}
[pscustomobject]@{
    Version='0.114.0';Utc=[DateTime]::UtcNow.ToString('o');Expected=$taskExpected.Count;Covered=$taskRows.Count
    Passed=@($taskRows | Where-Object Passed).Count;Failed=@($taskRows | Where-Object State -eq 'FAIL').Count
    Interrupted=@($taskRows | Where-Object State -eq 'interrupted').Count
    Pending=@($taskExpected | Where-Object {-not $taskLatest.ContainsKey($_)})
    RuntimeDataSourceHash=$taskCurrent;Inputs=$taskInputs;Methods=$taskRows
    RestorationCertified=$false
    LatestPresentFilesRestorationCertified=$taskInputs[-1].RestorationCertified
    PreservedPresentFiles=$taskInputs[-1].PreservedPresentFiles
    Scope='Latest result per registered method across explicit chronological reports, same frozen runtime/data; NOT a fresh all-green single run. Original attempts retained.'
    RestorationCaveat='Initial abrupt interruption lacked a complete persisted snapshot map. Later finally blocks certify their present files only; no retroactive initial certification.'
} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $taskOutput -Encoding utf8
Write-Output "Consolidated: $taskOutput"
Write-Output "$($taskRows.Count)/$($taskExpected.Count) covered; $(@($taskRows | Where-Object Passed).Count) PASS; $(@($taskRows | Where-Object State -eq 'FAIL').Count) FAIL."
