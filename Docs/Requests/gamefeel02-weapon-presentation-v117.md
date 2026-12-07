# Pedido técnico — rig/pose e API de apresentação (não executar silenciosamente)

Destino: responsável por Assets/Scripts/Visuals/** e Assets/Art/**.
Nenhum desses caminhos foi alterado nesta etapa. Não autoriza animações novas
nem substitui o fluxo de aprovação individual em vídeo.

Evidência atual: Docs/0.117.0/Comparison/Baseline-20261021-162300, arena real,
seis armas sem efeitos novos, captura controlada. Não é timing oficial de combate.

- LongSword-Grip.png: fingers/palma não certificam fechamento perfeito no cabo.
  Contato/volume em torno da guarda requer inspeção dos dedos no rig protegido.
- Pistol-12.png/Grip.png: pistola reutiliza Crossbow/pose bimanual. Apoio e
  ergonomia não ficam certificados pela pose da besta. Não adicionar mecanismo
  moderno, cartucho, estojo ou recolocar/espelhar o modelo para esconder isso.
- Spear-12.png: mãos/haste e deslocamento curto do golpe merecem revisão; trails
  só acompanham deslocamento real, não ampliam a estocada.
- Direção modelo→alvo não deve ser inventada pelo FX. A fixture estática não
  certifica mira de encontros reais. Reconstruções de virote fora do eixo do
  modelo serão recusadas, não curvadas até a vítima.

Solicitação: API SOMENTE LEITURA de motion/tempo normalizado/serial de ação e
fase de liberação da animação amostrada; endpoints nativos tip/base/muzzle e
eventual geometria visual de flecha/virote. Hoje CurrentMotion/MainGrip são
públicos, mas poseStarted/lastClock são privados. Adaptador externo conservador
observa transições; não usar reflection privada em runtime nem editar rig.

Sem contato anatômico oficial/ponto de colisão no HeroHit, não certificar
faíscas/resíduos em uma superfície exata. Não criar dano/eventos de regra para
fazer as partículas parecerem corretas. Manter três LODs, roll corrigido do
escudo/fios, sockets e escalas. Variações/Throw/Bow extras continuam pendentes.
