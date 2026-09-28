# v0.56.0 — Economia e robustez

- [validado] Diretrizes lidas; checkpoint `checkpoint/economy-before-v056` preserva alterações locais anteriores.
- [validado] Linha de base P02: cinco andares/replays idênticos, sem erro C#.
- [validado] 18.000 pulls, taxas reais, pity contínuo, garantia x10 e curva de EXP: suíte rápida aprovada.
- [validado] Seis campanhas até o bloqueio observado no andar 10; 100 andares independentes e 48 equipes, sem forçar vitória.
- [validado] Transações reais de construção, treino, pesquisa, fabricação, melhoria e manutenção; ações rejeitadas não cobram.
- [validado] Fuzz do serviço real: 180 mutações, fixtures longas e cópia somente leitura do save anterior; checkpoints/replays recuperáveis preservados.
- [validado] Golden econômico e de tempo; gate de build por hash exato das fontes/dados; 57.349 verificações em 116,064 s na rodada final rápida.
- [validado] Runner de uma hora real no player: 3.601,622 s, 20 ciclos, 34.661 frames renderizados; limites de crescimento aprovados.
- [validado] Capturas reais do Nexus, combate e equipamentos em 1920×1080, sem alterar UI/cenas/arte.
- [validado] 53 etapas da suíte existente/nova aprovadas, incluindo os 505 checks de domínio, PlayMode e toque simulado.
- [validado] Build Windows final aprovado, 0 erros/0 avisos; suíte fecha com 54 etapas e 0 falhas após repetir o build bloqueado pelo player ativo.
- [validado] Save e backup pessoais preservados byte a byte (SHA256 antes/depois em save-integrity.json); formato 41 mantido.
- [validado] Relatório com premissas, resultados medidos e prioridades dos softlocks em Docs/Economy/SIMULACAO.md.
- [parcial] Campanha econômica completa 1–100: bots param no 10; tempos superiores são censurados, não estimados como se observados.
- [pendente] Corrigir/decidir riscos P0/P1 registrados, ampliar busca de equipes e corpus histórico de saves.
- [parcial] GC/frame indisponível no player Release; memória/contagens de coleta medidas. Sem certificação FPS/temperatura.
- [validado] APK Android IL2CPP/ARM64 gerado: 0 erros, 0 avisos; não instalado/testado em aparelho.
- [pendente] Android sem aparelho/emulador; iOS [não validado em dispositivo], sem Mac/conta Apple.

Limites configurados não são medições; tempo lógico não é tempo real.
