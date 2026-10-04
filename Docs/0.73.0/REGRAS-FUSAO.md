# Fusão e reserva geométrica — v0.73.0

## Regra explícita

Uma ligação existe quando os footprints compartilham uma borda com pelo
menos uma célula de contato. Canto/diagonal não é contato. Rotação altera
largura/profundidade antes do teste. São válidas principal–anexo e
anexo–anexo da mesma rede, inclusive cadeia principal–anexo–anexo.
Uma instalação alheia não serve de ponte. Distância curta sem contato não vale.

| Rede | Principal | Peças obrigatórias | Resultado |
| --- | --- | --- | --- |
| Equipamentos | Arsenal (`Forge`, ID legado) | Forja (`Smithy`), Carpintaria, Reforço | Oficina de Equipamentos |
| Magia | Pesquisa Mágica | Alquimia, Biblioteca | Salão Mágico |

Todas as peças da receita devem estar no mesmo componente conectado. Não
precisam todas tocar a principal diretamente. A fusão continua sendo uma
ação explícita; não ocorre ao encostar a última peça. Sua área resultante
(atualmente 3x3) precisa caber, sem colidir com outras construções. Os
requisitos/custos/níveis existentes para construir os anexos não mudaram.

## Auto-colocação

1. Calcula planos temporários para completar cada rede viável já existente.
2. Reserva o footprint do resultado e as peças ainda ausentes, simultaneamente.
3. Instalação alheia não ocupa as reservas; anexo faltante usa sua posição
   planejada e revalida o contato antes da confirmação.
4. Uma principal nova só recebe posição automática que comporte a receita
   inteira e a fusão, preservando reservas das anteriores.
5. Sem posição segura, falha sem gastar recursos/criar ID e orienta expandir
   a base ou reorganizar pelo customizador.

Nível 1 já reserva a expansão futura, mas só permite anexos após upgrade
exigido. Reservas são recomputadas na ação, não por frame, e desaparecem
depois da fusão. Não há campo novo de save nem consumo de RNG.
Principais são processadas na ordem persistida, preservada no reload.

## Compatibilidade e limites

O customizador manual continua sendo escolha do jogador, sem proibição nova
de ocupar área futura. Nenhuma construção existente é movida. Uma base
antiga já bloqueada não ganha uma promessa falsa nem impede todo o catálogo;
o planejador protege as redes que ainda conseguem ser completadas. O dono
pode reorganizar as bloqueadas pelo customizador. Essa política não resolve
retroativamente o bloqueio físico criado em saves anteriores.

As duas receitas reutilizam o catálogo de footprints. Adicionar um terceiro
tipo de fusão ainda exige registrar sua receita no planejador e nas regras;
isso não foi expandido nesta tarefa. Busca exata limitada a até três anexos
ausentes destas receitas. As reservas de várias redes são determinísticas,
mas não otimizam globalmente toda a cidade por permutações de todas as raízes.

A prova desta versão é espacial (área/contato/fusão), não certificação de
alcançabilidade de todas as portas em qualquer layout manual. Circulação de
residentes e NavMesh existentes não foram substituídos; o limite histórico
de portas obstruídas por disposições arbitrárias continua em `Balance/BASE.md`.

Evidência: `automatic-layouts.csv`, `V073DomainChecks` e
`V073PlayModeChecks`. CSV representa posições reais obtidas pelas regras,
não screenshot. Capturas via `Tools/ValidateFusionPlacement.ps1
-IncludeGraphics` somente após liberar testes gráficos.
