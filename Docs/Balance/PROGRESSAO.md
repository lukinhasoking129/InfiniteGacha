# Progressão de heróis — v0.60.0

## Coorte e preservação

`progressionRulesVersion=1` é instalado nas campanhas reais novas/carregadas.
Não recalcula atributos, classes, nível, EXP ou equipamento já conquistados.
Snapshots e replays antigos continuam com versão zero. Envelope 44 protege
os novos materiais contra gravação por executáveis anteriores. Testes usam
campanhas isoladas, inclusive clones somente-leitura dos arquivos pessoais.

## Curva de referência

Dados em `Assets/Resources/Content/v1/progression.json`. Crescimento base usa
diferenças de parcelas inteiras, distribuídas ao longo dos níveis (sem RNG).
★1: numeradores FOR/INT/VIT/DES = 7/1/6/6, denominador 4.
★2+: 11/0/9/9, denominador 5. A classe escolhida ★3+ acrescenta um ponto
ao eixo de especialização. Tendências preparadas por treino decaem cinco
pontos por nível; a direção mais treinada prevalece.

Fixture ★1 inicia 9/9/9/9 no nível 1; oito subidas reais produzem 23/11/21/21
no nível 9. A fixture forte inicia 7/7/8/8, sobe até 10, avança para ★2 sem
reset e chega a 35/10/32/30 no nível 15 (EXP 0/120). São referências de curva,
não atributos universais de todos os heróis ou bônus gratuitos de migração.
As sete habilidades 7/4/4/4/3/2/1 são uma configuração de teste autorada.
Não foi demonstrado que treino/invocação naturalmente produzem exatamente
essa distribuição em todo herói forte.

Potencial ≥80 em ★2+ com eixo preparado ganha 5–6 nesse eixo; baixa aptidão
ganha no máximo três. EXP usa a tabela existente com custo crescente por
estrela; caps existentes 10/20/.../99, sem reset no avanço.

Síntese divide o ganho anterior de atributos por dois e limita cada um a dois.
EXP residual = uma por estrela do material. Herança/self-development mantém
o critério de relevância existente; nenhuma skill pronta é garantida.

## Rituais e classes

Conversão: herói vivo, fora de todas as equipes, não favorito, sem itens
equipados/carregados. Rende `1 + floor((estrelas-1)/3)` Pedra(s) do Espírito
básica(s), rank fixo D. Anexo conectado obrigatório; duas confirmações na UI.
Pedra Intermediária: Pedra de Avanço Menor + Espírito básica, rank fixo C.
Não entra aleatoriamente nas tabelas comuns de coleta. Consumo atômico.

No avanço ★2→★3, três nomes procedurais partem de armas/prática/afinidades,
habilidades mais desenvolvidas, atributos e histórico de funções. A decisão
fica pendente e não concede bônus de classe até ser tomada. Adiar marca o dia;
a cada três dias há 45% de chance de substituir opções, com RNG local e sem
rerrolar o RNG da campanha. Escolha é persistida; troca de arma/função não
rerrola a classe. Classes existentes não são retroativamente apagadas.

## Campo

Capacidade nova nv.1–10 = 1/1/2/2/3/3/4/4/4/4. Armas/guarda/mobilidade
resolvem por recurso; uma unidade de suprimento por participante, sem EXP.
Máximo quatro. Par inferior não refina; par compatível favorece ambos;
par superior usa a chance existente 42% de acompanhar, podendo falhar.
Skills nv.4+ não refinam sozinhas/com inferiores.

Físico é solo: um suprimento, 120 s, persistência UTC de início/fim. Benefício
só na conclusão. Pesos custam quatro materiais e somam dois de intensidade.
Cada sexto treino físico consecutivo pode reduzir INT em um, respeitando
mínimo um. Enquanto o timer existir, a vaga permanece ocupada mesmo se
o aluno sair da lista de selecionados. Sem EXP e sem proficiência por físico.

Nv.3 libera instrutor (herói nv.10+, recuperado, fora do grupo) e campo de
duelo. Instrutor disponível de nível maior dá +2 intensidade de prática para
★1–2. Consentimento/resultado usam o duelo existente, sem aposta de síntese
no painel novo. Alunos atribuídos/treino físico não recebem cura acelerada
da Sala de Espera no Campo nv.3+. Fora dele, cura de retorno/descanso continua.

## Não certificado

Economia/mortalidade até andar 100 com a curva nova, timer sob mudança maliciosa
do relógio, ritmo de treino em aparelhos e encenação 3D dos duelos/instrutor.
Os golden econômicos antigos não certificam esse novo balanceamento.
