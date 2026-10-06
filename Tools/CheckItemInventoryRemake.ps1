param([string]$Version='0.92.0')
$ErrorActionPreference='Stop'
$itemCheckRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$itemCheckCount=0
function Assert-ItemSource([bool]$Value,[string]$Message){$script:itemCheckCount++;if(-not $Value){throw $Message}}
$itemCheckTables=@{}
foreach($itemCheckLocale in @('pt-BR','en')){
    $itemCheckDoc=Get-Content -LiteralPath (Join-Path $itemCheckRoot "Assets/Resources/Localization/ItemInventoryRemake/$itemCheckLocale.json") -Raw -Encoding utf8 | ConvertFrom-Json
    Assert-ItemSource ($itemCheckDoc.schemaVersion -eq 1 -and $itemCheckDoc.locale -eq $itemCheckLocale) 'Wrong localization schema'
    $itemCheckIndex=@{}
    foreach($itemCheckEntry in $itemCheckDoc.entries){
        Assert-ItemSource (-not $itemCheckIndex.ContainsKey($itemCheckEntry.key)) "Duplicate $($itemCheckEntry.key)"
        Assert-ItemSource ($itemCheckEntry.key.StartsWith('items92.')) 'Invalid namespace'
        Assert-ItemSource ($itemCheckEntry.key -eq 'items92.blank' -or -not [string]::IsNullOrWhiteSpace($itemCheckEntry.text)) 'Empty translation'
        $itemCheckIndex[$itemCheckEntry.key]=$itemCheckEntry.text
    }
    $itemCheckTables[$itemCheckLocale]=$itemCheckIndex
}
Assert-ItemSource ($itemCheckTables['pt-BR'].Count -eq $itemCheckTables['en'].Count) 'PT/EN differ'
foreach($itemCheckKey in $itemCheckTables['pt-BR'].Keys){
    Assert-ItemSource ($itemCheckTables['en'].ContainsKey($itemCheckKey)) "Missing EN $itemCheckKey"
    $itemCheckPt=@([regex]::Matches($itemCheckTables['pt-BR'][$itemCheckKey],'\{([A-Za-z0-9_]+)\}')|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
    $itemCheckEn=@([regex]::Matches($itemCheckTables['en'][$itemCheckKey],'\{([A-Za-z0-9_]+)\}')|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
    Assert-ItemSource (($itemCheckPt -join '|') -eq ($itemCheckEn -join '|')) "Arguments differ $itemCheckKey"
}
$itemCheckFiles=@(Get-ChildItem -LiteralPath (Join-Path $itemCheckRoot 'Assets/Scripts') -Filter 'Item*.cs')
$itemCheckFiles+=@(Get-ChildItem -LiteralPath (Join-Path $itemCheckRoot 'Assets/Editor') -Filter 'V092*.cs')
foreach($itemCheckFile in $itemCheckFiles){
    Assert-ItemSource (Test-Path -LiteralPath ($itemCheckFile.FullName+'.meta')) "Missing meta $($itemCheckFile.Name)"
    Assert-ItemSource ($itemCheckFile.Length -lt 60KB) "Oversized $($itemCheckFile.Name)"
    if($itemCheckFile.Directory.Name -eq 'Scripts'){
        $itemCheckText=Get-Content -LiteralPath $itemCheckFile.FullName -Raw
        Assert-ItemSource ($itemCheckText -notmatch 'new DeterministicRandom|UnityEngine.Random|Random\.Range|new RenderTexture') "Presentation RNG/per-cell texture $($itemCheckFile.Name)"
        foreach($itemCheckMatch in [regex]::Matches($itemCheckText,'\bT\("([A-Za-z][A-Za-z0-9.]*)"(?=\s*[,\)])')){
            Assert-ItemSource ($itemCheckTables['pt-BR'].ContainsKey('items92.'+$itemCheckMatch.Groups[1].Value)) "Missing literal key $($itemCheckMatch.Groups[1].Value)"
        }
    }
}
$itemCheckIcon=Get-Content -LiteralPath (Join-Path $itemCheckRoot 'Assets/Scripts/ItemIconGraphic.cs') -Raw
Assert-ItemSource ($itemCheckIcon -match '\[RequireComponent\(typeof\(CanvasRenderer\)\)\]') 'Icon CanvasRenderer dependency missing'
$itemCheckSave=Get-Content -LiteralPath (Join-Path $itemCheckRoot 'Assets/Scripts/GameSaveData.cs') -Raw
Assert-ItemSource ($itemCheckSave -match 'LatestVersion\s*=\s*46' -and $itemCheckSave -match 'saveVersion\s*=\s*LatestVersion') 'Unexpected save format bump'
$itemCheckGuidIndex=@{}
foreach($itemCheckFile in $itemCheckFiles){
    $itemCheckMeta=Get-Content -LiteralPath ($itemCheckFile.FullName+'.meta') -Raw
    $itemCheckGuid=[regex]::Match($itemCheckMeta,'guid: ([0-9a-f]{32})').Groups[1].Value
    Assert-ItemSource ($itemCheckGuid.Length -eq 32 -and -not $itemCheckGuidIndex.ContainsKey($itemCheckGuid)) 'Invalid/duplicate GUID'
    $itemCheckGuidIndex[$itemCheckGuid]=$true
}
$itemCheckFolder=Join-Path $itemCheckRoot "Docs/$Version/StaticChecks"
New-Item -ItemType Directory -Path $itemCheckFolder -Force | Out-Null
@{status='PASS';checks=$itemCheckCount;scope='JSON/metadata/source invariants only; not compilation, native UI or performance';timestamp=[DateTime]::UtcNow.ToString('o')} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $itemCheckFolder 'result.json') -Encoding utf8
Write-Output "PASS $itemCheckCount static checks (not native validation)"
