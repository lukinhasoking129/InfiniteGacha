# v0.72.0 — Base viva: ambiente e guia persistente

Implementação em `feat/living-nexus`; checkpoint anterior preservado.
Save schema 46, regras da campanha e arte protegida mantidos. Fechamento
visual/P03 ainda não certificado: testes gráficos suspensos pelo dono.

## Mudanças

- Jardim externo com relevo sutil, solo/pavimento com UV estocástico e macro
  P22, árvores/arbustos/pedras/grama usando as malhas autorais das arenas.
  Circulação/construções ficam planas e livres; lotes por material e cache.
- Cada seção tem muralha completa própria e passagem coerente com a ponte;
  portão principal abre a parede escolhida. Terraços recebem margem visual.
- Residentes preservam rotinas/portas/ofício, com bancos, fila na Cafeteria,
  reação à construção/Praça; enviados em missão/farm não aparecem na base.
- Isel vira acesso persistente a dicas de contexto e ao Códice, com marcos de
  construção/nível/primeira morte. Notificação de nível da Praça com mudanças.
- “Recolher dica” passa a “Ocultar dica”, uma dica por vez/reabertura via Isel.
- Ajustes acessíveis dentro do jogo, pelo mesmo painel do menu inicial;
  preferências, página anterior e pausa do combate preservadas.
- Textos PT-BR/EN em JSON, revisão humana pendente. Nenhuma dependência nova.

## Arquivos

Novos: `Environment/NexusEnvironmentLayout.cs`, `Environment/NexusSceneryBatch.cs`,
`NexusWorldView.LivingEnvironment.cs`, `NexusWorldView.LivingResidents.cs`,
`NexusLivingContent.cs`, `NexusCompanionUI.cs`, `NexusCompanionLayout.cs`,
`NexusStartupUI.InGame.cs`;
conteúdo `Content/v1/living-nexus.json`, `Localization/LivingNexus/*.json`;
Editor `V072DomainChecks.cs`, `V072PlayModeChecks.cs` e respectivos metadados;
runners `Tools/ValidateLivingNexus.ps1`, `Tools/BenchmarkLivingNexus.ps1`.

Modificados: `NexusWorldView` (principal, Buildings, Residents, Settlement,
EditingCamera, RenderHelpers), `NexusStartupUI`, `ExpeditionController`,
`GachaUI`, `FtueController` e UI, `GameText`, `InfiniteGachaBuild`, versão no
`ProjectSettings.asset`; README, Decisions, checklist e REVIEW. Manifesto
exato após fechamento em `Docs/0.72.0/FILES.txt`.

## Testes e limitações

Baseline compilação/original 505 passou. Domínio v072: 175.380 checks;
PlayMode headless: 85; 42 métodos passaram, incluindo golden P02 em cinco
andares/replays, P21 (57.552) e localização (9.396). Sem alterações nos hashes
históricos. Migração em cópia e SHA-256 do save pessoal/backup preservados.
Windows gerado com zero erros e dois avisos de Ambient/Reflection Probe por
NullGfxDevice; gate zero avisos corretamente reprovado, sem ocultar warnings.
Executável em `Builds/InfiniteGacha-v0.72.0-Windows/InfiniteGacha.exe`.
Evidências completas em `Docs/0.72.0/TESTES.md`; capturas não foram produzidas.
Contagem de geometria/lotação não prova FPS ou draws. Animação final de
sentar/poses sociais solicitada ao responsável da arte, não concluída.

UI integrada não significa disposição/aparência final aprovadas. Android e
iOS [não validado em dispositivo]; sem aparelho/Mac disponíveis. Veja
`Docs/0.72.0/{DIAGNOSTICO,CHECKLIST,PERFORMANCE}.md` para evidências e cinco
passos. Nenhum progresso pessoal ou ZIP/checkpoint anterior sobrescrito.
