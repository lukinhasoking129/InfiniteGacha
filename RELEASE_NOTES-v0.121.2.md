# v0.121.2 — conjunto completo de heróis fornecido

Integração ativada por dados para humanos a pé: corpo masculino/feminino, rosto
oval/estreito, cabelo médio assimétrico, camisa/colete, calça, par de botas e
armadura leve. Não é apenas candidata de calça nem só infraestrutura.

## Mudanças

- Cópias reponderadas no rig42 e clipes já existentes, sem nova animação.
- Três LODs reais, três portes, um esqueleto por personagem e materiais PBR
  compartilhados; pele/cabelo/íris seguem identidade existente sem rerrolar seeds.
- Cabelo separado e ajustado aos dois crânios; bota única transformada em par,
  sem escala negativa no skin. Colants tratados como base, não equipamento.
- Cobertura sob roupas/braçadeiras e integração da família oficial leve;
  famílias média/pesada continuam representadas pelo kit existente em cópias
  otimizadas só nos novos prefabs. Outros povos/montarias mantêm fallback.
- Perfil textual do 3D atualizado, sem substituir biografia/fotografias salvas.
- Armas/escudo/mira/sockets/eixos originais não modificados. Amostras da fábrica
  real comparadas à pose anterior, não somente placeholders.

## Arquivos

Novos derivados em Assets/Vendor/HeroModulesV1212; ferramentas locais
Tools/AssetIntegration/*V1212*; testes Assets/Editor/V1212Hero*.
Integração em ModularHeroContracts/ContractRules/PresetRules, ModularWardrobeCatalog,
ModularSkinnedAttachments, ModularCharacterView.HeroModules, ModularAuthoredPalette,
ModularHeroAppearance e dados Resources/VisualDefinitions/ManhwaSlice.asset.
Edições protegidas cirúrgicas, dentro da autorização anterior: ModularCharacterView
e CharacterVisualProfile. HeroPreviewPanel/DetailsView descrevem o modelo atual.
Versão GachaUI/ProjectSettings0.121.2; formato do save46 sem migração nova.

## Validação e limites

- [validado] Compilação nativa, 238.348asserções atuais (majoritariamente por
  vértice/mesh), contrato anterior1.209, core505, V1204.767, V1201 93 e
  localização24.116. Não são 238mil cenários de gameplay independentes.
- [validado] PlayMode83.002asserções, duas anatomias/dois rostos/três portes,
  clipes existentes/LODs/armaduras; seis famílias reais e captura da arena.
- [validado] Save real pré-edição isolado:5heróis/11equipamentos/5equipes/
  5registros da Torre;5/5replays conferem com checksums armazenados.
- [validado] Fábrica real: envelope conservador máximo14.695triLOD0, abaixo de
  15mil; contagem de renderers dentro de14. Não é FPS/draw calls/benchmark P03.
- [parcial] Detalhes angulosos de mãos/rostos/dobras, UVs e transições em close;
  LOD2 forçado perto da câmera perde detalhe. Aprovação estética fina não é inferida.
- [pendente] Suíte histórica completa e buildWindows: gate econômico rejeita
  evidência removida. Não restaurada, recriada ou substituída. Player não gerado.
- [pendente] Sessão longa/GPU/FPS/Android/iOS; [não validado em dispositivo].

Notas/provas e cinco passos: Docs/0.121.2/REVIEW.md e CHECKLIST.md.
