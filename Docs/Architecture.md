# Arquitetura de notificações — v0.45.4

## Navegação e integridade — candidato v0.90.0

```text
Save.navigationRulesVersion → MissionRun (snapshot da política)
                                   ↓
         geometria serializada → DeterministicNavigation → Step / separação
                                   ↓
                           replay do mesmo MissionRun

Cena → TacticalNavMeshRuntime → probes nativos (não alteram a simulação)
Gravação → checksum original + finalStateJson → ReplayIntegrityRules → aviso UI
```

Produção instala v1 para missões futuras; v0 de ativo/replay permanece. Upgrade
de domínio sozinho não opta fixtures históricas pela nova navegação. Grafo em
ConditionalWeakTable é derivado/descartável, sem cursor nem expiração por tempo;
ordem das consultas não deve alterar o resultado. Mudança de geometria exige
Invalidate. Obstáculos kind4 (elevação transitável) não viram paredes. Sem rota
o agente espera; não recuperar por teleporte. Solver não consome RNG.

Checksum continua na projeção legada existente para v0; não atualizar expected
para esconder divergência. Snapshot final novo permite inspecionar o gravado,
não é autorização para reproduzir uma imagem em vez de simular comandos. Um
histórico sem estado final/versionamento original pode ficar não certificado.
Grafo/arrays não entram no save. Campos aditivos mantêm formato 46.

NexusDoorAccessRules é autoridade geométrica de preview e de comando. Alcança a
porta exterior desde a Praça, em grade nas seções/corredores existentes. Porta e
morador compartilham Door(). Não substitui permissões sociais. Instalação migrada
inacessível é avisada, não movida; nova edição não bloqueia acessos antes válidos.
Fusão valida estado proposto sem gastar nem mutar o estado real.

ResidentGridPathfinder reutiliza scratch por WorldView (execução sequencial);
ordem BFS original mantida. Terreno derivado invalida pela revisão de construção.
Visibilidade busca renderers em lista reutilizável, para incluir equipamento novo
sem cache de referências obsoleto. Moradores ocultos não precisam de pose por frame.
**Integração final/suíte/build ainda pendentes:** Docs/0.90.0/CHECKLIST.md.

## Texto contextual compartilhado — v0.66.0

```text
WorldIdentity + argumentos explícitos → TemplateTextService → GameText
                                     ↗                   ↗
HeroDemandText (estado vivo)           CampaignEventText
      ↓                               Source → save/replay (bytes históricos)
card / detalhes / equipe              Present → UI (localizado/contextual)
```

`WorldIdentityRules.Text/SourceText` delegam ao mesmo resolver. Templates
PT-BR/EN estão em `Resources/Localization/Campaign`, schema 1; placeholders
semânticos (`hero`, `floor`, `reward`, `world`, `rival`, etc.) substituem
concatenadores nos emissores de evento. `GetSource` jamais muda com idioma.
Contexto não gera nem migra mundo/herói e não consome RNG.

As regras continuam escrevendo o texto histórico em `lastEvent`/
`nexusEventText`. A apresentação reconhece esse texto, expande variáveis
nomeadas e escolhe tom (vitória, derrota, recuperação, achado, conflito,
luto). Não escreve de volta no save; goldens/replays não são regravados.
Msgs novas guardam argumentos em cache limitado a 128 valores, sem reter
referências ao save/herói. Mensagens persistidas anteriores usam padrões
ancorados, timeout de 20 ms, sem Regex compilada dinâmica; prose genérica de
sala sem marcador único não é adivinhada. “X usou Y” antigo é **AÇÃO**.
Cache da saída inclui locale, save, missão, andar e identidade do mundo.

HeroDemandText é uma projeção read-only dos predicados de consentimento.
`DemandSummary` reconstitui as exigências conhecidas; a string legada é
apenas fallback se faltam dados associados à equipe. UI oferece botão de
ação sem executar descanso, compra, treino ou síntese automaticamente.

Limites: fragmentos internos de recompensas, nomes de catálogo, epitáfios,
briefings e validações de comandos conservam suas fontes preexistentes;
não se trata de substituir todo o diálogo P17 nem certificar EN integral.
Inventário reproduzível: `Tools/ExportCampaignTextInventory.ps1`.

## Fronteira

