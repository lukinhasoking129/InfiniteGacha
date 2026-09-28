# Simulação de economia e robustez — v0.56.0

## Resultado e alcance

Os relatórios são produzidos pelas regras reais, offline, em `Docs/Economy/v0.56.0/`.
Suíte rápida final: 57.349 verificações em 116,064 s neste host, sem alterar os goldens econômico/de tempo.
Regressão completa: 53 etapas de testes e build Windows, 54/54 aprovadas após aguardar o término do soak.
Windows e APK Android IL2CPP/ARM64 compilados com 0 erros/0 avisos. O APK não foi instalado em aparelho.
Não foram alterados dano, raridades, recompensas, recusas nem condições de avanço.
O objetivo é detectar regressões e expor riscos, não afirmar que o balanceamento está finalizado.
O save pessoal não é utilizado como destino de gravação.

- 18.000 invocações individuais: 6.000 por altar, mais 100 testes x10 e testes explícitos da garantia.
- Seis campanhas com recrutamento pago e liquidação real: seeds 810/811/812, mundo legado e mundo novo.
- Os 100 andares também são simulados independentemente, sem forçar vitória.
- 48 composições determinísticas, armas/funções/formações variadas nos andares 1, 5 e 10.
- 180 mutações de disco, arquivos longos com 1.001 heróis e 20 replays, mais cópia somente leitura do save anterior.
- Transações reais de construção, treino, pesquisa, fabricação, melhoria e manutenção em fixtures financiadas.
- Sessão contínua no executável: ver relatório de sessão abaixo. Uma simulação acelerada não substitui uma hora de execução real.

## Premissas explícitas

| Medição | O que representa | O que não representa |
| --- | --- | --- |
| Invocação | `GachaSystem.Pull`, RNG da fixture, taxas reais no Portal nv.1, contador contínuo | 18.000 compras sustentáveis por uma campanha; custos nas cinco linhas de um altar NÃO devem ser somados cinco vezes |
| EXP | Curva de `HeroBalanceRules`, limites reais de estrelas, XP acumulada desde nv.1 | Tempo humano para obter essa XP; custo exibido no nível máximo não significa que o próximo nível esteja liberado |
| Campanha | Starter real do FTUE, descanso, recrutamento com ouro disponível, equipe por força+resistência, tentativa de avanço | Bot humano inteligente, estratégia de farm, resolução de exigências, produção/consumo completo de toda instalação |
| Tempo até andar N | Soma dos ticks de 0,05 s mais **90 s hipotéticos de preparação por missão** | Cronometragem de pessoas, tempo de animações/loading, gasto de dias offline |
| Varredura 1–100 | Stats iniciais declarados (80 HP, força 10, resistência 8, inteligência 7, agilidade 9), evolução pela API de EXP, armas/armadura da fixture | Campanha que conquistou os recursos/estrelas; geração representativa de todos os heróis reais |
| Equipes | Amostragem de 16 composições por andar, atributos/seed do mapa iguais dentro do andar | Busca exaustiva, prova de ausência de combinação dominante |
| Transações | Débitos efetivos em estoque **injetado e declarado**; inclusive falha de fabricação | Ouro/materiais obtidos jogando, expectativa de lucro de uma campanha |
| Fuzz | Backup válido preservado, restart, migração e reprodução de replays | Recuperar dados que nunca foram salvos ou quando as duas cópias estão destruídas |
| Migração v18 | Fixture moderna marcada como versão 18 para exercitar o caminho de upgrade | Arquivo histórico original de todas as versões intermediárias; não há corpus arquivado completo |

O bot descansa entre tentativas; o avanço de `campaignDay` não é convertido em horas reais.
A preparação não treina os recrutas nem resolve automaticamente exigências sociais. Isso explica parte dos bloqueios observados.
Valores vazios de `time-to-floor.csv` são **não medidos/censurados**, nunca zero minutos.
As contagens de mortos de `floor-sweep.csv` e `teams.csv` são anteriores à liquidação: uma derrota especial pode matar todo o grupo ao retornar.
Recompensas dessas varreduras são **cotações** da regra, não ganhos creditados após derrota.

## Resultados headless medidos

### Invocações (Portal nv.1)

| Altar | ★1 | ★2 | ★3 | ★4 | ★5 total | ★5 pela garantia | Heróis mágicos |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Comum | 4.880 | 927 | 193 | 0 | 0 | 0 | 0 |
| Avançado | 0 | 5.196 | 762 | 21 | 21 | 17 | 83 |
| Premium | 0 | 1.671 | 3.850 | 408 | 71 | 3 | 295 |

