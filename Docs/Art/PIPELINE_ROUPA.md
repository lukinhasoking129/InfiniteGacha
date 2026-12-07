# Roupa modular sem pintar pesos manualmente — v0.109.0

Este é um pipeline local de **transferência geométrica**, não uma garantia de
que qualquer malha do Meshy servirá em qualquer corpo. Encaixe, pose neutra,
cobertura, UVs e topologia continuam importando. A rotina não remodela a peça,
não faz tecido físico e não inventa blend shapes de porte.

## Cinco passos

1. **Concept no Scenario → modelo no Meshy.** Use sua conta e seus direitos.
   Peça uma única roupa, sem personagem/corpo dentro, em pose neutra compatível,
   vista completa e escala real. Registre referência, licença e procedência em
   Docs/Licenses.md antes da admissão. Nenhuma API paga é chamada pelo script.
   Para esta validação foi usada uma camisa autoral do kit, sem pesos e sem rig;
   não é uma roupa nova do Meshy nem certificação de uma conta externa.
2. **Alinhar, não pintar.** Importe o corpo do projeto e a peça no Blender.
   Ambos devem ocupar a mesma posição/escala em metros na mesma pose de repouso.
   Ajuste a peça para cobrir o corpo sem cruzar braços/pernas. Não altere o FBX
   mestre. Exporte só a peça para um NOVO FBX. O rig genérico dela, se existir,
   será descartado na cópia em memória; o original não muda. Roupa distante da
   superfície, membros colados ou saias/capas muito soltas exigem revisão de
   encaixe: transferência de peso não resolve esses casos automaticamente.
3. **Transferir com as guardas.** Feche Unity/Blender por conta própria. Use
   Tools/AssetIntegration/InvokeGuardedBlender.ps1, apontando para o script
   Tools/Blender/transfer_weights.py. Escolha nomes EXATOS de superfícies doadoras
   do kit, apenas uma variante e um LOD de cada parte necessária. Não use todas
   as roupas sobrepostas como fonte. Para camisa, o teste usa Top0_LOD0; para
   inferiores/botas, comece por Bottom0_LOD0/Boots0_LOD0 e valide separadamente.
   O mesh Body_LOD0 sozinho pode não cobrir o torso escondido sob roupa: escolha
   superfícies já pesadas que realmente cubram sua peça, repetindo --source-mesh
   se necessário. --max-distance é um limite geométrico, não um botão para
   aceitar qualquer encaixe. Saída existente nunca é sobrescrita.
4. **Importar e anexar no Unity.** Copie o FBX aprovado para uma pasta NOVA
   Assets/Resources/ModularGarments/<SuaPeça>/, fora da arte protegida. Import
   Animation desmarcado, Optimize Game Objects desmarcado, Read/Write ligado,
   materiais do kit por vertex color; rig completo preservado. Selecione o FBX
   e use Assets → Infinite Gacha → Peça modular → Criar prefab skinned validado.
   O helper remove Animator/Animation da referência e verifica bones/rootBone
   e bind poses antes de salvar. Nenhum segundo esqueleto será usado em runtime.
   Na definição ManhwaSlice, aumente topPrefabs/bottomPrefabs/bootsPrefabs e
   coloque o prefab no índice global escolhido, deixando os originais nulos
   (Top0–11, Bottom0–5, Boots0–2). Não mova entradas existentes. Por exemplo,
   Top12 é a camisa masculina transferida; Top13 é o protótipo feminino do P50,
   não a mesma transferência. A anatomia/gênero correto deve ser escolhido
   explicitamente, não inferido pelo nome do arquivo.
5. **Conferir movimento ANTES de usar em massa.** Use o laboratório/cena de
   revisão modular e SetWardrobeStyle(slot, índice), ou o profile visual local.
   Verifique Idle/Walk/Run/Slash/Thrust/Chop/Smash e as demais poses, de frente,
   lado e costas, LODs e transições. Observe ombros, axilas, cotovelos, quadril,
   joelhos, punhos e tornozelos. Teste os portes realmente suportados pela peça.
   Se houver rasgos/interseções, volte ao encaixe/fonte de pesos; não remova o
   gate de bind pose. Preferências/consulta não mudam personagem nem save.

