# v0.114.0 — cinco armas, Pântano e prop urbano (aceite global parcial)

Implementação visual de oito modelos Meshy fornecidos pelo dono:
Crossbow, Mace, Wand, Chakram, Grimoire, SwampTree, LilyPads e CityLampWall.
Pacotes canônicos verificados, originais e modelos anteriores preservados;
3 LODs, mapas PBR 2K, materiais/meshes compartilhados, escala e empunhadura/base.
Grimório fechado. Parede/piso pertencem ao modelo urbano e não foram removidos.

Prioridade por tipo exato no resolver compartilhado, incluindo preview da ficha.
Não modifica família, atributos, animações, compatibilidade, danos ou saves.
Árvore do Pântano substitui somente a aparência do obstáculo tipo1; blocker,
plataformas e rampas permanecem. Props adicionais decorativos sem collider,
luz, câmera ou fonte de navegação. Cenário urbano em BurningVillage/Valemural,
não há bioma Interior criado. Cabelo/roupa/heróis não foram refeitos neste pedido.

Arquivos: Tools/AssetIntegration/{Stage,Inspect,Prepare,Package,Derive}SwampCityV114;
Assets/Scripts/MeshyWeaponsSwampCity{Set,Presentation}, MeshySwampCityProp;
edits cirúrgicos em MeshyWeaponPresentation, MeshyBiomePresentation,
ExpeditionArenaView.Landmarks, GachaUI e três partials EquipmentDetailsView.
Assets/Editor/MeshyWeaponsSwampCityBuilder, V114DomainChecks,
V114SaveCompatibilityChecks e V114PlayModeChecks/partial Captures/Props/Arena;
V104/V1041 expectativas ampliadas somente para os tipos exatos novos;
InfiniteGachaBuild preparado para a versão. Vendor e Resources em pastas novas.
Docs/Decisions, Licenses e Docs/0.114.0. Nenhum caminho protegido editado.

[validado] Inspeção local e verificação/admissão dos oito pacotes; derivação
sem rig/animation, reimport validado, LOD0 original preservado.
[validado] Importação nativa24 meshes; domínio242, galeria1831,
arenas Pântano50/urbana50 e fixture real anterior0.113/formato46 em store isolado.
[validado] Auditoria final após build/player824/824 hashes iguais, saves pessoais
incluídos. Preservação/20261020-193803; originais e caminhos protegidos intactos.
[parcial] Mãos Staff/Thrown abertas para varinha/grimório: pedido ao agente de
gráficos, sem edição de arquivos protegidos. Não certifica todos os dedos/slots.
[validado] Capturas até4K; dois jobs altos27+27PASS. Build Windows0erros/0avisos
e smoke isolado do executável aprovados. Economia57.551PASS e golden direto
com baseline preservado; cinco baselines pequenos restaurados por autorizações
expressas do dono, sem gerar expectativas novas (3856bytes).
[parcial] Consolidação181/181 entradas:161PASS/20FAIL,17 métodos já reprovados
na0.113 e3 novas falhas de entradas/saída históricas ausentes. Não é rodada
única integral verde. REGRESSAO.md/ValidationSummary classificam as causas.
Interrupções de memória preservadas; limites não reduzidos. Última rodada
restaurou5804 relatórios presentes; mapa da primeira interrupção abrupta
não integralmente certificável, conforme TENTATIVAS.md.
Avisos de limpeza dos LODs na exportação Blender preservados; as contagens
efetivas pós-exportação constam dos recibos de derivação, não da previsão inicial.
Android/iOS não validados em dispositivo; não há animação nova de recarga/páginas.
Capturas, limitações e roteiro em cinco passos: Docs/0.114.0/REVIEW.md,
RELATORIO.md, CHECKLIST.md e COMO_TESTAR.md. Smoke geral não certifica cada
pose/arma nova no player, interação física ou sessão longa.
