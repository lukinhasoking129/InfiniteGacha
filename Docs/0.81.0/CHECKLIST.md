# v0.81.0 — Ouro sem teto

- [validado] Branch feat/uncapped-gold; checkpoint-pre-v081-uncapped-gold
  preserva v080. Save/backup pessoal não usados nos testes.
- [validado] Coleta inteira acima de 500/2.000/3.500, saldo até dois bilhões,
  fração de depósito e materiais cheios: V081DomainChecks PASS 204.
- [validado] Login/Agenda semanal/diária/eventos/Códice sem limite de ouro;
  direitos idempotentes, materiais limitados e migração schema 46.
- [validado] Dados sem campos de capacidade de ouro e benefícios de upgrade
  coerentes; scanner ativo sem GoldCapacity. Ver diagnóstico e arquivos.
- [validado] 206 verificações leves de dados; domínio direcionado 5.934;
  48 cenários pareados de 28 dias com hipóteses explícitas em Economy/OURO.
- [validado] PlayMode sem GPU PASS 17: saldo sem denominador/link, coleta
  atualiza saldo e painel trata somente de materiais, PT/EN.
- [validado] 67 métodos headless (64 históricos + 3 novos), Gacha PASS 505;
  P02 preservado, P21/P29 PASS 57.552, sem novos alertas no modelo existente.
- [parcial] Três capturas reais do saldo em 1280x720/1920x1080/2520x1080
  revisadas. Captura gráfica interrompida ao atingir 81% de memória
  comprometida (limite 80%). Sem PASS gráfico; coleta/modal/proporção móvel
  não capturados. Mundo 3D não renderizado nesse recorte.
- [pendente] Build Windows interrompido pelo guarda a 81% de commit (limite
  80%), após 121,24 s. Sem build utilizável/certificado ou contagem final
  de erros/avisos. Não houve retry pesado; retomar após liberar memória.
- [parcial] int32 preservado; guarda evita overflow sem consumir ouro/direito.
  Sem migrar todas as moedas para int64. EN aguarda revisão humana.
- [pendente] Android/iOS [não validado em dispositivo]; P03/soak suspensos.

## Como testar em cinco passos

1. Abra o projeto/cena GachaDemo e continue seu save (não Novo Jogo).
2. Confira o saldo de ouro sem `/500`, aviso de capacidade ou link no saldo.
3. Recolha produção antiga ou recompensa de Agenda/login com saldo alto;
   o ouro inteiro deve somar, mesmo além da antiga capacidade.
4. Em Itens/Materiais, confira o estoque e o Arsenal/Oficina: só materiais
   têm capacidade. Recompensa conjunta exige espaço para seus materiais.
5. Salve e reabra: saldos, heróis, itens, equipes, Torre e replays permanecem.
