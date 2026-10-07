param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$ResumePassedChecks)
$ErrorActionPreference='Stop'
$itemPolishRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'CheckItemInventoryRemake.ps1') -Version '0.92.1'
& (Join-Path $PSScriptRoot 'TestItemCollectionSources.ps1') -Version '0.92.1'
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.92.1'
$itemPolishMethods=@('V0921DomainChecks.RunBatch','V092DomainChecks.RunPolishBatch','V092PlayModeChecks.RunPolishHeadlessBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $itemPolishPrevious=Get-Content -LiteralPath (Join-Path $itemPolishRoot 'Docs/0.89.0/regression-final.json') -Raw|ConvertFrom-Json
    $itemPolishMethods+=@($itemPolishPrevious.methods|Where-Object noGraphics|ForEach-Object method)
    $itemPolishMethods+=@('V090DomainChecks.RunBatch','V0901DomainChecks.RunBatch','V091DomainChecks.RunBatch','V0911DomainChecks.RunBatch','V0912DomainChecks.RunBatch')
    $itemPolishMethods+=@('V091PlayModeChecks.RunHeadlessBatch','V091PlayModeChecks.RunPolishHeadlessBatch','V0912PlayModeChecks.RunHeadlessBatch')
}
if($BuildWindows){$itemPolishMethods+='V056DomainChecks.RunBatch'}
foreach($itemPolishMethod in ($itemPolishMethods|Select-Object -Unique)){
    if($ResumePassedChecks -and $itemPolishMethod -notmatch '^V092|^V0454GoldenMasterChecks|^V056DomainChecks'){
        $itemPolishLatest=Get-ChildItem -LiteralPath (Join-Path $itemPolishRoot 'Docs/0.92.1/HostChecks') -Directory |
            Where-Object {$_.Name.EndsWith($itemPolishMethod.Replace('.','-'))} | Sort-Object Name -Descending | Select-Object -First 1
        if($itemPolishLatest -and (Test-Path -LiteralPath (Join-Path $itemPolishLatest.FullName 'result.json'))){
            $itemPolishPrior=Get-Content -LiteralPath (Join-Path $itemPolishLatest.FullName 'result.json') -Raw|ConvertFrom-Json
            if($itemPolishPrior.ExitCode -eq 0){Write-Output "Already passed in this session: $itemPolishMethod";continue}
        }
    }
    $itemPolishResidentStress=$itemPolishMethod -match '^V0(83|89)PlayModeChecks\.Run(Headless|Baseline)?Batch$'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemPolishRoot -Method $itemPolishMethod -Version '0.92.1' -NoGraphics -ResidentTrafficStress:$itemPolishResidentStress -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemPolishRoot -Method 'V092PlayModeChecks.RunPolishBatch' -Version '0.92.1' -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemPolishRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.92.1' -TimeoutSeconds 900}
