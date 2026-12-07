param(
 [ValidateSet('Before','After')][string]$Phase='Before',
 [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9_-]*$')][string]$ReceiptName,
 [ValidatePattern('^0\.[0-9]+\.[0-9]+$')][string]$Version='0.111.0'
)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskFolder=Join-Path $taskRoot "Docs/$Version/Preservation"
$taskOutput=Join-Path $taskFolder ($(if($ReceiptName){$ReceiptName}else{$Phase.ToLowerInvariant()})+'.json')
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite a preservation receipt.'}
New-Item -ItemType Directory -Path $taskFolder -Force|Out-Null
if($Phase -eq 'Before'){
 $taskRoots=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Materials/Characters','Vendor','Assets/Resources/Content','Assets/Resources/EquipmentMeshyV104','Assets/Resources/EquipmentRuinsMeshyV110','Assets/Resources/ManhwaCharacter.shader','Docs/Source/Mecanicas_a_gerar.docx')
 $taskFiles=@(foreach($taskPath in $taskRoots){if(Test-Path -LiteralPath (Join-Path $taskRoot $taskPath)){Get-ChildItem -LiteralPath (Join-Path $taskRoot $taskPath) -Recurse -File}})
 $taskFiles+=@(Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Assets/Scripts') -Recurse -File|Where-Object {$_.Name -match 'Rules.*\.cs$|^MissionSimulation.*\.cs$|^HeroInstance.cs$|^GameSaveService.cs$|^GameSaveData.cs$'})
 $taskFiles+=@(Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -File -Filter 'infinite_gacha_save*.json')
 $taskReceipt=@($taskFiles|Sort-Object FullName -Unique|ForEach-Object {[pscustomobject]@{Path=$_.FullName;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}})
}else{
 $taskBefore=Get-Content -LiteralPath (Join-Path $taskFolder 'before.json') -Raw|ConvertFrom-Json
 $taskReceipt=@($taskBefore|ForEach-Object {$taskHash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};[pscustomobject]@{Path=$_.Path;Before=$_.SHA256;After=$taskHash;Unchanged=($_.SHA256 -eq $taskHash)}})
}
$taskReceipt|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $taskOutput -Encoding utf8
Write-Output "$Phase : $($taskReceipt.Count) hashes; $taskOutput"
if($Phase -eq 'After' -and @($taskReceipt|Where-Object {-not $_.Unchanged}).Count){throw 'Preservation difference. Do not restore automatically.'}
