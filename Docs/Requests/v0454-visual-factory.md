# Pedido ao responsável por gráficos — ProceduralAvatarFactory

**Escopo:** após estabilizar v0.45.4, dividir
`Assets/Scripts/ProceduralAvatarFactory.cs` (70.608 bytes) por responsabilidade
visual, mantendo o comportamento e os hashes de aparência. O arquivo inteiro
consiste em apresentação (cor, malha, equipamento, rig/pose ou material), salvo
pequenas rotinas auxiliares que não justificam uma divisão não visual isolada.

Não alterar seeds, número/ordem de chamadas a `DeterministicRandom`, pontos de
encaixe, construção de armas ou aparência salva. Usar partial classes ou
componentes em caminhos sob responsabilidade de gráficos e comparar Nexus,
combate, retrato e cartas antes/depois. Este pedido não autoriza a engenharia
de regras a editar `Assets/Scripts/Visuals/**` ou assets protegidos.
