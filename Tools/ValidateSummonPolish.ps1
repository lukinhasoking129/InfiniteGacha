param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$ResumePassedChecks)
$ErrorActionPreference='Stop'
$polishRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.94.0'
$polishMethods=@('V094DomainChecks.RunBatch','V093DomainChecks.RunPolishBatch','V094PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $polishPrevious=Get-Content -LiteralPath (Join-Path $polishRoot 'Docs/0.93.0/regression-final.json') -Raw|ConvertFrom-Json
    $polishMethods+=@($polishPrevious.Methods|Where-Object NoGraphics|ForEach-Object Method|Where-Object {$_ -notmatch '^V093' -and $_ -ne 'V056DomainChecks.RunBatch'})
}
foreach($polishMethod in ($polishMethods|Select-Object -Unique)){
    if($ResumePassedChecks -and $polishMethod -notmatch '^V09[34]|^V0454GoldenMasterChecks'){
        $polishLatest=Get-ChildItem -LiteralPath (Join-Path $polishRoot 'Docs/0.94.0/HostChecks') -Directory |
            Where-Object {$_.Name.EndsWith($polishMethod.Replace('.','-'))} | Sort-Object Name -Descending | Select-Object -First 1
        if($polishLatest -and (Test-Path -LiteralPath (Join-Path $polishLatest.FullName 'result.json'))){
            $polishPrior=Get-Content -LiteralPath (Join-Path $polishLatest.FullName 'result.json') -Raw|ConvertFrom-Json
            if($polishPrior.ExitCode -eq 0){Write-Output "Passed this validation session: $polishMethod";continue}
        }
    }
    $polishResidentStress=$polishMethod -match '^V0(83|89)PlayModeChecks\.Run(Headless|Baseline)?Batch$'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $polishRoot -Method $polishMethod -Version '0.94.0' -NoGraphics -ResidentTrafficStress:$polishResidentStress -TimeoutSeconds 600
}
if($CaptureUI){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $polishRoot -Method 'V065PlayModeChecks.RunBatch' -Version '0.94.0' -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $polishRoot -Method 'V094PlayModeChecks.RunBatch' -Version '0.94.0' -TimeoutSeconds 600
}
if($FullSuite -or $BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $polishRoot -Method 'V056DomainChecks.RunBatch' -Version '0.94.0' -NoGraphics -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $polishRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.94.0' -TimeoutSeconds 900}
