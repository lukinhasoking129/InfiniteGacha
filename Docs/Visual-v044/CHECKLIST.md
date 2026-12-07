# Checklist — v0.45.1 / acabamento visual em revisão

## Adendo v0.123.0 — retirada dos modelos fornecidos

- [validado] 56 desenhos fornecidos e cópias de trabalho removidos do projeto e de
  AssetSources; 4.119 arquivos / 5,37 GiB inventariados. Conceitos/Downloads/checkpoints
  e fontes legadas preservados; nenhuma restauração de Docs históricos.
- [validado] 633 GUIDs sem referências remanescentes e 1.297 arquivos preservados
  sem mudança por SHA256. Contratos v1212 retirados e prévia vazia desabilitada.
- [parcial] Retorno aos modelos legados pelos caminhos existentes; sem captura.
- [pendente] Compilação/Unity/suíte/build e aparelhos. Limites, evidência textual
  e cinco passos em ../0.123.0/CHECKLIST.md. Não herdar aceite de versões antigas.

## Adendo v0.121.1 — contrato modular, pacote de heróis parcial

- [validado] Contrato opt-in de corpo/material/armadura nos três scripts
  autorizados, fallback/seed/LOD e testes nativos no sistema existente.
- [validado] Carga isolada do save pré-edição e cinco replays arquivados com
  checksums originais. Não é suíte histórica completa ou comparação de binários.
- [parcial] Calça no kit42 somente candidataEditor; revisão feminina Meshy70
  continua apontando axila/tórax/joelho, sem admissão do novo corpo/pacote.
- [pendente] Acabamento/admissão dos nove modelos, portes, aparelhos e build;
  dependências históricas removidas não recuperadas. Estado/provas/cinco passos:
  ../0.121.1/REVIEW.md e CHECKLIST.md. Nenhuma nova animação aprovada.

## Adendo v0.97.1 — refino da Loja de Combate

- [validado] Cabeçalho/destinatário/19 ícones/consulta/revisão integrados,
  paridade comercial, golden, testes de domínio e fluxos reais da loja.
- [validado] Matriz gráfica final PT/EN/pseudo,72 capturas, mouse/teclado e
  toque simulado. Não certifica aparelhos ou todas as telas externas.
- [parcial] Regressão histórica112/113; corte legado de Ajustes na Base.
  Build e limites finais em `../0.97.1/CHECKLIST.md`;
  galeria/referências em REVIEW.html, cinco passos em TESTAR.md.
- [pendente] P03/player, sessão longa, revisão EN e aprovação estética.
  Android/iOS [não validado em dispositivo]. Nenhuma arte protegida editada.

## Adendo v0.90.1 — hotfix de compilação

- [validado] Removida chamada residual `paths.Clear()` no teardown do NavMesh;
  runtime e Editor compilados pelo Roslyn da Unity sem erros/avisos.
- Sem alteração visual ou de arte protegida. Nenhuma captura nova necessária
  para esse erro de compilação; não retoma testes gráficos ou aceite artístico.
- Execução nativa e limites atuais em `../0.90.1/CHECKLIST.md`. Esse hotfix não
  certifica a suíte completa, build, desempenho ou históricos da v0.90.0.

## Adendo v0.90.0 — estabilidade, não acabamento artístico

- [parcial] Navegação/replay/portas/exploit e otimizações de moradores implementados;
  1.630 checks leves do solver passaram. Nenhuma arte protegida alterada.
- [pendente] Fontes finais ainda sem compile/suíte/build/P21/player devido ao guard
  de RAM; dono autorizou validação parcial. Não declarar 60 FPS nem restauração de
  todos os históricos. Capturas não realizadas; arte/playtest humano excluídos.
- Estado detalhado e roteiro: `Docs/0.90.0/CHECKLIST.md`.

## Adendo v0.86.1 — Canvas ausente nos detalhes

- [validado] MissingComponentException reproduzida no Unity antes do hotfix;
  causa fake null + `??`, corrigida na instalação compartilhada.
- [validado] 818 checks nativos, dois casos fake null/duas exceções antigas
  reproduzidas, 200 reaberturas sem duplicar Canvas/raycaster/fundo.
- [validado] PlayMode real PASS 61, 505 checks principais e P02 preservados;
  save/backup/golden intactos. Nenhuma arte protegida alterada.
- [parcial] 25/78 métodos aprovados; reteste da fixture EditMode corrigida
  e novo teste de 500 ciclos ainda pendentes. Guarda interrompeu V054;
  build bloqueado no preflight. Resultado definitivo: ../0.86.1/CHECKLIST.md.
- [pendente] Capturas/aceite gráfico permanecem suspensos; Android/iOS
  [não validado em dispositivo]. Não confundir testes sem GPU com imagem real.

## Adendo v0.86.0 — ameaça e encontros

- [validado] Uma atribuição de `save.worldThreat` em Scripts; JSON, referências
  e modelo de dados com 300 mundos/3.000 andares, doze famílias cobertas.
- [parcial] Identidade/encontros ligados no código; modelos de insetos/lobos
  e demais criaturas existentes reaproveitados. Nenhuma arte protegida editada.
- [pendente] Execução C#/Unity, captura de três mundos e comparação visual,
  goldens/replays/build/P03. Pré-flight de memória bloqueou os runners.
  Não declarar o modelo de dados como prova de combate renderizado.
- [pendente] Android/iOS [não validado em dispositivo]. Provas e limites em
  `../0.86.0/CHECKLIST.md` e TESTES.md; save pessoal não alterado.

## Adendo v0.85.0 — camadas de popup

- [validado] 30.088 checks leves da ordem + 15 de fonte; conflitos 200/350
  versus 900+ identificados. Nenhuma arte protegida alterada.
- [parcial] Fundo/Canvas/raycaster e abertura comuns para fichas e modais
  auditados. Runtime compilou; fonte do teste Editor corrigida após diagnóstico.
- [pendente] Compilação final Editor, PlayMode/raycast, captura de arma e
  três outros popups, suíte/golden/build. Guarda bloqueou nova compilação;
  host a 85% comprometido. Ver ../0.85.0/CHECKLIST.md e TESTES.md.
- [pendente] Aceite gráfico e aparelhos; não apresenta teste numérico como
  imagem real nem certifica FPS. Android/iOS [não validado em dispositivo].

## Adendo v0.67.0 — tutorial padrão

- [parcial] Navegação gradual por FTUE, com botões bloqueados visíveis,
  continuação e confirmação explícita de pular. Código e testes de domínio
  em `../0.67.0/`; não confundir compilação com aprovação visual.
- [pendente] Capturas do bloqueio/skip, PlayMode com mouse/toque e primeiro
  contato no executável DEMO. Watchdog interrompeu a tentativa gráfica e
  o dono pediu continuar sem testes gráficos nesta entrega.
- [validado] Pastas de arte/visual protegidas não alteradas. Nenhuma nova
  mecânica, pacote ou asset de terceiros. Checklist completo e resultados:
  `../0.67.0/CHECKLIST.md`.


## Adendo v0.66.0 — avisos de exigências

Cards/preparação mostram exigências atuais e ajuda acionável antes da
tentativa de missão. Capturas reais e teste do recorte novo em
`../0.66.0/REVIEW.html`; estados/testes/limites em `../0.66.0/CHECKLIST.md`.
Esta revisão é de legibilidade, não de nova arte; nenhum caminho protegido
foi editado. Toque simulado Windows não certifica Android/iOS real nem o HUD
inteiro. Defeitos de arte preexistentes não foram mascarados como corrigidos.

Esta é a checklist do pedido **Fundação Visual e Kit Modular 3D de Personagens**.
As mecânicas solicitadas nas versões anteriores não foram expandidas nesta versão.
**Não é uma certificação de qualidade final.** A direção da v0.44.1 recebeu
aprovação provisória para prosseguir, com revisão de joelhos e mãos. A expansão
começou; o catálogo completo e a migração global ainda não foram concluídos.

Legenda: **validado** = há teste/captura; **parcial** = implementação limitada;
**pendente** = não entregue ou não demonstrado. Arquivos em `Captures/` com
`Unity`, `gameplay` ou `HUD` são capturas reais. `CharacterConcept.png` é concept
art gerada, não uma captura do jogo.

## Acabamento — v0.45.1

- [x] Machado em pose própria: corte acompanha o golpe; ambas as mãos testadas.
- [x] Martelo usa postura de ferramenta e preserva seu ataque próprio.
- [x] Forro dedicado e cobertura da pele sob roupas; calças/botas ajustadas sob placas.
- [x] Geometria das placas médias acompanha o couro, sem o recorte anterior.
- [x] Olhos amendoados, pálpebras, sobrancelhas, mechas e materiais revisados.
- [x] Ciclos fechados no quadro final; passada e transferência de peso refinadas.
- [x] Comparação direta com v0.45.0 e teste de 1.440 poses de machado.
- [ ] Polimento completo de dedos/ombros/tecido em todas as poses: ainda parcial.
- [ ] Anatomia, animação e iluminação com qualidade de lançamento: não atingida.

Registro e diagnóstico: `POLISH-v0451.md`. Capturas reais: `Polish/`.

## Três próximos passos — v0.45.0

