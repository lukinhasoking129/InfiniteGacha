# Coerência dos treinos — v0.78.0

04/10/2026. Documento-fonte: `Docs/Source/Mecanicas_a_gerar.docx`,
parágrafos 1–3, 97, 149, 181–183, 220 e 243. Não cria novos focos.

## Inventário e diagnóstico anterior

O enum `TrainingFocus` possui **quatro** valores, não seis ou sete:
Attack/Físico, Defense/Guarda, Agility/Mobilidade e WeaponUse/Armas Equipadas.
Grupo/solo são modalidades; instrutor e duelo não são focos adicionais.
Não existe treino Mental/Foco separado no Campo. Pesquisa Mágica e estudo
na Biblioteca são atividades específicas, descritas abaixo e não convertidas
em um quinto foco neste pedido.

| Tipo/caminho | Efeitos até v0.77.0 | Regra v0.78.0 |
|---|---|---|
| Físico (Attack), caminho antigo imediato | Prepara FOR + `2+i`, VIT + `max(1,i/2)`; pratica arma principal (ou espada inexistente) e escudo; grupo pode evoluir qualquer skill | Mantém exatamente os vieses. Não pratica armas, não desenvolve/evolui/funde skills pelo condicionamento físico |
| Físico, progressão atual | Solo com conclusão após 120 s; FOR + `2+i`, VIT + `1+i/2`; pesos +2 intensidade; não dá skills | Preservado: só preparação física ao concluir, sem arma/refinamento; grupo físico continua recusado sem cobrar |
| Guarda (Defense) | VIT + `2+i`, FOR + `max(1,i/2)`; com escudo na esquerda pratica escudo, senão qualquer arma/espada fictícia; grupo sorteia qualquer skill | Mesmos vieses. Prática somente de escudo **equipado em uma das mãos**; refina guarda, defesa, aparo e bloqueio não mágico. Sem escudo, pode refinar postura defensiva, não inventar um escudo |
| Mobilidade (Agility) | AGI + `2+i`, VIT +1; pratica qualquer arma principal/escudo e grupo pode sortear arma, magia, mental etc. | Mesmos vieses. Zero prática de arma. Refina mobilidade, passos, esquiva, acrobacia, reflexos, deslocamento e furtividade físicos. Não refina proficiência ou feitiço de movimento |
| Armas Equipadas (WeaponUse) | Viés por arma/família; espada emprestada mesmo na base; prática da principal + apenas escudo secundário; grupo evolui qualquer skill | Viés pelas armas reais; prática de ambas as mãos. Só refina disciplina da família equipada e técnica associada. Sem equipamentos: aviso e nenhum gasto. Não aprende arma guardada, não refina magia/Compostura por portar cajado |
| Grupo compatível/superior/inferior | Sorteio em **toda** `hero.abilities`, independente do foco e da arma; mesmos limites de nível/parceiro | Sorteio apenas entre habilidades elegíveis do foco/armas. Mantém chance 48% com parceiro compatível, salto 42% para acompanhar superior e refinamento 78% se acompanhado; sem parceiro adequado, skill nv.4+ não avança. Não muda EXP, custo ou capacidade |
| Instrutor (Campo nv.3+) | Bônus +2 de intensidade para novatos nas sessões imediatas, sem escolha separada de skill | Mesmo bônus, submetido ao currículo do foco; não autoriza refinar família diferente |
| Duelo consentido (Campo nv.3+) | Fadiga, resultado, relações e eventual aposta de Síntese; **não** concede EXP, viés ou skill por treino | Preservado. Síntese tem suas regras próprias, não é treino genérico |

`i` = intensidade existente, limitada a 1–10. Os vieses são preparação para
o **próximo ganho de nível**, não atributos instantâneos. Limite de viés 40,
zero EXP e custo por participante mantidos. Todo sexto foco repetido mantém
o ônus existente: físico INT/foco −1, guarda AGI −1, mobilidade VIT/defesa −1,
armas Vontade −1. Não apagar skills/prática/atributos anteriormente adquiridos.

O Físico temporizado calcula intensidade pelo nível do Campo + pesos; não
recebe o bônus de instrutor/pesquisa das sessões imediatas. Essa distinção
preexistente foi mantida, não uniformizada silenciosamente nesta correção.

### Famílias de arma e atributos preparados

| Equipamento principal (ou esquerda, se principal vazia) | Preparação existente | Proficiência possível |
|---|---|---|
| Espada, curta, longa, katana e demais espadas | FOR + `2+i`, AGI + `max(1,i/3)`; com escudo, VIT + `2+i`, FOR + `max(1,i/2)` | Espada |
| Adaga, arco, besta, arma de fogo, arremesso | AGI + `2+i`, FOR + `max(1,i/3)` | Respectiva família; arco/besta compartilham disparo, não armas de fogo/arremesso |
| Machado, maça/martelo/impacto, lança/haste | FOR + `2+i`, AGI + `max(1,i/3)`; com escudo, VIT + `2+i`, FOR + `max(1,i/2)` | Machado, impacto ou lança/haste conforme taxonomia |
| Cajado | INT + `2+i`, AGI +1 | Cajado; não um feitiço nem uma habilidade de magia por acaso |
| Escudo | VIT + `2+i`, FOR + `max(1,i/2)` | Escudo |
| Nenhum | Nenhuma; prática recusada antes da cobrança | Nenhuma espada emprestada na base |

