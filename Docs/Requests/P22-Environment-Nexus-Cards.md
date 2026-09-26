# P22 — pedido ao proprietário de gráficos

Data: 26/09/2026. Não editar caminhos de propriedade de gráficos pela engenharia
de UI/regras. A entrega v0.50.0 usa substitutos próprios em
`Assets/Scripts/Environment/` e texturas em `Resources/Textures/Biomes/`.

## Necessário para concluir o pedido visual

1. Kits modulares originais para Floresta Densa, Planaltos, Minas, Ruínas,
   Pântano e Cidade/Interior: árvores com raízes/galhos/copas pintadas, rochas,
   vegetação, pontes, casas, escadas, muros e interiores. Não aprovar formas
   simplesmente facetadas ou cubos escuros como cenário final.
2. Nexus em pedra clara e jardins, silhueta específica por função e módulos de
   expansão/segundo andar/detalhe de níveis 1–10, com portas compatíveis com
   a navegação e footprints atuais. Não alterar regras de progressão.
3. Atlas/decals originais e máscaras para materiais de solo em transições
   solo/pedra/lama/neve/caminho. Contraste legível em dia/noite/chuva.
4. Retrato de carta capturado do modelo real com iluminação e tratamento pintado,
   rim light e halftone leve; bronze 1–2, prata 3–4, ouro 5–6, diamante 7.
   Preservar atualização somente no avanço de estrela e snapshot de equipamento.
5. Fontes, LODs, colliders simplificados, orçamento de polígonos/draw calls e
   capturas de revisão dos assets na cena real. Sem material de terceiros sem
   licença; sem copiar designs/símbolos protegidos da referência.

## Integração preparada

- `StylizedBiomeMeshesP22.Apply` demonstra o ponto de substituição das malhas,
  mantendo colliders e posicionamento do mapa determinístico.
- `BattlefieldGroundURP` demonstra a mistura estocástica e variação macro.
- `AnimeUiThemeP22` e `HeroCardP22` são bases editáveis, não a carta final.
- Capturas de revisão em `Docs/0.50.0/Captures/` mostram a dívida restante.

Aprovação visual e perfil no hardware-alvo continuam pendentes. Este pedido
não autoriza expansão de mecânicas nem mudanças nos resultados de replays.
