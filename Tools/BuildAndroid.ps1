param([ValidateSet('APK','AAB')][string]$Format='APK',
      [string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$method=if($Format -eq 'AAB'){'V048MobileBuild.BuildAndroidAabBatch'}else{'V048MobileBuild.BuildAndroidApkBatch'}
$log=Join-Path $projectRoot "Logs/v048-android-$($Format.ToLowerInvariant()).log"
New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null
$arguments="-batchmode -quit -projectPath `"$projectRoot`" -infiniteGachaValidation -executeMethod $method -logFile `"$log`""
$process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $process.WaitForExit(900000)){Stop-Process -Id $process.Id; throw 'Build Android excedeu 15 minutos.'}
Write-Output "Unity exit $($process.ExitCode). Log: $log"
exit $process.ExitCode
