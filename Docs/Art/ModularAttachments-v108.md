# Peças modulares externas — contrato v0.108.0

## Cabelo rígido (etapa 1 validada em 13/10/2026)

- Prefab independente, sem SkinnedMeshRenderer, Animator, esqueleto, câmera, scripts de gameplay ou colisores. Use MeshFilter + MeshRenderer; LODs opcionais.
- Trabalhe no espaço de autoria de `Model`, unidade de referência em metros. Não incorpore a escala de mundo de 1,25 nem a variação de altura/largura: o personagem já aplica essas transformações.
- Pivot na base do couro cabeludo. No kit humano atual o socket fica em `(0, 1.70, 0)` no espaço de Model; o mesh deve conter vértices relativos a esse pivot, não ao centro do bounding box.
- Prefab local: posição zero, rotação identidade e escala um. A correção já aplicada a Model segue o FBX existente: Blender -Y frontal → Unity +Z e correção de 180° em Model. Confira com o corpo de referência; não adicione uma segunda correção de 180° ao cabelo.
- O socket é filho de Head, criado na pose de referência. Nunca anime o socket por um relógio separado nem tente acompanhar a cabeça com Update.
- O shader/paleta compartilhados continuam oficiais. A geometria do kit usa cores de vértices para as regiões de tingimento; cabelo novo deve respeitar esse contrato. Um material PBR Meshy arbitrário não é automaticamente compatível com o shader de personagem.
- `hairPrefabs` usa índices globais, esparsos: 0–9 nulos conservam os dez estilos embutidos; índice 10 contém o topete de demonstração. Um prefab não nulo substitui o cabelo embutido, sem somar geometrias. Índice sem prefab usa fallback embutido 0–9.
- A geração padrão de perfis permanece em 0–9 para conservar aparências e seeds antigas. Novos índices são escolhas explícitas de apresentação, não uma mudança no sorteio da campanha.
- LODs da peça entram no LODGroup do corpo; grupos internos são desativados em runtime. Não crie um controlador de LOD concorrente.
- Antes de admitir arte final: testar ambos os gêneros/corpos relevantes, raças, montaria, três LODs, Idle/Walk/Run e todos os ataques; conferir frente, perfil e costas, clipping, troca e fechamento. Cabelos longos que necessitam deformação NÃO são peças rígidas adequadas a este caminho.

## Evidência e origem do exemplo

`Assets/Resources/ModularAttachmentsV108/HairSocketDemo.prefab` é um protótipo técnico local: geometria Hair8 do próprio projeto, transformada em topete assimétrico, exportada para três meshes nativos independentes pelas APIs do Editor. O FBX mestre não foi editado. Não é arte final Meshy nem pacote de terceiro.

59 verificações de domínio e 627 de PlayMode passaram. Capturas reais: `Docs/0.108.0/HairCaptures/20261013-212408/`. Vídeo de 16 s a 12 fps reúne poses amostradas e transições reais do pipeline: `HairSocketReview.mp4`; não é medição de FPS nem gravação de entrada do jogador. Revisão visual frontal, lateral, corrida e ataque não mostrou desprendimento do cabelo. Interseções existentes nas roupas antigas foram observadas e não são certificadas como corrigidas por esta etapa.

## Roupa/rosto skinned — requisito do artista

A peça precisa de transferência MANUAL de pesos no Blender para o esqueleto do projeto, mesma pose de referência, nomes, eixos, escala e bind poses. O recurso elimina a necessidade de remodelar o FBX mestre, não elimina rigging/skinning. Igualdade de nomes, sozinha, não assegura compatibilidade. Não renomeie ossos nem use o rig Meshy de uma criatura como se fosse o humano.

Nomes usados pelos SkinnedMeshRenderers do humano atual (levantamento real em `Docs/0.108.0/Native/20261013-212048/bones.txt`):

```
Chest, Head, Hips, LeftFoot, LeftHand,
LeftIndexDistal, LeftIndexProximal, LeftLittleDistal, LeftLittleProximal,
LeftLowerArm, LeftLowerLeg, LeftMiddleDistal, LeftMiddleProximal,
LeftRingDistal, LeftRingProximal, LeftShoulder, LeftThumbDistal,
LeftThumbProximal, LeftToes, LeftUpperArm, LeftUpperLeg, Neck,
RightFoot, RightHand, RightIndexDistal, RightIndexProximal,
RightLittleDistal, RightLittleProximal, RightLowerArm, RightLowerLeg,
RightMiddleDistal, RightMiddleProximal, RightRingDistal, RightRingProximal,
RightShoulder, RightThumbDistal, RightThumbProximal, RightToes,
RightUpperArm, RightUpperLeg, Root, Spine
```

