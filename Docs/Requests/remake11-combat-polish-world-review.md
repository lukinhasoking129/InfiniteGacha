# Pedido de investigação gráfica — 0.102.1

Destinatário: proprietário dos caminhos de gráficos. Nenhum desses caminhos foi editado nesta etapa.

As capturas reais de combate em Docs/0.102.1/Captures mostram pequenos elementos rosa/magenta próximos das armas/unidades e recortes do cenário. A imagem sozinha não permite afirmar se são materiais ausentes, VFX deliberados ou geometria modular. Investigar shader/material/referências e pipeline Built-in antes de corrigir; não tratar simplesmente mudando a cor.

O refinamento atual preserva a arena e não usa um HUD maior para esconder esses elementos. Arte de personagens/construções e renderer não fazem parte deste ajuste. Pictogramas do HUD são código original fora dos caminhos protegidos; não dependem de novas texturas.
