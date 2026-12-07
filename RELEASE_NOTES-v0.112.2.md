# v0.112.2 — correção focal da mão do goblin

Branch feat/goblin-hand-grip-v1122. **Protótipo não integrado.** Executável/save/regras inalterados.

Cabo aproximado da palma, dedos fechados e polegar com oposição própria. Somente rotações dos nove ossos das falanges direitas e calibração do prop na prévia. Não foi refeito o restante do movimento: comparação fresca confirmou2.488 canais idênticos,212 alterados apenas nas falanges, zero diferenças inesperadas. Fontes, pesos, meshes e rig preservados.

Arquivos: Tools/AnimationPrototypes/GoblinV1122/{probe_hand,hand_variants,apply_grip,compare_baseline,review}.py; Docs/0.112.2 com plano, inspeção, variantes, revisão, checklist, testes/JSON/logs, capturas e vídeo; esta nota e Docs/Decisions.md. Trabalho externo novo em AssetSources/AnimationPrototypes/v0.112.2/Goblin/r01; candidato0.112.1/r06 preservado.

Validação:14 métodos offline passaram e gate de curvas aprovado; exportação/reimportação Blender com rig45ossos e três LODs, pesos/UV/geometria preservados. MP4 real decodificado:27,292s/1280×720/24fps/655quadros, com detalhe da mão e corpo inteiro. Não é certificação de naturalidade ou contato perfeito dos dedos. LOD2 permanece com defeito anterior. Avisos históricos de referência de textura no FBX continuam registrados. Sem Unity, migração/golden/build/suíte completa ou aparelhos nesta fase de vídeo. Sem integração automática, dependências, serviços pagos ou alteração de arquivos protegidos.

Evidências/limitações/cinco passos: Docs/0.112.2/REVISAO.md. Estado do vídeo: Docs/0.112.2/VIDEO.md. Aguardar aprovação da mão antes de avançar.
