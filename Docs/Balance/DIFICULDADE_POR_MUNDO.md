# P17 — Dificuldade por mundo

Pesos em WorldGenerationRules JSON (não taxas de invocação). São sorteados na
criação e persistidos; não se recalculam ao subir andar ou mudar equipamentos.

| Tier | Peso | Especiais | Vida inimiga | Ataque | Contagem extra | Risco de morte |
| --- | --- | --- | --- | --- | --- | --- |
| Normal | 50 | 10 andares | 100% | 100% | 0 | +0 |
| Clemente | 20 | 10 andares | 88% | 90% | 0 | -5 |
| Difícil | 25 | 5 andares | 118% | 115% | 1 | +5 |
| Calamidade | 5 | 5 andares | 138% | 132% | 2 | +10 |

Multiplicadores são os que já existiam no WorldGenerationRules/TowerRules.
P17 externaliza valores e os lê da identidade para novas contas, sem inventar
uma segunda fórmula de combate. Tier também mantém a introdução guiada:
FTUE não força Normal para um mundo novo sorteado como difícil.

Registros de andar guardam seus próprios multiplicadores e seed. Rejogar ou
reproduzir replay não consulta um sorteio atualizado de dificuldade. Campanhas
legadas mantêm especiais intermediários de 15 e marcos de 10, e cadência de 5
quando seu tier anterior era perigoso. Novas contas seguem a cadência explícita
5/10 do JSON. Marcos de chefe/duas equipes existentes não foram removidos.

Coerência de bioma vem do tema do mundo e atua no primeiro registro do andar.
Condições climáticas, fases, inimigos e mapa continuam pelas regras atuais.
As metas de equilíbrio humano e retenção não foram medidas por este catálogo;
não confundir amostragem de 200 seeds com validação de dificuldade percebida.
