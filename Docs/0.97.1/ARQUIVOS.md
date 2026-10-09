# Arquivos desta etapa

## Runtime e localização

- Assets/Scripts/CombatShopView.cs, .Layout.cs e .Dialogs.cs.
- Assets/Scripts/CombatShopProductCard.cs e CombatShopGlyph.cs.
- Assets/Scripts/CombatShopIconMesh.cs + meta (novo auxiliar vetorial).
- Assets/Scripts/NexusCombatShopUI.cs (integração/cabeçalho compartilhado).
- Assets/Scripts/GachaUI.cs e ProjectSettings/ProjectSettings.asset: versão0.97.1.
- Assets/Resources/Localization/CombatShopRemake/pt-BR.json e en.json.
- Docs/Localization/REVIEW.csv: oito traduções novas, revisão humana pendente.

## Testes e runner

- Assets/Editor/V0971DomainChecks.cs + meta: geometria/identidade dos19 ícones,
  componentes, CTA com custo, base505, golden e reaproveitamento do domínio.
- Assets/Editor/V097DomainChecks.cs: caminho de relatório parametrizado.
- Assets/Editor/V097PlayModeChecks.cs e .Flows.cs: output da versão atual,
  fluxo frontal de consulta no toque e ajuda/configurações da loja.
- Tools/ValidateCombatShopRemake.ps1: versão e domínio específico; opção de
  continuar somente após falhas funcionais, mantendo segurança/resultado global.

## Documentação e evidência

- README.md; RELEASE_NOTES-v0.97.1.md; Docs/Decisions.md.
- Adendo em Docs/Visual-v044/CHECKLIST.md.
- Docs/0.97.1: DIAGNOSTICO, REFERENCIAS, TESTAR, CHECKLIST, TESTES,
  VALIDACAO_FINAL, ARQUIVOS e REVIEW.html.
- Captures:72 PNGs da fonte final gerados pelo Unity; imagens anteriores
  apenas referenciadas da pasta antiga. Nenhum checkpoint/ZIP anterior substituído.
- Relatórios de domínio/PlayMode, métricas, managed compilation e HostChecks.
- LegacyReports guarda evidência nova dos runners com paths históricos, sem
  substituir o conteúdo original anterior. A suíte/build tem estado em TESTES.
- Docs/Economy/v0.97.1: saída do simulador oficial quando executado; não novos
  números econômicos ou mudanças de curvas comerciais.

Não foram editados CombatShopRules, CombatShopSession, CombatShopProjection,
catálogo comercial, save service, retratos, arte protegida ou pacotes.
Alterações preexistentes fora da etapa não fazem parte do commit.
