# Amostra de coerência — v0.75.0

Ensaio V075SummonSurvey reutiliza o **SimulationContext e GachaSystem reais do
P21**, com seed injetada, sem UI, pagamento real ou escrita do save pessoal.

| Altar | Novos heróis | Fora da política antes | Incoerências depois | Mudanças estrelas/RNG/garantia |
|---|---:|---:|---:|---:|
| Comum | 10.000 | 8.288 | 0 | 0 |
| Avançado | 10.000 | 8.303 | 0 | 0 |
| Premium | 10.000 | 9.285 | 0 | 0 |

Total: **30.000 heróis novos, 0% incoerências observadas**. Cada um tem um par
da coorte anterior: 60.000 gerações ao todo, sem contar fixtures de borda.
Zero diferenças de soma dos atributos básicos, quantidade de skills, de itens
de entrada e de personagens com HeroRole.Arcanist. Escolas vazadas de um banner
mundano são retiradas por correção; não se adicionam rolls de magia.

“Antes” aplica a política nova, incluindo a ordenação dos quatro atributos.
Esses números **não** significam 82–93% de magos com machado. Exemplo por
exemplo e motivos em examples.csv; regras transparentes em GERACAO.md.

## Desenho do ensaio

- 1.000 seeds por altar, batch de dez. Base 750100 + n×997 + altar×101.
- Metade das contas tem identidade de mundo herdada; metade usa
  WorldIdentityRules.InitializeNew com composição atual. Arcos 0–9.
- Em cada 25º batch a garantia começa em 299; nos demais, n módulo 300.
  Exercita x10 comum e pity, além dos bins de raridade ordinários.
- Pares partem de clones do mesmo save; composição v074 ativa nos dois;
  somente coherentNewContent difere. Cada posição do batch e o estado final
  do RNG/pity são comparados. Não se mudam SummonRarityRules nem tabelas.
- Bins antigos/novos são idênticos em rarity-bins.csv. Como o desenho inclui
  garantias dirigidas e x10, **não usar esses bins como estimativa de taxas
  naturais**. A suíte P21 existente testa as taxas naturais separadamente.
- Na amostra: 6/27/110 papéis nomeados em comum/avançado/premium. Controle
  por perfil e raça em archetype-coverage.csv; todos com zero incoerências.
- Testes de borda: seis perfis × ★1–5; doze papéis nomeados × três mundos;
  afinidade forte incompatível injetada, mago/machado, guarda/cajado,
  civil/ferreiro, vazamento de escola de banner e altar comum sem magia.
- Perturbações deliberadas do pacote confirmam que o auditor reprova arma,
  skill e atributo incompatíveis. Consulta não altera o herói/RNG/save.

## Arquivos de evidência

- summon-coherence.csv: resultados dos pares e invariantes.
- rarity-bins.csv: contagens de estrelas idênticas.
- archetype-coverage.csv: cobertura por estilo e raça.
- examples.csv: antes/depois e motivos de reprovação antiga.
- class-edges.csv e named-edges.csv: classes, armas e skills nos casos de borda.
- domain-result.txt e playmode-result.txt: checks executados.

Este auditor é **de nascimento**. Não deve rodar como veto de todo herói depois
de treino, promoção ou escolhas livres do jogador. Não impede novas armas,
novas habilidades, formações diferentes ou personagens civis em combate.
