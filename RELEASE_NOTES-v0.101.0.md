# v0.101.0 — REMAKE10 / Status e detalhes do personagem

Branch: `feat/remake10-character-details`.

## Implementado

- Uma ficha compartilhada integrada aos pontos de entrada de HeroPreviewPanel.
  Sete seções com navegação direta, scroll próprio e identidade compacta.
- Visão geral, totais oficiais explicados, equipamentos nos quatro slots,
  carga/consumíveis pelos serviços existentes; comparação reutilizada.
- Habilidades com busca sem acentos, categoria direta e detalhes de efeito,
  recurso, recarga, duração e componentes assimilados quando registrados.
- Perfil/aptidões/traços revelados, condições físicas/mentais, exigências,
  relações, feitos permanentes e histórico disponível sem biografia inventada.
- Retrato persistente; preview atual3D explícito, girar/restaurar e liberação.
- Projeções delimitadas evitam normalizações no herói/equipamento vivo.
  Somente leitura, mortos e cópias desconectadas não adquirem comandos.
- Preferências visuais próprias, persistentes fora do save de campanha.
  Layout de toque com seletor de seção, PT-BR/EN/pseudo e fonte ampliada.

Nenhuma alteração de combate, atributos, economia, RNG, regras, dependências
ou formato46. Não editados os caminhos protegidos de gráficos. Dados e
alterações anteriores do checkout foram preservados, sem reset/staging.

## Arquivos desta implementação

Novos runtime: HeroDetailsProjection; HeroDetailsView e partials Sections/
Dialogs; HeroPreviewPanel.Details; NexusNavigationUI.HeroDetails; módulo
Resources/Localization/HeroDetails PT/EN e metas.

Integrações: HeroPreviewPanel, HeroPreviewPanel.Equipment, EquipmentDetailsUI,
NexusNavigationUI.EquipmentConfirm, UiPopupLayer, Localization/GameText, GachaUI.UiVersion,
ProjectSettings.bundleVersion. Não alteradas cenas nem serviços de geração.

Editor: V101BaselineChecks, V101DomainChecks, V101PlayModeChecks; adaptações
de navegação da ficha em V062PlayModeChecks, V070PlayModeChecks e
V085PlayModeChecks.Scenarios, preservando as asserções de domínio/camada.

Infraestrutura: ValidateTeamPreparationRemake permite retomar resultados
completos e o backup original após interrupção; progresso é gravado a cada
método. Não relaxa guardas nem repete cargas interrompidas por segurança.

Documentação: README, Decisions, checklist visual, este release e Docs/0.101.0.

## Evidências finais da ficha

- Antes nativo: quatro estados isolados em Before/20261009-224708.
- Depois: Captures/20261010-013109 (22 imagens); sete seções, detalhe de habilidade,
  3D, somente leitura e apresentação. Overview de720p a4K/21:9 e toque.
- V101 gráfico: PASS1.398; HostChecks/20261009-223046-V101PlayModeChecks-RunBatch.
  Retorno respeita a camada superior e não fecha a origem no mesmo Escape;
  destruir o controlador não deixa modal, câmera ou preview sobrevivente.
- V101 headless: PASS436; HostChecks/20261009-223126-V101PlayModeChecks-RunHeadlessBatch.
- V101 domínio: PASS563, com reidratação do envelope anterior em store isolado.
- Compilação gerenciada runtime/Editor em ManagedCompile/20261009-222253.
- Núcleo505, golden final5 andares/replays e economia57.551 aprovados.
- Suíte histórica:128 métodos,117 PASS/11 FAIL. Inclui reprovações de ajuda,
  Torre, preparação, HUD, resumo de missão e FTUE novo. Não há aprovação integral.
- Afinidade mágica, aparência registrada, autopercepção desbloqueada e campos
  existentes de disciplina/liderança preservados sem nova fórmula.
- Testes intermediários detectaram alvos medidos antes de redimensionamento
  e expansão de pseudo-localização. Corrigidos com reflow por mudança de
  estado e scroll. Logs de falhas preservados, não tratados como aprovação.

Interferência de relógio em igualdade de save foi reproduzida com snapshots;
o runner inicializa o clockHighWaterTicks antes do baseline. Não alterada a
regra de dungeon nem removida a comparação completa. Falhas intermediárias
preservadas. Build Windows: Succeeded,0 erros/0 avisos,321.288.463 bytes;
HostChecks/20261009-223407-InfiniteGachaBuild-BuildWindowsBatch. Executável novo
em Builds/InfiniteGacha-v0.101.0-Windows/InfiniteGacha.exe, sem sobrescrever
releases anteriores. Smoke manual do player pendente. Resultados detalhados
em CHECKLIST.md e VALIDACAO.md. Não há aprovação integral com as11 reprovações.

## Limitações

Referências parcialmente inspecionadas, discriminadas em REFERENCIAS.md.
EN novo exige revisão humana. Não há desempenho percentual com baseline
controlado; memória gerenciada do cenário não equivale a alocação da ficha.
Matriz completa seção×idioma×resolução/fonte ainda não certificada. Toque no
Windows não certifica Android/iOS. Raças/montarias e todas as origens sensíveis
precisam de validação dedicada. Arte existente reutilizada, sem novos assets.

Instruções em cinco passos: Docs/0.101.0/TESTAR.md.
