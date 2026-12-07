param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskOutput=Join-Path $taskRoot ('Docs/0.108.0/Artifacts/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite an inventory.'}
$taskPaths=@('Assets/Scripts/ModularSocketPiece.cs','Assets/Scripts/ModularSkinnedAttachments.cs',
    'Assets/Scripts/ModularAttachmentPalette.cs','Assets/Scripts/ModularAttachmentsDemo.cs',
    'Assets/Scripts/ModularAttachmentsReviewRunner.cs','Assets/Scripts/Visuals/ModularCharacterView.cs',
    'Assets/Scripts/Visuals/ModularCharacterDefinition.cs','Assets/Scripts/Visuals/CharacterVisualProfile.cs',
    'Assets/Scripts/GachaUI.cs','Assets/Editor/InfiniteGachaBuild.cs',
    'Assets/Resources/VisualDefinitions/ManhwaSlice.asset','Assets/Scenes/ModularAttachmentsV108.unity',
    'ProjectSettings/ProjectSettings.asset','Tools/ValidateTeamPreparationRemake.ps1',
    'Tools/RecordModularAttachmentsPreservationV108.ps1','Tools/RecordModularAttachmentsArtifactsV108.ps1',
    'Tools/EncodeModularAttachmentsReview.py','Tools/ValidateModularAttachmentsFinalV108.ps1')
$taskFiles=@($taskPaths|ForEach-Object {Get-Item -LiteralPath (Join-Path $taskRoot $_)})
$taskFiles+=@(Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Assets/Editor') -File -Filter 'V108*.cs')
$taskFiles+=@(Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Assets/Resources/ModularAttachmentsV108') -File)
$taskFiles+=@($taskFiles|Where-Object Extension -eq '.cs'|ForEach-Object {if(Test-Path -LiteralPath ($_.FullName+'.meta')){Get-Item -LiteralPath ($_.FullName+'.meta')}})
$taskRows=@($taskFiles|Sort-Object FullName -Unique|ForEach-Object {
    [pscustomobject]@{Path=$_.FullName.Substring($taskRoot.Length+1).Replace('\','/');Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName).Hash}
})
New-Item -ItemType Directory -Path $taskOutput|Out-Null
$taskRows|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskOutput 'source-native-manifest.json') -Encoding utf8NoBOM
$taskNative=@($taskRows|Where-Object {$_.Path.StartsWith('Assets/Resources/ModularAttachmentsV108/')})
[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Files=$taskRows.Count;NativeFiles=$taskNative.Count;NativeBytes=($taskNative|Measure-Object Bytes -Sum).Sum;Scope='Explicit v108 implementation and native prototype inventory; excludes old dirty-worktree changes. Not a performance or device certification.'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskOutput 'summary.json') -Encoding utf8NoBOM
Write-Output $taskOutput
