# Desempenho — medições pendentes

O PC ultrapassou o guard de 80% de memória comprometida antes da compilação.
Última consulta do host nesta sessão: 83%, 7.819 MiB disponíveis. Isto é uma
amostra do **host**, não consumo do jogo ou benchmark. Não encerramos programas
do dono nem aumentamos limites. Ele optou por validação parcial.

| Operação | Antes | Candidato v0.92.0 | Onde medir |
|---|---|---|---|
| Abertura / 10, 50, 200, 500 equipamentos | Não medido | Não medido | V092PlayModeChecks / ui-benchmark.csv |
| Scroll e recorte | Não medido | Não medido | Mesmo runner, scroll_dispatch |
| Filtragem | Não medido | Não medido | Mesmo runner + V092DomainChecks |
| Troca de aba | Não medido | Não medido | Mesmo runner |
| Memória / alocações / células ativas | Não medido | Não medido | Mesmo runner |
| FPS / CPU / GPU no executável | Não medido | Não medido | Runner P03, depois de build validado |

O CSV de UI registra chamadas síncronas no Editor e alocações daquela thread;
scroll_dispatch não inclui todo o quadro/render. query-benchmark.csv mede
somente projeção/query. Nenhum dos dois certifica FPS do executável ou aparelho.

Mudanças de custo verificáveis **na fonte**, ainda sem medição de redução:

- Coleção conserva apenas células e cabeçalhos próximos da viewport.
- Ícones são uGUI; não há câmera ou RenderTexture ativo por célula.
- Sem scanner periódico de tema; aplicação na criação/mudança de estado.
- Labels de localização são cacheados por snapshot; binding compara campos,
  sem concatenar assinatura por célula em todo scroll.
- Query reutiliza lista/comparador e chaves de grupo. Projeção, menus e resumo
  ainda alocam ao mudar dados/seleção; **não é “GC zero”**.

Antes/depois precisa usar fixtures iguais e isoladas. O modo antigo permanece
somente com -infiniteGachaValidation -items92Baseline. Captura desse modo deve
ir a uma pasta nova, nunca sobrescrever arquivos históricos. Não usar save real
nem aumentar capacidade do jogo para montar as amostras.

Runner: Tools/ValidateItemInventoryRemake.ps1 -FullSuite -CaptureUI -BuildWindows.
O guard deve voltar a permitir a execução por mudança real do estado do host.
