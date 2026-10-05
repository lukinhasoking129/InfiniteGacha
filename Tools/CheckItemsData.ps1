param([string]$Version='0.70.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$results=[Collections.Generic.List[object]]::new()
function Check([bool]$Passed,[string]$Name){
    $results.Add([pscustomobject]@{Name=$Name;Passed=$Passed})
    if(-not $Passed){throw "Data/static check failed: $Name"}
}
$folder=Join-Path $projectRoot "Docs/$Version"
New-Item -ItemType Directory -Path $folder -Force | Out-Null
try{
    # Data/static checks only: NO Unity, compiler, graphics or campaign writes.
    $pt=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/Items/pt-BR.json') -Raw|ConvertFrom-Json
    $en=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Localization/Items/en.json') -Raw|ConvertFrom-Json
    Check ($pt.schemaVersion -eq 1 -and $en.schemaVersion -eq 1) 'Localization schemas'
    Check ($pt.locale -eq 'pt-BR' -and $en.locale -eq 'en') 'Locale ids'
    Check (@($pt.entries.key|Sort-Object -Unique).Count -eq $pt.entries.Count) 'No duplicate PT keys'
    Check (@($en.entries.key|Sort-Object -Unique).Count -eq $en.entries.Count) 'No duplicate EN keys'
    foreach($entry in $pt.entries){
        $translated=@($en.entries|Where-Object {$_.key -eq $entry.key})
        Check ($translated.Count -eq 1) ("EN key: "+$entry.key)
        $ptArgs=@([regex]::Matches($entry.text,'\{[a-zA-Z][a-zA-Z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
        $enArgs=@([regex]::Matches($translated[0].text,'\{[a-zA-Z][a-zA-Z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
        Check (($ptArgs -join ',') -eq ($enArgs -join ',')) ("Named arguments: "+$entry.key)
    }
    $buildings=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Content/v1/buildings.json') -Raw|ConvertFrom-Json
    $arsenal=$buildings.entries|Where-Object {$_.id -eq 'Forge'}
    $workshop=$buildings.entries|Where-Object {$_.id -eq 'EquipmentWorkshop'}
    Check (-not $arsenal.retired -and $arsenal.PSObject.Properties.Name -notcontains 'globalGoldCapacityPerLevel') 'Arsenal has no obsolete gold capacity'
    Check ($workshop.PSObject.Properties.Name -notcontains 'globalGoldCapacityPerLevel') 'Workshop has no obsolete gold capacity'
    Check ($arsenal.globalMaterialsCapacityPerLevel -eq 100 -and $workshop.globalMaterialsCapacityPerLevel -eq 200) 'Material capacity unchanged'
    $balance=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Content/v1/balance.json') -Raw|ConvertFrom-Json
    # Balance document contains economy as an object, not duplicated rule values.
    Check ($balance.economy.PSObject.Properties.Name -notcontains 'baseGoldCapacity') 'Gold has no storage denominator'
    $materials=Get-Content -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Content/v1/materials.json') -Raw|ConvertFrom-Json
    Check (@($materials.entries.id|Sort-Object -Unique).Count -eq $materials.entries.Count) 'Fixed material identities unique'
    foreach($material in $materials.entries){Check ($material.rank -ge 0 -and $material.rank -le 7) ("Material rank range: "+$material.id)}
    $sourceRoot=Join-Path $projectRoot 'Assets/Scripts'
    $files=@('EquipmentChangePreview.cs','HeroPreviewPanel.Equipment.cs','NexusNavigationUI.EquipmentConfirm.cs',
        'MaterialInventoryProjection.cs','NexusNavigationUI.Materials.cs','NexusNavigationUI.ResourceCapacity.cs',
        'NexusWorldView.ResourceLink.cs','GachaUI.ResourceCapacity.cs')
    foreach($file in $files){
        $source=Get-Content -LiteralPath (Join-Path $sourceRoot $file) -Raw
        Check (-not ($source -match 'new DeterministicRandom|\.Range\(|Random\.')) ("No presentation RNG: "+$file)
        Check ($source.Length -lt 60000) ("Bounded source file: "+$file)
    }
    foreach($path in @('Assets/Editor/V070DomainChecks.cs','Assets/Editor/V070PlayModeChecks.cs','Tools/ValidateItemsDetails.ps1')){
        Check (Test-Path -LiteralPath (Join-Path $projectRoot $path)) ("Validation runner present: "+$path)
    }
    foreach($script in @('Tools/CheckItemsData.ps1','Tools/ValidateItemsDetails.ps1')){
        $tokens=$null;$errors=$null
        [Management.Automation.Language.Parser]::ParseFile((Join-Path $projectRoot $script),[ref]$tokens,[ref]$errors)|Out-Null
        Check ($errors.Count -eq 0) ("PowerShell syntax: "+$script)
    }
    Check ((Get-Content -LiteralPath (Join-Path $sourceRoot 'GameSaveData.cs') -Raw) -match 'LatestVersion = 46;') 'Save schema unchanged'
    Write-Output "PASS $($results.Count) data/static checks (not gameplay execution)."
}finally{
    [pscustomobject]@{Scope='Data and static checks only; no C# execution or Unity';Checks=$results.Count;Results=$results} |
        ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $folder 'data-static-results.json') -Encoding utf8
}
