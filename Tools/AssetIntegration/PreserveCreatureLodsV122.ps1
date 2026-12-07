param([ValidateSet('Before','After')][string]$Phase='Before')
$ErrorActionPreference='Stop'
$lodRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$lodFolder=Join-Path $lodRoot 'Docs/0.122.0/Preservation'
$lodAllowed=@('Assets/Resources/CreaturesMeshyV106/MeshyCreatureSet.asset','Assets/Resources/BiomesMeshyV107/MeshyBiomeSet.asset','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset','README.md','Docs/Decisions.md','Docs/Licenses.md','Docs/Visual-v044/CHECKLIST.md')
if($Phase -eq 'Before'){
 if(Test-Path -LiteralPath "$lodFolder/before.json"){throw 'Snapshot already exists'}
 New-Item -ItemType Directory -Path $lodFolder -Force|Out-Null
 $lodPaths=@((Get-Content -Raw (Join-Path $lodRoot 'Docs/0.121.2/Preservation/before.json')|ConvertFrom-Json)|ForEach-Object Path)
 foreach($lodTree in @('Assets/Resources/CreaturesMeshyV106','Assets/Resources/BiomesMeshyV107','Assets/Resources/GoblinAnimationsV113','Assets/AnimationSources/GoblinV113','Assets/Vendor/HeroModulesV1212','Vendor')){
  $lodPaths+=@(Get-ChildItem -LiteralPath (Join-Path $lodRoot $lodTree) -Recurse -File|ForEach-Object FullName)
 }
 $lodPaths+=@($lodAllowed|ForEach-Object {Join-Path $lodRoot $_})
 $lodInventory=@(foreach($lodPath in ($lodPaths|Sort-Object -Unique)){if(Test-Path -LiteralPath $lodPath -PathType Leaf){[pscustomobject]@{Path=$lodPath;SHA256=(Get-FileHash -LiteralPath $lodPath).Hash}}})
 foreach($lodRelative in $lodAllowed){$lodCopy=Join-Path "$lodFolder/Originals" $lodRelative;New-Item -ItemType Directory -Path (Split-Path $lodCopy -Parent) -Force|Out-Null;Copy-Item -LiteralPath (Join-Path $lodRoot $lodRelative) -Destination $lodCopy}
 $lodInventory|ConvertTo-Json -Depth 4|Set-Content -LiteralPath "$lodFolder/before.json" -Encoding utf8
 "Preserved $($lodInventory.Count) current files; no missing historical document restored."
}else{
 $lodBefore=Get-Content -Raw "$lodFolder/before.json"|ConvertFrom-Json
 $lodPermitted=@($lodAllowed|ForEach-Object {[IO.Path]::GetFullPath((Join-Path $lodRoot $_))})
 $lodChanges=@(foreach($lodEntry in $lodBefore){$lodActual=if(Test-Path -LiteralPath $lodEntry.Path){(Get-FileHash -LiteralPath $lodEntry.Path).Hash}else{$null};if($lodActual -ne $lodEntry.SHA256){[pscustomobject]@{Path=$lodEntry.Path;Before=$lodEntry.SHA256;After=$lodActual;Allowed=$lodPermitted -contains [IO.Path]::GetFullPath($lodEntry.Path)}}})
 $lodUnexpected=@($lodChanges|Where-Object {-not $_.Allowed})
 [pscustomobject]@{Inventoried=$lodBefore.Count;Changes=$lodChanges;Unexpected=$lodUnexpected}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $lodFolder ('after-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')) -Encoding utf8
 if($lodUnexpected.Count){throw 'Unexpected change: inspect, never reset'}
 "PASS preservation; changes=$($lodChanges.Count); unexpected=0"
}
