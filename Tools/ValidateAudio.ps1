param([string]$Version='0.52.0', [switch]$SkipMobile, [switch]$SkipGeneration,
      [string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$results=[Collections.Generic.List[object]]::new()
$prefix='v'+$Version.Replace('.','')+'-audio-final-'
function Invoke-AudioCheck([string]$Method,[string]$Label,[int]$Timeout=900000) {
    $log=Join-Path $projectRoot ('Logs/'+$prefix+$Label+'.log')
    $arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $Method -logFile `"$log`""
    for($attempt=1;$attempt -le 3;$attempt++) {
        $process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
        if(-not $process.WaitForExit($Timeout)){Stop-Process -Id $process.Id; throw "Timeout: $Method"}
        $code=$process.ExitCode
        $mappingLock=$code -ne 0 -and (Select-String -LiteralPath $log -Pattern 'IOException: Win32 IO returned 1224' -Quiet)
        if(-not $mappingLock -or $attempt -eq 3){break}
        Copy-Item -LiteralPath $log -Destination ($log+'.attempt'+$attempt)
        Start-Sleep -Seconds 4
    }
    $results.Add([pscustomobject]@{Method=$Method;ExitCode=$code;Log=$log})
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $projectRoot "Docs/$Version/audio-final-results.json") -Encoding utf8
    Write-Output "$Method : exit $code"
    if($code -ne 0){throw "Audio validation failed: $log"}
}
if(-not $SkipGeneration){Invoke-AudioCheck 'AudioPlaceholderBuilder.RunBatch' 'generate'}
Invoke-AudioCheck 'V052DomainChecks.RunBatch' 'domain'
Invoke-AudioCheck 'V052PlayModeChecks.RunBatch' 'playmode'
Invoke-AudioCheck 'InfiniteGachaBuild.BuildWindowsBatch' 'windows' 1800000
& (Join-Path $PSScriptRoot 'ValidateAudioPlayer.ps1') -Version $Version
if(-not $SkipMobile) {
    Invoke-AudioCheck 'V048MobileBuild.BuildAndroidApkBatch' 'android-apk' 1800000
    Invoke-AudioCheck 'V048MobileBuild.BuildAndroidAabBatch' 'android-aab' 1800000
}
Write-Output 'Audio final validation completed. Native mobile certification still requires devices.'
