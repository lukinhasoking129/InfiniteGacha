# Evidências da v0.45.3

## Estado inicial e checkpoint

Antes desta tarefa, a `main` apontava para um commit antigo com 177 arquivos
rastreados, e a árvore local tinha 164 entradas modificadas e 201 não
rastreadas. A branch `feat/repositorio-checkpoints` foi criada sem descartar
essas alterações. O commit `ee1d38963228a61bfd45b7ff76603d2d3f4d6047`
registrou 646 caminhos do projeto; a tag anotada
`checkpoint/v0.45.2-before-repo-policy` aponta para ele.

Um `.git/index.lock` vazio datado de 15/09/2026 impedia o registro. Não havia
processo `git.exe` ativo, o índice principal permaneceu legível e o arquivo
de bloqueio antigo foi removido pelo caminho exato. Nenhum conteúdo do jogo
foi apagado nessa ação.

## Repositório e arquivos locais

- `Tools/VerifyRepository.ps1`: tag resolve para o commit esperado, 804
  arquivos rastreados no checkpoint e 797 após a limpeza do índice;
  195 binários cobertos por LFS,
  `git lfs fsck` íntegro e ZIP da v0.45.2 com SHA256 preservado.
- Sete arquivos gerados de IDE e `UserSettings` saíram apenas do índice.
  A existência física de todos os sete foi verificada após `git rm --cached`.
- `Library`, `Temp`, `Logs`, `Builds`, `obj`, saves, ZIPs e o documento de
  mecânicas não constam da lista de arquivos rastreados.
- `git fsck --no-reflogs --connectivity-only` terminou com código 0. Relatou
  objetos antigos inalcançáveis e nove objetos temporários em `.git/objects`;
  nenhum foi removido. Isto não indica falha de conectividade dos commits
  usados pelo checkpoint.
- Save real: SHA256
  `0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4`.
  Backup real: SHA256
  `9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24`.
  Conferidos novamente após a suíte, a build e o smoke do executável: hashes
  idênticos aos anteriores.

## Unity e entrega

`suite-results.json` registra **23 execuções, 0 falhas**, incluindo
`V0453RepositoryChecks.RunBatch` (ignore/LFS, versão e save 41). O agregado em
`domain-checks.txt` passou nas 697 verificações históricas de domínio e nos
contratos de apresentação, RNG e migração do save. `equipment-stability.txt`
confirma 60 trocas de armas visíveis, 12 invalidações corretas do cache de
construções e retorno ao Nexus. `build-result.txt` registra a build Windows
v0.45.3 com **0 erros e 0 avisos**. Não houve alteração de gameplay.

As capturas `Editor-optimized-nexus-12.png` e
`Editor-optimized-combat-10-vs-20-cycle-1.png` foram produzidas pelo runner da
própria v0.45.3 e inspecionadas. Confirmam que base, chão, personagens e HUD
renderizam. Elas não certificam qualidade visual de lançamento; a sobreposição
de informação no combate grande continua visível.

O formato de save continua 41. O teste de migração executa em memória usando
o save anterior. A v0.45.3 não altera regras, RNG, combate nem conteúdo da base.
Save e backup reais mantiveram os hashes listados acima após a suíte e a build.

O primeiro smoke do executável Windows (`Windows-Smoke/Windows-player-optimized.json`)
terminou sem erro, completou três retornos ao Nexus e continuou no formato
de save 41. Foram produzidas cinco capturas reais do executável. No hardware
de validação Intel UHD, a mediana foi 22,45 ms no Nexus, 33,03 ms no combate
2 contra 4 e 55,10 ms no primeiro combate 10 contra 20. O smoke da build final
(`Windows-Smoke-r1/Windows-player-optimized.json`) também terminou sem erro,
com três retornos, save 41 e cinco capturas. Sua mediana foi 28,73 ms no
Nexus e 73,15 ms no primeiro combate 10 contra 20; resultados variam por
execução. O cenário mede composição offscreen sem sincronização de tela;
não demonstra 60 FPS e não deve ser tratado como certificação de desempenho.
Esta tarefa não alterou o perfil visual nem os custos de renderização.

Os dois primeiros ZIPs v0.45.3 foram gerados antes da inclusão da verificação
V0453 e permanecem imutáveis. A entrega final usará revisão `-r1`, sem
sobrescrever esses snapshots.

## Pacotes finais

`InfiniteGacha-v0.45.3-r1-VisualSlice.zip`: 822 entradas; contém o teste
V0453 e os fontes de arte, sem `Library`, `Temp`, `Logs`, `obj`, `Builds`,
`UserSettings`, save, `.blend1` ou o DOCX privado. Todas as entradas foram
comparadas por SHA256 com os arquivos locais: 0 divergências. SHA256 do ZIP:
`D85FCF7D0CD14BFFB3729E41670AFA6749B583E96815FEED2FC7A52F7D3F13B3`.

`InfiniteGacha-v0.45.3-r1-Windows.zip`: 139 entradas, incluindo o executável.
Todas as entradas foram comparadas por SHA256 com a build: 0 divergências.
SHA256 do ZIP:
`401CB7E69EBB566C9509E28D4499403C983152F1E1DE12DE470EEAE218988753`.

A documentação dentro do ZIP de fontes é o snapshot de antes da verificação
dos próprios ZIPs; por isso sua checklist ainda marca esse único item como
pendente. Esta checklist no repositório registra a conferência concluída.
