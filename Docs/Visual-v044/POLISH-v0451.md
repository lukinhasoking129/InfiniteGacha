# v0.45.1 — Registro de acabamento

## Proteção e diagnóstico

Checkpoint v0.45.0 SHA256:
`3104F2AEA8EC78FC4A4CDFAEB6B962BC5E8248D8A4397FAFFB69DA5BA9D5C43E`.

Save antes da alteração:
`0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4`.
Backup:
`9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24`.

Validação inicial: compilação, 505 checks de domínio e checks de avatar/seed
passaram. Capturas e vetores da orientação anterior: `Polish/baseline.txt`.
O lado do corte ficava quase perpendicular ao deslocamento durante o golpe.
A correção atua no encaixe/pose visual, não no cálculo de dano ou alcance.

## Evidência visual

`Polish/*-before.png`: capturas preservadas da v0.45.0 antes de editar o modelo.
`Polish/*-after.png`: mesmas seeds, armaduras, enquadramentos e tempos da revisão.
A pose muda intencionalmente para corrigir o machado. Os demais relatórios e
imagens da galeria são regenerados com o kit atual. Os arquivos em
`Refinement/Before` e `Grip/Before-v0442.png` são comparações históricas separadas.

## Escopo do teste novo

- 1.440 poses de empunhadura: duas anatomias × três portes × duas mãos ×
  cinco movimentos × 24 amostras.
- Cabeça da ferramenta saindo pelo lado do indicador/polegar.
- Origem física do cabo coincidente com a palma.
- Corte voltado para a frente em repouso e acompanhando o deslocamento na
  região de impacto; não apenas uma rotação visual de 180°.
- Roupa interna específica sob armadura; sem joelheiras externas sob placas.
- Fechamento dos ciclos de caminhada, corrida e repouso.
- Raiz de navegação imutável durante os ajustes de mãos/pés.

Isso não verifica todas as interseções de malha nem todas as roupas/terrenos.
Fontes, uso e limitações estão nas notas da versão e na checklist principal.

## Resultado final dos testes

Todas as dez etapas do runner passaram: importação/domínio, refinamento,
catálogo, lâminas, acabamento, roupas, integração visual, smoke PlayMode,
build Windows e imagem do executável. 0 erros/0 avisos no build. Não foram
encontrados erros C#, exceções ou erros de shader nos logs dessas etapas.
505 checks de regras; 360 combinações de geometria; 432 de roupas; 576 poses
de lâmina e 1.440 de machado. O menor alinhamento corte/deslocamento observado
nas amostras de impacto foi 0,802 (o teste exige acima de 0,65).

Hashes do save e do backup após todos os testes: idênticos aos registrados
acima. Fontes/cenas/campanha não foram substituídos por outra arquitetura.

Inspeção real incluiu repouso, golpe, mão ampliada, perfil, rosto masculino e
feminino, armadura, cartas e a imagem gerada pelo Windows. Foram corrigidos
os vazamentos de pele nas mangas observados na primeira passagem. Dedos,
ombros, expressões e certas poses ainda são simplificados; não houve aprovação
de qualidade comercial ou de lançamento público.
