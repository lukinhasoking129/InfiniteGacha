# v0.77.0 — prólogo integrado ao novo jogo

O prólogo entra após os dois quadros de abertura, antes da primeira invocação.
Não muda as etapas numéricas do FTUE nem força contas antigas a refazer a vila.

## Mudanças

- Transição contextual e batalha real reaproveitada, entrada direta do FTUE.
- Checkpoint e resultado independentes de tutorial legado; derrota não ressuscita.
- Salto explícito pula ambos; arquivo da Torre exibe estado e confirmação.
- Sem duplicar a antiga recompensa de 500 gemas: orçamento atual do FTUE mantido.
- Save 46 mantido; marcador aditivo apenas em contas novas.

## Arquivos

Lista final em Docs/0.77.0/FILES.md. Código, testes, runner, textos PT/EN,
versão do player, decisões e checklist, sem modificar arte protegida.

## Testes e limitações

- Domínio novo PASS 45; PlayMode mouse/toque simulado PASS 35 cada;
  bot FTUE de conta nova PASS 67, prólogo e cinco replays reais conferidos.
- PlayMode gráfico PASS 174: 35 capturas em cinco tamanhos, sete estados;
  entrada integrada, confirmação de pulo e arquivo concluído na Torre.
- 53 métodos de regressão headless distintos + gráfico específico;
  núcleo PASS 505, P02 intacto, P21 PASS 57.552 (hash anterior preservado).
- Build Windows Succeeded, 0 erros / 0 avisos, em
  Builds/InfiniteGacha-v0.77.0-Windows/InfiniteGacha.exe.
- Save pessoal/backup com SHA256 idêntico; formato 46, nenhum golden regravado.

Resultados/limites completos em Docs/0.77.0/TESTES.md. Android/iOS
[não validado em dispositivo]; proporções mobile são capturas em Windows.
EN com revisão humana pendente. Sem nova sessão no executável, FPS/soak
ou aprovação da arte legada. Dívida geral NavMesh/tempo real registrada:
somente a rua livre do novo prólogo foi isolada do cache da cena.
Rever o arquivo é combate com consequências, não assistir a um vídeo.
