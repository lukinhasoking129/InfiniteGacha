param([Parameter(Mandatory=$true)][string[]]$Reports)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Set-Location -LiteralPath $taskRoot
$taskSource=& "$PSScriptRoot/GetTenWeaponsSourceHashV115.ps1"
if($taskSource -ne '27873B9D7295759785E841CE64A734F366572657FE64C4A7E59B354DA980E578'){throw 'Runtime/content changed; evidence requires a new audit.'}
$taskOutput=Join-Path $taskRoot ('Docs/0.115.1/ValidationSummary/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite validation evidence.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskMethods=@{}
$taskRestorations=@(foreach($taskReport in $Reports){
    $taskRecord=Get-Content -LiteralPath $taskReport -Raw|ConvertFrom-Json
    foreach($taskResult in $taskRecord.Methods){
        $taskMethods[$taskResult.Method]=[pscustomobject]@{Method=$taskResult.Method;Passed=$taskResult.Passed;Reason=$taskResult.Reason;Report=$taskReport}
    }
    [pscustomobject]@{Report=$taskReport;Expected=$taskRecord.Expected;Covered=$taskRecord.Covered;RestorationCertified=$taskRecord.RestorationCertified;PreservedPresentFiles=$taskRecord.PreservedPresentFiles;MissingBackups=$taskRecord.MissingBackups}
})
$taskRows=@($taskMethods.Values|Sort-Object Method)
$taskFailures=@(foreach($taskResult in $taskRows|Where-Object {-not $_.Passed}){
    $taskLog=if($taskResult.Reason -match ' See (.+)$'){$Matches[1]}else{
        $taskMatch=Get-ChildItem -LiteralPath 'Docs/0.115.1/HostChecks' -Directory|Where-Object {$_.Name.EndsWith($taskResult.Method.Replace('.','-'))}|Sort-Object Name -Descending|Select-Object -First 1
        if($taskMatch){Join-Path $taskMatch.FullName 'unity.log'}
    }
    $taskCause=if($taskLog -and (Test-Path -LiteralPath $taskLog)){
        (Select-String -LiteralPath $taskLog -Pattern 'IOException:|DirectoryNotFoundException:|InvalidOperationException:|FileNotFoundException:|error CS[0-9]|_FAIL ' | Select-Object -First 1).Line
    }
    [pscustomobject]@{Method=$taskResult.Method;Reason=$taskResult.Reason;Cause=$taskCause;Log=$taskLog;Report=$taskResult.Report}
})
$taskIsolated=@(Get-ChildItem -LiteralPath 'Docs/0.115.1/HostChecks' -Filter result.json -Recurse|ForEach-Object {
    $taskRecord=Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json
    if($taskRecord.Method -match '^(V1151|V1041PlayMode|V115PlayMode|GachaDomainChecks|V0454Golden|InfiniteGachaBuild)'){
        [pscustomobject]@{Evidence=$_.FullName;Method=$taskRecord.Method;ExitCode=$taskRecord.ExitCode;StopReason=$taskRecord.StopReason;ElapsedSeconds=$taskRecord.ElapsedSeconds;NoGraphics=$taskRecord.NoGraphics}
    }
})
$taskSummary=[pscustomobject]@{
    Utc=[DateTime]::UtcNow.ToString('o');Version='0.115.1';RuntimeSourceHash=$taskSource
    Scope='Explicit historical headless attempts/continuations only; native galleries/build are separate evidence. Not a single full green run on final sources.'
    RegisteredHeadless=147;Covered=$taskRows.Count;Pass=@($taskRows|Where-Object Passed).Count;NonPass=$taskFailures.Count
    ReportRestorations=$taskRestorations;Methods=$taskRows;Failures=$taskFailures;IsolatedEvidence=$taskIsolated
}
$taskSummary|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $taskOutput 'summary.json') -Encoding utf8
$taskLines=[Collections.Generic.List[string]]::new()
$taskLines.Add('# v0.115.1 — consolidação explícita')
$taskLines.Add('')
$taskLines.Add("Histórica sem GPU: $($taskSummary.Covered)/147 métodos com resultado, $($taskSummary.Pass) PASS e $($taskSummary.NonPass) não aprovados. Não é suíte única integral na fonte final nem certificação gráfica/mobile.")
$taskLines.Add('')
$taskLines.Add('Hash runtime final: '+$taskSource+'. Galerias finais11948 domínio/91+150 PlayMode e build devem ser lidos nas evidências isoladas, sem transformar tentativas antigas em PASS.')
$taskLines.Add('')
foreach($taskFailure in $taskFailures){$taskLines.Add('- '+$taskFailure.Method+': '+$(if($taskFailure.Cause){$taskFailure.Cause}else{$taskFailure.Reason}))}
$taskLines.Add('')
$taskLines.Add('Nenhuma expectativa foi regenerada. Relatórios originais preservados conforme os recibos de restauração; capturas Windows não certificam aparelhos. Resumo detalhado em summary.json.')
$taskLines|Set-Content -LiteralPath (Join-Path $taskOutput 'summary.md') -Encoding utf8
Write-Output $taskOutput
