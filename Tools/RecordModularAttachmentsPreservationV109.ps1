param([ValidateSet('Before','After')][string]$Phase='Before',[ValidatePattern('^[A-Za-z0-9-]*$')][string]$Suffix='')
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskFolder=Join-Path $taskRoot 'Docs/0.109.0/Preservation'
if($Phase -eq 'Before' -and $Suffix){throw 'Only one original baseline is allowed.'}
$taskFile=Join-Path $taskFolder ($Phase.ToLowerInvariant()+$(if($Suffix){'-'+$Suffix}else{''})+'.json')
if(Test-Path -LiteralPath $taskFile){throw 'Never overwrite a preservation receipt.'}
New-Item -ItemType Directory -Path $taskFolder -Force|Out-Null
$taskAllowed=@('Assets/Scripts/Visuals/ModularCharacterView.cs','Assets/Scripts/Visuals/ModularCharacterDefinition.cs','Assets/Scripts/Visuals/CharacterVisualProfile.cs','Assets/Resources/VisualDefinitions/ManhwaSlice.asset','Assets/Scripts/ModularSkinnedAttachments.cs','Assets/Scripts/ModularAttachmentPalette.cs')
if($Phase -eq 'Before'){
    $taskPaths=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Resources/ManhwaCharacter.shader','Assets/Materials/Characters','Vendor','Assets/Resources/EnvironmentMeshyV103','Assets/Resources/EquipmentMeshyV104','Assets/Resources/CreaturesMeshyV106','Assets/Resources/BiomesMeshyV107','Assets/Resources/VisualDefinitions/ManhwaSlice.asset','Docs/Source/Mecanicas_a_gerar.docx')
    $taskFiles=@(foreach($taskPath in $taskPaths){Get-ChildItem -LiteralPath (Join-Path $taskRoot $taskPath) -Recurse -File})
    $taskFiles+=@(Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Assets/Scripts') -Recurse -File|Where-Object {$_.Name -match 'Rules.*\.cs$|^MissionSimulation.*\.cs$|^HeroInstance.cs$|^GameSaveService.cs$'})
    $taskFiles=@($taskFiles|Sort-Object FullName -Unique)
    $taskPersonal=@(Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -File -Filter 'infinite_gacha_save*.json')
    $taskReceipt=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Allowed=$taskAllowed;Files=@($taskFiles|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}});Personal=@($taskPersonal|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}
    foreach($taskRelative in $taskAllowed){$taskSource=Join-Path $taskRoot $taskRelative;$taskCopy=Join-Path $taskFolder ('Originals/'+$taskRelative);New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($taskCopy)) -Force|Out-Null;Copy-Item -LiteralPath $taskSource -Destination $taskCopy;if((Get-FileHash $taskCopy).Hash -ne (Get-FileHash $taskSource).Hash){throw 'Original copy differs.'}}
}else{
    $taskBefore=Get-Content -LiteralPath (Join-Path $taskFolder 'before.json') -Raw|ConvertFrom-Json
    $taskCompare={param($entries) @($entries|ForEach-Object {$taskHash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};$taskRelative=$_.Path.Substring($taskRoot.Length+1).Replace('\','/');[pscustomobject]@{Path=$_.Path;Before=$_.SHA256;After=$taskHash;Unchanged=($_.SHA256 -eq $taskHash);Authorized=($taskRelative -in $taskBefore.Allowed)}})}
    $taskReceipt=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=(& $taskCompare $taskBefore.Files);Personal=(& $taskCompare $taskBefore.Personal)}
}
$taskReceipt|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $taskFile -Encoding utf8NoBOM
Write-Output "$Phase files=$(@($taskReceipt.Files).Count) saves=$(@($taskReceipt.Personal).Count) receipt=$taskFile"
if($Phase -eq 'After' -and @(@($taskReceipt.Files)+@($taskReceipt.Personal)|Where-Object {-not $_.Unchanged -and -not $_.Authorized}).Count){throw 'Unauthorized preservation difference; do not restore automatically.'}
