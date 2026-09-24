param([switch]$Apply)

$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$scripts = [IO.Path]::GetFullPath((Join-Path $root 'Assets/Scripts'))
$utf8 = [Text.UTF8Encoding]::new($false)

function Assert-WithinScripts([string]$path) {
    $resolved = [IO.Path]::GetFullPath($path)
    if (-not $resolved.StartsWith($scripts + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Destino fora de Assets/Scripts: $resolved"
    }
}

function Lines([string[]]$source, [int]$first, [int]$last) {
    if ($first -lt 1 -or $last -gt $source.Length -or $first -gt $last) { throw "Faixa inválida $first..$last" }
    return $source[($first - 1)..($last - 1)]
}

function Wrap([string]$usings, [string]$declaration, [string[]]$body) {
    return @($usings -split [regex]::Escape('`n')) + @('', $declaration, '{') + $body + @('}')
}

function Split-Source([string]$name, [string]$hash, [int]$expectedLines,
    [string]$usings, [string]$declaration, [scriptblock]$layout) {
    $path = Join-Path $scripts $name
    Assert-WithinScripts $path
    $actualHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash
    if ($actualHash -ne $hash) { throw "$name mudou antes da divisão: $actualHash" }
    $source = [IO.File]::ReadAllLines($path)
    if ($source.Length -ne $expectedLines) { throw "$name tem $($source.Length) linhas, esperado $expectedLines" }
    $outputs = & $layout $source $usings $declaration
    foreach ($entry in $outputs.GetEnumerator()) {
        $destination = Join-Path $scripts $entry.Key
        Assert-WithinScripts $destination
        if ($entry.Key -ne $name -and [IO.File]::Exists($destination)) { throw "Destino já existe: $destination" }
    }
    if (-not $Apply) { Write-Output "$name -> $($outputs.Keys -join ', ')"; return }
    foreach ($entry in $outputs.GetEnumerator()) {
        $destination = Join-Path $scripts $entry.Key
        [IO.File]::WriteAllLines($destination, [string[]]$entry.Value, $utf8)
    }
    Write-Output "$name dividido em $($outputs.Count) arquivos."
}

Split-Source 'NexusWorldView.cs' 'E8BE7A39886212E36864C22603CCB6A32903AA5629393AD13B80515ADE8D9E72' 2325 `
    'using System;`nusing System.Collections.Generic;`nusing UnityEngine;`nusing UnityEngine.EventSystems;`nusing UnityEngine.UI;' `
    'public sealed partial class NexusWorldView' {
    param($s, $u, $d)
    if ($s[635] -notmatch 'ChooseNextDestination' -or $s[995] -notmatch 'BuildIsland') { throw 'Limites NexusWorldView alterados' }
    @{
        'NexusWorldView.cs' = @(Lines $s 1 635) + @('}')
        'NexusWorldView.Residents.cs' = Wrap $u $d (Lines $s 636 995)
        'NexusWorldView.Buildings.cs' = Wrap $u $d (Lines $s 996 1848)
        'NexusWorldView.EditingCamera.cs' = Wrap $u $d (Lines $s 1849 2135)
        'NexusWorldView.RenderHelpers.cs' = Wrap $u $d (Lines $s 2136 2324)
    }
}

Split-Source 'MissionSimulation.cs' 'A0BE82F772D4C8551503EBB192856874B2650EE156C176DECED50B5FE6FBD630' 1981 `
    'using System;`nusing System.Collections.Generic;' 'public static partial class MissionSimulation' {
    param($s, $u, $d)
    if ($s[956] -notmatch 'ResolveInternalConflict' -or $s[1846] -notmatch 'SpawnWave') { throw 'Limites MissionSimulation alterados' }
    $main = @(Lines $s 1 956) + @('}')
    $main[243] = $main[243].Replace('public static class MissionSimulation', 'public static partial class MissionSimulation')
    @{
        'MissionSimulation.cs' = $main
        'MissionSimulation.AI.cs' = Wrap $u $d (Lines $s 957 1171)
        'MissionSimulation.Combat.cs' = Wrap $u $d (Lines $s 1172 1448)
        'MissionSimulation.Navigation.cs' = Wrap $u $d (Lines $s 1449 1666)
        'MissionSimulation.Consequences.cs' = Wrap $u $d (Lines $s 1667 1846)
        'MissionSimulation.Spawning.cs' = Wrap $u $d (Lines $s 1847 1980)
    }
}

Split-Source 'ExpeditionArenaView.cs' 'C9B684BA1F4FA9F0684EF701CE70918418912EB4E3FA745E544B4E8A59697832' 1767 `
    'using System.Collections.Generic;`nusing System.Text;`nusing UnityEngine;`nusing UnityEngine.Events;`nusing UnityEngine.UI;' `
    'public sealed partial class ExpeditionArenaView' {
    param($s, $u, $d)
    if ($s[717] -notmatch 'PickTarget' -or $s[833] -notmatch 'Material' -or $s[1124] -notmatch 'BuildWorldRoutes') {
        throw 'Limites ExpeditionArenaView alterados'
    }
    $main = @(Lines $s 1 717) + @('}')
    $main[7] = $main[7].Replace('public sealed class ExpeditionArenaView', 'public sealed partial class ExpeditionArenaView')
    @{
        'ExpeditionArenaView.cs' = $main
        'ExpeditionArenaView.InputCamera.cs' = Wrap $u $d (Lines $s 718 833)
        'ExpeditionArenaView.Ground.cs' = Wrap $u $d (Lines $s 834 1124)
        'ExpeditionArenaView.Landmarks.cs' = Wrap $u $d (Lines $s 1125 1575)
        'ExpeditionArenaView.Rendering.cs' = Wrap $u $d (Lines $s 1576 1766)
    }
}

Split-Source 'NexusFacilitiesUI.cs' 'E5151DFADC39B8EB87CE6BFAACB26E353BB532E6A1A6E56CCB865110CAC1CD11' 1068 `
    'using System.Collections.Generic;`nusing System.Text;`nusing UnityEngine;`nusing UnityEngine.EventSystems;`nusing UnityEngine.UI;' `
    'public sealed partial class NexusNavigationUI' {
    param($s, $u, $d)
    if ($s[225] -notmatch 'BuildConstructionCatalog' -or $s[619] -notmatch 'CloseBasePopups') { throw 'Limites NexusFacilitiesUI alterados' }
    @{
        'NexusFacilitiesUI.cs' = @(Lines $s 1 225) + @(Lines $s 620 1068)
        'NexusFacilitiesUI.BaseInteractions.cs' = Wrap $u $d (Lines $s 226 619)
    }
}
