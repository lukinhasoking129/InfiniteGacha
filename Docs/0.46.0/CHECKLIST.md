# v0.46.0 — catálogos de conteúdo

- [validado] Checkpoint `checkpoint/v0.45.4-before-content` e branch `feat/content-catalogs` anteriores às quatro fases.
- [validado] Fase 1: construções e receitas de combinação em JSON; construção `route-observatory` e receita `healing_pain` adicionadas somente por dados, com custo, posição, produção, save, assimilação e efeito passivo verificados em `V0460DomainChecks`.
- [validado] Fase 2: materiais, nomes/taxonomia de armas e armaduras e gramática de nomes de classe em JSON; `V0461DomainChecks` e domínio legado.
- [validado] Fase 3: biomas, objetivos existentes, arcos, andares especiais e textos associados em JSON; `V0462DomainChecks`.
- [validado] Fase 4: faixas de raridade, custos centrais, economia e curva de EXP em JSON; `V0463DomainChecks`.
- [validado] O golden master de cinco andares e seus replays foi idêntico antes e depois de cada fase. Nenhuma versão do save foi incrementada; edifícios legados sem `contentId` continuam resolvidos pelo enum persistido.
- [validado] Esquema JSON v1 e validador de Editor com IDs, referências, faixas e probabilidades; um build de teste com tabela somando 99/100 falhou com 3 erros e 0 bytes. O JSON foi restaurado, e o build final passou com 0 erros/0 avisos. Editor: **Infinite Gacha > Catálogos de conteúdo**.
- [parcial] Chaves de localização preparadas para P17/P18; resolução de idioma/WorldBranding ainda não existe.
- [parcial] Somente edifícios genéricos e habilidades compatíveis com efeitos existentes são criáveis exclusivamente por dados. Tipos de objetivo e efeitos inéditos permanecem em código; ver `HARDCODED_REPORT.md`.
- [pendente] Certificação iOS/Android e performance dos catálogos em dispositivo. JSON é empacotado como `TextAsset` de leitura apenas via `Resources.Load`, sem acesso por caminho `StreamingAssets`.
- [validado] Play Mode isolado colocou o Observatório no Nexus 3D e exibiu a habilidade combinada no inventário; o bônus de defesa também foi verificado. Capturas reais em `Captures/`.
- [parcial] O Observatório usa a silhueta genérica existente para construções personalizadas; arte específica não foi produzida nesta tarefa.
- [parcial] Alterações futuras de `balance.json` ou regras podem alterar replays gravados sob catálogos anteriores. Esta versão preserva os hashes existentes; fixação de catálogo por replay ainda não existe.

Resultados completos de suíte/build e capturas constam em `TESTES.md`. O save real não foi alterado durante a validação.
