param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$Resume)
$ErrorActionPreference='Stop'
$goldRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$goldVersion='0.81.0'
$goldMethods=@('V081DomainChecks.RunBatch','V081EconomyChecks.RunBatch','V081PlayModeChecks.RunHeadlessBatch')
if($FullSuite){
    # Same 64 historical headless entry points verified in v080, each exactly once.
    $goldBaseline=Get-Content -LiteralPath (Join-Path $goldRoot 'Docs/0.80.0/regression-final.json') -Raw|ConvertFrom-Json
    $goldMethods+=@($goldBaseline.methods|Where-Object {$_.noGraphics -and $_.method -ne 'V056DomainChecks.RunBatch'}|ForEach-Object method)
}else{$goldMethods+=@('GachaDomainChecks.RunBatch','V070DomainChecks.RunBatch','V076DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')}
$goldMethods=@($goldMethods|Select-Object -Unique)
foreach($goldMethod in $goldMethods){
    if($Resume -and $goldMethod -ne 'V081DomainChecks.RunBatch'){
        $goldPrevious=@(Get-ChildItem -LiteralPath (Join-Path $goldRoot "Docs/$goldVersion/HostChecks") -Directory | Sort-Object Name | ForEach-Object {
            $goldResult=Join-Path $_.FullName 'result.json'
            if(Test-Path -LiteralPath $goldResult){Get-Content -LiteralPath $goldResult -Raw|ConvertFrom-Json}
        } | Where-Object {$_.Method -eq $goldMethod -and $_.NoGraphics} | Select-Object -Last 1)
        if($goldPrevious.Count -eq 1 -and $goldPrevious[0].ExitCode -eq 0 -and -not $goldPrevious[0].StopReason){continue}
    }
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $goldRoot -Method $goldMethod -Version $goldVersion -NoGraphics -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $goldRoot -Method V081PlayModeChecks.RunBatch -Version $goldVersion -TimeoutSeconds 600}
# P21 includes the P29 gem model and asserts historical golden/softlock budgets.
& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $goldRoot -Method V056DomainChecks.RunBatch -Version $goldVersion -NoGraphics -TimeoutSeconds 600
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $goldRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version $goldVersion -TimeoutSeconds 600}
if($FullSuite -and $BuildWindows){& (Join-Path $PSScriptRoot 'WriteUncappedGoldReport.ps1') -Project $goldRoot -AllowIncompleteGraphics:(-not $CaptureUI)}
