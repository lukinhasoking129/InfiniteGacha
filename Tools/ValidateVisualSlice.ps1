param([string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe',[string]$Version='0.47.0',[switch]$SkipBuild)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$logPrefix='v'+$Version.Replace('.','')
New-Item -ItemType Directory -Force -Path (Join-Path $projectRoot 'Logs'),(Join-Path $projectRoot "Docs/$Version") | Out-Null
$results=[Collections.Generic.List[object]]::new()
function Invoke-UnityCheck([string]$Method,[string]$LogName,[string]$Extra='') {
    $log=Join-Path $projectRoot "Logs/$LogName"
    $arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $Method $Extra -logFile `"$log`""
    $process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
    $timedOut=-not $process.WaitForExit(900000)
    if($timedOut){Stop-Process -Id $process.Id}
    $code=if($timedOut){124}else{$process.ExitCode}
    $results.Add([pscustomobject]@{Method=$Method;ExitCode=$code;Log=$log})
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $projectRoot "Docs/$Version/suite-results.json") -Encoding utf8
    Write-Output "$Method : exit $code"
}
# Do not regenerate protected art or prefabs as a validation side effect.
$suites=@('V0454GoldenMasterChecks.RunBatch','V0460DomainChecks.RunBatch','V0461DomainChecks.RunBatch','V0462DomainChecks.RunBatch','V0463DomainChecks.RunBatch','V047LocalizationChecks.RunBatch','V0454EventBusChecks.RunBatch','V0453RepositoryChecks.RunBatch','V0452DomainChecks.RunBatch','V032DomainChecks.RunBatch','V033DomainChecks.RunBatch','V036DomainChecks.RunBatch',
    'ModularCharacterChecks.Batch','ModularRefinementChecks.Batch','ModularCatalogChecks.Batch','ModularGripChecks.Batch',
    'V0452DomainChecks.PolishWithoutRegeneration','ModularWardrobeChecks.Batch','ModularGameplayChecks.Run','V046ContentPlayModeChecks.RunBatch','V047LocalizationPlayModeChecks.RunBatch','GachaPlayModeBatchChecks.Run',
    'V037PlayModeChecks.RunBatch','V038PlayModeChecks.RunBatch','V042PlayModeChecks.RunBatch','V043PlayModeChecks.RunBatch',
    'TutorialGroundRegressionChecks.RunBatch','BattlefieldTextureBatchChecks.CaptureImportedTextures')
foreach($suite in $suites){Invoke-UnityCheck $suite ($logPrefix+'-'+$suite.Replace('.','-')+'.log')}
Invoke-UnityCheck 'ProceduralAvatarBatchChecks.RunBatch' ($logPrefix+'-avatar.log') '-quit'
Invoke-UnityCheck 'V0452EquipmentChecks.RunBatch' ($logPrefix+'-equipment.log')
$performanceOutput=Join-Path $projectRoot "Docs/$Version"
Invoke-UnityCheck 'V0452PlayModeChecks.RunBatch' ($logPrefix+'-performance-editor.log') "-v0452-performance -performanceQuick -performanceOutput `"$performanceOutput`""
if(-not $SkipBuild){Invoke-UnityCheck 'InfiniteGachaBuild.BuildWindowsBatch' ($logPrefix+'-windows-build.log')}
$failed=@($results | Where-Object ExitCode -ne 0)
if($failed.Count -gt 0){throw "$($failed.Count) suites failed. All remaining suites were still executed; see Docs/$Version/suite-results.json"}
Write-Output 'All suites completed. Use MeasureGameplay.ps1 for the separate executable benchmark; target hardware certification remains separate.'