```text
Campanha / regras / MissionSimulation
          │ Publish(struct)
          ▼
      GameEventBus<T>
          ├── áudio e VFX
          ├── HUD e tutorial de apresentação
          ├── conquistas (quando houver regras persistentes aprovadas)
          └── telemetria local opcional
```

O barramento é **unidirecional e apenas observacional**. Nenhum resultado de
combate, invocação, artesanato ou progressão depende de um assinante. O payload
é um `readonly struct` com IDs, enumerações e valores já calculados; não guarda
referências mutáveis a `MissionRun` ou `GameSaveData`. `Publish<T>` percorre a
lista própria do tipo sem boxing, LINQ, cópia de listeners ou criação de objeto.
Alocar durante `Subscribe`/`Unsubscribe` é permitido: essas operações não
pertencem ao loop de simulação. Uma exceção de listener é registrada e não
interrompe o cálculo nem os demais listeners.

| Origem | Eventos atuais |
| --- | --- |
| Simulação tática | `FloorEntered`, `ObjectiveProgress`, `FloorCleared`, `FloorFailed`, `HeroHit`, `HeroDamaged`, `CriticalHit`, `SkillCast`, `HeroNearDeath`, `HeroDied` |
| Regras de herói/base | `SkillAwakened`, `BuildingUpgraded`, `HeroFavoriteChanged` |
| Invocação e artesanato | `SummonStarted`, `SummonRevealed`, `ItemCrafted` (equipamento e poção) |
| Interface/tutorial | `UiClick` (botões de NexusNavigationUI), `UiConfirm` (síntese/equipamento), `TutorialStepCompleted` |
| Contrato reservado | `AchievementUnlocked`: tipado, mas não emitido; o jogo ainda não possui regra de desbloqueio de conquistas. |

### Uso por consumidores

```csharp
void OnEnable()  => GameEventBus.Subscribe<HeroDamaged>(OnDamaged);
void OnDisable() => GameEventBus.Unsubscribe<HeroDamaged>(OnDamaged);
void OnDamaged(HeroDamaged e) { /* VFX/HUD apenas */ }
```

- Assinar uma vez no ciclo de vida e sempre cancelar na desativação.
- Não chamar regras, alterar saves, reordenar unidades ou consumir
  `DeterministicRandom` em callbacks. O barramento **não** é fila de comandos.
- Ouvintes de apresentação devem filtrar o contexto de replay quando necessário;
  a reprodução emite as mesmas notificações de simulação para VFX/áudio, sem
  creditar recompensas de novo.
- Não armazenar o evento como registro de campanha; saves e replays continuam
  possuindo seus próprios dados versionados.
- Publicar **após** a transição efetiva. Não publicar em falhas de validação.
- `UiClick` identifica o controle por nome estável; não depender de hover.

## Arquivos parciais

`NexusWorldView`: estado/lifecycle no arquivo principal; `Buildings`,
`Residents`, `EditingCamera` e `RenderHelpers` isolam desenho, moradores,
edição/câmera e utilitários. `MissionSimulation`: estado e ciclo principal;
`AI`, `Combat`, `Navigation`, `Consequences`, `Spawning` e `Events`.
`ExpeditionArenaView`: HUD/lifecycle no principal; `InputCamera`, `Ground`,
`Landmarks`, `Rendering`. `NexusFacilitiesUI`: composição principal e
`BaseInteractions`. O script de separação conserva os corpos e a ordem dos
métodos e valida SHA-256 da fonte original antes de aplicá-la.

`ProceduralAvatarFactory.cs` tem 70.608 bytes, porém suas rotinas são de malha,
cor, equipamento, pose e renderização. A separação visual pertence ao agente
de gráficos segundo `AGENTS.md`. O pedido está em
`Docs/Requests/v0454-visual-factory.md`; este arquivo não foi modificado.

## Determinismo e alocação

`Assets/Editor/V0454GoldenMasterChecks.cs` captura andares 1, 2, 5, 10 e 20
com seeds fixas, entradas gravadas, hash FNV da trilha tática por tick, hash
final e reprodução. A fixture anterior à divisão está em
`Docs/0.45.4/golden-baseline.json`; o mesmo teste compara após as alterações.
`Assets/Editor/V0454EventBusChecks.cs` aquece o JIT, assina um listener e mede
`GC.GetAllocatedBytesForCurrentThread` em 10.000 `HeroHit`: 0 B medidos para
esse caminho de disparo. Isso **não** mede o custo de VFX, logs ou outros
listeners futuros; eles precisarão de perfil próprio no executável.

