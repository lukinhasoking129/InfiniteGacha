param([Parameter(Mandatory=$true)][string]$Regression)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskReport=Get-Content -LiteralPath $Regression -Raw | ConvertFrom-Json
if($taskReport.Version -ne '0.115.0'){throw 'Wrong report version.'}
$taskPrevious=Get-Content -LiteralPath "$taskRoot/Docs/0.114.0/ValidationSummary/20261020-193812/summary.json" -Raw | ConvertFrom-Json
$taskOutput=Join-Path $taskRoot ('Docs/0.115.0/ValidationSummary/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite evidence.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskHosts=@(Get-ChildItem -LiteralPath "$taskRoot/Docs/0.115.0/HostChecks" -Directory | Sort-Object Name | ForEach-Object {
    $taskResult=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $taskResult){
        $taskR=Get-Content -LiteralPath $taskResult -Raw | ConvertFrom-Json
        $taskCsv=Join-Path $_.FullName 'host.csv'
        $taskSamples=if(Test-Path -LiteralPath $taskCsv){@(Import-Csv -LiteralPath $taskCsv)}else{@()}
        [pscustomobject]@{Method=$taskR.Method;ExitCode=$taskR.ExitCode;StopReason=$taskR.StopReason;Seconds=$taskR.ElapsedSeconds;Log=$taskR.Log;MinimumFreeDiskGiB=$taskR.MinimumFreeDiskGiB;
            MaxPrivateMiB=($taskSamples|Measure-Object UnityPrivateMB -Maximum).Maximum;
            MaxCommitPercent=($taskSamples|Measure-Object CommitPercent -Maximum).Maximum;
            MinAvailableMiB=($taskSamples|Measure-Object AvailableMB -Minimum).Minimum}
    }
})
$taskFailures=@(foreach($taskFailure in @($taskReport.Methods|Where-Object {-not $_.Passed})){
    $taskJob=$taskHosts|Where-Object Method -eq $taskFailure.Method|Select-Object -Last 1
    $taskCause=$null;$taskDiagnostic=$null
    if($taskJob -and (Test-Path -LiteralPath $taskJob.Log)){
        $taskCause=(Select-String -LiteralPath $taskJob.Log -Pattern '^(System[.])?(InvalidOperationException|FileNotFoundException|DirectoryNotFoundException|UnityException|Exception):|^V[0-9A-Z_ ]*FAIL\b|^FAIL\b|error CS\d' | Select-Object -First 1).Line
    }
    if(-not $taskCause -and $taskJob.StopReason){$taskCause=$taskJob.StopReason}
    if(-not $taskCause -and $taskFailure.Method -eq 'V103PlayModeChecks.RunCurrentVersionHeadlessBatch'){
        $taskDiagnostic=(Get-ChildItem -LiteralPath "$taskRoot/Docs/0.115.0" -Directory -Filter 'EnvironmentRegression-*'|Sort-Object Name|Select-Object -Last 1).FullName
        if($taskDiagnostic){$taskDiagnostic=Join-Path $taskDiagnostic 'headless-result.txt'}
    }
    if($taskDiagnostic -and (Test-Path -LiteralPath $taskDiagnostic)){$taskCause=(Get-Content -LiteralPath $taskDiagnostic -TotalCount 2)[1]}
    $taskOld=$taskPrevious.Failures|Where-Object Method -eq $taskFailure.Method|Select-Object -First 1
    [pscustomobject]@{Method=$taskFailure.Method;PreviouslyFailedV114=[bool]$taskOld;Cause=$taskCause;PreviousCause=$taskOld.Cause;
        Reason=$taskFailure.Reason;Log=$taskJob.Log;Diagnostic=$taskDiagnostic;
        State=if($taskFailure.Reason -match '^Unity check failed with exit 1[.]'){'FAIL'}else{'interrupted'}}
})
$taskSummary=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Regression=[IO.Path]::GetFullPath($Regression);
    Expected=$taskReport.Expected;Covered=$taskReport.Covered;Passed=@($taskReport.Methods|Where-Object Passed).Count;
    Failed=@($taskFailures|Where-Object State -eq 'FAIL').Count;Interrupted=@($taskFailures|Where-Object State -eq 'interrupted').Count;
    PreviouslyFailedMethods=@($taskFailures|Where-Object PreviouslyFailedV114).Count;
    RestorationCertified=$taskReport.RestorationCertified;PreservedPresentFiles=$taskReport.PreservedPresentFiles;
    MissingBackups=$taskReport.MissingBackups;Failures=$taskFailures;HostResults=$taskHosts;
    CPU=(Get-CimInstance Win32_Processor).Name;RAMGiB=[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB,2);
    GPU=@(Get-CimInstance Win32_VideoController|Select-Object Name,DriverVersion);
    Limits='80% commit,4096MiB available,5120MiB process private unchanged; disk10GiB initially,8 then6GiB only after explicit owner authorization. See each HostResult.';
    Scope='Actual registered run. Earlier isolated attempts retained in HostResults, not added to suite PASS. Prior method failure alone does not establish identical cause. Windows only.'}
$taskSummary|ConvertTo-Json -Depth 8|Set-Content -LiteralPath "$taskOutput/summary.json" -Encoding utf8
$taskLines=[Collections.Generic.List[string]]::new()
$taskLines.Add('# Resumo da execução real V115');$taskLines.Add('')
$taskLines.Add("$($taskSummary.Covered)/$($taskSummary.Expected) entradas: $($taskSummary.Passed) PASS, $($taskSummary.Failed) FAIL, $($taskSummary.Interrupted) interrompidas. Restauração dos arquivos presentes=$($taskSummary.RestorationCertified), $($taskSummary.PreservedPresentFiles) arquivos.")
$taskLines.Add('Não é aprovação integral se houver falhas, interrupções ou cobertura incompleta. Tentativas anteriores e ausências históricas não viram PASS.');$taskLines.Add('')
$taskLines.Add('| Método | Já reprovava V114 | Causa atual registrada |');$taskLines.Add('|---|---|---|')
foreach($taskFailure in $taskFailures){$taskLines.Add("|$($taskFailure.Method)|$($taskFailure.PreviouslyFailedV114)|$(($taskFailure.Cause -replace '\|','/'))|")}
$taskLines.Add('');$taskLines.Add('Logs atuais/anteriores, hardware e picos amostrados: summary.json. Ausência de resultado não é ausência de defeito; cada método que falha pode deixar verificações posteriores sem executar.')
$taskLines|Set-Content -LiteralPath "$taskOutput/summary.md" -Encoding utf8
Write-Output "Summary: $taskOutput"
Write-Output "$($taskSummary.Covered)/$($taskSummary.Expected) covered; $($taskSummary.Passed) PASS/$($taskSummary.Failed) FAIL/$($taskSummary.Interrupted) interrupted."
