# v0.45.3 — Checkpoint e política do repositório

## Mudanças

- A v0.45.2 foi registrada em commit e tag locais recuperáveis antes desta etapa.
- `.gitignore` passou a excluir arquivos gerados, ZIPs de versões e a fonte
  privada de mecânicas; `.gitattributes` usa Git LFS para Blender, FBX e imagens.
- Projetos da IDE e `UserSettings` saíram do índice sem exclusão dos arquivos
  locais. Política de branches, checkpoints e recuperação documentada.
- `Tools/VerifyRepository.ps1` verifica tag, filtros LFS, integridade e higiene.
- Relatórios de validação e build passam a usar o diretório da versão atual.

## Arquivos alterados

`.gitignore`, `.gitattributes`, `README.md`, `Docs/RepositoryPolicy.md`,
`Docs/Decisions.md`, `Docs/0.45.3/*`, `Tools/VerifyRepository.ps1`,
`Tools/ValidateVisualSlice.ps1`, `Tools/MeasureGameplay.ps1`,
`Tools/PackageVisualSlice.ps1`, `Assets/Scripts/GachaUI.cs`,
`Assets/Scripts/GameplayPerformanceProbe.cs`,
`Assets/Editor/InfiniteGachaBuild.cs`, `V0452DomainChecks.cs`,
`V0452EquipmentChecks.cs`, `Assets/Editor/V0453RepositoryChecks.cs` e
`ProjectSettings/ProjectSettings.asset`.
Sete arquivos gerados da IDE/UserSettings deixam o índice Git.

## Testes

`Tools/VerifyRepository.ps1` passou: tag, 195 binários em LFS, exclusões de
arquivos gerados/privados e hash do ZIP v0.45.2. `git lfs fsck` passou.
As 23 execuções Unity passaram, incluindo a nova verificação V0453 do
repositório e 697 verificações históricas de
domínio, testes Play Mode e 60 trocas de equipamentos. A build Windows
v0.45.3 terminou com **0 erros e 0 avisos**. Save e backup reais conservaram
seus hashes. Capturas de base e combate da v0.45.3 foram geradas e inspecionadas.
O executável Windows final terminou o smoke sem erro, com três retornos ao
Nexus, cinco capturas e save 41. Os hashes do save real continuaram iguais.
Os ZIPs iniciais v0.45.3 foram preservados; a revisão final usa sufixo `-r1`
por incluir a verificação Unity acrescentada depois da primeira compactação.
Os dois ZIPs finais `-r1` passaram na conferência de conteúdo e SHA256 por
entrada; os hashes estão em `Docs/0.45.3/TESTES.md`.
Evidências e ressalvas: `Docs/0.45.3/TESTES.md` e `CHECKLIST.md`.

## Limitações conhecidas

O checkpoint está apenas no Git local e no ZIP local. Publicar em outra máquina
exige enviar a branch, a tag e os objetos LFS para um repositório autorizado.
Não há mudança de desempenho ou mecânica nesta versão; os limites visuais e de
FPS da v0.45.2 continuam descritos em `Docs/0.45.2/PERFORMANCE.md`.
O smoke final no Intel UHD não demonstrou 60 FPS: mediana de 28,73 ms no
Nexus e 73,15 ms no primeiro cenário de combate com 10 heróis contra 20
inimigos. É uma composição offscreen, não FPS apresentado na tela.