Esta versão introduz a fronteira, mas não migra os sistemas existentes de
tutorial/áudio/VFX para consumidores do barramento: isso exigiria alterar
comportamento ou apresentação além da refatoração segura solicitada.

## P23 — invocação e apresentação

```text
GachaSystem → SummonStarted / SummonRevealed → SummonPresentationAudio (fila)
     │                                             │
     ├─ resultados + journal → save v41             │
     └─ lista pronta → SummonCeremony ── revelação ─┘
                              │
                              └─ SummonPresentationCue → futuros áudio/VFX P12
```

Os eventos de regras são publicados uma vez por operação/resultado; a
cerimônia não os republica ao virar ou pular uma carta. `SummonPresentationCue`
é um struct de apresentação (id, raridade, reduzir flashes) sincronizado com
a revelação visual. Consumidores não alteram campanha/RNG. Texturas, modelos
de preview e AudioClips têm lifecycle próprio; não são dados de simulação.
O custo de seus assinantes NÃO é a medição de 0 B do núcleo do EventBus.

## P12 — áudio desacoplado

```text
Regras → eventos P02 ──────────────┐
Cerimônia → SummonPresentationCue ─┤
Views → WorldObserver / UI events ┤
                                 ↓
                        GameAudioEventRouter
                                 ↓
                   AudioCueRequested / MusicStateRequested
                                 ↓
                   GameAudioManager (pool + crossfade)
                                 ↓
                      GameAudioCatalog → AudioMixer
```

Um evento registra um fato. As regras não conhecem AudioSource, AudioMixer,
clips ou dispositivos. Seleção de cue, pitch e volume pertencem exclusivamente
à apresentação e usam RNG privado. Passos/condições visuais são observados
sem alterar a simulação. Reações solicitam texto/voz e ducking pelo bus.
Os sources são criados uma vez: PC 24 + 3, mobile 12 + 3. Excesso é descartado
ou rouba uma voz de prioridade inferior. IDs são validados antes de cada build.
Save 41 recebe apenas audioPreferences; initialized identifica saves anteriores,
inclusive quando JsonUtility materializa automaticamente campos ausentes.
Não colocar volume da música simultaneamente no listener e no mixer.
Reflexão de criação do mixer existe somente no Editor; player IL2CPP usa assets.

O emissor genérico instalado pelo tema solicita áudio, sem republicar UiClick
de builders que já emitem esse fato. Router e fallback compartilham UiCue e
cooldown, evitando duas vozes pelo mesmo gesto. O teste de ponteiro exige um
UiClick e um som em um botão instrumentado.

## P13 — tempo e impacto de apresentação

```text
Input → MissionSimulation (tick lógico existente) → MissionRun / replay
                         ↓ fatos P02                    ↓ leitura
                  CombatPresentationController ← snapshots read-only
                         ↓
              IPresentationTime (clock/delta visual)
                         ↓
          arena/animação, partículas, números, shake/zoom
```

Nunca escrever Time.timeScale, fixedDeltaTime, estado lógico ou RNG da campanha
para criar hit-stop/slow. O relógio visual recebe tempo real e pausa da UI;
animação/interpolação e partículas usam seu Delta/Clock. A câmera recebe um offset
transitório e é restaurada antes do próximo update e na saída; órbita salva intacta.
Instâncias modular/legacy deixam de rodar Update autônomo no combate; a arena
chama Apply com o relógio visual. Nexus/cartas não mudam seu animador.

Eventos tipados entram numa fila fixa; CriticalHit enriquece o HeroHit da mesma
batida sem duplicar o número. Observador só lê HP, sangramento, windup, arma quebrada,
Berserk e lista de habilidades. O crash de Berserk é o debuff mecânico anterior.
RNG privado de apresentação varia partículas; não usa DeterministicRandom da campanha.
Uma malha de quads, materiais compartilhados e pools TMP com teto PC/mobile.
O excesso visual é descartado, jamais retorna um comando à simulação.

O relógio visual continua monotônico ao alternar efeitos. CancelModifiers limpa
stop/slow sem rebobinar Clock: animadores guardam prazos internos e não podem
voltar a zero no meio de um personagem vivo. Mesmo com efeitos desligados a
arena usa esse relógio, agora sem modificadores; não troca para o tempo global.

