param([int]$Samples=300)
$ErrorActionPreference='Stop'
if($Samples -lt 30 -or $Samples -gt 2000){throw 'Use 30-2000 bounded data-model samples.'}
$encounterRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$generation=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Resources/Worlds/world-generation-v1.json') -Raw | ConvertFrom-Json
$data=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Resources/Worlds/world-encounters-v1.json') -Raw | ConvertFrom-Json
$pt=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Resources/Localization/WorldEncounters/pt-BR.json') -Raw | ConvertFrom-Json
$en=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Resources/Localization/WorldEncounters/en.json') -Raw | ConvertFrom-Json
$script:checks=0
function Assert-Data([bool]$ok,[string]$why){$script:checks++;if(-not $ok){throw $why}}
Assert-Data ($data.schemaVersion -eq 1) 'Unsupported schema'
Assert-Data ($data.creatures.Count -eq 12 -and @($data.creatures.id | Select-Object -Unique).Count -eq 12) 'Creature ids'
Assert-Data (@($data.creatures.archetype | Sort-Object) -join ',' -eq '0,1,2,3,4,5,6,7,8,9,10,11') 'Creature enum coverage'
Assert-Data (@($data.biomes.biome | Sort-Object) -join ',' -eq '0,1,2,3,4,5,6') 'Biome coverage'
foreach($c in $data.creatures){
    Assert-Data ($c.weight -gt 0 -and $c.worldThemes.Count -gt 0) 'Invalid compatible weights'
    foreach($theme in $c.worldThemes){Assert-Data ($theme -in $generation.themes.id) "Orphan world theme $theme"}
    Assert-Data ($c.labelKey -in $pt.entries.key -and $c.labelKey -in $en.entries.key) 'Missing label'
}
foreach($b in $data.biomes){
    Assert-Data ($b.visitors.Count -gt 0 -and @($b.visitors | Select-Object -Unique).Count -eq $b.visitors.Count) 'Visitors duplicate/empty'
    foreach($v in $b.visitors){Assert-Data ($v -in $data.creatures.archetype) 'Orphan visitor'}
}
foreach($t in @($pt,$en)){Assert-Data (@($t.entries.key | Select-Object -Unique).Count -eq $t.entries.Count) 'Duplicate translation'}
Assert-Data (-not (Compare-Object $pt.entries.key $en.entries.key)) 'Locale key mismatch'
foreach($e in $pt.entries){
    $translation=$en.entries | Where-Object key -eq $e.key
    $left=@([regex]::Matches($e.text,'\{\w+\}') | ForEach-Object Value | Sort-Object) -join '|'
    $right=@([regex]::Matches($translation.text,'\{\w+\}') | ForEach-Object Value | Sort-Object) -join '|'
    Assert-Data ($left -eq $right) 'Named argument mismatch'
}
$writes=@(Get-ChildItem -LiteralPath (Join-Path $encounterRoot 'Assets/Scripts') -Filter '*.cs' -Recurse | Select-String -Pattern '\bsave\.worldThreat\s*=(?!=)')
Assert-Data ($writes.Count -eq 1 -and $writes[0].Path.EndsWith('WorldIdentityRules.cs')) 'Competing threat writer'
$service=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Scripts/GameSaveService.cs') -Raw
Assert-Data ($service.Contains('WorldIdentityRules.InitializeNew(save, true, true)')) 'Production new-save binding missing'
$tower=Get-Content -LiteralPath (Join-Path $encounterRoot 'Assets/Scripts/TowerRules.cs') -Raw
Assert-Data ($tower.Contains('if (freshDefinition) WorldEncounterRules.ApplyFloor(save, record);')) 'Historical floor not protected'
Assert-Data ($tower.IndexOf('WorldEncounterRules.ApplyFloor(save, record)') -gt $tower.IndexOf('WorldStoryRules.ApplyFloor(save, record)')) 'Narrative overwrites encounter'
foreach($binding in @(@('Assets/Scripts/DailyDungeonRules.cs','WorldEncounterRules.ApplyDungeon(save, run)'),@('Assets/Scripts/ExplorationDungeonRules.cs','WorldEncounterRules.ApplyDungeon(save, run)'),@('Assets/Scripts/Dungeons/DungeonActivityRules.cs','WorldEncounterRules.ApplyDungeon(s,run)'))){
    Assert-Data ((Get-Content -LiteralPath (Join-Path $encounterRoot $binding[0]) -Raw).Contains($binding[1])) 'Dungeon binding missing'
}
# Explicit DATA MODEL, not execution of C#. Same xorshift/selection formulas,
# so this detects bank/schema mistakes but does not prove actual gameplay.
function Next-Model([ref]$state,[int]$span){
    [long]$x=$state.Value
    $x=($x -bxor (($x -shl 13) -band 0xFFFFFFFFL)) -band 0xFFFFFFFFL
    $x=$x -bxor ($x -shr 17)
    $x=($x -bxor (($x -shl 5) -band 0xFFFFFFFFL)) -band 0xFFFFFFFFL
    if($x -eq 0){$x=0x6D2B79F5L};$state.Value=$x
    return [int]($x % $span)
}
function Weighted-Model($bank,[ref]$state){
    $total=0;foreach($entry in $bank){$total+=$entry.weight}
    $roll=Next-Model $state $total
    foreach($entry in $bank){$roll-=$entry.weight;if($roll -lt 0){return $entry}}
    throw 'Invalid model bank'
}
$rows=[Collections.Generic.List[object]]::new();$seen=[Collections.Generic.HashSet[string]]::new()
for($seed=1;$seed -le $Samples;$seed++){
    [long]$worldRandom=$seed -bxor 0x5717A11
    $theme=Weighted-Model $generation.themes ([ref]$worldRandom)
    [long]$creatureRandom=$seed -bxor 0x086FAC7
    $compatible=@($data.creatures | Where-Object {$theme.id -in $_.worldThemes})
    $primary=Weighted-Model $compatible ([ref]$creatureRandom);$null=$seen.Add($primary.id)
    $matches=0
    for($floor=1;$floor -le 10;$floor++){
        $floorSeed=$seed -bxor 0x314159 -bxor ($floor*104729)
        [long]$biomeRandom=$floorSeed -bxor 0x175101
        $biome=$theme.biomeKeys[(Next-Model ([ref]$biomeRandom) $theme.biomeKeys.Count)]
        $names=@('OpenPlains','Forest','Ruins','BurningVillage','Cavern','Swamp','FrozenPass')
        $index=[Array]::IndexOf($names,$biome);$actual=$primary
        if($floor -eq 4 -or $floor -eq 8){
            $bank=($data.biomes | Where-Object biome -eq $index).visitors
            [long]$visitorRandom=$floorSeed -bxor ($index*104729) -bxor 0x086B10
            $start=Next-Model ([ref]$visitorRandom) $bank.Count
            for($i=0;$i -lt $bank.Count;$i++){
                $candidate=$bank[($start+$i)%$bank.Count]
                if($candidate -ne $primary.archetype){$actual=$data.creatures | Where-Object archetype -eq $candidate;break}
            }
        }
        if($actual.id -eq $primary.id){$matches++}
        $rows.Add([pscustomobject]@{Scope='DATA MODEL, not C# gameplay';Seed=$seed;WorldTheme=$theme.id;DeclaredCreature=$primary.id;Floor=$floor;Biome=$biome;ExpectedCreature=$actual.id})
    }
    Assert-Data ($matches -ge 8) 'Data-model threat not predominant'
}
Assert-Data ($seen.Contains('giant-insects') -and $seen.Contains('goblins') -and $seen.Contains('undead')) 'Three required families not sampled'
$folder=Join-Path $encounterRoot ('Docs/0.86.0/DataChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$rows | Export-Csv -LiteralPath (Join-Path $folder 'data-model.csv') -NoTypeInformation -Encoding utf8
$memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
[pscustomobject]@{Status='PASS_DATA_ONLY';Checks=$script:checks;Samples=$Samples;Floors=$rows.Count;CreatureFamilies=@($seen | Sort-Object);AvailableMB=$memory.AvailableMBytes;CommitPercent=$memory.PercentCommittedBytesInUse;
Scope='JSON/localization/source bindings + independently executed data model; NOT runtime C#, Unity tests, save migration, screenshots, replay or build.'} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $folder 'result.json') -Encoding utf8
Get-Content -LiteralPath (Join-Path $folder 'result.json')
