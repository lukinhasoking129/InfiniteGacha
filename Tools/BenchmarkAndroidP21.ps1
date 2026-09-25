param(
    [Parameter(Mandatory=$true)][string]$PackageId,
    [Parameter(Mandatory=$true)][string]$Output,
    [string]$Version='0.49.0',
    [switch]$Quick,
    [switch]$Thermal,
    [switch]$Recent,
    [switch]$EnforceBudget
)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$adb=Join-Path $env:ProgramFiles 'Unity/Hub/Editor/2022.3.62f3/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe'
if(-not (Test-Path -LiteralPath $adb)){$adb='adb'}
$devices=@(& $adb devices | Where-Object {$_ -match '\sdevice$'})
if($devices.Count -ne 1){throw "Expected exactly one authorized Android device; found $($devices.Count). No app was launched."}
$outputPath=[IO.Path]::GetFullPath($Output)
if(Test-Path -LiteralPath $outputPath){throw "Output already exists: $outputPath"}
New-Item -ItemType Directory -Path $outputPath | Out-Null
$flags='-infiniteGachaValidation -v0452-performance -performanceP21'
if($Quick){$flags+=' -performanceQuick'}
if($Thermal){$flags+=' -performanceThermal'}
if($Thermal){& $adb shell dumpsys thermalservice | Set-Content -LiteralPath (Join-Path $outputPath 'thermal-before.txt')}
& $adb shell am start -n "$PackageId/com.unity3d.player.UnityPlayerActivity" -e unity $flags | Out-Null
if($LASTEXITCODE -ne 0){throw 'ADB could not launch the installed player. Existing app data was not cleared.'}
$remote="/sdcard/Android/data/$PackageId/files/Benchmarks/$Version"
$ready=$false
for($attempt=0;$attempt -lt $(if($Thermal){420}else{180});$attempt++){
    Start-Sleep -Seconds 5
    $listing=& $adb shell ls $remote 2>$null
    if($listing -match 'optimized.csv'){$ready=$true;break}
}
if(-not $ready){throw "No benchmark CSV before timeout. Inspect adb logcat and $remote"}
if($Thermal){& $adb shell dumpsys thermalservice | Set-Content -LiteralPath (Join-Path $outputPath 'thermal-after.txt')}
& $adb pull $remote $outputPath | Out-Null
if($LASTEXITCODE -ne 0){throw "ADB pull failed for $remote"}
$csv=@(Get-ChildItem -Path $outputPath -Filter '*optimized.csv' -File -Recurse)
if($csv.Count -ne 1){throw "Expected one CSV; found $($csv.Count)"}
$rows=@(Import-Csv -LiteralPath $csv[0].FullName)
if($rows.Count -lt 5){throw "Incomplete benchmark: $($rows.Count) scenarios"}
$rows | Select-Object scenario,medianMs,p95Ms,meanCpuMs,meanGpuMs,meanDraws,meanSetPass,meanGcBytes |
    Format-Table -AutoSize | Out-String | Write-Output
if($EnforceBudget){
    $budget=Get-Content -LiteralPath (Join-Path $root 'Docs/Perf/BUDGET.json') -Raw | ConvertFrom-Json
    $limits=if($Recent){$budget.mobileRecentScenarios}else{$budget.mobileMinScenarios}
    $failures=@()
    foreach($limit in $limits){
        $measured=$rows | Where-Object scenario -eq $limit.id | Select-Object -First 1
        if($null -eq $measured){$failures+="missing $($limit.id)";continue}
        if([double]::Parse($measured.medianMs,[Globalization.CultureInfo]::InvariantCulture) -gt [double]$limit.maxMedianMs){$failures+="$($limit.id) median"}
        if([double]::Parse($measured.p95Ms,[Globalization.CultureInfo]::InvariantCulture) -gt [double]$limit.maxP95Ms){$failures+="$($limit.id) p95"}
    }
    if($failures.Count -gt 0){throw "Android budget failed: $($failures -join '; ')"}
}
Write-Output "Android device result: $($csv[0].FullName). Temperature and throttling require an external 20-minute device trace."
