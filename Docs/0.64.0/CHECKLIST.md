# Checklist v0.64.0 — títulos permanentes

- [validado] Todos os 30 desbloqueios aplicam sem equipar; sem slots por estrela.
- [validado] Efeitos por categoria/situação; ordem estável e duplicatas sem acúmulo extra.
- [validado] Migração v1→v2 sem subir formato 46; recursos/progresso/replays preservados.
- [validado] Cópia isolada do save anterior salva/recarregada; original não modificado.
- [validado] Golden permanente dos andares 1/5/10 e replays antigos/permanentes coincidem com suas gravações.
- [validado] Bônus gerais calibrados em dados; CSV antes/depois com premissas explícitas.
- [pendente] Repetição final dos 30 efeitos + 15 despertares e goldens após revisão.
- [pendente] Capturas e teste de UI da aba em PT-BR/EN/pseudo; ponteiros mouse/toque.
- [pendente] Suíte de domínio histórica e P21 nesta revisão final.
- [pendente] Build Windows nesta revisão final.
- [parcial] Economia longitudinal com veteranos totalmente desbloqueados: amostra localizada, não curva certificada 1–100.
- [parcial] Suíte gráfica integral: não repetida após tela azul; nenhuma aprovação herdada declarada como nova.
- [pendente] Traduções novas EN: revisão humana pendente.
- [não validado em dispositivo] Android/iOS; sem aparelho Android, Mac ou conta Apple disponíveis.

Proteção: branch `feat/titulos-passivos-permanentes`, tag
`checkpoint/permanent-feats-before-20260930`. Nenhuma pasta de arte protegida,
Blender, dependência, taxa de invocação ou checkpoint histórico modificado.

## Como testar em 5 passos

1. Abra a campanha existente (não inicie Novo Jogo); confira recursos e heróis.
2. Abra Heróis → detalhes → Feitos; desbloqueados mostram “ATIVO PERMANENTEMENTE”.
3. Confira progresso/bloqueados, gatilhos e ausência de equipar/desequipar.
4. Entre em uma nova missão: bônus específicos só valem contra os alvos/situações correspondentes.
5. Salve/reabra e assista a um replay antigo: desbloqueios continuam e o replay mantém seu resultado.
