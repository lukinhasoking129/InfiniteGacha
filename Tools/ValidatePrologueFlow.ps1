param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[string]$Version='0.77.0')
$ErrorActionPreference='Stop'
$prologueRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$version=$Version
$methods=@('V077DomainChecks.RunBatch','V077PlayModeChecks.RunHeadlessBatch','V077PlayModeChecks.RunTouchBatch','V054HeadlessChecks.RunFreshBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
$report=Join-Path $prologueRoot ("Docs/$version/prologue-suite-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless=$true){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $prologueRoot -Method $Method -Version $version -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding utf8}
}
foreach($method in $methods){Run-Check $method}
if($FullSuite){
    foreach($method in @('V076DomainChecks.RunBatch','V076PlayModeChecks.RunHeadlessBatch','V0751PlayModeChecks.RunHeadlessBatch','V075DomainChecks.RunBatch','V075PlayModeChecks.RunHeadlessBatch','V074DomainChecks.RunBatch','V074PlayModeChecks.RunHeadlessBatch','V073DomainChecks.RunBatch','V073PlayModeChecks.RunHeadlessBatch','V072DomainChecks.RunBatch','V072PlayModeChecks.RunHeadlessBatch','V071DomainChecks.RunBatch','V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')){Run-Check $method}
    & (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version $version
}
# Only the seven requested prologue/UI states; no global graphics benchmark or soak.
if($CaptureUI){Run-Check 'V077PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $false}
Write-Output "Prologue checks complete: $report"
