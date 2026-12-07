param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskOutput=[IO.Path]::GetFullPath((Join-Path $taskRoot '../AssetSources/Meshy-v0.115.0/Attempts/NodachiDerivative-r01'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite an attempt.'}
$taskFolder=Join-Path $taskRoot 'Assets/Resources/TenWeaponsMeshyV115/Nodachi'
$taskRows=Get-Content "$taskRoot/Assets/Resources/TenWeaponsMeshyV115/derivation-receipts.json" -Raw | ConvertFrom-Json
$taskExpected=($taskRows | Where-Object name -eq 'Nodachi').files.'Nodachi.fbx'
$taskFile=Join-Path $taskFolder 'Nodachi.fbx'
if((Get-FileHash -LiteralPath $taskFile).Hash.ToLowerInvariant() -ne $taskExpected){throw 'Derivative has an unexpected edit.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskReceipt=@(foreach($taskName in @('Nodachi.fbx','Nodachi.fbx.meta')){
    $taskSource=Join-Path $taskFolder $taskName
    if(Test-Path -LiteralPath $taskSource){
        $taskHash=(Get-FileHash -LiteralPath $taskSource).Hash
        $taskDestination=Join-Path $taskOutput $taskName
        Move-Item -LiteralPath $taskSource -Destination $taskDestination
        if((Get-FileHash -LiteralPath $taskDestination).Hash -ne $taskHash){throw 'Preserved file mismatch.'}
        [pscustomobject]@{Source=$taskSource;Preserved=$taskDestination;SHA256=$taskHash}
    }
})
$taskReceipt | ConvertTo-Json | Set-Content "$taskOutput/receipt.json" -Encoding utf8
