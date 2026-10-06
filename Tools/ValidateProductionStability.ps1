param([switch]$Native,[switch]$FullSuite,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$stabilityRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$stabilityMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($stabilityMemory.AvailableMBytes -lt 4096 -or $stabilityMemory.PercentCommittedBytesInUse -gt 80){throw 'Host safety budget exceeded; no tests or build launched.'}
& pwsh -NoProfile -File (Join-Path $PSScriptRoot 'CheckProductionNavigation.ps1')
if($LASTEXITCODE -ne 0){throw 'Navigation light check failed.'}
& pwsh -NoProfile -File (Join-Path $PSScriptRoot 'CheckResidentPaths.ps1')
if($LASTEXITCODE -ne 0){throw 'Resident BFS light check failed.'}
& pwsh -NoProfile -File (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.90.0'
if($LASTEXITCODE -ne 0){throw 'Managed compilation failed.'}
$stabilityPlan=@()
if($Native -or $FullSuite -or $BuildWindows){$stabilityPlan+=@('V090DomainChecks.RunBatch','V090DomainChecks.SceneNavigationBatch','V0454GoldenMasterChecks.RunBatch','V066DomainChecks.RunBatch','V056DomainChecks.RunBatch')}
if($FullSuite){
    $stabilityBaseline=Get-Content -LiteralPath (Join-Path $stabilityRoot 'Docs/0.89.0/regression-final.json') -Raw|ConvertFrom-Json
    $stabilityPlan+=@($stabilityBaseline.Methods|Where-Object NoGraphics|ForEach-Object Method)
}
if($BuildWindows){$stabilityPlan+='InfiniteGachaBuild.BuildWindowsBatch'}
foreach($stabilityMethod in ($stabilityPlan|Select-Object -Unique))
{
    $stabilityExtra=@{};if($stabilityMethod -match '^V0(83|89)PlayModeChecks'){$stabilityExtra.ResidentTrafficStress=$true}
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $stabilityRoot -Method $stabilityMethod -Version '0.90.0' -NoGraphics:($stabilityMethod -ne 'InfiniteGachaBuild.BuildWindowsBatch') -TimeoutSeconds 600 @stabilityExtra
}
Write-Output 'Requested stability checks completed. Full game FPS/soak certification requires the separate P03 player benchmark; no artistic/human playtest is run.'