As observações naturais excluem os resultados forçados. A maior sequência do contador nos dois altares de gemas foi 299;
a próxima invocação é garantida. Cada amostra de 6.000 começa numa fixture própria e mantém seu contador contínuo;
não se deve interpretar as duas amostras como uma campanha única. A troca entre Avançado/Premium, a não interferência
do Comum e a recarga do serviço são exercitadas separadamente em `pity-transitions.csv`, com 100 seeds.
Foram observadas 99 garantias cruzadas; em um caso, ★5 natural resetou o contador antes da terceira compra.
As 100 recargas preservaram o contador e o Comum não avançou a garantia de gemas.
Todas as contagens naturais ficaram dentro de `max(3, 6σ)` do esperado binomial.
Além da amostra, as tabelas são enumeradas nos 10.000 rolls e níveis de Portal 1–10, verificando soma de 100%.
As taxas não são reestimadas nem alteradas pelo teste.

### Progressão e mortalidade

- As seis campanhas completaram o andar 9 e ficaram bloqueadas no 10: faltam dez participantes **dispostos**,
  pois recrutas de baixo nível exigem preparo/treino. Três campanhas perderam uma pessoa cada; três não perderam ninguém.
- Tempo modelado até o andar 5: 544,10–551,65 s (9,07–9,19 min), **incluindo a hipótese de preparação**.
- Até o andar 9: 958,35–982,85 s (15,97–16,38 min). Até 10/20/50/100: não observado nessa política.
- Varredura independente: 61 vitórias e 39 derrotas; nenhuma missão continuou ativa ao atingir 600 segundos lógicos.
  88 mortes observadas antes da liquidação. Não é uma taxa de mortalidade de jogador.
- Amostragem de equipes: 16/16 vitórias no andar 1, 16/16 no 5 e 0/16 no 10; 45 mortes antes da liquidação no conjunto do andar 10.
  Isso indica inadequação da fixture ★2/nv.10 para o marco, não prova de missão insolúvel.
- Menor tempo de vitória na amostra: 12,65 s no andar 1 e 31,25 s no 5. Várias composições empataram;
  não foi provada uma composição quebrada. Armas, funções, formação, dano e checksum de cada caso estão em `teams.csv`.

O teto ★1 é nv.10 (288 XP acumulada para chegar ao teto nesta curva); ★2 nv.20 (1.522 XP);
★3 nv.30 (4.860 XP); ★4 nv.40 (12.152 XP); ★5 nv.50 (26.440 XP);
★6 nv.60 (52.368 XP); ★7 nv.99 (194.040 XP). A coluna de custo de avanço ★7 fica vazia: não existe ★8.

### Sumidouros exercitados por transações

Resultados de `transactions.csv`, com saldo e estoque injetados na fixture — não representam lucro ou renda do jogador.

| Ação | Quantidade | Débito efetivo |
| --- | ---: | --- |
| Centro da Cidade nv.1→2 | 1 | 16 materiais de construção, 1 gema |
| Novo Dormitório | 1 | 8 materiais de construção, 2 gemas |
| Construção fora dos limites | 1 tentativa rejeitada | Zero |
| Treino | 1 sessão | 1 suprimento; zero EXP |
| Treino sem suprimento | 1 tentativa rejeitada | Zero |
| Pesquisa | 30 pontos comprados | 300 gemas |
| Pesquisa sem gemas | 1 tentativa rejeitada | Zero |
| Fabricação sem Forja | 1 tentativa rejeitada | Zero |
| Fabricação de espada/arco com ligas diferentes | 120 tentativas | 20.000 ouro; 200 unidades de ferro, 100 de madeira, 60 de couro |
| Melhoria de equipamento | 1 | 195 ouro, 3 materiais de construção |
| Manutenção de equipamento | 1 | 271 ouro, 6 materiais de construção |

Das 120 tentativas: 5 falhas totais, 40 itens defeituosos, 71 sucessos e 4 super sucessos.
O teste verifica débito inclusive na falha; não presume que fabricar sempre gera um item.
As ligas e os recursos de cada tentativa estão registrados individualmente no CSV.
As compras de invocação da campanha aparecem no saldo líquido da preparação em `resource-ledger.csv`.
O ledger separa `initial_balance` (patrimônio inicial, não renda), recompensa `ftue_starter`, preparação do tutorial
(Câmara/síntese), preparação regular, entrada e liquidação da missão. Saldo inicial mais deltas reconcilia com o saldo final;
linhas de saldo inicial não devem ser interpretadas como recompensa repetível.
As seis reconciliações numéricas de ouro, gemas e materiais bateram com os saldos finais em `campaigns.csv`.

## Riscos encontrados, prioridade e encaminhamento

