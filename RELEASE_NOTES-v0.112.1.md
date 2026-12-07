# v0.112.1 — revisão do protótipo do goblin

Branch feat/goblin-animation-revision-v1121. Não integrado; executável e formato de save inalterados.

Revisão solicitada pelo dono: braço/punho e empunhadura, cabeça voltada para a frente e queda menos artificial. Novo candidato r06 com relação anatômica do punho preservada, rotação explícita do corte, pegada recalibrada, olhar elevado e queda apoiada para a frente. Nada produzido para outra criatura.

Arquivos: Tools/AnimationPrototypes/GoblinV1121/{motion,build,review,inspect_revision,contact_probe,check_revision,test_revision}.py; Docs/0.112.1 com plano, revisão, checklist, testes, JSONs, logs, stills e vídeo; esta nota; registro em Docs/Decisions.md. Workspace externo AnimationPrototypes/v0.112.1/Goblin/r01–r06 preservado. Scripts0.112.0 reutilizados somente leitura. Nenhum Assets/Vendor/caminho protegido alterado.

Dez testes offline originais e quatro novos passam emr06 (14 métodos). Estrutura, UVs, pesos, três LODs e sete hashes preservados; seis clipes reimportados no Blender. Testes adicionais percorrem todos os quadros baked. MP4 final decodificado:43,75s/1280×720/24fps/1.050quadros. Não equivalem à aprovação de naturalidade. LOD2 permanece visualmente defeituoso; pegada, contato da espada/corpo e queda precisam de avaliação humana. Avisos históricos de caminhos de textura no FBX continuam registrados.

Sem Unity/build/suíte completa durante a revisão de vídeo, conforme escopo. Sem integração, regras, RNG, save, serviços pagos ou dependências novas. Referências reutilizadas da0.112.0, sem nova alegação de inspeção de vídeo externo. Guardas e tentativas anteriores preservadas.

Evidências, limitações e cinco passos: Docs/0.112.1/REVISAO.md. Estado do MP4: Docs/0.112.1/VIDEO.md. Aguardar resposta do dono antes de qualquer integração.
