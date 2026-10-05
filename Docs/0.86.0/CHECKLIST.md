# v0.86.0 — checklist da ameaça por mundo

- [validado] Origem única de `save.worldThreat`, somente na criação P17.
- [validado] Dados versionados: 12 famílias, 7 biomas, pesos/referências/chaves
  PT/EN. Auditoria/modelo PASS_DATA_ONLY 402; 300 seeds, 3.000 andares.
- [parcial] Facção com nome/espécie; Torre e três fluxos de dungeon ligados
  na fonte. A regra não é apenas texto: altera archetype/nome/race dos inimigos
  e o spawn consome o archetype do snapshot. Runtime ainda não executado.
- [parcial] Coorte nova predominante e visitante de bioma. Chefes únicos
  existentes conservam suas exceções; mundo legado explicado na UI.
- [validado] Save pessoal/backup intocados; dez snapshots e vinte replays
  existentes lidos apenas para diagnóstico. Checkpoint prévio preservado.
- [parcial] Migração conservadora/campos aditivos/envelope 46 implementados;
  teste de roundtrip em disco isolado, recursos e histórico preparado.
- [pendente] V086DomainChecks (120 mundos/inimigos reais/dungeons/replay),
  V086PlayModeChecks, 505+ e suíte integral, P02/P21/P03 em execução.
- [pendente] Compilação runtime/Editor e build Windows 0 erros/0 avisos:
  preflight de memória bloqueou; não existe player novo certificado.
- [pendente] Captura equivalente em três famílias. Runner preparado, nenhuma
  imagem renderizada gerada; aprovação visual não solicitada artificialmente.
- [validado] Sem pacote novo, arte externa ou caminho gráfico protegido editado.
- [parcial] Traduções EN produzidas com marca de revisão humana pendente.
- [pendente] Android/iOS [não validado em dispositivo].

## Riscos

Guarda de memória bloqueou execução; pode haver erro de compilação/runtime
que só o runner revelará. Espécies/variantes afetam táticas e dificuldade
nos **mundos novos**; a curva nova precisa da amostragem real e P21, além do
modelo de dados. Identidade persistida é autoridade; não editar retroativamente
IDs/ordem das tabelas v1 para corrigir um save. Saves antigos não recebem a
coerência total — decisão explícita, não bug de migração esquecido.

## Como testar em cinco passos

1. Com margem de RAM (<80% comprometida, ≥4 GiB livres), execute
   `Tools/CompileHeroRosterManaged.ps1 -Version 0.86.0`.
2. Execute `Tools/CheckWorldEncounterData.ps1 -Samples 300`; depois
   `Tools/ValidateWorldEncounters.ps1 -FullSuite` para testar código real,
   migração isolada, encontros e replays. Não use save pessoal para teste.
3. Com margem gráfica, rode `Tools/ValidateWorldEncounters.ps1 -CaptureUI`:
   o runner cria mundos equivalentes de goblins/insetos/mortos-vivos e
   registra perfil declarado e combate em `Captures-<data>/`.
4. Em conta nova separada, abra o dossiê e compare nome da facção/família
   com unidades dos andares 1–10; teste diária/semanal/exploração. Reentre
   no mesmo andar e confirme níveis/status/posições iguais.
5. Carregue uma **cópia** do save anterior, confira aviso de legado, recursos,
   andares/replays intactos; finalize `-BuildWindows` e verifique o executável.