| ID | Prioridade | Reprodução/constatação | Estado |
| --- | --- | --- | --- |
| NO_LIVING_HERO_NO_PULL | P0 | Nenhum herói vivo, ouro abaixo da invocação, zero gemas/materiais; não há equipe nem renda passiva do Centro | Registrado. Decidir se perda da campanha é intencional ou se haverá recuperação; não foi criada regra de resgate |
| TEN_HERO_GATE | P1 | Nove sobreviventes não atendem às duas equipes do andar 10 | Registrado. Farm/recrutamento possível se restar grupo utilizável; não é saída garantida para toda condição |
| ALL_TEAMS_REFUSE | P1 | Equipe fora de controle com exigências reais de confiança não satisfeitas | Registrado. Sem prova de saída garantida quando todos recusam e todo saldo acaba |
| LEVEL_CAP_CATALYST | P1 | Herói no teto sem Salão/catalisador/potencial necessário não avança | Registrado. Bot precisa planejar instalações e materiais; não recebeu catalisador grátis |
| DUNGEON_EMPTY_EXIT_GOLD | P1 | Entrar na dungeon diária e sair imediatamente, sem entregar nada, rende **30 ouro** | Exploit reproduzido e registrado, ainda não corrigido nesta versão de diagnóstico |
| CAMPAIGN_BLOCKED_F10 | P1 | Seis bots recrutam tarde e não satisfazem preparo dos novos membros | Gargalo reproduzido. Melhorar política de bot e testar estratégia humana antes de rebalancear |

`softlocks.csv` distingue estado sintético de sequência de comandos realmente executada.
Sem material, mas com um herói utilizável, o andar 1 pode ser iniciado; vencer não é garantido.
Não se pode declarar o jogo livre de softlocks. Nenhum risco foi ocultado por vitória forçada ou saldo infinito na campanha.

## Correções de persistência

1. JSON vazio/sem estrutura de campanha deixou de esconder backup válido.
2. Checksum SHA256 opcional detecta alteração sintaticamente válida dos saves novos.
3. Primeira gravação cria backup; ao recuperar, uma gravação posterior não substitui o backup bom pelo arquivo corrompido.
4. Replays com horários iguais mantêm ordem estável em carregamentos repetidos; seu conteúdo/checksum de combate não muda.
5. Ambas as cópias destruídas ou versão futura: arquivos preservados e escrita bloqueada, sem inventar progresso.

Formato continua 41. JSON legado sem checksum permanece compatível, mas não permite detectar toda alteração plausível de valores.
SHA256 é verificação de corrupção, não proteção contra modificação intencional. Backups recuperam o checkpoint gravado, não transações posteriores.
O fuzz inclui EOF aleatório, arquivo ausente, objeto estranho, bitflip parseável, temporário interrompido, ambas cópias corrompidas, versão futura e migração.
Nos casos recuperáveis, compara todo o JSON normalizado, religa o serviço duas vezes e reproduz os replays recuperados.
Quatorze fixtures longas cobrem as nove categorias de mutação; a coluna `fixture_bytes` mede tamanho do arquivo,
não número de caracteres do JSON. A cópia do save anterior é um caso separado, além das 180 mutações.

## Sessão real de uma hora

**Aprovada** na sessão `Soak-FullRoster-20260927-213511/`: 3.601,622 s reais, 20 ciclos,
60 amostras, 19 checkpoints comparáveis depois do warmup e 34.661 frames renderizados.
O relatório final é `soak-result.json`; `progress.json` é apenas um snapshot intermediário e não decide aprovação.

| Medição real | Resultado | Limite |
| --- | ---: | ---: |
| Maior crescimento gerenciado entre Nexus equivalentes | 7.602.176 bytes (7,25 MiB) | 33.554.432 bytes |
| Maior crescimento nativo entre Nexus equivalentes | 2.664.583 bytes (2,54 MiB) | 134.217.728 bytes |
| Crescimento de GameObjects entre Nexus equivalentes | 0 | 300 |
| Pico de heap gerenciado amostrado, qualquer etapa | 35.110.912 bytes | Informativo, não certificação de aparelho |
| Pico nativo alocado amostrado | 165.675.684 bytes | Informativo |
| Pico nativo reservado amostrado | 282.411.008 bytes | Informativo |
| Pico de GameObjects / materiais / texturas | 16.092 / 744 / 54 | Informativo; ainda é uma carga visual elevada |
| Coletas GC retornadas pelo runtime no fim | 369 em cada contador 0/1/2 | Não somar os três |
| GC/frame | Não medido: contadores indisponíveis | Não aprovado como zero alocações |

O primeiro Nexus comparável ficou aos 368,929 s: heap 23.724.032 bytes, nativo 125.353.446 bytes,
11.164 GameObjects. Valores são picos **amostrados a cada cerca de 60 s**, não máximo de cada frame.
Revisão independente do CSV reproduziu os três crescimentos reportados. Não houve erro registrado nessa sessão.

