# v0.55.0 — Mundos por conta e narrativa original (P17)

## Mudanças

- Identity schema 1 persistida por seed, reutilizando worldSeed existente.
  Bancos JSON originais de nomes/temas/culturas/panteões, pesos e coerência.
- Heróis procedurais e papéis de destaque resolvidos por mundo. Doze templates
  de papel ★3–6, com slots de arte/voz independentes do nome. Nove ★3–5 no gacha;
  ★6 permanece fora das invocações atuais. Taxas/garantia preservadas.
- Torre lê cadência 5/10 e multiplicadores já existentes da identidade. Biomas
  coerentes, definições imutáveis e novo contexto original para andares 1–10.
- Oito cenas VN com retrato do modelo atual, texto PT/EN, escolhas reais de
  confiança/aprovação, log, velocidade, skip e retomada. Memorial sem ressuscitar.
- Inspector por seed e validador de schemas, IDs, bancos/referências e gatilhos,
  executado também no preprocess de build.
- Briefing resolve facção/panteão originais; texto persistido usa fonte PT-BR,
  independente do idioma da UI. Contexto versionado usa campo já serializado,
  sem acrescentar campos ao MissionRun e invalidar checksums legados.
- Evidência histórica bloqueada no Windows por memory mapping (1224) é mantida;
  teste grava resultado real em nome único de release, sem mudar asserções/artes.
- ZIP Windows não inclui pastas de símbolos marcadas DoNotShip pela Unity;
  elas continuam junto ao build original, sem apagar arquivos de diagnóstico.
- Saves antigos mantêm mundo/nomes/dificuldade/recursos/heróis/equipes/replays;
  identidade legada explícita, sem adicionar novo fluxo narrativo retroativo.
  Formato de save continua 41. Futuro schema não é apagado/recalculado.

## Arquivos

Novos: Assets/Scripts/Worlds, Assets/Resources/Worlds, Assets/Editor/World*,
Assets/Editor/V055*, Docs/Story/STORY_BIBLE.md, WORLD_GENERATION.md,
Docs/Balance/DIFICULDADE_POR_MUNDO.md e evidências Docs/0.55.0.
Alterados: GameSaveData/Service, HeroInstance/Identity, ProceduralHeroGenerator,
WorldGenerationRules, SummonBannerRules, TowerRules, FtueRules, GachaUI,
InfiniteGachaBuild, V054DomainChecks (premissa de save anterior), link.xml,
localização PT/EN/revisão, ProjectSettings/version, Tools/ValidateVisualSlice,
README/Decisions/Architecture/checklist visual.
Inventário final em Docs/0.55.0/FILES.md.

## Testes

- 53 execuções da suíte aprovadas, sem falhas; golden master P02 idêntico
  (andares 1, 2, 5, 10 e 20 / trilhas / replays).
- 2.520 verificações P17 de domínio; 2.007 por entrada mouse/toque simulado;
  180 capturas P17 em três mundos. Localização: 2.580 verificações.
- Build Windows: Succeeded, 0 erros, 0 avisos, 129.157.978 bytes.
- Diagnóstico inicial sem erro C#; V054Domain detectou uma premissa obsoleta:
  save do jogador já é P14 e tem FTUE legítimo. Premissa corrigida sem editar
  o save. Hashes de principal/backup continuam iguais.
- Suíte retomada conserva resultados de módulos não alterados; golden,
  localização, personagem modular e P17 foram repetidos na etapa final.
- APK Android IL2CPP ARM64: 0 erros/0 avisos, 511.821.718 bytes. Não testado
  em dispositivo; iOS não validado em dispositivo.
- Runner do executável Windows passou seis cenários legados e gerou CSV/PNGs.
  As novas cenas P17 foram validadas em PlayMode no Editor, não no player.
- Detalhes e limites de cobertura em Docs/0.55.0/TESTES.md.

## Limitações conhecidas

- Três papéis ★6 estão definidos/inspecionáveis, mas não ligados ao avanço.
- Arcos pessoais completos, conteúdo novo 11–100, voz gravada, arte exclusiva,
  geometrias raciais e ambientação integral por tema não entregues nesta versão.
- P12 recebe evento/slot da linha, não uma dublagem fictícia.
- Salão de Memórias ausente; memória persistida/log prontos para futura integração.
- Traduções EN geradas por IA, revisão humana pendente.
- Capturas móveis no Windows não provam desempenho/usabilidade em aparelho;
  iOS [não validado em dispositivo].
- Benchmark do Editor continua caro neste Intel UHD; aprovação funcional do
  runner não certifica 60 FPS. Catálogos v1 precisam permanecer imutáveis para
  replays; textos PT/EN ainda dependem de revisão editorial/artística humana.