- [x] Roupas separadas: 12 torsos (6 civis/6 de combate), 6 inferiores,
  3 botas e cinto, com LODs, pesos e deformadores de porte compatíveis.
- [x] Três armaduras: leve/couro, média/lâminas e pesada/placas. A couraça
  usa camisa ajustada para evitar sobreposição com aventais e mantos.
- [x] Lança, machado e martelo FBX, prefabs e seleção por família existente.
- [x] Clips Thrust/Chop/Smash, mão de apoio da lança e contato dos pés.
- [x] Laboratório com seleção de peças e descrição baseada no visual atual.
- [ ] Zero interseção em todas as poses: não certificado; tecido sem física.
- [ ] IK sobre terreno arbitrário inclinado: não implementado. O apoio usa
  o plano/elevação do personagem, sem modificar navegação.

Evidências desta etapa: `Wardrobe/`, `CONTINUATION-v045.md` e relatórios de testes.

## Hotfix de empunhadura — v0.44.3

- [x] Lâmina voltada para o lado do indicador/polegar, não do dedo mínimo.
- [x] Rotação de repouso do punho orienta a lâmina para a frente, sem cruzar o torso.
- [x] Teste específico de direção anatômica, com 576 amostras nas duas mãos,
  duas anatomias, três tamanhos de lâmina e quatro movimentos.
- [x] Capturas ampliadas das duas mãos, de frente e de trás, em `Grip/`.
- [x] Checkpoint v0.44.2 preservado; sem alteração de gameplay, save ou FBX.
- [ ] Contato perfeito de todos os dedos em todas as armas/poses: ainda não
  certificado; não confundir orientação corrigida com polimento completo.

## Continuação após a aprovação provisória — v0.44.2

- [x] Checkpoint v0.44.1 preservado em ZIP separado, sem sobrescrita.
- [x] Sinal da flexão de joelhos corrigido nas curvas Blender; exportação dos
  clips e teste de 240 amostras nas duas anatomias, caminhada e corrida.
- [x] Dedos fecham para o lado da palma; eixo do cabo cruza os nós dos dedos,
  com rotação do punho para lâminas. Captura ampliada disponível para revisão.
- [x] Calças ajustadas dentro das botas e pesos dos cadarços revisados.
- [x] 6 formatos faciais, 10 penteados e 3 portes por deformadores de malha,
  compatíveis com as duas bases anatômicas e suas roupas atuais.
- [x] Ferramenta Editor permite escolher rosto, cabelo e porte ou usar a seed.
- [x] 360 combinações verificadas, cobertura de 500 seeds e capturas do catálogo.
- [x] Vídeo lateral de caminhada, além da sequência de movimento existente.
- [ ] Terceiro corpo-base independente e cabelo separado em frente/lados/trás:
  **ainda pendentes**, não confundir com os perfis e penteados adicionados.

## Refinamento anterior, consolidado nesta entrega

- [x] Checkpoint anterior preservado: ZIP da v0.44.0 mantido, sem sobrescrita.
- [x] Anatomia do torso/mandíbula, olhos, sobrancelhas e cabelo dos dois corpos
  revisados; não apenas troca de cor. Closes reais em `Refinement/`.
- [x] Palma, polegar e dedos com mais seções, articulação e pesos; punho passa
  a ser contínuo, eliminando a emenda de peças sobrepostas.
- [x] Centro físico da empunhadura alinhado ao socket; fechamento dos dedos
  e restauração da rotação depois de IK de duas mãos.
- [x] Respostas distintas para couro/metal/tecido/pele/cabelo; ferrugem restrita
  à arma. Não é um conjunto completo de texturas PBR pintadas por personagem.
- [x] Caminhada/corrida, respiração, antecipação/recuperação do ataque, dano
  e queda refinados; transições de 160 ms e passada relacionada à velocidade.
- [x] Pesos das botas corrigidos após detectar interseção com as caneleiras.
- [x] Testes de transição, duração da ação, empunhadura e prioridade da morte.
- [x] Vídeo de 300 quadros reais da Unity e comparação com v0.44.0.
- [ ] Acabamento artístico equivalente às referências comerciais: **não atingido**.
- [x] Direção anterior aceita provisoriamente para prosseguir; os novos módulos
  e correções desta revisão ainda estão sujeitos à avaliação visual.

## Segurança e diagnóstico

- [x] Checkpoint recuperável da v0.43.0, com SHA256 registrado em `ART_DIRECTION.md`.
- [x] Save e backup preservados, hashes idênticos antes/depois dos testes.
- [x] Compilação inicial e 505 verificações de domínio sem falhas.
- [x] Inspeção de pipeline Built-in, shaders, fábrica procedural, câmeras,
  RenderTextures, portraits, cena principal e integração com Nexus/NavMesh.
- [x] Novas mecânicas congeladas; economia, missões, progressão e navegação reutilizadas.
- [x] Nenhum asset artístico de terceiros baixado. Apenas dependências oficiais
  necessárias ao teste URP, exclusivamente no projeto de validação.
- [x] Retratos de sessões de validação redirecionados para pasta temporária
  própria, sem sobrescrever as cartas do jogador.

## Imagens e bíblia visual

- [x] Concept sheet original de dois adultos, com vistas e materiais.
- [x] Atlas gerado de linho, couro, metal e tecido ornamentado, **realmente
  conectado** ao shader Unity e aos materiais Blender.
- [x] Direção inicial documentada: proporções, silhuetas, roupas, iluminação,
  contorno, materiais, paleta, orçamentos e separação concept/captura real.
- [ ] Bíblia completa com paletas por todas as origens/facções, biblioteca de
  decals/cicatrizes, máscaras dedicadas de rosto e catálogo de VFX: **pendente**.
- [x] Aprovação provisória da direção da fatia anterior, sem certificação de arte final.

## Modelos e kit modular

| Solicitação | Entrega / estado |
|---|---|
| Corpos próprios, sem primitivas Unity como corpo final | **Validado na fatia**: duas malhas Blender, homem/mulher, rig e dedos. Humanos com equipamentos suportados usam o kit; demais casos conservam o visual legado. |
| 3 bases corporais | **Parcial: 2 malhas-base**, agora com 3 portes por blendshape em cada uma. Terceira anatomia independente continua pendente. |
| Altura/largura/musculatura/proporção | Altura/largura determinísticas, portes equilibrado/esguio/musculoso com roupas acompanhando. Envelhecimento, atrofia e influência completa dos atributos: **pendentes**. |
| 6 rostos e variações de olhos/nariz/boca/mandíbula | **6 formatos implementados e testados**; feições acompanham a deformação. Não há ainda editor independente de cada feição nem expressões completas. |
| Cicatrizes/fadiga visual | **Pendente**. |
| 10 cabelos frente/laterais/traseira | **10 penteados inteiros** em mechas; divisão intercambiável de frente/lado/trás ainda pendente. |
| 6 torsos civis + 6 de combate + 6 inferiores | **Produzidos na v0.45.0**, em slots separados, com variações de corte e detalhes. Compartilham bases; acabamento artístico permanece em revisão. |
| Armaduras leves/médias/pesadas | **3 conjuntos**, agrupando visualmente as famílias existentes. Não representam todos os modelos históricos. |
| Luvas, botas, cintos, capas, ombreiras, acessórios | Botas/cintos e ombreiras integrados; mãos com dedos. Catálogo independente de luvas/capas/acessórios: **pendente**. |
| Bolsa e consumível visíveis | Bolsa + frasco no módulo Cargo; **parcial**, atualmente agrupados, não catálogo de carga completo. |
| Espada longa/curta/adaga/lança/machado/martelo/escudo/arco/besta/cajado | **8 famílias FBX**, incluindo lança, machado e martelo. Curta/adaga usam escala da lâmina. Legado preservado para famílias não suportadas. |
| Variações de material/rank/forma/desgaste/ferrugem/fio/decoração/elemento | Ferrugem visual, paleta e pequeno canal emissivo implementados; variações completas de geometria, desgaste, fio e efeitos elementais: **parciais/pendentes**. |
| 50 combinações claramente distintas | 50 perfis capturados e 360 combinações técnicas testadas. Geometria varia em cabelo/rosto/porte; **não certifica 50 silhuetas autorais com aprovação artística**. |

## Rig, empunhaduras e animação

- [x] Esqueleto compartilhado, pesos, mãos/dedos e Avatars Humanoid válidos
  para os dois corpos. Os clips desta fatia usam o mesmo rig via curvas importadas.
- [x] Sockets: mãos, escudo, costas, cintura, arma guardada, bolsa, consumível,
  acessório e armadura.
- [x] Armas parentadas aos sockets; troca visível no Nexus sem respawn.
- [x] IK de dois ossos para poses de arco, besta, cajado e lança.
- [ ] Todas as empunhaduras sem interseção em toda animação: **parcial**;
  dedos/punhos, corda do arco e poses extremas ainda precisam acabamento.
- [x] Contato dos pés no plano de apoio do personagem, incluindo elevação.
- [ ] Inclinação independente do terreno e mãos nas portas: **pendentes**.
- [x] Clips exportados: Idle, Walk, Run, Slash, Bow, Crossbow, Cast, Guard,
  Hit, Death, Work, UseItem, Thrust, Chop e Smash.
