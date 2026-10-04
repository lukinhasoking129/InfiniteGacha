param([string]$Version='0.74.0',[string]$BaselineRef='checkpoint-pre-v074-compositional-depth')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$folder=Join-Path $projectRoot "Docs/$Version";New-Item -ItemType Directory -Path $folder -Force|Out-Null
$catalogs=[Collections.Generic.List[object]]::new()
function Visit-Document($Value,[string]$Path,[string]$File){
    if($null -eq $Value){return}
    if($Value -is [Array]){
        $catalogs.Add([pscustomobject]@{File=$File;Bank=$Path;Count=$Value.Count;Meaning='Declared entries; not necessarily reachable combinations'})
        for($i=0;$i -lt $Value.Count;$i++){if($Value[$i] -is [pscustomobject]){Visit-Document $Value[$i] ($Path+'['+$i+']') $File}}
    }elseif($Value -is [pscustomobject]){
        foreach($property in $Value.PSObject.Properties){Visit-Document $property.Value ($Path+'.'+$property.Name) $File}
    }
}
foreach($file in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Resources') -Filter '*.json' -Recurse | Where-Object { $_.FullName -notmatch '\\Localization\\' }){
    $relative=$file.FullName.Substring($projectRoot.Length+1).Replace('\','/')
    Visit-Document (Get-Content -LiteralPath $file.FullName -Raw|ConvertFrom-Json) '$' $relative
}
$catalogs|Export-Csv -LiteralPath (Join-Path $folder 'catalog-bank-counts.csv') -NoTypeInformation -Encoding utf8
$banks=[Collections.Generic.List[object]]::new();$sites=[Collections.Generic.List[object]]::new()
foreach($file in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Scripts') -Filter '*.cs' -Recurse){
    $relative=$file.FullName.Substring($projectRoot.Length+1).Replace('\','/')
    $baseline=& git -C $projectRoot show ($BaselineRef+':'+$relative) 2>$null
    if($LASTEXITCODE -ne 0){continue}
    $source=$baseline -join "`n"
    foreach($match in [regex]::Matches($source,'\bstring\[\]\s+(?<name>\w+)\s*=\s*(?:new\s*(?:string)?\[\]\s*)?\{(?<body>[^{}]*?)\}',[Text.RegularExpressions.RegexOptions]::Singleline)){
        $name=$match.Groups['name'].Value;$count=[regex]::Matches($match.Groups['body'].Value,'"(?:[^"\\]|\\.)*"').Count
        $line=1+[regex]::Matches($source.Substring(0,$match.Index),"`n").Count
        $banks.Add([pscustomobject]@{File=$relative;Line=$line;Bank=$name;Count=$count;Class='Candidate literal bank; semantic classification in LEVANTAMENTO.md'})
    }
    $line=0
    foreach($text in $baseline){$line++;if($text -match '\b(Pick|Range)\(' -or $text -match 'Random\.'){$sites.Add([pscustomobject]@{File=$relative;Line=$line;Site=$text.Trim();Meaning='Selection candidate; includes numeric rolls and fixed mechanical categories'})}}
}
$banks|Export-Csv -LiteralPath (Join-Path $folder 'literal-banks-before.csv') -NoTypeInformation -Encoding utf8
$sites|Export-Csv -LiteralPath (Join-Path $folder 'selection-sites-before.csv') -NoTypeInformation -Encoding utf8
Write-Output "Inventory: $($catalogs.Count) catalog arrays, $($banks.Count) literal banks, $($sites.Count) selection sites. Candidates are not all cosmetic generators."
