# Checklist — v0.75.1

- [validado] Checkpoint v0.75.0 preservado e branch própria.
- [validado] Bug reproduzido antes da mudança pelo primeiro clique real.
- [validado] Correção estreita da notificação de roster e atualização in-place.
- [validado] PlayMode sem GPU PASS 429: cinco cliques por trilha/instalação, valores,
  OnDisable, IDs, eventos do mundo, falha sem gemas e passagem de nível.
- [validado] PlayMode gráfico PASS 511; callbacks de mouse/toque simulado e
  raycasts desobstruídos. Sequência de três capturas reais em Captures e REVIEW.html.
- [validado] 48 métodos headless + 1 gráfico distintos aprovados (49),
  baseline 505, P21 57.552, goldens P02/P21 idênticos. Save/backup intactos.
- [validado] Build Windows com renderer: 0 erros / 0 avisos; gate estrito
  aprovado. Builds/InfiniteGacha-v0.75.1-Windows/InfiniteGacha.exe gerado.
- [pendente] Android/iOS [não validado em dispositivo].

Captura restrita à tela de pesquisa em 1536×864; não certifica todas as
resoluções/telas, gameplay longo ou desempenho. Duas tentativas gráficas
iniciais falharam por clicar no mesmo frame de atualização do layout;
o runner aguarda um frame após selecionar a construção. Não se alterou
raycast/callback de produção para mascarar o diagnóstico.
Não há benchmark novo ou execução manual longa do player; aprovação da
compilação não é certificação de hardware-alvo. Nenhum pacote/arte protegido
foi alterado; custos, eficiência e formato de save 46 foram preservados.

## Como testar em cinco passos

1. Numa campanha de teste, abra a Pesquisa de um Laboratório com pesquisador.
2. Selecione uma trilha desbloqueada e confira saldo/pontos iniciais.
3. Aloque cinco vezes sem reabrir a aba; cada compra custa 10 gemas e aplica
   a eficiência mostrada, inclusive o acúmulo de pontos extras.
4. Passe de nível ou tente sem gemas: feedback e painel devem permanecer;
   VOLTAR e a navegação explícita continuam fechando normalmente.
5. Execute Tools/ValidateResearchPanel.ps1; use -FullSuite para regressão,
   -CaptureUI para as três capturas e -BuildWindows para o gate do build.
   -GraphicsBuild habilita o renderer na compilação, com o mesmo watchdog.
