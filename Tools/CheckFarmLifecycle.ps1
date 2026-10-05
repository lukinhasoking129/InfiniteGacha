param([string]$Version='0.84.0')
$ErrorActionPreference='Stop'
$farmRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: lightweight check not launched.'}
function Read-Source([string]$path){[IO.File]::ReadAllText((Join-Path $farmRoot $path))}
function Without-Usings([string]$code){[regex]::Replace($code,'(?m)^using .*;\r?\n','')}
function Production-Method([string]$code,[string]$signature){
    $start=$code.IndexOf($signature,[StringComparison]::Ordinal)
    if($start -lt 0){throw "Source signature changed: $signature"}
    $next=$code.IndexOf("`n    public static ",$start+1,[StringComparison]::Ordinal)
    if($next -lt 0){$next=$code.LastIndexOf('}')}
    # The selected methods contain no following private method. Source boundaries
    # are explicit; changes to signatures fail instead of falling back to a copy.
    return $code.Substring($start,$next-$start)
}
$rules=Read-Source 'Assets/Scripts/Dungeons/DungeonActivityRules.cs'
$methods=''
foreach($signature in @('public static bool Enabled(','public static long Now(','public static int Day(','public static int PayGems(','public static bool IsReserved(','public static bool TeamReserved(','public static bool Accrue(')){
    $methods+=(Production-Method $rules $signature)+"`n"
}
# Day precedes Week, so its expression-bodied method is selected individually.
$legacy=(& git -C $farmRoot show 'b60f2f1:Assets/Scripts/CurrencyManager.cs') -join "`n"
if($LASTEXITCODE -ne 0){throw 'v083 source unavailable; diagnostic baseline must be preserved.'}
$legacy=$legacy.Replace('class CurrencyManager','class LegacyCurrencyManager')
$source=(Read-Source 'Tools/Tests/FarmLifecycleHarness.cs')+"`npublic static partial class DungeonActivityRules {`n"+$methods+"`n}`n"
foreach($path in @('Assets/Scripts/DeterministicRandom.cs','Assets/Scripts/Dungeons/DailyFarmRules.cs','Assets/Scripts/Dungeons/DungeonActivityRunner.cs','Assets/Scripts/CurrencyManager.cs')){
    $source+="`n"+(Without-Usings (Read-Source $path))
}
$source+="`n"+(Without-Usings $legacy)
Add-Type -TypeDefinition $source
$d=Read-Source 'Assets/Resources/Content/v1/dungeons.json' | ConvertFrom-Json
foreach($field in @('farmMinutes','catchupHours','farmCargoPerHero','farmExperiencePerHero','dailyGemCap','weeklyGemCap')){[DungeonContent]::Data.$field=$d.$field}
[GemIncomeRules]::Data.farmGemsPerCycle=(Read-Source 'Assets/Resources/Content/v1/gem-income.json' | ConvertFrom-Json).farmGemsPerCycle
[BalanceCatalog]::Economy.dailyCargoMaterialMultiplier=(Read-Source 'Assets/Resources/Content/v1/balance.json' | ConvertFrom-Json).economy.dailyCargoMaterialMultiplier
$count=[FarmLightChecks]::Run()
$pt=Read-Source 'Assets/Resources/Localization/Dungeons/pt-BR.json' | ConvertFrom-Json
$en=Read-Source 'Assets/Resources/Localization/Dungeons/en.json' | ConvertFrom-Json
foreach($table in @($pt,$en)){if(@($table.entries.key | Group-Object | Where-Object Count -gt 1).Count){throw 'Duplicate localization keys'}}
if(Compare-Object $pt.entries.key $en.entries.key){throw 'Localization key mismatch'}
foreach($entry in $pt.entries){
    $english=$en.entries | Where-Object key -eq $entry.key
    $argsPt=@([regex]::Matches($entry.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    $argsEn=@([regex]::Matches($english.text,'\{\w+\}') | ForEach-Object Value | Sort-Object)
    if(($argsPt -join '|') -ne ($argsEn -join '|')){throw "Localization arguments differ: $($entry.key)"}
}
$folder=Join-Path $farmRoot "Docs/$Version/LightChecks/$(Get-Date -Format 'yyyyMMdd-HHmmss')"
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$result=[pscustomobject]@{Status='PASS';Checks=$count;Seeds=80;LegacyLostGold=[FarmLightChecks]::LegacyLostGold;LegacyLostGems=[FarmLightChecks]::LegacyLostGems;
    FarmMinutes=$d.farmMinutes;CatchupHours=$d.catchupHours;XpPerCycle=$d.farmExperiencePerHero;LocalizedKeys=$pt.entries.Count;
    Scope='Real farm/runner/clock/accrue/pay-gems/currency/RNG source; engine, DTO, in-memory persistence, material identity and hero-development doubles. NOT Unity PlayMode, real disk migration, screenshots or player build.'}
$result | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $folder 'result.json') -Encoding utf8
$result | Format-List
