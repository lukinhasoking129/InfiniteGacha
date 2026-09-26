# Capturas de áudio

Geradas pelo V052PlayModeChecks no Unity/Windows, com RenderTexture real.
PT-BR, EN e pseudo-localização; 1280x720, 1920x1080, 2520x1080,
2340x1080, 2556x1179, 2360x1640. Proporções de Android/iPhone/iPad
simuladas, NÃO capturas de dispositivos. PointerEventData exercita o protocolo
compartilhado de clique/arrasto, não prova dp/pt físico ou modo silencioso nativo.

A revisão visual deve acompanhar os checks: contagem de caracteres não
detecta vazamento de controles de fundo. O teste passou a exigir modal opaco
e controles inferiores inativos após a inspeção das primeiras capturas.

Reacoes-1920x1080 mostra os três slots textuais limitados na base.
Reacoes-Combate-1920x1080 é a captura de revisão do combate: a versão inicial
expôs que um canvas com ordem 300 ocultava os balões. O runner final exige
ordem superior ao HUD, ausência do briefing e separação do dock de comandos.
