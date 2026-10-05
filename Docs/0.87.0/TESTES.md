# Verificação — v0.87.0

## Provas funcionais

| Execução | Resultado observado |
|---|---|
| Compilação gerenciada inicial runtime/Editor | 0 erros e 0 avisos |
| V087DomainChecks.RunBatch (191843) | PASS 44 |
| V087PlayModeChecks.RunHeadlessBatch (191956) | PASS 35 |
| V087PlayModeChecks.RunBatch (191317) | PASS 491; 20 capturas |
| GachaDomainChecks.RunBatch (192027) | 505 verificações-base aprovadas; extensões no arquivo domain-checks.txt |
| V0454GoldenMasterChecks.RunBatch (192049) | 5 andares/replays idênticos; 10 entradas e 188 golpes observados |
| V056DomainChecks.RunBatch (191424) | PASS 57.552 em 106,60 s; golden de economia preservado |
| Suíte histórica + recentes | 82 métodos distintos aprovados no último resultado; 106 execuções, incluindo retestes |
| Build Windows inicial (182207) | Reprovado: evidência de economia da nova versão ainda ausente; 2 erros, 0 avisos |
| Build Windows final (191650) | Succeeded; 0 erros, 0 avisos no BuildReport; 307.171.559 bytes |

Horários são de 05/10/2026 no host. Execuções e saídas nativas em HostChecks/;
o runner registra o plano e cada método em Regression-20261005-182114/result.json.
Consolidação final em REGRESSAO.md e regression-final.json; a última rodada nova
é Regression-20261005-191316/result.json. As 14 tentativas reprovadas permanecem
no histórico, não foram apagadas ou contadas como PASS.
Um PASS escrito antes de interrupção não vale como processo aprovado: exigir exit 0
e StopReason nulo no resultado do guarda. Build não é validado só por compilar C#.

## Cobertura do pedido

- Assentamento real da Torre com subida (8 → 9), habilidade realmente desenvolvida
  por HeroDevelopmentRules e caso sem novidades. Fixtures isoladas de teste;
  não foram inseridas habilidades artificialmente nos três casos de PlayMode.
- Coleta diária/semanal e exploração ativa; região de exploração usa seu marco
  de dez andares, não o índice técnico do combate.
- Exploração delegada com relógio de teste, devolução de carteira separada,
  idempotência do retorno offline e fila de dois recibos.
- Diferença de habilidade 2 → 3, nova combinação, morte, item e material obtido.
- Nenhum herói inalterado aparece; mortes não viram “sem novidades”.
- Continuar por mouse, pointer de toque simulado e Submit de teclado; foco
  permanece no modal. Raycast das capturas não está obstruído.
- Reabrir com recibo persistido; confirmar uma única vez; não repetir créditos.
- Clone do save pessoal anterior: ouro, gemas, roster, inventário e replays
  preservados; formato 46; sem recibos retrospectivos. Original somente lido.
- Envelope 46 autossuficiente sem o campo novo: migração não exige save privado em CI.
- Derrota e morte permanente aparecem no recibo, sem restaurar heróis.
- Cena da campanha/atalho de diálogo aguardam reconhecimento; depois retomam.
- RNG da campanha e checksum da simulação não são alterados pelo resumo.

## Capturas e limites

Cinco casos × quatro proporções: 1280×720, 1920×1080, 2520×1080 e 2556×1179.
Testes do layout validam altura de textos, chaves resolvidas e botão Continuar.
Inspeção visual de subida, habilidade, estado neutro e exploração aprovada;
galeria REVIEW.html. Scroll mantém listas longas navegáveis.

Não são capturas de aparelhos Android/iOS. Safe area usa o componente existente;
notch real, leitores de tela, escala máxima de fonte, tablet e gameplay prolongado
não certificados neste pedido. EN: revisão humana pendente; descrições de skills
antigas mantêm a tradução literal já disponível. Não medido: FPS/GC/GPU desta tela.
Não retomada a suíte gráfica global suspensa pelo dono.
Build gerado em Builds/InfiniteGacha-v0.87.0-Windows/InfiniteGacha.exe; UI testada
em PlayMode nativo no Windows, sem nova sessão manual longa no executável.
Editor pode emitir diagnósticos de varredura de assemblies/avisos intencionais
dos testes de save corrompido; o número 0 de avisos acima é do BuildReport.

## Falhas preliminares corrigidas, sem ocultar histórico

1. Uso inicial de propriedade inexistente FontScale: corrigido para FontPercent.
2. GUIDs .meta novos com 34 dígitos: corrigidos para 32, sem referência de arte.
3. Fixture no nível 1 subia várias vezes: passa a usar nível 8 para separar os casos.
4. Ícone MaskableGraphic sem CanvasRenderer: RequireComponent e teste Unity nativo.
5. Câmera de captura ainda apontava para RT ao liberá-la: desvincular antes de Release.
6. Exploração mostrava andar técnico 2 em vez da região 10: corrigido/testado.
7. Primeiro build não tinha evidência P21 da versão: runner passa a executar o
   gate de economia antes do build, sem ignorar a proteção.
8. V074/V075 presumiam que o save pessoal só possuía coortes antigas: agora
   comparam as versões realmente persistidas antes/depois de Upgrade.
9. V085 chamava SendMessage em objeto inativo de EditMode: o callback é exercido
   explicitamente nesse teste; 500 ciclos automáticos de PlayMode continuam passando.
10. V086 criava a identidade nova após congelar os andares do mundo antigo.
    Fixture corrigida para a ordem de produção; migração separada continua congelada.
    Seu teste de migração também omitia missionInProgress/normalização de Save:
    comparar snapshots efetivamente persistíveis, sem trocar goldens.

## Segurança e preservação

828 amostras dos guardas: mínimo 7.015 MB livres, máximo 79% comprometido,
Unity privado máximo 2.947 MB. Limites mantidos (4 GiB/80%/5 GiB/dois workers).
São métricas do host, não orçamento de memória/FPS certificado do jogo.
Save pessoal/backup/golden continuam com hashes de PRESERVACAO.md.

## Reproduzir

`pwsh -File Tools/ValidateMissionSummary.ps1 -FullSuite -CaptureUI -BuildWindows`

Dois workers; abaixo da prioridade normal; mínimo 4 GiB RAM livre,
máximo 80% comprometido e 5 GiB privados Unity. Sem matar aplicativos do dono.
Arte protegida, pacotes e lógica de resultados não foram substituídos.
