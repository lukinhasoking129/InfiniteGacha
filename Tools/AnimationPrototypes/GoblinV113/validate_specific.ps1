$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
foreach($taskMethod in @('V113DomainChecks.RunBatch','V113SaveCompatibilityChecks.RunBatch','V113PlayModeChecks.RunBatch','V113PlayModeChecks.RunArenaBatch')){
    & (Join-Path $taskRoot 'Tools/InvokeGuardedUnityCheck.ps1') -Project $taskRoot -Version '0.113.0' -Method $taskMethod -NoGraphics:($taskMethod -notlike '*PlayMode*') -TimeoutSeconds 300
}
