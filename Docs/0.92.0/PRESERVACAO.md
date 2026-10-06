# Preservação / v0.92.0

Branch própria: feat/items-remake-v0920. Checkpoint anterior recuperável:
checkpoint-before-items-remake-v0920 → 06b912d. Não sobrescrever ZIPs/checkpoints.
Alterações preexistentes de render/input e documentos históricos não pertencem
a esta tarefa e foram preservadas fora do commit do remake.

SHA-256 observado antes/depois dos ajustes (sem restaurar saves silenciosamente):

| Arquivo | SHA-256 |
|---|---|
| AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json | 5D9D0AA6CAD3B8764F05C644583224247DD1B7094E71A50716CFC40B3E759202 |
| Mesmo diretório / infinite_gacha_save.backup.json | 04C956604E378C3CCC69C91C244A3E971CABFB136AED545794A1E33E2DF77C62 |
| Docs/0.45.4/golden-baseline.json | 27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11 |
| Docs/Source/Mecanicas_a_gerar.docx | 2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D |

Formato externo 46 permanece. O novo campo itemInventoryPreferences é aditivo,
normalizado ao criar a tela, sem resetar heróis/equipamentos/recursos/replays.
Teste nativo de round-trip preparado, **não executado**; hash de arquivo golden
inalterado não demonstra resultados/replays idênticos após execução.

Fixtures de UI usam o save isolado -infiniteGachaValidation. A comparação roda
regras de Equip/Unequip em cópias, confirmando depois pelos serviços existentes.
Preferências de apresentação não são entrada da simulação nem consomem RNG.

O compilador foi bloqueado antes de iniciar. Nenhum Unity/Blender foi lançado
para forçar a etapa. O dono autorizou validação parcial; não elevar guardas.
