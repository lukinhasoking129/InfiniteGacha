# Destinos de residentes — v0.89.0

## Reprodução antes da correção

Checkpoint `checkpoint-pre-v0890-resident-destinations`, commit
`0f56f3c7ef14f8a80db1aa99acd3dbe5e74a56b1`. Save pessoal/backup não são
usados pelos runners: todas as sessões exigem `-infiniteGachaValidation`.

Não era ausência de evitação. BFS de quatro direções/grade 2,05 define rotas;
ResidentLocalAvoidance já verifica distância contínua/swept de 0,72, prioridade
e portas exclusivas. ResidentWouldOverlap consultava somente corpos atuais.
Activity/waypoint não tinham uma reserva exclusiva entre residentes.

Na fonte real do controlador, dois agentes dirigidos a um ponto ocupado
andaram 30 unidades cada sem chegar em 1.200 passos de 0,025. Acumularam
3.883° de mudanças absolutas de direção cada. No caso de convergência,
acumularam aproximadamente 7.947°/7.938°. CSV e relatório em Baseline/.
Isso é reprodução do controlador real, não uma cópia de sua matemática.

Na cena Nexus real, com 48 residentes e dois dirigidos ao mesmo residente
parado, 12 segundos produziram 598°/2.419° de giros acumulados. Há oito PNGs
reais, trajetória por quadro e métricas P03. A tentativa anterior do runner
falhou por exigir 48 *patches* livres para um teste que só usa um; a fixture
foi corrigida antes de tocar a movimentação. Falha preservada no HostChecks.

**Trombada física não reproduzida:** a distância mínima medida permaneceu
0,72 nos dois testes. Houve convergência/confusão de trajetórias e orbitamento,
mas não prova de centros se sobrepondo. As capturas não certificam contato de
todas as armas/braços nem ausência de interseção artística em toda pose.

## Causas

1. Destinos de atividade e waypoints compartilhados sem lease. Esperar pela
   ocupação atual não impede dois agentes de planejar a mesma célula livre.
2. Desvio lateral aplicado também quando o próprio endpoint está ocupado.
   Cada passo aceito zera blockedTime, então a tentativa pode circular para
   sempre, sem chegar ao prazo de seis segundos para trocar de rotina.
3. Rotação instantânea pela direção de cada microdesvio amplifica o sintoma.
   O caminho **não** é recalculado a cada quadro: o BFS roda ao escolher rotina
   e após o timeout. Não há evidência que justifique substituir o pathfinder.

## Correção

- Destinos de atividade reservados durante trajeto e permanência. Bancos/fila/
  atividades ao ar livre escolhem célula acessível livre nas proximidades.
  Porta ocupada espera: nunca substituir por fachada nem atravessar paredes.
- Waypoint leases persistentes; liberar solicitações antigas antes de adquirir
  as novas. O proprietário anterior tem precedência e não oscila com a ordem
  de Update. Quem perde espera; segmentos distintos ainda usam evitação local.
- Endpoint ocupado: esperar sem desvio circular. Interior oculto não ocupa o
  pátio. Entrada/saída mantém a reserva exclusiva da porta já implementada.
- Rotação limitada a 240°/s, zona morta 2°, somente com deslocamento efetivo.
  Mantém frente -Z dos modelos existentes; suavização não é a solução do orbitamento.
- Cancelamento, chegada ao interior, alteração de waypoint, roster e recuperação
  de layout liberam reservas. Nenhum teleporte novo, NavMesh novo ou RNG lógico.

Não muda densidade visual normal (12; 48 apenas no stress isolado), gameplay,
save 46, layout, arte protegida ou política de acesso às seções. O controle
continua local, não um sistema de multidões de combate.

## Limites de prova

Sequência real solicitada autoriza somente esta captura delimitada; não retoma
a suíte gráfica global. P03 usa o coletor existente, com intervalo sem reflexão
nem PNG encoding. Escopo: Editor local, Nexus RT 1024×640, não FPS certificado
em GTX1060/RX580 ou aparelhos. GPU indisponível deve permanecer -1, nunca zero.
Resultados finais e comparação ficam em TESTES.md / CHECKLIST.md.
