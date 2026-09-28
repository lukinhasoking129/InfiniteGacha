# Pedido ao responsável por gráficos — v0.57.0

Sem alterações em Assets/Art, Assets/Scripts/Visuals ou ferramentas Blender/URP nesta tarefa.

1. O Salão recebeu arquitetura original procedural em `NexusWorldView.Memorial.cs` fora das pastas protegidas. Substituir por módulo artístico aprovado preservando porta, footprint 2×2 e seleção.
2. Adicionar representação visual das lesões por região (braço/mão/perna/olho) no rig modular. `CombatUnit.combatInjury` e `injuredRegion` já reduzem movimento, alcance/visão e empunhadura nas regras. Não remover membros da simulação ou trocar seeds para fins de VFX.
3. Oito relíquias de memória: martelo, entalhe, caneca, bolsa de sementes, empunhadura, boneco, caderno, pingente. Seus IDs e seeds persistem em `HeroMemorialRecord`. São lembranças, não equipamentos mágicos ou buffs.

Capture comparações em humano homem/mulher e classes/raças suportadas antes de integrar. As raças sem kit final continuam usando a apresentação antiga, honestamente identificada como limitação.
