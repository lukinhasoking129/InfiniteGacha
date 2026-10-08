# v0.96.0 — REMAKE 05 / HUD da Base

Entrega com validação parcial em 08/10/2026. Status é evidência, não aprovação
artística do dono. Cenário, gameplay e caminhos protegidos de gráficos preservados.

## Implementação e preservação

- [validado] Branch própria e checkpoint anterior recuperável; alterações alheias preservadas.
- [validado] Cabeçalho local, recursos exatos, ouro sem teto e Praça/conta/Torre separados.
- [validado] Navegação compacta, Mais e ausência de acessos globais redundantes na Base; retorno das outras páginas preserva seleção.
- [validado] Contexto de construção opera pelo ID, com resumo e ações secundárias; APIs/restrições oficiais reutilizadas.
- [validado] Resumo de residente e acesso à ficha existente, sem novo modelo/RenderTexture por widget.
- [validado] Atividades e objetivos consomem dados existentes, sem executar farm/treino/pesquisa no refresh visual.
- [validado] Ajuda e configurações compartilhadas acessíveis dentro da Base.
- [validado] Preferências aditivas persistem; ordem inválida não elimina destinos; restaurar padrão disponível.
- [validado] Câmera e edição continuam com handlers oficiais; controles explícitos de câmera adicionados à apresentação.
- [validado] 1.205 verificações de domínio e 155 verificações funcionais de PlayMode headless no runner corrigido. Contagens incluem repetições, não 1.360 casos independentes de gameplay. Saves sem preferências e JSON com preferências vazias preservam objetivos visíveis por padrão.
- [validado] Compilação managed de runtime e Editor sem diagnósticos de C#; não equivale por si só a um build de jogador.
- [validado] Golden master histórico passou; arquivo de baseline e hashes da campanha pessoal/backup permanecem intactos.

## Cobertura parcial e pendências

- [parcial] Última suíte: 106 métodos cobertos/aprovados dos 111 registrados; sete passaram nesta retomada e 99 reutilizaram evidências aprovadas de runtime inalterado. Um job de FTUE foi interrompido por memória e quatro não foram alcançados. Relatório `regression-20261008-090107.json`; não é suíte final completa.
- [parcial] Rodada nativa anterior passou com 13.593 checks; 98 PNGs válidos permanecem em Captures e seis em Before. É anterior ao ajuste final da altura compacta. Sete PNGs vazios de headless foram separados em Diagnostics, não aceitos como capturas.
- [parcial] Tutorial do zero passou na rodada anterior: bot PC 1.183 e toque 1.195 checks. Nova rodada parou durante PC pelo guarda; não foi repetida. FTUE contém evidência anterior, não execução final do código atual.
- [parcial] Mouse e toque simulado por eventos de UI; não representa gesto/hardware de aparelho real.
- [parcial] Clipping verificado automaticamente nos widgets do HUD; não certifica todos os textos de todos os interiores antigos.
- [parcial] EN/pseudo/fonte 150% inspecionados em capturas da rodada anterior; atualização semântica de idioma também passou no teste funcional atual. Nova captura do contexto compacto ainda pendente.
- [parcial] Métricas de chamadas de HUD no Editor, objetos/câmeras/RenderTextures e memória managed total; sem baseline controlada anterior, sem FPS, CPU/GPU por frame ou GC/frame certificado.
- [parcial] Avisos existentes continuam; toast do fixture comprova apresentação, não uma subida real da Praça.
- [parcial] Build Windows de 07/10 passou com zero erros/avisos, mas é anterior ao último ajuste de altura. O build atualizado não foi alcançado após a interrupção de memória. Ver BUILD.md; não apresentar o executável anterior como certificação do código final.
- [pendente] Novas capturas válidas de edição, câmera, Ajustes e 50 residentes; os PNGs individuais desses estados estavam vazios e foram retirados da galeria. Fluxos têm cobertura funcional, não prova visual atual.
- [pendente] Simulação completa de notch/safe area, cenários claros/escuros e matriz de todos os estados em fonte 80–150%/PT/EN/pseudo. SafeAreaInset existente é reutilizado.
- [pendente] Aprovação visual do dono; avaliação longa de uso e desempenho certificado em PC alvo.
- [pendente] Android/iOS **[não validado em dispositivo]**; sem aparelho, Mac ou Apple Developer disponíveis.
- [pendente] Revisão humana das traduções EN em Docs/Localization/REVIEW.csv.

## Evidências

- `domain-result.txt`, `playmode-result.txt`, `ui-result.txt`.
- `ManagedCompile/`, `HostChecks/`, `regression-*.json`.
- `Before/`, `Captures/`, `hud-coverage.csv`, `hud-metrics.csv`.
- `DIAGNOSTICO.md`, `REFERENCIAS.md`, `REVIEW.html`, `TESTAR.md`.
- `TESTES.md`, `BUILD.md`, `VALIDACAO_FINAL.json`, `ARQUIVOS.md`, `PRESERVACAO.md`.

Nunca usar uma captura antiga ou relatório FAIL como evidência de aprovação final. Consulte a última rodada por método e o escopo declarado.
