# v0.45.0 — Expansão do kit visual

Continua a v0.44.3; nenhuma nova mecânica adicionada.

- Roupas em slots independentes: 12 torsos, 6 inferiores, 3 botas e cinto.
- Proteção leve de couro, média laminada e pesada de placas.
- Lança, machado e martelo autorais em FBX e prefabs com material serializado.
- Animações Thrust, Chop e Smash, suporte da lança com duas mãos e ajuste dos
  pés ao plano de apoio. Painéis inferiores de roupa acompanham as coxas.
- Seleção determinística de peças e descrição coerente com a armadura equipada.
- Laboratório visual com seleção de torso/calças/botas e os novos clips.
- Retratos já salvos permanecem intactos até a próxima promoção de estrela.

Galeria: `Docs/Visual-v044/REVIEW.html`.
Checklist completa do pedido original: `Docs/Visual-v044/CHECKLIST.md`.
Uso, fontes, encaixes e limitações: `Docs/Visual-v044/CONTINUATION-v045.md`.
Lista exata de arquivos criados/modificados: `Docs/Visual-v044/FILE_MANIFEST.csv`
(comparação com o checkpoint v0.44.3, não com o HEAD antigo do Git).

O projeto principal continua Built-in. O teste URP não é migração global.
Os três grupos de armadura e oito famílias de malha não são todos os modelos
possíveis do catálogo de gameplay. Mantidos os fallbacks para conteúdo legado.
Contato no terreno inclinado por pé, simulação física de tecidos, acabamento de
todas as empunhaduras/poses e metas de hardware continuam limitados ou pendentes.
Não declarar esta versão como kit artístico final de lançamento.

Validação final: 505 checks de domínio, 432 combinações de roupa, 360 de
rosto/cabelo/porte, 576 amostras de lâminas, fluxo PlayMode e imagem do
executável. Build Windows com 0 erros/0 avisos. Save/backup preservados por hash.
Relatórios completos e perfil local em `Docs/Visual-v044/`.
