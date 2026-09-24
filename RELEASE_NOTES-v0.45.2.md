# v0.45.2 — Desempenho e estabilidade visual

Implementação e validação local entregues. A etapa de desempenho continua
**parcial**: a meta de 60 FPS não foi demonstrada. Consulte
`Docs/0.45.2/PERFORMANCE.md` para todos os cenários, inclusive os que pioraram.

## Mudanças

- Compartilhamento de materiais e combinação espacial de cenários estáticos.
- Menos reconstruções do HUD, buffers reutilizados e consultas sem closures no loop visual.
- Atualização de animação/LOD proporcional ao tamanho na tela, sem reduzir ticks de combate.
- Equipamento modular trocado sem reconstruir o corpo do herói.
- Cache de apresentação das instalações e liberação dos recursos antigos.
- Runner completo de suítes independentes, migração em memória e benchmark do executável.

## Arquivos da implementação

- `Assets/Scripts/ExpeditionArenaView.cs`
- `Assets/Scripts/ProceduralAvatarFactory.cs`
- `Assets/Scripts/NexusWorldView.cs`
- `Assets/Scripts/NexusWorldView.Performance.cs`
- `Assets/Scripts/PresentationPerformance.cs`
- `Assets/Scripts/StaticSceneryBatch.cs`
- `Assets/Scripts/GameplayPerformanceMetrics.cs`
- `Assets/Scripts/GameplayPerformanceProbe.cs`
- `Assets/Scripts/GameplayOffscreenCapture.cs`
- `Assets/Scripts/PerformanceRuntimeChecks.cs`
- `Assets/Scripts/GachaUI.cs` e `ProjectSettings/ProjectSettings.asset` (versão)
- `Assets/Editor/V0452DomainChecks.cs`, `V0452PlayModeChecks.cs`, `V0452EquipmentChecks.cs`, `InfiniteGachaBuild.cs`
- `Assets/Editor/V032DomainChecks.cs`, `V033DomainChecks.cs`, `V036DomainChecks.cs` (fixtures, não regras)
- `Tools/ValidateVisualSlice.ps1`, `MeasureGameplay.ps1`, `WritePerformanceManifest.ps1`,
  `PackageVisualSlice.ps1`, `WriteVisualManifest.ps1`
- `Docs/Requests/v0452-character-performance.md` e documentação/evidências desta versão.

As cenas e o catálogo gráfico não foram substituídos. Arquivos `.meta` são
gerados pela Unity para os novos scripts. Formato de save permanece 41.
Manifesto completo relativo ao ZIP v0.45.1: `Docs/0.45.2/FILE_MANIFEST.csv`.

## Testes e medição

- 697 verificações históricas de domínio e novos contratos passaram. Suítes
  visuais e de gameplay executadas; três fixtures antigas corrigidas e
  justificadas em `Docs/0.45.2/TESTES.md`, com falhas originais preservadas.
- 60 trocas visíveis de arma, seis famílias, corpo modular preservado, retorno
  à base e 12 invalidações do cache de nível/posição/rotação passaram.
- Build Windows: **0 erros e 0 avisos**.
- Executável: 12 residentes, combate 2×4 e dois ciclos 10×20, três retornos,
  cerca de cinco minutos por modo, capturas e relatórios não vazios.
- Combate grande: materiais 885→676 (−23,6%). SetPass e coletas GC menores,
  mas tempo por quadro não melhorou consistentemente em todos os cenários.
- Save e backup preservados; migração em memória manteve recursos, heróis,
  equipamentos, equipes, Torre e 20 registros de replay. O teste histórico de
  replay reproduziu a fixture V043, não cada uma das 20 gravações do jogador.

## Limitações

- Ainda existem muitos módulos inativos por personagem. Alterar o kit depende
  do responsável gráfico; solicitação registrada sem editar os caminhos protegidos.
- Comparação A/B habilita/desabilita os caminhos principais nesta mesma build;
  não equivale a medir o executável histórico v0.45.1 sem instrumentação.
- O alvo interno de base/arena continua 1024×640; interface composta em 1920×1080
  não equivale a renderizar o mundo em 1080p nativo.
- Computador local: i5-10310U / Intel UHD, diferente do hardware-alvo.
- Alocações ainda presentes, GPU time não disponível no player, sessões de
  horas não executadas. HUD carregado no estresse permanece denso.
- Contorno pode variar levemente em peças estáticas combinadas pelo espaço
  de expansão do shader; nenhuma alteração em shaders foi realizada.
- Android físico, 720p/4K/21:9 e hardware-alvo não certificados nesta entrega.

## Como testar em cinco passos

1. Abra `GachaDemo` ou o novo executável; continue seu save normalmente.
2. Na base, selecione construções, abra/feche menus, mova/rotacione/melhore uma instalação.
3. Troque armas e armaduras; confira aparência no Nexus, preview e combate.
4. Entre em missões, gire/aproxime/afaste a câmera e retorne repetidamente à base.
5. Para dados reproduzíveis sem mexer no save, use `Tools/MeasureGameplay.ps1`
   (e `-Reference` para comparação), depois consulte os relatórios e capturas.
