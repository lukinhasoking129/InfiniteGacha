param([switch]$FullSuite,[switch]$AffectedSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$FreshFtue,[switch]$HeadlessOnly,[switch]$ContinueFunctionalFailures,[string]$Version='0.98.1',[string]$ResumeFromStamp,[string]$ResumeLegacyBackup,[string[]]$AdditionalReportBackups,[string[]]$OnlyMethods,[ValidateRange(2,20)][int]$MinimumFreeDiskGiB=10,[string]$HistoricalRegistry='Docs/0.93.0/regression-final.json',[string]$GoldenBaseline)
$ErrorActionPreference='Stop'
$shopProjectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$shopReportRoot=Join-Path $shopProjectRoot "Docs/$Version"
New-Item -ItemType Directory -Path $shopReportRoot -Force | Out-Null
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version $Version
$shopDomain='V098DomainChecks.RunBatch'
$shopJobs=@($shopDomain,'V098PlayModeChecks.RunHeadlessBatch','V098PlayModeChecks.RunRobustnessBatch','V0981PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
if($CaptureUI){$shopJobs+=[pscustomobject]@{Method='V098PlayModeChecks.RunBatch';NoGraphics=$false}}
if($AffectedSuite){
    $shopJobs+=@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch','V066DomainChecks.RunBatch','V067DomainChecks.RunBatch','V069DomainChecks.RunBatch','V070DomainChecks.RunBatch','V079DomainChecks.RunBatch','V079PlayModeChecks.RunHeadlessBatch','V080DomainChecks.RunBatch','V080PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V069PlayModeChecks.RunBatch','V070PlayModeChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($FullSuite){
    # An explicitly supplied preserved registry can be used when the owner has
    # deleted old Docs for space. Never recreate that deleted evidence or infer PASS.
    $shopRegistryPath=if([IO.Path]::IsPathRooted($HistoricalRegistry)){$HistoricalRegistry}else{Join-Path $shopProjectRoot $HistoricalRegistry}
    $shopHistorical=Get-Content -LiteralPath $shopRegistryPath -Raw | ConvertFrom-Json
    if(-not $shopHistorical.Methods -or @($shopHistorical.Methods|Where-Object {-not $_.Method -or $null -eq $_.NoGraphics}).Count){throw 'Invalid preserved historical method registry.'}
    $shopRegistryHash=(Get-FileHash -LiteralPath $shopRegistryPath).Hash
    $shopJobs+=@($shopHistorical.Methods|Where-Object {$_.Method -ne 'InfiniteGachaBuild.BuildWindowsBatch'})
    $shopJobs+=@('V097DomainChecks.RunRegressionBatch','V0971DomainChecks.RunBatch','V097PlayModeChecks.RunHeadlessBatch','V094DomainChecks.RunBatch','V0941DomainChecks.RunBatch','V095DomainChecks.RunBatch','V0951DomainChecks.RunBatch','V095PlayModeChecks.RunHeadlessBatch','V0951PlayModeChecks.RunHeadlessBatch','V096DomainChecks.RunBatch','V0961DomainChecks.RunBatch','V096PlayModeChecks.RunPolishHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V099DomainChecks.RunBatch','V0991DomainChecks.RunBatch','V099PlayModeChecks.RunPolishHeadlessBatch','V100DomainChecks.RunBatch','V1002DomainChecks.RunBatch','V100PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V062PlayModeChecks.RunBatch','V070PlayModeChecks.RunBatch','V085PlayModeChecks.RunBatch','V1001PlayModeChecks.RunBatch','V1002PlayModeChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($FullSuite -or $FreshFtue){$shopJobs+=@('V054PlayModeChecks.RunFreshBatch','V054PlayModeChecks.RunFreshTouchBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})}
if($Version -in @('0.101.1','0.102.0','0.102.1','0.103.0','0.104.0','0.105.0','0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=@('V101DomainChecks.RunBatch','V1011DomainChecks.RunBatch','V1011PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    if($CaptureUI){$shopJobs+=[pscustomobject]@{Method='V1011PlayModeChecks.RunBatch';NoGraphics=$false}}
}
if($BuildWindows){$shopJobs+=[pscustomobject]@{Method='V056DomainChecks.RunBatch';NoGraphics=$true};$shopJobs+=[pscustomobject]@{Method='InfiniteGachaBuild.BuildWindowsBatch';NoGraphics=$false}}
if($Version -in @('0.102.0','0.102.1','0.103.0','0.104.0','0.105.0','0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=[pscustomobject]@{Method='V102DomainChecks.RunBatch';NoGraphics=$true}
    $shopHudMethods=if($Version -in @('0.102.1','0.103.0','0.104.0','0.105.0','0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){@('V102CombatHudChecks.RunPolishBatch','V102CombatHudChecks.RunPolishTouchBatch')}else{@('V102CombatHudChecks.RunBatch','V102CombatHudChecks.RunTouchBatch')}
    $shopJobs+=@($shopHudMethods|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($Version -eq '0.103.0'){
    $shopJobs+=@('V103DomainChecks.RunBatch','V103PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    if($CaptureUI){$shopJobs+=[pscustomobject]@{Method='V103PlayModeChecks.RunBatch';NoGraphics=$false}}
}
if($Version -in @('0.104.0','0.105.0','0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=@('V103DomainChecks.RunTextureRevisionBatch','V1031DomainChecks.RunCurrentVersionBatch','V103PlayModeChecks.RunCurrentVersionHeadlessBatch','V104DomainChecks.RunBatch','V104PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    if($CaptureUI){$shopJobs+=@('V103PlayModeChecks.RunTextureRevisionBatch','V104PlayModeChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})}
}
if($Version -in @('0.105.0','0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=@('V1041DomainChecks.RunBatch','V105DomainChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V1041PlayModeChecks.RunBatch','V105PlayModeChecks.RunBatch','V105IntegrationChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($Version -in @('0.106.0','0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=[pscustomobject]@{Method='V106DomainChecks.RunBatch';NoGraphics=$true}
    $shopJobs+=[pscustomobject]@{Method='V106PlayModeChecks.RunBatch';NoGraphics=$false}
}
if($Version -in @('0.107.0','0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=[pscustomobject]@{Method='V107DomainChecks.RunBatch';NoGraphics=$true}
    $shopJobs+=[pscustomobject]@{Method='V107PlayModeChecks.RunBatch';NoGraphics=$false}
}
if($Version -in @('0.108.0','0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=@('V108HairDomainChecks.RunBatch','V108AttachmentsDomainChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V108HairPlayModeChecks.RunBatch','V108AttachmentsPlayModeChecks.RunBatch','V108DemoSceneChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($Version -in @('0.109.0','0.110.0','0.111.0','0.111.1')){
    $shopJobs+=@('V109FaceDomainChecks.RunBatch','V109WardrobeDomainChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $shopJobs+=@('V109FacePlayModeChecks.RunBatch','V109WardrobePlayModeChecks.RunBatch','V109AuthoringChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($Version -in @('0.110.0','0.111.0','0.111.1')){
    $shopJobs+=[pscustomobject]@{Method='V110DomainChecks.RunBatch';NoGraphics=$true}
    $shopJobs+=@('V110PlayModeChecks.RunBatch','V110PlayModeChecks.RunArenaBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($Version -in @('0.111.0','0.111.1')){
    $shopJobs+=[pscustomobject]@{Method='V111DomainChecks.RunBatch';NoGraphics=$true}
    if($CaptureUI){$shopJobs+=@('V111PlayModeChecks.RunBatch','V111PlayModeChecks.RunIntegrationBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})}
}
$shopUnique=[Collections.Generic.HashSet[string]]::new()
if($Version -eq '0.111.1'){$shopJobs+=[pscustomobject]@{Method='V1111DomainChecks.RunBatch';NoGraphics=$true}}
$shopJobs=@($shopJobs|Where-Object {$shopUnique.Add($_.Method)})
if($OnlyMethods){
    foreach($shopRequested in $OnlyMethods){if($shopRequested -notin $shopJobs.Method){throw "Unregistered method: $shopRequested"}}
    $shopJobs=@($shopJobs|Where-Object {$_.Method -in $OnlyMethods})
}
$shopSkipped=@()
if($HeadlessOnly){$shopSkipped=@($shopJobs|Where-Object {-not $_.NoGraphics}|ForEach-Object {[pscustomobject]@{Method=$_.Method;Reason='Excluded by HeadlessOnly; NOT validated in this run'}});$shopJobs=@($shopJobs|Where-Object {$_.NoGraphics})}
$shopOutcomes=[Collections.Generic.List[object]]::new()
$shopStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$shopReport=Join-Path $shopReportRoot "regression-$shopStamp.json"
# Legacy runners have fixed report paths. Preserve existing versioned text
# reports/captures, including uncommitted user data, and keep fresh evidence separately.
$shopBackup=if($ResumeLegacyBackup){[IO.Path]::GetFullPath($ResumeLegacyBackup)}else{Join-Path $shopReportRoot ('ReportBackups/'+[guid]::NewGuid().ToString('N'))}
$shopMissingBackups=[Collections.Generic.List[string]]::new()
if($ResumeLegacyBackup -and -not (Test-Path -LiteralPath (Join-Path $shopBackup 'Docs'))){throw 'Missing interrupted-run report backup; cannot resume safely.'}
New-Item -ItemType Directory -Path $shopBackup -Force | Out-Null
$shopLegacyVersions=@('0.45.4','0.54.0','0.66.0','0.67.0','0.69.0','0.70.0','0.79.0','0.80.0')
$shopOriginals=@(Get-ChildItem -LiteralPath (Join-Path $shopProjectRoot 'Docs') -Recurse -File | Where-Object {
    $shopRelative=$_.FullName.Substring($shopProjectRoot.Length+1)
    $shopRelative -match '^Docs\\0\.[^\\]+\\' -and
    # These archived trees are immutable; historical runners never write into them.
    # Preserve them in place rather than recursively duplicating old backup trees.
    $shopRelative -notmatch '^Docs\\0\.[^\\]+\\(ReportBackups|LegacyReports|HostChecks|ManagedCompile)\\' -and
    ($FullSuite -or $shopLegacyVersions -contains ($shopRelative -split '\\')[1]) -and
    $_.FullName -notlike "$shopReportRoot\*" -and $_.Extension -in $(if($HeadlessOnly){@('.json','.txt','.csv','.md')}else{@('.json','.txt','.csv','.md','.png','.jpg')})
})
# Snapshot only files present NOW. The owner may have deleted old reports
# between runs; resuming must not resurrect that entire archived tree.
$shopSnapshotCopies=@{}
$shopSupplementalBackup=$null
$shopExistingSnapshots=@{}
if($ResumeLegacyBackup -or $AdditionalReportBackups){
    $shopSnapshotRoots=@($shopBackup)+@($AdditionalReportBackups|Where-Object {$_})
    foreach($shopSnapshotRoot in $shopSnapshotRoots){
        if(-not (Test-Path -LiteralPath (Join-Path $shopSnapshotRoot 'Docs'))){throw 'Additional report backup missing; no snapshots changed.'}
    }
    foreach($shopFile in $shopOriginals){
        $shopOriginalHash=(Get-FileHash -LiteralPath $shopFile.FullName).Hash
        foreach($shopSnapshotRoot in $shopSnapshotRoots){
            $shopExistingCopy=Join-Path $shopSnapshotRoot $shopFile.FullName.Substring($shopProjectRoot.Length+1)
            if((Test-Path -LiteralPath $shopExistingCopy) -and (Get-FileHash -LiteralPath $shopExistingCopy).Hash -eq $shopOriginalHash){
                $shopExistingSnapshots[$shopFile.FullName]=$shopExistingCopy;break
            }
        }
    }
}
$shopCopiesNeeded=@($shopOriginals|Where-Object {-not $shopExistingSnapshots.ContainsKey($_.FullName)})
# Keep the same disk reserve before copying historical evidence, not just
# when each Unity process starts. Headless backups omit image files explicitly.
if($shopCopiesNeeded.Count -gt 0){
    $shopBackupBytes=($shopCopiesNeeded | Measure-Object -Property Length -Sum).Sum
    $shopDisk=Get-PSDrive -Name ([IO.Path]::GetPathRoot($shopProjectRoot).Substring(0,1))
    if(($shopDisk.Free-$shopBackupBytes) -lt ($MinimumFreeDiskGiB*1GB)){throw "Historical report backup would breach the $MinimumFreeDiskGiB GiB disk reserve; no originals copied or modified."}
}
foreach($shopFile in $shopOriginals){
    $shopRelative=$shopFile.FullName.Substring($shopProjectRoot.Length+1)
    $shopCopy=Join-Path $shopBackup $shopRelative
    if($shopExistingSnapshots.ContainsKey($shopFile.FullName)){
        $shopSnapshotCopies[$shopFile.FullName]=$shopExistingSnapshots[$shopFile.FullName]
        continue
    }
    if($ResumeLegacyBackup){
        if(-not $shopSupplementalBackup){$shopSupplementalBackup=Join-Path $shopReportRoot ('ReportBackups/'+[guid]::NewGuid().ToString('N'))}
        $shopCopy=Join-Path $shopSupplementalBackup $shopRelative
    }
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($shopCopy)) -Force | Out-Null
    if(Test-Path -LiteralPath $shopCopy){throw "Never overwrite an existing report snapshot: $shopCopy"}
    Copy-Item -LiteralPath $shopFile.FullName -Destination $shopCopy
    if((Get-FileHash -LiteralPath $shopFile.FullName).Hash -ne (Get-FileHash -LiteralPath $shopCopy).Hash){throw "Report backup verification failed: $shopRelative"}
    $shopSnapshotCopies[$shopFile.FullName]=$shopCopy
}
try {
    foreach($shopJob in $shopJobs){
        if($ResumeFromStamp){
            $shopRecorded=Get-ChildItem -LiteralPath (Join-Path $shopReportRoot 'HostChecks') -Directory | Where-Object {$_.Name.Substring(0,15) -ge $ResumeFromStamp} | Sort-Object Name -Descending | ForEach-Object {
                $shopResultFile=Join-Path $_.FullName 'result.json'
                if(Test-Path -LiteralPath $shopResultFile){Get-Content -LiteralPath $shopResultFile -Raw | ConvertFrom-Json}
            } | Where-Object {$_.Method -eq $shopJob.Method -and $_.ExitCode -eq 0 -and -not $_.StopReason} | Select-Object -First 1
            if($shopRecorded){
                $shopOutcomes.Add([pscustomobject]@{Method=$shopJob.Method;Passed=$true;Reason='Resumed: completed isolated result retained';Evidence=$shopRecorded.Log})
                Write-Output "Resultado anterior preservado: $($shopJob.Method)";continue
            }
        }
        Write-Output "Validando $($shopJob.Method) ($($shopOutcomes.Count+1)/$($shopJobs.Count))"
        try {
            $shopStress=$shopJob.Method -match '^V0(83|89|96)PlayModeChecks\.Run(Polish)?(Headless|Baseline)?Batch$'
            $shopGolden=if($shopJob.Method -eq 'V0454GoldenMasterChecks.RunBatch'){$GoldenBaseline}else{$null}
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $shopProjectRoot -Method $shopJob.Method -Version $Version -NoGraphics:$shopJob.NoGraphics -ResidentTrafficStress:$shopStress -TimeoutSeconds 900 -MinimumFreeDiskGiB $MinimumFreeDiskGiB -GoldenBaseline $shopGolden
            $shopOutcomes.Add([pscustomobject]@{Method=$shopJob.Method;Passed=$true;Reason=$null})
            [pscustomobject]@{Version=$Version;Expected=$shopJobs.Count;Covered=$shopOutcomes.Count;Methods=@($shopOutcomes);LegacyReportBackup=$shopBackup;State='Running; NOT final certification'} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $shopReport -Encoding utf8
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
        $shopCopy=$shopSnapshotCopies[$shopFile.FullName]
        if(-not (Test-Path -LiteralPath $shopCopy)){
            $shopMissingBackups.Add($shopRelative)
            Write-Warning "Backup missing; original restoration NOT certified: $shopRelative"
            continue
        }
        if(-not (Test-Path -LiteralPath $shopFile.FullName)){
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($shopFile.FullName)) -Force | Out-Null
            Copy-Item -LiteralPath $shopCopy -Destination $shopFile.FullName -Force
        }elseif((Get-FileHash -LiteralPath $shopFile.FullName).Hash -ne (Get-FileHash -LiteralPath $shopCopy).Hash){
            $shopFresh=Join-Path $shopReportRoot ('LegacyReports/'+$shopStamp+'/'+$shopRelative.Substring(5))
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($shopFresh)) -Force | Out-Null
            Copy-Item -LiteralPath $shopFile.FullName -Destination $shopFresh -Force
            Copy-Item -LiteralPath $shopCopy -Destination $shopFile.FullName -Force
        }
    }
    $shopScope=if($FullSuite){'Historical registered suite plus recent remakes and fresh FTUE; not mobile certification'}elseif($AffectedSuite){'Final affected regression: teams/equipment/base/golden and optional fresh FTUE/build; NOT full historical suite'}else{'Team domain/projection, team PlayMode and optional fresh FTUE/build; NOT full historical suite'}
    if($HeadlessOnly){$shopScope+='; HEADLESS ONLY: graphic methods/FTUE/player build omitted explicitly'}
    if($OnlyMethods){$shopScope+='; explicit registered subset only'}
    [pscustomobject]@{Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Expected=$shopJobs.Count;Covered=$shopOutcomes.Count;Scope=$shopScope;HistoricalRegistry=$shopRegistryPath;HistoricalRegistrySha256=$shopRegistryHash;HeadlessOnly=[bool]$HeadlessOnly;SkippedGraphics=@($shopSkipped);CapturesRequested=[bool]$CaptureUI;BuildRequested=[bool]$BuildWindows;LegacyReportBackup=$shopBackup;AdditionalReportBackups=$AdditionalReportBackups;ReusedReportSnapshots=$shopExistingSnapshots.Count;NewReportCopies=$shopCopiesNeeded.Count;MinimumFreeDiskGiB=$MinimumFreeDiskGiB;SupplementalReportBackup=$shopSupplementalBackup;PreservedPresentFiles=$shopOriginals.Count;MissingBackups=@($shopMissingBackups);RestorationCertified=($shopMissingBackups.Count -eq 0);Methods=@($shopOutcomes)} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $shopReport -Encoding utf8
}
if($shopMissingBackups.Count -gt 0){throw 'Missing report backups; restoration is NOT certified. See versioned report.'}
if(@($shopOutcomes | Where-Object {-not $_.Passed}).Count -gt 0){throw 'Functional failures recorded; regression is NOT certified. See versioned regression report.'}
