# Checklist — v0.73.0

- [validado] Baseline C# + 505 checks legados e golden P02 em cinco andares
  executados antes da mudança. Checkpoint anterior, branch própria.
- [validado] Regra principal–anexo, anexo–anexo e cadeia; negativos diagonal,
  rede alheia, isolamento e receita incompleta. Oficina e Salão Mágico.
- [validado] Reserva de anexos + área fundida; 12 ordens de sete construções
  não relacionadas e montagem/fusão real das duas receitas, domínio v073.
- [validado] Principais nível 1, múltiplas seções, rotação, base lotada,
  customizador bloqueado, preservação de escolha manual e dado órfão.
- [validado] Reload da sugestão, zero mutação/RNG na consulta; leitura de
  cópia do save pessoal/backup e formato 46 mantido.
- [parcial] Entry point real de construção/ghost/confirmar exercitado em
  PlayMode sem GPU. Raycast mouse/toque e aparência não foram validados.
- [validado] Regressão headless: 43 métodos distintos, incluindo os 505
  checks legados, golden P02 e P21 (57.552 verificações). Domínio novo: 407;
  integração PlayMode sem GPU: 23. Hash econômico e replays preservados.
- [parcial] Executável Windows gerado: 0 erros, 2 avisos de Ambient/Reflection
  Probe com NullGfxDevice. O gate estrito saiu 1; não aprovado como zero avisos.
- [pendente] Capturas de layout. Suspensão gráfica prévia respeitada; runner
  opt-in disponível. Não há imagem nova nem certificado de FPS.
- [pendente] Android/iOS [não validado em dispositivo].
- [validado] Nenhuma dependência, alteração de arte protegida ou expansão de
  mecânica/custo. Reservas transitórias, sem reset de construções existentes.

## Como testar em cinco passos

1. Abra `GachaDemo` no Unity ou build v0.73.0, usando campanha de teste —
   não altere o save pessoal para executar os checks.
2. Deixe Arsenal nível 2, construa pelo menos cinco instalações alheias
   automaticamente e observe espaço ainda livre junto à rede.
3. Construa Forja, Carpintaria e Reforço; confirme Oficina. Teste também
   Pesquisa Mágica + Alquimia + Biblioteca e a fusão em Salão Mágico.
4. No customizador, faça uma cadeia principal–anexo–anexo; verifique que
   canto/diagonal e edifício alheio não substituem ligação válida.
5. Reabra a campanha e execute `Tools/ValidateFusionPlacement.ps1 -FullSuite`.
   As capturas exigem `-IncludeGraphics` somente após liberar gráficos.

Relatório e causas dos avisos em `TESTES.md`; manifesto em `FILES.txt`.
