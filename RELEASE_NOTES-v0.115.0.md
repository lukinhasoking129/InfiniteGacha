# v0.115.0 — dez modelos exatos de armas (aceite parcial)

Shield, Katana, Wakizashi, Pistol, Jian, Dao, Nodachi, Rapier, Scimitar,
Falcata (enum oficial Falchion). Dois ZIPs/60 arquivos preservados; três LODs,
PBR2K e calibração de eixos/pegada. Nodachi mantém os dois cabos originais.
Sem nova regra, animação, slot, compatibilidade, dano ou versão de save46.

Pacotes em Vendor/MeshyTenWeaponsV115 e derivados em Resources/TenWeaponsMeshyV115.
Um ScriptableObject independente por tipo, cache compartilhado sob demanda;
prioridade no resolver existente, inclusive consulta da ficha. Famílias e
modelos anteriores preservados. Nenhum caminho protegido de arte/rig editado.

Arquivos de implementação: MeshyTenWeaponModel, MeshyTenWeaponsPresentation,
MeshyTenWeaponsBuilder, V115DomainChecks/SaveCompatibility/PlayModeChecks;
adaptações em MeshyWeaponPresentation, V104/V1041DomainChecks, V1041PlayModeChecks, GachaUI e
InfiniteGachaBuild. Pipeline em Tools/AssetIntegration/*TenWeaponsV115,
RefineNodachiGripV115 e PreserveNodachiDerivativeV115; Docs/0.115.0,
Decisions e Licenses. Nenhuma dependência instalada ou chamada paga/upload.

[validado] Fontes, inspeção, pacotes, importação, duas assemblies managed,
domínio508, save anterior em disco isolado e111capturas Unity nas duas anatomias.
Galeria1832+1808, alta resolução542/aspectos188 PASS; até4K nos casos registrados.
Golden e economia57551 PASS, sem regenerar expectativas; domínio geral505 PASS.
Auditoria posterior1070/1070 hashes iguais, dois saves pessoais incluídos.

[validado] Build Windows624420970bytes,7min39s,0erros/0avisos; smoke isolado
do executável PASS em124,34s. Reteste V1041:58PASS, cobrindo agora escudo Meshy
na fixture de maça (expectativa antiga de um modelo atualizada; nada removido).

[parcial] Consolidação186/187:165PASS/20FAIL/um corte de memória no HUD V102
(83%host,4910MiB privados). Toque HUD equivalente não executado. São resultados
explícitos de retomadas/isolados no mesmo hash, não uma rodada única verde.
6412 relatórios presentes restaurados; zero novas cópias grandes na retomada
final graças ao reuso por hash. Backups anteriores mantidos. Dono autorizou
passar da reserva de disco:8→6GiB temporários; memória80%/4096/5120 intacta.
Os20métodos já reprovavam anteriormente; causas atuais discriminadas, inclusive
o V103Texture que agora recusa sobrescrever evidência antiga.

[parcial] Guard do escudo deixa a placa horizontal; pistola usa apoio herdado
perto do cano e nodachi usa Slash sem acabamento de duas mãos. Origem corrigida,
mas dois cabos originais da nodachi preservados. Pedido de gráficos registrado.
LOD2 da rapieira perde definição da ponta em close; contatos dos dedos, todas
as raças/montarias/guardadas e aparelhos Android/iOS não certificados.
Tentativas/limites: Docs/0.115.0/TENTATIVAS.md e CHECKLIST.md.
Relatório, galeria, métricas, arquivos e cinco passos: RELATORIO.md, REVIEW.md,
METRICAS.md, ARQUIVOS.md e COMO_TESTAR.md nessa pasta. Regressores atuais e
causas anteriores em REGRESSAO.md e ValidationSummary/20261021-003222.
