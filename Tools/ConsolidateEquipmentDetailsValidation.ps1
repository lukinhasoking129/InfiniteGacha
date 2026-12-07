param([string]$Version='0.111.0')
$ErrorActionPreference='Stop'
$validationRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$validationFolder=Join-Path $validationRoot "Docs/$Version"
$validationInitial=Get-Content -LiteralPath (Join-Path $validationFolder 'regression-20261014-211705.json') -Raw|ConvertFrom-Json
$validationMethods=@($validationInitial.Methods.Method)+@('V111PlayModeChecks.RunIntegrationBatch')
$validationMethods=@($validationMethods|Sort-Object -Unique)
if($validationMethods.Count -ne $validationInitial.Expected){throw 'Registered scope differs; do not infer missing tests.'}
$validationRuns=@(Get-ChildItem -LiteralPath (Join-Path $validationFolder 'HostChecks') -Directory|
 Where-Object {$_.Name.Substring(0,15) -ge '20261014-211705'}|ForEach-Object {
  $validationResult=Join-Path $_.FullName 'result.json'
  if(Test-Path -LiteralPath $validationResult){
   $validationEntry=Get-Content -LiteralPath $validationResult -Raw|ConvertFrom-Json
   [pscustomobject]@{Stamp=$_.Name.Substring(0,15);Evidence=$validationResult;Run=$validationEntry}
  }
 })
$validationOutcomes=@(foreach($validationMethod in $validationMethods){
 $validationLatest=$validationRuns|Where-Object {$_.Run.Method -eq $validationMethod}|Sort-Object Stamp -Descending|Select-Object -First 1
 $validationStatus=if(-not $validationLatest){'NOT_RUN'}elseif($validationLatest.Run.StopReason){'INTERRUPTED'}elseif($validationLatest.Run.ExitCode -eq 0){'PASS'}else{'FAIL'}
 [pscustomobject]@{Method=$validationMethod;Status=$validationStatus;Evidence=$validationLatest.Evidence;Stamp=$validationLatest.Stamp;Log=$validationLatest.Run.Log;ExitCode=$validationLatest.Run.ExitCode;StopReason=$validationLatest.Run.StopReason}
})
$validationOutput=Join-Path $validationFolder ('consolidated-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
if(Test-Path -LiteralPath $validationOutput){throw 'Never overwrite validation evidence.'}
$validationReceipt=[pscustomobject]@{
 Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o')
 Scope='Original registered suite plus targeted retakes; NOT all methods rerun after final presentation edits, not device certification. Native results do not certify report restoration.'
 InitialRegistry=(Join-Path $validationFolder 'regression-20261014-211705.json')
 Registered=$validationMethods.Count
 Passed=@($validationOutcomes|Where-Object Status -eq 'PASS').Count
 Failed=@($validationOutcomes|Where-Object Status -eq 'FAIL').Count
 Interrupted=@($validationOutcomes|Where-Object Status -eq 'INTERRUPTED').Count
 NotRun=@($validationOutcomes|Where-Object Status -eq 'NOT_RUN').Count
 AllNativePassed=(@($validationOutcomes|Where-Object Status -ne 'PASS').Count -eq 0)
 Methods=$validationOutcomes
 SafetyInterruptionHistory=@($validationRuns|Where-Object {$_.Run.StopReason}|Select-Object Stamp,Evidence,@{N='Reason';E={$_.Run.StopReason}})
}
$validationReceipt|ConvertTo-Json -Depth 7|Set-Content -LiteralPath $validationOutput -Encoding utf8
Write-Output "$validationOutput : $($validationReceipt.Passed) PASS; $($validationReceipt.Failed) FAIL; $($validationReceipt.Interrupted) interrupted; $($validationReceipt.NotRun) not run."
