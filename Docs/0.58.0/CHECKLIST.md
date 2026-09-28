# v0.58.0 Andar 20 e regeneração

Checklist por requisito. A validação de domínio não equivale à aprovação de
arte ou balanceamento por jogadores. A suíte completa e o build Windows
passaram; os itens abaixo citam a evidência e os limites.

- [validado] Checkpoint `checkpoint/tower20-before-v058-20260928`; branch `feat/tower20-v058`.
- [validado] Compilação inicial e P02: 5 andares/replays, 10 entradas e 188 golpes.
- [validado] Identidade persistida por seed: nome, forma/arquetipo, habilidade,
  fraqueza e estatísticas; 50 seeds diferentes e reprodução da mesma seed.
  `V058DomainChecks.Generation`, `domain-checks.txt` (141 verificações).
- [parcial] Forma visual exclusiva: reutiliza famílias de inimigos existentes;
  quatro modelos próprios não foram produzidos. Pedido de arte separado.
- [validado] Três grupos distintos de cinco, reservas sem gasto/dano, envio
  por tempo/condição; botões funcionais por raycast real. `Battle`, PC/TouchSim.
- [validado] Captura/retomada dos selos, imunidade física/elemental/divina
  por objetivo, indicação de causa; golpe imune não lesa. `Immunity`.
- [validado] Estátua divina, padrão por arrasto/toque, erro/reinício, buff real
  +65% por 18 s e reutilização limitada. `Immunity`, PlayMode PC/TouchSim.
- [validado] Lacaios e três fases contínuas. Três vitórias reais por bot; derrota
  natural sem injeção de HP mata os quinze, incluindo reservas. `Battle`,
  `CheckUndeployedFailureReplay`.
- [validado] Replays de vitória/derrota e checkpoint ativo reproduzem estado;
  `Battle`, `Migration`, `RequestAndRewardChecks`.
- [validado] Pedras: fontes em marcos/exploração, bloqueio de chefe repetido,
  consumo só após validar entrada, sem consumo duplicado, recompensa base
  igual e marco não farmável. `Regeneration`, `RequestAndRewardChecks`.
- [validado] Pedido de participar ou assistir; assistência pelo arquivo
  MissionReplayRules; pedido de herói em chefe consome pedra. Observação
  diagnóstica do Mestre não gasta nem recompensa. `RequestAndRewardChecks`.
- [parcial] Saguão físico para heróis reassistirem coletivamente: não implementado;
  arquivo de replays existente permanece disponível para andares comuns.
- [validado] Migração 42→43, estoque inicial único, preservação de moedas,
  roster, missão ativa e ausência de retrofit em replay antigo. `Migration`.
- [validado] Migração somente em memória do save pessoal e backup reais
  (formato 41→43): seis heróis, quinze equipamentos e seis replays preservados
  em cada arquivo; moedas, garantia, equipes, Torre e RNG inalterados.
  `personal-migration-readonly.txt`. Os arquivos originais não foram gravados.
- [validado] Golden P02 anterior e posterior idêntico: cinco andares/replays,
  dez entradas e 188 golpes. `Logs/v058-baseline-golden.log` e
  `Logs/v058-final-golden.log`; nenhuma referência golden regravada.
- [validado] Missão com alvo oculto: reconhecimento → proteção → fuga, NPC
  entra no grupo/HUD, inimigos táticos podem priorizá-lo. `MissionDetails`.
- [validado] Armas envenenadas: fórmula de alquimia, dose equipada, consumo,
  dano contínuo/expiração sem substituir elemento. `PoisonCrafting`.
- [validado] Líder inimigo e montarias dos andares altos já existentes:
  teste de geração real do andar 30 em `MissionDetails`.
- [validado] Cadência de especiais por mundo, barreiras 5/20 e classificação
  de Mestre Iniciante/Intermediária. `Generation`, `MissionDetails`.
- [validado] Contratos/coleta/exploração de nível 20 não viram o chefe da Torre.
  `CheckSideActivitiesAt20`.
- [validado] Cena manual isolada `Tower20Review.unity`, excluída do build;
  PlayMode conclui entrada → envio → padrão → vitória → Nexus → replay.
- [validado] Novos painéis: texto/botões sem truncamento ou sobreposição nas
  cinco resoluções 1280×720, 1920×1080, 2520×1080, 2556×1179, 2360×1640;
  PC e TouchSim com 175 verificações cada. Capturas nas respectivas pastas.
  Isso não certifica todos os painéis legados nem dp físicos de aparelhos.
- [validado] Coorte econômica histórica: 57.349 verificações, golden e métrica
  de tempo até andar idênticos, sem relaxar limiares. Relatório em
  `Docs/Economy/v0.58.0/result.json` (175,79 s). Não certifica economia v058.
- [validado] Suíte de mortalidade v057 repetida após corrigir apenas a exigência
  de formato vigente; regras e integridade continuam testadas.
- [validado] Suíte completa: 61 execuções, todas com ExitCode 0 em
  `suite-results.json`; casos inicialmente reprovados repetidos após correção.
- [validado] Build Windows da versão completa (não DEMO): zero erros e zero
  avisos, 129.271.847 bytes, 1 min 41,97 s. `build-result.txt`.
- [validado] Executável em teste rápido: Nexus, dois ciclos de combate,
  retorno e cartas renderizaram sem falha. `PERFORMANCE.md` e relatórios
  `Measurements-20260928-152820-861/`.
- [parcial] Desempenho: medido offscreen no Intel UHD local, não certificado
  no hardware mínimo/alvo. GPU indisponível; GC do player mede só main thread.
  Não se declara 60 FPS, teste térmico ou uma hora de estabilidade nesta versão.
- [pendente] Arte própria do chefe, solicitada em `Docs/Requests/v058-unique-boss-art.md`.
- [pendente] Aprovação de balanceamento por playtest humano.
- [pendente] Android/iOS [não validado em dispositivo]: aparelhos/Mac indisponíveis.