Não é necessário usar todos em cada peça, mas todo osso usado deve existir e corresponder ao bind original. Preserve rootBone, boneWeights, bindposes, limites de influência e blend shapes Slender/Powerful aplicáveis. Teste encaixe no pescoço/cintura/pés, cobertura do corpo e deformação nas animações, não só a pose parada. As peças podem precisar de variantes por gênero, raça e corpo; o attach não adapta automaticamente a anatomia.

## Attach implementado e exemplo validado

- API `view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top, prefab, out reason)`;
  `DetachSkinnedPiece(slot)` restaura a variante embutida. Slots Face/Bottom/Boots
  têm a mesma infraestrutura; não há arte final validada para eles nesta etapa.
- O prefab de autoria pode conter o rig de referência, mas nenhum Animator.
  Só seus SkinnedMeshRenderers são recriados no Model; bones/rootBone apontam
  aos Transforms já existentes. Nenhum segundo rig/relógio/LODGroup em runtime.
- Transformações relativas de renderers sem shear/espelhamento. Nomes ausentes
  ou ambíguos, rootBone e bind poses incompatíveis recusam o attach com motivo.
  Validação usa o bind guardado na inicialização, nunca a pose animada corrente.
- Materiais/paleta e Slender/Powerful seguem o corpo. Reutilize cores de vértice
  do shader, pesos e blend shapes; nada é corrigido automaticamente pelo attach.
- Um prefab por slot nesta instância. Troca é atômica: peça antiga só sai depois
  de validar completamente a candidata; entrada inválida não deixa o corpo nu.
- LODGroup da peça de autoria define suas três listas; runtime incorpora essas
  listas no grupo do corpo. Sem grupo, todos os skins aparecem nos três níveis.
- Top externo fica suspenso quando uma armadura exige TopLining. Bottom/Boots
  ficam suspensos sob armadura média/pesada, preservando variantes ajustadas0.
  Não descarte a peça: ela volta quando a armadura deixa de exigir esse encaixe.
- Exemplos `TopSharedMale.prefab`/`TopSharedFemale.prefab`: cópias independentes
  dos meshes Top0 com pesos e bind originais.296domínio/887PlayMode PASS;
  15clips e20ciclos de vida útil. Vídeo/capturas em
  `Docs/0.108.0/AttachmentCaptures/20261013-213912`.
- Antes/depois da substituição em pose igual gerou PNGs SHA256 idênticos:
  `86383A718E906A3C627729173304DBB64F67BD45190B47033C4DF8FFA3056642`.
  Isso certifica equivalência dessa amostra, não encaixe de qualquer roupa nova.

As APIs são de apresentação, não salvam preferências/aparência de um herói.
Use o mecanismo de dados existente quando houver arte final autorizada; não
altere o sorteio padrão nem o perfil da campanha só para demonstrar uma peça.

Exemplo de integração visual explícita, sem escrever no save:

```csharp
// `profile` é cópia visual local; `kit` é a definição oficial.
profile.hair = 10;
view.Initialize(kit, profile, renderLayer);
if (!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top, topPrefab, out var reason))
    Debug.LogWarning(reason);
// Para restaurar apenas a roupa: view.DetachSkinnedPiece(ModularAttachmentSlot.Top);
```

Não preencha os primeiros dez índices com peças novas por engano: isso é uma
migração visual explícita dos estilos antigos, não uma adição no final da lista.

## Rodada final (13/10/2026)

HairDomain59/HairPlayMode867, AttachDomain344/AttachPlayMode887 e DemoScene12
PASS. Cabelo e camisa em15clips, três LODs e corpos/gêneros dos testes.
Vídeos finais21s: `Docs/0.108.0/HairCaptures/20261013-225448` e
`Docs/0.108.0/AttachmentCaptures/20261013-225557`.
Vistas laterais separam os dois personagens, sem ocultação por sobreposição.
Rust da arma não é herdado por cabelo/roupa externos; a arma conserva seu valor.
BuildWindows0erros/0avisos e smokePASS. Regressão geral segue parcial:
143PASS/15FAIL em158métodos consolidados; não certifica arte/aparelhos novos.
