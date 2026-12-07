# v0.115.1 — orientação do escudo e dos fios (validação parcial)

Correção localizada na apresentação equipada dos modelos Meshy V115:
escudo com face decorada para fora; Katana, Wakizashi, Dao, Nodachi e Scimitar
com corte para baixo na postura de repouso. Compensação da mão principal
respeita o socket espelhado da secundária. Sem inverter ponta/pomo, editar
rig/animações, fontes, pesos, malhas ou materiais. Falcata já correta e lâminas
de dois fios Jian/Rapier preservadas. Pistola mantém a correção de mira anterior.

Arquivos: MeshyEquippedOrientation.cs; MeshyWeaponSocket.cs;
GachaUI.cs; InfiniteGachaBuild.cs;
ProjectSettings.asset; V1151DomainChecks/PlayModeChecks/SaveCompatibilityChecks;
Tools/AssetIntegration/*WeaponOrientationV1151.ps1; Docs/0.115.1 e Decisions.

[validado] Domínio específico final: 11.948 verificações. Galeria final:
110 capturas 1280×720, duas anatomias, três LODs e mão secundária, após o
recálculo do envelope LOD. Regressão de famílias/ambas as mãos: PASS 58.
Tentativa visual inicial FAIL 77 preservada; corrigida e retestada por mão.

[validado] Compilação gerenciada runtime/Editor; domínio geral 505; golden
congelado com cinco andares/replays, dez entradas e 188 golpes. Save anterior
0.115 em disco isolado preservado, formato 46 sem migração. Auditoria posterior:
1.295/1.295 hashes iguais, inclusive saves pessoais e caminhos inventariados.

[validado] Economia: 57.551 verificações no hash runtime final
27873B9D7295759785E841CE64A734F366572657FE64C4A7E59B354DA980E578;
deterministicHash E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1.

[parcial] Histórica sem GPU: 130 PASS/17 FAIL em 147 métodos com resultado,
consolidando tentativas e retestes; não é suíte única toda verde nem execução
gráfica integral. Falhas de UI/dados históricos e orçamento P95 documentadas.
[parcial] Alta resolução interrompida em 83% de memória comprometida, guarda 80%.
[pendente] 1440p/4K, aspectos adicionais, restante gráfico, build e smoke desta versão.
Em 21/10 o dono pediu para parar os testes; nenhuma nova carga após essa resposta.
Não usar o build anterior como certificação da 0.115.1.

Regras, RNG, fontes e caminhos protegidos preservados. Guard/contato dos dedos,
dois cabos da Nodachi e aparelhos continuam fora da certificação deste hotfix.
Nenhum pacote, upload, exclusão de arquivo do dono ou chamada paga.
Provas e cinco passos: Docs/0.115.1/REVIEW.md e COMO_TESTAR.md.

## Adendo documental — 21/10/2026

Contrato de produção de game-feel fornecido pelo dono incorporado integralmente
ao AGENTS.md, com leitura obrigatória nos próximos prompts desse escopo.
Registro em Docs/Decisions.md e checklist atual. Não recupera Docs históricos,
não inicia nenhuma etapa e não altera código, assets, versão executável ou save.
Somente conferência documental; nenhum novo teste Unity, vídeo ou build.
Pendências e reprovações anteriores não mudam de classificação.
