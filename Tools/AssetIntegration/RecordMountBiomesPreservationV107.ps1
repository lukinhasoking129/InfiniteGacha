param([ValidateSet('Before','After')][string]$Phase='Before',
    [ValidatePattern('^[A-Za-z0-9-]*$')][string]$Checkpoint='')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$folder=Join-Path $projectRoot 'Docs/0.107.0/Preservation'
if($Checkpoint){$folder=Join-Path $folder $Checkpoint}
$destination=Join-Path $folder ($Phase.ToLowerInvariant()+'.json')
if(Test-Path -LiteralPath $destination){throw 'Não sobrescrever evidência de preservação.'}
New-Item -ItemType Directory -Path $folder -Force|Out-Null
if($Phase -eq 'Before'){
    $protected=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Resources/ManhwaCharacter.shader','Assets/Materials/Characters','Vendor','Assets/Resources/EnvironmentMeshyV103','Assets/Resources/EquipmentMeshyV104','Assets/Resources/CreaturesMeshyV106')
    $files=@(foreach($path in $protected){$target=Join-Path $projectRoot $path;if(Test-Path -LiteralPath $target){Get-ChildItem -LiteralPath $target -Recurse -File}})|Sort-Object FullName -Unique
    $personal=@(Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -Filter 'infinite_gacha_save*.json' -File)
    $record=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Scope='Baseline atual da tarefa, não certificação retroativa';Files=@($files|ForEach-Object{[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}});Personal=@($personal|ForEach-Object{[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}
}else{
    $before=Get-Content -LiteralPath (Join-Path $folder 'before.json') -Raw|ConvertFrom-Json
    $compare={param($entries) @($entries|ForEach-Object{$hash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};[pscustomobject]@{Path=$_.Path;Before=$_.SHA256;After=$hash;Unchanged=($_.SHA256 -eq $hash)}})}
    $record=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=(& $compare $before.Files);Personal=(& $compare $before.Personal)}
}
$record|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $destination -Encoding utf8NoBOM
[pscustomobject]@{Phase=$Phase;Files=@($record.Files).Count;PersonalSaves=@($record.Personal).Count;Receipt=$destination}|ConvertTo-Json
if($Phase -eq 'After' -and @(@($record.Files)+@($record.Personal)|Where-Object{-not $_.Unchanged}).Count){throw 'Preservação divergiu; não restaurar automaticamente.'}
