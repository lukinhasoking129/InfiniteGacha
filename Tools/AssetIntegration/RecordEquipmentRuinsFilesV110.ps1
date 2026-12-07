param()
$ErrorActionPreference='Stop'
$manifestProjectV110=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$manifestFolderV110=Join-Path $manifestProjectV110 ('Docs/0.110.0/FileManifest/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $manifestFolderV110){throw 'Never overwrite a file manifest.'}
New-Item -ItemType Directory -Path $manifestFolderV110|Out-Null
$manifestPathsV110=@('Assets/Scripts/GachaUI.cs','Assets/Scripts/ExpeditionArenaView.Landmarks.cs','Assets/Scripts/MeshyWeaponPresentation.cs','Assets/Scripts/MeshyBiomePresentation.cs','Assets/Scripts/MeshyEquipmentRuinsPresentation.cs','Assets/Scripts/MeshyEquipmentRuinsSet.cs','Assets/Scripts/MeshyRuinsPillar.cs','Assets/Editor/InfiniteGachaBuild.cs','Assets/Editor/MeshyEquipmentRuinsBuilder.cs','Assets/Editor/MeshyEquipmentRuinsImport.cs','Assets/Editor/V110DomainChecks.cs','Assets/Editor/V110PlayModeChecks.cs','Assets/Editor/V110PlayModeChecks.Captures.cs','Assets/Editor/V110PlayModeChecks.Arena.cs','Assets/Editor/V104DomainChecks.cs','Assets/Editor/V1041DomainChecks.cs','Assets/Editor/V1041PlayModeChecks.cs','Assets/Editor/V0454GoldenMasterChecks.cs','Tools/InvokeGuardedUnityCheck.ps1','Tools/ValidateTeamPreparationRemake.ps1','ProjectSettings/ProjectSettings.asset','.game-dev/vendor-lock.json','README.md','RELEASE_NOTES-v0.110.0.md','Docs/Decisions.md','Docs/Licenses.md','Docs/0.45.4/golden-baseline.json','Docs/0.64.0/permanent-feats-golden-final.json','Docs/0.71.0/Baseline/balance.json','Docs/0.71.0/Baseline/dungeons.json')
$manifestPathsV110+=@('Docs/0.81.0/Baseline/buildings.json','Docs/0.81.0/Baseline/balance.json','Docs/0.71.0/economy-golden.txt','Docs/0.56.0/time-to-floor-golden.txt')
$manifestPathsV110+=@(foreach($manifestPathV110 in $manifestPathsV110){if(Test-Path -LiteralPath (Join-Path $manifestProjectV110 ($manifestPathV110+'.meta'))){$manifestPathV110+'.meta'}})
$manifestPathsV110+=@('Assets/Resources/EquipmentRuinsMeshyV110.meta')
$manifestPathsV110+=@(Get-ChildItem -LiteralPath (Join-Path $manifestProjectV110 'Docs/0.110.0') -File -Filter '*.md'|ForEach-Object {$_.FullName.Substring($manifestProjectV110.Length+1)})
$manifestPathsV110+=@(Get-ChildItem -LiteralPath (Join-Path $manifestProjectV110 'Tools/AssetIntegration') -File|Where-Object {$_.Name -match 'V110[.]'}|ForEach-Object {$_.FullName.Substring($manifestProjectV110.Length+1)})
$manifestPathsV110+=@(foreach($manifestRootV110 in @('Vendor/MeshyEquipmentRuinsV110','Assets/Resources/EquipmentRuinsMeshyV110')){Get-ChildItem -LiteralPath (Join-Path $manifestProjectV110 $manifestRootV110) -Recurse -File|ForEach-Object {$_.FullName.Substring($manifestProjectV110.Length+1)}})
$manifestRowsV110=@($manifestPathsV110|Sort-Object -Unique|ForEach-Object {
    $manifestFileV110=Join-Path $manifestProjectV110 $_
    if(-not (Test-Path -LiteralPath $manifestFileV110 -PathType Leaf)){throw "Expected scoped file missing: $_"}
    [pscustomobject]@{RelativePath=$_;Bytes=(Get-Item -LiteralPath $manifestFileV110).Length;SHA256=(Get-FileHash -LiteralPath $manifestFileV110).Hash;Scope='Current task files/derivatives plus eight restored immutable validation inputs; not a clean-worktree claim'}
})
$manifestRowsV110|Export-Csv -LiteralPath (Join-Path $manifestFolderV110 'files.csv') -NoTypeInformation -Encoding utf8
Write-Output "Scoped file manifest: $manifestFolderV110 ($($manifestRowsV110.Count) files)"
