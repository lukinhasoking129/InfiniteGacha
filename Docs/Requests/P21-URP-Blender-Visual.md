# Solicitação ao responsável pelos arquivos visuais — P21

O projeto principal está preparando a migração URP 14.0.12 e mede a linha de base antes de produzir mais arte. Não alterar os fontes Blender nem o shader original nesta branch de engenharia.

1. Portar `Assets/Resources/ManhwaCharacter.shader` para URP mantendo resposta distinta de pele/tecido/couro/metal, contorno, sombras, rim e emissão; preservar MaterialPropertyBlock ou propor variante compatível com SRP Batcher por medição real.
2. Revisar os FBX e malhas em `Assets/Art/**` e os scripts de `Assets/Scripts/Visuals/**` para LOD0 só em retrato/close, LOD1 de combate e LOD2 de multidão. Relatar triângulos, renderers e deformações de Blender com os testes existentes.
3. Verificar sockets/empunhadura, UVs/atlas, animações, retratos e câmera/RenderTextures em URP. Registrar capturas lado a lado e diferenças visuais concretas.
4. Evitar regenerar assets ou alterar prefabs nesta tarefa sem que o custo de render e o orçamento de hardware tenham sido medidos.

Os shaders de compatibilidade criados fora dos caminhos reservados são provisórios; não os considerar acabamento artístico final. O teste existente `ModularCharacterChecks` e os demais checks do kit serão executados sem reconstruir os FBX.
