param([ValidateSet('APK','AAB')][string]$Format='APK', [string]$Version='0.56.0',
      [string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$method=if($Format -eq 'AAB'){'V048MobileBuild.BuildAndroidAabBatch'}else{'V048MobileBuild.BuildAndroidApkBatch'}
$log=Join-Path $projectRoot "Logs/v$($Version.Replace('.',''))-android-$($Format.ToLowerInvariant()).log"
New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null
$arguments="-batchmode -quit -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $method -logFile `"$log`""
$process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $process.WaitForExit(1800000)){Stop-Process -Id $process.Id; throw 'Build Android excedeu 30 minutos; confira o log e os processos Gradle antes de repetir.'}
Write-Output "Unity exit $($process.ExitCode). Log: $log"
exit $process.ExitCode
