# v0.71.0 — Gemas alcançáveis e teto de produção

Balanceamento integrado e regressão headless aprovada. Build Windows final
gerado com 0 erros e dois avisos de sondas sem GPU.
Gate de zero avisos/aceite visual pendentes: gráficos suspensos. Save em 46.

## Mudanças

- Bases de gemas maiores na Torre, diária 24, semanal 84, contrato
  `18 + min(12, andar/5)`, farm 2/ciclo sujeito ao bucket diário. Feitos de
  conta Primeira Chama/Trilha Aberta/Cartógrafo pagam 15/25/40 no novo
  desbloqueio. Preços, taxas, garantia e ouro não mudam.
- P21 executado antes/depois, mais cenário de renda de 28 sessões hipotéticas
  de 40 minutos. Primeira Avançada no andar 8: 25 → 8 dias; no 26: 22 → 7.
  Premissas/reserva/fontes/risco de farm em `Docs/Economy/GEMAS.md`.
- Teto por instalação/nv./ofício/modo/dificuldade, com limites adicionais por
  aptidão/material. Aplicado a equipamento, poções, bolsas, qualidade de
  refeições e ascensão de rank. Forja nv.1 sem trabalhador Ultra Inferno
  perfeito chega no máximo a D. Sufixo +/++ não ultrapassa o teto.
- Preview informa o teto antes do gasto; modos reais são revalidados pela
  transação, impedindo um pedido automático de usar teto manual.
- Trabalhador conta só na sua instalação/ofício e presente. Trabalhador em
  missão mantém designação, mas não melhora a produção enquanto ausente.
- Nenhum item existente rebaixado. Receitas fixas de pedras, manutenção e
  melhoria + mantidas. Cozinha/Reforço sem manual marcados indisponíveis.
- Validador JSON no build; matriz CSV expandida em 1.400 combinações. Projeção
  P23 reutiliza P21 e não sobrescreve GEMAS.md autoral.

## Arquivos criados

- `Assets/Scripts/{ProductionRankRules,GemIncomeRules}.cs` e `.meta`.
- `Assets/Resources/Content/v1/{production-limits,gem-income}.json` e `.meta`.
- `Assets/Resources/Localization/Production/{pt-BR,en}.json` e metadados.
- `Assets/Editor/{V071DomainChecks,V071ContentValidation}.cs`,
  `Assets/Editor/EconomyRobustness/GemIncomeSimulation.cs` e metadados.
- `Tools/ValidateEconomyProduction.ps1`, `Docs/0.71.0/` (baseline, testes,
  matriz, golden, checklist, logs), `Docs/Balance/PRODUCAO-v0.71.0.md`;
  `Docs/Economy/v0.70.0/` (baseline) e `v0.71.0/` (candidato).

## Arquivos modificados

- `Assets/Scripts/{CampaignRules,EquipmentCraftingRules,EquipmentGachaRules,
  CargoItemRules,MagicFacilityRules,NexusEconomyRules,GachaUI}.cs`;
  `Dungeons/DailyFarmRules.cs`, `Settlement/DormitoryRules.cs`,
  `Feats/{FeatRules,HeroFeatsPanel}.cs`, `Localization/GameText.cs`.
- `Assets/Resources/Content/v1/{balance,dungeons}.json`;
  `Assets/Editor/EconomyRobustness/V056DomainChecks.cs`,
  `V061DomainChecks.cs` e `.Playability.cs` (asserts usam bucket/curva dos dados),
  `GachaDomainChecks.cs` (Super Sucesso respeita teto e efeito por rank),
  `V0463DomainChecks.cs` (expectativa de dez gemas na nova curva),
  `V068DomainChecks.cs` (fixture inicializa equipes e compara progresso),
  `V070DomainChecks.cs` (clone ocioso preserva missão nula),
  `InfiniteGachaBuild.cs` (registro do build v071), `SummonEconomyProjection.cs`.
- `.meta` incompletos da v070 normalizados pelo importador com GUID mantido
  (lista exata no diff); `ProjectSettings/ProjectSettings.asset` só versão.
- `Tools/SimulateSummonEconomy.ps1`, `README.md`, `Docs/Decisions.md`,
  `Docs/Economy/GEMAS.md`, `Docs/Localization/REVIEW.csv`,
  `Docs/Visual-v044/CHECKLIST.md` e esta nota.

## Testes e limites

Baseline P21 57.349; candidato no registro revisado 57.551; V071 final 5.384;
cenário isolado 203. Histórico econômico não sobrescrito. Mudança de golden
econômico é intencional: aumentam recompensas/qualidade futura, não a simulação
de combate. Timing, resultados de gacha, equipes e fuzz de save mantidos.
Regressão original de 505, suites V0452/P02/conteúdo/localização/mobile/som/
feitos/morte/pesquisa/dungeons e bots FTUE passaram. P21 comparado: 57.552 checks.
Build final gerado, 0 erros, dois avisos de iluminação sem GPU: critério de
zero avisos ainda **não** cumprido. Não alteramos/suprimimos a iluminação para
mascarar isso. Resultado final, logs e cinco passos em `Docs/0.71.0/CHECKLIST.md`.
Índice final: 42 entry points aprovados; build parcial (gate retornou 1 pelos
warnings). Manifesto de todos os arquivos no commit em `Docs/0.71.0/FILES.txt`.

O bot P21 ainda não passa do 10 sob sua política; não demonstra campanha
completa 1–100. Softlocks antigos permanecem registrados. A projeção não
mede playtime de pessoas nem dá garantia contra farm intenso. Relógio de
contrato é de campanha; buckets de dungeons são UTC. Feitos já desbloqueados
não recebem gemas retroativas. Capturas/PlayMode gráfico e dispositivo mobile
pendentes; iOS [não validado em dispositivo]. EN aguarda revisão humana.

Como testar em cinco passos: `Docs/0.71.0/CHECKLIST.md`.
