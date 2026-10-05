# v0.86.0 — identidade da ameaça e encontros coerentes

## Mudanças

- Fonte da ameaça em um único ponto P17: facção original + tema de criatura.
- Mundos novos usam tabela JSON ponderada com doze famílias/sete biomas.
- Torre prioriza a ameaça real em oito andares por década, com visitantes
  nos capítulos 4/8. Dungeons ligam guardiões ao mundo, sem tornar caça obrigatória.
- Dossiê identifica a família realmente enfrentada; narrativa nova após
  andar 10 não reutiliza a espécie fixa do antigo arco.
- Saves antigos ficam explícitos como legado; snapshots/replays preservados.
  Save 46 mantido, campos aditivos versionados. Checksum legado compatível.
- Testes de domínio/PlayMode, amostragem real e capturas preparados; runner
  guardado de regressão/build. Lista exata em `Docs/0.86.0/FILES.md`.

## Testes executados

- `CheckWorldEncounterData.ps1 -Samples 300`: PASS_DATA_ONLY, 402 checks,
  300 seeds × 10 andares, 12 famílias amostradas. É modelo independente,
  NÃO execução das regras C#/geração de inimigos da simulação.
- Busca de escrita: um ponto em `WorldIdentityRules.InitializeNew`.
- Compilação gerenciada: bloqueada antes de iniciar, por guarda de memória.
- Suíte completa: runner solicitado, bloqueado no primeiro preflight.
  Nenhum resultado histórico é apresentado como execução desta versão.
- Hashes de save/backup e golden conferidos; sem alteração desses arquivos.

## Limitações

- C#/Unity, migração em disco, replay/golden em execução, PlayMode, captura,
  P21/P03 e build Windows ainda **não certificados**. Memória comprometida
  82–86% durante o trabalho; guarda 80% mantida, sem encerrar apps do dono.
- Não há PNG/vídeo novo nesta entrega. Capturas equivalentes de goblins,
  insetos gigantes e mortos-vivos dependem de margem e runner gráfico.
- A escolha conserva a inconsistência histórica do save antigo, explicada
  na UI; não corrige retroativamente inimigos desse save. Coerência é opt-in
  na criação nova, nunca migração silenciosa.
- Arte de inimigos é a existente, não um novo kit final. EN com revisão
  humana pendente; Android/iOS [não validado em dispositivo].

Checkpoint anterior: `checkpoint-pre-v086-world-threat` (3298809).
Branch: `feat/world-threat-encounters`. Estado completo e cinco passos:
`Docs/0.86.0/CHECKLIST.md`.
