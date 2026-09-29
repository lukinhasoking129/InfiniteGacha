# v0.62.0 — Feitos, títulos e despertares

## Mudanças

- Catálogo versionado de 30 feitos/títulos e 15 habilidades despertáveis. Feitos
  contam vitórias por categoria de inimigo, objetivo de missão e situações
  vividas por cada herói; marcos da Torre também pertencem à conta.
- Títulos equipáveis com limite por estrelas e efeitos reais: ataque/defesa,
  foco, energia, velocidade, moral, dano contra categoria e favorabilidade.
- Despertares comuns, incomuns, raros e lendários usam seed própria, atributos,
  arma e gatilho. Não consomem RNG da campanha. O aviso reutiliza
  `SkillAwakened` e o sistema de notificações existente.
- Perfil do herói: aba rolável de Feitos e Títulos, progresso e botão para
  equipar/remover por clique ou toque. Os controles da ficha anterior ficam
  ocultos enquanto a aba está aberta e voltam ao fechá-la.
- Marcos da conta com tema da Torre só avançam após vitórias na Torre; vitórias
  em dungeons, diárias e repetições do prólogo não contam como andares.
- Loja de Combate: livros de Compostura, Resistência à Dor, Caça e Coleta;
  custos e duplicidade verificados. Caça e coleta aumentam rendimento real.
- Save 46 adiciona apenas progresso de feitos, títulos equipados e regras da
  missão. Saves antigos mantêm missão/replay v0.61 sem reinterpretação.

## Arquivos alterados e criados

- `Assets/Resources/Content/v1/feats.json`; `Assets/Scripts/Feats/*`;
  `Assets/Editor/V062ContentBuildGate.cs`, `V062DomainChecks.cs`,
  `V062PlayModeChecks.cs`.
- Integração em `GameSaveData`, `GameSaveService`, `HeroInstance`,
  `MissionSimulation`, `MissionSimulation.Combat`,
  `MissionSimulation.Consequences`, `MissionReplayRules`, `CampaignRules`,
  `HeroPreviewPanel`, `CombatShopRules`, `DailyDungeonRules`, `GachaUI` e
  `InfiniteGachaBuild`.
- `README.md`, `Docs/Decisions.md`, `Docs/0.62.0/CHECKLIST.md` e evidências em
  `Docs/0.62.0/`.

## Validação e limites

Resultados finais, capturas e eventuais falhas estão em
`Docs/0.62.0/CHECKLIST.md`. A validação automatizada não é certificação de
Android/iOS em aparelho. Não foram adicionadas dependências ou artes externas.
Os nomes do catálogo novo ainda são fonte PT-BR; tradução EN/revisão humana
da nova aba fica pendente. "Assassino de Dragões" usa a raça `Draconid`
porque não existe arquétipo de dragão separado no catálogo atual.

## Como testar em cinco passos

1. Abra uma cópia de um save antigo e confira heróis, gemas, ouro e replays.
2. Em Heróis → Detalhes → Feitos e Títulos, veja metas e limite por estrelas.
3. Vença missões e inimigos das categorias mostradas; equipe um título
   desbloqueado e confira o efeito na missão seguinte.
4. Na Loja de Combate, compre um livro suplementar, teste a cobrança e a
   recusa de compra duplicada; confira a habilidade no perfil.
5. Repita uma situação extrema/caça/coleta e observe progresso, despertar e
   rendimento; compare o replay com a mesma seed.
