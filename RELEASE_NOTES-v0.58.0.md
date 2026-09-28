# v0.58.0 — Guardião dos Três Selos

## Mudanças

- Andar 20 com identidade de chefe persistida por seed, fraqueza mecânica,
  quatro variantes de habilidade e três fases contínuas.
- Três equipes distintas de cinco heróis; duas reservas preservam recursos
  até o envio por botão. Envio após tempo ou condição de combate.
- Fontes de imunidade capturáveis/retomáveis, lacaios e estátua divina.
  Padrão por arrasto/toque concede +65% de dano por 18 segundos.
- Pedra da Regeneração em marcos/explorações, consumo na entrada em chefes
  já concluídos, pedidos de participação/observação e estoque persistido.
- Alvo escondido de escolta/resgate entra no grupo ao ser encontrado:
  reconhecimento → proteção → fuga. Inimigos táticos podem priorizá-lo.
- Veneno de revestimento fabricável na alquimia existente, equipado antes da
  missão: aplica dano por tempo sem substituir o efeito elemental da arma.
  Contratos e dungeons no nível 20 não ativam o encontro exclusivo da Torre.
  Cadência de especiais de mundos difíceis
  permanece; andar 5 é barreira adicional. Classificação do Mestre muda
  de Iniciante para Intermediária ao concluir o 20.
- Save 43 preserva snapshots completos sem refazer mapa, compatibilidade,
  condições ou equipamento durante a gravação/carregamento.

## Arquivos

Implementação aditiva em `Assets/Scripts/TowerChallenges/`, dados em
`Assets/Resources/Content/tower-challenges-v1.json`, PT/EN em
`Assets/Resources/Localization/TowerChallenges/`. Integrações cirúrgicas
em campanha, save, simulação, replay, arena e navegação da Torre.
Testes `V058DomainChecks`, `V058PlayModeChecks` e gate de dados no build.
Cena `Tower20Review.unity` e menu de validação isolado.
Manifesto completo em `Docs/0.58.0/FILES.md`.

## Validação

Resultados e caminhos das evidências no checklist desta versão.
O bot usa uma equipe fixa, não estima o tempo de progressão de um humano.
Domínio v058: 141 verificações. PlayMode: 175 em PC e 175 em TouchSim.
Suíte completa: 61 execuções aprovadas. Coorte econômica histórica:
57.349 verificações em 175,79 s, golden e métrica de tempo preservados.
Build Windows completo: zero erros/avisos, 129.271.847 bytes, 1 min 41,97 s.
Executável passou pelo teste rápido de Nexus/combates/retorno/cartas; medidas
locais e suas limitações em `Docs/0.58.0/PERFORMANCE.md`.
Golden P02 manteve os cinco andares/replays, dez entradas e 188 golpes.
Save pessoal e backup foram lidos e migrados somente em memória (41→43),
preservando seis heróis, quinze equipamentos e seis replays em cada arquivo,
moedas, garantia, equipes e Torre. Os originais permaneceram intactos.

Correções encontradas durante a regressão: coorte econômica v056 passou a
fixar também a versão histórica de encontros; seu golden não foi alterado.
O teste v057 exige o formato atual do save em vez de fixar 42; continua
exigindo a regra/checksum legados e integridade de progresso.

## Limitações

- Chefe usa os modelos/famílias de inimigos existentes; não recebeu um kit
  artístico exclusivo. Pedido enviado ao responsável em
  `Docs/Requests/v058-unique-boss-art.md`, sem editar caminhos protegidos.
- Observação do Mestre é o arquivo de replay, gratuito e sem recompensa.
  Observação solicitada por herói em chefe consome pedra. O Saguão como
  instalação de convivência/observação coletiva não foi produzido nesta versão.
- Balanceamento exige playtest humano; bot de quinze heróis preparados não
  comprova a campanha completa até 100 nem ausência de softlocks antigos.
- Toque em PlayMode é simulação; Android/iOS [não validado em dispositivo].
- 60 FPS no hardware mínimo não certificados; teste local foi offscreen no
  Intel UHD. GPU e GC de todas as threads indisponíveis no player; sessão longa
  e benchmark específico de quinze heróis do andar 20 não medidos.
- Traduções EN geradas por IA requerem revisão humana.

## Testar em cinco passos

1. Abra Unity com `-infiniteGachaValidation`; use o menu de cena isolada v058.
2. Na Torre confira o dossiê, três equipes de cinco e contador de pedras;
   entre e aceite o briefing. A cena não altera a campanha pessoal.
3. Envie grupo 2 após a liberação e grupo 3 após sua condição; acompanhe
   selos, imunidade e mudança de fase. Reservas não podem receber dano.
4. Ao dominar a estátua divina, arraste/toque os cinco nós indicados;
   confirme o buff e sua expiração. Vença e retorne ao Nexus.
5. Reentre usando uma pedra; confira o mesmo chefe. Assista ao replay e,
   em uma fixture separada, deixe a equipe ativa morrer: todos os quinze morrem.
