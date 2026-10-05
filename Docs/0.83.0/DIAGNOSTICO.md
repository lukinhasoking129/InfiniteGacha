# Movimento dos residentes — diagnóstico v0.83.0

## Antes

Não era ausência completa de evitação. `NexusWorldView.Residents.cs:316`
mantém BFS em quatro direções sobre uma grade de 2,05 unidades, considerando
terreno/construções/seções, mas não residentes no planejamento do caminho.
O movimento entre waypoints é contínuo (`Vector3.MoveTowards`), sem NavMeshAgent.

No checkpoint pré-v083, `NexusWorldView.cs:619` consultava apenas a posição
do próximo passo contra os centros dos outros residentes (0,62). Não reservava
passagens nem antecipava cruzamentos. Os dois lados podiam parar frente a frente.
Após 1,8 segundo (`:625`), `TryNearestFreeResidentPosition` procurava outra célula
e atribuía diretamente a posição nova: era recuperação por **teleporte**, não
desvio. Vários moradores ocultos também podiam sair pelo mesmo ponto interior.

Reprodução leve em `V083TrafficChecks.LegacyDeadlock`: dois residentes opostos
num corredor sem construções reproduzem 73 passos bloqueados e salto de 2,4
unidades do primeiro candidato livre. É o recorte matemático das condições
antigas, **não** execução/captura da cena v082 inteira. Reprodução visual pendente.

## Depois

`ResidentLocalAvoidance.cs:44` resolve o próximo passo a partir de um snapshot
de todos os corpos. A ocupação vale também para destinos já ocupados e deslocamentos
aceitos no mesmo quadro. O teste de distância durante o segmento impede atravessar
outro residente mesmo com um passo grande.

- Cruzamento: quem está antes na lista tem prioridade; cortesia curta não vira
  bloqueio permanente. A ocupação real continua obrigatória após a espera.
- Frente a frente/parado no caminho: faixa lateral temporária pela direita;
  manter a faixa evita oscilar continuamente de volta ao centro. Sem espaço seguro,
  esperar; lateral alternativa não invade a faixa do encontro oposto.
- Construções: amostras do segmento + margem do corpo contra footprint. Somente
  o corredor reto da porta conhecida admite entrar no footprint; não permite desvio
  lateral pela fachada. Reserva exclusiva em `NexusWorldView.ResidentTraffic.cs:12`.
- Interior: ocultos não bloqueiam o pátio, mas a saída só fica visível quando o
  ponto e a porta estiverem livres. A reserva é liberada ao entrar/sair.
- Sem passo seguro por seis segundos fora da porta: tentar outra rotina/caminho,
  sem alterar diretamente a posição. Recuperação de spawn/layout inválido continua
  sendo excepcional na sincronização da base, não solução para trânsito normal.

Integração: `NexusWorldView.cs:605`, `.Residents.cs:101` e partial `.ResidentTraffic.cs`.
Terreno estático por revisão em `.ResidentTerrain.cs`; evita criar iteradores/
lambdas em cada amostra. Teste de equivalência ao WalkableCell original preparado.
Uma célula lateral fora da rota continua consultando a política de acesso do
residente, para não contornar uma seção restrita. Esse ramo também depende de PlayMode.
Nada altera save/RNG, dano, formação, equipamentos ou lógica da missão.

## Alcance e riscos

Controlador simples O(N²), buffers reutilizados e uma leitura de posição por
residente no snapshot; não faz busca de todos os Transform por comparação.
Não é planejador de multidões/ORCA: portas permanentemente obstruídas e bases
sem caminhos continuam dependentes do layout válido. O BFS ainda define a
grade; a mudança suaviza os encontros, não elimina todos os giros em 90 graus.

Mantém o limite visual atual: 12 no fluxo normal e 48 nos benchmarks isolados.
A flag `-residentTrafficStress` abre 48 só em sessão de validação; não aumenta
silenciosamente renderização/custo do jogo. O controlador foi exercitado com 50.
Capturas reais/aceite perceptual e P03 completo aguardam memória disponível.
