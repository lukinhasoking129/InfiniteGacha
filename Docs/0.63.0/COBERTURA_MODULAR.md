# Cobertura do kit modular — linha de base

Em 29/09/2026, o Unity 2022.3.62f3 executou `V063ModularCoverageChecks.RunBatch`
em sessão de validação (`-infiniteGachaValidation`), sem usar o save pessoal.
Foram 50 mundos P17 determinísticos, com 20 invocações em cada um dos três
altares por mundo: **3.000 heróis**. O runner instanciou o kit real via
`ModularCharacterFactory.TryBuild` e destruiu cada avatar após a verificação.
Uma coorte **sintética** montada de 600 instâncias testou o overload de
`CombatUnit`; ela não estima frequência de montarias em campanha.

| Raça | Gerados | Kit modular | Fallback por primitivas |
| --- | ---: | ---: | ---: |
| Human | 2.042 | 2.042 | 0 |
| Dwarf | 285 | 0 | 285 |
| Fae | 195 | 0 | 195 |
| Sylvan | 168 | 0 | 168 |
| Beastkin | 125 | 0 | 125 |
| Draconid | 98 | 0 | 98 |
| Revenant | 46 | 0 | 46 |
| Demonkin | 41 | 0 | 41 |
| **Total** | **3.000** | **2.042 (68,07%)** | **958 (31,93%)** |

Todas as 600 instâncias sintéticas montadas caíram no fallback, inclusive 416
Human. A sequência de identidades teve checksum `1738411824`; o runner agora
o fixa como golden master para detectar alterações indevidas na geração.
O detalhamento por altar e raça está em `modular-coverage-baseline.csv`.

Ordem por incidência **medida**: Dwarf, Fae, Sylvan, Beastkin, Draconid,
Revenant, Demonkin. Como cada mundo tem raças distintas, a ordem de um save
individual pode variar. Montaria humana pode ser tratada em paralelo, mas
precisa de pose sentada, roupa adaptada e apoio dos pés desligado antes de
liberar a via modular.

A comparação automática com `EquipmentTaxonomyRules` registrou 16/16 armas de
espada, 10/10 de haste, 7/7 de impacto, 6/6 de arco, 4/4 machados, 3/3
adagas, 3/3 cajados, 2/2 bestas e 1/1 escudo aceitos por `Supports` para
Human. `Firearm` está em **0/3** e `Thrown` em **0/1**. Aceito pelo gate não
significa modelo específico: funda/zarabatana ainda compartilham o arco e
varinha/grimório o cajado. Detalhamento em `weapon-coverage-baseline.csv`.

## Candidato 1 — Dwarf e Human montado

Com os quatro prefabs de corpo novos importados e o cavalo autoral, o mesmo
runner passou com o **mesmo checksum `1738411824`**. Dwarf passou de 0/285
para **285/285** modular; Human permaneceu 2.042/2.042. Cobertura geral não
montada passou de 2.042/3.000 (68,07%) para **2.327/3.000 (77,57%)**;
fallback caiu de 958 para **673** heróis (−285, ou −29,75% do fallback inicial).
Na coorte sintética montada, Human passou de 0/416 para **416/416**; as outras
184 montarias permanecem fallback. `modular-coverage-candidate1.csv` preserva
as contagens por altar/raça. `TryBuild` foi verificado quanto à existência de
`SkinnedMeshRenderer` com malha não vazia; não substitui inspeção visual.

Estado: **Dwarf e Human montado implementados, aceite visual ainda em revisão**.
Fae, Sylvan, Beastkin, Draconid, Revenant e Demonkin permanecem intencionalmente
no fallback. A captura de uma nova raça em Nexus/combate e a comparação P03
antes/depois ainda são pendentes. Não se pode afirmar ausência de regressão de
desempenho até medir o build com o mesmo cenário e hardware.

## Candidato 2 — Fae e Sylvan

Quatro novas bases Fae/Sylvan passaram na importação e nas capturas isoladas
frente/perfil/costas. A repetição do runner manteve o checksum `1738411824`:
**2.690/3.000 (89,67%)** dos heróis sem montaria usam agora o kit. O fallback
caiu a **310 (10,33%)**. Fae: 195/195; Sylvan: 168/168; Dwarf: 285/285;
Human: 2.042/2.042. As 416 montarias humanas permanecem modulares; outras
184 montarias da coorte sintética seguem no fallback. CSV por altar:
`modular-coverage-candidate2.csv`. Falta validar as novas raças em cenas reais
e produzir Beastkin, Draconid, Revenant e Demonkin antes de declarar cobertura
completa.

## Candidato final — todas as raças jogáveis a pé

Após importar as bases masculina e feminina das oito raças, a mesma amostra
de 3.000 invocações passou com **3.000/3.000 avatares modulares (100%)**,
contra 2.042/3.000 (68,07%) na linha de base. Por raça: Human 2.042/2.042,
Dwarf 285/285, Fae 195/195, Sylvan 168/168, Beastkin 125/125,
Draconid 98/98, Revenant 46/46 e Demonkin 41/41. O checksum de identidades
continuou `1738411824`. O teste inspeciona malha ativa, módulo racial
correspondente e, para montados, malha do cavalo e proteção do cavaleiro.
As contagens por altar estão em `modular-coverage-final.csv`.

Na coorte **sintética** de 600 montados, **600/600** usaram o kit, incluindo
416 Human e 184 das demais raças. O gate exige par de prefabs raciais e
cavalo FBX; os não-humanos reutilizam o próprio rig racial com pose sentada,
não um humano recolorido. Não é uma taxa de montaria observada em campanha.
As capturas isoladas de frente/perfil/costas, Nexus e combate estão em
`Captures/`. A captura não substitui inspeção prolongada de animação nem
comprova contato da mão com rédeas.

As quatro armas antes ausentes passaram no gate após importação de modelos
próprios: `Pistol`, `Musket`, `Rifle` e `Chakram` (3/3 `Firearm`, 1/1
`Thrown`). `weapon-coverage-final.csv` contém a taxonomia completa. Outras
subcategorias continuam compartilhando representantes da família.