- [x] Idle/caminhada/ataque/defesa/dano/morte ligados à apresentação atual;
  trabalho no campo ligado à atividade designada. Direção reaproveita o eixo
  visual correto de Nexus/combate.
- [ ] Idle cansado/ferido, giro com transição própria, esquiva, ataque emergencial
  desarmado, quase morte e interações específicas: **pendentes**.
- [ ] Todas as ações físicas de consumo/trabalho acionando seu clip próprio:
  **parcial**; possuir um clip não significa que todo gatilho esteja integrado.
- [ ] Ausência de clipping em todas as poses/LODs: **não certificada**.

## Aparência procedural e cartas

- [x] Perfil visual separado da lógica, sem consumir RNG da campanha.
- [x] Seed define seleção de cabelo, rosto, porte, paleta, roupa e proporções; gênero,
  função e estrelas participam da seleção; equipamento altera peças visíveis.
- [x] 50 testes de geração e roundtrip JSON da seed/aparência.
- [x] Descrição de aparência na tela de detalhes usa as mesmas propriedades
  dos humanos atendidos pelo kit. Texto antigo preservado para fallback legado.
- [ ] Profissão, origem, idade, personalidade, treino e atributos moldando
  completamente a anatomia/roupas: **parcial**; não implementado em profundidade.
- [x] Frente da carta capturada do modelo real, enquadramento de retrato,
  fundo por raridade; emblema de classe e molduras existentes preservados.
- [x] Retrato permanece fixo após troca de equipamento; verso abre modelo ao vivo.
- [x] Nova estrela continua sendo o gatilho existente para nova fotografia.
- [ ] Biblioteca de poses e iluminação de retrato por seed/origem: **pendente**;
  há pose básica e iluminação controlada, não uma direção completa por origem.

## Pipeline, ferramentas e integração

- [x] Fontes `.blend`, Python, FBX, prefabs, material, atlas e definição
  ScriptableObject. Build não depende do Blender.
- [x] UVs, paleta por vertex color, material compartilhado, MaterialPropertyBlock.
- [x] Prefabs próprios das oito famílias com material serializado para preservar
  os canais de UV/cor durante a otimização do executável.
- [x] LOD0, LOD1 e LOD2; validação de contagem, UVs e bindposes.
- [x] Laboratório Editor por seed: frente/perfil/costas, rotação e clips básicos.
- [x] Cena isolada `CharacterVisualSlice.unity`, sem escrita de campanha.
- [x] Validação de famílias suportadas; fallback explícito preserva armas/raças
  ainda não refeitas, inclusive ao trocar uma arma suportada por não suportada.
- [x] Nexus, cartas, preview e combate exercitados por testes de integração.
- [ ] Validador abrangente de toda combinação de roupas/corpos/acessórios:
  **parcial**, limitado aos módulos atuais.
- [ ] Novos colliders anatômicos/LOD de animação/oclusão de corpo completos:
  **pendentes**; navegação e seleção existentes não foram substituídas.

## URP

- [x] Projeto separado reproduzível por `Tools/PrepareUrpProbe.ps1`.
- [x] URP **14.0.12**, resolvido pelo Editor 2022.3.62f3, com shader de teste,
  câmera e RenderTexture, captura frontal equivalente à Built-in.
- [x] Projeto principal permaneceu Built-in e funcional.
- [ ] Migração global: **não feita**, conforme a etapa de aprovação.
- [ ] Paridade integral de contorno, luzes, pós, VFX, UI e portraits em URP:
  **não certificada**. O teste demonstra renderização da fatia, não compatibilidade
  completa de todos os shaders legados nem do fluxo inteiro em URP.

## Verificação e desempenho

- [x] 505 verificações de domínio existentes passando.
- [x] Verificações legadas de avatar mais nova suíte FBX/rig/UV/seed/LOD passando.
- [x] Smoke PlayMode de abas, base, construção, mapa contínuo, NavMesh e câmera.
- [x] Teste dedicado: dois residentes, cartas, virar carta, equipamento ao vivo,
  entrada na missão, captura do combate e retorno ao Nexus.
- [x] Perfil local CPU/memória/GC/draw calls/SetPass/GameObjects e tempo de
  geração registrado em `validation.txt` e `gameplay-profile.txt`.
- [x] Runner reproduzível de testes, build e validação de imagem do executável
  (`Tools/ValidateVisualSlice.ps1`), isolado do save do jogador.
- [ ] GPU time: contador indisponível nesta execução (zero **não** significa
  custo zero). Perfil de GPU completo: **pendente**.
- [ ] 60 FPS/1080p no hardware mínimo e 45 FPS em batalha grande: **não certificado**.
  Hardware local: i5-10310U + Intel UHD. O perfil em Editor rodou a 640×480.
  As capturas maiores não transformam esse teste em benchmark 1080p.
- [x] Aprovação provisória da direção da fatia antes de iniciar esta expansão.
- [ ] Polimento completo para lançamento público: **não atingido nesta fatia**.

## Entrega e revisão

- [x] Versão do jogo atualizada para **0.45.1**; versão do formato de save mantida.
- [x] Build Windows compilado com **0 erros e 0 avisos** (`build-result.txt`).
- [x] Executável renderizou a fatia com materiais corretos; imagem não vazia
  validada automaticamente e inspecionada. Captura em `Windows-review.png`.
- [x] Capturas frontal/perfil/costas, armas, carta, Nexus, combate, antes/depois
  e Built-in/URP reunidas na galeria `REVIEW.html`.
- [x] Checklist com estados parciais e pendentes, sem afirmar conclusão integral.
- [x] Instruções de teste, geração, expansão e reprodução do probe.

O executável e os fontes são entregues em ZIPs separados com versão no nome.
O ZIP do projeto não leva Library, Temp, Logs, obj, o projeto de teste URP,
builds temporárias ou cópias `.blend1`. Consulte `FILE_MANIFEST.csv` para a
lista de arquivos criados/modificados em relação ao ZIP v0.45.0 preservado.

**Aprovar a direção desta fatia não equivale a aprovar lançamento público.**
Os critérios de qualidade artística, ausência total de clipping, catálogo
completo e desempenho-alvo continuam com o estado indicado acima.

## Continuação v0.45.2 — desempenho

O histórico visual acima permanece referente à v0.45.1. Otimizações externas
ao kit, testes completos, medição do jogo e limitações atuais estão em
[`../0.45.2/CHECKLIST.md`](../0.45.2/CHECKLIST.md) e
[`../0.45.2/TESTES.md`](../0.45.2/TESTES.md). Os modelos e shaders protegidos
não foram editados nesta etapa. A meta no hardware-alvo continua dependendo
de medição nesse hardware.

## Continuação v0.50.0 — sistema de design e ambientes (P22)

A fundação visual anterior é preservada. O estado atual do revamp de UI,
chão e ambientes está em [`../0.50.0/CHECKLIST.md`](../0.50.0/CHECKLIST.md).
Trata-se de uma entrega parcial, com capturas para revisão, sem aprovação de
arte final ou certificação de desempenho/dispositivo móvel.

## Continuação v0.52.0 — áudio (P12)

Kit visual e caminhos de arte protegidos preservados. A fundação de áudio,
placeholders originais e evidências ficam em `../0.52.0/CHECKLIST.md` e
`../Audio/AUDIO_BIBLE.md`. Sem novas mecânicas de memória/bênção/conquistas.

## Continuação v0.53.0 — impacto de combate (P13)

Relógio visual separado, partículas/números com orçamento e opções de
acessibilidade. Estado e provas em `../0.53.0/CHECKLIST.md`, galeria em
`../0.53.0/REVIEW.html`. Modelos, fontes Blender e shaders protegidos preservados.
Trilhas por sockets e aprovação artística dos efeitos ainda dependem de revisão.

## Continuação v0.54.0 — primeiro contato (P14)

Apresentação existente reutilizada na abertura/cerimônia; nenhum asset de arte
protegido alterado. Fluxo e provas em `../0.54.0/CHECKLIST.md`.
O ritmo humano e aprovação artística continuam pendentes até playtest/revisão.

## Continuação v0.55.0 — identidade por mundo (P17)

Nenhum arquivo nas pastas de arte/visual protegidas foi alterado. Diálogo usa
retratos do kit disponível e a paleta sugerida da WorldIdentity. Testes/capturas
e limites em `../0.55.0/CHECKLIST.md`. Arte exclusiva de papéis, ambientação
integral por mundo e raças com geometrias próprias permanecem pendentes.

## Continuação v0.59.0 — Praça e dormitórios

Integração da base fora das pastas de arte protegidas. Gestão responsiva e
capturas reais por nível em `../0.59.0/`; checklist próprio separa regras
validadas, pisos/móveis apenas gerenciais e acabamento artístico ainda parcial.
O Portão Dimensional novo está selado. Câmara de Conversão depende do P05.

## Continuação v0.64.0 — passivas de feitos

Nenhum asset nas pastas de arte protegidas foi alterado. Aba de Feitos sem
equipar/desequipar, com estado e gatilho, capturada em PT-BR/EN/pseudo e três
resoluções. Provas e limites em `../0.64.0/CHECKLIST.md` e
`../0.64.0/SUITE.md`. O recorte UI isolado não certifica toda a navegação,
FPS ou aparelho mobile; a suíte gráfica integral continua parcial após a
tela azul. Goldens/replays/save são tratados pelas regras versionadas.

