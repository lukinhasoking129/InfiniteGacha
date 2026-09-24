# Pedido ao responsável pelo kit gráfico

v0.45.2: nenhuma edição autorizada aqui em Assets/Art, Assets/Scripts/Visuals,
Tools/Blender, Tools/URP, shader ManhwaCharacter ou materiais de personagens.

Solicitação futura: avaliar eliminação de módulos inativos na instanciação,
curvas/ossos desnecessários, bounds por animação e skinning fora da tela.
Não remover módulos que RefreshEquipment espera reencontrar nem alterar sockets.
O adaptador externo desta etapa reduz a frequência de pose por tamanho em tela
e usa os LODs existentes; não substitui a otimização interna do rig.

Critérios: mesmas seeds, cartas antigas imutáveis, equipamentos e poses
compatíveis; perfis reais antes/depois no Nexus e no combate com 10+ heróis.

Prioridade adicional: catálogo de inimigos. Os inimigos ainda usam a geração
legada, com várias peças e renderers; o estresse 10×20 precisa ser acompanhado
separadamente dos dois heróis da fatia. Consolidar suas partes por articulação
ou produzir malhas skinned apropriadas exige trabalho artístico e validação de
lesões, montarias, chefes e silhuetas — não apenas reduzir todos a uma forma.
