# Preservação

Branch: feat/items-polish-v0921. Tag anterior: checkpoint-before-items-polish-v0921
(d90ae11). Nenhum ZIP/checkpoint anterior sobrescrito. Arquivos já modificados
pelo dono, incluindo imagens históricas e configurações não relacionadas, não
fazem parte deliberadamente desta revisão.

Checkpoint do candidato: tag `candidate-items-polish-v0921` na mesma branch.
Não equivale a aprovação artística; a galeria fica disponível para revisão.

Save pessoal antes/depois dos primeiros testes nativos:
`05A7E85913A75F7B6C797FADDAF7DF70615F873E3915BD53A89708CC2EF4CB49`.
Backup: `E65992B3059A186FB4E791CA46CFBAFF3E1DFA8F662C0388301741557D9C825F`.
Esses valores foram medidos nesta sessão; não se usam os hashes antigos da
v0.92.0, pois o dono pode jogar entre tarefas. Todos os testes usam
`-infiniteGachaValidation`, sem gameplay no save pessoal.

Formato externo 46 mantido; preferências já existentes conservadas. Ranks,
equipamentos, vínculo, escrow, materiais e RNG não alterados pelo polimento.
Mesmo agrupamento anteriormente salvo permanece; apenas novos padrões e
Restaurar padrão usam grade sem agrupamento.

Golden P02 executado com sucesso: cinco andares/replays, dez entradas e 188
golpes observados; hashes continuam idênticos, sem regravar o baseline.
Ver logs em HostChecks. Fontes do documento e arquivos protegidos preservados.

Conferência final dos mesmos quatro arquivos em `preservation-final.csv`.
Resultados consolidados de 97 métodos em `regression-final.json`; tentativas
anteriores falhadas não foram apagadas. Logs históricos gerados novamente
fora de Docs/0.92.1 não entram deliberadamente no commit desta tarefa.

Guardas mantidos: máximo 80% comprometido, reserva 4 GiB, processo Unity até
5 GiB, dois workers. Não se encerraram programas do dono nem aumentaram limites.