## Exemplo exato do teste isolado

Execute no PowerShell, na raiz do projeto. Para repetir, escolha nomes de
pastas de saída/receipt que ainda NÃO existem:

```powershell
$root=(Get-Location).Path
& ./Tools/AssetIntegration/InvokeGuardedBlender.ps1 `
  -Script Tools/Blender/transfer_weights.py `
  -ScriptArguments @(
    '--body', "$root/Assets/Art/Characters/Generated/MaleKit.fbx",
    '--piece', "$root/Docs/0.109.0/Pipeline/Inputs/Top12_raw.fbx",
    '--source-mesh', 'Top0_LOD0',
    '--body-colors', 'LINEAR', '--piece-colors', 'LINEAR',
    '--name', 'Top12_LOD0',
    '--out', "$root/Docs/ArtRuns/MinhaCamisa/Top12_LOD0.fbx",
    '--blend-out', "$root/Docs/ArtRuns/MinhaCamisa/Top12_processed.blend"
  ) -Output Docs/ArtRuns/MinhaCamisa-Receipt -TimeoutSeconds 300
```

Abra o .blend, selecione o rig do projeto, entre em Pose Mode e rotacione
LeftUpperArm/LeftLowerArm ou LeftUpperLeg/LeftLowerLeg para conferir a peça.
Volte à pose de repouso antes de nova exportação. O .blend não substitui a
validação com as animações e o attach no Unity.

## Contrato técnico

- Blender testado: 4.4.3. Data Transfer modifier em POLYINTERP_NEAREST,
  fonte/destino explícitos, nomes de grupos, máximo 4 influências normalizadas.
  Vértices sem peso, NaN e fontes/destinos ambíguos são erros, não sucesso parcial.
- FBX: -Z forward / Y up; FBX_SCALE_UNITS, sem leaf bones, sem bake de animação,
  colors_type LINEAR para preservar a paleta. Primeira tentativa sem a convenção
  de unidades foi recusada pelo Unity e está preservada em Pipeline/Output.
- A exportação Output-UnitsFix passou pelo gate original de esqueleto, mas
  a revisão visual encontrou cores incorretas. A tentativa posterior de
  decodificação linear nativa também estava errada e permanece registrada.
  Auditoria local da API Blender4.4 revelou importação FBX SRGB por padrão.
  O canal vermelho do kit é ID numérico de categoria, NÃO uma cor a converter.
  O script agora importa corpo/peça explicitamente em LINEAR e exporta LINEAR;
  --body-colors/--piece-colors permitem opção explícita para dados de cor reais.
  Não aplicar conversões gamma/linear cegamente a máscaras. Reteste em
  Output-PaletteFix executado e admitido no Unity. Capturas finais em
  ../0.109.0/WardrobeCaptures/20261014-113516 foram revisadas com paleta correta;
  a aprovação é dessas amostras, não das tentativas rejeitadas.
- Não aplicar escala/rotação ao ESQUELETO depois de pesar. Nomes iguais não bastam:
  as bind poses precisam ser as do rig original. O attach mantém o gate de 0,002
  por elemento de matriz; não o reduz nem calcula bind usando pose animada.
- Camisa de teste tem 954 vértices antes da triangulação/importação e não carrega
  Slender/Powerful. Validada inicialmente no corpo equilibrado. Blend shapes de
  porte exigem variantes/deltas compatíveis e teste próprio; não foram gerados.
- Prototype LOD0 é reutilizado nos três níveis, sem otimização nova de distância.
  Arte de produção deve fornecer LODs próprios com o mesmo rig/material e revisão.
- Materiais Meshy PBR não são automaticamente traduzidos para o shader do kit.
  O exemplo usa UVs/cores autorais já compatíveis. Para roupa texturizada nova,
  confira o contrato de material antes de substituir sua textura pela paleta.
