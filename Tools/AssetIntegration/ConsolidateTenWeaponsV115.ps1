param([Parameter(Mandatory=$true)][string[]]$Reports,[string[]]$IsolatedResults)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskHash=& "$PSScriptRoot/GetTenWeaponsSourceHashV115.ps1"
if($taskHash -ne '601A3123DBF20A94A14EA8BCCBCEB378D9812AAC090FE66232C680DA5C01EF7F'){throw 'Runtime/content changed; cannot consolidate these results.'}
$taskExpected=@((Get-Content -LiteralPath "$taskRoot/Docs/0.115.0/suite-plan-r02.json" -Raw|ConvertFrom-Json).Methods.Method)+@('InfiniteGachaBuild.BuildWindowsBatch')
$taskExpected=@($taskExpected|Select-Object -Unique)
$taskLatest=@{}
$taskInputs=@(foreach($taskReport in $Reports){
    $taskAbsolute=[IO.Path]::GetFullPath($taskReport)
    $taskRun=Get-Content -LiteralPath $taskAbsolute -Raw|ConvertFrom-Json
    if($taskRun.Version -ne '0.115.0'){throw 'Unexpected report version.'}
    foreach($taskMethod in $taskRun.Methods){
        if($taskMethod.Method -notin $taskExpected){throw 'Unexpected unregistered method.'}
        $taskLatest[$taskMethod.Method]=[pscustomobject]@{
            Method=$taskMethod.Method;Passed=$taskMethod.Passed;Reason=$taskMethod.Reason;Evidence=$taskMethod.Evidence;Report=$taskAbsolute;
            State=if($taskMethod.Passed){'PASS'}elseif($taskMethod.Reason -match '^Unity check failed with exit 1[.]'){'FAIL'}else{'interrupted'}
        }
    }
    [pscustomobject]@{Report=$taskAbsolute;SHA256=(Get-FileHash -LiteralPath $taskAbsolute).Hash;Expected=$taskRun.Expected;Covered=$taskRun.Covered;RestorationApplicable=$true;
        RestorationCertified=$taskRun.RestorationCertified;PreservedPresentFiles=$taskRun.PreservedPresentFiles;MissingBackups=$taskRun.MissingBackups}
})
foreach($taskIsolated in $IsolatedResults){
    $taskAbsolute=[IO.Path]::GetFullPath($taskIsolated)
    $taskRun=Get-Content -LiteralPath $taskAbsolute -Raw|ConvertFrom-Json
    if($taskRun.Method -notin $taskExpected -or -not (Test-Path -LiteralPath $taskRun.Log)){throw 'Unregistered/missing isolated evidence.'}
    $taskPass=$taskRun.ExitCode -eq 0 -and -not $taskRun.StopReason
    $taskLatest[$taskRun.Method]=[pscustomobject]@{
        Method=$taskRun.Method;Passed=$taskPass;Reason=$taskRun.StopReason;Evidence=$taskRun.Log;Report=$taskAbsolute;
        State=if($taskPass){'PASS'}elseif($taskRun.ExitCode -eq 1 -and -not $taskRun.StopReason){'FAIL'}else{'interrupted'}
    }
    $taskInputs+=[pscustomobject]@{Report=$taskAbsolute;SHA256=(Get-FileHash -LiteralPath $taskAbsolute).Hash;Expected=1;Covered=1;RestorationApplicable=$false;
        Scope='Explicit isolated retest in a unique timestamped output folder; no historical report restoration claimed.'}
}
$taskRestorations=@($taskInputs|Where-Object RestorationApplicable)
$taskRows=@(foreach($taskMethod in $taskExpected){if($taskLatest.ContainsKey($taskMethod)){$taskLatest[$taskMethod]}})
$taskPending=@($taskExpected|Where-Object {-not $taskLatest.ContainsKey($_)})
$taskOutput="$taskRoot/Docs/0.115.0/regression-consolidated-$([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')).json"
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite evidence.'}
[pscustomobject]@{
    Version='0.115.0';Utc=[DateTime]::UtcNow.ToString('o');Expected=$taskExpected.Count;Covered=$taskRows.Count;
    Passed=@($taskRows|Where-Object Passed).Count;Failed=@($taskRows|Where-Object State -eq 'FAIL').Count;
    Interrupted=@($taskRows|Where-Object State -eq 'interrupted').Count;Pending=$taskPending;RuntimeDataSourceHash=$taskHash;
    Inputs=$taskInputs;Methods=$taskRows;RestorationCertified=(@($taskRestorations|Where-Object {-not $_.RestorationCertified}).Count -eq 0);
    PreservedPresentFiles=$taskRestorations[-1].PreservedPresentFiles;MissingBackups=@($taskRestorations.MissingBackups);
    Scope='Latest explicit same-version results across the listed reports, frozen runtime/content. Resumed isolated PASS retains its original evidence. NOT a fresh all-green single run; original interruptions retained.';
    Limits='Memory unchanged; disk10GiB initially,8 then6GiB only on owner-authorized continuation. HUD PC/touch not retried in equivalent memory conditions.'
}|ConvertTo-Json -Depth 8|Set-Content -LiteralPath $taskOutput -Encoding utf8
Write-Output "Consolidated: $taskOutput"
Write-Output "$($taskRows.Count)/$($taskExpected.Count) covered; $(@($taskRows|Where-Object Passed).Count) PASS; $(@($taskRows|Where-Object State -eq 'FAIL').Count) FAIL; $taskPending pending."
