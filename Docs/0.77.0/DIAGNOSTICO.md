# Próximo ao início, não escondido na Torre

Antes: GameSaveService.CreateNew → FtueRules.InitializeNew colocava
tutorialCompleted=true. Opening → Summon ignorava TutorialRules.CreateMission.
A única entrada acessível era CampaignRules.StartTutorialReplay na linha
TutorialReplay da aba Torre. P36 protegia navegação, mas não essa batalha.

Agora: novas contas têm marcador aditivo prologueVersion=1. Depois da
abertura, a etapa Summon apresenta automaticamente a transição da vila.
O botão contextual inicia ExpeditionController.StartIntegratedPrologue,
sem Show(Mission), seleciona o encontro existente, grava snapshot e abre a
arena. O retorno resolve o marcador, conserva a etapa Summon e oferece a
cerimônia. Andar 1 só após construção/equipe, como antes.

Campos ausentes = revisão 0: não instalar prólogo retroativamente. Flags
isTutorialReplay/isFtuePrologue distinguem arquivo sem prêmio, batalha nova
sem 500 gemas legadas e tutorial legado com seu prêmio original. Nenhum
snapshot antigo é recriado; nenhuma morte vira resgate protegido.

O salto explícito registra Skipped, preserva RNG/moeda e não concede conclusão
da batalha. Retomar dicas não obriga a lutar o prólogo que foi pulado.
Rever no arquivo exige confirmação e mantém as consequências do combate
legado; não é o mesmo que assistir ao replay gravado pelo sistema de replays.

## Limites

Também confirmado nos testes: NavMesh de cena com cache pelo tempo real muda
movimento quando ticks lógicos são acelerados. A rua introdutória nova é
compacta e livre de obstáculos; somente nela não se consulta NavMesh global.
Não é desligamento da navegação dos andares, nem correção geral desse débito.
Replay do prólogo mantém andar 0; campos inline vazios do JsonUtility são
normalizados apenas nesse snapshot, sem regravar gravações antigas.

Validação visual somente das telas deste pedido, sequencial e limitada por
watchdog. Sem certificação Android/iOS/FPS/longa sessão; nenhuma arte nova.
Não altera balanceamento dos andares ou quotas de invocação. Prova do percurso
completo do FTUE utiliza o bot headless da conta real, não flags de pulo.
