# v0.100.2 — refinamento do REMAKE09

## Implementado

- Dock centralizado com largura limitada no PC, células medidas pelo nome
  e adaptação ao espaço/toque. Atalhos personalizados mantidos; todos os
  destinos continuam em Mais. Nenhuma nova rota ou troca de equipe implícita.
- Ícone/rótulo centralizados juntos, com margem para escalas fracionárias.
  Estado ativo por marcador/fundo, removendo o ponto redundante.
- Cabeçalho alinhado por regiões, alturas medidas, duas linhas quando
  necessário e rótulo próprio de Ajustes, sem quebra de linha herdada.
- Reflow do cabeçalho também com modal aberto. Menu completo explica Equipes
  como gestão de grupos, funções e liderança. Fechar não ocupa meia linha.
- Objetivo da Base em título/andar/ação. Construir primeiro; ferramentas
  de câmera/observação secundárias. Correção da expansão do botão do toast.
- Componentes event-driven: nenhum novo Update/scanner de hierarquia,
  preview3D, câmera ou RenderTexture persistente da navegação.

## Validação

- 2.041 checks leves de preferências/fonte/localização;30 chaves PT/EN.
- 1.010 asserções modeladas do layout/safe area da correção anterior.
- 10.657 asserções executam o C# de geometria, sem Unity.
- Runner gráfico V1002PlayModeChecks passou11.010 asserções (a maioria
  repete a geometria; não são11.010 fluxos independentes). Capturas reais
  nas oito páginas em1366×768/1920×1080; Base em1280×720,1440p,4K,21:9 e
  proporções de celular/tablet; EN/pseudo com fonte150%; rota Equipes por toque.
- GachaDomainChecks passou505 verificações nativas.
- Compilação gerenciada inicial runtime/Editor sem erros/avisos. Unity
  compilou a revisão na execução gráfica e no build final.
- Golden master sem regravação aprovado: 5 andares e replays,
  10 entradas e 188 golpes observados; saída 0 em
  HostChecks/20261009-181856-V0454GoldenMasterChecks-RunBatch.

Dois testes intermediários detectaram corte em Ajustes durante captura
de modal: atualização do status e margem de arredondamento corrigidas.
Falhas preservadas em HostChecks/*/assertions.txt; execução aprovada
em HostChecks/20261009-173448-V1002PlayModeChecks-RunBatch.

Reteste FINAL passou também, após ajustes de largura da linha Fechar:
HostChecks/20261009-174048-V1002PlayModeChecks-RunBatch; capturas finais
em Captures/20261009-204106. Aviso de descanso da Base ainda merece revisão
visual dedicada de altura/dispensa; não declarar todo o HUD certificado.

Simulação oficial de economia/robustez aprovada:57.551 checks em103,275s,
Docs/Economy/v0.100.2/result.json. O build inicial foi barrado pela ausência
desse relatório; não se desativou a trava. Resultado do build final no checklist.

Build Windows FINAL aprovado:0 erros,0 avisos,321.228.255 bytes; saída0,
HostChecks/20261009-181447-InfiniteGachaBuild-BuildWindowsBatch.
Executável: Builds/InfiniteGacha-v0.100.2-Windows/InfiniteGacha.exe.

## Arquivos desta revisão

Novos: NexusNavigationLayoutRules, NexusNavigationButtonContent,
NexusBaseHudView.NavigationPolish; V1002DomainChecks, V1002PlayModeChecks,
V1002Capture e metas; Tools/TestNavigationPolishSource.ps1; Docs/0.100.2.

Integrações: NexusGlobalNavigationView e Layout/Menu; NexusHudGlyph;
NexusBaseHudView e Layout/Shared; NexusHudProjection (extração da consulta
de próximo andar especial sem mudar a regra); NavigationRemake PT/EN;
GachaUI.UiVersion, ProjectSettings.bundleVersion; README/Decisions e
checklist visual. Alterações anteriores de terceiros preservadas.

## Limites

Antes é a captura do usuário; depois usa save isolado. Não é comparação
controlada de cenário/desempenho. Ainda faltam toda a suíte histórica,
FTUE completo desta revisão, duração/memória/GC com baseline comparável,
fonte80% e validação nativa Android/iOS. Não houve alteração de combate,
arte protegida, RNG, gameplay, pacotes ou formato de save. A campanha pessoal
permaneceu com hash3B123182D56F990304AD785A8EE8E4F2ECD74A7F6C86EDE6979D58CBC1EF8AF0
entre início e fim da execução dos testes isolados observados.

Branch feat/remake09-navigation-polish. Checklist, comparação, referências
e cinco passos em Docs/0.100.2. Não declarar certificação integral do jogo.
