# 0.121.1 — contrato modular dos heróis / entrega parcial dos modelos

22/10/2026 · feat/hero-modules-v121. Fontes/UI/bundle0.121.1; sem player novo.
Autorização explícita restrita aos três scripts do pedido técnico. Não retoma
GAME-FEEL04, não ativa os nove modelos e não declara rig feminina corrigida.

## Mudanças

- Corpos opt-in com ID/aprovação/anatomia/raça/porte/montaria, rigor de esqueleto/
  repouso/caminhos/binds/módulos/LODs e fallback. Sem alterar RNG/índices legados.
- Material nativo compartilhado por peça/submesh e MPBs, sem imposição de paleta;
  política anterior permanece padrão e armas não recebem a nova política.
- Armadura externa vinculada à família oficial, respeitando lining/cobertura e
  LODGroup existente. Sem defesa/item/custo novo, segundo rig ou evento mecânico.
- Calça derivada no kit42 pelo pipeline existente, trêsLODs, PBR e revisão
  PlayMode. R05 melhora o encaixe, mas barra/UV/LOD2 continuam parciais. Candidato
  exclusivamenteEditor, não prova de correção do corpo Meshy70 ou admissão.

## Arquivos alterados nesta autorização

- Protegidos: ModularCharacterDefinition.cs, ModularCharacterView.cs e
  CharacterVisualProfile.cs, todos em Assets/Scripts/Visuals, somente esses três.
- Existentes não protegidos: Assets/Scripts/ModularSkinnedAttachments.cs,
  Assets/Scripts/ModularWardrobeCatalog.cs, Assets/Scripts/GachaUI.cs e
  ProjectSettings/ProjectSettings.asset.
- Documentação existente: README.md, Docs/Decisions.md, Docs/Licenses.md,
  Docs/Visual-v044/CHECKLIST.md e Docs/Requests/hero-modules-v121-graphics.md.

Novos: Assets/Scripts/ModularHeroContracts.cs, ModularHeroContractRules.cs,
ModularCharacterView.HeroModules.cs; Editor/V1211HeroFixtures,
V1211ProfileReference, V1211HeroDomainChecks, V1211HeroCandidateBuilder,
V1211HeroPlayModeChecks, V1211HeroSaveChecks, V1211HeroRegressionChecks (.cs/.meta);
Assets/Editor/HeroCandidatesV1211/**; Tools/AssetIntegration/PreserveHeroContractV1211,
PrepareKitPantsV1211, InspectKitSeamsV1211 e SummarizeHeroV1211; Docs/0.121.1/**
e esta nota. Derivados e revisões em AssetSources/Meshy-v0.121.0/Prepared/Kit42-*,
fora do projeto. Snapshots correntes preservam alterações anteriores, não HEAD.

## Testes e limitações

- [validado] Compilação runtime/Editor,1.212asserções de contrato +core505;
  707assertsPlayMode, dez imagens correntes. Regressão V120:4.767/V1201:93/
  V119:4.117 e24.116asserções de localização.
- [validado] Save pré-edição lido sem escrita no original, cópia isolada com
  progresso idêntico;5/5 replays conferem com os checksums originalmente gravados.
- [validado] Conjunto amostrado12.854/6.739/3.185tri e8renderers. Não draw calls/FPS.
- [validado] Auditoria3.365arquivos prévios, sete mudanças previstas, zero
  inesperadas;64fontes e3ZIPs iguais. Sem nova dependência/upload/serviço/animação.
- [parcial] Rig feminina original, calça e todo o pacote artístico. Outros
  corpos/peças, morphs, cobertura/pegada e seleção/admissão ainda pendentes.
- [pendente] Suíte completa/build bloqueados por dependências históricas ausentes;
  não recuperadas nem expectativas inventadas. Aparelhos/FPS não validados.

Tentativas reprovadas, provas, métricas amostradas e cinco passos:
[REVIEW.md](Docs/0.121.1/REVIEW.md), [CHECKLIST.md](Docs/0.121.1/CHECKLIST.md).
Catálogos opt-in vazios preservam os heróis existentes. Não certificar o pacote
por uma captura de calça no corpo anterior ou por PASS de pesos normalizados.
