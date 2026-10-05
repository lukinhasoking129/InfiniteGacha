param([switch]$FullSuite,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$trainingRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$trainingVersion='0.78.0'
$trainingMethods=@('V078DomainChecks.RunBatch','V078TrainingAudit.RunAfterBatch','GachaDomainChecks.RunBatch','V060DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
$trainingReport=Join-Path $trainingRoot ("Docs/$trainingVersion/training-suite-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$trainingResults=[Collections.Generic.List[object]]::new()
foreach($method in $trainingMethods){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $trainingRoot -Method $method -Version $trainingVersion -NoGraphics -TimeoutSeconds 600;$passed=$true}
    finally{$trainingResults.Add([pscustomobject]@{Method=$method;Passed=$passed;NoGraphics=$true});$trainingResults|ConvertTo-Json|Set-Content -LiteralPath $trainingReport -Encoding utf8}
}
if($FullSuite){
    & (Join-Path $PSScriptRoot 'ValidatePrologueFlow.ps1') -Version $trainingVersion -FullSuite
    foreach($method in @('V034DomainChecks.RunBatch','V035DomainChecks.RunBatch','V037DomainChecks.RunBatch','V038DomainChecks.RunBatch','V039DomainChecks.RunBatch')){
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $trainingRoot -Method $method -Version $trainingVersion -NoGraphics -TimeoutSeconds 600
    }
}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $trainingRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version $trainingVersion -TimeoutSeconds 600}
Write-Output "Training checks complete: $trainingReport"
