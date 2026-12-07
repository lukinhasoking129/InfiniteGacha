param([string]$Version='0.102.1')
$ErrorActionPreference='Stop'
$reviewProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$reviewRoot=Join-Path $reviewProject "Docs/$Version"
$reviewPrevious=Get-Content -LiteralPath (Join-Path $reviewProject 'Docs/0.102.0/regression-final.json') -Raw | ConvertFrom-Json
$reviewAttempts=@(Get-ChildItem -LiteralPath (Join-Path $reviewRoot 'HostChecks') -Directory | Sort-Object Name | ForEach-Object {
    $reviewResult=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $reviewResult){
        $reviewCheck=Get-Content -LiteralPath $reviewResult -Raw | ConvertFrom-Json
        [pscustomobject]@{Stamp=$_.Name;Method=$reviewCheck.Method;Passed=($reviewCheck.ExitCode -eq 0 -and -not $reviewCheck.StopReason);ExitCode=$reviewCheck.ExitCode;StopReason=$reviewCheck.StopReason;Seconds=$reviewCheck.ElapsedSeconds;Log=$reviewCheck.Log}
    }
})
$reviewMethods=@($reviewPrevious.Methods | ForEach-Object {
    $reviewName=$_.Method
    if($reviewName -eq 'V102CombatHudChecks.RunBatch'){$reviewName='V102CombatHudChecks.RunPolishBatch'}
    if($reviewName -eq 'V102CombatHudChecks.RunTouchBatch'){$reviewName='V102CombatHudChecks.RunPolishTouchBatch'}
    $reviewLast=$reviewAttempts | Where-Object {$_.Method -eq $reviewName} | Select-Object -Last 1
    [pscustomobject]@{Method=$reviewName;Executed=($null -ne $reviewLast);Passed=($null -ne $reviewLast -and $reviewLast.Passed);PreviousPassed=$_.Passed;Evidence=$reviewLast}
})
$reviewSave='C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json'
$reviewHash=(Get-FileHash -LiteralPath $reviewSave).Hash
[pscustomobject]@{
    Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Expected=$reviewMethods.Count
    Covered=@($reviewMethods|Where-Object Executed).Count;Passed=@($reviewMethods|Where-Object Passed).Count
    Failed=@($reviewMethods|Where-Object {$_.Executed -and -not $_.Passed}).Count
    Certified=$false;Scope='Latest isolated result per registered method; retakes and all failed attempts retained. Not one frozen-source run. Physical devices/input and long soak not certified.'
    OriginalReportRestorationCertified=$false
    OriginalReportRestorationReason='User deleted the temporary backup to free disk space. Original pre-suite generated reports/captures cannot be certified as restored; future backups retained inside versioned project Docs.'
    PersonalSaveHash=$reviewHash;PersonalSaveUnchanged=($reviewHash -eq '9189DE46F0C48CA98E602A04BC93FEDC85E4019AE2D02B92ED9E4D1B1E3868B7')
    IntermittentTouchReceiptPurity='One touch attempt failed receipt-purity assertion; following diagnostic retake passed without a runtime fix. Root cause not established; do not treat retake as proof this intermittent condition is resolved.'
    Methods=$reviewMethods;Attempts=$reviewAttempts
} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $reviewRoot 'regression-final.json') -Encoding utf8
