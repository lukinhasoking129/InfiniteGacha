param([switch]$SourceOnly,[switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$HeadlessOnly,[string]$Version='0.100.0')
$ErrorActionPreference='Stop'
& (Join-Path $PSScriptRoot 'TestNavigationRemakeSource.ps1') -Version $Version
if($SourceOnly){return}
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version $Version
foreach($method in @('V100DomainChecks.RunBatch','V100PlayModeChecks.RunHeadlessBatch')){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method $method -NoGraphics -Version $Version -TimeoutSeconds 900
}
if($FullSuite){
    # Existing orchestrator preserves old reports and contains the historical registry.
    & (Join-Path $PSScriptRoot 'ValidateTeamPreparationRemake.ps1') -FullSuite -HeadlessOnly:$HeadlessOnly -ContinueFunctionalFailures -Version $Version
    # Recent runners also write fixed versioned paths. Never overwrite older evidence.
    $navigationProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
    $navigationLegacy=Join-Path $navigationProject 'Docs/0.99.1'
    $navigationReportStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
    $navigationBackup=Join-Path ([IO.Path]::GetTempPath()) ('InfiniteGacha-NavigationReports-'+[guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $navigationBackup | Out-Null
    $navigationOriginals=@(Get-ChildItem -LiteralPath $navigationLegacy -Recurse -File)
    foreach($navigationFile in $navigationOriginals){
        $navigationRelative=$navigationFile.FullName.Substring($navigationLegacy.Length+1)
        $navigationCopy=Join-Path $navigationBackup $navigationRelative
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($navigationCopy)) -Force | Out-Null
        Copy-Item -LiteralPath $navigationFile.FullName -Destination $navigationCopy
    }
    try {
        foreach($method in @('V099DomainChecks.RunPolishBatch','V0991DomainChecks.RunBatch','V099PlayModeChecks.RunPolishHeadlessBatch')){
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method $method -NoGraphics -Version $Version -TimeoutSeconds 900
        }
    } finally {
        foreach($navigationFile in $navigationOriginals){
            $navigationRelative=$navigationFile.FullName.Substring($navigationLegacy.Length+1)
            $navigationCopy=Join-Path $navigationBackup $navigationRelative
            if((Test-Path -LiteralPath $navigationFile.FullName) -and (Get-FileHash -LiteralPath $navigationFile.FullName).Hash -ne (Get-FileHash -LiteralPath $navigationCopy).Hash){
                $navigationFresh=Join-Path $navigationProject "Docs/$Version/LegacyReports/$navigationReportStamp/0.99.1/$navigationRelative"
                New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($navigationFresh)) -Force | Out-Null
                Copy-Item -LiteralPath $navigationFile.FullName -Destination $navigationFresh -Force
                Copy-Item -LiteralPath $navigationCopy -Destination $navigationFile.FullName -Force
            }
        }
    }
}
if($CaptureUI -and -not $HeadlessOnly){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method V100PlayModeChecks.RunBatch -Version $Version -TimeoutSeconds 900}
if($BuildWindows -and -not $HeadlessOnly){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method InfiniteGachaBuild.BuildWindowsBatch -Version $Version -TimeoutSeconds 900}
if($HeadlessOnly -and ($CaptureUI -or $BuildWindows)){Write-Output 'Captures/player build omitted explicitly by HeadlessOnly; NOT validated.'}
