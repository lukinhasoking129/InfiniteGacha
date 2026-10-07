param([string]$Version='0.95.0')
$ErrorActionPreference='Stop'
$synthesisRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$synthesisChecks=[Collections.Generic.List[object]]::new()
function Assert-SynthesisSource([bool]$Passed,[string]$Name){
    $synthesisChecks.Add([pscustomobject]@{check=$Name;passed=$Passed;scope='Static source/JSON only; NOT Unity/gameplay execution'})
    if(-not $Passed){throw "Source check failed: $Name"}
}
function Read-SynthesisSource([string]$Relative){Get-Content -LiteralPath (Join-Path $synthesisRoot $Relative) -Raw -Encoding UTF8}
$synthesisPt=Read-SynthesisSource 'Assets/Resources/Localization/SynthesisRemake/pt-BR.json'|ConvertFrom-Json
$synthesisEn=Read-SynthesisSource 'Assets/Resources/Localization/SynthesisRemake/en.json'|ConvertFrom-Json
Assert-SynthesisSource ($synthesisPt.schemaVersion -eq 1 -and $synthesisEn.schemaVersion -eq 1) 'Localization schema'
$synthesisKeys=@($synthesisPt.entries|ForEach-Object key)
Assert-SynthesisSource (($synthesisKeys|Select-Object -Unique).Count -eq $synthesisKeys.Count) 'Unique PT keys'
Assert-SynthesisSource ((@($synthesisEn.entries|ForEach-Object key|Select-Object -Unique)).Count -eq $synthesisEn.entries.Count) 'Unique EN keys'
Assert-SynthesisSource ((Compare-Object ($synthesisKeys|Sort-Object) (@($synthesisEn.entries|ForEach-Object key)|Sort-Object)).Count -eq 0) 'PT/EN key parity'
foreach($synthesisEntry in $synthesisPt.entries){
    $synthesisTranslation=@($synthesisEn.entries|Where-Object key -eq $synthesisEntry.key)
    Assert-SynthesisSource ($synthesisTranslation.Count -eq 1 -and -not [string]::IsNullOrWhiteSpace($synthesisTranslation[0].text)) ('EN text: '+$synthesisEntry.key)
    $synthesisArgs=@([regex]::Matches($synthesisEntry.text,'\{[A-Za-z][A-Za-z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
    $synthesisEnArgs=@([regex]::Matches($synthesisTranslation[0].text,'\{[A-Za-z][A-Za-z0-9_]*\}')|ForEach-Object Value|Sort-Object -Unique)
    Assert-SynthesisSource ((Compare-Object $synthesisArgs $synthesisEnArgs).Count -eq 0) ('Named arguments: '+$synthesisEntry.key)
}
$synthesisProjection=Read-SynthesisSource 'Assets/Scripts/SynthesisProjection.cs'
Assert-SynthesisSource ($synthesisProjection -notmatch 'new DeterministicRandom|Random\.|TryInherit\(|Synthesize\(') 'No RNG/transaction in preview source'
Assert-SynthesisSource ($synthesisProjection -match 'receiver = Copy\(receiver\), donor = Copy\(donor\)' -and $synthesisProjection -match 'CalculateSynthesisTransfer\(save, p.receiver, p.donor\)') 'Legacy normalization receives copies'
$synthesisUi=Read-SynthesisSource 'Assets/Scripts/NexusFacilitiesUI.cs'
Assert-SynthesisSource ($synthesisUi -notmatch 'NexusRules\.Synthesize\(|NexusRules\.SynthesisPreview\(|BuildLegacySynthesisChamber') 'No legacy direct UI transaction/preview'
$synthesisSession=Read-SynthesisSource 'Assets/Scripts/SynthesisSession.cs'
Assert-SynthesisSource ($synthesisSession -match 'Executing \|\| !Confirming' -and $synthesisSession -match 'Executing = true; Cancel\(\);' -and $synthesisSession -match 'finally \{ Executing = false; \}') 'Single-execution guard source'
Assert-SynthesisSource ($synthesisSession -match 'stamp != SynthesisProjection.Stamp' -and $synthesisSession -match 'save.pendingSynthesisReceipt = receipt; DonorId = null') 'Stale-state rejection and receipt source'
$synthesisView=Read-SynthesisSource 'Assets/Scripts/SynthesisView.cs'
Assert-SynthesisSource ($synthesisView.IndexOf('finished?.Invoke(true, T("completed"') -gt 0 -and $synthesisView.IndexOf('finished?.Invoke(true, T("completed"') -lt $synthesisView.IndexOf('presenting = GameSaveService.LastSaveSucceeded')) 'Host persistence precedes animation'
$synthesisCandidate=Read-SynthesisSource 'Assets/Scripts/SynthesisCandidateCard.cs'
Assert-SynthesisSource ($synthesisView -match 'skipPresentation.gameObject.SetActive\(presenting\)' -and (Read-SynthesisSource 'Assets/Scripts/SynthesisView.Result.cs') -match '"ConfirmActions", rows.parent.parent.parent') 'Presentation skip/confirmation actions outside scrolling review body'
Assert-SynthesisSource ($synthesisCandidate -match 'RequireComponent\(typeof\(RectTransform\), typeof\(CanvasRenderer\)\)' -and $synthesisCandidate -notmatch 'GetOrCapture|RenderTexture|CreateHeroPreview') 'Clipped candidate declares CanvasRenderer; no models/capture'
$synthesisSave=Read-SynthesisSource 'Assets/Scripts/GameSaveData.cs'
Assert-SynthesisSource ($synthesisSave -match 'LatestVersion = 46;' -and $synthesisSave -match 'SynthesisPresentationPreferences synthesisPresentation' -and $synthesisSave -match 'SynthesisReceipt pendingSynthesisReceipt') 'Additive save envelope 46'
if($Version -eq '0.95.1'){
    $synthesisLayout=Read-SynthesisSource 'Assets/Scripts/SynthesisView.Layout.cs'
    $synthesisSummary=Read-SynthesisSource 'Assets/Scripts/SynthesisDisplaySummary.cs'
    $synthesisOutcome=Read-SynthesisSource 'Assets/Scripts/SynthesisView.Outcome.cs'
    $synthesisPreview=Read-SynthesisSource 'Assets/Scripts/SynthesisView.Preview.cs'
    Assert-SynthesisSource ($synthesisLayout -match 'element.minWidth = element.preferredWidth = 0;' -and $synthesisView -match 'FlexiblePanel\(participants, 58\)' -and $synthesisView -match 'FlexiblePanel\(preview, 42\)') 'Text preferred widths cannot override declared panel weights'
    Assert-SynthesisSource ($synthesisPreview -match 'PreviewChanges\(preview\)' -and $synthesisSummary -match 'delta != 0 \|\| includeUnchanged' -and $synthesisPreview -match 'PreviewChanges\(preview, true\)') 'Zero deltas folded; complete comparison retained'
    Assert-SynthesisSource ($synthesisLayout -match '"TransferSeal"' -and $synthesisLayout -match 'HeroClassBadgeUI.Code\(hero\)' -and $synthesisView -match 'AddComponent<RosterCardFrameGraphic>') 'Transfer mark, shared class emblem and rarity frame'
    Assert-SynthesisSource ($synthesisView -match 'footerNote.text = receipt != null' -and (Read-SynthesisSource 'Assets/Scripts/SynthesisView.Result.cs') -match '"FixedConfirmationLoss"') 'Permanent loss stays in fixed selection/confirmation footer'
    Assert-SynthesisSource ($synthesisOutcome -match '"ResultIdentity"' -and $synthesisOutcome -match '"ResultChanges"' -and $synthesisOutcome -match 'LossWarning\(changes, receipt.donorName, true\)') 'Recipient-centered outcome explicitly names permanent loss'
    Assert-SynthesisSource ($synthesisOutcome -notmatch 'Synthesize\(|SynthesisProjection.Create\(|CalculateSynthesisTransfer\(' -and $synthesisOutcome -match 'foreach \(var change in receipt.changes\)') 'Result uses receipt, not preview/transaction re-execution'
    Assert-SynthesisSource ($synthesisSummary -notmatch 'DeterministicRandom|Random\.|Synthesize\(|CalculateSynthesisTransfer\(') 'Display projection does not roll/execute/recalculate transfer'
    Assert-SynthesisSource ((Read-SynthesisSource 'Assets/Scripts/SynthesisSealGraphic.cs') -match 'RequireComponent\(typeof\(CanvasRenderer\)\)') 'New clipped transfer graphic requires CanvasRenderer'
    foreach($synthesisUnchanged in @('SynthesisSession.cs','SynthesisProjection.cs','NexusRules.cs','GameSaveData.cs','GameSaveService.cs')){
        $synthesisOld=(& git -C $synthesisRoot show ('checkpoint-before-synthesis-polish-v0951:Assets/Scripts/'+$synthesisUnchanged)) -join "`n"
        if($LASTEXITCODE -ne 0){throw 'Polish safety checkpoint required.'}
        $synthesisNow=Read-SynthesisSource ('Assets/Scripts/'+$synthesisUnchanged)
        Assert-SynthesisSource (([regex]::Replace($synthesisOld,'\s+','')) -ceq ([regex]::Replace($synthesisNow,'\s+',''))) ('Entire transaction/save/rules source unchanged: '+$synthesisUnchanged)
    }
}
# Reverse the one mechanical extraction and compare the ENTIRE authoritative rules source.
$synthesisRules=Read-SynthesisSource 'Assets/Scripts/NexusRules.cs'
$synthesisBaseline=(& git -C $synthesisRoot show 'checkpoint-before-synthesis-remake-v0950:Assets/Scripts/NexusRules.cs') -join "`n"
if($LASTEXITCODE -ne 0){throw 'Safety checkpoint required for rule comparison.'}
$synthesisExpression='HeroProgressionRules.Enabled(save) ? Math.Max(1, donor.starGrade * ProgressionContent.Data.synthesisXpPerStar) : Math.Max(1, donor.starGrade * 2 + donor.level / 5)'
$synthesisReversed=$synthesisRules.Replace('NexusRules.SynthesisExperience(save, donor)',$synthesisExpression).Replace('int synthesisExperience = SynthesisExperience(save, donor);','int synthesisExperience = '+$synthesisExpression+';')
$synthesisReversed=[regex]::Replace($synthesisReversed,'    public static int SynthesisExperience\(GameSaveData save, HeroInstance donor\)[\s\S]*?(?=    static int SynthesisChamberLevel)', '')
Assert-SynthesisSource (([regex]::Replace($synthesisBaseline,'\s+','')) -ceq ([regex]::Replace($synthesisReversed,'\s+',''))) 'Authoritative rules unchanged after exact EXP extraction'
$synthesisFiles=@(Get-ChildItem -LiteralPath (Join-Path $synthesisRoot 'Assets/Scripts') -Filter 'Synthesis*.cs')
$synthesisFiles+=Get-Item -LiteralPath (Join-Path $synthesisRoot 'Assets/Scripts/NexusFacilitiesUI.Synthesis.cs')
$synthesisFiles+=Get-ChildItem -LiteralPath (Join-Path $synthesisRoot 'Assets/Editor') -Filter 'V095*.cs'
foreach($synthesisFile in $synthesisFiles){
    Assert-SynthesisSource ($synthesisFile.Length -lt 60KB) ('Size <60KB: '+$synthesisFile.Name)
    Assert-SynthesisSource (Test-Path -LiteralPath ($synthesisFile.FullName+'.meta')) ('Stable meta: '+$synthesisFile.Name)
}
foreach($synthesisFile in $synthesisFiles|Where-Object DirectoryName -NotMatch '[\\/]Editor$'){
    $synthesisSource=Get-Content -LiteralPath $synthesisFile.FullName -Raw -Encoding UTF8
    foreach($synthesisMatch in [regex]::Matches($synthesisSource,'\bT\("([A-Za-z.]+)"')){
        $synthesisKey='synthesis95.'+$synthesisMatch.Groups[1].Value
        $synthesisKnown=if($synthesisKey.EndsWith('.')){@($synthesisKeys|Where-Object {$_.StartsWith($synthesisKey)}).Count -gt 0}else{$synthesisKeys -contains $synthesisKey}
        Assert-SynthesisSource $synthesisKnown ('Literal key/prefix: '+$synthesisMatch.Groups[1].Value)
    }
}
$synthesisReport=Join-Path $synthesisRoot "Docs/$Version/source-result.json"
New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($synthesisReport)) -Force|Out-Null
[pscustomobject]@{utc=[DateTime]::UtcNow.ToString('o');scope='Static source/JSON only; no compilation, Unity tests, graphics, performance or device certification';count=$synthesisChecks.Count;checks=$synthesisChecks}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $synthesisReport -Encoding UTF8
Write-Output ("PASS {0} static checks. Unity/gameplay/build NOT certified. {1}" -f $synthesisChecks.Count,$synthesisReport)
