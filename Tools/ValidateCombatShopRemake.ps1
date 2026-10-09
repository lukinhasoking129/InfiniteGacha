param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$FreshFtue,[switch]$ContinueFunctionalFailures,[string]$Version='0.97.0')
$ErrorActionPreference='Stop'
$shopProjectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$shopReportRoot=Join-Path $shopProjectRoot "Docs/$Version"
New-Item -ItemType Directory -Path $shopReportRoot -Force | Out-Null
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version $Version
$shopDomain=if($Version -eq '0.97.1'){'V0971DomainChecks.RunBatch'}else{'V097DomainChecks.RunRegressionBatch'}
$shopJobs=@($shopDomain,'V097PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
if($CaptureUI){$shopJobs+=[pscustomobject]@{Method='V097PlayModeChecks.RunBatch';NoGraphics=$false}}
if($FullSuite){
    $shopHistorical=Get-Content -LiteralPath (Join-Path $shopProjectRoot 'Docs/0.93.0/regression-final.json') -Raw | ConvertFrom-Json
    $shopJobs+=@($shopHistorical.Methods|Where-Object {$_.Method -ne 'InfiniteGachaBuild.BuildWindowsBatch'})
    $shopJobs+=@('V094DomainChecks.RunBatch','V0941DomainChecks.RunBatch','V095DomainChecks.RunBatch','V0951DomainChecks.RunBatch','V095PlayModeChecks.RunHeadlessBatch','V0951PlayModeChecks.RunHeadlessBatch','V096DomainChecks.RunBatch','V0961DomainChecks.RunBatch','V096PlayModeChecks.RunPolishHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
}
if($FullSuite -or $FreshFtue){$shopJobs+=@('V054PlayModeChecks.RunFreshBatch','V054PlayModeChecks.RunFreshTouchBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})}
if($BuildWindows){$shopJobs+=[pscustomobject]@{Method='InfiniteGachaBuild.BuildWindowsBatch';NoGraphics=$false}}
$shopUnique=[Collections.Generic.HashSet[string]]::new()
$shopJobs=@($shopJobs|Where-Object {$shopUnique.Add($_.Method)})
$shopOutcomes=[Collections.Generic.List[object]]::new()
$shopStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$shopReport=Join-Path $shopReportRoot "regression-$shopStamp.json"
# Legacy runners have fixed report paths. Preserve existing versioned text
# reports/captures, including uncommitted user data, and keep fresh evidence separately.
$shopBackup=Join-Path ([IO.Path]::GetTempPath()) ('InfiniteGacha-ShopReports-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $shopBackup | Out-Null
$shopOriginals=@(Get-ChildItem -LiteralPath (Join-Path $shopProjectRoot 'Docs') -Recurse -File | Where-Object {
    $_.FullName.Substring($shopProjectRoot.Length+1) -match '^Docs\\0\.[^\\]+\\' -and
    $_.FullName -notlike "$shopReportRoot\*" -and $_.Extension -in @('.json','.txt','.csv','.md','.png','.jpg')
})
foreach($shopFile in $shopOriginals){
    $shopRelative=$shopFile.FullName.Substring($shopProjectRoot.Length+1)
    $shopCopy=Join-Path $shopBackup $shopRelative
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($shopCopy)) -Force | Out-Null
    Copy-Item -LiteralPath $shopFile.FullName -Destination $shopCopy
}
try {
    foreach($shopJob in $shopJobs){
        Write-Output "Validando $($shopJob.Method) ($($shopOutcomes.Count+1)/$($shopJobs.Count))"
        try {
            $shopStress=$shopJob.Method -match '^V0(83|89|96)PlayModeChecks\.Run(Polish)?(Headless|Baseline)?Batch$'
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $shopProjectRoot -Method $shopJob.Method -Version $Version -NoGraphics:$shopJob.NoGraphics -ResidentTrafficStress:$shopStress -TimeoutSeconds 900
            $shopOutcomes.Add([pscustomobject]@{Method=$shopJob.Method;Passed=$true;Reason=$null})
        } catch {
            $shopOutcomes.Add([pscustomobject]@{Method=$shopJob.Method;Passed=$false;Reason=$_.Exception.Message})
            # A recorded functional assertion may leave unrelated checks untested.
            # Never continue after memory/disk/timeout/preflight interruptions or compiler errors.
            if($ContinueFunctionalFailures -and $_.Exception.Message -match '^Unity check failed with exit 1[.]'){
                $shopLast=Get-ChildItem -LiteralPath (Join-Path $shopReportRoot 'HostChecks') -Directory | Sort-Object Name -Descending | Select-Object -First 1
                $shopResult=Get-Content -LiteralPath (Join-Path $shopLast.FullName 'result.json') -Raw | ConvertFrom-Json
                $shopCompilerError=Select-String -LiteralPath $shopResult.Log -Pattern 'error CS\d|Scripts have compiler errors' -Quiet
                if($shopResult.Method -eq $shopJob.Method -and -not $shopResult.StopReason -and -not $shopCompilerError){continue}
            }
            throw # No retry after safety interruption or failed check.
        }
    }
} finally {
    foreach($shopFile in $shopOriginals){
        $shopRelative=$shopFile.FullName.Substring($shopProjectRoot.Length+1)
        $shopCopy=Join-Path $shopBackup $shopRelative
        if((Test-Path -LiteralPath $shopFile.FullName) -and (Get-FileHash -LiteralPath $shopFile.FullName).Hash -ne (Get-FileHash -LiteralPath $shopCopy).Hash){
            $shopFresh=Join-Path $shopReportRoot ('LegacyReports/'+$shopRelative.Substring(5))
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($shopFresh)) -Force | Out-Null
            Copy-Item -LiteralPath $shopFile.FullName -Destination $shopFresh -Force
            Copy-Item -LiteralPath $shopCopy -Destination $shopFile.FullName -Force
        }
    }
    $shopScope=if($FullSuite){'Historical registered suite plus recent remakes and fresh FTUE; not mobile certification'}else{'Shop domain/base/golden, shop PlayMode and optional fresh FTUE/build; NOT full historical suite'}
    [pscustomobject]@{Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Expected=$shopJobs.Count;Covered=$shopOutcomes.Count;Scope=$shopScope;CapturesRequested=[bool]$CaptureUI;BuildRequested=[bool]$BuildWindows;LegacyReportBackup=$shopBackup;Methods=@($shopOutcomes)} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $shopReport -Encoding utf8
}
if(@($shopOutcomes | Where-Object {-not $_.Passed}).Count -gt 0){throw 'Functional failures recorded; regression is NOT certified. See versioned regression report.'}
