# Lacunas e decisões em aberto do documento de mecânicas

Auditoria de 24/09/2026 sobre `Docs/Source/Mecanicas_a_gerar.docx` (SHA256 `2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D`). Os códigos `Pnnn` são posições de parágrafo no XML do DOCX, não páginas. As propostas abaixo **não são regras aprovadas** nem autorização para modificar gameplay. Cada DL também foi lançado em `Docs/Decisions.md`.

## Contradições e revisões sobrepostas

| ID | Trechos | Problema | Decisão padrão proposta — aguardando aprovação do dono |
|---|---|---|---|
| DL-01 | P011, P188–P197 | O Centro da Cidade primeiro substitui o Núcleo; depois a Praça substitui o Centro. Não se define migração de nível, posição ou salvamento. | Tratar Praça como revisão mais recente; manter ID legado de Centro apenas para migração não destrutiva e separar nível da Sala de Espera. |
| DL-02 | P018–P021, P189–P190, P203 | Níveis de instalações, EXP da Praça, maioria necessária e segundo andar são citados sem tabela de custo ou precedência. | Praça progride quando metade das instalações elegíveis atinge o nível-alvo; não rebaixar instalações/saves antigos; especificar arredondamento para cima. |
| DL-03 | P151, P186 | Pesquisa de Performance melhora eficiência; depois a pesquisa de instalações passa a desbloquear edifícios/customizador **em vez** de eficiência. | Considerar P186 revisão da trilha Performance, migrando pontos antigos para crédito equivalente; nenhuma perda de pesquisa. |
| DL-04 | P002, P097, P149, P181–P183 | Treino sem EXP é pago e coletivo; depois físico passa a ser solo e temporizado, enquanto pares ajudam skills. | Manter treino de atributos físico solo e temporizado; treino de habilidades em grupo até quatro; ambos custam recursos e nunca EXP direta. |
| DL-05 | P039–P041, P055, P215 | “Morrer morreu” e morte por sangramento coexistem com dungeon diária sem morte definitiva. | Definir dungeon diária como exceção explícita de resgate sem prêmio total; Torre/exploração seguem morte permanente. |
| DL-06 | P088, P103, P130, P233–P242 | Replays iguais e com recompensa conflitam com chefes rejogáveis somente mediante Pedra da Regeneração; Saguão mostra replays sem pedra. | Separar assistir gravação (livre no Saguão) de jogar novamente; chefe exige pedra, andar comum não. Preservar gravações antigas. |
| DL-07 | P128, P222–P230 | Dungeon de exploração inicialmente é similar à diária; revisão exige expedição autônoma não vista pelo Mestre, com verba, tempo e foco. | P222–P230 prevalecem para novas expedições; migração mantém conclusões/saques já registrados. |
| DL-08 | P115, P118–P119, P245–P260 | Décimo andar tem duas equipes e estátua; vigésimo depois passa a monstro único por save, três deploys e estátua que remove imunidade. | Tratar 10 e 20 como especiais distintos; no 20, arquétipo universal com seed estável de variante individual. Só implementar após especificação de falha e equipes. |
| DL-09 | P072, P262–P267 | Limite ★1/★2 é claro, mas a receita ★2→★3 altera a pedra já usada e classe automática vira escolha tripla adiável. | Usar Pedra Baixa apenas ★1→★2; Pedra Intermediária para ★2→★3; manter promoção antiga em saves já promovidos sem cobrança retroativa. |
| DL-10 | P029, P165–P169, P218 | Capacidade residencial depende de nível/quantidade; dormitório nível 3 depois passa a 40–50 sem valor exato. | Fixar provisoriamente 45 vagas no nível 3, sem reduzir saves de capacidade maior; solicitar tabela de níveis 1–10 antes de implementar. |
| DL-11 | P118, P150, P233–P246 | “Especial” pode ser cada 10 ou 5 andares, com primeira barreira no 5; não há regra de dificuldade do mundo ou marcação de chefes. | Criar marcação explícita por andar nos dados: 5 primeira barreira, 10 especial, 20 marco; periodicidade 5/10 só como default após estes. |
| DL-12 | P006, P180 | Ranks de materiais fixos por identidade convivem com “Minério de Ferro (D-)” e “Minério de Ferro Puro (A)”; não define se é um material variável ou duas identidades. | Tratar base e variante purificada como materiais distintos, cada um com rank fixo e linhagem compartilhada. |

## Trechos incompletos, imagens e parâmetros ausentes

| ID | Trechos | Lacuna | Decisão padrão proposta — aguardando aprovação do dono |
|---|---|---|---|
| DL-13 | P269 + imagem incorporada | A frase “proteção dos iniciantes onde até o andar 40:” termina em dois-pontos. A imagem privada mostra proteção contra perda definitiva na invasão, mas regressão severa; texto não parametriza perdas. | Até o andar 40 da conta, invasão não causa morte permanente; perdas de nível/atributo/skill ficam pendentes de percentuais aprovados. Não copiar imagem para Assets. |
| DL-14 | P280 + imagem incorporada | “Navio Voador pode ser construído com:” termina em dois-pontos; a imagem lista corpo, motor, núcleo dimensional e planta/motor mágico, sem quantidade, custo ou função precisa. | Registrar os quatro componentes como rascunho de receita, sem preço, progressão ou rede implementados até especificação. |
| DL-15 | P250 + imagem incorporada | “Exemplo de herói:” não informa que propriedades visuais, atributos ou classe da figura são mandatórios. | Tratar somente como referência privada de escala/silhueta; não replicar personagem nem usá-lo como fixture mecânica. |
| DL-16 | P132–P146, P195–P196, P231 | Layout e item mágico dependem de figuras e rótulos duplicados; não há medidas, custo, escala, material ou probabilidades em texto. | Adotar apenas relações topológicas explicitadas (Praça diante do Portão, seções separadas); desenho e item são referência visual, não dados finais. |
| DL-17 | P173, P065–P070, P183 | Benchmarks de atributos/EXP misturam exemplo de ★1 nível 9, “★2 forte equivalente a ★3” e média por ganho; não indicam se são mínimos, médias ou limites. | Usar como fixtures de plausibilidade, não metas rígidas; calibrar distribuição por simulação e aprovar percentis antes de mudar balanceamento. |
| DL-18 | P156–P160, P221, P266–P267 | “Infinitas” classes/skills não define gramática, orçamento de combinações, efeito obrigatório, persistência ou critérios de compatibilidade. | Tratar como geração extensível limitada por regras semânticas testáveis, unicidade e slots; não prometer infinito literal. |
| DL-19 | P268–P280 | Multiplayer/PvP aparece no documento, mas as diretrizes atuais definem jogo offline e não há autoridade, persistência remota, anticheat ou consentimento de rede. | Manter Portão Dimensional/Navio como backlog de design; não criar serviço online nem interação real sem escopo e arquitetura aprovados. |
| DL-20 | P282 | O título de conquista tem exemplo de efeito contra dragões, mas faltam prova do feito, empilhamento, remoção e comportamento em replay. | Registrar feitos como eventos persistidos e efeitos situacionais data-driven; especificar condições antes de codificar. |

## Como resolver

O dono pode aprovar, alterar ou rejeitar cada DL separadamente. Até lá, a matriz usa **CONFLITANTE** quando o código aplica uma regra oposta e **AUSENTE/PARCIAL** quando a regra nova não está demonstrada. Não se deve migrar save, descartar recompensa nem alterar a economia com base apenas nestas propostas.