## Continuação v0.68.0 — inventário e cache P23

- [validado] Investigação confirmou filtro por HeroRole em vez de função
  atribuída e cache PNG anterior ao P23 aceito indefinidamente.
- [validado] 53 verificações leves de agrupamento/ordem/função/raça/chave
  de foto e compilação C# isolada, sem diagnósticos.
- [parcial] Lista agrupada e migração automática de retratos implementadas,
  sem editar kit protegido. PNGs antigos preservados; fotografia continua
  fixa até avanço. Ver `../0.68.0/DIAGNOSTICO.md`.
- [pendente] Capturas e comparação visual, suíte Unity, build e certificação
  dos modelos exibidos. Orientação do dono: sem testes gráficos; watchdog
  também interrompeu a tentativa headless. Não há captura nova aprovada.

## Continuação v0.69.0 — Preparar por equipe

- [validado] Fonte real de seleção/descanso em 39 checks leves, cinco
  equipes, exclusão de livres e estado vazio; sete funções traduzidas.
- [parcial] Abas/lista/atalho e ações restritas integrados ao fluxo oficial,
  sem modificar arte protegida. Ver `../0.69.0/DIAGNOSTICO.md`.
- [pendente] Compilação/suíte/PlayMode/build e aceite visual. Compilador
  interrompido por 81% de commit; gráficos continuam suspensos. Não há
  screenshot nova nem prova de layout/dispositivo nesta entrega.

## Adendo v0.70.0 — Itens/ficha/estoque (01/10/2026)

- [validado] 206 checks de dados/estrutura e compilação gerenciada runtime/Editor
  sem erros/avisos; essas provas não substituem gameplay nem build.
- [parcial] Troca pela ficha com prévia/confirmar/cancelar; subtipo destacado;
  aba Materiais com estoque, filtros e usos; explicação/atalho da capacidade.
- [validado] Correção no catálogo: Arsenal/Oficina +1.500 ouro por nível;
  base 500 mantida, sem cortar saldo ou criar ouro passivo.
- [pendente] Capturas/PlayMode/aceitação visual: gráficos suspensos pelo dono.
  Unity sem gráficos também foi parado a 81% de commit; não repetir sem margem.
- [pendente] Suíte completa/golden/migração no Unity, build e dispositivos.
  Evidências e cinco passos em `Docs/0.70.0/CHECKLIST.md`.

## Adendo v0.71.0 — economia/produção (01/10/2026)

- [validado] Linha de base P21 e candidata antes/depois; projeção explicita
  sessões de 40 minutos, reserva e limite do bot. Ver `Economy/GEMAS.md`.
- [validado] 1.400 combinações de teto; 5.384 checks de produção/gemas/migração.
  Forja nv.1 sem artífice Ultra Inferno perfeito = D; itens antigos preservados.
- [parcial] Preview informa o teto; fecho visual ainda não capturado.
- [validado] Regressão headless/P02 e P21 (57.552) aprovados; itens/save
  pessoal e backup preservados. Windows gerado com 0 erros.
- [parcial] Build com dois avisos de sondas sem GfxDevice; gate zero avisos
  não cumprido, avisos não ocultados. Estado final e evidências
  em `Docs/0.71.0/CHECKLIST.md`; não confundir com aceite gráfico.
- [pendente] PlayMode gráfico/capturas suspensos pelo dono; Android e iOS
  [não validado em dispositivo]. Nenhuma arte protegida alterada.

## Adendo v0.72.0 — Base viva (03/10/2026)

- [validado] Planejamento por seed, reservas de circulação/portas/construções,
  perímetros independentes e passagem entre seções; apresentação não usa RNG.
- [parcial] Jardins/relevo/piso estocástico P22 e vegetação agrupada integrados;
  ainda sem comparação renderizada. Nenhum shader/kit protegido alterado.
- [parcial] Banco/fila/reações, Isel persistente, Códice, toast e Configurações
  no jogo integrados. Parada junto ao banco, sem clip final de sentar.
- [pendente] Capturas e P03: testes gráficos continuam suspensos pelo dono;
  contagens de geometria não certificam FPS/draw calls ou acabamento visual.
- [pendente] Android/iOS [não validado em dispositivo]. Resultados finais de
  domínio/PlayMode sem GPU/golden/build em `Docs/0.72.0/TESTES.md`.

## Adendo v0.73.0 — auto-colocação/fusão (03/10/2026)

- [validado] Adjacência por borda compartilhada, cadeia de anexos e reserva
  das peças ausentes + área fundida, com 12 ordens de construções sucessivas.
- [parcial] Integração da sugestão/posição automática e conectores nas vistas,
  exercitada sem GPU; não altera malhas, shaders ou arte protegidos.
- [pendente] Capturas do layout/raycast e aceite visual: gráficos continuam
  suspensos pelo dono. Estado final em `../0.73.0/CHECKLIST.md`.

## Adendo v0.74.0 — variedade por composição (04/10/2026)

- [validado] Perfil modular já componível medido por parâmetros, sem tocar
  em malhas/shaders/cores/rig dos caminhos protegidos. Isso não é arte nova.
- [parcial] Perfis/textos usam a descrição modular; tons raciais finais
  aguardam API do responsável. Pedido em Requests/compositional-profile-v074.
- [pendente] Capturas e teste de comprimento de nomes/textos compostos em
  cards/fichas/HUD; gráficos continuam suspensos pelo dono.
- [pendente] Avaliação perceptual de silhuetas e P03/mobile. Relatório
  numérico em `../0.74.0/REPETICAO.md` não substitui essas validações.

## Adendo v0.75.0 — coerência das novas invocações (04/10/2026)

- [validado] Arquétipo, atributos, skills e item coerentes antes da revelação;
  30.000 pulls sem incoerências pelas regras documentadas. Fonte e números
  em `../0.75.0/GERACAO.md` e AMOSTRA, com pares de raridade/RNG idênticos.
- [validado] 48 métodos headless passaram; P02/P21 históricos preservados;
  saves antigos não recalculados. Sem editar arte ou caminhos protegidos.
- [parcial] Build Windows 0 erros / 2 avisos de iluminação por `-nographics`;
  gate de zero avisos reprovado, não silenciado. Ver `../0.75.0/TESTES.md`.
- [pendente] Capturas dos pacotes na carta/ficha, comprimento dos nomes e
  aceite visual: testes gráficos continuam suspensos pelo dono.
- [pendente] Android/iOS [não validado em dispositivo].


## Adendo v0.75.1 — Pesquisa/Estudo Mágico

- [validado] Reproduzido fechamento após o primeiro ponto. A notificação de
  roster reconstruía a base e reemitia seleção, que fechava a pesquisa.
- [validado] Atualização in-place de números/moedas, sem alterar arte nem
  regras. PlayMode sem GPU PASS 429 e gráfico PASS 511; três capturas reais.
  Resultados finais em `../0.75.1/CHECKLIST.md` e REVIEW.html.
- [validado] 49 métodos de regressão distintos aprovados, goldens/save
  preservados; build Windows com renderer aprovado, 0 erros / 0 avisos.
- [pendente] Não retoma testes gráficos gerais ou certificação mobile;
  captura delimitada à pesquisa em 1536×864 com watchdog.

## Adendo v0.76.0 — Agenda offline (04/10/2026)

- [validado] Metas do Nexus, Agenda diária/semanal, Códice, evento e opt-in
  CSV, sem alterar módulos de arte. PlayMode gráfico PASS 1.796, 40 capturas
  em 1280×720, 1920×1080, 2520×1080, 2556×1179 e 2360×1640; PT/EN/pseudo.
- [validado] Checks de texto/targets/sobreposição das telas novas e cliques
  EventSystem; galeria ../0.76.0/REVIEW.html. Scroll/paginação, safe area
  existente; não retoma a suíte gráfica geral ou promete novo acabamento 3D.
- [parcial] Proporções mobile são renderizadas em Windows: Android/iOS
  [não validado em dispositivo]. Arte/profiler/soak fora deste escopo.
- [validado] 51 métodos de teste distintos, P21/goldens/save preservados;
  build Windows 0 erros/0 avisos. Detalhes em ../0.76.0/CHECKLIST.md.

## Adendo v0.77.0 — prólogo no Novo Jogo (04/10/2026)

- [validado] Transição automática após a abertura, batalha real antes da
  primeira cerimônia, sem visitar a Torre. Arquivo antigo com estado e
  confirmação; salto explícito também pula prólogo pendente.
- [validado] Domínio PASS 45, mouse/toque simulado PASS 35 cada, bot FTUE
  completo PASS 67. Contas antigas/save pessoal/goldens P02 preservados.
- [validado] PlayMode gráfico PASS 174; sete estados × cinco tamanhos,
  35 capturas reais e checks nos novos modais; ../0.77.0/REVIEW.html.
- [parcial] Proporções de celular renderizadas no Windows; Android/iOS
  [não validado em dispositivo]. Não aprova a arte legada nem FPS.
- [validado] 53 métodos headless distintos mais o gráfico específico;
  P21 PASS 57.552, hashes preservados. Build Windows 0 erros / 0 avisos;
  resultado final em ../0.77.0/TESTES.md e CHECKLIST.md.

