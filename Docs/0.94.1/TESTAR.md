# Como conferir em cinco passos

Faça a verificação somente quando a máquina estiver dentro do limite de memória.
Não é necessário invocar ou gastar recursos para conferir esta alteração.

1. Abra o jogo/projeto atualizado e vá a Invocar → Heróis.
2. Selecione Comum e confira a composição completa, sem corte no topo/base.
3. Selecione Avançado e Premium; confira os personagens/equipamentos da pintura
   inteiros dentro de sua faixa, sem mostrar as outras bandas do atlas.
4. Compare janela 16:9 e 21:9: a pintura deve conservar proporção, adaptar-se ao
   espaço e não cobrir os textos. Margens são normais; não deve haver zoom extra.
5. Alterne para Equipamentos e volte: showcase/custos permanecem como antes e
   o altar selecionado volta com sua imagem inteira. Envie uma captura do ajuste.

Regressão estreita futura: `Tools/InvokeGuardedUnityCheck.ps1 -Method
V0941DomainChecks.RunBatch -Version 0.94.1 -NoGraphics`. Não executada nesta
rodada por pressão de memória. Teste leve: `Tools/TestSummonBannerFit.ps1`.