- O teste real não certifica roupas arbitrárias, caudas/montarias ou aparelhos.

## Índices e comandos

### Rosto rígido e cabelo

FacePrefabs usa o mesmo contrato rígido do cabelo do P50: MeshRenderer/MeshFilter,
sem SkinnedMeshRenderer, Animator, scripts, câmera ou colisores no prefab.
Escala em metros, frente+Z/cima+Y no Unity após correção de importação; normalize
na cópia derivada, nunca no FBX mestre. Pivot do prefab deve corresponder ao
ponto do socket em Head (FaceAnchor em Model: x0/y1,70m/z0), não ao centro do bounding box
nem à ponta do queixo. Use os prefabs técnicos como referência de encaixe;
não aplique duas vezes sua correção de eixo/offset. Cabelo e rosto usam catálogos
separados; Face0–5 e Hair0–9 nulos preservam as sub-malhas originais.

Neste kit os rostos auditados só tinham influência Head e nenhum morph facial,
por isso o socket rígido reproduz seu movimento. Isso NÃO suporta futura
expressão facial/skinning de pescoço arbitrário. Confira15clips de frente/lado,
LOD e transições antes de admitir uma face nova. Materiais PBR novos não são
convertidos para a paleta do kit automaticamente. Checklist do cabelo existente:
ModularAttachments-v108.md. Índices técnicos atuais Face6masculino/7feminino,
Hair10; eles não entram em um novo sorteio nem alteram retratos persistentes.

Arrays esparsos são índices globais, não listas relativas de novidades. Arrays
vazios/entradas null mantêm os estilos embutidos. Índice inválido usa fallback
embutido seguro (último estilo válido) e não deixa o corpo sem cobertura.
SetWardrobeStyle só altera o profile visual da instância. A geração por seed
permanece com 12/6/3 estilos originais para não mudar heróis/replays existentes.
Não há editor de cosméticos persistente ou sorteio novo nesta mudança.

TryAttachSkinnedPiece continua aceitando peça explícita e mantendo a anterior
se falhar. Attach/detach manual têm precedência sobre o catálogo até seleção
explícita por SetWardrobeStyle. Equipamento não ressuscita uma peça removida.
Armaduras mantêm TopLining e os inferiores/botas ajustados das regras atuais;
roupa externa reaparece quando a armadura é removida, sem mudar seu efeito.

## Ossos esperados

Os 42 nomes de ossos originais estão em ../0.108.0/Native/20261013-212048/bones.txt.
Não renomear nem criar Root.001/Head.001 para a peça. Pode usar um subconjunto
de bones[], mas preserve o rig/pose de referência ao exportar:

Root, Hips, Spine, Chest, Neck, Head;
Left/RightShoulder, UpperArm, LowerArm, Hand;
Left/RightIndexProximal, IndexDistal, MiddleProximal, MiddleDistal,
RingProximal, RingDistal, LittleProximal, LittleDistal, ThumbProximal, ThumbDistal;
Left/RightUpperLeg, LowerLeg, Foot, Toes.

## Evidência e limitações

Estado atualizado em ../0.109.0/CHECKLIST.md. Fonte original fornecida pelo dono
em ../0.109.0/Source/transfer_weights.original.py, não executada cegamente.
O script adaptado preserva digests das fontes e registra pesos/bones/saída.
Relatório numérico não equivale a aprovação visual. O dono pode repetir sem
pintura de pesos para peças alinhadas compatíveis; casos que falham precisam
ser corrigidos, não escondidos. Android/iOS não validados em dispositivo.

Referências técnicas consultadas:
[Blender DataTransferModifier](https://docs.blender.org/api/main/bpy.types.DataTransferModifier.html),
[Unity BakeMesh 2022.3](https://docs.unity.cn/2022.3/Documentation/ScriptReference/SkinnedMeshRenderer.BakeMesh.html).
A API instalada é conferida por execução; a página Blender 4.4 não pôde ser
aberta pelo serviço web. Nenhuma licença de terceiro foi inventada.
