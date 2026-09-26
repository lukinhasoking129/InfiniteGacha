# Pick Me Up Infinite Gacha — v0.51.0

P23: cerimônia de invocação, transparência e coleção. Não altera custos,
tabelas de raridade, garantia, frequência de magia ou regras de relações.
É uma entrega funcional da apresentação, não aprovação de arte/áudio final.

## Mudanças

- Lista sorteada/salva antes da cerimônia; suspense por estrela, portal em
  composição UI, dolly da câmera de preview, silhueta, revelação e giro da carta.
- Pular tudo/próximo; x10 em fileira rolável, destaque e acesso ao melhor
  resultado; alerta de vínculo aproveita relações existentes.
- Frente com retrato fixo do modelo real; toque/clique no retrato ou botão
  abre verso 3D. Bronze ★1–2, prata ★3–4, ouro ★5–6, diamante ★7.
- Áudio original sintetizado e reação do portal por eventos tipados; hook
  `SummonPresentationCue` para P12. Reduzir movimento/flashes encurta a
  cerimônia, remove dolly/rotação de partículas e alargamento de brilho.
- Painel calculado das regras reais por nível do Altar e próximo pull de
  garantia; histórico das últimas 100 invocações, contador compartilhado.
- Três identidades originais de destaque em JSON, rotativas por arco,
  probabilidade condicional de 20% apenas dentro da mesma raridade.
- Álbum persistente com filtros por nome/origem/classe/raridade, silhuetas
  anônimas dos destaques não obtidos e categorias de equipamentos/materiais raros.
- Projeção econômica reproduzível em `Docs/Economy/GEMAS.md`, sem moeda paga.
- Duas listas aditivas de journal; save continua v41. Histórico antigo não
  é inventado; coleção inicial reflete objetos que o save realmente possui.

## Arquivos criados

`Assets/Scripts/`: `GachaUI.SummonExperience.cs`, `SummonJournalRules.cs`,
`SummonBannerRules.cs`, `SummonTransparencyRules.cs`, `SummonCeremony.cs`,
`SummonCeremony.Summary.cs`, `SummonHeroCard.cs`, `SummonUiElements.cs`,
`SummonPortalGraphic.cs`, `SummonCardFrameGraphic.cs`, `SummonSilhouetteGraphic.cs`,
`SummonPresentationAudio.cs`, `SummonArchiveUI.cs`, `SummonArchiveUI.Album.cs`.

`Assets/Editor/`: `V051DomainChecks.cs`, `V051PlayModeChecks.cs`,
`V051PlayModeChecks.Captures.cs`, `V051SummonContentValidation.cs`,
`SummonEconomyProjection.cs`. Metas Unity correspondentes.

`Assets/Resources/Content/v1/summon-banners.json`,
`Tools/SimulateSummonEconomy.ps1`, `Tools/ValidateP23.ps1`, `Docs/0.51.0/`, `Docs/Economy/GEMAS.md`.

## Arquivos modificados

- `GachaSystem.cs`: identidade condicional e registro após relações.
- `GameSaveData.cs`: listas e migração aditiva ao final da normalização.
- `GachaUI.cs`: integração da cerimônia/arquivo e versão.
- `Assets/link.xml`: tipos de dados novos preservados para IL2CPP.
- PT-BR/EN JSON e `Docs/Localization/REVIEW.csv`: 28 textos novos.
- `InfiniteGachaBuild.cs`, `Tools/ValidateVisualSlice.ps1`,
  `ProjectSettings/ProjectSettings.asset`: versão/evidência/novos checks.
- `README.md`, `Docs/Decisions.md`, `Docs/Architecture.md`.

Nenhuma cena, catálogo de balanceamento ou caminho de arte protegido editado.
Capturas legadas eventualmente regeneradas pelos runners não são alterações
de conteúdo desta entrega e não devem entrar no commit P23.

## Validação e limites

Suíte completa: 42/42 após correção e repetição dos dois casos visuais novos.
Os checks de regras novos incluem avanço de estrela sem duplicar entrada
nem conservar classe obsoleta no álbum: 34 checks P23 e passagem final 5/5;
golden P02 mantém cinco fixtures de andares/replays idênticas.
Build Windows com 0 erros/0 avisos e smoke no executável (seis cenários,
três retornos). APK/AAB Android IL2CPP/ARM64/ASTC compilados sem erros/avisos.
Evidências e
passagem final em `Docs/0.51.0/TESTES.md`, `suite-results.json`, `final-pass.json`
e no checklist. Runners não gravam no save real do dono.

Limites: portal é composição de apresentação, não passeio da câmera pelo
Altar no Nexus; álbum ainda é lista, não galeria ilustrada completa de baralho;
emblemas/modelos e poses reaproveitam o kit em revisão. Sons não foram aprovados
por escuta humana. ★6–7 nas capturas são fixtures, não resultados de pull.
P17/WorldBranding global e recompensas de conquistas não estão concluídos.
Android real e iOS **[não validado em dispositivo]**. Nenhuma certificação FPS.

## Como testar em cinco passos

1. Abra `GachaDemo`/executável, continue um save e entre em Invocar. Consulte
   Probabilidades, destaque e contador; não é preciso criar novo jogo.
2. Faça um pull comum e um de gemas se tiver recursos. Use Próximo/Pular tudo;
   confirme nome, classe, estrelas e ausência de segundo gasto ao fechar.
3. Faça x10 comum com dez vagas e 2.500 ouro. Role a fileira, use Melhor
   Resultado e vire a carta pelo retrato ou botão. Um ★2 é garantido.
4. Consulte Histórico e Álbum. Troque o idioma e a opção reduzir
   movimento/flashes em Configurações; volte ao Nexus sem perder estado.
5. Feche/reabra a campanha e confira contador/journal. Para testes sem tocar
   no save real, rode `Tools/ValidateVisualSlice.ps1 -Version 0.51.0`.
