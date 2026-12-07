# v0.112.4 — percurso externo do polegar do goblin

Protótipo local r03 na branch feat/goblin-thumb-grip-v1124; sem integração.

Corrige a oposição do polegar com rotações de Bone_032/031/030 e encaixe do cabo, sem malha/pesos/bind pose novos ou espelhamento. Demais2.628 canais idênticos;72 alterações somente no polegar. Antebraço/punho, demais dedos, corpo/cabeça/pernas/queda e tempos preservados.

20testes offline aprovados;239quadros baked×3LODs sem cruzamentos estritos nas regiões medidas do polegar/dedos e com polegar no lado externo. FBX roundtrip e fonte fresca preservam45ossos,3LODs,6actions, geometria/pesos/UV. Zero no detector não significa contato/volume perfeitos nem aprovação artística. MP4 final Video-r04 concluído/decodificado/inspecionado:24,875s,597quadros,24fps,1280×720. Identidade/limites em Docs/0.112.4/VIDEO.md.

Novos scripts Tools/AnimationPrototypes/GoblinV1124/{inspect_thumb,thumb_variants,thumb_geometry,search_thumb,render_selected,build,check_thumb,test_thumb,review}.py; Docs/0.112.4 com plano/provas/testes/capturas/vídeo/limites; esta nota e Docs/Decisions.md. Trabalho externo novo em AssetSources/AnimationPrototypes/v0.112.4/Goblin/r03. R01 falhou/preservado;R02 ficou restrito ao LOD0 e foi substituído, não sobrescrito. Render de enquadramento r03 cancelado apenas no processo próprio e preservado; r04 corrige a obstrução do chão no close. Nenhum aplicativo do dono foi encerrado.

Limites: pesos/baixa densidade e defeitos gerais de LOD1/LOD2 continuam; aviso histórico de textura do FBX. Workbench não certifica URP. Sem Unity, build/suíte/migração/golden/dispositivos nesta fase de vídeo, conforme pedido; sem mudança do save/executável, runtime/regras, caminhos protegidos, dependências, uploads ou chamadas pagas. Aguardar aprovação explícita do polegar antes de integrar/avançar criatura.

Cinco passos e checklist: Docs/0.112.4/REVISAO.md e CHECKLIST.md.
