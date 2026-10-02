# v0.71.0 — Gemas e limites de produção

01/10/2026. Branch `feat/economy-production-caps`; segurança:
`checkpoint-pre-v071-economy-production` em `fd27af5` (v0.70.0).

- [validado] P00/DOCX e diagnóstico antes de editar; baseline P21 completa:
  57.349 checks, 107,197 s dentro do teste, `Economy/v0.70.0/result.json`.
- [validado] Novo ritmo projetado: Avançada 500 gemas em 8 dias no andar 8,
  7 dias nos 26/56 (antes 25/22/16), com reserva para gastos. Modelo de
  40 minutos/sessão, não medição humana. 203 checks de curva/ritmo.
- [validado] Torre/contrato/diária/semanal/farm e três feitos de conta ajustados.
  Buckets UTC compartilhados, pagamentos de feitos idempotentes, sem gemas
  por herói/cópia; taxas e custos de invocação/garantia inalterados.
- [validado] Matriz de 1.400 combinações para sete instalações, dez níveis,
  profissional sim/não, dois modos e cinco dificuldades, com disponibilidade.
  `production-ceilings.csv`; tabela legível em `Balance/PRODUCAO-v0.71.0.md`.
- [validado] 5.384 checks V071, incluindo ausência no farm sem perder ofício:
  perfeição manual/automático em equipamentos e
  poções, preview, rank/sufixo, profissional local/ausente em missão, materiais,
  aptidão, bolsa, refeições, ascensão de rank, gemas e migração de fixture v070.
  Forja nv.1 sem trabalhador + Ultra Inferno perfeito = **D**, não D++/Z.
- [validado] Código limita produção futura, não carga de itens existentes.
  Item Z antigo é preservado; schema 46, sem novas propriedades de save.
- [validado] P21 candidato registrou golden revisado deliberadamente:
  57.551 checks; gemas positivas dos seis percursos 622 → 874. CSVs de
  invocações, equipes, fuzz e timing idênticos. Histórico v056 não sobrescrito.
- [validado] V070 (217 checks), V069 (65 checks), V068 e V067 executados no
  Unity headless; dois erros antigos de fixture corrigidos somente nos testes.
- [validado] Regressão headless disponível passou, incluindo original 505,
  V0452 (V034/35/37/38/39), P02, conteúdo, localização (9.260), mobile, som,
  feitos, morte, pesquisa, progressão, dungeons e bots FTUE/novos saves.
  P21 comparação final 57.552 checks após presença em farm; golden P02 novamente
  idêntico (5 andares/replays). Índice final: 42 entry points aprovados e build
  parcial em `headless-latest-results.json`; detalhes em `TESTES.md`.
- [validado] Compilação gerenciada runtime/Editor 0 erros/avisos na primeira
  candidata; não substitui o build final do Unity.
- [parcial] Limite mostrado no preview e recompensa no painel de feitos;
  código integrado. Disposição/clareza final não conferidas por captura.
- [parcial] Build Windows final gerado (306.704.423 bytes), 0 erros e
  **2 avisos**: cada cena tenta atualizar sondas de iluminação sem GfxDevice
  no `-nographics`. O gate estrito retornou 1 corretamente, não sucesso pleno.
  Não houve supressão de warnings/mudança de iluminação. Executável em
  `Builds/InfiniteGacha-v0.71.0-Windows/InfiniteGacha.exe`. **Não certificado
  quanto a zero avisos, gameplay/render do executável ou dispositivos.**
- [pendente] Capturas/PlayMode gráfico: suspensão mantida a pedido do dono.
  Nenhuma captura antiga usada como prova desta versão.
- [pendente] Android em aparelho/emulador; iOS [não validado em dispositivo].
- [pendente] Ritmo com humanos, gastos reais de pesquisa e retenção; risco de
  farm sem teto da Torre preservado e explícito no relatório econômico.
- [pendente] Revisão humana das traduções EN (duas chaves em REVIEW.csv).

## Segurança

Save pessoal e backup não são destino de validação. Hash de entrada:
`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
Save e backup confirmados inalterados após build final, ambos com esse hash.
Sem mudança em arte protegida,
InputManager.asset preexistente, pacotes, arquivos Blender ou ZIPs antigos.
Importadores dos `.meta` v070 normalizados pelo Unity sem mudar GUIDs.
Processos sequenciais, dois workers, limites 80% commit/4 GB livres/5 GB Unity.

## Testar em 5 passos

1. Abra uma cópia do save e compare saldo, heróis, equipes e um item antigo
   de rank alto; o formato continua 46 e esse item não deve mudar de rank.
2. Na Forja nv.1, sem trabalhador, escolha material alto e manual Ultra
   Inferno. Confira o teto D no preview; perfeição não deve produzir acima dele.
3. Designe um artífice à instalação correspondente, melhore seu nível e
   compare o preview; repita para Carpintaria, Alquimia/Salão e Reforço.
4. Complete diária/semanal e contrato; confira 24/dia, 84/semana e a curva
   do contrato. Farm/conclusão dividem o teto; feito da conta só paga uma vez.
5. Execute `Tools/ValidateEconomyProduction.ps1 -FullSuite -BuildWindows`,
   com margem de memória. Build headless retorna 1 pelos dois avisos de iluminação
   documentados; não equivale a falha de compilação. Consulte CSVs e GEMAS.md; não use
   `-RecordReviewedGolden` no rerun (registro novo deliberado já existe).

Cozinha/Reforço não têm minijogo manual: a matriz informa indisponível.
Não foram adicionados modos/mecânicas para fabricar combinações inexistentes.
