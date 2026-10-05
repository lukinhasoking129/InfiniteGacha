# Arquivos da v0.87.0

## Produção

- Assets/Scripts/MissionReturnSummary.cs — recibo serializável, snapshot/diff e reconhecimento.
- Assets/Scripts/MissionReturnSummaryView.cs — modal adaptativo de recompensas/desenvolvimento.
- Assets/Scripts/MissionRewardIcon.cs — ícones vetoriais originais.
- Assets/Scripts/ExpeditionController.MissionReturn.cs — fila, abertura e retorno ao Nexus.
- Assets/Scripts/CampaignRules.cs — capturar/completar recibo no assentamento existente.
- Assets/Scripts/Dungeons/ExplorationDelegationRules.cs — retorno delegado/offline e carteira devolvida.
- Assets/Scripts/GameSaveData.cs — fila aditiva opcional; formato 46 mantido.
- Assets/Scripts/ExpeditionController.cs — criação do modal e hook no retorno.
- Assets/Scripts/NexusCompanionUI.cs — bloquear input do mundo enquanto o resumo estiver aberto.
- Assets/Scripts/Onboarding/FtueController.cs — resumo antes da próxima lição/fim da DEMO.
- Assets/Scripts/Worlds/WorldDialogueController.cs e .UI.cs — cenas esperam o resumo.
- Assets/Scripts/AnimeUiPolish.cs — respeitar o tema próprio do resumo.
- Assets/Scripts/Localization/GameText.cs — carregar o catálogo de mensagens do resumo.
- Assets/Scripts/GachaUI.cs — versão 0.87.0.
- ProjectSettings/ProjectSettings.asset — versão do executável 0.87.0, alinhada à UI.
- Assets/Resources/Localization/MissionReturn/{pt-BR,en}.json — 26 chaves por idioma.
- Metadados .meta dos arquivos/pasta novos, sem referências de arte alteradas.

## Verificação e documentação

- Assets/Editor/V087DomainChecks.cs.
- Assets/Editor/V087PlayModeChecks.cs e .Captures.cs.
- Assets/Editor/V054PlayModeChecks.cs — bot agora confirma o novo resumo antes de continuar o FTUE.
- Assets/Editor/V077PlayModeChecks.Flow.cs — bot do prólogo confirma o resumo pelo botão real.
- Assets/Editor/V074DomainChecks.cs — preservar a coorte efetivamente salva, não presumir que a campanha atual ainda é da v0.74.
- Assets/Editor/V075DomainChecks.cs — mesma correção de premissa para versões de coerência da invocação.
- Assets/Editor/V082PlayModeChecks.cs — confirmar o recibo antes de visitar o Salão no bot.
- Assets/Editor/V085DomainChecks.cs — exercer OnDisable explicitamente em EditMode.
- Assets/Editor/V086DomainChecks.cs — ordem da fixture de conta nova igual à produção; diagnóstico de falha detalhado.
- Assets/Editor/V086PlayModeChecks.cs — diagnóstico de briefing identifica seed/versão/textos.
- Tools/ValidateMissionSummary.ps1 — runner guardado, domínio/PlayMode/golden/regressão/build/capturas.
- README.md, RELEASE_NOTES-v0.87.0.md, Docs/Decisions.md.
- Docs/Localization/REVIEW.csv — tradução EN pendente de revisão humana.
- Docs/Visual-v044/CHECKLIST.md — adendo desta versão.
- Docs/0.87.0/{CHECKLIST,TESTES,FILES,PRESERVACAO}.md e REVIEW.html.
- Docs/0.87.0/Captures/ — 20 capturas solicitadas.
- Docs/0.87.0/HostChecks/, Regression-*/ e resultados resumidos — evidências das execuções.
- Docs/0.87.0/REGRESSAO.md, regression-final.json e build-result.txt — resultados finais consolidados.
- Docs/Economy/v0.87.0/ — relatórios P21 gerados pelo gate existente, sem mudar balanceamento.

Não incluídos: saves pessoais, arte protegida, pacotes, InputManager do dono,
remoções de release notes antigas e resultados históricos preexistentes.