Limitação anterior: o cache de TacticalNavMeshRuntime usa Time.unscaledTime para
recalcular caminhos. Golden P02 cobre domínio/replay sem NavMesh de cena; o vídeo
de comparação toca os mesmos estados e eventos gravados, não duas navegações
nativas independentes. Correção do relógio de navegação exige tarefa própria e
novas provas golden; este P13 não modifica essa regra.

## P14 — Primeiro contato

```text
ftue-v1.json + PT-BR/EN → FtueController (orientação, Códice, abertura)
                                ↓ ações explícitas do jogador
                   sistemas existentes (gacha, construção, equipe, missão)
                                ↓ estado real observado
                       FtueRules → FtueState (save aditivo)
                                ↓ consentimento opcional
                    métricas locais (nenhuma transmissão)
```

Conta antiga sem `ftueCreated` nunca entra no fluxo novo: a migração elimina
somente o objeto inline fantasma que JsonUtility cria para o campo ausente.
Com marcador explícito, dados FTUE incompatíveis são preservados, mas inativos.
Perfil introdutório
de quatro andares é gravado uma vez somente na criação de conta P14 e permanece
imutável, sem alterar records/replays anteriores. O roteiro não altera RNG pela
cerimônia, não depende de callbacks de áudio/VFX e não força resultados.
Uma habilidade aprendida na primeira missão/síntese pode ser revisada na etapa
de descoberta: não é descartada para exigir outra rolagem de treino.
Métricas não concedem recursos, não fazem balanceamento e podem ser apagadas
ao desligar o consentimento. DEMO separa save e define de compilação; o jogo
completo não recebe o limite de 10.

## P17 — Identidade do mundo e cenas

```text
WorldGeneration JSON ── seed local ── WorldIdentity persistida
                                      ├─ raças/culturas → heróis procedurais
NamedRole JSON ── papel estável ───────┤─ nome/cultura → herói nomeado
                                      ├─ multiplicadores/biomas → novo registro da Torre
Story JSON + StringTable ─────────────┴─ WorldStoryRules → StoryProgress
                                              ↑ escolha explícita
                                         WorldDialogueController
                                              ↓ notificação somente
                                       StoryLinePresented → P12 (slot)
```

Save aditivo com worldIdentityVersion próprio. Dados JSON em Resources são
incluídos no pacote do aplicativo, não dependem de arquivos externos em iOS.
Identidade válida não é recalculada por mudança de catálogo. Prévias de papel
incluem o seed no instanceId, isolando o cache de retratos entre mundos; slots
de voz/arte continuam pelo papel. Geração usa seed
local misturada por multiplicação/salt, sem cancelamento XOR entre seed do
mundo e seed visual. O RNG da campanha não é consumido por diálogo, log ou retrato.

WorldStoryRules é a regra de elegibilidade, comandos Next/Complete e memória.
Escolhas só funcionam fora de activeMission. Assinantes não alteram simulação:
o observador de recusa conserva um ID local e apresenta uma cena depois do
retorno. Replay nunca abre cenas. Retrato/velocidade/skip não rolam resultados.
Completed impede recompensa social duplicada, inclusive após reload.

Schema futuro fica preservado e inativo. Campanhas antigas ganham metadados
compatíveis marcados legacy, sem trocar seus nomes, floor records ou elenco.
Validador estático roda antes de builds em todas as plataformas. Inspector
nunca troca GameSaveService.Current nem salva uma campanha.

Briefings novos vinculam facção/panteão por chave world-v1/seed no campo de
contexto já serializado da missão. Não acrescentar campos ao MissionRun: seu
checksum cobre o JSON inteiro. O cache usa identidade persistida; sem cache,
reconstrói pelo catálogo v1 imutável (manter v1 quando houver v2). Texto de regra
persistido usa GameText.GetSource, PT-BR; texto exibido das cenas usa GameText.Get.
Locale não altera pessoas/registros. A forma da escultura ainda é o asset
existente; nomes e narrativa novos não entram na operação numerada legada.

## v0.57 — Mortalidade e arquivo histórico

```text
MissionRun (versão de regra própria)
  ├─ dano → sangramento/lesão → quase-morte com prazo lógico → morte definitiva
  ├─ WitnessDeath → sanidade/Compostura → Desespero ou conflito/Fúria
  └─ CampaignRules.SettleMission
       ├─ sobreviventes a tempo → restauração física existente + luto persistente
       └─ MemorialRules → HeroMemorialRecord (snapshot + relíquia + custódia)
                            ├─ com sobrevivente → recolhimento explícito
                            └─ aniquilação → espólio irrecuperável
```

