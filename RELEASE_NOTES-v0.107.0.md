# 0.107.0 — lobo montado e props dos biomas (validação parcial)

Oito modelos do dono integrados ao runtime: lobo montado, árvore/tronco de
Floresta, grama/pedras de Planície e cristal/carrinho/torre de Minas.
Versão 0.107.0, save formato 46, branch feat/meshy-mount-biomes-v107.
Nenhuma espécie, atividade, montaria, colisão, recompensa ou regra nova.

## Mudanças

Pacotes canônicos verificados, cópias admitidas com licença declarada Meshy Pro,
PBR 2K e três LODs; lobo com 51 ossos e pesos preservados. Prefabs, materiais e
catálogo criados via APIs do Unity, sem edição manual de YAML nativo.

Adaptadores reutilizam a apresentação existente. Obstáculos continuam com
footprints/colliders oficiais, plataformas e rampas mantidas. Props decorativos
externos não criam NavMesh/colliders. Minas diárias passam a mostrar os modelos
novos; outros biomas não relacionados mantêm o visual anterior.

Lobo aplica-se apenas a tipos de montaria de lobo já existentes. Cavalo/corcel,
javali, lobisomem e lobo selvagem não foram trocados. Goblin recebe pose de sela
provisória; herói usa o cavaleiro existente. Árvores de fundo foram afastadas
da entrada para não encobrir os participantes. Nenhuma alteração de IA/RNG.

## Arquivos desta implementação

- Assets/Scripts/MeshyBiomeSet.cs, MeshyBiomeProp.cs, MeshyBiomePresentation.cs e MeshyWolfRiderPose.cs.
- Assets/Scripts/MeshyCreatureSet.cs, MeshyCreatureView.cs, MeshyCreaturePresentation.cs; integração cirúrgica em ExpeditionArenaView.Landmarks.cs e ExpeditionArenaView.Ground.cs; GachaUI.cs (versão).
- Assets/Editor/MeshyBiomesImport.cs, MeshyBiomesBuilder.cs, V107DomainChecks.cs, V107PlayModeChecks.cs e partial Gallery; V106DomainChecks.cs (lobo continua diferente de cavalo); InfiniteGachaBuild.cs (versão e evidência do build).
- ProjectSettings/ProjectSettings.asset: apenas bundleVersion alinhado via API nativa, sem editar YAML manualmente.
- Vendor/MeshyBiomesV107/{WolfMount,ForestTree,ForestLog,PlainsGrass,PlainsRocks,MineCrystal,MineCart,MineTower}; derivados/prefabs/materiais/catálogo em Assets/Resources/BiomesMeshyV107, com metadados nativos.
- Tools/AssetIntegration/{StageMountBiomesV107,InspectMountBiomesV107,RecordMountBiomesPreservationV107,VerifyMountBiomesSourcesV107,PrepareMountBiomesV107,PackageMountBiomesV107,AdmitMountBiomesV107,VerifyMountBiomesDeliveryV107,RestoreValidationInputsV107}.ps1; PrepareMountBiomesV107.py e DeriveUnityMountBiomesV107.py.
- Tools/ValidateTeamPreparationRemake.ps1 (registro dos checks V107 e regressão anterior).
- Docs/0.107.0/{CHECKLIST,PROCESSAMENTO,VALIDACAO,REVIEW,TESTAR}.md e evidências versionadas; Docs/Decisions.md, Docs/Licenses.md e Docs/Requests/meshy-mount-biomes-v107.md; README.md e estas notas.

Fontes originais fora de Assets, em ../AssetSources/Meshy-v0.107.0, preservadas.
Checkout tinha mudanças anteriores: esta lista delimita o escopo da tarefa,
não atribui todas as diferenças do repositório a esta implementação.

## Validação realizada

96 checks de política e 66 checks leves finais de entrega passaram. Importação nativa
concluída após o dono fechar aplicativos; oito prefabs/materiais e catálogo.
V107Domain final: 288 checks PASS. V107PlayMode final: 104 checks PASS.
29 capturas reais em Docs/0.107.0/Captures/20261013-174605. Minas pelo controlador
oficial; Floresta/Planície são clones visuais isolados. JSON/checksum/RNG e
13 colliders por fixture inalterados. Três ciclos por bioma sem crescimento de
registros visuais/câmeras no escopo medido.

Minas em oito resoluções/proporções, até 3840×2160, ultrawide e móvel/tablet.
Métricas de abertura CPU/objetos publicadas com hardware/condições em VALIDACAO;
não são FPS, GPU time, alocações por frame nem garantia de ganho.

Suíte registrada: 153 métodos. Consolidação atual: 123 PASS, 12 FAIL históricos
com mensagens iguais à 0.106.0, um interrompido por memória e 17 não executados.
Parcela headless encerrou 132/132 métodos, com 11 falhas funcionais. GachaDomain,
golden/replay e economia V056 (57.551 checks) passaram. Compilação gerenciada
e do Editor sem erros do compilador; não substituem build Windows, que permanece
pendente. V093 gráfico interrompido em81%/guarda80%,48,46s; variante headless
passou, sem certificar a gráfica. Relatórios restaurados, sem backup ausente.

Versão PlayerSettings0.107.0 alinhada por API do Editor, V0453 PASS na repetição.
V078Domain PASS40.935 após recriação da pasta apagada pelo dono. Comparação final:
688 arquivos protegidos/nativos/canônicos, dois saves pessoais e cinco ZIPs/cópias
inalterados. Save46, sem migração nova necessária. Regressões em REGRESSAO.md;
nenhuma certificação herdada do build anterior ou snapshot binário legado apagado.

## Limitações e tentativas preservadas

Lobo fornecido tem somente pose de referência; marcha/pose são provisórias,
não clips completos. Retarget/animações finais pendentes. Android/iOS não
validados em dispositivo. Proporções móveis no Windows não certificam aparelhos.
A integração usa catálogo nativo compartilhado; não recaptura retratos antigos.

Memória inicialmente 83%, depois importação interrompida em 81%/guarda80%.
Tentativas preservadas. Fixture inicial PlayMode recusava a atividade; corrigida
apenas a campanha isolada. Primeiro backup da suíte levou o disco abaixo da
reserva de 10 GiB. O dono apagou Docs antigos e liberou 5 GiB pessoalmente.
Só 11 entradas pequenas, 97.121 bytes, foram restauradas do backup, sem gerar
novos goldens ou repor capturas antigas. Um processo próprio de teste foi
interrompido deliberadamente para finalizar a pose; retomada mantém resultados
não afetados. Nenhum programa do dono encerrado, guarda elevada ou arquivo
excluído pelo agente. Sem API paga ou dependência nova.

Revisão: Docs/0.107.0/REVIEW.md. Cinco passos: Docs/0.107.0/TESTAR.md.
