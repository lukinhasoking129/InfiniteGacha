# Checklist — v0.74.0

- [validado] Segurança em `checkpoint-pre-v074-compositional-depth`/779dda4,
  branch `feat/compositional-depth`; baseline 505 e P02 antes da edição.
- [validado] Inventário de bancos literais, JSON e pontos de seleção,
  classificação semântica e tabela de tetos em LEVANTAMENTO.
- [validado] Nomes por fonética de oito raças; busca de unicidade no roster;
  personalidade por camadas e chaves PT-BR/EN, preservando papéis autorais.
- [validado] Mundos, locais, facções, panteões e chefes novos por composição,
  sem alterar o tier/forma/atributos ou renomear identidades persistidas.
- [validado] Fusões novas por tags/grupos, forma/cadência/intensidade,
  efeito persistido/testável, fontes consumidas e oposição/profundidade.
- [validado] Relíquias simbólicas, círculo social e nome/memória de equipamento
  por camadas; material/modelo/rank/efeito existente preservados.
- [validado] Evento componível somente em apresentação, com núcleo P17 e
  RNG/log/replay invariantes. Mesma mensagem/contexto tem a mesma projeção.
- [validado] Ensaio de 5.000 saídas por sistema e stress de um mesmo par;
  colisão global/local e equivalência mecânica publicadas separadamente.
- [validado] Comparação de 3.000 pulls: zero mudança de raridade, atributos,
  custos e estado do RNG. Não é novo balanceamento de gacha.
- [validado] Save schema 46, conteúdo anterior e replays antigos preservados.
  Vinte replays comparados com regras do checkpoint v073 dão mesmos hashes.
- [parcial] Vinte replays pessoais já divergiam dos checksums gravados na
  versão anterior; o defeito não foi corrigido fora do escopo. Ver TESTES.
- [parcial] Aparência: kit já componível medido/reutilizado, sem arte nova;
  descrição fina de cor racial aguarda API do responsável de gráficos.
- [parcial] Aceite visual/perceptual e balanceamento humano das novas fusões.
  Categorias e roteiros autorais permanecem finitos por coerência.
- [validado] 47 métodos de regressão headless; baseline 505, V074 domínio
  1.704, PlayMode 51, P21 57.552. Goldens históricos idênticos; ver TESTES.
- [parcial] Build Windows gerado com 0 erros e 2 avisos de SkyManager por
  `-nographics`. Gate de zero avisos reprovado, não silenciado/relaxado.
- [pendente] Capturas/truncamento/PT-EN e FPS: gráficos suspensos pelo dono.
- [pendente] Android/iOS [não validado em dispositivo]. Nenhum pacote novo.
- [parcial] 175 chaves EN geradas por IA: revisão humana pendente em
  `Docs/Localization/Composition-v074-REVIEW.csv`.

## Como testar em cinco passos

1. Numa campanha de teste nova, invoque nos altares e inspecione nomes/perfis;
   repetir a seed no Editor deve reproduzir mundo e identidade.
2. Treine fundamentos compatíveis num herói novo; confira substituição por
   uma técnica composta e requisitos/bônus; tente opostos para ver recusa.
3. Fabrique/invoque equipamento, reabra o save e confirme nome/rank/bônus;
   relíquias e grupos mantêm suas identidades por seed.
4. Abra uma cópia de campanha anterior: nada é renomeado/resetado; novos
   pulls usam composição. Heróis antigos conservam sua coorte de fusão.
5. Rode `Tools/ValidateComposition.ps1 -FullSuite`; consulte CSVs e limitações.
   Verificação gráfica manual fica para quando você liberar os gráficos.
