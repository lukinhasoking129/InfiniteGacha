# v0.103.1 — Retextura do pinheiro

Pinheiro utiliza agora a cor, o normal e o acabamento PBR do ZIP novo
fornecido/autorizado pelo dono, em2K. UV e geometria da fonte conferem
exatamente; os três LODs, tangentes, prefab, set e GUID do material permanecem.
Nenhuma mudança nos outros quatro assets, posicionamento, gameplay ou formato46.
Os mapas anteriores e fontes/ZIPs continuam preservados. Sem chamada paga.

Pacote canônico novo verificado, admitido e derivado localmente; metálico/
rugosidade convertidos mecanicamente para MetallicSmoothness linear do Unity.
Material mantém shader URP/Lit, tint branco, BumpScale0.65 e fill0.14.
Capturas comparáveis mostram cor menos uniforme e reflexos mais marcados;
não houve retoque artístico nem alteração de iluminação para simular o ganho.

## Verificações desta versão

Domínio específico140 verificações; integração anterior261; PlayMode gráfico
e headless23 cada. Golden:5 andares/replays,10 entradas e188 golpes. Economia,
transações e saves isolados:57.551 verificações, golden preservado. Build
Windows final426.023.143 bytes,0 erros/0 avisos; compilação gerenciada anterior
e compilação final pelo build aprovadas. Doze PNGs nativos, incluindo antes/
depois com mesma câmera/malha/luz e Base em cinco proporções.

Suíte histórica completa NÃO repetida: cópia protetora dos relatórios
precisaria4.057.875.697 bytes e projetaria o disco abaixo do mínimo10GiB.
Sem apagar backups ou encerrar aplicativos. As12 falhas históricas da0.103.0
não foram reavaliadas nem convertidas em aprovação desta versão.
Android/iOS,4K, gestos físicos e smoke interativo do player não certificados.
Licença do conteúdo baseada na declaração Meshy Pro, não numa auditoria da conta.

Uma derivação falhou por caminho relativo do Blender, corrigida para absoluto;
PNGs parciais/logs preservados. Relatório inicial de build num callback precoce
mostrava Unknown antes da finalização: removido esse callback, registro movido
para o fluxo oficial após BuildPlayer retornar. Build candidato preservado e
build final repetido sem mudança da aparência.

## Arquivos e entrega

Material TreeEvergreen e três referências de mapas novos; derivados em
RetextureV1031; versão em GachaUI/PlayerSettings; V1031DomainChecks;
entradas versionadas opcionais de V103DomainChecks/V103PlayModeChecks;
comparação de galeria; registro final de InfiniteGachaBuild;
Tools/AssetIntegration/PineTextureV1031.py; vendor-lock/recibos/pacote;
README, decisões, licenças e pedido gráfico. Lista: Docs/0.103.1/FILES.md.
Nenhum caminho protegido editado; branch feat/pine-texture-v1031, sem
staging/commit das alterações anteriores do dono.

Checklist, relatório, comparação e cinco passos em Docs/0.103.1.
