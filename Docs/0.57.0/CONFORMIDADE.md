# Pedido de morte, memória e mentalidade — v0.57.0

| Pedido | Estado | Evidência e teste |
| --- | --- | --- |
| Morto nunca retorna, inclusive dungeon | [validado] | CampaignRules.SettleMission, MortalityRules; V057DomainChecks.Death: descanso, tratamento, equipamento, promoção, reload e dungeon |
| Quase-morte e hemorragia, cura apenas a tempo | [validado] | MissionSimulation.Combat/Consequences, MortalityHud; Death: limite antes/depois, sangramento, reload sem prazo novo; PlayMode aviso |
| Lesões, pontos vitais, mover/empunhar/ver/desarmado | [parcial] | Injuries: perna, olho, braço/escudo/arco, dor e inimigo; visual de amputação não produzido |
| Salão como construção | [validado] | buildings.json, NexusFacilitiesUI.Memorial, NexusWorldView.Memorial; PlayMode: compra/posição/seleção por ponteiro e OpenFunction |
| Nome, classe, estrelas, causa, data, andar e equipe | [validado] | HeroMemorialRecord, MemorialRules.Snapshot; migração indica data legada desconhecida; nova data é a UTC do registro ao concluir missão |
| Ilustração e modelo histórico | [validado] | Snapshot HeroInstance + HeroCardPortraitService/PreviewRenderer; PlayMode: frente fixa, virar 3D, nenhuma ressurreição/RNG |
| Relíquia por seed, profissão e personalidade | [parcial] | MemorialRelicRules: oito lembranças originais determinísticas; texto/registro prontos, props 3D específicos pendentes |
| Itens equipados recolhidos; aniquilação perde tudo | [validado] | MemorialRules.TransferEquipment/TransferConsumables/Collect; Equipment: custódia, transportador, Salão, bolsa/doses, duplicação, perda total e cópia histórica |
| Lista filtrável e homenagem | [validado] | MemorialHallView/Layout: nome/equipe, estado, paginação, homenagem única e conforto; PlayMode filtros, raycasts, EN e layouts |
| Música Luto e gancho diálogo | [parcial] | GameAudioWorldObserver/MusicStateRequested + MemorialTributeStarted; P17 morte de herói nomeado existente preservado; sem nova cena dublada |
| Herói não mata humanos/animais escolhidos pelo traço | [validado] | MissionMentalRules.BeforeStrike/CanStrike/AllowedTarget; Mentality testa zero dano e categorias permitidas; detalhes mostram aversão |
| Compostura, Resistência à Dor, Desespero/Fúria e tolerância | [validado] | Mentality/Injuries: sanidade, dano sob dor, redução real até 80%, friendly fire e tolerância em crises |
| Reação social, trauma, pedido de saída/protesto | [validado] | SettleBereavement: relações positivas aumentam luto, rivalidade não apaga registro, ausentes reagem; Mentality testa marcas/trauma/afastamento |
| Migração de save e determinismo | [validado] | Migration em sandbox e cópia real somente leitura; Determinism: RNG, relic seed, checksum legado e replay v1 completo |
| Suíte completa e build final | [validado] | 58 execuções aprovadas; 73 novos checks de domínio, 680 de UI por provedor, goldens intactos; Windows 0 erros/0 avisos e runner no executável |
| Android/iOS físicos | [pendente] | [não validado em dispositivo]; TouchSim/aspectos não são aparelhos |

## Riscos mantidos explicitamente

- Uma lesão grave por unidade, com a anatomia do sistema atual; não há árvore cirúrgica multilesão.
- Restauração física dos sobreviventes no retorno continua a regra do dono. Lesões mentais/histórico persistem; morto continua morto.
- Aversão humana cobre bandidos/cultistas/colegas, animal cobre lobos/insetos gigantes. Não inventamos negociação ou classificação de cada espécie nova.
- A coorte econômica histórica não certifica balanceamento da nova mortalidade; os softlocks P0 da v056 (aniquilação sem recursos, elenco insuficiente etc.) permanecem conhecidos. Resgate protegido não é usado para escondê-los.
- Textos EN novos requerem revisão humana, marcada no REVIEW.csv.
- Sem pacotes ou assets de terceiros novos; acabamento artístico protegido solicitado em Docs/Requests/v057-memorial-art.md.
