# Títulos permanentes — balanceamento v0.64.0

## Modelo

Todos os desbloqueios conhecidos no catálogo se aplicam ao criar a unidade
da missão, inclusive feitos de conta. Não há slots, seleção, custo ou limite
por estrela. Um gatilho específico continua obrigatório: Assassino de Dragões
dá +25% contra Draconid, não contra qualquer inimigo; Cavaleiro de Campanha
dá velocidade somente montado, inclusive ao montar/desmontar durante a missão.
Social aplica ao retornar da missão.

IDs e progresso são preservados. Cada ID aplica uma vez, em ordem do catálogo,
independentemente da ordem/duplicação do save. Ataque/defesa/foco somam; moral
limita em 100; porcentagens de categorias compatíveis multiplicam e arredondam
após cada aplicação. Por exemplo, Goblins +12% junto de Draconid +25% leva
potência 100 a 140. Não se deve somar bônus de categorias de alvos incompatíveis.

## Medição e ajuste

CSV `../0.64.0/title-balance-unscaled.csv` conserva a primeira medição;
`../0.64.0/title-balance.csv` usa as intensidades reduzidas. Regras reais,
seeds 64301/64305/64310, 600 ticks de 0,05 s no máximo. Cinco heróis ★2/nv.15,
dez no andar 10; atributos FOR35/RES32/INT10/AGI30, HP140, função Vanguarda.
Os 30 desbloqueios são **injetados**: é um cenário extremo declarado, não
uma distribuição de feitos conquistados na progressão normal. Comparações
entre sem feitos, seleção antiga (apenas Caçador de Goblins) e todos ativos.

| Atributo inicial na unidade | Sem feitos / seleção antiga | Todos, sem redução | Todos, após redução |
| --- | ---: | ---: | ---: |
| Ataque | 40 | 47 | 43 |
| Defesa | 32 | 39 | 35 |
| Foco | 10 | 18 | 13 |

Os nove bônus gerais antigos totalizavam +7 ataque, +7 defesa e +8 foco;
passam a +3/+3/+3. Isso reduz especialmente o aumento de 80% do foco.
Os IDs reduzidos são `elimination_veteran`, `survival_veteran`,
`defense_veteran`, `scouting_veteran`, `boss_veteran`, `five_clears`,
`ten_clears`, `near_death` e `critical_striker`. O modelo
continua permanente. Todos os bônus específicos, energia, moral, social e
os 15 despertares conservam as intensidades; estes seguem condicionais.

A amostra após redução mantém vitória no andar 5 nos três modos. No andar
10, o HP total após o trecho é 767 no legado e 982 com todos os desbloqueios.
Esse ganho inclui energia/moral/velocidade e trajetórias/quantidade de inimigos
alcançados, não é uma estimativa isolada de defesa nem taxa de vitória.
Andares 1 e 10 ainda estão ativos no fim da janela; o runner não resolve
escolhas de rota. O CSV mede o trecho, **não conclusão dos três andares**.

## P21 e limites

A suíte econômica P21 usa fixtures históricas sem feitos (`featRulesVersion=0`)
para preservar os goldens de economia/tempo já publicados. Sua aprovação não
certifica o equilíbrio de veteranos com todos os títulos. A nova coorte acima
e golden permanente complementam essa lacuna. Não foram alterados EXP,
custos, recompensas, raridades nem probabilidades de despertar.

Riscos: combinações com habilidades de nível alto, outras raças/funções,
montarias e 100 andares exigem amostragem longitudinal/playtest adicional.
Veteranos ficarem mais fortes é parte do pedido, não motivo para reintroduzir
slots. Não há certificação de balanceamento final ou desempenho em aparelhos.

## Reprodução

`Tools/ValidatePermanentFeats.ps1` executa domínio, goldens e P21 com guarda
de RAM. `-IncludeUI` captura a aba isolada; `-BuildWindows` também compila.
O runner falha no primeiro erro, sem repetição automática. O golden novo em
`Docs/0.64.0/permanent-feats-golden-final.json` não é sobrescrito automaticamente;
o primeiro candidato permanece em `permanent-feats-golden.json` para histórico.
