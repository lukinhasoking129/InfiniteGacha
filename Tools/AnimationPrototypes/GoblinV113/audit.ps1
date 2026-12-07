param([switch]$Final)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$taskBaseline=Join-Path $taskRoot 'Docs/0.113.0/preservation-before.json'
$taskAfter=Join-Path $taskRoot 'Docs/0.113.0/preservation-after.json'
if($Final){
    if(Test-Path -LiteralPath $taskAfter){throw 'Never overwrite audit evidence'}
    $taskBefore=Get-Content -LiteralPath $taskBaseline -Raw | ConvertFrom-Json
    $taskItems=@(foreach($taskItem in $taskBefore){
        $taskHash=if(Test-Path -LiteralPath $taskItem.Path -PathType Leaf){(Get-FileHash -LiteralPath $taskItem.Path -Algorithm SHA256).Hash}else{'MISSING'}
        [pscustomobject]@{Path=$taskItem.Path;Before=$taskItem.SHA256;After=$taskHash;Equal=$taskItem.SHA256 -eq $taskHash}
    })
    $taskItems | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $taskAfter -Encoding utf8
    $taskItems | Group-Object Equal | Select-Object Name,Count
}else{
    if(Test-Path -LiteralPath $taskBaseline){throw 'Never overwrite baseline'}
    $taskPaths=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Materials/Characters',
        'Assets/Resources/CreaturesMeshyV106','Assets/Resources/EquipmentMeshyV104','Assets/Resources/BiomesMeshyV107',
        'Assets/Resources/ManhwaCharacter.shader')
    $taskFiles=@(foreach($taskPath in $taskPaths){
        $taskResolved=Join-Path $taskRoot $taskPath
        if(Test-Path -LiteralPath $taskResolved){Get-ChildItem -LiteralPath $taskResolved -Recurse -File}
    })
    $taskFiles+=Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Assets/Scripts') -File | Where-Object Name -Match 'Rules|Simulation|Save|Random'
    $taskFiles+=Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -Filter 'infinite_gacha_save*.json' -File
    $taskFiles+=Get-ChildItem -LiteralPath 'C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/AnimationPrototypes/v0.112.4/Goblin/r03' -File
    $taskFiles | Sort-Object FullName -Unique | ForEach-Object {
        [pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}
    } | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $taskBaseline -Encoding utf8
    (Get-Content -LiteralPath $taskBaseline -Raw | ConvertFrom-Json).Count
}
