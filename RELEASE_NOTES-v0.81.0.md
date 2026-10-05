# v0.81.0 — Ouro sem teto

## Mudanças

- Coleta recolhe todo o ouro do depósito, sem limite global ou por prédio.
- Login, Agenda, eventos e Códice não limitam/bloqueiam ouro por armazenamento.
- Saldo sem denominador ou alerta/link de capacidade; painel antigo passa a
  tratar somente de materiais. Arsenal/Oficina mantêm benefícios de materiais.
- Capacidade de ouro removida do catálogo/balanceamento e validador; preços,
  taxas, renda passiva (não criada), save 46 e arte protegida preservados.
- Guarda numérica int32 recusa overflow sem consumir depósito/recompensa.

## Arquivos e testes

NexusEconomyRules, ReturnRules, NexusBuildingCatalog, ContentCatalogDocuments,
NexusBaseRules, GachaUI e ResourceCapacity, NexusNavigationUI.ResourceCapacity;
buildings/balance/localização PT/EN, versão ProjectSettings.
Testes legados V0463/V046Validation/V047/V070/V076 ajustados à regra pedida;
novos V081DomainChecks/V081EconomyChecks/V081PlayModeChecks e runner
ValidateUncappedGold.ps1. CheckItemsData atualizado, sem apagar cobertura.

Domínio 204, dados 206, comparação econômica 5.934 e PlayMode sem GPU 17
passaram. 67 métodos headless (64 históricos + 3 novos), incluindo Gacha
PASS 505 e P02 golden/replays preservados. P21/P29 PASS 57.552, sem novos
alertas no modelo existente; CSVs de progressão/gemas/softlocks idênticos.

Três capturas do saldo (720p/1080p/21:9) revisadas, sem denominador. Captura
gráfica e build Windows interrompidos pelo guarda a 81% de commit (limite
80%). Sem PASS gráfico nem build utilizável/certificado. A versão de fonte
está salva, mas o aceite de release Windows permanece pendente de memória
disponível. Logs/falhas preservados em Docs/0.81.0/TESTES.md e HostChecks.

Limites: modelo econômico assume vitórias, não playtest humano. Riscos antigos
de economia/softlock permanecem. EN aguarda revisão; mobile não validado em
dispositivo. Não retomamos benchmark gráfico global/sessão longa.
