# Checklist v0.64.0 — títulos permanentes

- [validado] Todos os 30 desbloqueios aplicam sem equipar; sem slots por estrela.
- [validado] Efeitos por categoria/situação; ordem estável e duplicatas sem acúmulo extra.
- [validado] Migração v1→v2 sem subir formato 46; recursos/progresso/replays preservados.
- [validado] Cópia isolada do save anterior salva/recarregada; original não modificado.
- [validado] Golden permanente dos andares 1/5/10 e replays antigos/permanentes coincidem com suas gravações.
- [validado] Bônus gerais calibrados em dados; CSV antes/depois com premissas explícitas.
- [validado] 99 verificações novas; 299 verificações dos 30 feitos + 15 despertares; goldens repetidos após revisão final.
- [validado] 1.707 verificações da aba isolada, 9 capturas PT-BR/EN/pseudo e ponteiros mouse/toque simulado.
- [validado] Suíte principal: 505 verificações; runner completo de domínio: 29 etapas + build aprovados; P21: 57.349 verificações.
- [validado] Dano/velocidade: 0 B gerenciados em 30.000 avaliações após warmup, contador da thread do Editor (não GC/frame do jogo).
- [validado] Build Windows v0.64.0: 0 erros/0 avisos, 306.801.015 bytes, 3 min 37,881 s.
- [parcial] Economia longitudinal com veteranos totalmente desbloqueados: amostra localizada, não curva certificada 1–100.
- [parcial] Suíte gráfica integral: não repetida após tela azul; nenhuma aprovação herdada declarada como nova.
- [pendente] Traduções novas EN: revisão humana pendente.
- [não validado em dispositivo] Android/iOS; sem aparelho Android, Mac ou conta Apple disponíveis.

Proteção: branch `feat/titulos-passivos-permanentes`, tag
`checkpoint/permanent-feats-before-20260930`. Nenhuma pasta de arte protegida,
Blender, dependência, taxa de invocação ou checkpoint histórico modificado.

Provas: `SUITE.md`, `GOLDEN.md`, `domain-checks.txt`,
`v062-domain-checks.txt`, `ui-checks.txt`, `passive-hit-allocations.txt`,
`build-result.txt`, `Captures/Verified/` e `HostChecks/`.
O primeiro candidato de golden e a primeira captura foram preservados,
mas o gate utiliza `permanent-feats-golden-final.json` e a galeria final.
Os rótulos/gatilhos novos têm EN; os nomes anteriores do catálogo não
foram retraduzidos nesta tarefa. A UI completa do jogo não é certificada por
uma captura isolada. Nenhuma certificação de FPS/temperatura foi realizada.

## Como testar em 5 passos

1. Abra a campanha existente (não inicie Novo Jogo); confira recursos e heróis.
2. Abra Heróis → detalhes → Feitos; desbloqueados mostram “ATIVO PERMANENTEMENTE”.
3. Confira progresso/bloqueados, gatilhos e ausência de equipar/desequipar.
4. Entre em uma nova missão: bônus específicos só valem contra os alvos/situações correspondentes.
5. Salve/reabra e assista a um replay antigo: desbloqueios continuam e o replay mantém seu resultado.
