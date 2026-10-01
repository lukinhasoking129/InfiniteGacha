param([string]$Project=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath($Project)
$rows=[Collections.Generic.List[object]]::new()
# Includes readers, writers, forwarding paths and pre-template rule/UI prose.
$paths=& rg --files (Join-Path $taskRoot 'Assets/Scripts') -g '*.cs'
foreach($path in $paths){
    $lines=[IO.File]::ReadAllLines($path)
    $relative=[IO.Path]::GetRelativePath($taskRoot,$path).Replace('\','/')
    for($i=0;$i -lt $lines.Length;$i++){
        $line=$lines[$i].Trim()
        if($relative -match '/Localization/' -or $relative -match '/HeroInstance.cs$'){continue}
        $isField=$line -match '\b(lastEvent|nexusEventText|deploymentDemandText|outOfControlReason)\b'
        $isTemplate=$line -match 'CampaignEventText.Source\('
        $isFlavor=$relative -match '/(CampaignRules|NexusRules|TowerRules|TutorialRules).cs$' -and
            ($line -match '(message = |return |consequences.Add\(|AddLog\()') -and $line -match '"'
        if(-not ($isField -or $isTemplate -or $isFlavor)){continue}
        $key='';$state='encaminhamento/consulta';$test='golden P02; suíte do domínio proprietário'
        if($line -match 'CampaignEventText.Source\("([^"]+)"'){
            $key='campaign66.'+$Matches[1];$state='template source/display v066'
        } elseif($line -match 'CampaignEventText.Source\('){$state='seleção de template v066'}
        elseif($line -match 'CampaignEventText.Present\('){$state='projeção contextual na UI';$test='V066PlayModeChecks; V066DomainChecks'}
        elseif($line -match 'GameText.GetSource\("([^"]+)"'){$key=$Matches[1];$state='template preexistente P18'}
        elseif($line -match 'HeroDemandText|DemandSummary|LockedDemandSummary'){$state='progresso vivo da exigência';$test='V066DomainChecks; V066PlayModeChecks'}
        elseif($line -match '(lastEvent|nexusEventText) = "'){$state='default legado preservado; projeção compatível'}
        elseif($line -match '(return |message = |consequences.Add\().*"'){$state='texto interno/retorno legado; consultar limites'}
        $rows.Add([pscustomobject]@{arquivo=$relative;linha=$i+1;estado=$state;chave=$key;evidencia=$line;teste=$test})
    }
}
$output=Join-Path $taskRoot 'Docs/0.66.0/INVENTARIO-TEXTOS.csv'
$rows | Sort-Object arquivo,linha | Export-Csv -LiteralPath $output -NoTypeInformation -Encoding utf8
Write-Output "Inventory: $($rows.Count) source locations -> $output"
