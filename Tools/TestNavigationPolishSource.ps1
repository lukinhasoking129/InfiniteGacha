param([string]$Version='0.100.2')
$ErrorActionPreference='Stop'
$polishRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$polishRules=Get-Content -LiteralPath (Join-Path $polishRoot 'Assets/Scripts/NexusNavigationLayoutRules.cs') -Raw
$polishChecks=Get-Content -LiteralPath (Join-Path $polishRoot 'Assets/Editor/V1002DomainChecks.cs') -Raw
$polishCode=[regex]::Replace(($polishRules+"`n"+$polishChecks),'(?m)^using [^;]+;\s*','')
$polishStubs=@'
public static class GameSaveService {public static bool IsValidationSession {get{return true;}}}
namespace UnityEditor {public static class EditorApplication {public static void Exit(int code){throw new System.NotSupportedException("Not a Unity runtime");}}}
'@
Add-Type -TypeDefinition ("using System;using System.Collections.Generic;using System.IO;using UnityEditor;`n"+$polishCode+$polishStubs)
$polishCount=[V1002DomainChecks]::CheckLayout()
$polishMessage="PASS $polishCount assertions, executed production layout geometry. NOT Unity lifecycle, text rendering, screenshot or performance certification."
$polishFolder=Join-Path $polishRoot "Docs/$Version"
New-Item -ItemType Directory -Path $polishFolder -Force | Out-Null
$polishMessage | Set-Content -LiteralPath (Join-Path $polishFolder 'source-layout-result.txt') -Encoding utf8
Write-Output $polishMessage