MortalityRules/MissionMentalRules são domínio. Nada na interface, áudio, data UTC
ou renderer determina se a unidade morre. Eventos P02 de morte/quase-morte seguem
as transições reais. Tolerância e aversão usam seed local, não RNG da campanha.
O relógio de sangramento/esvaimento continua sendo o da simulação.

HeroMemorialRecord preserva o HeroInstance histórico; não é herói recrutável.
Equipamentos/bolsa/doses em custódia saem do inventário comum; recolhimento devolve
cópias com IDs originais, uma única vez. Memória permanece imutável mesmo se o
item recuperado for melhorado. Relíquia é lembrança sem bônus, não arma duplicada.
Anulação de morte ou ressuscitar não são APIs do arquivo.

Modal MemorialHallView aplica layout/tema na criação, não varre hierarquia por
frame. Uma página tem até oito nomes; só um preview é mantido, liberado ao trocar
registro, fechar ou desativar. MortalityHud lê o prazo sem modificar a missão.
Música Mourning/Luto é solicitada via GameEventBus. MemorialTributeStarted fornece
heroId/relicId para futuros ouvintes P17; MemorialEquipmentCollected fornece
heroId/count. Ambos são structs e não controlam os resultados da simulação.

Exceção controlada à recomendação P17 de não acrescentar campos em MissionRun:
esta versão precisa distinguir regras antigas/novas. Somente os campos aditivos
v057 são retirados do JSON usado no checksum das missões versão 0; versão 1 usa
o estado completo. Golden P02 e replays novos são verificados separadamente,
sem regravar referências históricas. Formato 42 impede um executável versão 41
de ignorar custódia e recriar equipamento. Migração não retira itens de mortos
legados; data/transportador desconhecidos ficam explicitamente desconhecidos.

## P05 / v0.60 — coorte de progressão e avisos

Campanha real → HeroProgressionRules.Install → metadados da coorte 1 no roster.
Snapshots históricos não recebem Install. Campo/rituais leem ProgressionContent
JSON versionado; apresentação nunca altera o RNG de campanha para gerar telas,
avisos ou capturas. Adiamento de classe usa DeterministicRandom local por seed,
herói e época, e preserva decisões após reload.

`SkillAwakened(heroId, skillId)` cobre aprendizagem/despertar/herança.
`SkillCombined(heroId, skillId)` é struct emitido apenas após gravar o ID final
da fusão; o consumidor pode resolver a habilidade já presente no roster.
HeroSkillNoticeView reaproveita um único painel e só controla tempo unscaled
de apresentação. Não concede skill, atributos ou XP e não chama a simulação.
Assinantes são opcionais. A regra não depende de áudio/UI para concluir.

ProgressionManagementView aplica tema/layout ao criar suas linhas; opt-out do
polimento global evita estilo duplicado e dois emissores para o mesmo clique.
ScrollRect mantém listas limitadas a três heróis por página. A confirmação da
Conversão é separada da seleção e a regra valida novamente proteções/conexão.
Timers físicos são persistidos; vagas contam união de selecionados e trabalhos
em andamento. Migração mantém ganhos passados, mudando apenas crescimento futuro.

## v0.65 — cerimônias separadas do resultado

`GachaSystem` / `EquipmentGachaRules` → resultado já concedido →
`SummonCeremony` / `EquipmentSummonCeremony` → `CeremonyFrame` e portal →
eventos **de apresentação** → áudio. A cerimônia não sorteia, paga ou concede.

`SummonSpendConfirmation` guarda pedido/custo, revalida regras/saldo e só
depois chama o mesmo comando do altar. Latch impede gasto repetido por
confirmação duplicada. Cancelar não chama comando. Modal 400, fichas 350,
cerimônia 250: abrir/fechar ficha não troca de página nem destrói resultados.

Item usa `EquipmentSummonPresentationStarted`/`EquipmentSummonPresentationCue`
em vez de eventos de regra `SummonRevealed`/`ItemCrafted`; herói conserva seus
eventos existentes. Relógio unscaled/ManualClock controla só apresentação.
Raça/equipamento do herói chegam à fábrica modular existente sem alterar RNG.
