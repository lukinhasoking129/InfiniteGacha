param([Parameter(Mandatory=$true)][string]$Regression)
$ErrorActionPreference='Stop'
$weaponRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$weaponCurrent=Get-Content -LiteralPath $Regression -Raw|ConvertFrom-Json
if($weaponCurrent.Version -ne '0.104.0' -or $weaponCurrent.Covered -ne $weaponCurrent.Expected -or $weaponCurrent.State -like 'Running*'){throw 'Only a finished 0.104.0 report may be summarized.'}
$weaponPrevious=Get-Content -LiteralPath (Join-Path $weaponRoot 'Docs/0.103.0/regression-final.json') -Raw|ConvertFrom-Json
$weaponHost=@(Get-ChildItem -LiteralPath (Join-Path $weaponRoot 'Docs/0.104.0/HostChecks') -Filter result.json -Recurse -File|ForEach-Object {Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json})
function Failure-Lines([string]$Log){
    if(-not $Log -or -not (Test-Path -LiteralPath $Log)){return @()}
    # Case-sensitive assertion signatures, not startup licensing chatter or
    # bee's --continue-on-failure command-line argument.
    @(Select-String -LiteralPath $Log -CaseSensitive -Pattern 'Exception:|_FAIL[ :]|\] FAIL[ :]'|ForEach-Object Line)
}
$weaponFailures=@(foreach($weaponMethod in @($weaponCurrent.Methods|Where-Object {-not $_.Passed})){
    $weaponEvidence=$weaponHost|Where-Object Method -eq $weaponMethod.Method|Sort-Object Log -Descending|Select-Object -First 1
    $weaponPrior=$weaponPrevious.Methods|Where-Object Method -eq $weaponMethod.Method|Select-Object -First 1
    $weaponOldLog=if($weaponPrior){[regex]::Match([string]$weaponPrior.Reason,'See (.+)$').Groups[1].Value}else{''}
    $weaponSignature=@(Failure-Lines $weaponEvidence.Log);$weaponOldSignature=@(Failure-Lines $weaponOldLog)
    [pscustomobject]@{Method=$weaponMethod.Method;Log=$weaponEvidence.Log;Signature=$weaponSignature;PreviousLog=$weaponOldLog;PreviousSignature=$weaponOldSignature;FailedPreviously=($null -ne $weaponPrior -and -not $weaponPrior.Passed);SameAssertionLines=($weaponSignature.Count -gt 0 -and (($weaponSignature -join "`n") -eq ($weaponOldSignature -join "`n")))}
})
$weaponEconomy=Get-Content -LiteralPath (Join-Path $weaponRoot 'Docs/Economy/v0.104.0/result.json') -Raw|ConvertFrom-Json
$weaponPreserved=@(foreach($weaponExpected in @(
    @{Name='infinite_gacha_save.json';Hash='F7242A195304F3D43BB33EDA3837CE34CF4DAEC893FA96AA8C81AE0033CBA3D9'},
    @{Name='infinite_gacha_save.backup.json';Hash='056ABAD3735DB2116C4786501D1A22896A1ABBECBD2318D2743FFE1F4CAA4C15'})){
    $weaponHash=(Get-FileHash -LiteralPath (Join-Path 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' $weaponExpected.Name)).Hash
    [pscustomobject]@{Name=$weaponExpected.Name;Hash=$weaponHash;MatchesInitial=($weaponHash -eq $weaponExpected.Hash)}
})
$weaponOutput=Join-Path $weaponRoot ('Docs/0.104.0/regression-summary-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
if(Test-Path -LiteralPath $weaponOutput){throw 'Existing evidence preserved; choose another timestamp.'}
[pscustomobject]@{Version='0.104.0';Utc=[DateTime]::UtcNow.ToString('o');Report=[IO.Path]::GetFullPath($Regression);Covered=$weaponCurrent.Covered;Expected=$weaponCurrent.Expected;Passed=@($weaponCurrent.Methods|Where-Object Passed).Count;Failed=$weaponFailures.Count;Failures=$weaponFailures;RestorationCertified=$weaponCurrent.RestorationCertified;MissingBackups=$weaponCurrent.MissingBackups;SkippedGraphics=$weaponCurrent.SkippedGraphics;Economy=$weaponEconomy;PersonalSaves=$weaponPreserved;Scope='Windows Editor headless registered regression plus current weapon/environment checks; graphic fixture validated separately; NOT full-suite approval or device certification'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath $weaponOutput -Encoding utf8
Write-Output $weaponOutput
