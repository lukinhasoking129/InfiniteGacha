param([string]$ReceiptName='after-light-r01.json')
$ErrorActionPreference='Stop'
if($ReceiptName -notmatch '^[a-zA-Z0-9.-]+\.json$'){throw 'Receipt must be a simple new JSON filename.'}
$heroCheckRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$heroSourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.121.0'
$heroCheckOutput=Join-Path $heroCheckRoot "Docs/0.121.0/Preservation/$ReceiptName"
if(Test-Path -LiteralPath $heroCheckOutput){throw 'New preservation receipt required.'}
$heroEntries=@(Get-Content -Raw -LiteralPath (Join-Path $heroCheckRoot 'Docs/0.121.0/Preservation/before.json')|ConvertFrom-Json)
$heroChanged=@(foreach($heroEntry in $heroEntries){
 $heroActual=if(Test-Path -LiteralPath $heroEntry.Path){(Get-FileHash -LiteralPath $heroEntry.Path).Hash}else{$null}
 if($heroActual -ne $heroEntry.SHA256){[pscustomobject]@{Path=$heroEntry.Path;Expected=$heroEntry.SHA256;Actual=$heroActual}}
})
$heroRawChecked=0;$heroRawChanged=@(foreach($heroInventory in @('raw-inventory.json','Rigs-r01/inventory.json')){
 foreach($heroEntry in @(Get-Content -Raw -LiteralPath (Join-Path $heroSourceRoot $heroInventory)|ConvertFrom-Json)){
  $heroRawChecked++;if((Get-FileHash -LiteralPath $heroEntry.Path).Hash -ne $heroEntry.SHA256){$heroEntry.Path}
 }
})
$heroArchiveSpecs=@(
 @('Pacote Roupas.zip','35A3560B3CD8E46D0099FD32E07BFE405911DFBDD55A5F7B1601C619FB469515'),
 @('Pacote heroi.zip','3438C871D94DBF3718730061F200B7842FB3249D2AE695BB2B4A11FE53F0AA9A'),
 @('Meshy_AI_assets_20261022_174344.zip','36FDF8BA8D09C6FFCD3D4B90D4D4765E83A56C19420080C2D60E4BBE819DC4C5'))
$heroArchiveResults=@(foreach($heroSpec in $heroArchiveSpecs){[pscustomobject]@{Name=$heroSpec[0];SHA256=(Get-FileHash -LiteralPath (Join-Path 'C:/Users/Usuario/Downloads' $heroSpec[0])).Hash;Expected=$heroSpec[1]}})
$heroMapResults=@(foreach($heroPair in @(
 @('Meshy_AI_Azure_Sentinel_20261022_animate_e3c3a265','Meshy_AI_Azure_Sentinel_20261021_texture_e6b239b7'),
 @('Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2','Meshy_AI_Bald_Armored_Sentinel_20261021_texture_640500d1'))){
 foreach($heroMap in @('color','metallic','normal','roughness')){
  $heroRigMap=if($heroMap -eq 'color'){'Meshy_AI_texture_0.png'}else{'Meshy_AI_texture_0_'+$heroMap+'.png'}
  $heroRawFile=if($heroMap -eq 'color'){@(Get-ChildItem -LiteralPath (Join-Path "$heroSourceRoot/Raw" $heroPair[1]) -Filter '*_texture.png')}else{@(Get-Item -LiteralPath (Join-Path (Join-Path "$heroSourceRoot/Raw" $heroPair[1]) $heroRigMap))}
  if($heroRawFile.Count -ne 1){throw 'Ambiguous map source.'}
  $heroRigHash=(Get-FileHash -LiteralPath (Join-Path (Join-Path "$heroSourceRoot/Rigs-r01" $heroPair[0]) $heroRigMap)).Hash
  $heroRawHash=(Get-FileHash -LiteralPath $heroRawFile[0].FullName).Hash
  [pscustomobject]@{Body=$heroPair[0];Map=$heroMap;RigSha256=$heroRigHash;RawSha256=$heroRawHash;Identical=$heroRigHash -eq $heroRawHash}
 }
})
$heroCheckReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');InventoriedFiles=$heroEntries.Count;Changed=$heroChanged;RawSourceFilesChecked=$heroRawChecked;RawSourceChanges=$heroRawChanged;Archives=$heroArchiveResults;Maps=$heroMapResults;Scope='Lightweight hashing only. Current scripts/resources/audio/protected paths/mechanics DOCX/personal saves +64 extracted source files and3 ZIPs. New tools/docs not present in initial snapshot listed in release notes. Not whole disk, Unity, visual, transfer or gameplay validation.'}
$heroCheckReport|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $heroCheckOutput -Encoding utf8
if($heroChanged.Count -or $heroRawChanged.Count -or @($heroArchiveResults|Where-Object {$_.SHA256 -ne $_.Expected}).Count -or @($heroMapResults|Where-Object {-not $_.Identical}).Count){throw 'Preservation discrepancy; investigate without resetting files.'}
Write-Output "PASS light preservation: $($heroEntries.Count) unchanged inventoried files, $heroRawChecked raw sources,3 ZIPs,8 identical PBR maps."
