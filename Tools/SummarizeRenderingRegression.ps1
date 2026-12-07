param(
    [ValidatePattern('^0\.\d+\.\d+$')][string]$Version='0.105.0',
    [ValidatePattern('^0\.\d+\.\d+$')][string]$PreviousVersion='0.104.0'
)
$ErrorActionPreference='Stop'
$renderRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$renderDocs=Join-Path $renderRoot "Docs/$Version"
$renderLatest=@{}
$renderRuns=@(Get-ChildItem -LiteralPath $renderDocs -Filter 'regression-*.json'|Where-Object Name -Match '^regression-\d{8}-\d{6}[.]json$'|Sort-Object Name)
foreach($renderFile in $renderRuns){
    $renderRecord=Get-Content -LiteralPath $renderFile.FullName -Raw|ConvertFrom-Json
    foreach($renderMethod in $renderRecord.Methods){
        $renderLatest[$renderMethod.Method]=[pscustomobject]@{Method=$renderMethod.Method;Passed=$renderMethod.Passed;Reason=$renderMethod.Reason;Report=$renderFile.Name}
    }
}
$renderFailures=@(foreach($renderMethod in $renderLatest.Values|Where-Object {-not $_.Passed}|Sort-Object Method){
    $renderFolder=Get-ChildItem -LiteralPath (Join-Path $renderDocs 'HostChecks') -Directory|Where-Object {$_.Name.EndsWith($renderMethod.Method.Replace('.','-'))}|Sort-Object Name|Select-Object -Last 1
    $renderLog=Join-Path $renderFolder.FullName 'unity.log'
    $renderSignature=@(Select-String -LiteralPath $renderLog -Pattern '(InvalidOperationException:|PLAY_FAIL|SCENE_FAIL|Shader error|BuildFailedException:)'|Select-Object -First 2 -ExpandProperty Line)
    $renderOld=Get-ChildItem -LiteralPath (Join-Path $renderRoot "Docs/$PreviousVersion/HostChecks") -Directory|Where-Object {$_.Name.EndsWith($renderMethod.Method.Replace('.','-'))}|Sort-Object Name|Select-Object -Last 1
    $renderOldSignature=if($renderOld){@(Select-String -LiteralPath (Join-Path $renderOld.FullName 'unity.log') -Pattern '(InvalidOperationException:|PLAY_FAIL|SCENE_FAIL|Shader error|BuildFailedException:)'|Select-Object -First 2 -ExpandProperty Line)}else{@()}
    [pscustomobject]@{Method=$renderMethod.Method;Signature=$renderSignature;Log=$renderLog;PreviousLog=$(if($renderOld){Join-Path $renderOld.FullName 'unity.log'}else{$null});SamePreviousSignature=($renderSignature.Count -gt 0 -and ($renderSignature -join "`n") -eq ($renderOldSignature -join "`n"));PreviousSignature=$renderOldSignature}
})
$renderSummary=[pscustomobject]@{Version=$Version;PreviousVersion=$PreviousVersion;Utc=[DateTime]::UtcNow.ToString('o');Methods=$renderLatest.Count;Passed=@($renderLatest.Values|Where-Object Passed).Count;Failed=$renderFailures.Count;Failures=$renderFailures;LatestPerMethod=@($renderLatest.Values|Sort-Object Method);Reports=$renderRuns.Name;Scope='Chronological latest recorded outcome per registered method. Does not erase failures/interruption or certify all source revisions/device inputs.'}
$renderSummary|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $renderDocs 'regression-consolidated.json') -Encoding utf8
[pscustomobject]@{Methods=$renderSummary.Methods;Passed=$renderSummary.Passed;Failed=$renderSummary.Failed;SameHistoricalSignature=@($renderFailures|Where-Object SamePreviousSignature).Count}|ConvertTo-Json
