param([ValidateSet('Before','After')][string]$Phase='Before')
$ErrorActionPreference='Stop'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureFolder=Join-Path $creatureProject 'Docs/0.106.0/Preservation'
$creatureFile=Join-Path $creatureFolder ($Phase.ToLowerInvariant()+'.json')
if(Test-Path -LiteralPath $creatureFile){throw 'Never overwrite preservation evidence.'}
New-Item -ItemType Directory -Path $creatureFolder -Force|Out-Null
if($Phase -eq 'Before'){
    $creaturePaths=@('Assets/Art','Assets/Scripts/Visuals','Tools/Blender','Tools/URP','Assets/Resources/ManhwaCharacter.shader','Assets/Materials/Characters','Vendor','Assets/Resources/EnvironmentMeshyV103','Assets/Resources/EquipmentMeshyV104')
    $creatureFiles=@(foreach($creaturePath in $creaturePaths){$creatureTarget=Join-Path $creatureProject $creaturePath;if(Test-Path -LiteralPath $creatureTarget){Get-ChildItem -LiteralPath $creatureTarget -Recurse -File}})|Sort-Object FullName -Unique
    $creaturePersonal=Get-ChildItem -LiteralPath 'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha' -Filter 'infinite_gacha_save*.json' -File
    $creatureRecord=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Scope='Current task baseline only; protected paths and existing native/canonical sets, no retrospective certification';Files=@($creatureFiles|ForEach-Object {[pscustomobject]@{Path=$_.FullName;Hash=(Get-FileHash -LiteralPath $_.FullName).Hash}});Personal=@($creaturePersonal|ForEach-Object {[pscustomobject]@{Path=$_.FullName;Hash=(Get-FileHash -LiteralPath $_.FullName).Hash}})}
}else{
    $creatureBefore=Get-Content -LiteralPath (Join-Path $creatureFolder 'before.json') -Raw|ConvertFrom-Json
    $creatureRecord=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=@($creatureBefore.Files|ForEach-Object {$creatureHash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};[pscustomobject]@{Path=$_.Path;Before=$_.Hash;After=$creatureHash;Unchanged=($_.Hash -eq $creatureHash)}});Personal=@($creatureBefore.Personal|ForEach-Object {$creatureHash=if(Test-Path -LiteralPath $_.Path){(Get-FileHash -LiteralPath $_.Path).Hash}else{$null};[pscustomobject]@{Path=$_.Path;Before=$_.Hash;After=$creatureHash;Unchanged=($_.Hash -eq $creatureHash)}})}
}
$creatureRecord|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $creatureFile -Encoding utf8
Write-Output "$Phase baseline: $($creatureRecord.Files.Count) files, $($creatureRecord.Personal.Count) personal saves. $creatureFile"
if($Phase -eq 'After' -and @(@($creatureRecord.Files)+@($creatureRecord.Personal)|Where-Object {-not $_.Unchanged}).Count){throw 'Preservation differs. Inspect evidence; do not restore personal files automatically.'}
