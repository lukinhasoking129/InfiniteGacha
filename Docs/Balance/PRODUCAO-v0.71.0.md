# Tetos de produção — v0.71.0

01/10/2026. Fonte única: `Content/v1/production-limits.json`, esquema 1.
Rank F/E/D/C/B/A/S/Z = 0–7. O teto é limite, **não garantia de resultado**:
a roleta/resultado manual continuam decidindo o item dentro dele; a tentativa
pode falhar e consumir recursos. Uma obra-prima no teto não recebe sufixo +/++.

## Matriz explícita por nível, ofício, modo e dificuldade

Esta tabela aplica-se a cada instalação da lista abaixo. Colunas automáticas
valem para as cinco dificuldades, pois selecionar dificuldade só melhora o
teto no manual. E/N/H = Fácil/Normal/Difícil; I = Inferno; UI = Ultra Inferno.
Trabalhador da tabela possui aptidão 10 e materiais Z (melhor caso).

| Nível | Auto sem | Manual sem E/N/H | Manual sem I | Manual sem UI | Auto com | Manual com E/N | Manual com H/I/UI |
|---|---|---|---|---|---|---|---|
| 1 | F | F | E | **D** | E | E | D |
| 2 | E | E | D | C | D | D | C |
| 3 | E | E | D | C | C | C | B |
| 4 | D | D | C | B | C | C | B |
| 5 | D | D | C | B | B | B | A |
| 6 | C | C | B | A | B | B | A |
| 7 | C | C | B | A | A | A | S |
| 8 | B | B | A | S | A | A | S |
| 9 | B | B | A | S | S | S | Z |
| 10 | A | A | S | Z | S | S | Z |

O teto real é o **mínimo** entre esta tabela, `2 + aptidão/2` (se houver
trabalhador) e rank médio ponderado dos materiais +1. Alquimia utiliza o maior
rank dos dois reagentes; equipamentos ponderam o principal 2:1. Sem trabalhador
não há limite de aptidão, mas aplica-se a coluna sem. Uma pessoa só conta se viva,
presente e atribuída à instalação/ofício correto. Alocação em outra instalação
não dá bônus; farm/exploração também contam como ausência, sem remover a
designação civil. O chefe/assistente disponível mais qualificado determina
a aptidão, mantendo a mecânica existente.

| Instalação | Saída real / ofício | Modos existentes |
|---|---|---|
| Forja (`Smithy`) | armas/armaduras; Ferraria/Artesanato | automático e quatro minijogos manuais |
| Carpintaria | arcos/bestas/cajados; Carpintaria | automático e manual; bolsa é receita automática fixa E, limitada |
| Oficina de Equipamentos | departamentos Ferraria/Carpintaria | automático e manual; usa o nível da Oficina |
| Instalação de Reforço | ascensão de rank; Ferraria no setor Armeiro | automático determinístico, sujeito a melhorias/catalisador; manual indisponível |
| Laboratório de Alquimia | poções/venenos; Herbalismo/alquimista | automático e manual |
| Salão Mágico | poções/venenos; Herbalismo/alquimista | automático e manual; nível do Salão |
| Cafeteria/Cozinha (`Refectory`) | refeições; Cozinha/Desossa | automático/servir; manual indisponível |

Para Cozinha, não inventamos item-rank de prato no save: o rank de orçamento
limita a qualidade efetiva a `1 + 2 × rank`, que altera moral, fadiga e estresse.
O prato continua consumido/servido na hora. Cozinha sem cozinheiro continua
bloqueada no sistema de dormitórios; a cozinha legada pode servir, com teto sem
ofício. Modo manual de cozinha não foi criado só para preencher a tabela.

`Docs/0.71.0/production-ceilings.csv` expande **1.400 combinações** (7 instalações
×10 níveis×2 estados de trabalhador×2 modos×5 dificuldades), com `available`
indicando quais modos podem ser usados. Tests reais de equipamento/alquimia
executam cada combinação aplicável, inclusive perfeição; Reforço testa rejeição
da ascensão acima do teto sem cobrança, e Cozinha testa o orçamento de qualidade.

## Receitas fixas e migração

Arsenal não fabrica: armazena/equipa. Conversão, Salão do Avanço e Alquimia de
pedras usam receitas de identidade fixa (Espírito básico/Avanço D-/Intermediária),
não roleta de rank; suas regras/custos/desbloqueios foram preservados. Pesquisa,
Biblioteca e Sala de Táticas geram conhecimento, não equipamento ranqueado.
Não há fabricação de item na construção de armazenamento.

Itens/poções/bolsas já existentes **não são rebaixados**, nem na carga do save,
troca de equipamento ou manutenção. A ascensão futura de um item antigo também
obedece ao teto; item que já está acima dele pode continuar usado/mantido.
Formato do save permanece 46; nenhum ID persistido ou seed muda.

Preview mostra o teto antes de pagar. Materiais/ligas/modelos/anexos/pesquisa
mantêm os seus efeitos de chance, mas nunca furam o teto. Testes V071DomainChecks
incluem o exemplo Forja nv.1 sem ofício + Ultra Inferno perfeito = D, não D++/Z.
Visual e clareza do preview ainda precisam de captura autorizada.
