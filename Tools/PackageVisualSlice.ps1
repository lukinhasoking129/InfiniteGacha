param([string]$Version='0.45.3',[string]$ArchiveSuffix='')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$archivePath=Join-Path $projectRoot "InfiniteGacha-v$Version$ArchiveSuffix-VisualSlice.zip"
if(Test-Path -LiteralPath $archivePath){throw "Archive already exists: $archivePath (preserved)"}
$folders=@('Assets','Packages','ProjectSettings','Tools','Docs')
$files=@(foreach($name in $folders){Get-ChildItem -LiteralPath (Join-Path $projectRoot $name) -Recurse -File | Where-Object { $_.Name -notmatch '\.blend1(\.meta)?$' -and $_.FullName -ne (Join-Path $projectRoot 'Docs/Source/Mecanicas_a_gerar.docx') }})
$files+=@(Get-Item -LiteralPath (Join-Path $projectRoot 'README.md'),(Join-Path $projectRoot "RELEASE_NOTES-v$Version.md"),(Join-Path $projectRoot '.gitignore'),(Join-Path $projectRoot '.gitattributes'))
if(Test-Path -LiteralPath (Join-Path $projectRoot 'AGENTS.md')){$files+=Get-Item -LiteralPath (Join-Path $projectRoot 'AGENTS.md')}
$zip=[IO.Compression.ZipFile]::Open($archivePath,[IO.Compression.ZipArchiveMode]::Create)
try{foreach($file in $files){$relative=$file.FullName.Substring($projectRoot.Length+1).Replace('\','/');[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file.FullName,$relative,[IO.Compression.CompressionLevel]::Optimal)|Out-Null}}
finally{$zip.Dispose()}
$buildRoot=Join-Path $projectRoot "Builds/InfiniteGacha-v$Version-Windows"
$buildArchive=Join-Path $projectRoot "InfiniteGacha-v$Version$ArchiveSuffix-Windows.zip"
if(Test-Path -LiteralPath $buildArchive){throw "Build archive already exists (preserved): $buildArchive"}
[IO.Compression.ZipFile]::CreateFromDirectory($buildRoot,$buildArchive,[IO.Compression.CompressionLevel]::Optimal,$false)
Get-Item -LiteralPath $archivePath,$buildArchive | Select-Object FullName,Length
