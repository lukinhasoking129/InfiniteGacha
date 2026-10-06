# v0.90.0 — estabilidade de produção

Estado: **validação parcial autorizada pelo dono em 06/10/2026**. Não é uma
declaração de aprovação do build ou da versão final. Ordem solicitada preservada.
Acabamento artístico e playtest humano não realizados, conforme pedido.

## Segurança e evidências

- [validado] Branch `feat/production-stability-v090`; checkpoint recuperável
  `checkpoint-pre-v0900-production-stability`, anterior às alterações.
- [validado] P02 nativo antes das alterações aprovado: HostChecks/
  `20261006-101342-V0454GoldenMasterChecks-RunBatch`. Golden original preservado.
- [validado] Save pessoal e backup não escritos; hashes iguais à v089.
  Evidência integral em `preservation.json`.
- [validado] Nenhum caminho de arte protegido alterado. Sem pacotes novos.
- [validado] Compilações gerenciadas intermediárias passaram. A segunda não
  apresentou CS0162 após corrigir o guard do antigo probe v089.
- [pendente] Compilação **após todas as alterações finais**, suíte nativa e build
  Windows. Não usar a compilação intermediária como prova desses arquivos finais.
- [parcial] Tentativa nativa da nova navegação interrompida pelo guard de memória
  (exit 125, commit >80%); não por assertion. Host chegou posteriormente a ~89%.
  Nenhum limite foi aumentado nem programa do dono encerrado.

## 1. Determinismo da navegação

- [validado] Solver geométrico real em teste leve: 1.630 checks, trajetos em torno
  de obstáculo rotacionado, consultas em outra ordem, cache frio e GC aquecido=0.
  Ver os dois `LightChecks/*/navigation.json` (mesma fonte de produção).
- [parcial] Regras deixaram de consultar o singleton NavMesh e seu relógio.
  Geometria serializada em MissionRun → grafo derivado, sem RNG/Time/cursor.
  Também removido o cache temporal da API de compatibilidade.
- [parcial] Política v1 em missões novas de contas de produção; missão ativa e
  snapshots antigos mantêm v0. Grafo fraco não altera JSON/hash/seed.
- [pendente] `V090DomainChecks.SimulationBatch`: andares 1/5/10, recarga JSON no
  meio, cache frio, replay. `SceneNavigationBatch`: nativo ativo versus sem cena.
- [pendente] Comparação Windows/IL2CPP mobile e situações de spawn dentro de
  obstáculos sobrepostos. v1 espera, não teleporta, quando não encontra rota.

## 2. Checksums históricos

- [parcial] Estados explícitos: verificado, histórico divergente não certificado,
  ausente ou mismatch. Zero checksum nunca é certificado. UI usa a classificação.
- [parcial] Novas gravações guardam snapshot final e versão de integridade, para
  possibilitar auditoria posterior. Campo default v0 não altera a projeção legada.
- [pendente] Auditoria nativa do corpus pessoal com `ReplayBatch` e localização da
  primeira divergência histórica por versão de regras/schema/cena. **Os históricos
  divergentes não foram restaurados.** Falta o estado final original em registros
  antigos; substituir seu checksum pelo atual falsificaria a verificação.
- [validado] Nenhum checksum histórico, save ou baseline foi regravado manualmente.

## 3. Acesso às portas

- [parcial] Validação global da célula exterior e rota até a Praça: colocação,
  movimento/rotação, complexos e fusões de Oficina/Salão. Preview informa qual porta
  seria bloqueada antes de gastar recursos. Morador e validador usam a mesma função.
- [parcial] Base migrada não é deslocada: porta anteriormente bloqueada não impede
  edição não relacionada. Editar a instalação bloqueada exige restaurar seu acesso;
  resumo da instalação indica o problema. Não foi criado interior novo.
- [pendente] `DoorsBatch`: quatro rotações, bloqueio, preservação dos saldos,
  grandfathering, correção e fusão. Ainda falta captura automática do preview.
- [pendente] Stress geométrico de auto-colocação/fusões em todas as seções e
  configurações de acesso plebeu/nobre; alcance global não substitui política social.

## 4. Exploit e softlocks

- [parcial] Saída vazia deixa de pagar 30 ouro na diária ou 80 na exploração.
  Carga entregue e bônus de vitória mantidos. Saída vazia também não dá os 6 XP
  fixos da diária nem o ponto mínimo de prática de função.
- [parcial] Rival pode ser separado em outra equipe para satisfazer a exigência,
  sem morte/síntese; rivalidade não é apagada. Confiança limitada a 100 inclusive
  no predicado/texto de demandas antigas impossíveis.
- [parcial] Torre mostra orientação contextual para nenhuma pessoa viva,
  recrutamento possível, login desbloqueado, exigência de dez/quinze pessoas e
  todas as recusas. Nunca concede moeda, pedra, EXP, resgate ou consentimento.
- [pendente] `RecoveryBatch`: saída 3x, XP/prática, cargo, vitória, idempotência,
  separação de rivais e confiança. Fixture v066 ajustada à correção deliberada.
- [pendente] P21 antes/depois nativo, estratégia de recrutamento/farm antecipado
  para o andar 10 e prova de saída para TODOS os casos de recusas/catalisadores.
  Orientação não resolve automaticamente `ALL_TEAMS_REFUSE` / `LEVEL_CAP_CATALYST`.
- [parcial] Sem vivos/saldo antes de liberar Retorno pode ser término da campanha,
  não resgate protegido. Após liberar Retorno, login pode financiar novos heróis.
  Não se declarou recuperação universal para estados arbitrários.

## 5. Desempenho

- [validado] Broad phase conservadora na geometria manteve os 1.630 checks e
  zero bytes aquecidos. Duas janelas .NET, 40 consultas/48 obstáculos: mediana
  35,258 → 21,2101 ms; p95 52,7143 → 31,424 ms. Amostra local única/host variável:
  não é FPS, perfil IL2CPP nem certificação de não regressão do jogo completo.
- [parcial] BFS de moradores reutiliza scratch/predicado; rotina estática;
  filas de saída/renderers sem arrays descartáveis; OccupiesCell sem iterator;
  animação não é aplicada a moradores ocultos dentro de instalações.
- [pendente] `V090ResidentPathProbe`: 1.000 trajetos versus BFS original,
  50 pedidos de caminho antes/depois e GC aquecido. Código entregue, não executado.
- [pendente] P03 no executável, 40–50 moradores, 10×30, multidão, troca de itens,
  sessão longa. Draw/SetPass/memória/GPU atuais não medidos; meta de 60 FPS
  **não certificada**. ASTC, termal e dispositivos móveis: não validado em dispositivo.

## Como validar em 5 passos

1. Com RAM/disco seguros e sem Unity aberto, execute
   `pwsh -File Tools/ValidateProductionStability.ps1 -Native -FullSuite -BuildWindows`.
   O guard para sozinho se o orçamento do host for excedido.
2. Em save de teste, mova/rotacione uma instalação sobre a porta de outra; confirme
   preview recusado sem gasto. Libere uma porta de base antiga sem deslocamento automático.
3. Entre/saia 3x da diária sem coletar; saldo/XP/prática não devem crescer.
   Entregue carga e saia: a carga entregue deve ser paga normalmente.
4. Separe dois rivais e confira a exigência; grave um replay novo e reproduza.
   Históricos divergentes devem continuar guardados e explicitamente não certificados.
5. Execute o runner P03 do player isolado e compare CSVs/counters; só então
   certifique desempenho/build. Não atualizar goldens para esconder falhas.
