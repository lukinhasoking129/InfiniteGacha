# Capturas v0.70.0 — pendentes

Nenhuma captura nova foi produzida: o dono suspendeu testes gráficos por
segurança. Não reutilizar imagens antigas como prova desta versão.

`V070PlayModeChecks.RunBatch` prepara capturas de comparação de atributos,
subtipo, estoque completo/filtro e explicação do ouro, com checagem de raycast
para mouse/toque. Opt-in via `Tools/ValidateItemsDetails.ps1 -IncludeUI`.

Após liberação, repetir em 1280×720, 1366×768, 1920×1080, 2560×1440,
3840×2160 e 21:9; PT-BR/EN/pseudo-loc; paisagem de celular/tablet e safe area.
O runner atual usa o tamanho configurado do GameView: não certifica a matriz
inteira, DPI ou aparelho automaticamente. Android/iOS continuam não certificados.
