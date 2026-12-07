param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskBackup=Join-Path $taskRoot 'Docs/0.107.0/ReportBackups/38fb2789d04e466c818c3b06086a0f93'
$taskOutput=Join-Path $taskRoot ('Docs/0.107.0/RestoredInputs/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite evidence.'}
$taskInputs=@('Docs/0.45.4/golden-baseline.json','Docs/0.56.0/economy-golden.txt',
    'Docs/0.56.0/time-to-floor-golden.txt','Docs/0.64.0/permanent-feats-golden-final.json',
    'Docs/0.71.0/Baseline/balance.json','Docs/0.71.0/Baseline/dungeons.json','Docs/0.71.0/economy-golden.txt',
    'Docs/0.81.0/Baseline/buildings.json','Docs/0.81.0/Baseline/balance.json',
    'Docs/0.93.0/regression-final.json','Docs/0.103.1/Before/native-hashes.json')
$taskReceipts=[Collections.Generic.List[object]]::new()
New-Item -ItemType Directory -Path $taskOutput|Out-Null
foreach($taskRelative in $taskInputs){
    $taskSource=Join-Path $taskBackup $taskRelative
    $taskDestination=Join-Path $taskRoot $taskRelative
    if(-not(Test-Path -LiteralPath $taskSource)){throw "Original test input unavailable: $taskRelative"}
    $taskHash=(Get-FileHash -LiteralPath $taskSource).Hash
    $taskCopied=$false
    if(-not(Test-Path -LiteralPath $taskDestination)){
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskDestination)) -Force|Out-Null
        Copy-Item -LiteralPath $taskSource -Destination $taskDestination;$taskCopied=$true
    }
    if((Get-FileHash -LiteralPath $taskDestination).Hash -ne $taskHash){throw "Do not replace a different test input: $taskRelative"}
    $taskReceipts.Add([pscustomobject]@{Path=$taskRelative;SHA256=$taskHash;Bytes=(Get-Item -LiteralPath $taskDestination).Length;Copied=$taskCopied})
}
$taskReceipts|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskOutput 'roster.json') -Encoding utf8NoBOM
Write-Output ('Only original test inputs restored: '+$taskReceipts.Count+'; bytes='+($taskReceipts|Measure-Object Bytes -Sum).Sum+'; '+$taskOutput)
