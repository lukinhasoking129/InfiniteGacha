param([string]$Version='0.76.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$source=Join-Path $projectRoot 'Docs/Economy/v0.71.0/gem-rhythm.csv'
$p21=Join-Path $projectRoot 'Docs/Economy/v0.75.1/result.json'
$catalog=Join-Path $projectRoot 'Assets/Resources/Content/v1/return-loop.json'
$data=Get-Content -LiteralPath $catalog -Raw | ConvertFrom-Json
$validation=Get-Content -LiteralPath $p21 -Raw | ConvertFrom-Json
if(-not $validation.passed){throw 'Published P21 validation is not passing.'}
# This is consumption of the published P21 trace, NOT a new progression simulation.
$daily=($data.daily | Sort-Object {$_.reward.gems} -Descending | Select-Object -First $data.dailyCount | ForEach-Object {$_.reward.gems} | Measure-Object -Sum).Sum
$weekly=($data.weekly | Sort-Object {$_.reward.gems} -Descending | Select-Object -First $data.weeklyCount | ForEach-Object {$_.reward.gems} | Measure-Object -Sum).Sum
$inputRows=@(Import-Csv -LiteralPath $source | Where-Object {$_.curve -eq 'v071'})
$folder=Join-Path $projectRoot ("Docs/Economy/Return-v$Version/"+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder | Out-Null
$rows=[Collections.Generic.List[object]]::new()
$summaries=[Collections.Generic.List[object]]::new()
foreach($scenario in @($inputRows.scenario | Sort-Object -Unique)){
    $extra=0;$gross=0;$firstBefore=0;$firstAfter=0
    $timeline=@($inputRows | Where-Object {$_.scenario -eq $scenario} | Sort-Object {[int]$_.day})
    foreach($row in $timeline){
        $day=[int]$row.day
        $login=[int]$data.login[($day-1)%7].gems
        $week=if($day%7 -eq 0){[int]$weekly}else{0}
        $extra+=[int]$daily+$week+$login
        $gross+=[int]$row.tower+[int]$row.contract+[int]$row.daily+[int]$row.weekly+[int]$row.feats
        $before=[int]$row.net_balance;$after=$before+$extra
        if($firstBefore -eq 0 -and $before -ge 500){$firstBefore=$day}
        if($firstAfter -eq 0 -and $after -ge 500){$firstAfter=$day}
        $rows.Add([pscustomobject]@{scenario=$scenario;day=$day;assumed_minutes=$row.assumed_minutes;base_net=$before;agenda_daily=$daily;agenda_weekly=$week;login=$login;extra_cumulative=$extra;projected_net=$after;advanced_before=[math]::Floor($before/500);advanced_after=[math]::Floor($after/500)})
    }
    $last=$timeline[-1];$ratio=$extra/$gross
    if($timeline.Count -ne 28 -or $ratio -gt .1){throw "Retention projection exceeds 10% recurring increment or trace incomplete: $scenario"}
    $summaries.Add([pscustomobject]@{scenario=$scenario;days_first_advanced_before=$firstBefore;days_first_advanced_after=$firstAfter;base_gross_28=$gross;recurring_extra_28=$extra;increase_percent=[math]::Round(100*$ratio,3);advanced_before=[math]::Floor([int]$last.net_balance/500);advanced_after=[math]::Floor(([int]$last.net_balance+$extra)/500)})
}
$rows | Export-Csv -LiteralPath (Join-Path $folder 'projection.csv') -NoTypeInformation -Encoding UTF8
$summaries | Export-Csv -LiteralPath (Join-Path $folder 'summary.csv') -NoTypeInformation -Encoding UTF8
$report=[pscustomobject]@{
    version=$Version;kind='published-P21-consumption-not-new-simulation';dateUtc=[DateTime]::UtcNow.ToString('O');passed=$true
    source=$source;sourceHash=(Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
    p21=$p21;p21Hash=$validation.deterministicHash;p21Checks=$validation.checks
    catalogHash=(Get-FileHash -LiteralPath $catalog -Algorithm SHA256).Hash;output=$folder
    assumptions=@('Published P21 v071 trace: 40-minute session, 3 tower clears, 1 contract, 1 daily gathering; weekly gathering after floor20.','28 consecutive UTC visits; all selected tasks completed and all rewards manually claimed; storage has room.','Weekly rewards modelled at day7/14/21/28, regardless of real start weekday; maximum recurring budget, not human playtime evidence.','No initial gems, no codex/event one-off rewards added, no additional recurring activity simulated.','Actual misses, full storage, defeat and consent do not increase reward budget. Offline forward clock manipulation is not prevented without server.')
    summaries=$summaries.ToArray()
}
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $folder 'result.json') -Encoding utf8
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $projectRoot "Docs/$Version/economy-consumed.json") -Encoding utf8
Write-Output "Published P21 projection passed: $folder"
$summaries | Format-Table
