param([ValidateSet('Native','BuildAndSmoke')][string]$Stage='Native')
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Set-Location -LiteralPath $taskRoot
function Assert-TaskFrozen {
    if((& "$PSScriptRoot/GetTenWeaponsSourceHashV115.ps1") -ne '27873B9D7295759785E841CE64A734F366572657FE64C4A7E59B354DA980E578'){
        throw 'Runtime/content changed; audit before proceeding.'
    }
}
Assert-TaskFrozen
if($Stage -eq 'Native'){
    foreach($taskMethod in @('V1041PlayModeChecks.RunBatch','V115PlayModeChecks.RunHighResolutionBatch','V115PlayModeChecks.RunAspectsBatch')){
        Assert-TaskFrozen
        & Tools/InvokeGuardedUnityCheck.ps1 -Method $taskMethod -Version 0.115.1 -TimeoutSeconds 300 -MinimumFreeDiskGiB 10
    }
}else{
    & Tools/InvokeGuardedUnityCheck.ps1 -Method InfiniteGachaBuild.BuildWindowsBatch -Version 0.115.1 -TimeoutSeconds 900 -MinimumFreeDiskGiB 10
    Assert-TaskFrozen
    & Tools/InvokeRenderingPlayerSmoke.ps1 -Version 0.115.1 -MinimumFreeDiskGiB 10
    & "$PSScriptRoot/AuditWeaponOrientationV1151.ps1"
}
