# Pedido gráfico — criaturas e montaria Meshy

Dono forneceu/autorizou Goblin, Werewolf, Mantis, Beetle, Ogre e Horse com
PBR2K/rig genérico. Pacotes locais admitidos com autorização separada; derivados
nativos integrados e capturas Unity isoladas disponíveis em Docs/0.106.0.
Fonte/recibos em AssetSources/Meshy-v0.106.0, fora dos caminhos protegidos.

Não há clips completos: ação de referência em um frame. Precisam de revisão
de rests, eixos, articulações, pesos e retarget de movimento/ataque/dano/morte,
com todas as raças/poses de cavaleiro relevantes. Não alterar simulação/timing.
Werewolf bípede não deve substituir indiscriminadamente lobos quadrúpedes.
Mantis/Beetle não representam vespas nem outras famílias sem modelo compatível.
Horse só substitui apresentação da montaria existente, sem mecânica nova.

Integração provisória implementada fora de Assets/Scripts/Visuals e Assets/Art;
nenhum arquivo protegido alterado. Se necessário mudar o kit protegido ou seus
clips, aguardar trabalho do proprietário desses caminhos. Capturas foram
inspecionadas, mas a revisão artística completa ainda está pendente: não
inferir prontidão de todas as poses pelo rig ou pelo resultado dos testes.

Em especial: refinar pegada de armas no Goblin/Ogre (não apenas posição do
socket), deformações em caminhada/ataque/dano/morte, patas dos insetos e
encaixe de cavaleiros/sela. A referência tem mãos abertas; nenhum clip de
pegada foi fornecido. Preservar os tempos lógicos da simulação e a identidade
das armas já existentes. Lobos/javalis montados permanecem no fallback.
