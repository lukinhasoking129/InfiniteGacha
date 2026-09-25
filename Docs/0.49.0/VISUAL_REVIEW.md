# Revisão visual Built-in → URP

Capturas reais do player Windows offscreen em 1920×1080, no mesmo fixture determinístico. A simulação avança durante a medição, portanto posições e números da interface não são pixel a pixel idênticos.

| Nexus | Combate 10×30 |
|---|---|
| [Built-in](Captures/BuiltIn-Nexus.png) · [URP](Captures/URP-Nexus.png) | [Built-in](Captures/BuiltIn-Combat.png) · [URP](Captures/URP-Combat.png) |

Também foram capturados [Valemural](Captures/URP-Valemural.png) e [dez cartas de invocação](Captures/URP-Summon.png) em URP.

O ensaio posterior de compartilhamento de materiais tem [captura do Nexus com 48 residentes](Captures/URP-Nexus-Pooled.png). Não mostrou perda evidente de cor/solo em comparação com a candidata anterior, mas essa revisão visual não cobre cada cor do customizador.

Observações: o chão texturizado e as cores do cenário continuam visíveis; o kit Blender aparece em heróis e inimigos, e os painéis/câmeras RenderTexture não ficam em magenta ou vazios. A iluminação/toon muda perceptivelmente entre pipelines e precisa de aprovação visual. Os nomes pequenos sobre 48 residentes se sobrepõem; o HUD do combate 10×30 fica denso. Essas capturas **não** aprovam o acabamento de interface nem a paridade de cada material/efeito. O shader de compatibilidade não substitui a revisão do shader e dos assets sob propriedade do agente de gráficos (`Docs/Requests/P21-URP-Blender-Visual.md`).
