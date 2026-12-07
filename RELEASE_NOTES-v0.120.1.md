# 0.120.1 — GAME-FEEL04: refinamento de leitura

22/10/2026. Branch `feat/gamefeel-04-health-refinement`. Formato do save46 intacto.
Entrega [parcial], a pedido do dono, sem repetir a carga interrompida. Resultados
e pendências em [Docs/0.120.1/REVIEW.md](Docs/0.120.1/REVIEW.md).

## Mudanças

- MP/energia desenhados pela fração oficial, sem falso preenchimento causado por
  `Image.Filled` sem sprite. Recursos secundários não sugerem vida em incapacitação/morte.
- Trilhos de HP mais legíveis; perda recente com hachura ancorada ao trilho,
  convergência exponencial limitada e resets oficiais preservados.
- HP no painel de alvo existente; sinais de estado do grupo por texto/forma.
- Números vinculados ao destinatário, posições locais estáveis, prioridade contextual,
  ritmo por importância e rótulos localizados. Um material UI compartilhado de contorno,
  sem tocar materiais dos personagens. Sem agrupamento nem números fundidos.
- Resposta discreta no botão da ordem/formação após aceite/recusa oficial.
- Atualização espacial dos números após a atualização da arena; sem alterar relógio,
  animações, dano, velocidade, pausa ou RNG.

## Arquivos de implementação

Novos:

- `Assets/Scripts/CombatPresentation/CombatResourceReadout.cs`
- `Assets/Scripts/CombatPresentation/CombatNumberReadability.cs`
- `Assets/Scripts/CombatPresentation/CombatCommandCue.cs`
- `Assets/Scripts/ExpeditionArenaView.NumberAnchors.cs`
- `Assets/Scripts/CombatHudView.Readability.cs`

Alterados:

- `Assets/Scripts/CombatPresentation/CombatHealthLossState.cs`
- `Assets/Scripts/CombatPresentation/CombatHealthLossGraphic.cs`
- `Assets/Scripts/CombatPresentation/CombatHealthReadout.cs`
- `Assets/Scripts/CombatPresentation/CombatPresentationController.cs`
- `Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs`
- `Assets/Scripts/CombatPresentation/CombatPresentationController.NumberLayout.cs`
- `Assets/Scripts/CombatPresentation/CombatPresentationController.Events.cs`
- `Assets/Scripts/CombatPresentation/CombatPresentationController.Observer.cs`
- `Assets/Scripts/CombatHudView.cs`, `.Layout.cs`, `.Health.cs`
- `Assets/Scripts/ExpeditionArenaView.cs` (alterações cirúrgicas)
- `Assets/Resources/Localization/pt-BR.json`, `en.json`
- `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset` (versão)

Testes/ferramentas/documentação:

- Novos `Assets/Editor/V1201DomainChecks.cs`, `V1201PlayModeChecks.cs`
- `Assets/Editor/V120PlayModeChecks.cs`, `.Validation.cs`: conexão condicional aos
  checks aditivos atuais; expectativas antigas não removidas.
- Novo `Tools/GameFeel/AuditHealthV1201.ps1`
- `Tools/GameFeel/EncodeHealthV120.py`: títulos da comparação pela versão de origem.
- `Docs/0.120.1/**`, `Docs/Decisions.md`, `README.md` e estas notas; metas Unity
  acompanhantes geradas pelo editor. Não recuperar documentos históricos removidos.

## Testes, limites e preservação

Consultar resultados concluídos, métricas e ressalvas no relatório da versão.
O último ajuste espacial dos números, seu rerun e vídeo atualizado permanecem
pendentes. Primeira rodada:120 asserts novos+505núcleo+regressões, PC218+23aditivos;
contagens sobrepostas, anteriores ao último ajuste. A compilação gerenciada passou;
última carga Unity interrompida pela guarda em81%commit. Nenhum Player build.
Auditoria:3354 hashes,15 edições explícitas,3339 iguais,0 inesperadas. Pseudo150
mostra legenda de habilidade espremida e não está integralmente aprovado.
Evidência gráfica é da Unity real com fatos controlados, não certificação de um
combate livre, qualidade AAA ou desempenho de aparelho. Não há nova regra, dano
residual, limite crítico inventado, RNG de campanha ou formato de save.

Suíte histórica integral/goldens/build permanecem pendentes por dependências
removidas e gate de economia. Sem contornar o gate nem gerar novos goldens.
Traduções EN automáticas aguardam revisão humana. Em congestionamento extremo,
números podem ser suprimidos: o HP oficial e os estados permanecem visíveis.