## Adendo v0.78.0 — currículo do Campo (04/10/2026)

- [validado] Quatro focos auditados em ../Balance/TREINO.md. Mobilidade não
  pratica arma; Guarda só pratica escudo; Armas usa equipamento real.
  Refino/fusão filtram fundamentos; atributos/custos/EXP/curvas preservados.
- [validado] Novo domínio PASS 40.935; lote de 1.536 sessões sem violações,
  56 armas/11 famílias. Antes/depois preservado na pasta ../0.78.0.
- [validado] 60 métodos headless, P02/replays idênticos, P21 PASS 57.552,
  formato 46 e save/backup pessoal intactos. Detalhes: ../0.78.0/TESTES.md.
- [validado] Build Windows Succeeded, 0 erros / 0 avisos; evidência em
  ../0.78.0/build-result.txt e HostChecks.
- [pendente] Sem capturas/suíte gráfica geral, suspensas pelo dono. Nenhuma
  tela ou arte nova; este adendo não aprova acabamento gráfico/FPS.
- [pendente] Android/iOS [não validado em dispositivo]. EN aguarda revisão humana.

## Adendo v0.79.0 — porte das armas guardadas

- [validado] Catálogo de 57 entradas auditado; Chakram e Grimório compactos
  liberados, demais portes preservados. Save 46, sem arte nova/protegida.
- [validado] Domínio PASS 392, todas as entradas pelo Equip real; PlayMode
  sem GPU PASS 17 percorre seleção/confirmar, filtragem e atualização do slot.
- [validado] Captura delimitada PASS 23, duas imagens reais 1536×864;
  62 métodos headless, P02/P21 preservados e Windows 0 erros / 0 avisos.
  Resultado final em `../0.79.0/CHECKLIST.md`, galeria REVIEW.html.
- [parcial] Ícone legado genérico do Chakram registrado no Backlog; sem
  redesenhar arte/propriedade protegida ou retomar suíte gráfica geral/P03.
- [pendente] Android/iOS [não validado em dispositivo]; revisão EN humana.

## Adendo v0.80.0 — repetir por moeda e organizar equipe

- [validado] Repetir heróis/itens com ouro sem modal; gemas mostram custo exato
  antes de cobrar. Cancelar, clique duplo e saldo insuficiente cobertos.
- [validado] Preparar recupera função manual, líder manual e conselho existente,
  só da equipe atual. Causa de navegação da v0.69.0 rastreada em Decisions.
- [validado] Domínio 198, PlayMode headless 214, gráfico 658; 52 capturas reais
  em quatro tamanhos. Dois integrantes completos e novos controles sem corte.
- [validado] 64 métodos headless, P02/P21 preservados, save 46 intacto;
  Windows 0 erros / 0 avisos. Detalhes ../0.80.0/TESTES.md e REVIEW.html.
- [parcial] Somente o recorte pedido foi capturado, não a UI/arte toda nem P03.
  EN aguarda revisão humana; Android/iOS [não validado em dispositivo].

## Adendo v0.81.0 — ouro sem teto

- [validado] Saldo simples sem limite/link, benefícios e painel exclusivamente
  de materiais. Domínio 204, dados 206, PlayMode sem GPU 17 e modelo econômico
  pareado 5.934. Nenhum caminho de arte/visual protegido editado.
- [validado] 67 métodos headless, P02 preservado, P21/P29 57.552 sem novos
  alertas no modelo existente. Build interrompido pelo guarda de memória;
  zero erros/avisos Windows não certificado. Estado final em
  `../0.81.0/CHECKLIST.md`.
- [parcial] Três capturas do saldo revisadas; guarda interrompeu o teste ao
  atingir 81% de commit (limite 80%). Sem PASS gráfico; modal/coleta pendentes.
- [parcial] int32 preservado com recusa sem perda em overflow. Tradução EN
  aguarda revisão humana; Android/iOS [não validado em dispositivo].
- [pendente] P03/soak e aceite artístico geral não retomados nesta revisão.

## Adendo v0.82.0 — equipamentos e memória

- [validado] Quatro slots liberados ao REMOVER; mortos só no arquivo;
  Salão exige construção e recolhimento manual, sem duplicação/ressurreição.
  Legado migrado em disco isolado, envelope 46 e save/backup pessoais intactos.
- [validado] 50 domínio + 20 PlayMode, 505 principais e P02 passaram;
  checkpoint de código 4a5bb98. Nenhuma alteração de arte/visual protegido.
- [parcial] 20/69 métodos da suíte passaram. Guarda parou V048 a 81% de commit;
  dono escolheu validação parcial. P21, build e capturas pendentes. Detalhes
  em `../0.82.0/TESTES.md` e `../0.82.0/CHECKLIST.md`.
- [parcial] EN aguarda revisão humana; Android/iOS [não validado em dispositivo].

## Adendo v0.83.0 — circulação dos residentes

- [validado] Teste leve da fonte real: 50 residentes, 1.200 passos, 50 chegadas,
  distância mínima respeitada e 0 bytes no laço aquecido; compilação gerenciada.
- [parcial] Evitação/precedência/portas integradas, sem editar arte protegida ou
  simulação. Mantém BFS e densidade visual existentes. Ver ../0.83.0/DIAGNOSTICO.md.
- [pendente] PlayMode, sequência real com 20+, P03/FPS e build: dono confirmou
  validação parcial diante da pressão de memória. Microbenchmark NÃO é aceite
  visual ou ausência de regressão global. Provas em ../0.83.0/CHECKLIST.md.

## Adendo v0.84.0 — farm e desbloqueios

- [validado] Recorte da fonte real: 2.651 checks/80 seeds, moedas preservadas,
  callbacks de retorno, persistência simulada, XP/coleta e limite offline.
- [validado] Compilação gerenciada runtime/Editor 0 erros/avisos; save/backup
  pessoais e golden histórico inalterados. Nenhuma arte protegida editada.
- [parcial] Integração real/UX de desbloqueios e tests EditMode/PlayMode preparados.
  Catálogo de requisitos auditados em ../0.84.0/DIAGNOSTICO.md.
- [pendente] Três telas antes/depois reais, suíte Unity, migração em disco,
  P02/P21/P03 e build. Teste leve não é prova visual/player. Memória e orientação
  de validação parcial preservadas. Ver ../0.84.0/CHECKLIST.md.

## Adendo v0.87.0 — resumo de retorno

- [validado] Modal de recompensas reais e desenvolvimento por participante;
  somente heróis alterados, estado neutro e Continuar antes do controle do Nexus.
- [validado] PlayMode gráfico: 491 checks, 20 capturas de nível/habilidade/sem
  novidades/diária/exploração em quatro proporções. Diálogo espera o recibo.
- [validado] Save/backup pessoais e golden histórico inalterados; envelope 46.
- [validado] 82 métodos distintos com último resultado aprovado; P02 idêntico;
  build Windows 0 erros/avisos no BuildReport. Provas em ../0.87.0/TESTES.md.
- [parcial] Apenas as capturas novas: não retomada a regressão gráfica global
  nem sessão manual longa do player. Não altera arte protegida.
- [pendente] Aparelhos Android/iOS, FPS/GC/GPU da tela e revisão humana EN.
  Não retomada a suíte gráfica global suspensa pelo dono.

## Adendo v0.88.0 — filtros de família em Itens

- [validado] 56 armas agrupadas em 11 WeaponFamily; 22 armaduras em 11 ArmorFamily;
  variantes específicas continuam na lista/detalhes. Taxonomia e arte preservadas.
- [validado] Domínio 2.076, PlayMode sem GPU 148, gráfico 323; 16 capturas reais
  dos filtros/detalhes, 1280×720, 1920×1080 e 2556×1179. Ver ../0.88.0/REVIEW.html.
- [validado] 82 métodos headless, P02/replays e P21 idênticos; Windows 0 erros/
  avisos no BuildReport; saves pessoais com hashes preservados.
- [parcial] Somente este recorte foi renderizado, não a suíte gráfica global.
  EN aguarda revisão humana; Android/iOS [não validado em dispositivo].
- [pendente] FPS/soak/player manual prolongado e aceite artístico geral.

## Adendo v0.89.0 — tráfego estável de residentes

- [validado] Cirandinha reproduzida antes da alteração, controlador e Nexus real.
  Reserva persistente de atividade/waypoint, espera em endpoint ocupado e rotação
  limitada. Grade, portas, acesso às seções e arte protegida preservados.
- [validado] Oito capturas reais antes/depois com 48 residentes; gráfico final
  99.001 checks/27 distintos em movimento, mínimo 0,7208 e giros do caso = 0°.
  Sem GPU 863.051 checks/39 distintos. Ver ../0.89.0/REVIEW.html.
- [validado] Domínio 7.854 + 1.533.443 legado; controlador de 50 <1 ms e zero
  bytes aquecido. 84 métodos sem GPU passaram; P02/replays/P21 idênticos;
  build Windows 0 erros/avisos; save/backup/golden histórico inalterados.
- [parcial] Trombada física não reproduzida (mínimo ≥0,72); não certifica contato
  de todas as armas/poses. P03 global não regressivo ainda não comprovado:
  draws/SetPass/objetos iguais, última janela CPU/P95/GC pior; GPU indisponível.
