param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskBackup=Join-Path $taskRoot 'Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082'
$taskInputs=@(
    @('Docs/0.45.4/golden-baseline.json','27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'),
    @('Docs/0.71.0/Baseline/balance.json','B26C6DAEA88BC04C23B9425F40A17F0D32A2C62725CAD201CFD65F416E7881F7'),
    @('Docs/0.71.0/economy-golden.txt','3131399C50C0828FD57F50BD846D78D511C359E2E2F58E68E3CD19EDF8F064F3'),
    @('Docs/0.56.0/time-to-floor-golden.txt','E5346C945512894941953D5BC6B2F0C08350D34D923C6AE08909F69C61FA49AC'))
foreach($taskInput in $taskInputs){
    if(Test-Path -LiteralPath (Join-Path $taskRoot $taskInput[0])){throw "Never overwrite: $($taskInput[0])"}
    if((Get-FileHash -LiteralPath (Join-Path $taskBackup $taskInput[0])).Hash -ne $taskInput[1]){throw 'Backup baseline mismatch.'}
}
$taskRows=@(foreach($taskInput in $taskInputs){
    $taskTarget=Join-Path $taskRoot $taskInput[0]
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskTarget)) -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $taskBackup $taskInput[0]) -Destination $taskTarget
    $taskHash=(Get-FileHash -LiteralPath $taskTarget).Hash
    if($taskHash -ne $taskInput[1]){throw 'Restored input mismatch.'}
    [pscustomobject]@{Source=(Join-Path $taskBackup $taskInput[0]);Destination=$taskTarget;SHA256=$taskHash;Bytes=(Get-Item -LiteralPath $taskTarget).Length}
})
$taskRecord=Join-Path $taskRoot 'Docs/0.114.0/validation-inputs-restored.json'
if(Test-Path -LiteralPath $taskRecord){throw 'Never overwrite receipt.'}
[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Authority='Owner explicitly authorized restoring only these four baselines during v114.';Inputs=$taskRows;Scope='No recording/regeneration, changed expectations, deleted captures or whole Docs tree restored.'} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskRecord -Encoding utf8
Write-Output "Restored four verified inputs: $(($taskRows | Measure-Object Bytes -Sum).Sum) bytes."
