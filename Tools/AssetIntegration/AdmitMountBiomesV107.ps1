param()
$ErrorActionPreference='Stop'
$sourceRoot='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.107.0'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$cli='C:/Users/Usuario/AppData/Local/GameDevelopmentStudio/cli/game-dev.cmd'
$output=Join-Path $sourceRoot 'Packages/Admit'
if(Test-Path -LiteralPath $output){throw 'Não sobrescrever recibos de admissão.'}
$summary=Get-Content -LiteralPath (Join-Path $sourceRoot 'Packages/Build/summary.json') -Raw|ConvertFrom-Json
if(@($summary).Count -ne 8){throw 'Oito pacotes verificados são necessários.'}
New-Item -ItemType Directory -Path $output|Out-Null
$previousFlag=$env:GAME_DEV_MCP_ALLOW_PROJECT_WRITE
try{
    $env:GAME_DEV_MCP_ALLOW_PROJECT_WRITE='1'
    foreach($asset in $summary){
        $name=$asset.Name
        if(@($asset.Plan.blockers).Count -or -not $asset.Plan.evidence.packageHashesVerified){throw 'Não admitir plano com bloqueio.'}
        $verified=& $cli package verify $asset.Package --output-dir "$sourceRoot/Workspace" --json
        if($LASTEXITCODE -ne 0){throw 'Pacote mudou antes da admissão.'}
        $verified|Set-Content -LiteralPath (Join-Path $output ($name+'-source-verify.json')) -Encoding utf8NoBOM
        $admitted=& $cli vendor admit $asset.Package --project $projectRoot --destination "Vendor/MeshyBiomesV107/$name" --output-dir "$sourceRoot/Workspace" --confirm --json
        if($LASTEXITCODE -ne 0){throw "Admissão falhou: $name"}
        $admitted|Set-Content -LiteralPath (Join-Path $output ($name+'-result.json')) -Encoding utf8NoBOM
        $copied=& $cli package verify "$projectRoot/Vendor/MeshyBiomesV107/$name" --output-dir "$sourceRoot/Workspace" --json
        if($LASTEXITCODE -ne 0){throw 'Pacote copiado divergiu.'}
        $copied|Set-Content -LiteralPath (Join-Path $output ($name+'-copied-verify.json')) -Encoding utf8NoBOM
        Write-Output "$name admitted; copied hash roster verified."
    }
}finally{$env:GAME_DEV_MCP_ALLOW_PROJECT_WRITE=$previousFlag}
