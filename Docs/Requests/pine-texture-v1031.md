# Repasse gráfico — pinheiro v0.103.1

O dono forneceu uma retextura Meshy e autorizou processar/admitir localmente.
UV, geometria e normais do FBX conferem byte a byte com a fonte anterior.
Não editar/reexportar os meshes ou criar novas árvores para atender esta troca.

Pacote canônico: Vendor/MeshyEnvironmentV1031/TreeEvergreen.
Mapas provisórios: Assets/Resources/EnvironmentMeshyV103/TreeEvergreen/RetextureV1031.
Material existente atualizado por API do Editor, preservando GUID, shader,
tint, escala de normal e fill. BaseColor/Normal fornecidos mantidos sem resize;
acabamento derivado mecanicamente R=metallic,A=1-roughness em espaço linear.
Os LODs/prefab/set e os quatro assets irmãos não foram editados.

Nenhum caminho protegido de gráficos tocado. Promover para a estrutura final
somente pelo proprietário desses caminhos, preservando os recibos/licença e
a aparência aprovada pelo dono. Evidências e limitações em Docs/0.103.1.