- [pendente] Player/hardware-alvo, soak/aceite manual e Android/iOS
  [não validado em dispositivo]. Suíte gráfica global não retomada.

## Adendo v0.91.0 — REMAKE 01 da coleção de Heróis

- [validado] Query/prefs read-only, busca sem acentos, filtros/grupos/ordenação:
  872 checks na revisão intermediária; envelope 46 mantido. JSON/metas conferidos.
- [parcial] Coleção em cartas/lista recicladas, consulta lateral/móvel, ações
  atuais de equipe, filtros diretos, visualizações nomeadas e 3D sob demanda.
  Sem nova arte ou regras; código integrado, melhoria visual ainda não aprovada.
- [parcial] Compilação intermediária sem erros/avisos; última tentativa final
  interrompida por guard. Somente query benchmark, sem medição de UI/player.
- [pendente] Últimos ajustes compilados, PlayMode/mouse/toque, suíte completa,
  P02/P21, build Windows e capturas reais antes/depois em todas as proporções.
- [pendente] Revisão humana EN, FPS/GC/memória de 500 retratos e aparelhos
  Android/iOS [não validado em dispositivo]. Dono autorizou validação parcial.
  Estado detalhado: ../0.91.0/CHECKLIST.md; não declarar remake concluído.

## Adendo v0.91.1 — revisão de hierarquia da coleção

- [validado] Compilação gerenciada runtime/Editor sem erros/avisos; geometria
  e preferências reais em 3.845 checks leves, 727 verificações estruturais.
  Não são execução nativa, migração via Unity ou testes de desempenho.
- [parcial] Coleção prioritária, resumo recolhível, controles/tabs compactos,
  metadados medidos, moldura leve/medalhão próprio, favorito separado e gestão
  contextual. Fotografias antigas, saves e gameplay preservados.
- [pendente] Capturas finais/aprovação visual, PlayMode/mouse/toque, P02, suite
  completa e build: Unity interrompido ao atingir 81% de memória comprometida.
  Sem novo retry ou aumento do guard; somente o processo de QA foi parado.
- [pendente] Arte dos retratos por responsável protegido, benchmarks de UI/GC/
  player e dispositivos. Estado completo: ../0.91.1/CHECKLIST.md.

## Adendo v0.91.2 — CanvasRenderer das cartas

- [validado] Dependência explícita nas molduras/medalhões e ilha legada;
  diagnóstico do recorte confirmado na fonte uGUI. Sem arte protegida editada.
- [validado] Compilação gerenciada runtime/Editor sem erros/avisos e 3.845
  checks leves de layout/prefs; saves e golden pessoal preservados.
- [parcial] Regressão nativa com sete gráficos e reciclagem de cartas preparada.
- [pendente] Teste nativo parou antes do método pelo guard 80% (78% → 81%);
  não repetir. Capturas/build/suíte inteira pendentes. Ver ../0.91.2/CHECKLIST.md.
- [pendente] Android/iOS [não validado em dispositivo]; sem aceite artístico novo.

## Adendo v0.92.0 — REMAKE 02 / Itens

- [validado] Checkpoint/branch, 1.423 checks estáticos, metadados e chaves PT/EN;
  save pessoal/backup/DOCX/golden preservados por SHA-256. Sem arte protegida editada.
- [parcial] Coleção reciclada Equipamentos/Materiais, filtros diretos, localização
  real, comparação em cópia, receitas/usos e preferências por aba integrados.
- [parcial] Ícones originais por família/tipo; não são arte individual de todo
  equipamento. Traduções EN aguardam revisão. Preparado recorte/CanvasRenderer.
- [pendente] Compilação bloqueada antes de iniciar pelo guard de memória; dono
  aceitou parcial. Suíte nativa/golden/build/capturas/performance não executados.
- [pendente] Aceite visual e Android/iOS [não validado em dispositivo]. Estado
  detalhado: ../0.92.0/CHECKLIST.md. Não declarar o remake finalizado.

## Adendo v0.92.1 — revisão visual de Itens

- [validado] Grade compacta, duas faixas de controles, disponibilidade direta,
  resumo hierárquico e ações fixas; nomes longos não inflam o estoque inteiro.
- [validado] Fonte/localização locais isoladas do adaptador global, sem escala
  duplicada; recorte/reciclagem e CanvasRenderer testados nativamente.
- [validado] 97 métodos com último resultado aprovado, original 505 checks,
  golden P02 idêntico, economia fresca e build Windows zero erros/avisos.
- [validado] 128 capturas em PT/EN/pseudo, seis proporções e fonte 150%; save
  pessoal, backup, DOCX e golden preservados por SHA-256. Sem editar arte protegida.
- [parcial] 46 ilustrações originais geradas por imagem, por família/material;
  não representam individualmente todas as variantes/ranks/desgastes. Popup
  completo legado mantém estilo anterior. Preview 3D exato solicitado à arte.
- [parcial] Tempos de UI no Editor medidos com 10/50/200/500 itens; alocação
  indisponível (-1), sem baseline controlado/player FPS/hardware certificado.
- [pendente] Aprovação visual, revisão humana EN e Android/iOS
  [não validado em dispositivo]. Estado: ../0.92.1/CHECKLIST.md.

## Adendo v0.93.0 — REMAKE 03 / Invocação

- [validado] Seleção compartilhada Heróis/Equipamentos, altares/custos/chances
  reais, garantia distinta do preço, resumo grade/lista e detalhes com contexto.
- [validado] Duas cerimônias existentes refinadas; repetição de ouro direta,
  gemas confirmadas/revalidadas uma vez, pular sem alterar o resultado.
- [validado] Preferências aditivas/save 46, verso 3D único sob demanda,
  tema/localização locais sem escala dupla; alvos de 48 unidades nos resumos.
- [validado] 100 métodos previstos aprovados: matriz histórica headless,
  gráficos V065/V093, golden idêntico, economia fresca e build Windows 0/0.
  154 imagens novas; saves/backup/DOCX/golden intactos por SHA-256.
- [parcial] Ilustrações por família e fichas legadas; histórico persistente de
  equipamento não existe. V091 teve falha transitória de raça não reproduzida,
  causa não comprovada e evidência mantida. Gráficos históricos completos não
  repetidos. Medições são chamadas no Editor, não FPS/GC/GPU do player.
- [pendente] Aceite visual, revisão humana EN, certificação do hardware mínimo
  e Android/iOS [não validado em dispositivo]. Detalhes: ../0.93.0/CHECKLIST.md;
  revisão: ../0.93.0/REVIEW.html. Nenhuma alteração de arte protegida nesta tarefa.

## v0.94.0 — seleção de Invocação, validação parcial (07/10/2026)

- [validado] Checkpoint/branch próprios, leituras obrigatórias e compilação
  inicial/final gerenciada sem diagnósticos. Golden inicial: 5 andares/replays,
  10 entradas, 188 golpes; baseline histórico não modificado.
- [validado] 918 checks de atlas/importação/localização/estado e 149 checks
  headless dos fluxos de invocação na revisão anterior ao último ajuste de layout.
- [parcial] Seleção integrada com pinturas originais, menos controles, garantia
  visual, detalhes recolhíveis e motivos de bloqueio junto de x1/x10. Arte não
  promete resultados. Custos/taxas/RNG/cerimônias existentes preservados no código.
- [parcial] Duas capturas intermediárias PT-BR. Aviso cortado em 21:9 corrigido
  para altura por texto; pós-correção compilado, sem validação gráfica nova.
- [pendente] Gráficos finais, matriz completa, regressão completa, golden após
  alteração e build Windows: interrompidos/adiados por memória, com consentimento
  do dono para validação parcial. Não houve relaxamento de guardas/fechamento
  de apps do usuário. Limite de 80% atingiu 81% e interrompeu a própria sessão.
- [pendente] Aceite visual, revisão humana EN, FPS/GPU/GC do player, aparelhos
  Android/iOS [não validado em dispositivo]. Evidências: ../0.94.0/CHECKLIST.md.

## v0.94.1 — imagem inteira na faixa de Invocação (07/10/2026)

- [validado] 630 checks leves do método real: banda completa por altar, UVs
  sem recorte, isolamento de banda e clamp. Runtime compilado sem diagnósticos.
- [validado] Save/backup pessoais, golden histórico, DOCX e pintura preservados
  por SHA-256. Nenhum caminho protegido de arte editado.
- [parcial] FitInParent e slot responsivo separado do texto integrados. Não
  confundir UVs testadas com aprovação visual nativa do layout final.
- [pendente] Editor parou a 81% de commit; teste nativo e captura final não
  executados. Suíte completa/build dispensados nesta etapa pelo dono. Sem retry
  ou aumento dos limites. Evidências e roteiro em ../0.94.1/CHECKLIST.md.
- [pendente] Android/iOS [não validado em dispositivo].

## 07/10/2026 — REMAKE 04 / v0.95.0

- [validado] 270 checks estáticos, paridade PT/EN, fórmula oficial de EXP
  preservada por comparação de fonte e save pessoal principal intacto.
- [parcial] Câmara integrada com seletor direto, prévia em cópias, confirmação
  irreversível, resultado real e recibo pendente. Sem alteração de arte protegida.
