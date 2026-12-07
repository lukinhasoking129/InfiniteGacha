param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskSource=[IO.Path]::GetFullPath((Join-Path $taskRoot '../AssetSources/Meshy-v0.114.0'))
$taskOutput=Join-Path $taskRoot ('Docs/0.114.0/Preservation/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite an audit.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskRows=[Collections.Generic.List[object]]::new()
function Check-TaskHash([string]$Path,[string]$Expected,[string]$Group){
    $taskActual=if(Test-Path -LiteralPath $Path -PathType Leaf){(Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash}else{$null}
    $taskRows.Add([pscustomobject]@{Group=$Group;Path=$Path;BeforeSHA256=$Expected;AfterSHA256=$taskActual;Unchanged=($taskActual -eq $Expected)})
}
foreach($taskFile in (Get-Content -LiteralPath (Join-Path $taskRoot 'Docs/0.114.0/Preservation/before.json') -Raw | ConvertFrom-Json)){
    Check-TaskHash $taskFile.Path $taskFile.SHA256 'Protected/prior/rules/personal-save'
}
foreach($taskFile in (Get-Content -LiteralPath (Join-Path $taskSource 'raw-inventory.json') -Raw | ConvertFrom-Json)){
    Check-TaskHash $taskFile.Path $taskFile.SHA256 'RawSource'
}
foreach($taskZip in (Get-Content -LiteralPath (Join-Path $taskSource 'archive-receipts.json') -Raw | ConvertFrom-Json)){
    Check-TaskHash (Join-Path 'C:/Users/Usuario/Downloads' $taskZip[0]) $taskZip[1] 'OriginalZIP'
    Check-TaskHash (Join-Path "$taskSource/Archives" $taskZip[0]) $taskZip[1] 'CopiedZIP'
}
foreach($taskReceipt in @('validation-inputs-restored.json','dungeons-input-restored.json')){
    $taskRestored=Join-Path $taskRoot ('Docs/0.114.0/'+$taskReceipt)
    if(-not (Test-Path -LiteralPath $taskRestored)){continue}
    foreach($taskInput in (Get-Content -LiteralPath $taskRestored -Raw | ConvertFrom-Json).Inputs){
        Check-TaskHash $taskInput.Destination $taskInput.SHA256 'AuthorizedFrozenInput'
    }
}
$taskRows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $taskOutput 'hashes.json') -Encoding utf8
$taskSummary=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$taskRows.Count;Unchanged=@($taskRows | Where-Object Unchanged).Count;Changed=@($taskRows | Where-Object {-not $_.Unchanged}).Count;Scope='765 pre-task protected/prior/rule/save files plus 48 raw source files,6 ZIP copies/originals and authorized frozen inputs when present. Not all user files on disk.'}
$taskSummary | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $taskOutput 'result.json') -Encoding utf8
$taskSummary | Format-List
if($taskSummary.Changed -ne 0){throw "Preservation mismatch: $taskOutput"}
