# v0.56.0 — Economia e robustez

- [validado] Diretrizes lidas; checkpoint `checkpoint/economy-before-v056` preserva alterações locais anteriores.
- [validado] Linha de base P02: cinco andares/replays idênticos, sem erro C#.
- [validado] 18.000 pulls, taxas reais, pity contínuo, garantia x10 e curva de EXP: suíte rápida aprovada.
- [validado] Seis campanhas até o bloqueio observado no andar 10; 100 andares independentes e 48 equipes, sem forçar vitória.
- [validado] Transações reais de construção, treino, pesquisa, fabricação, melhoria e manutenção; ações rejeitadas não cobram.
- [validado] Fuzz do serviço real: 180 mutações, fixtures longas e cópia somente leitura do save anterior; checkpoints/replays recuperáveis preservados.
- [validado] Golden econômico e de tempo; gate de build por hash exato das fontes; 56.702 verificações em 74,319 s na rodada rápida.
- [parcial] Runner de uma hora real no player: sessão ainda não concluída.
- [parcial] Suíte completa em execução. Build Windows intermediário aprovado, 0 erros/0 avisos; aguarda rodada final.
- [validado] Relatório com premissas, resultados medidos e prioridades dos softlocks em Docs/Economy/SIMULACAO.md.
- [parcial] Campanha econômica completa 1–100: bots param no 10; tempos superiores são censurados, não estimados como se observados.
- [pendente] Corrigir/decidir riscos P0/P1 registrados, ampliar busca de equipes e corpus histórico de saves.
- [parcial] GC/frame indisponível no player Release; memória/contagens de coleta medidas. Sem certificação FPS/temperatura.
- [pendente] Android sem aparelho/emulador; iOS [não validado em dispositivo].

Limites configurados não são medições; tempo lógico não é tempo real.
