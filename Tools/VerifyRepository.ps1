param([string]$CheckpointTag='checkpoint/v0.45.2-before-repo-policy',[switch]$RequireClean)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
Push-Location $projectRoot
try {
    $root=(git rev-parse --show-toplevel).Trim().Replace('/','\')
    if($LASTEXITCODE -ne 0 -or $root -ne $projectRoot.TrimEnd('\')){throw 'Git root does not match the Unity project'}
    $checkpoint=(git rev-list -n 1 $CheckpointTag).Trim()
    if($LASTEXITCODE -ne 0 -or $checkpoint -notmatch '^[0-9a-f]{40}$'){throw "Checkpoint tag missing: $CheckpointTag"}
    $tracked=@(git ls-files)
    if($LASTEXITCODE -ne 0){throw 'Could not enumerate tracked files'}
    $forbidden=@($tracked | Where-Object {
        $_ -match '(^|/)(Library|Temp|Logs|obj|Builds|UserSettings|ValidationProjects|ReviewWork)(/|$)' -or
        $_ -match '(^|/)InfiniteGacha-v[^/]*\.zip$|(^|/)Mecanicas_a_gerar\.docx$|\.blend1(\.meta)?$|\.(csproj|sln|slnx)$'
    })
    if($forbidden.Count){throw ('Generated or private files tracked: '+($forbidden -join ', '))}
    foreach($path in @('Library/__ignore_probe__','Temp/__ignore_probe__','Logs/__ignore_probe__',
        'Builds/__ignore_probe__','UserSettings/__ignore_probe__','Assembly-CSharp.csproj',
        'InfiniteGacha.sln','Docs/Source/Mecanicas_a_gerar.docx','InfiniteGacha-v0.45.2-VisualSlice.zip')) {
        git check-ignore --quiet --no-index -- $path
        if($LASTEXITCODE -ne 0){throw "Expected ignore rule missing: $path"}
    }
    $lfs=(git lfs version)
    if($LASTEXITCODE -ne 0 -or $lfs -notmatch 'git-lfs/'){throw 'Git LFS is unavailable'}
    $binary=@($tracked | Where-Object {$_ -match '\.(blend|fbx|png|jpg|jpeg|tga|tif|tiff|exr|hdr|psd|webp|glb|wav|mp4)$'})
    $lfsFiles=@(git lfs ls-files --name-only)
    if($LASTEXITCODE -ne 0){throw 'Could not enumerate LFS pointers'}
    $unfiltered=@($binary | Where-Object {$_ -notin $lfsFiles})
    if($unfiltered.Count){throw ('Binary files outside LFS: '+($unfiltered -join ', '))}
    foreach($path in @('Assets/Art/Source/Blender/MaleKit-v044.blend',
        'Assets/Art/Characters/Generated/MaleKit.fbx',
        'Assets/Resources/Textures/Battlefields/NexusStoneAnimeV2.png')) {
        $attribute=(git check-attr filter -- $path)
        if($LASTEXITCODE -ne 0 -or $attribute -notmatch ': filter: lfs$'){throw "Missing LFS mapping: $path"}
        $pointer=(git show ("HEAD:"+$path) | Select-Object -First 1)
        if($pointer -ne 'version https://git-lfs.github.com/spec/v1'){throw "File is not stored as an LFS pointer: $path"}
    }
    git lfs fsck | Out-Null
    if($LASTEXITCODE -ne 0){throw 'Git LFS integrity check failed'}
    $archive=Join-Path $projectRoot 'InfiniteGacha-v0.45.2-VisualSlice.zip'
    $expected='98DB5C0C95D0AA7A5E35030633E56556FEB5BEB4560CBB29CD1BDC9FE72473F9'
    if(-not (Test-Path -LiteralPath $archive) -or (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $expected){
        throw 'The immutable v0.45.2 source ZIP is absent or changed'
    }
    if($RequireClean -and (git status --porcelain=v1)){throw 'Working tree has uncommitted changes'}
    Write-Output "PASS: checkpoint $CheckpointTag -> $checkpoint"
    Write-Output "PASS: $($tracked.Count) tracked files, $($binary.Count) LFS assets; generated/private paths excluded; ZIP integrity verified"
}
finally { Pop-Location }
