param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskDocs=[IO.Path]::GetFullPath("$taskRoot/Docs")+'\'
$taskMain="$taskRoot/Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082"
$taskSupplement="$taskRoot/Docs/0.114.0/ReportBackups/b9e0b1698c1e4523aa64c825686b6f3b"
$taskOutput="$taskRoot/Docs/0.114.0/InterruptedRecovery/$([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))"
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite recovery evidence.'}
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count){throw 'Owned validation must be stopped before report recovery.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskStart=[DateTime]::Parse('2026-10-20T13:32:56Z').ToUniversalTime()
$taskCutoff=[DateTime]::Parse('2026-10-20T15:05:00Z').ToUniversalTime()
$taskRows=[Collections.Generic.List[object]]::new()
$taskSupplementPaths=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
function Recover-TaskFile([IO.FileInfo]$Source,[string]$Backup,[bool]$ProvenSnapshot){
    $taskRelative=$Source.FullName.Substring($Backup.Length+1)
    $taskTarget=[IO.Path]::GetFullPath((Join-Path $taskRoot $taskRelative))
    if(-not $taskTarget.StartsWith($taskDocs,[StringComparison]::OrdinalIgnoreCase) -or $taskRelative -match '^Docs\\0\.114\.0\\|\\(ReportBackups|LegacyReports|HostChecks|ManagedCompile)\\'){throw 'Recovery target outside allowed legacy reports.'}
    $taskExpected=(Get-FileHash -LiteralPath $Source.FullName).Hash
    $taskCurrent=if(Test-Path -LiteralPath $taskTarget -PathType Leaf){Get-Item -LiteralPath $taskTarget}else{$null}
    $taskActual=if($taskCurrent){(Get-FileHash -LiteralPath $taskTarget).Hash}else{$null}
    $taskState='Unchanged'
    if($taskActual -ne $taskExpected){
        if($taskCurrent -and $taskCurrent.LastWriteTimeUtc -gt $taskCutoff){$taskState='AmbiguousLaterEditNotOverwritten'}
        elseif(-not $ProvenSnapshot -and (-not $taskCurrent -or $taskCurrent.CreationTimeUtc -ge $taskStart)){$taskState='UnknownPreRunPresenceNotRestored'}
        else {
            if($taskCurrent){
                $taskFresh=Join-Path "$taskOutput/Fresh" $taskRelative
                New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskFresh)) -Force | Out-Null
                Copy-Item -LiteralPath $taskTarget -Destination $taskFresh
                if((Get-FileHash -LiteralPath $taskFresh).Hash -ne $taskActual){throw 'Fresh report copy mismatch.'}
            }
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskTarget)) -Force | Out-Null
            Copy-Item -LiteralPath $Source.FullName -Destination $taskTarget -Force
            if((Get-FileHash -LiteralPath $taskTarget).Hash -ne $taskExpected){throw 'Restored report mismatch.'}
            $taskState=if($ProvenSnapshot){'RestoredProvenSupplement'}else{'RestoredExistingBeforeRunByCreationTime'}
        }
    }
    $taskRows.Add([pscustomobject]@{Path=$taskTarget;Backup=$Source.FullName;SnapshotSHA256=$taskExpected;InterruptedSHA256=$taskActual;State=$taskState})
}
foreach($taskFile in (Get-ChildItem -LiteralPath $taskSupplement -Recurse -File)){
    [void]$taskSupplementPaths.Add($taskFile.FullName.Substring($taskSupplement.Length+1))
    Recover-TaskFile $taskFile $taskSupplement $true
}
foreach($taskFile in (Get-ChildItem -LiteralPath $taskMain -Recurse -File)){
    $taskRelative=$taskFile.FullName.Substring($taskMain.Length+1)
    if($taskRelative -notmatch '^Docs\\0\.[^\\]+\\' -or $taskRelative -match '\\(ReportBackups|LegacyReports|HostChecks|ManagedCompile)\\' -or $taskSupplementPaths.Contains($taskRelative)){continue}
    $taskTarget=Join-Path $taskRoot $taskRelative
    if(Test-Path -LiteralPath $taskTarget -PathType Leaf){Recover-TaskFile $taskFile $taskMain $false}
}
$taskRows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath "$taskOutput/files.json" -Encoding utf8
$taskSummary=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$taskRows.Count;States=@($taskRows|Group-Object State|Select-Object Name,Count);InitialRestorationFullyCertified=$false;Caveat='Initial abrupt stop did not write its snapshot map/finally result. Supplement is exact; main uses only pre-run existing files by creation time. Later edits are not overwritten and deleted old trees are not resurrected.'}
$taskSummary | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$taskOutput/result.json" -Encoding utf8
$taskSummary | ConvertTo-Json -Depth 5
