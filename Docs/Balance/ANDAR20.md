# Andar 20

O cenário novo usa regras v1, separadas dos snapshots anteriores à v0.58.
Todos os mundos têm a mesma premissa: eliminar o guardião, dominando as
fontes de imunidade. A identidade do inimigo é gerada pelo seed do mundo e
persistida. Seu HP/ataque não escalam conforme o equipamento do jogador.

## Preparação

São exigidas três equipes completas e distintas de cinco integrantes vivos,
com energia/consentimento válidos, e Praça/Centro nível 2. A primeira entra;
as demais ficam em reserva. Falhar consome todos os quinze mobilizados.

## Fases e parâmetros

Tabelas em `Assets/Resources/Content/tower-challenges-v1.json`.
HP 4400–5200, ataque 60–72, defesa 62, nível 25. Limite de cinco minutos.
Grupo 2 liberado após 12 segundos ou 15 golpes bloqueados; grupo 3 após
30 segundos ou captura do primeiro selo. Enviar é decisão do Mestre.
Captura sem pressão dura 12 segundos; maioria inimiga reduz o progresso.
Em 60% HP a segunda fonte passa a ser exigida. Em 25% os golpes aceleram.
Lacaios surgem a cada 20 segundos; no máximo nove vivos simultaneamente.

Bênção: padrão de cinco nós em grade 3×3; erro reinicia. Mouse e toque,
arrasto ou toques sequenciais. +65% de dano por 18 segundos, sem atravessar
imunidade. Reutilização após 24 segundos desde o uso anterior. Fraqueza
compatível aumenta dano em 25%. O domínio cronometra as durações; não usa
Time.time da Unity. Golpe bloqueado também não acumula lesão/ponto vital.

As quatro habilidades alteram veneno, alcance elétrico, fogo ou defesa dos
lacaios. Formato/arquetipo e visualSeed variam, mas o modelo exclusivo das
quatro formas ainda depende da entrega artística do responsável.

Selos têm raio de ocupação de 3,8 m. Maioria aliada captura; maioria inimiga
retira 9 pontos percentuais por segundo. Empate não avança. A proteção retorna
quando um selo exigido é completamente retomado. Lacaios têm 135 HP, ataque
19 + 2 × fase e nível 18. Essas constantes, os limiares de fase e a recompensa
do encontro permanecem no arquivo `MissionSimulation.Floor20.cs`; não se
declara que todo o conteúdo foi externalizado nesta versão.

## Recompensas e repetição

Vitória: 110 gemas, 30.000 ouro, 65 materiais, 3 essências e 4 suprimentos
do encontro, mais recompensa normal especial do andar definida pelo catálogo
econômico existente. Limites de armazenamento continuam aplicáveis.
Repetição paga uma Pedra da Regeneração, mantém definição e recompensas;
não gera novamente a pedra de primeira conclusão. Explorações concluídas
também dão uma pedra. Migração de conta antiga já avançada concede estoque
único inicial, sem alterar moedas/heróis/replays antigos.

## Outras barreiras e classificação

Andar 5 passa a ser uma barreira especial: inimigos com 118% do HP e 108%
do ataque anterior nas novas missões v1. Especiais dos demais andares seguem
WorldIdentity: intervalo 5 nos mundos de alta dificuldade e 10 nos normais.
Iniciante/Intermediária classifica o **Mestre/conta** (19/20 concluídos), não
troca a classe individual de um herói.

O golden econômico v056 conserva sua coorte histórica (mortalidade/encontro
v0). Ele comprova a regressão dessa coorte, não a progressão econômica nova.
Não se atualizou golden para esconder diferenças. Medir a campanha v058
inteira e aprovar dificuldade com jogadores ainda é trabalho pendente.

## Medidas

Fixtures: quinze heróis de nível 20, três estrelas, espadas C, 400 HP,
FOR 58, resistência 52; um suporte com Socorro por grupo. Nenhum HP, buff
ou vitória são injetados durante o teste integral.

Execução em `Docs/0.58.0/domain-checks.txt`: 141 verificações passaram.

| Seed | Resultado | Tempo lógico medido | Vivos | Checksum final |
| --- | --- | ---: | ---: | ---: |
| 58001 | Vitória | 63,44932 s | 14 | -1663524182 |
| 58002 | Vitória | 50,09952 s | 15 | -1750683182 |
| 58003 | Vitória | 67,79954 s | 15 | 2014880390 |

O bot envia reservas quando liberadas e completa o padrão quando disponível.
Não é tempo estimado de um humano nem medição de FPS. Os três replays
reproduziram o checksum. Há teste separado de derrota natural sem enviar
reservas ou capturar selos: os quinze morrem e o replay preserva a derrota.
Também há teste de checkpoint no meio da batalha e repetição com mesma
recompensa base, consumo único e sem duplicar pedras de primeira conclusão.

## Limitações de produção

Navegação aberta matemática é determinística; não depende do NavMesh da
apresentação. Não é uma arena final com obstáculos complexos. Arte exclusiva,
balanceamento humano e teste físico Android/iOS permanecem pendentes. Os
testes de toque são TouchSim no Editor, não certificação de aparelho.
