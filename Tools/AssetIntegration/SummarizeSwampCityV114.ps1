param([Parameter(Mandatory=$true)][string]$Regression)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskReport=Get-Content -LiteralPath $Regression -Raw | ConvertFrom-Json
$taskPrevious=Get-Content -LiteralPath "$taskRoot/Docs/0.113.0/regression-20261016-211346.json" -Raw | ConvertFrom-Json
$taskOutput=Join-Path $taskRoot ('Docs/0.114.0/ValidationSummary/'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $taskOutput){throw 'Never overwrite a summary.'}
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskResults=@(Get-ChildItem -LiteralPath "$taskRoot/Docs/0.114.0/HostChecks" -Directory | Sort-Object Name | ForEach-Object {
    $taskResult=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $taskResult){
        $taskR=Get-Content -LiteralPath $taskResult -Raw | ConvertFrom-Json
        $taskHost=Join-Path $_.FullName 'host.csv'
        $taskSamples=if(Test-Path -LiteralPath $taskHost){@(Import-Csv -LiteralPath $taskHost)}else{@()}
        [pscustomobject]@{Method=$taskR.Method;ExitCode=$taskR.ExitCode;StopReason=$taskR.StopReason;Seconds=$taskR.ElapsedSeconds;Log=$taskR.Log;
            MaxCommitPercent=($taskSamples | Measure-Object -Property CommitPercent -Maximum).Maximum;
            MaxPrivateMiB=($taskSamples | Measure-Object -Property UnityPrivateMB -Maximum).Maximum;
            MinAvailableMiB=($taskSamples | Measure-Object -Property AvailableMB -Minimum).Minimum}
    }
})
$taskFailed=@(foreach($taskFailure in @($taskReport.Methods | Where-Object {-not $_.Passed})){
    $taskJob=$taskResults | Where-Object Method -eq $taskFailure.Method | Select-Object -Last 1
    $taskCause=if($taskJob -and (Test-Path -LiteralPath $taskJob.Log)){
        (Select-String -LiteralPath $taskJob.Log -Pattern '^(System[.])?(InvalidOperationException|FileNotFoundException|DirectoryNotFoundException|UnityException|Exception):|^V[0-9A-Z_ ]*FAIL\b|^FAIL\b|error CS\d' | Select-Object -First 1).Line
    }
    $taskDiagnostic=$null
    # These legacy runners write the exception only to a result file, not unity.log.
    if(-not $taskCause -and $taskFailure.Method -eq 'V103PlayModeChecks.RunCurrentVersionHeadlessBatch'){$taskDiagnostic="$taskRoot/Docs/0.114.0/EnvironmentRegression-20261020-144313/headless-result.txt"}
    if(-not $taskCause -and $taskFailure.Method -eq 'V103PlayModeChecks.RunTextureRevisionBatch'){$taskDiagnostic="$taskRoot/Docs/0.103.1/After/playmode-result.txt"}
    if($taskDiagnostic -and (Test-Path -LiteralPath $taskDiagnostic)){$taskCause=(Get-Content -LiteralPath $taskDiagnostic -TotalCount 2)[1]}
    [pscustomobject]@{Method=$taskFailure.Method;AlreadyFailedInV113=(@($taskPrevious.Methods | Where-Object {$_.Method -eq $taskFailure.Method -and -not $_.Passed}).Count -gt 0);Cause=$taskCause;Reason=$taskFailure.Reason;Log=$taskJob.Log;DiagnosticEvidence=$taskDiagnostic}
})
$taskSummary=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Regression=[IO.Path]::GetFullPath($Regression);
    Expected=$taskReport.Expected;Covered=$taskReport.Covered;Passed=@($taskReport.Methods | Where-Object Passed).Count;
    Failed=$taskFailed.Count;AlreadyFailedMethods=@($taskFailed | Where-Object AlreadyFailedInV113).Count;
    RestorationCertified=$taskReport.RestorationCertified;PreservedPresentFiles=$taskReport.PreservedPresentFiles;
    LatestPresentFilesRestorationCertified=$taskReport.LatestPresentFilesRestorationCertified;
    Failures=$taskFailed;HostResults=$taskResults;PhysicalRAMGiB=[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB,2);
    CPU=(Get-CimInstance Win32_Processor).Name;GPU=@(Get-CimInstance Win32_VideoController | Select-Object Name,DriverVersion);
    Limits='80% commit,4096MiB available,5120MiB private,10GiB disk; no changes';
    Caveat='A method previously failing does not alone establish identical cause. Missing historical inputs are not PASS. Windows only.'}
$taskSummary | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath "$taskOutput/summary.json" -Encoding utf8
$taskMd=[Collections.Generic.List[string]]::new()
$taskMd.Add('# Resumo gerado da execução real')
$taskMd.Add('')
$taskMd.Add("$($taskSummary.Covered)/$($taskSummary.Expected) entradas; $($taskSummary.Passed) PASS / $($taskSummary.Failed) FAIL. Última rodada: restauração dos relatórios presentes=$($taskSummary.LatestPresentFilesRestorationCertified), $($taskSummary.PreservedPresentFiles) arquivos. Restauração integral da primeira interrupção abrupta não certificada.")
$taskMd.Add('Não é certificação integral se houver falhas ou entradas ausentes. Método historicamente reprovado não prova sozinho a mesma causa.')
$taskMd.Add('')
$taskMd.Add('| Método reprovado | Já reprovava0.113 | Primeira causa registrada |')
$taskMd.Add('|---|---|---|')
foreach($taskF in $taskFailed){$taskMd.Add("|$($taskF.Method)|$($taskF.AlreadyFailedInV113)|$(($taskF.Cause -replace '\|','/'))|")}
$taskMd.Add('')
$taskMd.Add('Logs, picos do host e hardware: summary.json. Não mistura a arena interrompida com resultados aprovados. Sem certificação Android/iOS.')
$taskMd | Set-Content -LiteralPath "$taskOutput/summary.md" -Encoding utf8
Write-Output "Summary: $taskOutput"
Write-Output "$($taskSummary.Covered)/$($taskSummary.Expected) covered; $($taskSummary.Passed) PASS/$($taskSummary.Failed) FAIL."
