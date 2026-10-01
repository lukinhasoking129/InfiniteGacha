# Checklist v0.65.0 — cerimônias de heróis e equipamentos

- [validado] P00 lido; branch própria e tag de segurança anterior preservada.
- [validado] Diagnóstico prévio documenta o que a cerimônia já fazia; áudio de herói já existente não contado como novo.
- [validado] Shader Standard do `Ground` reproduzido como magenta; material URP serializado corrige a causa, sem trocar apenas a cor.
- [validado] Heróis: suspense por raridade, prévia modular existente (incluindo Sylvan), detalhes/retorno e repetição com confirmação.
- [validado] Itens: cerimônia irmã mais curta, rank/nome/ícone real, detalhes/retorno e repetição; eventos de apresentação mapeados a áudio P12.
- [validado] Três repetições consecutivas por fluxo; comum ×10, avançado e premium conservam altar/quantidade/custo. Cancelamento/saldo/confirmar duas vezes não gastam indevidamente.
- [validado] 154 verificações novas de domínio e suíte principal de 505; save anterior conserva recursos/garantia/heróis/inventário.
- [validado] Rodada UI final: 1.633 verificações / 79 PNGs, ★1/★5 e F/S, 1366×768/2520×1080/2340×1080. Candidatos anteriores preservados, não usados como revisão final.
- [validado] Snapshot do item sorteado/RNG igual ao roll direto; apresentar heróis/itens não muda recursos, RNG, pulls ou garantia. Goldens não regenerados.
- [validado] SHA-256 do save pessoal/backup igual antes/depois; schema 46. Nenhum progresso pessoal gravado pelo runner.
- [validado] Regressão: 30 etapas de domínio aprovadas, goldens P02/v0.64 preservados; P21 57.349 verificações.
- [validado] Build Windows v0.65.0: 0 erros/0 avisos, 306.816.527 bytes, 1 min 31,140 s; `Builds/InfiniteGacha-v0.65.0-Windows/InfiniteGacha.exe`.
- [parcial] Layouts PC/21:9/toque simulados no Windows; teste geométrico de controles visíveis (≥48 unidades lógicas) e pares de botões; texto rolável excluído. Não certificam a UI inteira nem dp físico em aparelho.
- [parcial] Sons: cues sintetizados P12, não produção musical/sound design final. Revisão artística do dono permanece separada das verificações técnicas.
- [pendente] Traduções EN novas: revisão humana pendente.
- [não validado em dispositivo] Android/iOS: nenhum aparelho/Mac/conta Apple disponível.

Nenhuma taxa de gacha, regra de gameplay, pacote ou arte protegida alterada.
Save pessoal não utilizado para receber resultados dos testes; schema 46.
Capturas são reais do runner PlayMode; raridades fixadas para revisão visual,
sem alterar taxas do jogo. Não há vídeo gravado: a entrega usa sequências.

## Como testar em 5 passos

1. Abra a campanha existente (não use Novo Jogo) e vá ao Altar → Heróis.
2. Invoque no altar desejado: confira silhueta, revelação, nome/classe/estrelas e Pular tudo.
3. No resultado, use Detalhes, feche a ficha, vire a carta em 3D e escolha Invocar novamente; confira gasto/altar/quantidade e teste Cancelar.
4. Mude para Equipamentos, invoque ×1 ou ×10; confira rank/ícone, abra Detalhes e repita três vezes com saldo.
5. Salve/reabra; confira inventário, saldo e garantia. Veja a comparação do fundo em `REVIEW.html` e os relatórios da suíte.
