param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[string]$ResumePassedReport,[switch]$ResumeUnchangedSceneEvidence,[string]$Version='0.96.0')
$ErrorActionPreference='Stop'
$hudProjectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$hudVersion=$Version
# A player build switches Bee to the player graph and can remove the Editor
# response files. Let Unity regenerate them under the same guards; never write Library.
if(-not (Test-Path -LiteralPath (Join-Path $hudProjectRoot 'Library/Bee/artifacts/1900b0aE.dag/Assembly-CSharp-Editor.rsp'))){
    Write-Output 'Preparando a compilação do Editor após o build de jogador.'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $hudProjectRoot -Method V096DomainChecks.RunBatch -Version $hudVersion -NoGraphics -TimeoutSeconds 900
}
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version $hudVersion
$hudJobs=@('V096DomainChecks.RunBatch','V096PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
if($Version -eq '0.96.1'){
    $hudJobs=@('V0961DomainChecks.RunBatch','V096DomainChecks.RunBatch','V096PlayModeChecks.RunPolishHeadlessBatch','V0454GoldenMasterChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
}
if($FullSuite){
    $hudPrevious=Get-Content -LiteralPath (Join-Path $hudProjectRoot 'Docs/0.93.0/regression-final.json') -Raw|ConvertFrom-Json
    $hudJobs+=@($hudPrevious.Methods|Where-Object {$_.Method -notin @('V056DomainChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch')})
    $hudJobs+=@('V094DomainChecks.RunBatch','V0941DomainChecks.RunBatch','V095DomainChecks.RunBatch','V0951DomainChecks.RunBatch','V095PlayModeChecks.RunHeadlessBatch','V0951PlayModeChecks.RunHeadlessBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $hudJobs+=@('V054PlayModeChecks.RunFreshBatch','V054PlayModeChecks.RunFreshTouchBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
}
if($CaptureUI){$hudJobs+=[pscustomobject]@{Method=$(if($Version -eq '0.96.1'){'V096PlayModeChecks.RunPolishBatch'}else{'V096PlayModeChecks.RunBatch'});NoGraphics=$false}}
if($FullSuite -or $BuildWindows){$hudJobs+=[pscustomobject]@{Method='V056DomainChecks.RunBatch';NoGraphics=$true}}
if($BuildWindows){$hudJobs+=[pscustomobject]@{Method='InfiniteGachaBuild.BuildWindowsBatch';NoGraphics=$false}}
$hudUnique=[Collections.Generic.HashSet[string]]::new()
$hudJobs=@($hudJobs|Where-Object {$hudUnique.Add($_.Method)})
$hudOutcomes=[Collections.Generic.List[object]]::new()
$hudReport=Join-Path $hudProjectRoot "Docs/$hudVersion/regression-$(Get-Date -Format 'yyyyMMdd-HHmmss').json"
$hudPassed=@{}
$hudRuntimeProof=$null
if($ResumeUnchangedSceneEvidence -and -not $ResumePassedReport){throw 'Scene evidence reuse requires an explicit prior report.'}
if($ResumePassedReport){
    $hudPrior=Get-Content -LiteralPath $ResumePassedReport -Raw|ConvertFrom-Json
    if($hudPrior.Version -ne $hudVersion){throw 'Resume report must belong to this HUD version.'}
    if($ResumeUnchangedSceneEvidence){
        $hudPriorName=[IO.Path]::GetFileName($ResumePassedReport)
        if($hudPriorName -notmatch '^regression-(\d{8}-\d{6})\.json$'){throw 'Prior report must have its original timestamped name.'}
        $hudPriorStart=[DateTime]::ParseExact($Matches[1],'yyyyMMdd-HHmmss',[Globalization.CultureInfo]::InvariantCulture).ToUniversalTime()
        $hudRuntimeFiles=@(Get-ChildItem -LiteralPath (Join-Path $hudProjectRoot 'Assets') -Recurse -File | Where-Object {$_.FullName -notmatch '\\Editor\\'})
        $hudRuntimeFiles+=@(Get-ChildItem -LiteralPath (Join-Path $hudProjectRoot 'ProjectSettings'),(Join-Path $hudProjectRoot 'Packages') -File)
        $hudChanged=@($hudRuntimeFiles|Where-Object {$_.LastWriteTimeUtc -gt $hudPriorStart})
        if($hudChanged.Count){throw ('Runtime assets/settings changed after the prior run; rerun scenes. '+($hudChanged.FullName -join ', '))}
        $hudHashLines=@($hudRuntimeFiles|Where-Object {$_.Extension -in @('.cs','.json','.unity','.asset','.shader','.mat')}|Sort-Object FullName|ForEach-Object {
            $_.FullName.Substring($hudProjectRoot.Length)+':'+(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash
        })
        $hudHashAlgorithm=[Security.Cryptography.SHA256]::Create()
        try {$hudRuntimeHash=[BitConverter]::ToString($hudHashAlgorithm.ComputeHash([Text.Encoding]::UTF8.GetBytes($hudHashLines -join "`n"))).Replace('-','')} finally {$hudHashAlgorithm.Dispose()}
        if($hudPrior.RuntimeProof -and $hudPrior.RuntimeProof.CodeDataSha256 -ne $hudRuntimeHash){throw 'Runtime fingerprint differs from the prior report; rerun scenes.'}
        $hudRuntimeProof=[pscustomobject]@{PriorRunStartUtc=$hudPriorStart.ToString('o');RuntimeFileCount=$hudRuntimeFiles.Count;AllRuntimeAssetTimestampsUnchanged=$true;CodeDataSha256=$hudRuntimeHash;Scope='All runtime asset/settings timestamps; content hash of C#/JSON/scenes/assets/shaders/materials. Editor fixture fixes are revalidated separately.'}
    }
    foreach($hudItem in $hudPrior.Methods){
        if($hudItem.Passed -and ($ResumeUnchangedSceneEvidence -or $hudItem.Method -match 'DomainChecks\.RunBatch$')){$hudPassed[$hudItem.Method]=$hudItem}
    }
}
try {
    foreach($hudJob in $hudJobs){
        # Never reuse final HUD/golden/build or the changed synthesis fixtures.
        $hudAlwaysRun=@('V0961DomainChecks.RunBatch','V096DomainChecks.RunBatch','V096PlayModeChecks.RunPolishHeadlessBatch','V096PlayModeChecks.RunPolishBatch','V096PlayModeChecks.RunHeadlessBatch','V096PlayModeChecks.RunBatch','V0454GoldenMasterChecks.RunBatch','V095DomainChecks.RunBatch','V0951DomainChecks.RunBatch','V056DomainChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch')
        if($hudPassed.ContainsKey($hudJob.Method) -and $hudJob.Method -notin $hudAlwaysRun){
            Write-Output "Evidência já executada nesta versão: $($hudJob.Method)"
            $hudOutcomes.Add([pscustomobject]@{Method=$hudJob.Method;Passed=$true;Reason=$null;ReusedEvidence=[IO.Path]::GetFullPath($ResumePassedReport)})
            continue
        }
        $hudStress=$hudJob.Method -match '^V0(83|89|96)PlayModeChecks\.Run(Polish)?(Headless|Baseline)?Batch$'
        Write-Output "Validando $($hudJob.Method) ($($hudOutcomes.Count+1)/$($hudJobs.Count))"
        try {
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $hudProjectRoot -Method $hudJob.Method -Version $hudVersion -NoGraphics:$hudJob.NoGraphics -ResidentTrafficStress:$hudStress -TimeoutSeconds 900
            $hudOutcomes.Add([pscustomobject]@{Method=$hudJob.Method;Passed=$true;Reason=$null})
        } catch {
            $hudOutcomes.Add([pscustomobject]@{Method=$hudJob.Method;Passed=$false;Reason=$_.Exception.Message})
            throw # No automatic retry, especially after a host-safety interruption.
        }
    }
} finally {
    $hudActuallyRun=@($hudOutcomes|Where-Object {-not $_.ReusedEvidence}).Count
    $hudScope=if($FullSuite){'Historical registered suite + recent remakes + fresh FTUE PC/touch; no device certification'}else{'HUD domains, HUD headless flows and golden only; NOT the complete historical suite'}
    [pscustomobject]@{Version=$hudVersion;CreatedUtc=[DateTime]::UtcNow.ToString('o');Expected=$hudJobs.Count;Covered=$hudOutcomes.Count;Executed=$hudActuallyRun;Scope=$hudScope;ResumePassedEvidence=$ResumePassedReport;SceneEvidenceReuse=[bool]$ResumeUnchangedSceneEvidence;RuntimeProof=$hudRuntimeProof;Methods=@($hudOutcomes)}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $hudReport -Encoding utf8
}
