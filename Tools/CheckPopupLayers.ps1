param()
$ErrorActionPreference='Stop'
$popupRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$popupMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($popupMemory.AvailableMBytes -lt 4096 -or $popupMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: no test launched.'}
$popupSources=@('Assets/Scripts/UiPopupOrder.cs','Assets/Editor/V085OrderChecks.cs')
$popupCode=($popupSources | ForEach-Object {Get-Content -LiteralPath (Join-Path $popupRoot $_) -Raw}) -join "`n"
$popupCode=[regex]::Replace($popupCode,'(?m)^using .*;\r?\n','')
Add-Type -TypeDefinition ("using System;`n"+$popupCode)
$popupResult=[V085OrderChecks]::Run()
$popupBindings=@{
    'Assets/Scripts/EquipmentDetailsUI.cs'='UiPopupLayer.Show(root)';
    'Assets/Scripts/HeroPreviewPanel.cs'='UiPopupLayer.Show(panelRoot)';
    'Assets/Scripts/SummonUiElements.cs'='UiPopupLayer.Install(root.gameObject)';
    'Assets/Scripts/NexusEquipmentSelectionUI.cs'='UiPopupLayer.Show(equipmentSelectionPanel)';
    'Assets/Scripts/NexusNavigationUI.EquipmentConfirm.cs'='UiPopupLayer.Show(equipmentConfirmation)';
    'Assets/Scripts/NexusResearchUI.cs'='UiPopupLayer.Show(researchPanel)';
    'Assets/Scripts/NexusStaffingUI.cs'='UiPopupLayer.Show(staffingPanel)';
    'Assets/Scripts/NexusTrainingUI.cs'='UiPopupLayer.Show(trainingSelectionPanel)';
    'Assets/Scripts/NexusNavigationUI.ResourceCapacity.cs'='UiPopupLayer.Show(resourceCapacityModal)';
    'Assets/Scripts/NexusStartupUI.InGame.cs'='UiPopupLayer.Show(root)';
    'Assets/Scripts/Dungeons/DungeonManagementView.cs'='UiPopupLayer.Show(gameObject)';
    'Assets/Scripts/Progression/ProgressionManagementView.cs'='UiPopupLayer.Show(gameObject)';
    'Assets/Scripts/Settlement/SettlementManagementView.cs'='UiPopupLayer.Show(gameObject)';
    'Assets/Scripts/Mortality/MemorialHallView.cs'='UiPopupLayer.Show(gameObject)'
}
foreach($binding in $popupBindings.GetEnumerator()){
    if(-not (Get-Content -LiteralPath (Join-Path $popupRoot $binding.Key) -Raw).Contains($binding.Value)){throw "Popup source binding missing: $($binding.Key)"}
}
$popupLayer=Get-Content -LiteralPath (Join-Path $popupRoot 'Assets/Scripts/UiPopupLayer.cs') -Raw
if($popupLayer -match '\b(Update|LateUpdate|FixedUpdate)\s*\(' -or $popupLayer -match 'DeterministicRandom|GameSaveService|Time\.timeScale'){throw 'Popup layer not presentation-only/on-demand.'}
$popupFolder=Join-Path $popupRoot ('Docs/0.85.0/LightChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $popupFolder -Force | Out-Null
$popupEvidence=[pscustomobject]@{Status='PASS';Utc=[DateTime]::UtcNow.ToString('o');
    Scope='Exact production ordering + source binding assertions. NOT native Canvas/raycast, Unity PlayMode, screenshots or player.';
    Result=$popupResult;SourceBindingChecks=$popupBindings.Count+1;
    Host=[pscustomobject]@{AvailableMB=$popupMemory.AvailableMBytes;CommitPercent=$popupMemory.PercentCommittedBytesInUse};
    Sources=@($popupSources | ForEach-Object {[pscustomobject]@{Path=$_;Sha256=(Get-FileHash -LiteralPath (Join-Path $popupRoot $_)).Hash}})}
$popupEvidence | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $popupFolder 'result.json') -Encoding utf8
$popupEvidence | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $popupRoot 'Docs/0.85.0/lightweight-result.json') -Encoding utf8
$popupResult | Format-List
Write-Output "Source binding checks: $($popupBindings.Count+1). Scope: no Unity/renderer launched. $popupFolder"
