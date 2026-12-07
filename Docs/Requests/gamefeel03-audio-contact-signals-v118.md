# Pedido técnico — sinais de apresentação para foley, v0.118.0

21/10/2026. Destinatário: responsável por Assets/Scripts/Visuals/** e assets/rigs protegidos.
Nenhum caminho protegido foi alterado nesta etapa; não é autorização para animações novas.

O áudio já pode consumir HeroHit/HeroDamaged/CriticalHit e o windup inimigo comprometido.
Não há prova pública suficiente de fase da animação do herói, contato pé/chão ou
contato corporal da queda. O observador de passos continua aproximação por distância.

Solicita-se, em trabalho separado e aprovado, uma consulta/evento exclusivamente de
apresentação, estável e reutilizável, para:

1. Janela de movimento da arma no pipeline já utilizado, sem novo controlador.
2. Pé/membro em apoio, inclusive anatomia/porte/montaria e superfície visual conhecida.
3. Primeiro apoio corporal de uma queda/incapacitação já existente, sem inferir morte.
4. Material de contato somente se de fato resolvido; armadura registrada não é colisão
   geométrica/parte do corpo comprovada. Dados desconhecidos precisam continuar desconhecidos.

Esses sinais não podem aplicar dano, RNG, força, deslocamento lógico, estados ou recursos.
Não modificar bind pose, pesos, sockets, hierarquias ou clipes aprovados para atender ao áudio.
Até lá, sem antecipação inventada para heróis, sem passos humanos em lobos/insetos/slimes/
montarias e sem baque de chão agendado por um atraso arbitrário. Os sons atuais de
incapacitação/morte comunicam somente o fato oficial, não o contato físico.
