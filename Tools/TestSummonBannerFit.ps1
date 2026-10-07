param([string]$Version='0.94.1')
$ErrorActionPreference='Stop'
$bannerRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$bannerBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($bannerBudget.PercentCommittedBytesInUse -gt 80 -or $bannerBudget.AvailableMBytes -lt 4096){throw 'Memory guard: banner check not launched.'}
$bannerUnity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data'
$bannerRuntime=Join-Path $bannerUnity 'Tools/netcorerun/netcorerun.exe'
$bannerCompiler=Join-Path $bannerUnity 'DotNetSdkRoslyn/csc.dll'
$bannerStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$bannerScratch=Join-Path $bannerRoot "Temp/BannerFit-$bannerStamp"
$bannerOutput=Join-Path $bannerRoot "Docs/$Version/BannerChecks/$bannerStamp"
New-Item -ItemType Directory -Path $bannerScratch,$bannerOutput -Force | Out-Null
$bannerReferences=Join-Path $bannerUnity 'Tools/netcorerun'
$bannerBinary=Join-Path $bannerScratch 'BannerChecks.dll'
$bannerArgs=[Collections.Generic.List[string]]::new()
$bannerArgs.Add('-nologo');$bannerArgs.Add('-target:exe');$bannerArgs.Add('-out:"'+$bannerBinary+'"')
foreach($bannerReferenceName in @('System.Private.CoreLib.dll','System.Runtime.dll','System.Console.dll','netstandard.dll')){
    $bannerArgs.Add('-r:"'+(Join-Path $bannerReferences $bannerReferenceName)+'"')
}
foreach($bannerReferencePath in @(
    (Join-Path $bannerUnity 'Managed/UnityEngine/UnityEngine.CoreModule.dll'),
    (Join-Path $bannerUnity 'Managed/UnityEngine/UnityEngine.UIModule.dll'),
    (Join-Path $bannerRoot 'Library/ScriptAssemblies/UnityEngine.UI.dll'))){
    $bannerArgs.Add('-r:"'+$bannerReferencePath+'"')
    Copy-Item -LiteralPath $bannerReferencePath -Destination $bannerScratch
}
foreach($bannerSource in @('Assets/Scripts/SummonBannerArt.cs','Tools/SummonBannerFitChecks.cs')){
    $bannerArgs.Add('"'+(Join-Path $bannerRoot $bannerSource)+'"')
}
$bannerResponse=Join-Path $bannerScratch 'compile.rsp'
$bannerArgs | Set-Content -LiteralPath $bannerResponse -Encoding utf8
& $bannerRuntime $bannerCompiler ('@'+$bannerResponse)
if($LASTEXITCODE -ne 0){throw 'Banner check compilation failed.'}
Copy-Item -LiteralPath (Join-Path $bannerReferences 'netcorerun.runtimeconfig.json') -Destination (Join-Path $bannerScratch 'BannerChecks.runtimeconfig.json')
$bannerResult=& $bannerRuntime $bannerBinary 2>&1
$bannerExit=$LASTEXITCODE
$bannerResult | Set-Content -LiteralPath (Join-Path $bannerOutput 'result.txt') -Encoding utf8
$bannerResult | Write-Output
if($bannerExit -ne 0){throw 'Actual-source banner checks failed.'}