O piloto em `Soak-20260927-211449/` foi interrompido: janela oculta dava imagem preta e contador do Profiler indisponível.
O segundo piloto, `Soak-Rendered-20260927-213109/`, validou renderização explícita, mas foi interrompido ao detectar
que o limite visual normal exibiria somente 12 residentes, apesar da fixture de 40 heróis.
**Nenhum dos pilotos satisfaz o critério de uma hora; não são sessões aprovadas.** Seus dados permanecem separados.
O runner corrigido usa `GameplayOffscreenCapture` (1920×1080), valida imagem não vazia e conta frames efetivamente renderizados.
O argumento `-performanceP21` habilita o limite existente de até 48 residentes para exercitar a fixture de 40.
Quando o Profiler não expõe GC/frame, usa `GC.GetAllocatedBytesForCurrentThread` após testar suporte;
esse contador não inclui outras threads. `-1` significa contador indisponível.
Neste player Windows Release, **ambos os contadores de bytes alocados ficaram indisponíveis**: GC/frame não foi medido.
Nesse caso, ignore também a coluna `gc_frames`: o zero do acumulador não significa zero quadros com alocação.
Contagens reais de coletas GC (gerações 0/1/2), heap gerenciado, memória nativa e objetos continuam sendo registradas.
Os três contadores de geração não devem ser somados: neste runtime Mono eles retornam a mesma contagem de coleta.
O host é i5-10310U/Intel UHD e executa parte da suíte do Editor em paralelo: esta sessão não é um benchmark de FPS
nas GPUs-alvo, nem certificação térmica. Capturas provam somente a renderização da carga testada.
Benchmarks de FPS/hardware, temperatura e Android/iOS real não foram executados nesta tarefa.
As capturas expõem limitações visuais anteriores: nomes sobrepostos quando muitos residentes se aglomeram e
HUD que não enquadra todos os dez participantes ao mesmo tempo. Não são prova de UI/arte final; nenhum layout foi modificado aqui.

## Limiares e CI local

Arquivo de configuração: `Assets/Resources/Validation/economy-budgets.json`, schema 1.

| Falha impeditiva | Limite atual |
| --- | --- |
| Taxas naturais | Desvio > `max(3, 6σ)`, resultado fora das probabilidades, magia no Comum |
| Garantia/x10 | Contador ≥300 após pull, garantia incorreta, x10 comum sem ★2+ |
| Progressão | Menos que andar 9 nos seis bots; bloqueio em andar não registrado (atualmente apenas 10) |
| Determinismo | Hash de estado/trilha do P02, trace econômico/equipes ou CSV de tempo diferente da baseline |
| Save | Progresso/replay recuperado difere, backup bom sobrescrito, arquivo protegido alterado |
| Transações | Débito incorreto, recurso negativo, fabricação sem instalação, custo em ação rejeitada |
| Tempo de suíte rápida | >300 s de wall clock; gate dependente do host, não tempo de jogo |
| Sessão longa | <3.600 s, erro, <10 checkpoints após warmup, <1.000 frames renderizados |
| Crescimento após warmup de 300 s | Gerenciado >32 MiB; nativo >128 MiB; GameObjects >300, comparando o mesmo Nexus após GC |

Esses limites iniciais são configuráveis, não valores certificados de celular. Limites de crescimento não comprovam ausência absoluta de vazamentos.
Cada build exige `result.json` aprovado para o hash exato das regras/dados/testes.
O gate rápido não afirma que o soak passou: CI prolongado precisa usar `-Soak` e verificar seu `soak-result.json`.
Não há pacotes novos nem execução de código gerado em runtime.

### Como testar em cinco passos

1. Rode `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ValidateEconomy.ps1` (suíte headless, CSVs e hash).
2. Leia `campaigns.csv`, `time-to-floor.csv` e `softlocks.csv`; valores não alcançados ficam vazios/censurados.
3. Rode `Tools/ValidateEconomy.ps1 -FullSuite -Build` para toda a regressão e build Windows.
4. Rode `Tools/ValidateEconomy.ps1 -Soak` e espere uma hora real; falhas produzem exit code não zero e relatório. Não abra save pessoal com flags de teste.
5. Compare `result.json`, `soak-result.json` e as baselines imutáveis em `Docs/0.56.0/`; não atualize golden para esconder regressão.

## Pendências honestas

- Campanha 1–100 com política adaptativa de farm, crafting, treino, exigências e promoções completas.
- Busca de equipes mais ampla, múltiplos mapas/seeds e corpus de saves históricos originais de todas as versões.
- Economia completa de presentes, cozinha/alquimia, invasões/semanais ainda não existentes, produção offline e farming humano.
- Recuperação de ambas as cópias destruídas é impossível sem outro checkpoint externo.
- Dispositivos móveis: Android [não validado em dispositivo]; iOS [não validado em dispositivo], sem Mac/conta Apple.

Revisão numérica dos CSVs separa entradas/hipóteses de saídas, usa os valores subjacentes e evita somar custos repetidos por raridade.
