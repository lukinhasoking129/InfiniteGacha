# v0.45.2 — Desempenho e estabilidade visual

Escopo: somente apresentação, alocações, propriedade de recursos e validação.
Nenhuma mecânica, seed de campanha, pacote, shader ou modelo artístico alterado.
Branch: `feat/v0452-desempenho`. Formato de save mantido em 41.

## Implementação

- [validado] Compilação inicial e 505 verificações principais anteriores às mudanças.
- [validado] Materiais do cenário compartilhados por propriedades equivalentes.
- [validado] Malhas estáticas agrupadas em células de 12 m; objetivos, chão,
  animações e objetos com colisão ativa excluídos.
- [validado] HUD textual atualizado a 10 Hz; movimento, vida e simulação continuam independentes.
- [validado] Listas/conjuntos/buffer de texto reutilizados no combate.
- [validado] Personagens menores na tela usam amostragem de animação a 30/15 Hz;
  fora da tela, a 10 Hz. Dano, morte e troca de arma antecipam atualização.
- [parcial] LOD2 aproveitado em personagens muito pequenos, sem editar o kit protegido.
- [validado] 60 trocas de arma modular sem recriar o personagem inteiro, com seis famílias.
- [validado] Base não reconstrói instalações em atualizações sem mudança visual.
- [validado] Recursos de malhas combinadas têm descarte explícito; materiais
  da geração anterior das construções são liberados na reconstrução.
- [parcial] Redução global de GameObjects: combinação afeta o cenário, não
  elimina o excesso de peças dos inimigos nem módulos inativos do kit.
- [parcial] Eliminação de alocações: buffers visuais reutilizados; ainda há
  alocações no restante do jogo. Não se afirma zero GC.
- [validado] A/B de alocações no Editor concluído; redução nos combates,
  com piora de 4,7% na média do Nexus final. Dados completos em `PERFORMANCE.md`.

## Verificação

- [validado] 97 arquivos protegidos idênticos ao ZIP v0.45.1 (hashes no CSV).
- [validado] 42 arquivos de regras/persistência idênticos ao ZIP; três fixtures
  de testes históricos corrigidas conforme `TESTES.md`, sem alterar regras.
- [validado] Save e backup reais preservados; migração exercitada em cópia na memória.
- [validado] Teste de orçamento de animação não alterou estado/RNG; morte/arma/ataque furam o intervalo.
- [validado] 697 verificações históricas de domínio e contratos novos passaram;
  falhas anteriores V032, V033 e V036 e sua correção documentadas.
- [validado] Suítes de gameplay/arte existentes executadas; build Windows
  final com 0 erros e 0 avisos. Consolidação em `suite-results-final.json`.
- [validado] Comparação renderizada no executável concluída, mesma build,
  opções referência/otimizada. Dados em `Rendered-Final`; resultado é misto.
- [validado] 12 residentes, combate 2×4 e 10×20, equipamentos e três retornos.
- [validado] Invalidação do cache de construções: 12 mudanças de nível/posição/rotação.
- [parcial] Sessões de aproximadamente cinco minutos por modo; não são horas.
- [validado] Capturas reais inspecionadas; mundo/chão/personagens/UI presentes.
- [parcial] HUD do estresse continua denso; não há aprovação de layout de lançamento.
- [pendente] 60 FPS no hardware mínimo/recomendado; 45 FPS em batalha grande.
- [pendente] GPU time quando o contador nativo não estiver disponível; Android físico.

## Evidência descartada

A primeira execução `Windows-player-reference.json` na raiz desta pasta
registrou zero draw calls e imagens pretas. NÃO serve como desempenho gráfico.
Permanece preservada para rastreabilidade. As execuções corrigidas estão em
`Rendered-Final` e usam composição offscreen explícita do jogo completo.
Isso não mede latência de apresentação/vsync de uma janela visível.

O CLI `game-dev` não está disponível nesta máquina; não há certificação por
pacote selado dessa ferramenta. Nenhuma instalação ou serviço remoto foi usado.
