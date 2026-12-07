# v0.113.0 — animações aprovadas do goblin

Integração do candidato0.112.4/r03 autorizado pelo dono. Somente goblin
desmontado com espada padrão: Idle, Walk, Run, SwordSlash, Hit e Collapse.
As outras armas, goblin montado e demais criaturas conservam o movimento
provisório; não foram produzidos outros pacotes nesta entrega.

Clipes compartilhados no esqueleto/malhas/materiais V106 existentes, pegada
aprovada por socket local, mistura de poses, pausa/retorno e passada por
deslocamento incluindo a escala adicional da arena. Antecipação lê o windup
oficial; corte lê attackEffect. Sem root motion/eventos de dano/novo Animator,
mudança de regra, RNG ou formato46. Originais e tentativas preservados.

Validação específica inicial: domínio3418; após corrigir escala,3420. Leitura
real de fixture anterior formato46 em store isolado aprovada. Galeria Unity
717poses de LOD e414quadros; arena com simulação-controle e captura real.
Vídeo e estado final identificados em Docs/0.113.0/RELATORIO.md e CHECKLIST.md.
Não confundir asserções repetidas de vértices com cenários independentes.

Resultados finais: domínio principal 505 PASS, golden/replays de cinco andares
PASS e economia 57.551 PASS com fontes frescas. Regressão: 170/170 entradas
executadas, 153 PASS/17 FAIL. Quinze também falharam na série anterior; duas
dependem de baselines apagados/ausentes. Não há certificação integral do projeto.
Build Windows Succeeded, 0 erros/0 avisos, 454.961.422 bytes; smoke isolado do
executável aprovado (Base, três arenas, retorno e invocação). Auditoria final:
666/666 hashes iguais, incluindo dois saves pessoais e fontes aprovadas.

Vídeo final Video-r04: 26,25 s, 630 quadros reais Unity, 24 fps, 1280×720.
Galeria corrigida com grade/direção de referência e arena oficial isolada.
Decodificação aprovada; nenhuma síntese ou interpolação de movimento.
O primeiro subset teve economia invalidada por edição concorrente deste agente
e build bloqueado por evidência não fresca. Tentativa preservada; o resultado
final vem de execução nova, sem reduzir gates ou regenerar golden.

Limites: fragmentação preexistente do LOD2, menor definição no LOD1, ausência
de IK em terreno arbitrário e de certificação Android/iOS. Arte/pesos não
reparados silenciosamente; pedido ao agente gráfico em
Docs/Requests/Goblin-LOD2-v113.md. Windows não certifica aparelhos.

Arquivos desta implementação:

- Assets/Scripts/GoblinAnimationSet.cs e GoblinAnimationPlayer.cs; alterações
  cirúrgicas em MeshyCreatureView.cs, MeshyCreatureEquipment.cs e versão GachaUI.cs.
- Assets/AnimationSources/GoblinV113 e Assets/Resources/GoblinAnimationsV113:
  cópia aprovada, catálogo e seis clipes, com metadados Unity.
- Assets/Editor/GoblinAnimationImport.cs, GoblinAnimationBuilder.cs,
  V113DomainChecks.cs, V113SaveCompatibilityChecks.cs,
  V113PlayModeChecks.cs e V113PlayModeChecks.Arena.cs.
- InfiniteGachaBuild.cs: incluir esta versão na preparação gráfica e no relatório.
- Tools/AnimationPrototypes/GoblinV113: export_reference.py, encode.py,
  audit.ps1, prepare_suite.ps1, validate_specific.ps1 e summarize.ps1.
- ProjectSettings/ProjectSettings.asset: bundleVersion 0.113.0 pelo builder oficial.
- Docs/0.113.0, Docs/Requests/Goblin-LOD2-v113.md, Docs/Decisions.md,
  Docs/Licenses.md, README.md e estas notas. Nenhum caminho protegido editado.

Cinco passos para conferir: Docs/0.113.0/COMO_TESTAR.md.
