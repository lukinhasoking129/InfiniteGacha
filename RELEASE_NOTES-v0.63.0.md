# v0.63.0 — Cobertura modular por raça e montaria

## Mudanças

- O kit modular passa a atender Human, Dwarf, Fae, Sylvan, Beastkin,
  Draconid, Revenant e Demonkin a pé, com variantes masculina e feminina,
  proporções e peças raciais próprias. A seed visual continua determinística.
- As oito raças montadas usam o kit com cavalo autoral e pose sentada;
  Human utiliza corpo de cavaleiro próprio e as demais preservam a malha
  racial com a pose montada. O estado anterior recorria às primitivas.
- `Pistol`, `Musket`, `Rifle` e `Chakram` ganharam modelos originais e
  cobertura modular (antes 0/3 Firearm e 0/1 Thrown).
- O gate de `ModularCharacterFactory.Supports` exige prefab real antes de
  aceitar raça, arma ou estado montado. Equipamentos continuam atualizando
  sem alterar a simulação.
- Capturas isoladas e em Nexus/combate, fonte Blender, scripts de geração,
  FBX, prefabs e verificações automáticas foram adicionados.
- Runner de testes isolados com reserva de RAM, limite de memória do Unity,
  dois workers e telemetria para a retomada após a tela azul do host.

## Arquivos criados e modificados

- Arte nova em `Assets/Art/Characters/Generated/`,
  `Assets/Art/Equipment/Generated/` e `Assets/Art/Source/Blender/`;
  scripts autorais em `Tools/Blender/`.
- `ModularCharacterDefinition`, `ModularCharacterFactory`,
  `ModularCharacterView`, `ModularMountVisual`, ferramenta de importação e
  `ManhwaSlice.asset`.
- `Assets/Editor/V063ModularCoverageChecks.cs`, verificações e capturas
  visuais em `Assets/Editor/ModularCharacterTools/`. `V055DomainChecks` e
  `V061DomainChecks` agora testam migração com fixtures históricas, sem
  depender do estado atual do save pessoal.
- `README.md`, `GachaUI.cs`, `ProjectSettings.asset`, `Docs/Decisions.md`,
  `Docs/Backlog.md`, `Docs/0.63.0/` e este arquivo.
- `Tools/InvokeGuardedUnityCheck.ps1`; estado da retomada em
  `Docs/0.63.0/HOST_STABILITY.md`.

## Validação e limites

O estado verificável dos testes, build e desempenho está em
`Docs/0.63.0/CHECKLIST.md` e `PERFORMANCE.md`. A amostra determinística de
3.000 invocações passou de 68,07% para 100% de cobertura modular **a pé**;
o checksum de identidade permaneceu `1738411824`. A coorte montada é
sintética: 600/600 instâncias modulares, de todas as raças.
Não foi alterado o formato do save. Nenhum asset externo foi baixado.
Android/iOS não foram validados em dispositivo; arte e animações ainda
precisam de revisão artística prolongada em gameplay. Mãos nas rédeas,
animação montada longa e arremesso visual do chakram continuam pendentes.
A suíte completa desta revisão está parcial: a repetição com os prefabs
versionados foi interrompida por tela azul do Windows. A rodada anterior
76/76, feita sem esses prefabs no checkout, foi rejeitada como certificação
final. A causa da tela azul não foi identificada.

## Como testar em cinco passos

1. Abra a branch `feat/kit-racas-montarias` na Unity 2022.3.62f3.
2. Rode `V063ModularCoverageChecks.RunBatch` com `-infiniteGachaValidation`
   e compare `Docs/0.63.0/modular-coverage-final.csv`.
3. Abra `Docs/0.63.0/Captures/` e compare frente, perfil, costas, Nexus e
   combate das raças novas e do cavaleiro.
4. Em uma campanha de teste, invoque heróis de raças distintas e troque
   equipamento; confirme que malha, arma e descrição continuam coerentes.
5. Confira `Docs/0.63.0/CHECKLIST.md` antes de interpretar build e benchmark
   como aprovação final da arte ou meta de FPS.