- [pendente] Compilação, domínio/PlayMode, migração nativa, regressão/golden,
  capturas antes/depois, aprovação artística, benchmark e build Windows.
  Dono autorizou parcial; memória 81–82% (guarda 80%). Sem cargas repetidas.
- [pendente] Android/iOS [não validado em dispositivo]. Não há frames atuais
  nem métricas de performance certificadas. Ver ../0.95.0/CHECKLIST.md.

## 07/10/2026 — refino da Síntese / v0.95.1

- [validado] 375 checks estáticos de fonte/JSON, regras/transação/save comparados
  integralmente com checkpoint e paridade PT/EN de chaves/argumentos.
- [validado] Save pessoal principal e baseline histórico mantêm os hashes do
  início da etapa. Nenhuma arte protegida, pacote ou save foi editado.
- [parcial] Cartas maiores, emblemas, transferência explícita, resumo dos ganhos,
  explicações recolhíveis, confirmação com perda fixa e resultado hierarquizado
  integrados em código. Dependem de compilação e inspeção no Unity.
- [pendente] Compilação final, domínio/PlayMode/golden, migração executada, suíte
  completa, build, capturas atuais e benchmark. Tentativa inicial de compilação
  interrompida pelo guarda de memória; não repetida nas mesmas condições.
- [pendente] Android/iOS [não validado em dispositivo]. Captura anterior enviada
  pelo dono preservada como diagnóstico, não como captura nova do runner.
  Evidências e cinco passos: ../0.95.1/CHECKLIST.md / TESTAR.md.

## v0.96.0 — REMAKE 05 / HUD do Nexus

- [validado] HUD/contextos e preferências integrados, 1.205 verificações de
  domínio e 155 funcionais headless no runner corrigido; compilação e golden passaram.
  Nenhuma arte protegida, economia, regra de residentes ou navegação alterada.
- [parcial] 106/111 métodos cobertos/aprovados; FTUE interrompido pelo guarda.
  Capturas e build anteriores não certificam o último ajuste de altura compacta.
  Estado em ../0.96.0/CHECKLIST.md. Medições de Editor não certificam FPS/hardware.
- [pendente] Matriz completa de dispositivos/safe area, aprovação visual e
  revisão humana EN. Android/iOS [não validado em dispositivo].
  Galeria: ../0.96.0/REVIEW.html; cinco passos: ../0.96.0/TESTAR.md.

## v0.96.1 — refino do HUD após a captura do dono

- [validado] Compilação managed final runtime/Editor: zero erros/avisos;
  479 checks estruturais e 145 do método real de resolução no CLR; saves e
  golden histórico byte a byte preservados. Envelope 46, sem gameplay novo.
- [parcial] Cabeçalho unificado, Histórias em Mais, câmera contextual,
  glifos/acento seletivo, próximo desafio acionável, rótulos horizontais e
  RT com aspecto/tetos por qualidade. Fotografia da assistente integrada.
- [parcial] Rodada nativa intermediária: domínio HUD 1.205 + refino 250,
  domínio-base 505, PlayMode headless 167, golden 5 andares/replays.
  Não é aprovação da matriz visual nem suíte final completa.
- [parcial] Corte de identidade na fonte 150% reproduzido/corrigido nas fontes;
  reteste nativo interrompido por segurança. Logs de falha preservados.
- [pendente] Capturas atuais, aceite visual, regressão/golden finais, build
  Windows e certificação de desempenho. Guardas 80%/4 GiB/5 GiB preservados.
- [pendente] Android/iOS [não validado em dispositivo] e revisão humana EN.
  Estado: ../0.96.1/CHECKLIST.md; galeria parcial: ../0.96.1/REVIEW.html;
  cinco passos: ../0.96.1/TESTAR.md. Não houve novo PNG gráfico certificado.

## v0.97.0 — REMAKE 06 / Loja de Combate

- [validado] Livros/Presentes, destinatário vivo por ID, catálogo/consulta,
  filtros e preferências, confirmação revalidada e resultado de recusa paga.
  3.015 checks de domínio,203 funcionais headless e compilação final sem
  erros/avisos;505-base/golden preservados. Formato46 e regras comerciais iguais.
- [parcial] Rodada gráfica intermediária5.383 checks; final interrompida em
  81% de commit, sem repetir a carga. Três capturas atuais em1920×1080; demais
  capturas intermediárias. Sem baseline gráfico anterior atual.
- [parcial]110 métodos históricos aprovados; falha no InGameSettings do HUD
  anterior em1366×768 pseudo/fonte150%, registrada no backlog. FTUE final não
  executado. Build falhou no gate de economia antigo; revalidação da economia
  interrompida por memória81%, sem bypass. Nenhum executável certificado.
- [pendente] Matriz visual final, sessão longa/P03, revisão humana EN e seis
  efeitos específicos de livros preexistentes fora deste escopo.
- [pendente] Android/iOS [não validado em dispositivo]. Guardas80%/4GiB/5GiB
  mantidos; nenhum programa do dono encerrado. Estado: ../0.97.0/CHECKLIST.md,
  galeria: ../0.97.0/REVIEW.html; cinco passos: ../0.97.0/TESTAR.md.

## v0.98.0 — REMAKE 07 / Preparar e Equipes

- [validado] Editor próprio de equipes, candidatos diretos, consulta sem ativação
  silenciosa, sete funções, liderança/sugestão/renomeação e remoção revisada.
  Preparar mostra somente vivos do grupo oficial, com equipamentos, condições,
  exigências, descanso revisado e retorno à Torre/dungeons.
- [validado] Domínio401, fluxos62, robustez424, matriz gráfica15.566;165 PNGs
  em Windows, incluindo duas baselines vazias. Função em fonte150% e safe area
  da comparação corrigidas com causa/teste específicos. Save46 e golden iguais.
- [validado] Regressão direcionada20/20,505-base/golden e FTUE novo PC/toque.
  Último enquadramento da comparação retestado no módulo; escopo da fonte e
  build final em ../0.98.0/TESTES.md e CHECKLIST.md.
- [parcial] Suíte histórica118 executada com116 aprovações naquela fonte;
  fixture V098 corrigida, Ajustes global/pseudo/fonte150% preexistente aberto.
  Não afirmar aprovação integral histórica por causa do reteste direcionado.
- [pendente] Baseline/player/sessão longa/P03, revisão humana EN e aceite
  visual do dono. Android/iOS [não validado em dispositivo]. Nenhum limite
  de segurança elevado ou aplicativo do dono encerrado.

Galeria e cinco passos: ../0.98.0/REVIEW.html e ../0.98.0/TESTAR.md.

## v0.98.1 — revisão de Equipes/Preparar

- [validado] Domínio425, fluxos62, robustez425 e verificações headless novas:
  linhas ajustadas ao viewport, botões contidos, navegação por toque sem mutação
  e50 atualizações sem crescimento de objetos/RenderTextures.
- [parcial] Preview gráfico479 e13 capturas; mudanças posteriores do seletor
  verificadas por geometria headless, não certificadas por imagens novas.
  Matriz interrompida aos81% de memória comprometida; guardas mantidos.
- [pendente] Matriz final/capturas móveis, build0.98.1, P03/player/dispositivos,
  EN humana e aceite visual do dono. Não substituir pelo build anterior.
- [parcial] Histórica headless113 planejados/4 tentados/3 aprovados/1 parada
  de memória. Última ordem de setas/raycast ainda sem compilar/testar. Prova
  anterior de toque é callback/estado, não aprovação do raycast final.

Evidência corrente: ../0.98.1/CHECKLIST.md e TESTES.md.

## v0.100.0 — REMAKE 09 / Navegação global

- [validado] Runtime e Editor compilados pelo compilador gerenciado, sem
  erros/avisos na revisão final. Preferências C# reais verificadas em 1.000
  ciclos, dentro de 2.036 checks leves/estáticos; não são testes Unity.
- [parcial] Status compacto e dock único nas oito páginas, menu completo com
  Equipes, atalhos ordenáveis por dispositivo e área de conteúdo compartilhada.
  Controles locais da Base e identificadores FTUE preservados; combate excluído.
- [parcial] Save permanece 46; nenhuma edição nas regras de campanha e replay.
  Runners usam saves isolados; determinismo/golden nativos ainda não executados.
- [pendente] Baseline gráfica interrompida pelo guarda em 81% de commit
  (limite 80%, saída 125), sem PNGs. Nenhuma nova carga Unity nessa condição.
  Suíte, PlayMode, FTUE, build, matriz de resoluções e métricas reais pendentes.
- [pendente] Revisão humana EN, Android/iOS [não validado em dispositivo]
  e aceite visual. Não atribuir certificação de releases anteriores.

Estado e evidências: ../0.100.0/CHECKLIST.md e TESTES.md.
Instruções em cinco passos: ../0.100.0/TESTAR.md.

## v0.100.1 — regressões ao iniciar Play Mode

- [validado] Recursão de NexusPageRegion identificada no primeiro log;
  três NullReferenceException no log seguinte vêm de SafeAreaInset sem pai.
- [validado] Guarda de reentrada, escritas idempotentes e inicialização
  antes de SetParent verificadas por1.010 asserções modeladas de C# real.
- [validado] Compilação gerenciada final runtime/Editor sem erros/avisos:
  ../0.100.1/ManagedCompile/20261009-171440/result.json.
