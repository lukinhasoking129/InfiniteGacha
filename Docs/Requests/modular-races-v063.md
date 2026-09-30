# Pedido ao agente de gráficos — raças e montaria do kit modular

Data: 29/09/2026. Estado: **auditoria concluída; produção de arte não iniciada**.
Branch de integração: `feat/kit-racas-montarias`. Nenhum FBX anterior deve ser
substituído. O `game-dev` 1.0.2 não está instalado neste host, portanto seu
fluxo de inspeção/normalização/benchmark não pode ser declarado concluído.

## Diagnóstico confirmado

`ProceduralAvatarFactory.Build` tenta `ModularCharacterFactory.TryBuild` antes
do fallback. `Supports` hoje só aceita `Human`; o overload de `CombatUnit`
rejeita inimigos e qualquer `unit.mounted`. O kit/asset
`Assets/Resources/VisualDefinitions/ManhwaSlice.asset` só referencia as bases
masculina/feminina, oito prefabs de arma e os movimentos existentes. Não há
slot racial nem pose de montaria. `ModularCharacterView.ConfigureModules`
ativa Body, Face, Hair, roupas, armaduras e carga pelos nomes existentes.

## Ordem incremental

| Prioridade | Raça/estado | Fração teórica P17 | Arte necessária |
| --- | --- | ---: | --- |
| 1 | Dwarf | 8,33% | Corpo/rosto baixos e robustos, barba/cabelo, duas anatomias, roupas/armaduras ajustadas |
| 2 | Fae | 7,22% | Orelhas, asas, abertura de capa/armadura, LOD e animação |
| 3 | Sylvan | 4,44% | Orelhas e perfil facial distintos |
| 4 | Beastkin | 3,89% | Focinho, orelhas, cauda e roupas adaptadas |
| 5 | Draconid | 3,89% | Chifres, escamas, cauda e encaixes de armadura |
| 6 | Demonkin | 2,78% | Chifres/cauda originais e encaixes |
| 7 | Revenant | 2,78% | Silhueta/material próprios além de troca de cor |
| paralelo | Humano montado | depende de missão | Pose sentada, vestes adaptadas, interação com selim e animação sem foot placement |

Os percentuais são pesos calculados, **não medições do gerador**. Cada mundo
novo permite humano e três das demais raças. O humano é ~66,67% na mistura
teórica dos temas. A amostra real antes/depois será registrada por raça.

## Primeira fatia proposta

- Reutilizar o rig, nomes de ossos/sockets e materiais do kit v0.44; criar
  script novo `Tools/Blender/build_race_mount_slice.py`. Não chamar o `main()`
  nem `animation_library()` de `build_character_slice.py`, pois sobrescrevem
  arte e clips anteriores.
- Fontes novos: `Assets/Art/Source/Blender/{DwarfMale,DwarfFemale,RiderMale,RiderFemale}-v063.blend`.
- FBX novos: `Assets/Art/Characters/Generated/{DwarfMaleKit,DwarfFemaleKit,RiderMaleKit,RiderFemaleKit}.fbx`
  e `Assets/Art/Animations/Generated/MountedMotion.fbx` com ação `MountedSeat`.
- A variante montada deve manter a raiz e alinhamento da montaria atual,
  dobrar quadris/pernas no selim, conservar as mãos na arma e suspender
  `ModularFootPlacement` durante o estado montado.
- Acrescentar referências a variantes na definição visual e só então abrir
  `Supports`/`TryBuild` para a raça ou montaria validada. Inimigos continuam
  fora do escopo desta fatia e não devem ser habilitados por engano.
- Inspecionar frente/lado/costas, LODs, roupas e armaduras, Nexus, combate e
  carta; rodar amostra determinística do gerador P17 e perf comparable ao
  baseline P03/P21. Sem capturas e testes, estado permanece **parcial**.

As famílias `Firearm` (pistola/mosquete/rifle) e `Thrown` (chakram) continuam
sem malha modular. Não alterar a lista de suporte até terem modelos e poses.
