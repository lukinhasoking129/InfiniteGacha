# Auditoria de arma guardada — v0.79.0

57 registros: 56 armas reais e a sentinela `None`. Todos passam pelo teste
real `EquipmentGachaRules.Equip(..., StoredSecondary)`, além do filtro de
disponibilidade. Não confundir um bool consultado com uma tentativa de equipar.

| Caso | Antes | Depois | Critério |
| --- | --- | --- | --- |
| Chakram | bloqueado | permitido | Disco de arremesso compacto |
| Grimório | bloqueado | permitido | Livro portátil; duas mãos são requisito de uso |
| Outros 55 registros | sem mudança | sem mudança | Revisão completa no CSV |
| Total permitido | 12 | 14 | Peças compactas |
| Total bloqueado | 45 | 43 | Inclui None; 42 armas reais |

A planilha textual `PORTABILIDADE.csv` tem um motivo por entrada e o resultado
da tentativa real. Original anterior: commit `d71b006` / checkpoint
`checkpoint-pre-v079-stored-weapons`. Diff do JSON altera **somente dois bools**.

## Critérios de porte

- Não inferir tamanho apenas por handedness ou pelo nome da família.
- Curtas, facas, tomahawk, pistola, funda, varinha, livro e disco compactos
  cabem. Azagaia/zarabatana são as versões compactas já adotadas no catálogo.
- Lâminas de porte normal, hastes longas, arcos/bestas padrão, armas de fogo
  longas, escudos e machados pesados não cabem neste slot de reserva.
- Maça, clava e maça-estrela não são variantes curtas neste catálogo. Mangual
  e martelo meteoro envolvem corrente/corda e contrapesos não definidos como
  compactos: permissão mantida, sem supor tamanho só por poder enrolar a corda.
- Thrown é a família compacta de arremesso atual. O validador rejeita uma
  nova entrada dessa família com canStore=false, impedindo repetir o bug.
  Armas longas que também podem ser arremessadas continuam em sua taxonomia.

## Limites

Sem dimensões físicas parametrizadas no catálogo; esta é uma revisão das
variantes atuais, não um simulador de volume/peso. Não modifica modelos ou
sockets protegidos nem promete corrigir sua arte. A captura comprova o
Chakram no slot do herói, não uma nova malha. Sem nova mecânica/dependência.
O ícone legado do Chakram na lista é genérico; correção de arte registrada
no Backlog. A imagem comprova nome, atribuição e estado EQUIPADO, não o ícone.
