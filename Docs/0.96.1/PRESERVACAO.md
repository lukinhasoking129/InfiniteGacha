# Preservação

Observação inicial e verificação leve final em 08/10/2026: save e backup
pessoais possuem o mesmo SHA256, sem alteração:

`589B1B0AE596F8DB02C8ACFEA2F8C8DD7AF4DE10A912989185AC27E10CDB7501`.

O hash encontrado nesta tarefa difere do observado em versões antigas porque
o dono jogou entre entregas. Não restauramos dados antigos sobre o progresso atual.
O envelope permanece 46; não há migração de formato nesta revisão.

Golden histórico intacto:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
O teste nativo passou nesta tarefa, antes dos ajustes finais do layout.
Não foi alterada nenhuma regra de combate, RNG, economia, treino ou navegação.

Tag anterior: `checkpoint-before-base-hud-v0961`, em `36ba20f`.
Branch: `feat/base-hud-polish-v0961`.
Checkpoint da entrega parcial: `checkpoint-base-hud-v0961-partial`.

Sem remover builds/ZIPs/checkpoints nesta etapa. Arquivos preexistentes de
InputManager, renderer High, auditoria e relatórios de outras versões não
foram revertidos nem incluídos deliberadamente no commit desta tarefa.
Evidência de hashes em LightChecks/20261008-103810/result.json.
