# Medição e limites

O catálogo comercial real contém 11 livros e oito presentes. Não foi expandido
para benchmark. Células são criadas por ID e reutilizadas; o seletor de
destinatários recicla somente uma janela visível, sem modelo/câmera/RT.

Runner `V097PlayModeChecks` mede chamadas de atualização do catálogo, troca, consulta e
seletores isolados de 10/50/200/500 vivos. CSV `ui-metrics.csv`, quando gerado,
tem duração do método no Editor, memória managed e quantidade de células
ativas. Não é GC/frame de player, Profiler GPU ou certificação P03.
`refresh_catalog` não é a abertura completa da tela nem o tempo até renderizar
o primeiro quadro. A memória registrada é do processo managed, não o custo
isolado da loja. Setters de scroll não medem a animação de frames seguintes.

O CSV final de chamadas é o headless de15:28 (203 verificações, cena vazia),
não a rodada gráfica intermediária nem o player. Memória é absoluta do
processo, não incremento atribuível ao widget. Nenhuma abertura completa,
scroll por quadros, GC/frame, P03 ou melhora percentual foi certificada.

Baseline gráfico inicial: interrompido por memória; nenhum percentual de
melhoria antes/depois pode ser afirmado. Medidas posteriores sem baseline
equivalente são valores absolutos, não ganho comprovado.

Guardas preservados: 80% de commit, reserva 4 GiB, Unity privado até 5 GiB,
disco livre 10 GiB, dois workers, timeout; sem encerrar programas do dono.
A rodada sem gráficos executa regras ou uma cena vazia para reduzir carga;
não certifica aparência nem dispositivos móveis.
