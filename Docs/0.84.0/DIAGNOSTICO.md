# Diagnóstico e decisões de UX — 0.84.0

## Farm: o que já existia e o que falhava

DailyFarmRules usa Start/Stop/Accrue; não existe método chamado Tick nessa
classe. DungeonActivityRules.Accrue é a ponte do relógio para as transações.
GachaUI.Start já criava DungeonActivityRunner no objeto principal (v083),
e seu Update rodava a cada 5 s de tempo não escalado, em qualquer tela.
Logo, a hipótese “só chama Tick em Dungeons” não se confirma pela fonte.

O problema reproduzido é **duas autoridades para moedas**:

1. Farm/exploração acrescentam gold/gems ao GameSaveData.
2. CurrencyManager mantém campos antigos, usados pela UI e por Spend/Add.
3. Commit escrevia **ambas** as moedas antigas sobre o save, perdendo o crédito.

O harness lê o CurrencyManager original de b60f2f1, sem reescrever sua lógica:
quatro ciclos em um recorte com dois residentes entregam 210 ouro/8 gemas;
uma compra de ouro posteriormente apaga esses créditos. Isso reproduz a
transação, **não** é captura da campanha pessoal nem do executável inteiro.

Outras lacunas confirmadas:

- Campo gatheringExperience subia, mas não a EXP de nível.
- Não havia liquidação imediata no retorno: só na saída de pausa/foco ou após
  Update; a reabertura esperava o primeiro tique.
- Ganhos em segundo plano não atualizavam CurrencyManager nem os rótulos.
- Validação por integrante dentro da entrega podia dar experiência ao primeiro
  antes de encontrar um segundo integrante indisponível, sem entregar cargo.

## Correção e limites

Runner.Initialize reconcilia uma vez, sem criar um save novo só por abrir o
menu; salva se houve crédito. Pausa/foco liquidam nas duas direções. Update
continua global e independente da escala de tempo. A regra valida todos os
integrantes antes de qualquer ganho e usa CampaignRules.AddExperience para
1 EXP/ciclo, definido em dados. CurrencyManager consulta o livro-caixa atual
antes de qualquer débito/crédito e o runner sincroniza apresentação no depósito.

Planner atualiza resumo/contador sem reconstruir a hierarquia. No Nexus,
RefreshDungeonProgress atualiza só a linha de recursos (não RosterChanged,
não reposiciona residentes, não fecha popups). Parar também sincroniza o saldo.

App suspenso/fechado não executa código: no retorno, nextTicks persistido é
comparado ao relógio UTC monotônico/high-water. Sem espera real em testes.
Janela de 8 h **já existente** tem endpoints inclusivos: com alinhamento exato
pode liquidar 33 ciclos de 15 min (32 intervalos). Mantida para não rebalancear.
Não recupera moedas já perdidas por commits de versões antigas, nem paga EXP
retroativa para ciclos já liquidados. Não tenta compensar com números inventados.

## Auditoria de funções visíveis/bloqueadas

Padrão: ação visível, inativa, com “BLOQUEADO — condição exata” no próprio
controle. Nada depende de hover. Theme/marker aplicado na criação/refresh;
sem scanner periódico. Só o gate de tutorial continua clicável para levar
à continuação existente (não executar a função bloqueada).

| Tela/função | Antes (fonte v083) | Agora / requisito preservado |
| --- | --- | --- |
| Torre: diária e gerenciador | Somem antes do 5; requisito distante | Visíveis: concluir andar 5 |
| Torre normal por nível de base | “REQUER CENTRO NÍVEL…” | Mesmo limite, padrão bloqueado/Praça nv. exato |
| Dungeons: exploração/relatório | Abas acessíveis abaixo do 10 | Bloqueadas até concluir 10 |
| Dungeons: semanal | ENTRAR desabilitado, sem condição no botão | Concluir andar 20 |
| Dungeons: farm | Falha ao iniciar sem requisito no controle | Concluir andar 5 + tutorial; grupo reservado como antes |
| Itens: fabricar | FORJA NECESSÁRIA ou FABRICAR | Forja, Carpintaria ou Oficina; projeto específico ainda validado pela regra |
| Itens: bolsa | CARPINTARIA NECESSÁRIA | Carpintaria ou Oficina |
| Detalhes: melhoria/manutenção/rank | Controles visíveis antes do Reforço | Reforço ou Oficina |
| Pesquisa: trilhas | Texto genérico de laboratório maior | Nível exato 1/2/3 de Biblioteca/Laboratório/Salão |
| Pesquisa: estudo individual | Pode clicar num Laboratório inadequado | Biblioteca ou Salão Mágico |
| Pesquisa: alquimia | Clique para descobrir que falta prédio | Laboratório de Alquimia ou Salão Mágico |
| Base: trabalhadores | REQUER OFICINA | Oficina; pesquisadores conservam a exceção já existente |
| Base: customizador | MOVER fica cinza sem dizer pesquisa | Performance das Instalações nível 1 |
| Base: upgrades por Praça | Requisito específico em estilo diferente | Prefixo comum, sem mudar teto nem custo |
| Base: fusão | FUSÃO INDISPONÍVEL | Razão exata de CanFuse… (peças/ligação/estado) |
| Catálogo de construções | Motivo avulso em caixa alta | Prefixo comum com motivo de CanStartBuild |
| Treino: instrutor e duelo | Abas abrem antes do nível necessário | Campo nv. definido em ProgressionContent (atualmente 3) |
| Avanço/conversão | Abrir/acionar e descobrir requisito | Prédio próprio conectado à Síntese; proteção individual mantida |
| Saguão: reassistir | ASSISTIR cinza | Construir Saguão |
| Tutorial: abas/atalhos | “Bloqueado · tutorial” | Etapa atual e continuação suave |
| Nexus: Síntese | Atalho pode abrir sem construção | Construir Câmara de Síntese |
| Memórias | Já oculto sem prédio na v082 | Mantido, inclusive bloqueio no método; arquivo interno preservado |

Exceções não são novos desbloqueios: modalidades que não se aplicam ao contexto
(ex.: dificuldade manual no automático), ações completadas/maximizadas, falta
de saldo ou missão em andamento mantêm estado contextual. Catálogo e fusões
já têm o motivo específico da própria regra. O administrador legado oculto
não foi reexposto. Não criar trabalho novo, prédio novo ou pesquisa nova.

## Provas e pendências

Fontes centrais: DailyFarmRules.cs, DungeonActivityRunner.cs,
DungeonActivityRules.cs, CurrencyManager.cs, FeatureAvailability.cs e partials
de UI relacionados em FILES.md. Testes: V084DomainChecks (disco isolado),
V084PlayModeChecks (Update real) e Tools/CheckFarmLifecycle.ps1 (recorte leve).

**Não foi reproduzida visualmente a campanha antiga.** Há antes/depois por
fonte/transação; capturas reais de três telas e da v083 ainda pendentes.
Runner prepara Torre/Itens/Pesquisa em estado bloqueado e liberado + farm;
não apresentar essas imagens como “antes da alteração” ou como dispositivo real.
