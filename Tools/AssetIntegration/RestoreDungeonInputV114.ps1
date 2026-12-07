param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskRelative='Docs/0.71.0/Baseline/dungeons.json'
$taskSource=Join-Path $taskRoot ('Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082/'+$taskRelative)
$taskTarget=Join-Path $taskRoot $taskRelative
$taskExpected='29805242E03FBEAA78423F88CB2C98103F5A2352B366964BB8D0968B9CC00542'
$taskReceipt=Join-Path $taskRoot 'Docs/0.114.0/dungeons-input-restored.json'
if((Test-Path -LiteralPath $taskTarget) -or (Test-Path -LiteralPath $taskReceipt)){throw 'Never overwrite target or receipt.'}
if((Get-Item -LiteralPath $taskSource).Length -ne 515 -or (Get-FileHash -LiteralPath $taskSource).Hash -ne $taskExpected){throw 'Frozen backup mismatch.'}
New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskTarget)) -Force | Out-Null
[IO.File]::Copy($taskSource,$taskTarget,$false)
if((Get-FileHash -LiteralPath $taskTarget).Hash -ne $taskExpected){throw 'Restored input mismatch.'}
[pscustomobject]@{
    Utc=[DateTime]::UtcNow.ToString('o')
    Authority='Owner explicitly approved restoring only the additional 515-byte dungeons.json baseline.'
    Inputs=@([pscustomobject]@{Source=$taskSource;Destination=$taskTarget;SHA256=$taskExpected;Bytes=515})
    Scope='Exact frozen bytes; no regeneration, changed expectation, overwrite or other recovery.'
} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskReceipt -Encoding utf8
Write-Output 'Restored only dungeons.json: 515 bytes; original SHA256 verified.'
