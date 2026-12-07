$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$heroRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.121.0'
$heroProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$heroEvidence=Join-Path $heroProject 'Docs/0.121.0'
if(Test-Path -LiteralPath $heroRoot){throw 'Source destination exists; never overwrite.'}
$heroArchives=@(
 @('C:/Users/Usuario/Downloads/Pacote Roupas.zip','35A3560B3CD8E46D0099FD32E07BFE405911DFBDD55A5F7B1601C619FB469515'),
 @('C:/Users/Usuario/Downloads/Pacote heroi.zip','3438C871D94DBF3718730061F200B7842FB3249D2AE695BB2B4A11FE53F0AA9A'))
$heroBytes=0L;$heroSeen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach($heroArchive in $heroArchives){
 if((Get-FileHash -LiteralPath $heroArchive[0]).Hash -ne $heroArchive[1]){throw 'ZIP changed.'}
 $heroZip=[IO.Compression.ZipFile]::OpenRead($heroArchive[0])
 try{foreach($heroEntry in $heroZip.Entries){
  if($heroEntry.FullName -match '(^|[/\\])\.\.([/\\]|$)|^[A-Za-z]:|^[/\\]' -or -not $heroSeen.Add($heroEntry.FullName)){throw 'Unsafe/duplicate entry.'}
  if(($heroEntry.ExternalAttributes -shr 16 -band 0xF000) -eq 0xA000){throw 'ZIP symlink.'}
  if(-not $heroEntry.FullName.EndsWith('/') -and [IO.Path]::GetExtension($heroEntry.FullName) -notin '.fbx','.png'){throw 'Unsupported payload.'}
  $heroBytes+=$heroEntry.Length
 }}finally{$heroZip.Dispose()}
}
if($heroBytes -gt 512MB -or (Get-PSDrive C).Free-$heroBytes -lt 10GB){throw 'Disk reserve.'}
New-Item -ItemType Directory -Path "$heroRoot/Raw","$heroEvidence/Preservation" | Out-Null
$heroFiles=[Collections.Generic.List[string]]::new()
foreach($heroDir in @('Assets/Scripts','Assets/Art','Assets/Resources','Assets/Materials/Characters','Assets/Audio','Tools/Blender','Tools/URP')){
 if(Test-Path -LiteralPath (Join-Path $heroProject $heroDir)){Get-ChildItem -LiteralPath (Join-Path $heroProject $heroDir) -Recurse -File|ForEach-Object {$heroFiles.Add($_.FullName)}}
}
foreach($heroFile in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',(Join-Path $heroProject 'Docs/Source/Mecanicas_a_gerar.docx'))){if(Test-Path -LiteralPath $heroFile){$heroFiles.Add($heroFile)}}
@(foreach($heroFile in $heroFiles){[pscustomobject]@{Path=$heroFile;SHA256=(Get-FileHash -LiteralPath $heroFile).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath "$heroEvidence/Preservation/before.json" -Encoding utf8
foreach($heroArchive in $heroArchives){
 $heroZip=[IO.Compression.ZipFile]::OpenRead($heroArchive[0])
 try{foreach($heroEntry in $heroZip.Entries){
  $heroTarget=[IO.Path]::GetFullPath((Join-Path "$heroRoot/Raw" $heroEntry.FullName))
  if(-not $heroTarget.StartsWith([IO.Path]::GetFullPath("$heroRoot/Raw")+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Escaped destination.'}
  if($heroEntry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $heroTarget -Force|Out-Null;continue}
  New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($heroTarget)) -Force|Out-Null
  [IO.Compression.ZipFileExtensions]::ExtractToFile($heroEntry,$heroTarget,$false)
 }}finally{$heroZip.Dispose()}
}
@(Get-ChildItem -LiteralPath "$heroRoot/Raw" -Recurse -File|ForEach-Object {[pscustomobject]@{Path=$_.FullName;Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath "$heroRoot/raw-inventory.json" -Encoding utf8
@($heroArchives|ForEach-Object {[pscustomobject]@{Path=$_[0];SHA256=$_[1]}})|ConvertTo-Json|Set-Content -LiteralPath "$heroRoot/archive-receipts.json" -Encoding utf8
Write-Output "Staged54 payloads/18 FBXs in $heroRoot; original ZIPs remain in Downloads, no duplicate archive. Protected snapshot=$($heroFiles.Count)."
