# v0.105.0 — iluminação e renderização

Implementação integrada e build Windows entregue; validação parcial. Não aprovação integral.
Save46 mantido. Sem mudanças de gameplay, RNG, economia, replays ou capacidade.

## Mudanças

- Volume High/Medium persistente e recursos oficiais URP serializados.
- Luz/ambient/névoa por câmera; shaders recebem cor/intensidade/sombra real.
- Piso e Base recebem sombras; contornos em pixels e SSAO moderado no High.
- HDR/MSAA com fallback e viewport sem downscale duplo; arena responsiva.
- Reflexos analíticos pequenos e materiais Meshy clonados em runtime.
- Preview transparente preservado, qualidade atualiza RT e cleanup de câmeras.
- Anéis finos de seleção/foco, crossfade das armas e detecção conservadora de GPU integrada.
- Correção de exportação HDR linear→sRGB, sem recapturar os retratos existentes.
- LZ4HC no novo player; compressão lossless de Docs/Builds/Logs sem excluir arquivos.

## Arquivos desta alteração

- `Assets/Scripts/Rendering/{GameRenderPipeline,GameQualityProfile,WorldLightPreset,WorldRenderTarget,GameLightingRig,GameLightingRig.Reflection,WorldCameraRegistration}.cs`.
- `Assets/Shaders/{AnimeToonURP,ManhwaCharacterURP,BattlefieldGroundURP,GameContactShadow,GameSelectionRing}.shader`, `GameWorldLighting.hlsl` e `GameShadowCaster.hlsl`.
- `Assets/Scripts/NexusWorldView.{EditingCamera,Viewport,RenderHelpers,LivingEnvironment,Lighting}.cs`.
- `Assets/Scripts/ExpeditionArenaView.cs`, `.Ground.cs`, `.InputCamera.cs`, `.Viewport.cs`, `.SelectionRendering.cs`.
- `Assets/Scripts/PreviewRenderer.cs`, `.Quality.cs`, `MeshyWeaponPresentation.cs` e versão de `GachaUI.cs`.
- `Assets/Scripts/Rendering/WorldTextureReadback.cs`, `HeroCardPortraitService.cs`, `NexusBaseHudView.Finish.cs`, leitura das capturas e diagnóstico opt-in `GameplayPerformanceProbe.cs`; contador readonly de `SummonCeremony.cs`.
- Profiles/renderer/pipeline assets em `Assets/Resources/Rendering` e `Assets/Settings/Rendering`, gravados pelo Editor API.
- `Assets/Editor/V105*`, shaders de baseline somente Editor, `InfiniteGachaBuild.cs`.
- `Tools/InvokeGuardedUnityCheck.ps1`, `ValidateTeamPreparationRemake.ps1`, `MeasureAndCompressEvidence.ps1`, `VerifyRenderingPreservation.ps1`, `SummarizeRenderingRegression.ps1` e `InvokeRenderingPlayerSmoke.ps1`.
- Docs0.105.0, pedido gráfico, decisões e checklist. Metas novos criados pelo Unity.

Lista exclui alterações preexistentes do checkout. Não stage/reset global.

## Testes e limitações

Domínio final225, PlayMode50 e integração28 aprovados. Compilação C# e build
Windows final sem erros/avisos. Gacha505, economia57.551 e golden/replays passaram.
Smoke do executável aprovado: Base12, três arenas, retorno e resumo real x10,
em campanha isolada e renderização offscreen. Não mede FPS apresentados.

Suíte registrada149 métodos:134 PASS/15 FAIL após retomadas. Dez falhas têm
assinatura igual à versão0.104.0; isso não aprova esses fluxos. Cinco restantes
incluem FTUE, grade de equipamentos, teste antigo de identidade do material
canônico e proteção contra sobrescrita de evidência. Diagnóstico completo em
`Docs/0.105.0/VALIDACAO.md`; nenhuma asserção enfraquecida para obter aprovação.
Não foi repetida toda a suíte após cada pequeno ajuste final; retakes gráficos,
domínio final e build cobrem a versão final nos respectivos escopos.

Hashes finais: save pessoal/backup e474 arquivos protegidos/canônicos
inventariados intactos em relação ao baseline desta tarefa. Formato46 mantido.
Compressão lossless poupou ~1,35GiB físicos nos conjuntos processados, mas novas
evidências/backups cresceram; não alegar redução líquida do projeto.
Todos os relatórios antigos envolvidos no runner foram restaurados e verificados.

Tentativas com falha e interrupção de disco preservadas. Reserva excepcional
2GiB foi usada com autorização do dono; guardas de memória não alteradas.
Locais opcionais de descarte manual em `Docs/0.105.0/ARMAZENAMENTO.md`.
Ver checklist e `TESTAR.md` para estado atualizado e cinco passos.

Não certificado em Android/iOS. Custo maior dos tiers mais completos deve ser
avaliado por aparelho; Camera.Render Editor não é FPS/GPU/player. Reflexos não
são bake físico; arte/LOD/montarias/poses continuam sujeitos a revisão gráfica.
Não declarar o projeto impecável ou a suíte integral aprovada. O custo observado
da qualidade Medium/High é maior que o baseline controlado no Intel UHD; a
otimização de desempenho e revisão artística integral continuam parciais.
