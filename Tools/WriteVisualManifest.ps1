param([string]$Checkpoint,[string]$Version='0.45.1',[string]$Output='Docs/Visual-v044/FILE_MANIFEST.csv')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if(!$Checkpoint){$Checkpoint=Join-Path $projectRoot 'InfiniteGacha-v0.45.0-VisualSlice.zip'}
$archive=[IO.Compression.ZipFile]::OpenRead([IO.Path]::GetFullPath($Checkpoint))
$original=@{}
try {
    foreach($entry in $archive.Entries){
        if($entry.Name -eq ''){continue}
        $stream=$entry.Open();$sha=[Security.Cryptography.SHA256]::Create()
        try{$original[$entry.FullName.Replace('\','/')]=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','')}
        finally{$stream.Dispose();$sha.Dispose()}
    }
} finally {$archive.Dispose()}
$files=@(foreach($folder in @('Assets','Packages','ProjectSettings','Tools','Docs')){Get-ChildItem -LiteralPath (Join-Path $projectRoot $folder) -File -Recurse | Where-Object {$_.Name -notmatch '\.blend1(\.meta)?$'}})
$files+=@(Get-Item -LiteralPath (Join-Path $projectRoot 'README.md'),(Join-Path $projectRoot "RELEASE_NOTES-v$Version.md"),(Join-Path $projectRoot '.gitignore'))
if(Test-Path -LiteralPath (Join-Path $projectRoot 'AGENTS.md')){$files+=Get-Item -LiteralPath (Join-Path $projectRoot 'AGENTS.md')}
$rows=@(foreach($file in $files){
    $relative=$file.FullName.Substring($projectRoot.Length+1).Replace('\','/')
    if($relative -eq $Output.Replace('\','/')){continue}
    $hash=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    $status=if(!$original.ContainsKey($relative)){'Created'}elseif($original[$relative] -ne $hash){'Modified'}else{'Unchanged'}
    if($status -ne 'Unchanged'){[pscustomobject]@{Status=$status;Path=$relative;Bytes=$file.Length;SHA256=$hash}}
})
$rows | Sort-Object Path | Export-Csv -LiteralPath (Join-Path $projectRoot $Output) -NoTypeInformation -Encoding UTF8
$rows | Group-Object Status | Select-Object Name,Count
