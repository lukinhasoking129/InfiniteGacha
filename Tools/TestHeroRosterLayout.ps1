param([string]$Version='0.91.1')
$ErrorActionPreference='Stop'
$rosterLayoutRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$rosterLayoutBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($rosterLayoutBudget.PercentCommittedBytesInUse -gt 80 -or $rosterLayoutBudget.AvailableMBytes -lt 4096){throw 'Memory guard: lightweight check not launched.'}
$rosterLayoutUnity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data'
$rosterLayoutRuntime=Join-Path $rosterLayoutUnity 'Tools/netcorerun/netcorerun.exe'
$rosterLayoutCompiler=Join-Path $rosterLayoutUnity 'DotNetSdkRoslyn/csc.dll'
$rosterLayoutStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$rosterLayoutScratch=Join-Path $rosterLayoutRoot "Temp/RosterLayout-$rosterLayoutStamp"
$rosterLayoutOutput=Join-Path $rosterLayoutRoot "Docs/$Version/LayoutChecks/$rosterLayoutStamp"
New-Item -ItemType Directory -Path $rosterLayoutScratch,$rosterLayoutOutput -Force | Out-Null
$rosterLayoutReferenceRoot=Join-Path $rosterLayoutUnity 'Tools/netcorerun'
$rosterLayoutBinary=Join-Path $rosterLayoutScratch 'LayoutChecks.dll'
$rosterLayoutArguments=[Collections.Generic.List[string]]::new()
$rosterLayoutArguments.Add('-nologo');$rosterLayoutArguments.Add('-target:exe');$rosterLayoutArguments.Add('-out:"'+$rosterLayoutBinary+'"')
foreach($rosterLayoutReferenceName in @('System.Private.CoreLib.dll','System.Runtime.dll','System.Console.dll','System.Collections.dll')){
    $rosterLayoutReference=Join-Path $rosterLayoutReferenceRoot $rosterLayoutReferenceName
    if(-not (Test-Path -LiteralPath $rosterLayoutReference)){throw 'Bundled .NET reference not found.'}
    $rosterLayoutArguments.Add('-r:"'+$rosterLayoutReference+'"')
}
foreach($rosterLayoutSource in @('Assets/Scripts/HeroRosterLayout.cs','Assets/Scripts/HeroRosterPreferences.cs','Tools/HeroRosterLayoutChecks.cs')){$rosterLayoutArguments.Add('"'+(Join-Path $rosterLayoutRoot $rosterLayoutSource)+'"')}
$rosterLayoutResponse=Join-Path $rosterLayoutScratch 'compile.rsp';$rosterLayoutArguments | Set-Content -LiteralPath $rosterLayoutResponse -Encoding utf8
& $rosterLayoutRuntime $rosterLayoutCompiler ('@'+$rosterLayoutResponse)
if($LASTEXITCODE -ne 0){throw 'Lightweight check compilation failed.'}
Get-Content -LiteralPath (Join-Path $rosterLayoutReferenceRoot 'netcorerun.runtimeconfig.json') -Raw | Set-Content -LiteralPath (Join-Path $rosterLayoutScratch 'LayoutChecks.runtimeconfig.json') -Encoding utf8
$rosterLayoutResult=& $rosterLayoutRuntime $rosterLayoutBinary
$rosterLayoutCode=$LASTEXITCODE
$rosterLayoutResult | Set-Content -LiteralPath (Join-Path $rosterLayoutOutput 'result.txt') -Encoding utf8
$rosterLayoutResult | Write-Output
if($rosterLayoutCode -ne 0){throw 'Lightweight actual-source checks failed.'}
