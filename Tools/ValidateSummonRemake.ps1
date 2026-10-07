param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$ResumePassedChecks)
$ErrorActionPreference='Stop'
$summonRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.93.0'
$summonMethods=@('V093DomainChecks.RunBatch','V093PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $summonPrevious=Get-Content -LiteralPath (Join-Path $summonRoot 'Docs/0.92.1/regression-final.json') -Raw|ConvertFrom-Json
    $summonMethods+=@($summonPrevious.Methods|Where-Object NoGraphics|ForEach-Object Method|Where-Object {$_ -ne 'V056DomainChecks.RunBatch'})
}
foreach($summonMethod in ($summonMethods|Select-Object -Unique)){
    if($ResumePassedChecks -and $summonMethod -notmatch '^V093|^V0454GoldenMasterChecks'){
        $summonLatest=Get-ChildItem -LiteralPath (Join-Path $summonRoot 'Docs/0.93.0/HostChecks') -Directory |
            Where-Object {$_.Name.EndsWith($summonMethod.Replace('.','-'))} | Sort-Object Name -Descending | Select-Object -First 1
        if($summonLatest -and (Test-Path -LiteralPath (Join-Path $summonLatest.FullName 'result.json'))){
            $summonPrior=Get-Content -LiteralPath (Join-Path $summonLatest.FullName 'result.json') -Raw|ConvertFrom-Json
            if($summonPrior.ExitCode -eq 0){Write-Output "Passed this validation session: $summonMethod";continue}
        }
    }
    $summonResidentStress=$summonMethod -match '^V0(83|89)PlayModeChecks\.Run(Headless|Baseline)?Batch$'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $summonRoot -Method $summonMethod -Version '0.93.0' -NoGraphics -ResidentTrafficStress:$summonResidentStress -TimeoutSeconds 600
}
if($CaptureUI){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $summonRoot -Method 'V065PlayModeChecks.RunBatch' -Version '0.93.0' -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $summonRoot -Method 'V093PlayModeChecks.RunBatch' -Version '0.93.0' -TimeoutSeconds 600
}
if($FullSuite -or $BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $summonRoot -Method 'V056DomainChecks.RunBatch' -Version '0.93.0' -NoGraphics -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $summonRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.93.0' -TimeoutSeconds 900}
