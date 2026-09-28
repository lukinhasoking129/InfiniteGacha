# Base — regras v0.59.0

Fonte ajustável: `Assets/Resources/Content/v1/settlement.json` (esquema 1).
IDs antigos conservados. Nenhum ouro passivo pela Praça.

## Progressão

A Praça sobe automaticamente: metade das instalações no nível 2, maioria
estrita nos níveis 3–10. Novas instalações podem atingir Praça+1, até 10,
evitando a dependência circular de só melhorar após melhorar a Praça.
Uma melhoria rende 10 × novo nível XP à Praça e à conta. Melhorias da Oficina
valem quatro módulos e do Salão Mágico três; fusão não duplica XP herdada.
Conta progride mais devagar, pelos limiares 0/200/600/1200/2000/3000/4200/5600/7200/9000.
Seções acessíveis: conta 1, 2, 4; a segunda possui portão selado, sem função de viagem.
Corredores começam na célula 5 e se conectam à plataforma seguinte mesmo
quando a segunda seção abre com Praça nível 2; não dependem do raio máximo.
Portão da Torre mantém nível funcional 1, mas muda visualmente conforme a Praça.

## Moradia

| Nível | Capacidade | Pisos |
| --- | ---: | ---: |
| 1 | 10 | 1 |
| 2 | 20 | 1 |
| 3 | 45 | 2 |
| 4 | 60 | 2 |
| 5 | 80 | 3 |
| 6 | 100 | 3 |
| 7 | 125 | 4 |
| 8 | 150 | 4 |
| 9 | 180 | 5 |
| 10 | 220 | 5 |

Conforto por piso: camas 0–3, sofás 0–3. Cada aumento custa seis materiais.
Remover não devolve recurso. A lotação total é preservada ao personalizar;
superconcentração, ausência de móveis e exclusão de privilégios causam
desconforto diário, estresse/opinião negativos ou esforço de crescimento.
Avaliação ocorre uma vez por dia lógico, sem consumir o RNG da campanha.

Casa de Banho acessível +2 moral; Saguão -3 estresse na avaliação diária no
nível 1. A cada dois níveis adicionais, o benefício aumenta em 1: nível 3
é +3/-4 e nível 10 +6/-7. Só vale a melhor instalação acessível/conectada,
sem somar anexos repetidos. Bases e passo são definidos no JSON.
Cafeteria conectada: qualidade = nível + talento disponível (até +5).
Refeição de carne/pão consome um lote para o piso; moral +4+qualidade,
estresse -3-qualidade, fadiga -5-qualidade. Padeiro em pão/açougueiro em carne
acrescenta +2 à qualidade. Não há consumo se não houver pessoas elegíveis.
Frutas/vegetais básicos são ilimitados; não substituem os recursos de receitas.

## Anexos e pesquisa

Anexo precisa tocar principal nível 2+ ou anexo conectado. Movimento/rotação
simula todos os footprints e valida borda, colisões e conectividade antes
de gravar qualquer posição. Cancelamento mantém todo o grupo.
Oficina absorve Arsenal/Forja/Carpintaria/Reforço e mantém chefes/assistentes
em seus departamentos. Jobs não são removidos por entrar numa expedição.

Pesquisa de Performance 1 libera customizador, Banho/Saguão/Táticas/Memórias;
2 libera Alquimia e Observatório de Rotas. Sem pesquisa, posição é automática.
Construções já existentes não são removidas por faltar pesquisa.
Comida/acesso por piso não exigem esse desbloqueio, mas ofício de cozinheiro
exige Oficina. Pesquisadores seguem a exceção anterior necessária à progressão.

## Limites

Interiores/pisos de dormitório são gestão funcional, não ambientes 3D visitáveis.
Mobiliário é customização de tipo/qualidade; posições individuais não são editáveis.
Saguão abre replays existentes; encenação coletiva dos moradores não foi produzida.
Validação espacial verifica footprints, limites, colisões e conectividade de
anexos; não prova a alcançabilidade de todas as portas em qualquer disposição.
Se uma passagem for obstruída, o conjunto deve ser girado ou reposicionado.
Câmara de Conversão aguarda P05. Estas curvas são decisões iniciais documentadas,
não uma certificação de equilíbrio por jogadores. Simulação econômica histórica
não cobre integralmente custos/conforto/recompensas da nova coorte de base.
