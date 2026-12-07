$ErrorActionPreference='Stop'
$taskSource=[IO.Path]::GetFullPath('C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha/Assets/Resources/WeaponsSwampCityMeshyV114')
$taskRoot=[IO.Path]::GetFullPath('C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.114.0')
$taskTarget=[IO.Path]::GetFullPath((Join-Path $taskRoot 'Attempts/Unity-r01'))
if($taskSource -ne 'C:\Users\Usuario\Documents\Projetos\Unity\Infinite Gacha\InfiniteGacha\Assets\Resources\WeaponsSwampCityMeshyV114' -or -not $taskTarget.StartsWith($taskRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected exact paths.'}
if(Test-Path -LiteralPath $taskTarget){throw 'Attempt destination exists.'}
if(Get-Process Unity,blender -ErrorAction SilentlyContinue){throw 'Close owned jobs first.'}
$taskFiles=@(Get-ChildItem -LiteralPath $taskSource -Recurse -File)
if($taskFiles | Where-Object Extension -NotIn '.fbx','.png','.json','.asset','.prefab','.mat','.meta'){throw 'Unexpected attempt payload.'}
if(Test-Path -LiteralPath (Join-Path $taskSource 'MeshyWeaponsSwampCitySet.asset')){throw 'Do not move published native catalog.'}
New-Item -ItemType Directory -Path $taskTarget|Out-Null
$taskFiles | ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $taskTarget 'preserved-files.json') -Encoding utf8
Move-Item -LiteralPath $taskSource -Destination (Join-Path $taskTarget 'Native')
if(Test-Path -LiteralPath ($taskSource+'.meta')){Move-Item -LiteralPath ($taskSource+'.meta') -Destination (Join-Path $taskTarget 'Native.meta')}
Write-Output "Preserved $($taskFiles.Count) generated attempt files outside build Resources, recoverable at $taskTarget. No owner files deleted."
