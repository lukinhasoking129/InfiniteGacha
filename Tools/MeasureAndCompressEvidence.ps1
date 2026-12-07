param([switch]$Compress,[ValidateSet('Docs','Builds','Logs')][string]$Target='Docs')
$ErrorActionPreference='Stop'
$lightingRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$lightingDocs=[IO.Path]::GetFullPath((Join-Path $lightingRoot $Target))
if($lightingDocs -ne ($lightingRoot+[IO.Path]::DirectorySeparatorChar+$Target)){throw 'Unexpected compression target.'}
if($Target -eq 'Docs' -and @(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'Close asset/test jobs before compressing evidence.'}
if($Target -eq 'Builds' -and @(Get-Process InfiniteGacha -ErrorAction SilentlyContinue).Count -gt 0){throw 'Do not compress a running player.'}
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class EvidenceDiskSize {
 [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
 static extern uint GetCompressedFileSizeW(string name, out uint high);
 public static ulong Size(string name) { if(!name.StartsWith(@"\\?\")) name=@"\\?\"+name;
  uint high; uint low=GetCompressedFileSizeW(name,out high);
  if(low==uint.MaxValue && Marshal.GetLastWin32Error()!=0) throw new System.ComponentModel.Win32Exception();
  return ((ulong)high<<32)|low; }
}
'@
$lightingReport=Join-Path $lightingRoot ('Docs/0.105.0/Storage/'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'-'+$Target)
New-Item -ItemType Directory -Path $lightingReport -Force | Out-Null
function Measure-Evidence {
 $lightingItems=@(Get-ChildItem -LiteralPath $lightingDocs -Recurse -File)
 [long]$lightingLogical=0;[decimal]$lightingAllocated=0
 foreach($lightingItem in $lightingItems){$lightingLogical+=$lightingItem.Length;$lightingAllocated+=[EvidenceDiskSize]::Size($lightingItem.FullName)}
 [pscustomobject]@{Files=$lightingItems.Count;LogicalBytes=$lightingLogical;AllocatedBytes=$lightingAllocated;FreeDiskBytes=(Get-PSDrive C).Free}
}
$lightingBefore=Measure-Evidence
if($Compress){
 # Lossless NTFS compression only. No deletion, archive replacement, or source changes.
 $lightingOutput=Join-Path $lightingReport 'compact.log'
 & compact.exe /C "/S:$lightingDocs" /I /Q 2>&1 | Out-File -LiteralPath $lightingOutput -Encoding utf8
 $lightingExit=$LASTEXITCODE
 if($lightingExit -ne 0){throw "NTFS compression returned $lightingExit; see $lightingOutput"}
}
$lightingAfter=Measure-Evidence
[pscustomobject]@{Target=$lightingDocs;CompressionRequested=[bool]$Compress;Before=$lightingBefore;After=$lightingAfter;SavedAllocatedBytes=($lightingBefore.AllocatedBytes-$lightingAfter.AllocatedBytes);Scope=($Target+' only; lossless filesystem compression. Logical content/size not reduced; no files deleted.')}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $lightingReport 'result.json') -Encoding utf8
Get-Content -LiteralPath (Join-Path $lightingReport 'result.json') -Raw
