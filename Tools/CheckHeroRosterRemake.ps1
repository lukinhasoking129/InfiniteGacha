param([string]$Version='0.91.0',[switch]$VerifyObservedPersonalSave)
$ErrorActionPreference='Stop'
$rosterRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$rosterChecks=0
function Assert-RosterData([bool]$Value,[string]$Message){
    $script:rosterChecks++
    if(-not $Value){throw $Message}
}
$rosterDocs=@{}
foreach($locale in @('pt-BR','en')){
    $data=Get-Content -LiteralPath (Join-Path $rosterRoot "Assets/Resources/Localization/HeroRosterRemake/$locale.json") -Raw -Encoding utf8 | ConvertFrom-Json
    Assert-RosterData ($data.schemaVersion -eq 1 -and $data.locale -eq $locale) "Wrong localization schema/locale: $locale"
    $index=@{}
    foreach($entry in $data.entries){
        Assert-RosterData (-not $index.ContainsKey($entry.key)) "Duplicate key: $locale/$($entry.key)"
        Assert-RosterData ($entry.key.StartsWith('roster91.') -and -not [string]::IsNullOrWhiteSpace($entry.text)) "Invalid translation: $($entry.key)"
        $index[$entry.key]=$entry.text
    }
    $rosterDocs[$locale]=$index
}
Assert-RosterData ($rosterDocs['pt-BR'].Count -eq $rosterDocs['en'].Count) 'PT/EN key counts differ'
foreach($key in $rosterDocs['pt-BR'].Keys){
    Assert-RosterData ($rosterDocs['en'].ContainsKey($key)) "Missing EN: $key"
    $pt=@([regex]::Matches($rosterDocs['pt-BR'][$key],'\{([A-Za-z0-9_]+)\}') | ForEach-Object {$_.Groups[1].Value} | Sort-Object -Unique)
    $en=@([regex]::Matches($rosterDocs['en'][$key],'\{([A-Za-z0-9_]+)\}') | ForEach-Object {$_.Groups[1].Value} | Sort-Object -Unique)
    Assert-RosterData (($pt -join '|') -eq ($en -join '|')) "Placeholder mismatch: $key"
}
$rosterSources=@(Get-ChildItem -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts') -Filter 'HeroRoster*.cs')
$rosterSources+=@(Get-ChildItem -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts') -Filter 'Roster*.cs')
$rosterSources+=Get-Item -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts/NexusNavigationUI.HeroCollection.cs')
$rosterSources+=@(Get-ChildItem -LiteralPath (Join-Path $rosterRoot 'Assets/Editor') -Filter 'V091*.cs')
$rosterSources+=Get-Item -LiteralPath (Join-Path $rosterRoot 'Assets/Editor/HeroRosterTestAccess.cs')
foreach($source in $rosterSources){
    Assert-RosterData (Test-Path -LiteralPath ($source.FullName+'.meta')) "Missing Unity metadata: $($source.Name)"
    Assert-RosterData ($source.Length -lt 60KB) "Oversized new file: $($source.Name)"
}
$rosterCard=Get-Content -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts/HeroRosterCardView.cs') -Raw
Assert-RosterData ($rosterCard -notmatch 'new RenderTexture|CreateHeroPreview|Instantiate\(') 'A card must not own a live 3D model'
$rosterQuery=Get-Content -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts/HeroRosterQuery.cs') -Raw
Assert-RosterData ($rosterQuery -notmatch 'UnityEngine.Random|DeterministicRandom|GameSaveService.Save|DisplayClass\(') 'Query must be read-only/no campaign RNG'
Assert-RosterData ((Get-Content -LiteralPath (Join-Path $rosterRoot 'Assets/Scripts/GameSaveData.cs') -Raw) -match 'LatestVersion\s*=\s*46') 'Save envelope changed'
$rosterErrors=$null;$rosterTokens=$null
foreach($name in @('CheckHeroRosterRemake.ps1','ValidateHeroRosterRemake.ps1')){
    [System.Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot $name),[ref]$rosterTokens,[ref]$rosterErrors)|Out-Null
    Assert-RosterData ($rosterErrors.Count -eq 0) "PowerShell syntax errors: $name"
}
$rosterExpected=@{
 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json'='82408556C78958F2501175F199C77B868FA1E5B1F5289AD43CD7F7A5B0E42E7A'
 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json'='B24D3913E1DB71CC2A04029F232CF5181EEDEA93D7FDE157776143C05E378EA7'
}
if($Version -eq '0.91.1'){
    # New observation before this revision. Never restore an older release's personal save.
    $rosterExpected['C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json']='4CE63D8C72A7CB256CEFD61F9B68CF80064880F7AE07A830FDF3BAD7DA459E68'
    $rosterExpected['C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json']='4CE63D8C72A7CB256CEFD61F9B68CF80064880F7AE07A830FDF3BAD7DA459E68'
}
$rosterExpected[(Join-Path $rosterRoot 'Docs/0.45.4/golden-baseline.json')]='27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'
$rosterPreserved=@()
foreach($path in $rosterExpected.Keys){
    if(-not (Test-Path -LiteralPath $path)){
        if($path -like '*LocalLow*' -and -not $VerifyObservedPersonalSave){continue}
        throw "Missing preservation target: $path"
    }
    $hash=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    $matches=$hash -eq $rosterExpected[$path]
    if($path -notlike '*LocalLow*' -or $VerifyObservedPersonalSave){Assert-RosterData $matches "Preservation hash mismatch: $path"}
    $rosterPreserved+=[pscustomobject]@{File=[IO.Path]::GetFileName($path);Sha256=$hash;MatchesObservation=$matches}
}
$rosterOutput=Join-Path $rosterRoot "Docs/$Version/StaticChecks/$(Get-Date -Format 'yyyyMMdd-HHmmss')"
New-Item -ItemType Directory -Path $rosterOutput -Force | Out-Null
[pscustomobject]@{Version=$Version;Passed=$true;Checks=$rosterChecks;EnglishKeys=$rosterDocs['en'].Count;Sources=@($rosterSources | ForEach-Object {[pscustomobject]@{Name=$_.Name;Sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}});PreservedHashes=$rosterPreserved;PreservationScope='Version-specific observation on 2026-10-06; older release hashes may differ after user play. Never restore/overwrite current progress. The optional verification flag checks this observation only.';Scope='Structural/data checks ONLY. Not C# compilation, Unity execution, visual acceptance or FPS.'} |
 ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $rosterOutput 'result.json') -Encoding utf8
Write-Output "PASS $rosterChecks structural checks; $rosterOutput. Unity/playtest/build remain separate."
