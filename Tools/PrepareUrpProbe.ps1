$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$probeRoot = Join-Path $projectRoot 'ValidationProjects/URP-v044'
New-Item -ItemType Directory -Force -Path $probeRoot | Out-Null
# A separate project: never replace the production render pipeline or packages.
robocopy (Join-Path $projectRoot 'Assets') (Join-Path $probeRoot 'Assets') /E /XD Source /XF *.blend *.blend1 /NJH /NJS /NFL /NDL | Out-Null
if($LASTEXITCODE -gt 7){throw 'Failed to copy probe assets'}
robocopy (Join-Path $projectRoot 'ProjectSettings') (Join-Path $probeRoot 'ProjectSettings') /E /NJH /NJS /NFL /NDL | Out-Null
if($LASTEXITCODE -gt 7){throw 'Failed to copy project settings'}
New-Item -ItemType Directory -Force -Path (Join-Path $probeRoot 'Packages') | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'URP/manifest.json') -Destination (Join-Path $probeRoot 'Packages/manifest.json')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'URP/UrpSliceProbe.cs') -Destination (Join-Path $probeRoot 'Assets/Editor/UrpSliceProbe.cs')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'URP/ManhwaUrp.shader') -Destination (Join-Path $probeRoot 'Assets/Resources/ManhwaUrp.shader')
Write-Output $probeRoot
