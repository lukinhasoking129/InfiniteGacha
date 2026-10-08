param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
& (Join-Path $PSScriptRoot 'ValidateBaseHud.ps1') -Version 0.96.1 -FullSuite:$FullSuite -CaptureUI:$CaptureUI -BuildWindows:$BuildWindows
