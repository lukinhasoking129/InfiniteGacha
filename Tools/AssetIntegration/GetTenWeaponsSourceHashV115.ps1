param()
$ErrorActionPreference='Stop'
function Hash-TaskText([string]$Text){
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($Text)))
}
# Same ordered text contract as V056DomainChecks.SourceHash; no mutation.
$taskText=[Text.StringBuilder]::new()
foreach($taskFolder in @('Assets/Scripts','Assets/Resources','Assets/Data','Assets/Editor/EconomyRobustness')){
    [string[]]$taskFiles=[IO.Directory]::GetFiles($taskFolder,'*',[IO.SearchOption]::AllDirectories)
    [Array]::Sort($taskFiles,[StringComparer]::Ordinal)
    foreach($taskFile in $taskFiles){
        if($taskFile.EndsWith('.cs',[StringComparison]::Ordinal) -or $taskFile.EndsWith('.json',[StringComparison]::Ordinal) -or $taskFile.EndsWith('.asset',[StringComparison]::Ordinal)){
            [void]$taskText.Append($taskFile.Replace('\','/')).Append((Hash-TaskText ([IO.File]::ReadAllText($taskFile))))
        }
    }
}
Hash-TaskText $taskText.ToString()
