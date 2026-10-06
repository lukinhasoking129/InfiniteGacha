param([string]$Version='0.91.2')
$ErrorActionPreference='Stop'
$rendererCheckRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$rendererCheckBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($rendererCheckBudget.PercentCommittedBytesInUse -gt 80 -or $rendererCheckBudget.AvailableMBytes -lt 4096){throw 'Memory guard: dependency check not launched.'}
$rendererCheckCount=0
$rendererCheckTypes=[Collections.Generic.List[string]]::new()
foreach($rendererCheckFile in (Get-ChildItem -LiteralPath (Join-Path $rendererCheckRoot 'Assets/Scripts') -Recurse -Filter '*.cs')){
    $rendererCheckSource=Get-Content -LiteralPath $rendererCheckFile.FullName -Raw
    foreach($rendererCheckMatch in [regex]::Matches($rendererCheckSource,'public\s+sealed\s+class\s+(\w+)\s*:\s*MaskableGraphic')){
        $rendererCheckType=$rendererCheckMatch.Groups[1].Value
        $rendererCheckCount++
        if($rendererCheckSource -notmatch ('\[RequireComponent\(typeof\(CanvasRenderer\)\)\]\s*public\s+sealed\s+class\s+'+$rendererCheckType+'\s*:')){
            throw "CanvasRenderer dependency missing: $rendererCheckType"
        }
        $rendererCheckTypes.Add($rendererCheckType)
    }
}
if($rendererCheckTypes.Count -ne 7){throw 'Update the custom-graphics audit when its coverage changes.'}
$rendererCheckCount++
foreach($rendererCheckTest in @('V0912DomainChecks','V0912PlayModeChecks','V0912LegacyUnrequiredGraphic')){
    $rendererCheckPath=Join-Path $rendererCheckRoot "Assets/Editor/$rendererCheckTest.cs"
    $rendererCheckCount++
    if(-not (Test-Path -LiteralPath $rendererCheckPath)){throw "Native fixture missing: $rendererCheckTest"}
    $rendererCheckCount++
    if(-not (Test-Path -LiteralPath ($rendererCheckPath+'.meta'))){throw "Fixture meta missing: $rendererCheckTest"}
}
$rendererCheckOutput=Join-Path $rendererCheckRoot "Docs/$Version/DependencyChecks"
New-Item -ItemType Directory -Path $rendererCheckOutput -Force | Out-Null
$rendererCheckResult="PASS $rendererCheckCount source checks. Seven explicit CanvasRenderer dependencies and three native test fixtures.`n$($rendererCheckTypes -join ', ')`nSource audit only; NOT native clipping, captures, performance or build validation."
$rendererCheckResult | Set-Content -LiteralPath (Join-Path $rendererCheckOutput 'result.txt') -Encoding utf8
Write-Output $rendererCheckResult
