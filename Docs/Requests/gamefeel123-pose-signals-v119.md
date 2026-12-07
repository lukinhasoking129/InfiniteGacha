# Pedido técnico ao responsável gráfico — v0.119.0

Sem edição de caminhos protegidos pelo agente de apresentação.

Necessário para finalizar o refinamento:

- API somente leitura de serial da ação, tempo/fase e janela de movimento ativo
  no ModularCharacterView. CurrentMotion não diferencia ataques consecutivos iguais;
  transição16% e SolveToolGrip impedem tratar clock público como fase certificada.
- API de pausa local da pose que mantenha grips/equipamentos/anexos e transições.
  Não congelar relógio coletivo a cada crítico para fingir hit-stop por unidade.
- Sinais de contato dos pés/queda por anatomia, inclusive criaturas Bone_###,
  montarias/cavaleiro. Distância/bioma não comprovam contato/superfície física.
- Revisão ergonômica de pistola (Crossbow reutilizado), estocada curta da lança,
  dedos/empunhadura. Não esconder problemas por partículas ou alterar poses sem
  as aprovações individuais já estabelecidas.
- Galeria119/Gallery-20261022-010303:quatro fatos de besta rejeitados pelo
  alinhamento dot>0,94 (0virotes exibidos). Não curvar a trajetória para esconder
  mira/pose inadequada. Rever mira real do clipe/sockets e orientação do ator
  em ataques estacionários com alvo oficial, sem mudar a simulação.

Substituto119: posição observada da malha após pose, trilha conservadora vinculada
ao fato oficial, sem alegar fase exata; contato estimado por volume exibido, nunca
colisão oficial. Sem novas animações ou mudança de dano/IA/tempo.
