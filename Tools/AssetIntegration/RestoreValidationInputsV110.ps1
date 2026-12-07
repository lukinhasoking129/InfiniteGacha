param([ValidateSet('Core','Feats','Economy81','EconomyGolden')][string]$Group='Core')
$ErrorActionPreference='Stop'
$fixtureProjectV110=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$fixtureBackupAV110=Join-Path $fixtureProjectV110 'Docs/0.109.0/ReportBackups/ebce12b640c84f51939636391ccd4afb'
$fixtureBackupBV110=Join-Path $fixtureProjectV110 'Docs/0.108.0/ReportBackups/2d9701efb1b7466189848423d522d08f'
$fixtureInputsV110=@('Docs/0.45.4/golden-baseline.json','Docs/0.71.0/Baseline/balance.json','Docs/0.71.0/Baseline/dungeons.json')
if($Group -eq 'Feats'){$fixtureInputsV110=@('Docs/0.64.0/permanent-feats-golden-final.json')}
if($Group -eq 'Economy81'){$fixtureInputsV110=@('Docs/0.81.0/Baseline/buildings.json','Docs/0.81.0/Baseline/balance.json')}
if($Group -eq 'EconomyGolden'){$fixtureInputsV110=@('Docs/0.71.0/economy-golden.txt','Docs/0.56.0/time-to-floor-golden.txt')}
$fixtureReceiptV110=Join-Path $fixtureProjectV110 'Docs/0.110.0/validation-inputs-restored.json'
if($Group -eq 'Feats'){$fixtureReceiptV110=Join-Path $fixtureProjectV110 'Docs/0.110.0/validation-feats-input-restored.json'}
if($Group -eq 'Economy81'){$fixtureReceiptV110=Join-Path $fixtureProjectV110 'Docs/0.110.0/validation-economy81-inputs-restored.json'}
if($Group -eq 'EconomyGolden'){$fixtureReceiptV110=Join-Path $fixtureProjectV110 'Docs/0.110.0/validation-economy-goldens-restored.json'}
if(Test-Path -LiteralPath $fixtureReceiptV110){throw 'Never overwrite a fixture restoration receipt.'}
$fixturePlanV110=@(foreach($fixtureRelativeV110 in $fixtureInputsV110){
    $fixtureSourceAV110=Join-Path $fixtureBackupAV110 $fixtureRelativeV110
    $fixtureSourceBV110=Join-Path $fixtureBackupBV110 $fixtureRelativeV110
    $fixtureHashAV110=(Get-FileHash -LiteralPath $fixtureSourceAV110).Hash
    if((Get-FileHash -LiteralPath $fixtureSourceBV110).Hash -ne $fixtureHashAV110){throw 'Preserved reference copies disagree; do not infer a new baseline.'}
    $fixtureDestinationV110=Join-Path $fixtureProjectV110 $fixtureRelativeV110
    if(Test-Path -LiteralPath $fixtureDestinationV110){throw 'Never overwrite existing reference input.'}
    [pscustomobject]@{Source=$fixtureSourceAV110;CorroboratingSource=$fixtureSourceBV110;Destination=$fixtureDestinationV110;SHA256=$fixtureHashAV110;Bytes=(Get-Item -LiteralPath $fixtureSourceAV110).Length}
})
foreach($fixtureEntryV110 in $fixturePlanV110){
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($fixtureEntryV110.Destination)) -Force|Out-Null
    Copy-Item -LiteralPath $fixtureEntryV110.Source -Destination $fixtureEntryV110.Destination
    if((Get-FileHash -LiteralPath $fixtureEntryV110.Destination).Hash -ne $fixtureEntryV110.SHA256){throw 'Restoration bytes differ.'}
}
[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Scope='Only selected small immutable validation inputs deleted by owner; no new expected values or old captures restored.';Inputs=$fixturePlanV110}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $fixtureReceiptV110 -Encoding utf8
Write-Output "Restored exactly $($fixturePlanV110.Count) validation inputs, $(($fixturePlanV110|Measure-Object Bytes -Sum).Sum) bytes; matching two preserved backups."
