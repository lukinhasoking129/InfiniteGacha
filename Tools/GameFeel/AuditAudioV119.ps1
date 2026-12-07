param([switch]$Begin)
$ErrorActionPreference='Stop'
$audioRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$audioFolder=Join-Path $audioRoot 'Docs/0.119.0/Preservation'
$audioBaseline=Join-Path $audioFolder 'before.json'
$audioEditable=@('Assets/Scripts/Audio/GameAudioManager.Mix.cs','Assets/Scripts/Audio/GameAudioEventRouter.Contacts.cs','Assets/Scripts/Audio/GameAudioMixPolicy.cs','Assets/Scripts/Audio/GameAudioManager.cs','Assets/Scripts/Audio/GameAudioManager.Music.cs','Assets/Scripts/Audio/GameAudioManager.Lifecycle.cs','Assets/Scripts/Audio/GameAudioEventRouter.cs','Assets/Scripts/Audio/GameAudioWorldObserver.cs','Assets/Scripts/Audio/GameAudioMappings.cs','Assets/Scripts/Audio/GameAudioCatalog.cs','Assets/Scripts/Audio/GameAudioSafetyLimiter.cs','Assets/Scripts/Audio/HeroAudioReactionView.cs','Assets/Scripts/GachaUI.cs','ProjectSettings/ProjectSettings.asset')
$audioEditable+=@(Get-ChildItem -LiteralPath (Join-Path $audioRoot 'Assets/Scripts/CombatPresentation') -Filter '*.cs' -File|ForEach-Object{'Assets/Scripts/CombatPresentation/'+$_.Name})
if($Begin){
    if(Test-Path -LiteralPath $audioBaseline){throw 'Baseline exists; do not overwrite'}
    New-Item -ItemType Directory -Path $audioFolder|Out-Null
    foreach($audioPath in $audioEditable){$audioCopy=Join-Path $audioFolder ('Originals/'+$audioPath);New-Item -ItemType Directory -Path (Split-Path $audioCopy) -Force|Out-Null;Copy-Item -LiteralPath (Join-Path $audioRoot $audioPath) -Destination $audioCopy}
    $audioFiles=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($audioDir in @('Assets/Scripts','Assets/Art','Assets/Resources','Assets/Materials/Characters','Assets/Audio','Tools/Blender','Tools/URP')){
        if(-not(Test-Path -LiteralPath (Join-Path $audioRoot $audioDir))){continue}
        Get-ChildItem -LiteralPath (Join-Path $audioRoot $audioDir) -Recurse -File|ForEach-Object {
            $audioRelative=$_.FullName.Substring($audioRoot.Length+1).Replace('\','/')
            if($audioRelative -notin $audioEditable){[void]$audioFiles.Add($_.FullName)}
        }
    }
    foreach($audioSave in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json','Docs/Source/Mecanicas_a_gerar.docx')){
        $audioFull=if([IO.Path]::IsPathRooted($audioSave)){$audioSave}else{Join-Path $audioRoot $audioSave};if(Test-Path -LiteralPath $audioFull){[void]$audioFiles.Add([IO.Path]::GetFullPath($audioFull))}
    }
    @(foreach($audioFile in $audioFiles){[pscustomobject]@{Path=$audioFile;SHA256=(Get-FileHash -LiteralPath $audioFile).Hash}})|ConvertTo-Json -Compress|Set-Content -LiteralPath $audioBaseline -Encoding utf8
    Write-Output "Preservation started: $($audioFiles.Count) hashes; no historical Docs restored";return
}
$audioEntries=@(Get-Content -LiteralPath $audioBaseline -Raw|ConvertFrom-Json)
$audioChanges=@(foreach($audioEntry in $audioEntries){$audioActual=if(Test-Path -LiteralPath $audioEntry.Path){(Get-FileHash -LiteralPath $audioEntry.Path).Hash}else{$null};if($audioActual -ne $audioEntry.SHA256){[pscustomobject]@{Path=$audioEntry.Path;Before=$audioEntry.SHA256;After=$audioActual}}})
$audioReport=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Checked=$audioEntries.Count;Changed=$audioChanges;Scope='Inventoried non-editable scripts, protected art/tools, Resources/catalog, existing audio, mechanics DOCX and personal saves. Not whole disk.'}
$audioOutput=Join-Path $audioFolder ([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'.json');if(Test-Path -LiteralPath $audioOutput){throw 'Receipt exists'}
$audioReport|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $audioOutput -Encoding utf8;$audioReport|Format-List
if($audioChanges.Count){throw 'Preservation mismatch; inspect without overwriting'}
