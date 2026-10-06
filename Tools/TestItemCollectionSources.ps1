param([string]$Version='0.92.0')
$ErrorActionPreference='Stop'
$itemSourceRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$itemSourceBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($itemSourceBudget.PercentCommittedBytesInUse -gt 80 -or $itemSourceBudget.AvailableMBytes -lt 4096){throw 'Memory guard: source tests not launched.'}
$itemSourceUnity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data'
$itemSourceRuntime=Join-Path $itemSourceUnity 'Tools/netcorerun/netcorerun.exe'
$itemSourceCompiler=Join-Path $itemSourceUnity 'DotNetSdkRoslyn/csc.dll'
$itemSourceStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$itemSourceScratch=Join-Path $itemSourceRoot "Temp/ItemSource-$itemSourceStamp"
$itemSourceOutput=Join-Path $itemSourceRoot "Docs/$Version/SourceChecks/$itemSourceStamp"
New-Item -ItemType Directory -Path $itemSourceScratch,$itemSourceOutput -Force | Out-Null
$itemSourceReferences=Join-Path $itemSourceUnity 'Tools/netcorerun'
$itemSourceBinary=Join-Path $itemSourceScratch 'ItemChecks.dll'
$itemSourceArguments=[Collections.Generic.List[string]]::new()
$itemSourceArguments.Add('-nologo');$itemSourceArguments.Add('-target:exe');$itemSourceArguments.Add('-out:"'+$itemSourceBinary+'"')
foreach($itemSourceReference in @('System.Private.CoreLib.dll','System.Runtime.dll','System.Console.dll','System.Collections.dll')){
    $itemSourceArguments.Add('-r:"'+(Join-Path $itemSourceReferences $itemSourceReference)+'"')
}
foreach($itemSourcePath in @('Assets/Scripts/ItemCollectionLayout.cs','Assets/Scripts/ItemInventoryPreferences.cs','Assets/Scripts/ItemCollectionQuery.cs','Tools/ItemCollectionSourceChecks.cs')){
    $itemSourceArguments.Add('"'+(Join-Path $itemSourceRoot $itemSourcePath)+'"')
}
$itemSourceResponse=Join-Path $itemSourceScratch 'compile.rsp';$itemSourceArguments|Set-Content -LiteralPath $itemSourceResponse -Encoding utf8
& $itemSourceRuntime $itemSourceCompiler ('@'+$itemSourceResponse)
if($LASTEXITCODE -ne 0){throw 'Source check compilation failed.'}
Get-Content -LiteralPath (Join-Path $itemSourceReferences 'netcorerun.runtimeconfig.json') -Raw|Set-Content -LiteralPath (Join-Path $itemSourceScratch 'ItemChecks.runtimeconfig.json') -Encoding utf8
$itemSourceResult=& $itemSourceRuntime $itemSourceBinary;$itemSourceCode=$LASTEXITCODE
$itemSourceResult|Set-Content -LiteralPath (Join-Path $itemSourceOutput 'result.txt') -Encoding utf8
$itemSourceResult|Write-Output
if($itemSourceCode -ne 0){throw 'Actual source checks failed.'}
