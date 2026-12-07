param([ValidateSet('Before','After')][string]$Phase='Before',[ValidatePattern('^[A-Za-z0-9-]*$')][string]$Suffix='')
$ErrorActionPreference='Stop'
$equipmentProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$equipmentFolder=Join-Path $equipmentProject 'Docs/0.110.0/Preservation'
$equipmentOutput=Join-Path $equipmentFolder ($Phase.ToLowerInvariant()+$(if($Suffix){'-'+$Suffix}else{''})+'.json')
if(Test-Path -LiteralPath $equipmentOutput){throw 'Never overwrite a preservation receipt.'}
New-Item -ItemType Directory -Path $equipmentFolder -Force|Out-Null
if($Phase -eq 'Before'){
    if($Suffix){throw 'Only one baseline is allowed.'}
    $equipmentPaths=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Resources/ManhwaCharacter.shader','Assets/Materials/Characters','Vendor','Assets/Resources/EnvironmentMeshyV103','Assets/Resources/EquipmentMeshyV104','Assets/Resources/CreaturesMeshyV106','Assets/Resources/BiomesMeshyV107','Assets/Resources/ModularAttachmentsV108','Assets/Resources/ModularAttachmentsV109','Assets/Resources/VisualDefinitions/ManhwaSlice.asset','Docs/Source/Mecanicas_a_gerar.docx')
    $equipmentFiles=@(foreach($equipmentPath in $equipmentPaths){Get-ChildItem -LiteralPath (Join-Path $equipmentProject $equipmentPath) -Recurse -File})
    $equipmentFiles+=@(Get-ChildItem -LiteralPath (Join-Path $equipmentProject 'Assets/Scripts') -Recurse -File|Where-Object {$_.Name -match 'Rules.*\.cs$|^MissionSimulation.*\.cs$|^HeroInstance.cs$|^GameSaveService.cs$|^GameSaveData.cs$|^MissionRun.cs$|^CombatUnit.cs$'})
    $equipmentFiles=@($equipmentFiles|Sort-Object FullName -Unique)
    $equipmentPersonal=@(Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -File -Filter 'infinite_gacha_save*.json')
    $equipmentReceipt=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=@($equipmentFiles|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}});Personal=@($equipmentPersonal|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}
}else{
    $equipmentBefore=Get-Content -LiteralPath (Join-Path $equipmentFolder 'before.json') -Raw|ConvertFrom-Json
    $equipmentCompare={param($entries) @($entries|ForEach-Object {$equipmentHash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};[pscustomobject]@{Path=$_.Path;Before=$_.SHA256;After=$equipmentHash;Unchanged=($_.SHA256 -eq $equipmentHash)}})}
    $equipmentReceipt=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=(& $equipmentCompare $equipmentBefore.Files);Personal=(& $equipmentCompare $equipmentBefore.Personal)}
}
$equipmentReceipt|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $equipmentOutput -Encoding utf8NoBOM
Write-Output "$Phase files=$($equipmentReceipt.Files.Count) saves=$($equipmentReceipt.Personal.Count): $equipmentOutput"
if($Phase -eq 'After' -and @(@($equipmentReceipt.Files)+@($equipmentReceipt.Personal)|Where-Object {-not $_.Unchanged}).Count){throw 'Preservation difference; do not restore automatically.'}
