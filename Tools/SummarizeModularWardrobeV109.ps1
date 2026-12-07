param([string]$Version='0.109.0')
$ErrorActionPreference='Stop'
$wardrobeRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$wardrobeDocs=Join-Path $wardrobeRoot "Docs/$Version"
$wardrobeOut=Join-Path $wardrobeDocs ('FinalReports/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $wardrobeOut){throw 'Never overwrite final evidence.'}
New-Item -ItemType Directory -Path $wardrobeOut|Out-Null
$wardrobeResults=@(Get-ChildItem -LiteralPath (Join-Path $wardrobeDocs 'HostChecks') -Directory|Sort-Object Name|ForEach-Object {
    $wardrobeFile=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $wardrobeFile){
        $wardrobeResult=Get-Content -LiteralPath $wardrobeFile -Raw|ConvertFrom-Json
        $wardrobeMemory=Import-Csv -LiteralPath (Join-Path $_.FullName 'host.csv')
        [pscustomobject]@{Method=$wardrobeResult.Method;Folder=$_.FullName;Passed=($wardrobeResult.ExitCode -eq 0 -and -not $wardrobeResult.StopReason);ExitCode=$wardrobeResult.ExitCode;StopReason=$wardrobeResult.StopReason;ElapsedSeconds=$wardrobeResult.ElapsedSeconds;MaximumHostCommit=($wardrobeMemory|ForEach-Object {[int]$_.CommitPercent}|Measure-Object -Maximum).Maximum;MaximumPrivateMiB=($wardrobeMemory|ForEach-Object {[int]$_.UnityPrivateMB}|Measure-Object -Maximum).Maximum;Log=$wardrobeResult.Log}
    }
})
$wardrobeLatest=@($wardrobeResults|Group-Object Method|ForEach-Object {$_.Group|Select-Object -Last 1})
$wardrobeLatest|Export-Csv -LiteralPath (Join-Path $wardrobeOut 'latest-methods.csv') -NoTypeInformation -Encoding utf8
$wardrobeResults|Export-Csv -LiteralPath (Join-Path $wardrobeOut 'all-attempts.csv') -NoTypeInformation -Encoding utf8
$wardrobePriorFile=Join-Path $wardrobeRoot 'Docs/0.108.0/regression-consolidated.json'
$wardrobePrior=if(Test-Path -LiteralPath $wardrobePriorFile){Get-Content -LiteralPath $wardrobePriorFile -Raw|ConvertFrom-Json}else{$null}
function Read-WardrobeEnvironmentFailure([string]$Log){
    if(-not $Log -or -not (Test-Path -LiteralPath $Log)){return $null}
    $wardrobeAttempt=Split-Path -Parent $Log
    $wardrobeHostFile=Join-Path $wardrobeAttempt 'host.csv'
    if(-not (Test-Path -LiteralPath $wardrobeHostFile)){return $null}
    $wardrobeHost=@(Import-Csv -LiteralPath $wardrobeHostFile)
    if(-not $wardrobeHost.Count){return $null}
    $wardrobeStart=[DateTimeOffset]::Parse($wardrobeHost[0].Utc).UtcDateTime
    $wardrobeEnd=[DateTimeOffset]::Parse($wardrobeHost[-1].Utc).UtcDateTime.AddSeconds(5)
    $wardrobeVersionRoot=Split-Path -Parent (Split-Path -Parent $wardrobeAttempt)
    $wardrobeCandidates=@(Get-ChildItem -LiteralPath $wardrobeVersionRoot -Directory -Filter 'EnvironmentRegression-*'|Where-Object {
        $wardrobeCaptureTime=[DateTime]::MinValue
        if([DateTime]::TryParseExact($_.Name.Substring('EnvironmentRegression-'.Length),'yyyyMMdd-HHmmss',[Globalization.CultureInfo]::InvariantCulture,[Globalization.DateTimeStyles]::AssumeUniversal -bor [Globalization.DateTimeStyles]::AdjustToUniversal,[ref]$wardrobeCaptureTime)){
            $wardrobeCaptureTime -ge $wardrobeStart -and $wardrobeCaptureTime -le $wardrobeEnd
        }
    })
    if($wardrobeCandidates.Count -ne 1){return $null}
    $wardrobeCaptureResult=Join-Path $wardrobeCandidates[0].FullName 'headless-result.txt'
    if(-not (Test-Path -LiteralPath $wardrobeCaptureResult)){return $null}
    [pscustomobject]@{Path=$wardrobeCaptureResult;Lines=@(Select-String -LiteralPath $wardrobeCaptureResult -Pattern '^System.InvalidOperationException:'|ForEach-Object {$_.Line.Trim()})}
}
$wardrobeSignatures=@(foreach($wardrobeFailed in $wardrobeLatest|Where-Object {-not $_.Passed}){
    $wardrobeLines=@(Select-String -LiteralPath $wardrobeFailed.Log -Pattern '^InvalidOperationException:|^(NullReferenceException|ArgumentException|IOException):|^[A-Z0-9_]+_(SCENE_)?FAIL |error CS[0-9]'|ForEach-Object {$_.Line.Trim()}|Select-Object -First 8)
    $wardrobeOld=@($wardrobePrior.Failures|Where-Object {$_.Method -eq $wardrobeFailed.Method}|Select-Object -First 1)
    $wardrobeOldSignatures=if($wardrobeOld.Count){@($wardrobeOld[0].Signature|ForEach-Object {$_.Trim()})}else{@()}
    $wardrobeSupplement=$null;$wardrobePriorSupplement=$null
    # This legacy coroutine writes its failure to a timed result, not the Unity log.
    # Only use the unique result within this exact attempt's host time interval.
    if($wardrobeFailed.Method -eq 'V103PlayModeChecks.RunCurrentVersionHeadlessBatch'){
        $wardrobeSupplement=Read-WardrobeEnvironmentFailure $wardrobeFailed.Log
        if($wardrobeSupplement){$wardrobeLines+=@($wardrobeSupplement.Lines)}
        if($wardrobeOld.Count){$wardrobePriorSupplement=Read-WardrobeEnvironmentFailure $wardrobeOld[0].Log}
        if($wardrobePriorSupplement){$wardrobeOldSignatures+=@($wardrobePriorSupplement.Lines)}
    }
    $wardrobeSame=($wardrobeLines.Count -gt 0 -and @($wardrobeLines|Where-Object {$_ -in $wardrobeOldSignatures}).Count -gt 0)
    [pscustomobject]@{Method=$wardrobeFailed.Method;StopReason=$wardrobeFailed.StopReason;Signatures=$wardrobeLines;Log=$wardrobeFailed.Log;SupplementalResult=$wardrobeSupplement.Path;PriorSupplementalResult=$wardrobePriorSupplement.Path;SameV108Signature=$wardrobeSame;V108Signature=$wardrobeOldSignatures;HistoricalClassification=$(if($wardrobeSame){'At least one exact assertion signature also failed in retained v0.108.0 evidence; not fixed or approved.'}else{'Unclassified; no exact equivalent prior signature certified.'})}
})
$wardrobeSignatures|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $wardrobeOut 'failure-signatures.json') -Encoding utf8
$wardrobeReports=@(Get-ChildItem -LiteralPath $wardrobeDocs -Filter 'regression-*.json'|Sort-Object Name|ForEach-Object {Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json})
if($wardrobeReports.Count){
    $wardrobeCovered=@{}
    foreach($wardrobeReport in $wardrobeReports){
        # Only runner reports have Expected; ignore a previously generated consolidation.
        if($null -eq $wardrobeReport.Expected){continue}
        foreach($wardrobeOutcome in $wardrobeReport.Methods){$wardrobeCovered[$wardrobeOutcome.Method]=$wardrobeOutcome}
    }
    $wardrobeConsolidated=@(foreach($wardrobeMethod in $wardrobeCovered.Keys|Sort-Object){
        $wardrobeOutcome=$wardrobeCovered[$wardrobeMethod]
        $wardrobeHostResult=$wardrobeLatest|Where-Object Method -EQ $wardrobeMethod|Select-Object -First 1
        $wardrobeFailure=$wardrobeSignatures|Where-Object Method -EQ $wardrobeMethod|Select-Object -First 1
        [pscustomobject]@{Method=$wardrobeMethod;Passed=[bool]$wardrobeOutcome.Passed;Interrupted=([bool]$wardrobeHostResult.StopReason -and -not $wardrobeOutcome.Passed);Reason=$wardrobeOutcome.Reason;Log=$wardrobeHostResult.Log;Failure=$wardrobeFailure}
    })
    $wardrobeNotReached=@('V107PlayModeChecks.RunBatch','V108AttachmentsPlayModeChecks.RunBatch','V108DemoSceneChecks.RunBatch','V109FaceDomainChecks.RunBatch','V109WardrobeDomainChecks.RunBatch','V109FacePlayModeChecks.RunBatch','V109WardrobePlayModeChecks.RunBatch','V109AuthoringChecks.RunBatch'|Where-Object {-not $wardrobeCovered.ContainsKey($_)})
    $wardrobeExpected=($wardrobeReports|ForEach-Object {$_.Expected}|Measure-Object -Maximum).Maximum
    [pscustomobject]@{Version=$Version;Expected=$wardrobeExpected;Covered=$wardrobeConsolidated.Count;Passed=@($wardrobeConsolidated|Where-Object Passed).Count;FunctionalFailures=@($wardrobeConsolidated|Where-Object {-not $_.Passed -and -not $_.Interrupted}).Count;Interrupted=@($wardrobeConsolidated|Where-Object Interrupted).Count;NotReachedInRegisteredSeries=$wardrobeNotReached;CoverageListComplete=($wardrobeExpected -eq ($wardrobeConsolidated.Count+$wardrobeNotReached.Count));Scope='Registered runner series only. Earlier specific V109 passes remain separate evidence, not invented final reruns. Not whole-project certification.';Methods=$wardrobeConsolidated}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $wardrobeOut 'regression-consolidated.json') -Encoding utf8
}
[pscustomobject]@{Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Scope='All retained host attempts; latest per method, not assertion totals or whole-project certification.';DistinctMethods=$wardrobeLatest.Count;Passed=@($wardrobeLatest|Where-Object Passed).Count;Failed=@($wardrobeLatest|Where-Object {-not $_.Passed}).Count;Methods=$wardrobeLatest;RegressionReports=$wardrobeReports;PriorReportAvailable=($null -ne $wardrobePrior)}|ConvertTo-Json -Depth 9|Set-Content -LiteralPath (Join-Path $wardrobeOut 'summary.json') -Encoding utf8
$wardrobePaths=@('Assets/Scripts/Visuals/CharacterVisualProfile.cs','Assets/Scripts/Visuals/ModularCharacterDefinition.cs','Assets/Scripts/Visuals/ModularCharacterView.cs','Assets/Scripts/ModularWardrobeCatalog.cs','Assets/Scripts/ModularWardrobeDemo.cs','Assets/Editor/ModularGarmentImporter.cs','Assets/Resources/VisualDefinitions/ManhwaSlice.asset','Assets/Scripts/GachaUI.cs','Assets/Editor/InfiniteGachaBuild.cs','Tools/Blender/transfer_weights.py','Tools/AssetIntegration/MakeUnweightedClothingV109.py','Tools/RecordModularAttachmentsPreservationV109.ps1','Tools/ValidateTeamPreparationRemake.ps1','Tools/SummarizeModularWardrobeV109.ps1')
$wardrobeFiles=@(foreach($wardrobePath in $wardrobePaths){Get-Item -LiteralPath (Join-Path $wardrobeRoot $wardrobePath)})
$wardrobeFiles+=@(foreach($wardrobePath in $wardrobePaths){if($wardrobePath.StartsWith('Assets/') -and (Test-Path -LiteralPath (Join-Path $wardrobeRoot ($wardrobePath+'.meta')))){Get-Item -LiteralPath (Join-Path $wardrobeRoot ($wardrobePath+'.meta'))}})
$wardrobeFiles+=@(Get-ChildItem -LiteralPath (Join-Path $wardrobeRoot 'Assets/Editor') -File|Where-Object Name -Like 'V109*')
$wardrobeFiles+=@(Get-ChildItem -LiteralPath (Join-Path $wardrobeRoot 'Assets/Resources/ModularAttachmentsV109') -Recurse -File)
$wardrobeFiles+=@(Get-ChildItem -LiteralPath (Join-Path $wardrobeRoot 'Assets/Scenes') -File|Where-Object Name -Like 'ModularWardrobeV109*')
$wardrobeFiles|Sort-Object FullName -Unique|ForEach-Object {[pscustomobject]@{Path=$_.FullName.Substring($wardrobeRoot.Length+1);Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}}|Export-Csv -LiteralPath (Join-Path $wardrobeOut 'changed-artifacts.csv') -NoTypeInformation -Encoding utf8
Write-Output "Final evidence index: $wardrobeOut"