- [parcial] Tentativa nativa interrompida pela guarda80% antes das asserções.
- [pendente] PlayMode nativo final, cronômetro de entrada, capturas, suíte,
  build e dispositivos. Não atribuir aprovação gráfica aos checks modelados.

Evidências e cinco passos: ../0.100.1/CHECKLIST.md e TESTAR.md.

## v0.100.2 — refinamento da navegação compartilhada

- [validado] Teste gráfico nativo final11.010 asserções, capturas das oito
  páginas1366×768/1920×1080 e Base em4K,21:9 e paisagem/toque simulado.
- [validado] Dock centralizado, células proporcionais, ícone/rótulo juntos,
  seleção sem ponto, Ajustes legível e reflow de status com popup aberto.
- [validado] Objetivo hierárquico, Construir prioritário e Equipes explícita
  no menu completo; EN/pseudo fonte150% nas capturas específicas.
- [validado] Domínio central505 e economia/robustez57.551 checks aprovados.
- [parcial] Build inicial bloqueado por evidência de economia ausente,
  sem desativar gate; conferência final em ../0.100.2/CHECKLIST.md.
- [validado] Build Windows FINAL aprovado com0 erros/0 avisos.
- [validado] Golden master sem regravação: 5 andares e replays,
  10 entradas e 188 golpes observados (v0.100.2).
- [pendente] Suíte histórica completa, performance comparativa, fonte80%,
  FTUE completo, foco de teclado integral e aparelhos Android/iOS.
- [pendente] Aviso de descanso: revisão dedicada de altura/dispensa.

Capturas finais: ../0.100.2/Captures/20261009-204106.
Referências, limites e cinco passos: ../0.100.2.

## REMAKE10 — ficha compartilhada / 0.101.0

- [validado] Seções diretas, identidade compacta, equipamentos, habilidades,
  perfil/aptidões, condição/relações e registros;3D somente sob demanda.
- [validado] Domínio563, gráfico1.398 e headless436 asserções específicas; consultas
  puras, permissões, reidratação de envelope46 e ciclo de preview isolados.
- [validado] Capturas reais720p a4K/21:9, proporções móveis e EN/pseudo150%.
- [parcial] Matriz completa de seções/idiomas/fonte, referência visual externa,
  performance comparativa, foco/teclado manual e aparelhos Android/iOS.
- [parcial] Suíte histórica retomada:128 métodos,117 PASS/11 FAIL; reprovações
  registradas em ../0.101.0/VALIDACAO.md, sem certificação integral.
- [validado] Build Windows0.101.0:0 erros/0 avisos; economia57.551 aprovada.
- [pendente] Smoke manual do player; runners gráficos executados no Editor.

Escopo final e atualização de resultados: ../0.101.0/CHECKLIST.md.

## Refino da ficha —0.101.1 /2026-10-10

- [validado] Identidade integrada, navegação horizontal no PC, seleção direta
  no toque, resumo organizado e quatro células de equipamentos consultáveis.
- [validado] Favorito pelo comando oficial, estado mental localizado, retrato
  persistente e preview3D explícito; permissões e retorno preservados.
- [validado] V101 domínio571; V1011 domínio85.664, headless510 e gráfico2.390;
  economia57.551 e compilação C# final aprovados.
- [validado]26 capturas reais incluindo720p–4K,21:9, toque/tablet, EN/pseudo
  ampliados e favorito. Ver ../0.101.1/COMPARACAO.md.
- [validado] Build Windows0.101.1 com0 erros/0 avisos; hash do save pessoal
  inalterado e formato46 preservado.
- [parcial] Suíte histórica134 métodos:122 PASS/12 FAIL. Rodada histórica
  anterior ao último ajuste de rótulos; testes específicos repetidos depois.
  Falhas e limites registrados em ../0.101.1/VALIDACAO.md.
- [pendente] Smoke manual do player, teclado físico, aparelhos Android/iOS,
  revisão humana de traduções e baseline comparativo de desempenho.

Checklist detalhado: ../0.101.1/CHECKLIST.md. Sem aprovação integral do projeto.

## REMAKE11 — v0.102.0

- [validado] HUD integrado; ordens diretas, paletas rápidas não modais e formação oficial.
- [validado] Domínio265; sequência de ordens e replay iguais ao controlador no mesmo tick.
- [validado] Movimento/ataque simultâneos com ordens em toque simulado e liberação do ataque.
- [parcial] Capturas/idiomas, sequência animada, consultas e personalização.
- [validado] Build Windows0 erros/0 avisos; economia/golden57.551 verificações e hash do save pessoal preservado.
- [parcial] Suíte137 entradas executada + retake:125 PASS/12 FAIL; sem aprovação integral.
- [pendente] Baseline de performance, dispositivos, smoke humano e soak longo.

Estado corrente: ../0.102.0/CHECKLIST.md. Nenhuma aprovação integral implícita.

## Refinamento REMAKE11 — v0.102.1

- [validado] Implementação integrada: comandos visuais estáveis, consulta rápida não modal, encerramento compacto e relatório separado por desenvolvimento/condição.
- [validado] Compilação gerenciada; captura inicial e pureza das consultas/encerramento/recibo em fixture isolada.
- [validado] Retakes PC/toque passaram, domínio289 e economia/golden57.551; save pessoal com hash idêntico.
- [parcial] 137 métodos executados; doze falhas também constavam em 0.102.0. Pureza do recibo falhou em uma tentativa de toque e não repetiu na rodada diagnóstica; causa intermitente pendente.
- [parcial] Backup antigo de relatórios apagado pelo usuário: restauração original não certificada. Novos backups internos verificados preservam apenas o estado ainda disponível.
- [validado] Build Windows final: 0 erros/0 avisos; 125 PASS/12 FAIL dos 137 métodos. Vídeos de 40 frames reais por PC/toque disponíveis. Não há aprovação integral.
- [pendente] Dispositivos, entrada física, baseline de performance e smoke humano.

Estado deste refinamento: ../0.102.1/CHECKLIST.md. Não reutilizar aprovação da versão anterior.

## Armas compartilhadas por família — v0.104.1

- [validado] 43 tipos das seis famílias compatíveis, escala por variante e
  empunhadura/eixo preservados; 14 fallbacks. Main/off-hand sem duplicação.
- [validado] Domínio710, PlayMode55, cinco capturas finais inspecionadas e
  compilação C# sem erros/avisos. Save pessoal e474 arquivos inventariados iguais.
- [parcial] Representantes provisórios, não arte individual. Todas as poses,
  raças/montarias e smoke completo do mundo continuam sujeitos a revisão.
- [pendente] Suíte completa, golden/replays, build0.104.1 e dispositivos,
  dispensados nesta etapa reduzida pelo dono. Não há aprovação integral.

Estado corrente desta alteração: ../0.104.1/CHECKLIST.md e VALIDACAO.md.

## Iluminação e renderização — v0.105.0

- [validado] URP14 existente: profiles persistentes, luz/ambient/névoa/reflexos por câmera, sombras, HDR/MSAA, seleção transparente e lifecycle de previews.
- [validado] Domínio225, PlayMode50, integração28; capturas reais Windows em16:9,21:9 e proporções móveis.
- [validado] Build Windows0 erros/0 avisos; smoke isolado de Base12, três arenas, retorno e resumo real de invocação x10.
- [validado] Save pessoal/backup e474 arquivos protegidos/canônicos inventariados iguais ao baseline atual; economia/golden/replays aprovados nos fluxos executados.
- [parcial] Suíte registrada149 métodos:134 PASS/15 FAIL; dez assinaturas iguais à versão anterior. Sem aprovação integral; falhas e interrupção de disco preservadas.
- [validado] Compressão NTFS sem exclusão poupou ~1,35GiB nos arquivos processados; não equivale a redução líquida do projeto.
- [pendente] Arte/poses/montarias/LOD protegidos, GPU/FPS apresentados, entrada humana, aparelhos Android/iOS e solução das falhas restantes.

Estado: ../0.105.0/CHECKLIST.md e VALIDACAO.md. Descarte manual opcional em ARMAZENAMENTO.md.

## Criaturas e montaria Meshy — v0.106.0

- [validado] Seis pacotes do dono admitidos e nativos integrados, PBR2K/rigs/três LODs; originais e pacotes finais verificados.
- [validado] Factory oficial e oportunidades equinas usam os novos visuais nos tipos compatíveis; lobos comuns/vespas/lobo e javali montados mantêm fallback.
- [validado] Domínio179, GPU113,43 capturas finais, economia/golden57.551 e Gacha505. Build Windows0 erros/0 avisos.
- [validado] Save pessoal/backup e510 arquivos anteriores inventariados iguais ao baseline atual; nenhum caminho protegido editado.
- [parcial] 151 métodos registrados executados:136 PASS/15 FAIL. Ajuste final da palma seguido por subset4/4; não aprovação integral nem repetição completa após esse ajuste.
- [parcial] Fonte tem rig/pose única, não clips. Movimentos, pegada, sela/cavaleiros e transições visuais de LOD sujeitos à revisão artística.
- [pendente] Entrada física,4K na fixture específica, soak/performance do player e dispositivos Android/iOS.

Estado desta integração: ../0.106.0/CHECKLIST.md, VALIDACAO.md e REVIEW.html.
