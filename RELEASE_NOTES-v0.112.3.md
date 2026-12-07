# v0.112.3 — correção da orientação da mão do goblin

Protótipo local na branch feat/goblin-anatomical-grip-v1123. Nada integrado ao jogo.

Corrige a pegada invertida da0.112.2: lâmina pelo lado do polegar, antebraço/punho reorientados sem espelhamento, mantendo posições das articulações e direção da lâmina. Demais2.652 canais exatamente preservados;48 alterações apenas nas rotações de Bone_019/Bone_018. Nenhum peso, malha, bind pose, material, shader, escala ou regra alterados.

Arquivos novos: Tools/AnimationPrototypes/GoblinV1123/{variants,build,check,test_hand,review,final_audit}.py; Docs/0.112.3 com plano, relatório, checklist, logs/testes/JSON, capturas e vídeo; esta nota. Docs/Decisions.md recebe registro. Trabalho externo novo em AssetSources/AnimationPrototypes/v0.112.3/Goblin/r01. Tentativas e originais preservados.

Validação específica:18 métodos offline passaram; exportação/reimportação Blender confirmou45ossos, três LODs e seis clips, geometria/pesos/UV preservados. Novo teste verifica o lado anatômico em todos os quadros baked, além de piso, conexão rígida, ausência de espelhamento e preservação de articulações/direção da lâmina. MP4 real39,292s/943quadros concluído, decodificado e inspecionado; evidências/limites em Docs/0.112.3/VIDEO.md.

Limitações: contato/volume ainda precisam de aprovação humana; flexão adicional foi rejeitada por piorar deformações. LOD2 mantém defeito visual grave anterior. Aviso histórico de textura no FBX, sem certificação de render URP ou export autossuficiente. Sem Unity/build/suíte completa/migração/golden/aparelhos nesta fase, conforme pedido; sem alteração do formato de save/executável, caminhos protegidos, uploads, dependências ou chamadas pagas. Nenhuma integração antes de aprovação explícita.

Estado e cinco passos: Docs/0.112.3/CHECKLIST.md e REVISAO.md.
