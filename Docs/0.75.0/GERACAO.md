# Coerência da invocação — v0.75.0

## Auditoria da ordem anterior

1. `GachaSystem.Pull`: sorteia estrelas com SummonRarityRules, garantia e altar.
2. `ProceduralHeroGenerator.Generate`: sorteia gênero, estilo interno (HeroRole),
   ocupação, atributos, potencial e traços. A raridade não é sorteada novamente.
3. `HeroIdentityRules.InitializeGenerated`: cria habilidades, aptidões,
   afinidades e **já cunhava a classe**. Nesse momento não existia escola mágica,
   condição civil final nem equipamento de entrada. Uma afinidade secundária
   aleatória podia determinar uma classe incompatível com o estilo.
4. Depois vinha a escola mágica e o sorteio de especialista civil. A classe
   não era atualizada. Assim um ferreiro civil ainda podia constar como Novato.
5. O banner podia substituir estilo/classe/atributos/ocupação, mas conservava
   habilidades, escola, função sugerida e afinidades da pessoa anterior.
6. `GrantStartingEquipment` escolhia arma pelo HeroRole, não pela classe já
   cunhada. Exemplo observado: classe de Impacto, esgrima, espada longa.
7. Níveis iniciais das habilidades eram rolados e o resultado revelado sem
   uma finalização unificada. Suporte não mágico também recebia cajado.

Fontes: GachaSystem, ProceduralHeroGenerator, HeroIdentityRules,
HeroClassRules, HeroSkillRules, SummonBannerRules, WorldNamedHeroRules e
EquipmentGachaRules. Todos foram inspecionados antes da alteração.

## Ordem nova

As rolagens históricas acima continuam consumindo exatamente os mesmos
números, inclusive as escolhas antigas do equipamento. Isso preserva os
resultados de raridade dos pulls seguintes, não apenas suas porcentagens.
Depois da resolução do banner e raça, a etapa **Prepare** fecha o arquétipo:

`estrelas/altar → pessoa e banner → arquétipo de classe → família/atributos
→ habilidades compatíveis → equipamento → níveis das habilidades
→ texto/signatura final da classe → revelação/carta`.

O arquétipo precede o item; o texto final da classe é cunhado ao final porque
também incorpora a técnica mais desenvolvida. Classe não é a função tática:
um espadachim pode assumir outras funções depois. A função inicial sugerida
é recalculada se o banner tiver mudado o estilo. Não há bloqueio de trocar
equipamento, treinar novas armas ou atribuir outra função depois da invocação.

## Política por perfil

Dados versionados: `Assets/Resources/Content/v1/summon-coherence.json`.
Famílias vêm de **EquipmentTaxonomyRules**, não de uma nova taxonomia.
Os nomes de classes continuam usando o catálogo HeroClassRules/P18.

| Perfil de classe inicial | Famílias de arma de entrada | Proteção de entrada | Prioridade dos atributos básicos |
|---|---|---|---|
| Assalto / espadachim, machado, haste ou impacto | Espada, machado, haste, impacto | Placas | FOR ≥ RES ≥ AGI ≥ INT |
| Guarda / defensor de lâmina, haste ou impacto | Espada, haste, impacto | Placas | RES ≥ FOR ≥ AGI ≥ INT |
| Duelo / espadachim ou adaga | Espada, adaga | Couro | AGI ≥ FOR ≥ RES ≥ INT |
| Distância / arqueiro ou besteiro | Arco, besta | Couro | AGI ≥ INT ≥ FOR ≥ RES |
| Arcano / mago da escola sorteada | Cajado (família inclui varinha/grimório) | Tecido | INT ≥ AGI ≥ RES ≥ FOR |
| Apoio / socorrista não mágico | Adaga, impacto leve (maça) | Tecido | INT ≥ RES ≥ AGI ≥ FOR |

Essa ordenação é uma **política de geração**, não uma obrigação para todo
personagem treinado. Apenas permuta os quatro valores básicos que já foram
sorteados: mantém soma, potencial, saúde máxima, estrelas, traços e orçamento.
Os campos antigos ataque/defesa/foco acompanham a mudança conservando seus
offsets. Heróis civis mantêm seus valores; classe civil usa a ocupação final,
e suas aptidões de trabalho não viram habilidades de combate.

★1–2 combatentes continuam Novato/Aprendiz. ★1 não possui item de entrada;
a espada enferrujada continua empréstimo exclusivamente da missão. ★2/★3
mantêm chance de equipamento de 30%/62%; ★4–5 mantêm arma garantida e chance
de proteção de 72%. Ranks, quantidade de itens e suas rolagens não mudaram.

Um mago não recebe machado/espada pesada nem esgrima; uma guarda não recebe
cajado. Suporte comum não é automaticamente mágico. Escolas e chance de magia
continuam as do gerador: comum 0%, avançado 1,5%, premium 5%, antes de banners.
Não se cria um mago para reparar um resultado mundano. Quando um banner
mundano substitui um roll arcano, a escola antiga deixa de vazar nesse herói.

## Habilidades e papéis nomeados

Mantêm-se quantidade, nível e roll ativa/passiva. A identidade de cada slot é
reconstruída com as funções existentes de HeroSkillRules: técnica ativa do
estilo ou domínio da família, conhecimento, mentalidade da ocupação e
potencial do estilo. Magia usa a escola já sorteada. Recursos, cooldown e
efeitos existentes continuam ligados às mesmas regras, sem uma habilidade
nova meramente descritiva ou aumento da chance de habilidade pronta.

Os doze papéis autorais preservam nome resolvido, história e classe de
assinatura. Os dados estreitam suas famílias quando necessário: `glassblade`
e `crownless` são espadachins, não combatentes de adaga. Isso é distinto de
selecionar um membro pela função Atacante. Casos forçados cobrem os doze
papéis em três mundos; somente papéis até ★5 aparecem nos altares atuais.

## Persistência e determinismo

`summonCoherenceVersion=1` e `summonArchetypeWeapon` são registrados somente
no nascimento novo. Campos ausentes de saves antigos são zero; Upgrade não
instala a coorte nem recalcula classes, habilidades, atributos ou itens.
O formato de save permanece 46. Gerador direto pode optar por `coherent:true`;
o GachaSystem de produção usa `coherentNewContent=true` por padrão.

O P21 histórico permanece explicitamente sem a coorte, para comparar seus
goldens originais. O ensaio V075 usa o serviço real do P21 em pares com/sem
correção, identificando as coortes. Nenhum golden antigo é substituído.
Prepare utiliza somente um canal DeterministicRandom local, sem Unity.Random,
relógio, cerimônia, linguagem, câmera ou RNG da campanha.

## Escopo dos números

Os CSVs medem conformidade com esta política de **nascimento**, não prometem
que qualquer combinação posterior escolhida pelo jogador será adequada.
O “antes” inclui violação da nova ordem preferencial de atributos; não é
correto interpretar todos esses casos como magos portando machados.
O validador de pacote também detecta classe, skill e referência de equipamento.
Não mede balanceamento de campanha, aparência nem qualidade percebida.
