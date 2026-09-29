# v0.61.0 — Dungeons e exploração

Não é certificação de dispositivo nem de economia 1–100. Evidências em
`VALIDATION.md`, `suite-results.json` e na galeria `REVIEW.html`.

- [validado] Checkpoint v0.60.0 e branch própria; save pessoal não utilizado nos testes.
- [validado] Fonte DOCX lida sem alteração; regras conflitantes registradas em Decisions.
- [validado] 1.211 checks de domínio: UTC/data/semana, cinco tipos, retorno vazio/raro,
  carteiras, reserva de roster, farm junto à Torre, segurança e migração aditiva.
- [validado] Semanal após o 20 com portal, mais depósitos e gemas limitadas;
  bots de domínio entregam 20/20. Layout próprio não herda coordenadas da Torre.
- [validado] Exploração autônoma: orçamento individual, foco, tempo por informação,
  retorno variável, tesouros internos e relatório persistido.
- [parcial] Regiões adjacentes têm custo de caminhada no modelo abstrato;
  não há mapas 3D interligados visitáveis nesta entrega.
- [validado] Pedra de Advento: inventário persistente e marcador de uso futuro;
  impedida na fabricação/alquimia/consumo, sem função inventada.
- [validado] Farm reserva grupo fixo sem remover ofícios, deposita periodicamente,
  mantém RNG e estado da missão principal; catch-up limitado a oito horas.
- [parcial] Gemas: limites em dados; amostra medida de exploração em CSV.
  Escassez global conflita com recompensas integrais em replays ilimitados.
- [validado] Golden P02 preservado nos andares 1, 2, 5, 10 e 20, sem regravar referências.
- [validado] Golden econômico histórico preservado: 57.349 verificações; não
  certifica equilíbrio/escassez da coorte nova.
- [validado] Suíte consolidada: 72 execuções aprovadas, com repetição dos casos
  corrigidos e dos gates afetados, sem atualizar golden masters.
- [validado] Build Windows v0.61.0: zero erros, zero avisos no BuildReport.
- [validado] Executável iniciou e concluiu o smoke de áudio/eventos isolado:
  saída real medida, limite de vozes respeitado e RNG da campanha preservado.
  Não equivale a certificar gameplay completo ou FPS do dispositivo-alvo.
- [validado] PC e TouchSim: 12.675 verificações por modo, dez resoluções,
  PT/EN/pseudo, bot no NavMesh nativo entregando 20/20 e retorno por botão real.
  O desvio local elimina o impasse observado entre coletores; colisão permanece ativa.
- [pendente] Android/iOS [não validado em dispositivo]. Nenhum aparelho/Mac disponível.
- [parcial] Proteção de relógio: high-water + monotônico de sessão, sem garantia
  contra adulteração para a frente em um jogo totalmente offline.
- [parcial] EN usa traduções por IA, revisão humana pendente; nomes antigos de
  materiais/biomas ainda podem aparecer em português.
- [pendente] Aprovação artística e certificação de FPS/hardware-alvo fora desta tarefa.
