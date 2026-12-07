# v0.109.0 — rosto rígido e pipeline de roupa (regressão parcial)

## Implementado

- Socket Face em Head, catálogo esparso facePrefabs e dois exemplos técnicos
  independentes (índices6/7). Os seis rostos embutidos continuam pelo caminho
  anterior. Sem morphs faciais ou outro controlador de animação.
- Top/Bottom/Boots por índices esparsos, helper de catálogo com attach manual
  prioritário, fallback e políticas de armadura preservados.
- Script do dono preservado e adaptado: fontes explícitas, Data Transfer
  modifier em nearest surface, pesos normalizados/limitados e saídas novas
  com SHA256. Não se escolhe a primeira malha do FBX mestre arbitrariamente.
- Helper Editor para criar prefab skinned mecanicamente validado; tutorial
  Scenario → Meshy → Blender → Unity em Docs/Art/PIPELINE_ROUPA.md.
- Apenas apresentação. Geração padrão/Signature do profile, formato46,
  regras, RNG, economia e simulação não foram editados.

## Validação e limites atuais

Rosto: auditoria de 36 meshes sem blend shapes/influências além de Head;
domínio 43 e PlayMode 1.227 PASS na etapa específica, 15 clips e transições,
252 quadros reais 960×720. Reteste final após os catálogos de roupa não alcançado.
Normais de espaço convertidas após revisão; vídeo final21s e capturas laterais
revisados. Não é gravação de entrada do jogador, benchmark ou arte final.
Regressão específica P50: cabelo59 e attach344 PASS na fonte com catálogos.
Compilação gerenciada runtime/Editor passou. Logs negativos preservados.

Blender4.4.3: camisa real autoral954vértices, removidos rig/pesos no FBX de
entrada. Transferência numérica passou:0sem peso, até2influências, soma próxima
de1 (erro máximo2,98e-8). A primeira exportação foi recusada pelo gate ORIGINAL
de bind pose do Unity, escala100emRoot. Exportação FBX_SCALE_UNITS corrigida
executada no destino autorizado Output-UnitsFix e aceita pelo mesmo gate.
Revisão visual detectou cores erradas mesmo com bind correto. Auditoria da API
Blender identificou importação SRGB implícita convertendo os IDs da paleta.
Importação/exportação LINEAR explícita corrigida; saída Output-PaletteFix
executada e admitida, sem alteração de shaders. Tentativa Color.linear nativa
também incorreta preservada como negativa, não tratada como aprovação.
Catálogos153 e movimento/ciclos933 PASS;252quadros e vídeo21s em
WardrobeCaptures/20261014-113516 revisados (frente/corrida lateral/costas).
Cena de revisão22 PASS. Preservação906arquivos:902iguais,4mudanças autorizadas,
0inesperadas;2saves pessoais inalterados após movimento/paleta.
Derivado rejeitado preservado fora de Resources em Assets/Editor/V109Rejected.

Inferiores/botas são quatro protótipos preweighted de catálogo, não prova da
transferência. Top feminino é o protótipo anterior, não uma nova transferência.
Blend shapes de porte/LOD decimado/texturas PBR arbitrárias não são produzidos
pelo script. Cada peça externa ainda precisa conferência de encaixe em movimento.
Build Windows 0.109.0: Succeeded, 0 erros, 0 avisos. Golden passou sem regenerar
baseline; economia 57.551 e domínio principal 505 verificações PASS. Série
registrada: 155/163 métodos cobertos, 137 PASS, 15 falhas e três interrupções
de memória; oito métodos não alcançados, incluindo retestes finais V109 que
possuem evidências específicas anteriores. Treze falhas têm assinatura igual
à v0.108.0; duas não possuem equivalência exata certificada. Nenhuma é aprovação.
Smoke do executável 0.109.0 não executado após as interrupções. Não herdar a
aprovação do smoke 0.108.0. Android/iOS não validados em dispositivo.
Preservação final: 906 arquivos, 902 iguais/quatro mudanças autorizadas/
zero inesperadas, dois saves pessoais intactos. Relatórios antigos existentes
restaurados/verificados; Docs excluídos pelo dono não foram recuperados.
Detalhes: Docs/0.109.0/VALIDACAO.md, REGRESSAO.md e METRICAS.md.

## Arquivos desta mudança

Exceção confirmada: Scripts/Visuals/ModularCharacterView.cs,
ModularCharacterDefinition.cs, CharacterVisualProfile.cs e
Tools/Blender/transfer_weights.py. Outros FBXs/shaders/materiais protegidos intactos.
Novos helpers Scripts/ModularWardrobeCatalog.cs, Scripts/ModularWardrobeDemo.cs,
Editor/ModularGarmentImporter.cs; cena isolada Scenes/ModularWardrobeV109.unity;
fixtures/tests Editor/V109Face*, V109ClothingFixtures, V109Wardrobe*.
Resources/ModularAttachmentsV109 e definição ManhwaSlice via APIs Editor.
Integração GachaUI.cs, InfiniteGachaBuild.cs, ValidateTeamPreparationRemake.ps1;
ferramentas MakeUnweightedClothingV109.py, RecordModularAttachmentsPreservationV109.ps1,
SummarizeModularWardrobeV109.ps1. Inventário com digests:
Docs/0.109.0/FinalReports/20261014-105826/changed-artifacts.csv.
Docs/0.109.0, Docs/Requests/face-clothing-pipeline-v109.md e Docs/Art/PIPELINE_ROUPA.md.
Alterações antigas/deleções feitas pelo dono no checkout não pertencem a esta etapa.

Cinco passos: Docs/Art/PIPELINE_ROUPA.md. Estado corrente: Docs/0.109.0/CHECKLIST.md.
