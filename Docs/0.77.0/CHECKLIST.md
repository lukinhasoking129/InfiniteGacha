# v0.77.0 — prólogo no início da conta

- [validado] Abertura → vila em chamas → invocação → construção → equipe → Torre.
  Bot de conta nova completou o percurso até o gancho do andar 5, sem atalho.
- [validado] Entrada automática contextual, sem visitar a aba Torre; batalha
  real em PlayMode, 145 ticks na seed 810, com replay conferido.
- [validado] Arquivo antigo indica concluído/pulado/encerrado/opcional,
  com confirmação antes de rever. Não parece uma missão normal pendente.
- [validado] Pular tutorial também pula prólogo pendente; sem prêmio ou
  ressurreição. Retomar dicas não obriga a refazer o encontro pulado.
- [validado] Save 46: campos aditivos; contas antigas conservam sua etapa.
  Checkpoint da batalha e conclusão persistem; save pessoal/backup intactos.
- [validado] Domínio PASS 45, PlayMode mouse/toque simulado PASS 35 cada;
  bot FTUE de produção PASS 67; núcleo existente PASS 505 e P02 preservado.
- [validado] PlayMode gráfico PASS 174; 35 capturas, cinco resoluções.
  Novos modais sem falha de texto/targets/sobreposição; galeria REVIEW.html.
- [validado] 53 métodos headless distintos mais o gráfico específico;
  P21 PASS 57.552, trilha/tempo até andar preservados. Nenhum golden regravado.
- [validado] Build Windows Succeeded, 0 erros / 0 avisos; executável em
  Builds/InfiniteGacha-v0.77.0-Windows. TESTES.md e build-result.txt registram a prova.
- [parcial] Android/iOS [não validado em dispositivo]; sem hardware disponível.
- [pendente] Revisão humana EN, desempenho/soak e acabamento da arena
  legada. Fora do escopo desta integração; sem nova arte protegida.

Arte protegida, raridades, regras de morte e checkpoints anteriores preservados.

## Como testar em cinco passos

Use uma conta/perfil de QA separado: **Novo Jogo substitui a campanha daquele
perfil**. O runner automático usa slot temporário e não toca o save pessoal.

1. Na cena GachaDemo/build 0.77.0 de QA, escolha Novo Jogo.
2. Avance os dois quadros da abertura; a entrada da vila aparece sozinha.
3. Entre na vila e confirme o briefing; acompanhe o combate automático.
4. Volte à base e siga a dica de invocação; depois construção/equipe/Torre.
5. Abra a Torre após o tutorial e confira JÁ CONCLUÍDO + confirmação para
   rever. Em outra conta de teste, confirme Pular tutorial antes da vila e
   confira PULADO NO TUTORIAL. Cancelar o pulo não pula nada.

Automático: `Tools/ValidatePrologueFlow.ps1 -FullSuite -CaptureUI -BuildWindows`
(Unity fechado; watchdog sequencial, não afrouxar limites). Detalhes em
TESTES.md; diagnóstico/decisões em DIAGNOSTICO.md e ../Decisions.md.
