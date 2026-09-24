param([string]$Baseline='InfiniteGacha-v0.45.1-VisualSlice.zip')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$archive=[IO.Compression.ZipFile]::OpenRead((Join-Path $projectRoot $Baseline))
$sha=[Security.Cryptography.SHA256]::Create()
function Get-EntryHash($entry){$stream=$entry.Open();try{([BitConverter]::ToString($sha.ComputeHash($stream))).Replace('-','')}finally{$stream.Dispose()}}
$protected=@();$domain=@()
try{
    foreach($entry in $archive.Entries){
        $relative=$entry.FullName.Replace('\','/')
        $isProtected=$relative -match '^(Assets/Art/|Assets/Scripts/Visuals/|Tools/Blender/|Tools/URP/|Assets/Materials/Characters/|Assets/Resources/ManhwaCharacter.shader$)'
        $isDomain=$relative -match '^Assets/Scripts/.*Rules.cs$|^Assets/Scripts/(MissionSimulation|GameSaveData|GameSaveService|DeterministicRandom).cs$|^Assets/Editor/V0(32|33|36)DomainChecks.cs$'
        if(-not ($isProtected -or $isDomain) -or $relative.EndsWith('/')){continue}
        $local=Join-Path $projectRoot $relative
        $old=Get-EntryHash $entry
        $current=if(Test-Path -LiteralPath $local){(Get-FileHash -LiteralPath $local -Algorithm SHA256).Hash}else{'MISSING'}
        $row=[pscustomobject]@{Path=$relative;BaselineSHA256=$old;CurrentSHA256=$current;Unchanged=($old -eq $current)}
        if($isProtected){$protected+=$row}else{$domain+=$row}
    }
}finally{$archive.Dispose();$sha.Dispose()}
$output=Join-Path $projectRoot 'Docs/0.45.2'
$protected | Export-Csv -LiteralPath (Join-Path $output 'protected-art-hashes.csv') -NoTypeInformation -Encoding utf8
$domain | Export-Csv -LiteralPath (Join-Path $output 'unchanged-domain-hashes.csv') -NoTypeInformation -Encoding utf8
"Protected files: $($protected.Count); changed: $(@($protected | Where-Object {-not $_.Unchanged}).Count)"
"Domain/test files: $($domain.Count); changed: $(@($domain | Where-Object {-not $_.Unchanged}).Count)"
