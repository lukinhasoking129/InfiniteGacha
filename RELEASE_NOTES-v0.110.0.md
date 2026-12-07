# v0.110.0 — espadas, mosquete e pilar (integração entregue; regressão/build parciais)

Quatro modelos Meshy fornecidos pelo dono. Original preservado, inspeção
Blender e derivados GLB PBR2K/três LODs preparados, pacotes canônicos verificados.
Espada curta/longa/mosquete têm origem de empunhadura e tamanho em metros;
pilar tem origem de base. LOD0 mantém topologia/UV original; split normals
transformados no novo espaço. Quatro FBXs sem UVs foram mantidos, não selecionados.

Planos de admissão sem bloqueios, executados após confirmação do dono. Unity
gerou quatro prefabs/12 meshes/quatro materiais URP/Lit. Adaptadores priorizam
ShortSword/LongSword/Musket sem mudar os demais representantes; Ruínas preserva
lintel, blockers e plataformas, substituindo apenas suas colunas decorativas.
Versão runtime0.110.0. Aplica-se também aos equipamentos já existentes desses
três tipos; demais representantes anteriores e retratos persistentes conservados.
Mosquete compensado +90X apenas na geometria, após captura inicial mostrar
cano vertical; pose Crossbow/IK/regras oficiais mantidos. Sem nova recarga.
Licença pela declaração Meshy Pro do dono; nenhuma chamada paga ou credencial.
Referências privadas fora do build, nenhuma arte protegida editada.

Arquivos novos: Assets/Scripts/MeshyEquipmentRuins{Set,Presentation}.cs e
MeshyRuinsPillar.cs; Editor/MeshyEquipmentRuins{Builder,Import}.cs,
V110DomainChecks.cs e V110PlayModeChecks{,.Captures,.Arena}.cs; quatro pacotes
Vendor/MeshyEquipmentRuinsV110 e Resources/EquipmentRuinsMeshyV110. Tools/
AssetIntegration: Stage/Inspect/Prepare/Package/Admit/DeriveEquipmentRuinsV110,
RecordEquipmentRuinsV110, RestoreValidationInputsV110,
SummarizeEquipmentRuinsV110 e RecordEquipmentRuinsFilesV110.
Mudanças cirúrgicas: MeshyWeaponPresentation, MeshyBiomePresentation,
ExpeditionArenaView.Landmarks, GachaUI.UiVersion, InfiniteGachaBuild,
V104/V1041 domain e V1041PlayMode. Runner registrado aceita0.110 e referência
histórica explícita. Golden/runner aceitam caminho read-only opcional; as
comparações não foram relaxadas. PlayerSettings via Editor API.
README, Decisions/Licenses e Docs/0.110.0 atualizados. Manifesto detalhado em
FileManifest. Alterações antigas e exclusões de Docs pelo dono não são desta etapa.

Primeira importação interrompida pela guarda de memória (81%). Após fechamento
de aplicativos pelo dono, preflight 64% e importação concluída sem relaxar limites.
Auditoria FINAL:960 arquivos anteriores/dois saves pessoais iguais, zero
diferenças inesperadas. Sem mudança de save46, regras/RNG/economia/replays.

Validados: compilação runtime/Editor; importação nativa;145 verificações de
domínio,1.101 de armas e52 de arena.24 capturas de armas, antes/depois,
duas anatomias, poses e mão secundária; Ruínas em720p/768p/1080p/1440p/4K,
21:9/móvel/tablet. Campos em clones isolados pelo construtor real, não atividade
nova. Colliders, lintel/plataformas/rampas, JSON e checksum da missão preservados.
Domínio principal505 PASS; golden5 andares/replays,10 entradas/188 golpes PASS;
economia57.551 PASS com o mesmo hash0.109; V104/V1041 domínio PASS.

Oito inputs históricos apagados pelo dono recuperados dos backups,40.020bytes,
SHA igual em duas cópias. Nenhuma baseline nova/captura histórica regenerada.
Tentativas iniciais FAIL preservadas. Série e evidências específicas:109/166
métodos registrados cobertos,99 PASS,8 falhas com mensagens também observadas
0.109 e2 interrupções (V093 gráfico/build).57 métodos não executados nesta etapa.
Regressão não certificada integralmente. Reports existentes restaurados; dados
antigos excluídos antes não recuperados em massa. Detalhes: REGRESSAO.md.

Build Windows0.110 foi bloqueado primeiro pela evidência econômica incompleta;
após PASS econômico, interrompido pela guarda em82% de memória comprometida.
SEM executável novo aprovado/BuildSummary final. Report antigo de rejeição
preservado em Attempts; estado atual: BUILD_STATUS.md. Não rodar novamente nas
mesmas condições nem herdar o build0.109. Smoke atual pendente.

Limites: sem novo vídeo, toda combinação racial/montaria, interação manual
com mouse/toque ou dispositivo Android/iOS. Capturas móveis Windows não são
certificação de aparelho. Não há animação própria de recarga/ombro de mosquete.
Custos CPU/objetos/host delimitados em METRICAS.md, sem promessa de FPS/latência.
Cinco passos: TESTAR.md. Novos modelos funcionam no Editor; release executável
e aprovação integral continuam pendentes.
