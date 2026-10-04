# v0.76.0 — Agenda offline e motivos de retorno

Data: 04/10/2026. Branch feat/offline-return-loop. Checkpoint anterior:
checkpoint-pre-v076-offline-return (a47a08e). Save externo continua 46.

## Mudanças

- Agenda com duas missões diárias e duas semanais após tutorial/andar 5,
  sorteio worldSeed+data UTC, semana na segunda, sequência de visitas.
- Metas de curto prazo no Nexus: especial, construção disponível e avanço.
- Códice amplia o journal existente com monstros/andares/feitos e cinco
  marcos únicos, mantendo descoberta de heróis/materiais/equipamentos.
- Framework JSON versionado de evento de arco; exemplo original entre
  andares 5–10, três vitórias, recompensa única de suprimentos.
- Telemetria opt-in local com exportador CSV: FTUE, progresso, morte por
  andar, gemas gastas; sem nomes, IDs pessoais, rede ou moeda paga real.
- Contrato diário existente renova por UTC nas contas migradas, em vez de
  dia avançado por Descansar. Não muda resultado do combate/replays.
- Calibração consome CSVs P21: +100 gemas/28 visitas no teto recorrente,
  3,43–4,89% sobre os cenários publicados. Sem recalibrar curvas existentes.

## Arquivos

Novos scripts em Assets/Scripts/Retention: ReturnData, ReturnRules,
ReturnCodex, ReturnGoals, ReturnHubUI (+Pages) e LocalReturnTelemetry.
Editor: V076DomainChecks, V076PlayModeChecks (+Capture), V076ContentValidation.
Dados: Resources/Content/v1/return-loop.json e Localization/ReturnLoop PT/EN.
Runners: Tools/ValidateReturnLoop.ps1 e Tools/ProjectReturnBudget.ps1.

Integrações cirúrgicas: CampaignRules, DailyMissionRules, DungeonActivityRules,
TowerChallengeCampaign, GameSaveData/Service, GameEventBus, CurrencyManager,
CombatShopRules, NexusBaseRules, NexusRules, NexusResearchRules, FtueRules,
GachaUI, GameText, NexusExpeditionUI, NexusNavigationUI, NexusCompanionUI.
ProjectSettings.bundleVersion, README, Decisions, auditoria, checklist visual
e registro de traduções atualizados. Manifest completo: Docs/0.76.0/FILES.md.
Nenhum arquivo gráfico protegido, pacote ou asset de terceiros alterado.

## Testes

Domínio PASS 91, PlayMode headless PASS 27, gráfico PASS 1.796; 40 capturas
em cinco resoluções/idiomas. Rotação/login/eventos/exportação/migração/RNG.
51 métodos de teste distintos aprovados; P21 PASS 57.552, goldens iguais.
Build Windows 0 erros/0 avisos; save/backup pessoais intactos. Estado final em
Docs/0.76.0/TESTES.md e CHECKLIST.md. Galeria Docs/0.76.0/REVIEW.html.

## Limitações conhecidas

Offline não impede avançar arbitrariamente o relógio/editar save. Metas não
recolhidas expiram na renovação, informado na tela. Descobertas históricas
não registradas não são inventadas. Catálogo de metas inicial pequeno, com
framework expansível por dados; não há nova dungeon de combate semanal.
Ledger limitado às últimas 2.000 linhas, sem histórico pré-consentimento.
CSV no sandbox, sem compartilhamento móvel nativo. EN revisão humana
pendente; textos legados do journal preservados. Android/iOS [não validado
em dispositivo], capturas em Windows não certificam hardware/OS. FPS,
temperatura, soak e retenção humana não medidos nesta versão.

Como testar em cinco passos: Docs/0.76.0/CHECKLIST.md.
