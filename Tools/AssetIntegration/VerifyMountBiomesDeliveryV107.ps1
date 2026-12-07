param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskSource=[IO.Path]::GetFullPath((Join-Path $taskRoot '../AssetSources/Meshy-v0.107.0'))
$taskStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$taskOutput=Join-Path $taskRoot "Docs/0.107.0/StaticDelivery/$taskStamp"
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite evidence.'}
New-Item -ItemType Directory -Path $taskOutput|Out-Null
$taskChecks=0
try {
    $taskReceipts=Get-Content -LiteralPath (Join-Path $taskRoot 'Assets/Resources/BiomesMeshyV107/derivation-receipts.json') -Raw|ConvertFrom-Json
    if(@($taskReceipts).Count -ne 8){throw 'Eight native derivations required.'};$taskChecks++
    foreach($taskReceipt in $taskReceipts){
        foreach($taskFile in $taskReceipt.files.PSObject.Properties){
            $taskPath=Join-Path $taskRoot "Assets/Resources/BiomesMeshyV107/$($taskReceipt.name)/$($taskFile.Name)"
            if((Get-FileHash -LiteralPath $taskPath).Hash -ne $taskFile.Value){throw "Native derivative changed: $taskPath"};$taskChecks++
        }
        $taskValidation=Get-Content -LiteralPath (Join-Path $taskSource "Packages/Build/$($taskReceipt.name)-validate.json") -Raw|ConvertFrom-Json
        if(-not $taskValidation.ok -or -not $taskValidation.data.passed -or $taskValidation.data.errorCount -ne 0){throw 'Canonical policy failed.'};$taskChecks++
        $taskVendor=Join-Path $taskRoot "Vendor/MeshyBiomesV107/$($taskReceipt.name)"
        & 'C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd' package verify $taskVendor --json > (Join-Path $taskOutput "$($taskReceipt.name)-verify.json")
        if($LASTEXITCODE -ne 0){throw "Vendored roster failed: $taskVendor"};$taskChecks++
    }
    foreach($taskScript in Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*V107.ps1' -File){
        $taskTokens=$null;$taskErrors=$null
        [Management.Automation.Language.Parser]::ParseFile($taskScript.FullName,[ref]$taskTokens,[ref]$taskErrors)|Out-Null
        if($taskErrors){throw "PowerShell parser: $($taskScript.FullName)"};$taskChecks++
    }
    [pscustomobject]@{Passed=$true;Checks=$taskChecks;Scope='Native source SHA256, canonical policy receipts, current vendored closed roster and helper parsers. NOT Unity prefabs/tests/GPU/build.'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskOutput 'result.json') -Encoding utf8NoBOM
    Write-Output "Static delivery verified: $taskChecks checks; $taskOutput"
}catch{
    [pscustomobject]@{Passed=$false;Checks=$taskChecks;Error=$_.Exception.Message}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskOutput 'result.json') -Encoding utf8NoBOM
    throw
}
