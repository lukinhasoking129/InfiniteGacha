# Pedido ao responsável visual — v0.47.0

Os caminhos `Assets/Scripts/Visuals/**`, `Assets/Art/**` e o shader do personagem
permanecem sob propriedade do agente de gráficos. Para concluir a opção
“reduzir flashes e tremor”, integrar `PlayerAccessibility.ReduceMotion` à
resposta de hit/skill em `ModularCharacterView`, emissões do shader, VFX e
qualquer tremor de câmera introduzido futuramente. A implementação atual
suprime a trilha de slash da arena e a escala animada dos botões, sem alterar
o sinal determinístico de dano/ataque.

Para JA/ZH, selecionar fontes redistribuíveis, registrar licença em
`Docs/Licenses.md` e conectar fallbacks TMP. Não editar assets do manhwa.
