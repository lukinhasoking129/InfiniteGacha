# v0.112.0 — protótipo local de animações do goblin

15/10/2026. Branch `feat/goblin-animation-prototype-v1120`.

**Entrega parcial para avaliação humana; não é release integrado. A versão executável permanece 0.111.1.**

## Mudanças

- Seis clipes autorais no rig existente: Idle, Walk, Run, SwordSlash com espada suportada, Hit e Collapse.
- MP4 real de 45,708 s para revisão, com vistas, ciclos, transições, distância de combate, LODs e reprodução identificada da fórmula provisória.
- Scripts locais de autoria, render, roundtrip, decodificação e testes fora dos caminhos protegidos.
- Fontes, pesos, malhas, hierarquia e runtime preservados; nenhuma integração, save ou regra alterada.

## Arquivos desta entrega

- `Tools/AnimationPrototypes/GoblinV112/{motion,build,review,validate,media,test_prototype,probe_api}.py`.
- `Docs/0.112.0/PLANO.md`, `REVISAO.md`, `CHECKLIST.md`, testes/logs/JSON/capturas e `Video-r03/Goblin-aprovacao.mp4`.
- Notas em `Docs/Decisions.md` e `Docs/Licenses.md`.
- Workspace externo novo em `../AssetSources/AnimationPrototypes/v0.112.0/Goblin/r01`, `r02`, `r03`, preservando tentativas.
- Este arquivo. Nenhum arquivo Assets, Vendor ou de gameplay foi modificado por esta entrega.

## Testes e limitações

Sete hashes de fontes preservados; estrutura/UV/pesos, seis ações e três LODs reimportados no Blender. Dez métodos de teste offline: nove passam; um falha em três subcasos de piso. Falhas não removidas. Penetração amostrada até 1,69 cm. **LOD2 tem aberturas/triângulos destacados na caminhada.** Dedos, roupa/ombros e queda ainda precisam de revisão; não declarar naturalidade por métricas estruturais.

MP4 decodificado: 1.097 quadros, 24 fps, 1280×720. Workbench não certifica URP/PBR. Transições e comparação antiga são reproduções locais, não evidência Unity. Importador FBX emite aviso de caminho de textura; mapas externos utilizados na cena.

Guardas mantidas, sem interrupções por limite nesta rodada. Sem build/suíte Unity nesta fase, conforme pedido. Migração, replays e dispositivos não certificados. **Aguardar aprovação por movimento; não prosseguir para outra criatura nem integrar automaticamente.**

Evidências e como revisar em cinco passos: [Docs/0.112.0/REVISAO.md](Docs/0.112.0/REVISAO.md).
