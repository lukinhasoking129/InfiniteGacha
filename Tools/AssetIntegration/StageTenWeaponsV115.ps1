param()
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$taskProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.115.0'
if(Test-Path -LiteralPath $taskRoot){throw 'Never overwrite staged sources.'}
$taskArchives=@(
    @('Meshy_AI_assets_20261020_211424.zip','08FBB831D0873EB65B4C00CFA4F0B1AFF46CD4489A6572E544665031CE79D43A'),
    @('Meshy_AI_assets_20261020_211401.zip','1FFE6A58EFB0320A839313C95786AB168AD8C9D9EFA183FC1D520FCE58873976'))
$taskTotal=0L
$taskSeen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach($taskSpec in $taskArchives){
    $taskPath=Join-Path 'C:/Users/Usuario/Downloads' $taskSpec[0]
    if((Get-FileHash -LiteralPath $taskPath).Hash -ne $taskSpec[1]){throw 'Source ZIP changed.'}
    $taskTotal+=(Get-Item -LiteralPath $taskPath).Length
    $taskZip=[IO.Compression.ZipFile]::OpenRead($taskPath)
    try {foreach($taskEntry in $taskZip.Entries){
        if($taskEntry.FullName -match '(^|[/\\])\.\.([/\\]|$)|^[A-Za-z]:|^[/\\]' -or -not $taskSeen.Add($taskEntry.FullName)){throw 'Unsafe or duplicate path.'}
        if(($taskEntry.ExternalAttributes -shr 16 -band 0xF000) -eq 0xA000){throw 'ZIP symlink.'}
        if(-not $taskEntry.FullName.EndsWith('/') -and [IO.Path]::GetExtension($taskEntry.FullName) -notin '.fbx','.png'){throw 'Unsupported payload.'}
        $taskTotal+=$taskEntry.Length
    }} finally {$taskZip.Dispose()}
}
if($taskTotal -gt 1GB -or (Get-PSDrive C).Free-$taskTotal -lt 10GB){throw 'Source disk reserve.'}
New-Item -ItemType Directory -Path "$taskRoot/Raw","$taskRoot/Archives","$taskProject/Docs/0.115.0/Preservation"|Out-Null
$taskBefore=@(foreach($taskPath in @('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Materials/Characters','Assets/Resources/CreaturesMeshyV106','Assets/Resources/EquipmentMeshyV104','Assets/Resources/EquipmentRuinsMeshyV110','Assets/Resources/BiomesMeshyV107','Assets/Resources/GoblinAnimationsV113','Assets/Resources/WeaponsSwampCityMeshyV114','Assets/Resources/ManhwaCharacter.shader')){
    if(Test-Path -LiteralPath $taskPath){Get-ChildItem -LiteralPath $taskPath -Recurse -File}
})
$taskBefore+=Get-ChildItem Assets/Scripts -Recurse -File | Where-Object Name -Match 'Rules|Simulation|Save|Random'
$taskBefore+=Get-ChildItem 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -Filter 'infinite_gacha_save*.json' -File
$taskBefore | Sort-Object FullName -Unique | ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}} | ConvertTo-Json -Depth 4 | Set-Content "$taskProject/Docs/0.115.0/Preservation/before.json" -Encoding utf8
foreach($taskSpec in $taskArchives){
    $taskSource=Join-Path 'C:/Users/Usuario/Downloads' $taskSpec[0]
    $taskCopy=Join-Path "$taskRoot/Archives" $taskSpec[0]
    Copy-Item -LiteralPath $taskSource -Destination $taskCopy
    if((Get-FileHash -LiteralPath $taskCopy).Hash -ne $taskSpec[1]){throw 'ZIP copy mismatch.'}
    $taskZip=[IO.Compression.ZipFile]::OpenRead($taskCopy)
    try {foreach($taskEntry in $taskZip.Entries){
        $taskTarget=[IO.Path]::GetFullPath((Join-Path "$taskRoot/Raw" $taskEntry.FullName))
        if(-not $taskTarget.StartsWith([IO.Path]::GetFullPath("$taskRoot/Raw")+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Escaped target.'}
        if($taskEntry.FullName.EndsWith('/')){New-Item -ItemType Directory -Path $taskTarget -Force|Out-Null;continue}
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskTarget)) -Force|Out-Null
        [IO.Compression.ZipFileExtensions]::ExtractToFile($taskEntry,$taskTarget,$false)
    }} finally {$taskZip.Dispose()}
}
$taskInventory=@(Get-ChildItem "$taskRoot/Raw" -Recurse -File | ForEach-Object {[pscustomobject]@{Path=$_.FullName;Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})
if($taskInventory.Count -ne 60){throw 'Unexpected payload count.'}
$taskInventory | ConvertTo-Json -Depth 4 | Set-Content "$taskRoot/raw-inventory.json" -Encoding utf8
$taskArchives | ConvertTo-Json | Set-Content "$taskRoot/archive-receipts.json" -Encoding utf8
Write-Output "Staged 2 ZIPs/60 files/20 FBXs, originals preserved: $taskRoot"
