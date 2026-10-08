# Preservação e determinismo

- Branch: `feat/base-hud-remake-v0960`.
- Checkpoint anterior: `checkpoint-before-base-hud-v0960`, commit `1e933a1`.
- Checkpoint da entrega parcial: `checkpoint-base-hud-v0960-partial`.
- Envelope de save permanece 46; preferências de HUD são um campo aditivo opcional.
- Nenhuma fórmula, taxa, custo, XP, inventário, combate ou navegação de residentes foi alterada.
- As ações de construção, edição, equipe e câmera delegam aos serviços existentes.
- Os widgets de atividade só consultam estado/prazo; fechá-los não para farm/treino/pesquisa.
- Não houve edição em Assets/Art, Assets/Scripts/Visuals, Tools/Blender, Tools/URP,
  ManhwaCharacter.shader ou Materials/Characters. Alterações preexistentes fora
  desta tarefa não devem ser incluídas no commit do HUD.
- O workspace também contém alterações de `GameRenderer-High.asset`,
  `InputManager.asset`, relatórios/capturas antigos e remoções de release notes
  anteriores. Esses arquivos não integram o commit do HUD nem foram restaurados
  ou apagados. A validação/build usa o estado atual compartilhado do workspace;
  não equivale a certificar uma instalação limpa sem esses ajustes.

## Hashes SHA-256

Medição inicial e conferência final em 08/10/2026 retornaram os mesmos hashes:

| Arquivo | SHA-256 |
|---|---|
| Campanha pessoal `infinite_gacha_save.json` | `2332AF1957529295D2E05A154A932EF0A2097F90BC5654DD946ABAF6EFBBEF8A` |
| Backup pessoal `infinite_gacha_save.backup.json` | `2332AF1957529295D2E05A154A932EF0A2097F90BC5654DD946ABAF6EFBBEF8A` |
| `Docs/0.45.4/golden-baseline.json` | `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11` |

O golden master executado novamente em 08/10/2026 passou nos cinco andares de referência
e replays: 10 entradas e 188 golpes observados. Não foi recapturado um golden
novo para mascarar mudança de comportamento.

## Compatibilidade coberta

Verificações de domínio leem um JSON legado sem preferências e fazem round-trip
do esquema 46, conservando ouro, gemas, RNG e heróis do fixture. Isso comprova
defaults aditivos, não todas as versões possíveis de save em disco. A suíte
histórica contém os testes existentes de migração/recuperação; consultar o
relatório final por método para saber quais terminaram nesta versão.

Os processos Unity recebem a flag de validação e os testes de HUD usam store
isolado temporário. O fixture precisa religar InventoryManager após abrir esse
store, pois o componente nasceu antes da troca de save. Essa correção é somente
de teste e não modifica o inventário de produção.
