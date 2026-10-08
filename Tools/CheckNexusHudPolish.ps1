param([switch]$VerifyObservedPersonalSave)
$ErrorActionPreference='Stop'
$hudLightRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$hudLightMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($hudLightMemory.AvailableMBytes -lt 4096 -or $hudLightMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: lightweight check not launched.'}
$hudLightChecks=0
function Assert-HudLight([bool]$Condition,[string]$Reason){$script:hudLightChecks++;if(-not $Condition){throw $Reason}}
$hudLightTables=@{}
foreach($language in @('pt-BR','en')){
    $table=Get-Content -LiteralPath (Join-Path $hudLightRoot "Assets/Resources/Localization/BaseHudRemake/$language.json") -Raw -Encoding utf8|ConvertFrom-Json
    Assert-HudLight ($table.schemaVersion -eq 1 -and $table.locale -eq $language) "Invalid locale/schema $language"
    $index=@{}
    foreach($entry in $table.entries){
        Assert-HudLight (-not $index.ContainsKey($entry.key)) "Duplicate key $language/$($entry.key)"
        Assert-HudLight (-not [string]::IsNullOrWhiteSpace($entry.text)) "Empty text $language/$($entry.key)"
        $index[$entry.key]=$entry.text
    }
    $hudLightTables[$language]=$index
}
Assert-HudLight ($hudLightTables['pt-BR'].Count -eq $hudLightTables['en'].Count) 'PT/EN counts differ'
foreach($key in $hudLightTables['pt-BR'].Keys){
    Assert-HudLight ($hudLightTables['en'].ContainsKey($key)) "Missing EN $key"
    $pt=@([regex]::Matches($hudLightTables['pt-BR'][$key],'\{([a-zA-Z0-9_]+)\}')|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
    $en=@([regex]::Matches($hudLightTables['en'][$key],'\{([a-zA-Z0-9_]+)\}')|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
    Assert-HudLight (($pt -join '|') -eq ($en -join '|')) "Argument mismatch $key"
}
$hudLightSources=@('NexusBaseHudView.Finish','NexusWorldView.ScreenLabels','NexusWorldView.Viewport','NexusViewportBudget')|ForEach-Object {"Assets/Scripts/$_.cs"}
$hudLightSources+=@('V0961DomainChecks','V0961PlayModeChecks','V0961LayoutChecks')|ForEach-Object {"Assets/Editor/$_.cs"}
foreach($source in $hudLightSources){
    Assert-HudLight (Test-Path -LiteralPath (Join-Path $hudLightRoot ($source+'.meta'))) "Missing meta $source"
    Assert-HudLight ((Get-Item -LiteralPath (Join-Path $hudLightRoot $source)).Length -lt 60KB) "Oversized source $source"
}
$hudLightLayout=Get-Content -LiteralPath (Join-Path $hudLightRoot 'Assets/Scripts/NexusBaseHudView.Layout.cs') -Raw
Assert-HudLight ($hudLightLayout -match 'Size\(identity.transform, identityHeight\)' -and $hudLightLayout -match 'identity.fontSize \* 1.5f') 'Identity does not reflow with font scale'
Assert-HudLight ($hudLightLayout -match 'BaseRotateCamera.*SetActive\(false\)' -and $hudLightLayout -match 'BaseResetCamera.*SetActive\(false\)') 'Camera controls remain duplicated'
$hudLightGlyph=Get-Content -LiteralPath (Join-Path $hudLightRoot 'Assets/Scripts/NexusHudGlyph.cs') -Raw
Assert-HudLight ($hudLightGlyph -match 'RequireComponent\(typeof\(CanvasRenderer\)\)') 'Custom glyph lacks CanvasRenderer'
Assert-HudLight ((Get-Content -LiteralPath (Join-Path $hudLightRoot 'Assets/Scripts/GameSaveData.cs') -Raw) -match 'LatestVersion\s*=\s*46') 'Save envelope changed'
foreach($scriptName in @('CheckNexusHudPolish.ps1','ValidateBaseHud.ps1','ValidateBaseHudPolish.ps1','InvokeGuardedUnityCheck.ps1')){
    $errors=$null;$tokens=$null
    [System.Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot $scriptName),[ref]$tokens,[ref]$errors)|Out-Null
    Assert-HudLight ($errors.Count -eq 0) "Script syntax $scriptName"
}
# Execute the actual pure budget source with Unity's managed math library, not a copied policy.
$hudLightCore='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll'
Add-Type -Path $hudLightCore
$hudLightRefs=@(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll'|ForEach-Object FullName)+@($hudLightCore)
$hudLightEnum=[regex]::Match((Get-Content -LiteralPath (Join-Path $hudLightRoot 'Assets/Scripts/Rendering/GameQualityProfile.cs') -Raw),'public enum GameQualityTier\s*\{[^}]+\}').Value
Assert-HudLight (-not [string]::IsNullOrEmpty($hudLightEnum)) 'Official quality enum missing'
$hudLightBudget=[regex]::Replace((Get-Content -LiteralPath (Join-Path $hudLightRoot 'Assets/Scripts/NexusViewportBudget.cs') -Raw),'(?m)^using .*;\r?\n','')
$hudLightProbe=@'
public static class HudViewportManagedProbe
{
    public static long AllocatedBytes;
    public static int Run()
    {
        int checks=0;
        var sizes=new[]{new Vector2(1366,768),new Vector2(1920,1080),new Vector2(2520,1080),new Vector2(2340,1080),new Vector2(2360,1640),new Vector2(3840,2160)};
        for(int mobile=0;mobile<2;mobile++)for(int tier=0;tier<3;tier++)foreach(var viewport in sizes)
        {
            var result=NexusViewportBudget.Size(viewport,(GameQualityTier)tier,mobile==1);
            checks++;if(Mathf.Abs((float)result.x/result.y-viewport.x/viewport.y)>.006f)throw new Exception("Aspect mismatch");
            checks++;if(result.x>viewport.x||result.y>viewport.y||result.x<1||result.y<1)throw new Exception("Upscale or invalid size");
            checks++;if(result!=NexusViewportBudget.Size(viewport,(GameQualityTier)tier,mobile==1))throw new Exception("Unstable resolution");
            var small=NexusViewportBudget.Size(viewport,(GameQualityTier)tier,mobile==1,1024);
            checks++;if(Mathf.Max(small.x,small.y)>1024)throw new Exception("Device limit ignored");
        }
        var fixedViewport=new Vector2(1920,1080);
        for(int warm=0;warm<100;warm++)NexusViewportBudget.Size(fixedViewport,GameQualityTier.High,false);
        long before=GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<10000;i++)
        {
            var value=NexusViewportBudget.Size(fixedViewport,GameQualityTier.High,false);
            if(value.x!=1920||value.y!=1080)throw new Exception("Wrong fixed viewport");
        }
        AllocatedBytes=GC.GetAllocatedBytesForCurrentThread()-before;
        checks++;if(AllocatedBytes!=0)throw new Exception("Budget method allocates");
        return checks;
    }
}
'@
Add-Type -TypeDefinition ("using System;using UnityEngine;`n"+$hudLightEnum+"`n"+$hudLightBudget+"`n"+$hudLightProbe) -ReferencedAssemblies $hudLightRefs
$hudLightManagedChecks=[HudViewportManagedProbe]::Run()
$hudLightPreserved=@()
$hudLightTargets=@{
    'Docs/0.45.4/golden-baseline.json'='27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'
}
if($VerifyObservedPersonalSave){
    $hudLightTargets['C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json']='589B1B0AE596F8DB02C8ACFEA2F8C8DD7AF4DE10A912989185AC27E10CDB7501'
    $hudLightTargets['C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json']='589B1B0AE596F8DB02C8ACFEA2F8C8DD7AF4DE10A912989185AC27E10CDB7501'
}
foreach($target in $hudLightTargets.Keys){
    $path=if([IO.Path]::IsPathRooted($target)){$target}else{Join-Path $hudLightRoot $target}
    $hash=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
    Assert-HudLight ($hash -eq $hudLightTargets[$target]) "Preservation mismatch $target; never restore old hashes over current progress"
    $hudLightPreserved+=[pscustomobject]@{File=[IO.Path]::GetFileName($path);Sha256=$hash}
}
$hudLightOutput=Join-Path $hudLightRoot ('Docs/0.96.1/LightChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $hudLightOutput -Force|Out-Null
[pscustomobject]@{Passed=$true;StructuralChecks=$hudLightChecks;ActualBudgetChecks=$hudLightManagedChecks;BudgetCalls=10000;BudgetAllocatedBytes=[HudViewportManagedProbe]::AllocatedBytes;Preserved=$hudLightPreserved;Scope='Final source/data validation and actual pure viewport method in CLR only. NOT Unity geometry, rendering, full-game GC/frame, FPS or player build.'}|
    ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $hudLightOutput 'result.json') -Encoding utf8
Write-Output "PASS $hudLightChecks structural + $hudLightManagedChecks actual budget checks; $hudLightOutput. Native UI remains separate."