Usa `EquipmentTaxonomyRules.Family`/`MasteryRepresentative`, sem uma nova
taxonomia. Arma secundária **equipada** recebe prática; arma **guardada** não.
Divisões são inteiras. O viés considera a principal (ou esquerda se vazia);
não soma dois vieses por portar duas armas. Prática em Armas: principal
`2+i`, esquerda diferente `1+i/2`; Guarda: escudo `2+i`, sem arma principal.
O limiar existente de proficiência é 18 e a chance continua crescendo até
70%; possuir a proficiência assimilada impede reaprender a fonte como cópia.
As curvas de atributos no ganho de nível não foram rebalanceadas aqui.

## Elegibilidade e fusões

Currículo em `Assets/Resources/Content/v1/training-effects.json`, schema 1.
IDs/valores do enum e save 46 preservados. Os dados cobrem os quatro focos
e todas as famílias; validador falha o build para referências órfãs/duplicadas.

- Skills compostas: tags mecânicas persistidas são a fonte da disciplina.
- Skills legadas: nome e **todas as origens assimiladas**. Descrição, profissão,
  categoria e texto de flavor não autorizam treino ("escudo reduz mobilidade"
  não transforma escudo em skill de mobilidade).
- Uma skill híbrida só avança se **todos** os fundamentos forem compatíveis.
  Espada+Mobilidade não avança correndo; pode avançar treinando espada.
  Espada+Escudo exige ambos equipados. Mobilidade+Sanidade não avança correndo.
- Habilidades de mana, caça/coleta, mentais ou desconhecidas ficam fora do
  currículo físico/de armas. Precisão genérica exige arma de disparo/arremesso;
  duelo genérico exige arma corpo a corpo, conforme dados.
- A fusão em treino filtra os dois materiais e o resultado, usando a mesma
  disciplina estrita; não assimila uma habilidade alheia ao foco. Fusão fora
  de treino e prática de combate conservam o comportamento anterior.

Não foram adicionadas novas skills nem uma chance nova de despertar esquiva:
Mobilidade prepara atributos e refina skills já aprendidas; Guarda/Armas
continuam com a chance existente de desenvolver proficiência por prática.
Despertares por combate extremo continuam no combate.

## Atividades especializadas, fora do currículo do Campo

Pesquisa Mágica (`MagicResearchRules.TryResearch`) já seleciona entre 3 nomes
pela afinidade, como Telecinese/Fogo/Água/Vento/Terra/Espaço/Suporte/Luz/Sombra;
paga materiais/suprimento e não concede EXP/atributos. Biblioteca seleciona
a primeira skill de mana/categoria mágica, aumenta nv. até 10, reduz custo/
recarga. Sala de Táticas libera ordens/formações da conta, não proficiências.
Condicionamento por dor é autônomo na recuperação, não um botão de treino.
Essas regras não passam pelo sorteio genérico do Campo e foram preservadas.

## Evidência antes/depois

Mesmo conjunto de seeds, skills mistas nv.2, espada+escudo, Campo nv.10,
256 sessões por foco/coorte, 2 candidatos (Físico atual: 1 participante).
CSV: `Docs/0.78.0/training-before-pair.csv` e `training-after-pair.csv`.
O primeiro ensaio `training-before.csv` tinha Campo nv.3, que limita a coorte
legada a 1; preservado como preliminar, **não** usado na comparação.

Até v0.77.0, Mobilidade registrou arma em **512/512** candidatos nas duas
coortes, refinou 71 skills de arma e 26 mentais e realizou 512 fusões fora
do currículo proposto. Relatório final, testes em lote e limitações em
`Docs/0.78.0/TESTES.md`. A tabela posterior abaixo foi preenchida após execução.

Esse ensaio usa skills legadas deliberadamente misturadas para detectar o
bug. Não representa frequência real da população nem taxa de gacha.

| Medida por coorte, 512 candidatos | Antes | Depois |
|---|---:|---:|
| Mobilidade: heróis com prática de arma | 512 | 0 |
| Mobilidade: skills de arma avançadas | 71 | 0 |
| Mobilidade: Compostura avançada | 26 | 0 |
| Mobilidade: skills de mobilidade avançadas | 267 | 379 |
| Mobilidade: fusões automáticas de outra disciplina | 512 | 0 |
| Guarda: skills de arma principal avançadas | 312 | 0 |
| Guarda: Compostura avançada | 28 | 0 |
| Guarda: skills de guarda avançadas | 2 | 379 |
| Armas: skills de arma avançadas | 71 | 379 |
| Armas: Compostura/mobilidade avançadas | 26/267 | 0/0 |

Contagem de nível só de skills sobreviventes, fusões contadas à parte.
As seeds deste fixture são correlacionadas deliberadamente; não estimar a
chance real de 48% a partir dessas contagens. Alterar a população de candidatos
altera qual skill o roll existente escolhe, não a chance configurada.

Metadados de armas de fogo/arremesso, famílias já existentes, também constam
no catálogo composto e nos rótulos PT/EN: sua fusão no treino não deve gerar
uma chave crua nem aplicar bônus ao trocar para espada. Nenhuma arma/skill
nova é adicionada por essa cobertura de tags.

### Referências de implementação

- Inventário: `Assets/Scripts/CampaignRules.cs:75` e `:149`.
- Atributos/prática: `Assets/Scripts/HeroDevelopmentRules.cs:26`, `:80`, `:306`.
- Sorteio coletivo: `Assets/Scripts/NexusTrainingRules.cs:154` e `:176`.
- Físico com prazo/pesos/instrutor: `Assets/Scripts/Progression/TrainingFacilityRules.cs:23`, `:38`, `:51`.
- Currículo e tags: `Assets/Scripts/Progression/TrainingEffectRules.cs:32`.
- Auditoria/lotes: `Assets/Editor/V078TrainingAudit.cs`, `V078DomainChecks.cs`
  e `V078DomainChecks.Edges.cs`; custos/calibração legados: `V060DomainChecks.Training.cs:41`.
