param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe',[string]$Version='0.64.0',[switch]$SkipBuild,[switch]$RetryFailed,[switch]$ResumePassed,[switch]$BaseOnly,[switch]$DungeonsOnly)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$logPrefix='v'+$Version.Replace('.','')
New-Item -ItemType Directory -Force -Path (Join-Path $projectRoot 'Logs'),(Join-Path $projectRoot "Docs/$Version") | Out-Null
$results=[Collections.Generic.List[object]]::new()
if($ResumePassed) {
    if($RetryFailed){throw 'Use ResumePassed or RetryFailed, not both.'}
    $resumeFile=Join-Path $projectRoot "Docs/$Version/suite-results.json"
    $forceRepeat=@('V0454GoldenMasterChecks.RunBatch','V047LocalizationChecks.RunBatch','V0453RepositoryChecks.RunBatch','V055DomainChecks.RunBatch','V055PlayModeChecks.RunBatch','V056DomainChecks.RunBatch','V057DomainChecks.RunBatch','V057PlayModeChecks.RunBatch','V058DomainChecks.RunBatch','V058PlayModeChecks.RunBatch','V059DomainChecks.RunBatch','V059PlayModeChecks.RunBatch','V060DomainChecks.RunBatch','V060PlayModeChecks.RunBatch','V061DomainChecks.RunBatch','V061PlayModeChecks.RunBatch','V062DomainChecks.RunBatch','V062PlayModeChecks.RunBatch','V063ModularCoverageChecks.RunBatch','V054HeadlessChecks.RunProgressionBatch','ModularCharacterChecks.Batch','InfiniteGachaBuild.BuildWindowsBatch')
    if(Test-Path -LiteralPath $resumeFile) {
        foreach($saved in (ConvertFrom-Json -InputObject (Get-Content -LiteralPath $resumeFile -Raw))) {
            if($saved.ExitCode -eq 0 -and $saved.Method -notin $forceRepeat){$results.Add($saved)}
        }
    }
}
function Invoke-UnityCheck([string]$Method,[string]$LogName,[string]$Extra='') {
    $log=Join-Path $projectRoot "Logs/$LogName"
    if($ResumePassed -and @($results | Where-Object {$_.Method -eq $Method -and [IO.Path]::GetFileName($_.Log) -eq $LogName -and $_.ExitCode -eq 0}).Count -gt 0){return}
    $arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $Method $Extra -logFile `"$log`""
    for($attempt=1;$attempt -le 3;$attempt++) {
        $process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
        $timedOut=-not $process.WaitForExit(900000)
        if($timedOut){Stop-Process -Id $process.Id}
        $code=if($timedOut){124}else{$process.ExitCode}
        $fileMappingLock=$code -ne 0 -and (Test-Path -LiteralPath $log) -and
            (Select-String -LiteralPath $log -Pattern 'IOException: Win32 IO returned 1224' -Quiet)
        if(-not $fileMappingLock -or $attempt -eq 3){break}
        Copy-Item -LiteralPath $log -Destination ($log+'.attempt'+$attempt) -Force
        Write-Output "$Method : bloqueio transitório de arquivo (1224), tentativa $attempt/3"
        Start-Sleep -Seconds 4
    }
    $results.Add([pscustomobject]@{Method=$Method;ExitCode=$code;Log=$log})
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $projectRoot "Docs/$Version/suite-results.json") -Encoding utf8
    Write-Output "$Method : exit $code"
}
if($DungeonsOnly) {
    if($ResumePassed -or $RetryFailed -or $BaseOnly){throw 'DungeonsOnly cannot be combined with other resume modes.'}
    $methods=@('V0454GoldenMasterChecks.RunBatch','V061DomainChecks.RunBatch','V061PlayModeChecks.RunBatch')
    if(-not $SkipBuild){$methods+='V056DomainChecks.RunBatch';$methods+='InfiniteGachaBuild.BuildWindowsBatch'}
    $previousFile=Join-Path $projectRoot "Docs/$Version/suite-results.json"
    if(Test-Path -LiteralPath $previousFile){foreach($item in (Get-Content -LiteralPath $previousFile -Raw | ConvertFrom-Json)){if($item.Method -notin $methods){$results.Add($item)}}}
    Invoke-UnityCheck 'V0454GoldenMasterChecks.RunBatch' ($logPrefix+'-V0454GoldenMasterChecks-RunBatch.log')
    Invoke-UnityCheck 'V061DomainChecks.RunBatch' ($logPrefix+'-dungeons-domain.log') '-nographics'
    Invoke-UnityCheck 'V061PlayModeChecks.RunBatch' ($logPrefix+'-dungeons-desktop.log')
    Invoke-UnityCheck 'V061PlayModeChecks.RunBatch' ($logPrefix+'-dungeons-touch.log') '-v048TouchTest'
    if(-not $SkipBuild){
        Invoke-UnityCheck 'V056DomainChecks.RunBatch' ($logPrefix+'-economy-domain.log') '-nographics'
        Invoke-UnityCheck 'InfiniteGachaBuild.BuildWindowsBatch' ($logPrefix+'-windows-build.log')
    }
    if(@($results | Where-Object ExitCode -ne 0).Count -gt 0){throw 'Dungeons validation or an earlier full-suite check failed; see suite-results.json.'}
    Write-Output 'Dungeons checks completed; earlier full-suite results were retained.'
    return
}
if($BaseOnly) {
    if($ResumePassed -or $RetryFailed){throw 'BaseOnly cannot be combined with ResumePassed/RetryFailed.'}
    $baseMethods=@('V0454GoldenMasterChecks.RunBatch','V059DomainChecks.RunBatch','V054HeadlessChecks.RunSettlementBatch','V059PlayModeChecks.RunBatch')
    if(-not $SkipBuild){$baseMethods+='V056DomainChecks.RunBatch';$baseMethods+='InfiniteGachaBuild.BuildWindowsBatch'}
    $previousFile=Join-Path $projectRoot "Docs/$Version/suite-results.json"
    if(Test-Path -LiteralPath $previousFile){foreach($item in (Get-Content -LiteralPath $previousFile -Raw | ConvertFrom-Json)){if($item.Method -notin $baseMethods){$results.Add($item)}}}
    Invoke-UnityCheck 'V0454GoldenMasterChecks.RunBatch' ($logPrefix+'-V0454GoldenMasterChecks-RunBatch.log')
    Invoke-UnityCheck 'V059DomainChecks.RunBatch' ($logPrefix+'-base-domain.log') '-nographics'
    Invoke-UnityCheck 'V054HeadlessChecks.RunSettlementBatch' ($logPrefix+'-base-ftue.log') '-nographics'
    Invoke-UnityCheck 'V059PlayModeChecks.RunBatch' ($logPrefix+'-base-desktop.log')
    Invoke-UnityCheck 'V059PlayModeChecks.RunBatch' ($logPrefix+'-base-touch.log') '-v048TouchTest'
    if(-not $SkipBuild){
        Invoke-UnityCheck 'V056DomainChecks.RunBatch' ($logPrefix+'-economy-domain.log') '-nographics'
        Invoke-UnityCheck 'InfiniteGachaBuild.BuildWindowsBatch' ($logPrefix+'-windows-build.log')
    }
    if(@($results | Where-Object ExitCode -ne 0).Count -gt 0){throw 'Base validation or an earlier full-suite check failed; see suite-results.json.'}
    Write-Output 'Base checks completed; earlier full-suite results were retained.'
    return
}
if($RetryFailed) {
    $resultFile=Join-Path $projectRoot "Docs/$Version/suite-results.json"
    if(-not (Test-Path -LiteralPath $resultFile)){throw "Resultado anterior não encontrado: $resultFile"}
    $previous=ConvertFrom-Json -InputObject (Get-Content -LiteralPath $resultFile -Raw)
    foreach($item in $previous | Where-Object ExitCode -eq 0){$results.Add($item)}
    $failedBefore=@($previous | Where-Object ExitCode -ne 0)
    if($failedBefore.Count -eq 0){Write-Output 'Nenhuma verificação com falha no resultado anterior.'; return}
    foreach($item in $failedBefore) {
        $extra=''
        if($item.Method -eq 'V048MobilePlayModeChecks.RunBatch'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V050VisualPlayModeChecks.RunBatch' -and $item.Log -like '*visual-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V051PlayModeChecks.RunBatch' -and $item.Log -like '*summon-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V054PlayModeChecks.RunBatch' -and $item.Log -like '*ftue-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V055PlayModeChecks.RunBatch' -and $item.Log -like '*world-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V057PlayModeChecks.RunBatch' -and $item.Log -like '*memories-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V058PlayModeChecks.RunBatch' -and $item.Log -like '*tower20-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V059PlayModeChecks.RunBatch' -and $item.Log -like '*base-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V060PlayModeChecks.RunBatch' -and $item.Log -like '*progression-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V061PlayModeChecks.RunBatch' -and $item.Log -like '*dungeons-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V061DomainChecks.RunBatch'){$extra='-nographics'}
        if($item.Method -eq 'V062DomainChecks.RunBatch'){$extra='-nographics'}
        if($item.Method -eq 'V062PlayModeChecks.RunBatch' -and $item.Log -like '*feats-touch*'){$extra='-v048TouchTest'}
        if($item.Method -eq 'V060DomainChecks.RunBatch' -or $item.Method -eq 'V054HeadlessChecks.RunProgressionBatch'){$extra='-nographics'}
        if($item.Method -eq 'V054HeadlessChecks.RunBatch' -or $item.Method -eq 'V054HeadlessChecks.RunSettlementBatch'){$extra='-nographics'}
        if($item.Method -eq 'V054HeadlessChecks.RunBatch' -and $item.Log -like '*ftue-mortality*'){$extra='-nographics -v057MortalityFtue'}
        if($item.Method -eq 'V056DomainChecks.RunBatch'){$extra='-nographics'}
        if($item.Method -eq 'ProceduralAvatarBatchChecks.RunBatch'){$extra='-quit'}
        if($item.Method -eq 'V0452PlayModeChecks.RunBatch'){
            $extra="-v0452-performance -performanceQuick -performanceOutput `"$(Join-Path $projectRoot "Docs/$Version")`""
        }
        Invoke-UnityCheck $item.Method ([IO.Path]::GetFileName($item.Log)) $extra
    }
    if(@($results | Where-Object ExitCode -ne 0).Count -gt 0){throw 'Ainda há verificações com falha; confira suite-results.json.'}
    Write-Output 'Todos os métodos da suíte passaram após repetir somente os casos com falha.'
    return
}
# Do not regenerate protected art or prefabs as a validation side effect.
$suites=@('V0454GoldenMasterChecks.RunBatch','V0460DomainChecks.RunBatch','V0461DomainChecks.RunBatch','V0462DomainChecks.RunBatch','V0463DomainChecks.RunBatch','V047LocalizationChecks.RunBatch','V048MobileChecks.RunBatch','V049DomainChecks.RunBatch','V0454EventBusChecks.RunBatch','V0453RepositoryChecks.RunBatch','V0452DomainChecks.RunBatch','V032DomainChecks.RunBatch','V033DomainChecks.RunBatch','V036DomainChecks.RunBatch',
    'ModularCharacterChecks.Batch','ModularRefinementChecks.Batch','ModularCatalogChecks.Batch','ModularGripChecks.Batch','V063ModularCoverageChecks.RunBatch',
    'V0452DomainChecks.PolishWithoutRegeneration','ModularWardrobeChecks.Batch','ModularGameplayChecks.Run','V046ContentPlayModeChecks.RunBatch','V047LocalizationPlayModeChecks.RunBatch','GachaPlayModeBatchChecks.Run',
    'V037PlayModeChecks.RunBatch','V038PlayModeChecks.RunBatch','V042PlayModeChecks.RunBatch','V043PlayModeChecks.RunBatch',
    'TutorialGroundRegressionChecks.RunBatch','BattlefieldTextureBatchChecks.CaptureImportedTextures')
foreach($suite in $suites){Invoke-UnityCheck $suite ($logPrefix+'-'+$suite.Replace('.','-')+'.log')}
Invoke-UnityCheck 'V050VisualChecks.RunBatch' ($logPrefix+'-visual-checks.log')
Invoke-UnityCheck 'V051DomainChecks.RunBatch' ($logPrefix+'-summon-domain.log')
Invoke-UnityCheck 'V052DomainChecks.RunBatch' ($logPrefix+'-audio-domain.log')
Invoke-UnityCheck 'V052PlayModeChecks.RunBatch' ($logPrefix+'-audio-playmode.log')
Invoke-UnityCheck 'V053DomainChecks.RunBatch' ($logPrefix+'-impact-domain.log')
Invoke-UnityCheck 'V053PlayModeChecks.RunBatch' ($logPrefix+'-impact-playmode.log')
Invoke-UnityCheck 'V054DomainChecks.RunBatch' ($logPrefix+'-ftue-domain.log')
Invoke-UnityCheck 'V054HeadlessChecks.RunBatch' ($logPrefix+'-ftue-headless.log') '-nographics'
Invoke-UnityCheck 'V054PlayModeChecks.RunBatch' ($logPrefix+'-ftue-desktop.log')
Invoke-UnityCheck 'V054PlayModeChecks.RunBatch' ($logPrefix+'-ftue-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V055DomainChecks.RunBatch' ($logPrefix+'-world-domain.log')
Invoke-UnityCheck 'V055PlayModeChecks.RunBatch' ($logPrefix+'-world-desktop.log')
Invoke-UnityCheck 'V055PlayModeChecks.RunBatch' ($logPrefix+'-world-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V056DomainChecks.RunBatch' ($logPrefix+'-economy-domain.log') '-nographics'
Invoke-UnityCheck 'V057DomainChecks.RunBatch' ($logPrefix+'-mortality-domain.log') '-nographics'
Invoke-UnityCheck 'V054HeadlessChecks.RunBatch' ($logPrefix+'-ftue-mortality.log') '-nographics -v057MortalityFtue'
Invoke-UnityCheck 'V057PlayModeChecks.RunBatch' ($logPrefix+'-memories-desktop.log')
Invoke-UnityCheck 'V057PlayModeChecks.RunBatch' ($logPrefix+'-memories-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V058DomainChecks.RunBatch' ($logPrefix+'-tower20-domain.log') '-nographics'
Invoke-UnityCheck 'V058PlayModeChecks.RunBatch' ($logPrefix+'-tower20-desktop.log')
Invoke-UnityCheck 'V058PlayModeChecks.RunBatch' ($logPrefix+'-tower20-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V059DomainChecks.RunBatch' ($logPrefix+'-base-domain.log') '-nographics'
Invoke-UnityCheck 'V054HeadlessChecks.RunSettlementBatch' ($logPrefix+'-base-ftue.log') '-nographics'
Invoke-UnityCheck 'V059PlayModeChecks.RunBatch' ($logPrefix+'-base-desktop.log')
Invoke-UnityCheck 'V059PlayModeChecks.RunBatch' ($logPrefix+'-base-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V060DomainChecks.RunBatch' ($logPrefix+'-progression-domain.log') '-nographics'
Invoke-UnityCheck 'V054HeadlessChecks.RunProgressionBatch' ($logPrefix+'-progression-ftue.log') '-nographics'
Invoke-UnityCheck 'V060PlayModeChecks.RunBatch' ($logPrefix+'-progression-desktop.log')
Invoke-UnityCheck 'V060PlayModeChecks.RunBatch' ($logPrefix+'-progression-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V061DomainChecks.RunBatch' ($logPrefix+'-dungeons-domain.log') '-nographics'
Invoke-UnityCheck 'V061PlayModeChecks.RunBatch' ($logPrefix+'-dungeons-desktop.log')
Invoke-UnityCheck 'V061PlayModeChecks.RunBatch' ($logPrefix+'-dungeons-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V062DomainChecks.RunBatch' ($logPrefix+'-feats-domain.log') '-nographics'
Invoke-UnityCheck 'V064DomainChecks.RunBatch' ($logPrefix+'-permanent-feats-domain.log') '-nographics'
Invoke-UnityCheck 'V064PlayModeChecks.RunBatch' ($logPrefix+'-permanent-feats-ui.log')
Invoke-UnityCheck 'V062PlayModeChecks.RunBatch' ($logPrefix+'-feats-desktop.log')
Invoke-UnityCheck 'V062PlayModeChecks.RunBatch' ($logPrefix+'-feats-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V051PlayModeChecks.RunBatch' ($logPrefix+'-summon-desktop.log')
Invoke-UnityCheck 'V051PlayModeChecks.RunBatch' ($logPrefix+'-summon-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V050VisualPlayModeChecks.RunBatch' ($logPrefix+'-visual-desktop.log')
Invoke-UnityCheck 'V050VisualPlayModeChecks.RunBatch' ($logPrefix+'-visual-touch.log') '-v048TouchTest'
Invoke-UnityCheck 'V048MobilePlayModeChecks.RunBatch' ($logPrefix+'-mobile-playmode.log') '-v048TouchTest'
Invoke-UnityCheck 'V049PlayModeChecks.RunBatch' ($logPrefix+'-rendering-playmode.log')
Invoke-UnityCheck 'ProceduralAvatarBatchChecks.RunBatch' ($logPrefix+'-avatar.log') '-quit'
Invoke-UnityCheck 'V0452EquipmentChecks.RunBatch' ($logPrefix+'-equipment.log')
$performanceOutput=Join-Path $projectRoot "Docs/$Version"
Invoke-UnityCheck 'V0452PlayModeChecks.RunBatch' ($logPrefix+'-performance-editor.log') "-v0452-performance -performanceQuick -performanceOutput `"$performanceOutput`""
if(-not $SkipBuild){Invoke-UnityCheck 'InfiniteGachaBuild.BuildWindowsBatch' ($logPrefix+'-windows-build.log')}
$failed=@($results | Where-Object ExitCode -ne 0)
if($failed.Count -gt 0){throw "$($failed.Count) suites failed. All remaining suites were still executed; see Docs/$Version/suite-results.json"}
Write-Output 'All suites completed. Use MeasureGameplay.ps1 for the separate executable benchmark; target hardware certification remains separate.'
