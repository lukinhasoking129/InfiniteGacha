# v0.117.0 — GAME-FEEL 02: identidade das armas em movimento

Branch feat/gamefeel-02-weapons. Implementação integrada; aceite global parcial.

## Mudanças

- Amostras passadas da ponta/base da malha equipada, após pose/IK, em lugar do
  arco genérico atacante→vítima. Janela conservadora da animação existente.
- Corte curto/longo, estocada curta e pincelada discreta na cabeça da maça.
- Clarão/fumaça pequenos na boca da pistola; foco discreto de cajado.
- Virote pós-fato somente alinhado ao modelo; nunca colisão/dano/chegada oficial.
- Pool fixo, orçamento/distância, pausa/OFF/redução e limpeza no ciclo existente.
- Amostra: LongSword, Mace, Spear, Crossbow, Pistol, Staff. Sword/ShortSword/Dagger
  compatíveis testados; Bow/Thrown/demais variantes não ampliados automaticamente.

Sem animações novas, eventos de animação, áudio novo, controlador global,
dependências ou mudanças de regras/economia/IA/RNG/save46. Sem editar rig,
materiais, sockets, escala, face do escudo, fio corrigido ou caminhos protegidos.

## Verificação

[validado] Compilação runtime+Editor e rodada nativa4185 novos+505 núcleo.
Simulação/trace/replay ON/OFF iguais nos andares1/2/5/20, fixture46 real isolada,
budget móvel lógico e ciclo dos recursos. Não é certificação em aparelhos.
Preservation/20261021-170020.json:2584 hashes inventariados intactos, saves incluídos.

[parcial] MP4 real21,6s/720p com quatro armas, antes/depois e distância padrão;
reabertura/decodificação verificadas. Vídeo em Video-four-20261021-172845.
Pistola/cajado candidatos foram cortados em83% antes das capturas; não aparecem
como aprovados no vídeo. Besta omitiu o virote fora do eixo, sem homing artificial.
Avaliação artística/referências e ergonomia ainda parciais.
Mãos/pistola com postura Crossbow e lança curta registrados em pedido técnico.
Sem API pública de serial/fase exata; ataque já em curso ou repetido sem transição
observável pode omitir FX. Contato anatômico/material não é informado por HeroHit:
nenhum novo resíduo de superfície foi inventado.

[pendente] Suíte histórica integral/goldens/economia/build, com dependências
removidas que NÃO serão recuperadas. Velocidades/replay visuais/coletivo, áudio,
outras resoluções/aspectos e dispositivos também não certificados.

Evidências, mídia, arquivos e cinco passos em Docs/0.117.0/REVIEW.md, CHECKLIST.md,
DIAGNOSTICO.md, METRICAS.md, REGRESSAO.md, ARQUIVOS.md e REFERENCIAS.md.
Tentativas cortadas mantidas, sem herdarem PASS. Não é declaração de qualidade AAA.
