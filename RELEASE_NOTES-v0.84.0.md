# v0.84.0 — farm persistente e desbloqueios legíveis

## Mudanças

- O runner global já existia: não dependia da aba Dungeons. A correção é
  inicializar a reconciliação offline imediatamente, tratar saída **e retorno**
  de pausa/foco e atualizar os saldos/painéis após uma entrega.
- CurrencyManager passa a consultar o save como livro-caixa antes de gastar
  ou acrescentar moeda. O cache de UI não pode mais sobrescrever créditos de
  farm/exploração recebidos enquanto outra tela estava aberta.
- Farm entrega 1 EXP por integrante/ciclo, pelo fluxo de crescimento existente,
  além da experiência de coleta. Valor em dungeons.json; sem crédito retroativo
  para ciclos que já foram pagos. A equipe inteira é validada antes da entrega.
- Intervalo de 15 min, janela offline de 8 h, materiais, ouro e gemas por ciclo
  não foram rebalanceados. Reabrir/focar repetidamente não duplica entrega.
- Estado, próximo depósito e recompensas entregues aparecem no planner sem
  reconstruí-lo a cada tique. Parar preserva os depósitos realizados.
- Funções auditadas usam “BLOQUEADO — condição exata”, aplicado na criação/
  atualização, sem laço global. Inclui progressão da Torre/dungeons, pesquisa,
  instalações, treino, avanço/conversão, customizador, fusões e Saguão.
- Tutorial continua um bloqueio suave clicável para continuar. Salão de Memórias
  segue oculto antes de construir, conforme P06/v082; não perde mortos/espólios.

## Preservação

Branch feat/farm-lifecycle-unlocks. Tag checkpoint-pre-v084-farm-unlocks em
b60f2f1 (v083) criada antes da alteração. Não alterados: save/backup pessoais,
envelope 46, IDs, goldens históricos, arte protegida, dependências ou replays.
InputManager e centenas de capturas/logs preexistentes não fazem parte do commit.

## Arquivos e testes

Lista: Docs/0.84.0/FILES.md. Diagnóstico e auditoria: DIAGNOSTICO.md.
Teste leve executa a fonte real de farm, runner, relógio/entitlements, RNG e
CurrencyManager em 80 seeds: **2.651 verificações PASS**. O recorte com o
CurrencyManager antigo reproduz a perda de 210 ouro e 8 gemas após uma compra.
Engine, DTO, persistência em memória, identidade de material e desenvolvimento
do herói são doubles: não é execução Unity nem migração real em disco.
Compilação gerenciada runtime/Editor e relatórios em TESTES.md/ManagedCompile.

## Limitações conhecidas

- Validação parcial, conforme orientação anterior do dono. Memória comprometida
  em 75–79%; Unity, capturas e build **não executados** nesta entrega.
- EditMode/PlayMode novos estão preparados, incluindo reinício por armazenamento
  isolado, loop real do Nexus e três telas. Não declarar PASS antes de executá-los.
- Suíte Unity integral (73 métodos headless), P02/replays, migração real e build
  Windows 0 erros/avisos pendentes. Não há novo executável certificado.
- Antes/depois visual real das três telas, truncamento, toque e P03 pendentes.
  As capturas preparadas de bloqueado/liberado não substituem capturas da v083.
- Com app fechado/suspenso, não existe processo executando Update: o saldo é
  reconciliado no retorno. Mais de 8 h descartadas segundo a regra anterior;
  retroceder relógio espera o high-water, sem inventar ciclos.
- EN por IA: revisão humana pendente. Android/iOS [não validado em dispositivo].

Como testar em cinco passos: Docs/0.84.0/CHECKLIST.md.
