param([string]$Version='0.100.0')
$ErrorActionPreference='Stop'
$navProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$navResults=[Collections.Generic.List[object]]::new()
function Assert-Nav([bool]$Ok,[string]$Name,[string]$Scope='Static source/JSON') {
    $navResults.Add([pscustomobject]@{Name=$Name;Passed=$Ok;Scope=$Scope})
    if(-not $Ok){throw "Navigation check failed: $Name"}
}
$navPt=Get-Content -LiteralPath (Join-Path $navProject 'Assets/Resources/Localization/NavigationRemake/pt-BR.json') -Raw | ConvertFrom-Json
$navEn=Get-Content -LiteralPath (Join-Path $navProject 'Assets/Resources/Localization/NavigationRemake/en.json') -Raw | ConvertFrom-Json
Assert-Nav ((Compare-Object (@($navPt.entries.key)|Sort-Object) (@($navEn.entries.key)|Sort-Object)).Count -eq 0) 'PT/EN key parity'
Assert-Nav (@($navPt.entries.key | Select-Object -Unique).Count -eq $navPt.entries.Count) 'No duplicate keys'
foreach($entry in $navPt.entries) {
    $translation=$navEn.entries|Where-Object key -eq $entry.key
    $argsPt=@([regex]::Matches($entry.text,'\{\w+\}')|ForEach-Object Value|Sort-Object)
    $argsEn=@([regex]::Matches($translation.text,'\{\w+\}')|ForEach-Object Value|Sort-Object)
    Assert-Nav ((Compare-Object $argsPt $argsEn).Count -eq 0) ('Arguments '+$entry.key)
}
# Execute the actual production preference methods. Unity persistence APIs are
# deliberately unavailable here; this does NOT certify PlayerPrefs/JsonUtility.
$navProduction=Get-Content -LiteralPath (Join-Path $navProject 'Assets/Scripts/NexusNavigationPreferences.cs') -Raw
$navStubs=@'
public sealed class NexusHudPreferences { public bool expanded; public int[] shortcuts; }
namespace UnityEngine {
 public static class PlayerPrefs {
  public static bool HasKey(string k) { throw new System.NotSupportedException("Not a Unity runtime"); }
  public static string GetString(string k) { throw new System.NotSupportedException(); }
  public static void SetString(string k,string v) { throw new System.NotSupportedException(); }
  public static void Save() { throw new System.NotSupportedException(); }
 }
 public static class JsonUtility {
  public static T FromJson<T>(string s) { throw new System.NotSupportedException("Not a Unity serializer"); }
  public static string ToJson(object o) { throw new System.NotSupportedException(); }
 }
}
'@
Add-Type -TypeDefinition ($navProduction+$navStubs)
$navBad=[NexusNavigationPreferences]::new();$navBad.shortcuts=@(-1,1,1,999,7)
$navClean=[NexusNavigationPreferences]::Sanitize($navBad)
Assert-Nav ($navBad.shortcuts.Count -eq 5 -and $navClean.shortcuts.Count -eq 3) 'Normalization is detached and deduplicates' 'Executed production C# (no Unity)'
Assert-Nav ($navClean.shortcuts -contains 4) 'Base restored' 'Executed production C# (no Unity)'
for($i=0;$i -lt 1000;$i++){
    $navClean.Toggle($i%8);$navClean.Move($i%8,$(if($i%2){-1}else{1}))
    Assert-Nav ($navClean.shortcuts -contains 4) ('Base survives customization '+$i) 'Executed production C# (no Unity)'
    Assert-Nav (@($navClean.shortcuts|Select-Object -Unique).Count -eq $navClean.shortcuts.Count) ('Unique IDs '+$i) 'Executed production C# (no Unity)'
}
$navOld=[NexusHudPreferences]::new();$navOld.expanded=$true;$navOld.shortcuts=@(2,7,0,5,3,4,1,6)
$navMigrated=[NexusNavigationPreferences]::FromLegacy($navOld)
Assert-Nav ($navMigrated.shortcuts[0] -eq 6 -and $navMigrated.shortcuts.Count -eq 7 -and $navOld.shortcuts[0] -eq 2) 'Legacy order mapping preserves original' 'Executed production C# (no Unity)'
Assert-Nav ([NexusNavigationPreferences]::Key($true) -ne [NexusNavigationPreferences]::Key($false)) 'Device preference keys independent' 'Executed production C# (no Unity)'
Assert-Nav (@([NexusNavigationPreferences]::Destinations|Select-Object -Unique).Count -eq 8) 'Eight official routes including teams' 'Executed production C# (no Unity)'
$navAll=(Get-ChildItem -LiteralPath (Join-Path $navProject 'Assets/Scripts') -Filter 'NexusGlobalNavigationView*.cs'|ForEach-Object {Get-Content -LiteralPath $_.FullName -Raw})-join "`n"
Assert-Nav ($navAll -notmatch 'new DeterministicRandom|Random\.Range|GameSaveService\.Save\(') 'Chrome has no RNG or campaign save commands'
Assert-Nav ($navAll -notmatch 'AddComponent<Camera>|new RenderTexture') 'Chrome creates no cameras or render textures'
$navRouter=Get-Content -LiteralPath (Join-Path $navProject 'Assets/Scripts/NexusNavigationUI.cs') -Raw
Assert-Nav ($navRouter -notmatch 'Rect\("NexusTabs"|AddVisibleFrame\(navigation') 'Old duplicated nav rail removed'
Assert-Nav ($navRouter -match 'destination == CurrentPage' -and $navRouter -match 'SummonPresentationBusy') 'Idempotent routing and ceremony gate present'
$navReport=Join-Path $navProject "Docs/$Version/source-checks.json"
$navResults | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $navReport -Encoding utf8
Write-Output "PASS $($navResults.Count) scoped checks. Production preferences executed; Unity rendering/persistence/PlayMode NOT tested. Report: $navReport"
