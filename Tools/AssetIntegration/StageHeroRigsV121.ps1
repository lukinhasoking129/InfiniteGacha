$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$heroRigSource='C:/Users/Usuario/Downloads/Meshy_AI_assets_20261022_174344.zip'
$heroRigExpected='36FDF8BA8D09C6FFCD3D4B90D4D4765E83A56C19420080C2D60E4BBE819DC4C5'
$heroRigDestination='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.121.0/Rigs-r01'
if((Get-FileHash -LiteralPath $heroRigSource).Hash -ne $heroRigExpected){throw 'Rig ZIP changed.'}
if(Test-Path -LiteralPath $heroRigDestination){throw 'Never overwrite extracted rigs.'}
$heroRigZip=[IO.Compression.ZipFile]::OpenRead($heroRigSource)
try{
 $heroRigSeen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
 foreach($heroRigEntry in $heroRigZip.Entries){
  if($heroRigEntry.FullName -match '(^|[/\\])\.\.([/\\]|$)|^[A-Za-z]:|^[/\\]' -or -not $heroRigSeen.Add($heroRigEntry.FullName)){throw 'Unsafe/duplicate rig entry.'}
  if(($heroRigEntry.ExternalAttributes -shr 16 -band 0xF000) -eq 0xA000){throw 'ZIP symlink.'}
  if(-not $heroRigEntry.FullName.EndsWith('/') -and [IO.Path]::GetExtension($heroRigEntry.FullName) -notin '.fbx','.png'){throw 'Unexpected payload.'}
 }
 if(($heroRigZip.Entries|Measure-Object Length -Sum).Sum -gt 128MB -or (Get-PSDrive C).Free -lt 11GB){throw 'Extraction reserve.'}
 foreach($heroRigEntry in $heroRigZip.Entries){
  $heroRigTarget=[IO.Path]::GetFullPath((Join-Path $heroRigDestination $heroRigEntry.FullName))
  if(-not $heroRigTarget.StartsWith([IO.Path]::GetFullPath($heroRigDestination)+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Escaped destination.'}
  if($heroRigEntry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $heroRigTarget -Force|Out-Null;continue}
  New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($heroRigTarget)) -Force|Out-Null
  [IO.Compression.ZipFileExtensions]::ExtractToFile($heroRigEntry,$heroRigTarget,$false)
 }
}finally{$heroRigZip.Dispose()}
@(Get-ChildItem -LiteralPath $heroRigDestination -Recurse -File|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash;Bytes=$_.Length}})|ConvertTo-Json -Compress|Set-Content -LiteralPath (Join-Path $heroRigDestination 'inventory.json') -Encoding utf8
[pscustomobject]@{Path=$heroRigSource;SHA256=$heroRigExpected;Note='Original ZIP stays in Downloads; no duplicate archive.'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $heroRigDestination 'source.json') -Encoding utf8
Write-Output "Extracted2 FBXs/8 maps to new $heroRigDestination. Original unchanged."
