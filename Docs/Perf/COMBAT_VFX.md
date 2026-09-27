# Orçamento de VFX de combate — P13 / v0.53.0

Configuração: `Assets/Resources/CombatPresentation/Profile.asset`, schema 1.
Validator roda no build e rejeita recursos ausentes, NaN/infinito e limites inválidos.

| Limite | PC | Android/iOS |
| --- | ---: | ---: |
| Partículas vivas | 768 | 256 |
| Novas partículas por quadro | 96 | 32 |
| Números TMP ativos | 32 | 16 |
| Eventos aguardando processamento | 128 | 128 |
| Renderers de partículas | 1 | 1 |

Partículas são quads de uma malha dinâmica e material compartilhado. Capacidade
máxima: PC 3.072 vértices / 1.536 triângulos; mobile 1.024 / 512. Isso não inclui
HUD, personagens, terreno ou VFX anteriores do cenário. O renderer pode participar
de mais de uma câmera/pass; **não equivale a um draw call global medido**.

Até 22 m: emissão integral; 22–45 m: um em cada três candidatos; além de 45 m
ou fora da viewport: descarte. Excesso de fila/pool/emissão também é descartado.
Hit-stop tem cooldown mínimo de 120 ms para multidões não congelarem continuamente.
Drama: intervalo mínimo de 3 s, slow até 650 ms; zoom máximo de 9% por 800 ms.

Resultados: `Docs/0.53.0/vfx-budget-pc.csv`, `vfx-budget-mobile.csv` e
`valemural-fixture.csv`. Saturação não certifica FPS no aparelho. GC de toda a
apresentação, GPU, temperatura e redução de draw calls global devem ser medidos
separadamente; não são presumidos zero. Os pools são fixos após inicialização,
mas aprendizado de habilidades/avisos/refresh de equipamento podem alocar.

As metas P03 permanecem: PC 60 FPS normal/45 grande; aparelho mínimo 30 FPS.
Sem dispositivos disponíveis, **não certificado**; iOS **[não validado em dispositivo]**.
