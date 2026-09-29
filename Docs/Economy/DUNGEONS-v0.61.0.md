# Economia de dungeons v0.61.0

Dados: `Assets/Resources/Content/v1/dungeons.json`. Regras determinísticas;
nenhuma cerimônia/efeito sorteia recompensas. Save externo 45, coorte dungeon 1.

## Fontes e sumidouros

Diária repetível: quatro gemas totais por dia UTC, compartilhadas entre o
manual e farm automático. A primeira coleta completa pode consumir todo o
limite; repetir continua oferecendo materiais, sem gemas adicionais.
Semanal repetível: vinte gemas totais por semana UTC; duas vezes os depósitos
da diária, materiais de faixa superior. Missão Diária continua distinta.

Farm: um grupo, ciclo de quinze minutos. Cada integrante entrega duas ou três
cargas, mais dez ouro por carga e o multiplicador existente de construção.
Até oito horas de ausência são processadas. A reserva do grupo tem custo de
oportunidade: esses heróis não entram na Torre. Salário/ofício não é removido.

Exploração: uma viagem por dez andares. Até dez mil ouro de carteira por
pessoa; 20–80% da carteira é gasto, saldo devolvido. Materiais comuns, chance
rara de 5% (até +5 pontos por orçamento), 18% de retorno sem descobertas.
Foco em masmorras aumenta descoberta de 12% para 42%; sucesso depende de
nível, carteira e tempo restante após andar entre regiões. Tesouro: 3–12
gemas, ouro, joia, equipamento e Pedra de Advento. Não há promessa de retorno.

## Amostra observada

`v0.61.0/exploration-sample.csv`: 240 seeds, dois heróis por viagem de 30 min,
500 ouro por pessoa, alternando os cinco focos (48 viagens por foco). Na
primeira execução: 70 viagens tiveram pelo menos um retorno vazio, 25 tiveram
um material raro, 43 uma masmorra concluída; 369 gemas e 1.203 unidades de
material no total. São contagens por equipe, não probabilidades por herói.
O CSV deve ser reexecutado após qualquer alteração das regras; não é tempo
humano medido nem previsão certificada de progresso até o andar 100.

Sem exploração, uma semana UTC completa permite até 48 gemas adicionais:
quatro × sete + vinte. Em regime estável, só essas atividades levariam cerca de
21 semanas para 1.000 gemas de um Premium, ignorando todas as demais fontes.
Não é um teto de janela móvel: sete dias que atravessam duas semanas UTC podem
incluir dois créditos semanais, dependendo de quando cada conclusão ocorre.
Não é a previsão global: a Torre, conquistas e contratos continuam existindo.

## Limites e conflito de especificação

O pedido preserva recompensas integrais das repetições da Torre. Assim, não
há escassez global garantida: um andar comum pode ser repetido indefinidamente.
Não foi aplicada redução retroativa ou limite oculto. Tabelas da Torre/gacha
e snapshots históricos permanecem intactos. Resolver esse conflito exige
decisão futura explícita do dono; gate histórico não certifica esta economia.

Adulterar o relógio para a frente pode antecipar rotações em um jogo offline.
Retroceder não reabre créditos; o teto compartilhado evita duplicação por
troca de grupo, reload ou repetição da mesma timestamp. Não alegar anticheat
nem renda sustentável medida por hora real de gameplay nesta entrega.
