# v0.78.0 — treino coerente

## Mudanças

- Corrige dois vazamentos: qualquer foco registrava arma; cooperação sorteava
  qualquer skill do herói. Mobilidade agora só prepara AGI/VIT e refina sua
  disciplina física. Guarda pratica apenas escudo e defesa não mágica.
- Uso de armas respeita equipamentos reais, ambas as mãos e taxonomia.
  Sem arma/escudo: orientação antes de gastar suprimentos; arma emprestada
  e arma guardada não são equipamentos de treino.
- Fusões durante treino filtram materiais/resultado e tags por disciplina,
  sem aproveitar descrições ou profissão como prova de domínio. Inclui
  habilidades compostas e suas origens assimiladas.
- Currículo em JSON schema 1 com gate de conteúdo no build. Sem habilidades,
  focos, dependências ou arte novos. Curvas, custos, EXP zero e treino físico
  temporizado preservados. Save 46 sem migração destrutiva/recalcular heróis.

## Arquivos

Fonte principal: `HeroDevelopmentRules`, `NexusTrainingRules`, `CampaignRules`,
`SkillCombinationRules`, `ComposedSkillRules`; novos `TrainingEffectRules`
e `Content/v1/training-effects.json`. PT/EN e revisão humana da tradução;
versão em `GachaUI`/ProjectSettings. Testes V078 e gate Editor; runner
`Tools/ValidateTrainingMapping.ps1`/parametrização de `ValidatePrologueFlow.ps1`.
Manifesto completo em `Docs/0.78.0/FILES.md`.

## Testes e limitações

Novo domínio: PASS 40.935 verificações. Amostra antes/depois e regressão
registradas em `Docs/0.78.0/TESTES.md`; checklist em `CHECKLIST.md` daquela pasta.
Tabela por foco/atributos/família em `Docs/Balance/TREINO.md`.
Goldens não regravados; resultados finais e logs em `Docs/0.78.0/TESTES.md`.
Regressão headless: **60 métodos aprovados**, Gacha PASS 505, P21 PASS 57.552,
hash determinístico inalterado. Todos os testes antigos de treino/calibração
passaram sem alterar asserts; save pessoal/backup intactos. Build Windows
**Succeeded, 0 erros / 0 avisos**, em `Builds/InfiniteGacha-v0.78.0-Windows`.
Sem capturas novas ou certificação de dispositivos; suspensão dos gráficos
gerais respeitada. Skills desconhecidas ficam fora do currículo até ganharem
tags/dados adequados, em vez de avançar por acaso. Tradução EN aguarda revisão humana.
