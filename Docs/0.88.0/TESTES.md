# Testes e limites — v0.88.0

## Resultado final

- V088DomainChecks: **PASS 2.076** — 56 armas, 22 armaduras, 11 famílias por categoria, ciclo/retorno a Todos, todas as associações, nomes PT-BR/EN/pseudo, IDs e ausência de mutação do save/RNG.
- V088PlayModeChecks.RunHeadlessBatch: **PASS 148**, incluindo a fonte final após o acréscimo da captura intermediária.
- V088PlayModeChecks.RunBatch: **PASS 323** — botões reais, raycast da área visível, mouse/toque simulado, reset de categoria, detalhes e 16 capturas reais.
- **82 métodos headless aprovados**; 84 métodos de validação distintos com último resultado aprovado (incluem captura nova e build), 88 execuções totais. Ver REGRESSAO.md / regression-final.json.
- GachaDomainChecks: **505 checks** principais aprovados antes e depois.
- V079DomainChecks: **PASS 392** — todas as 57 entradas no slot guardado, mensagens/recusas/porte/ownership/migração. V079 PlayMode sem GPU também aprovado.
- P02 golden: **5 andares/replays, 10 entradas, 188 golpes**, idênticos à baseline.
- P21: **PASS 57.552**, hash determinístico `E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`, igual à v0.87.0. Fonte atual `69ACE64666BB13AD59C06F8D2E89A5C44704C060205499F0042BE96A89CE2664`. A fonte mudou por UI/versão/textos; o estado simulado não mudou.
- Windows x64: **Succeeded, 0 erros / 0 avisos no BuildReport**, 307.174.639 bytes. Build em `Builds/InfiniteGacha-v0.88.0-Windows/InfiniteGacha.exe`. Nenhum runtime foi modificado após esse build.
- Save/backup pessoais e baseline P02: SHA256 preservados, conforme PRESERVACAO.md. Formato 46, sem migrar/resetar dados por um filtro não persistido.
- Nenhum pacote, shader, malha ou caminho gráfico protegido alterado.

## Aceite específico

| Pedido | Evidência |
|---|---|
| Ciclo de famílias, não 56 armas | V088 domínio + 11 capturas, uma para cada família de arma |
| Espada inclui todos os modelos | 16 membros em FAMILIAS.csv; Katana/curta/Wakizashi na lista real; Sword/SwordVariants nas capturas |
| Armaduras auditadas | 22 modelos / 11 ArmorFamily; todos testados; captura ArmorLeather |
| Categoria e reset preservados | V088 PlayMode troca categorias com seleção não-zero, confere conjuntos e Todos |
| Tipo específico preservado | Lista mostra Jian/Katana/Khopesh/Kopis; detalhes mostram Espada curta, tipo, atributos e condição |
| Mensagem de arma guardada intacta | V079 392 + PlayMode sem GPU, sem alteração em EquipmentGachaRules ou equipment-taxonomy.json |

## Capturas

16 PNGs em Captures/: todas as famílias de arma em 1920×1080, uma posição
intermediária da lista de espadas, armadura de couro e detalhes de Espada Curta.
Espada também em 1280×720 e 2556×1179. Controles de filtro verificados quanto a
altura mínima de 48 unidades UI e altura de texto; inspeção real de Espada,
lista intermediária, Arremesso e detalhes. ScrollRect recorta naturalmente
as linhas fora do viewport — isso não é teste de truncamento global do jogo.
Galeria REVIEW.html; fixtures não representam o estoque pessoal do dono.

A primeira tentativa gráfica falhou ao clicar Katana fora do viewport depois
de um deslocamento manual incorreto da fixture. Não alteramos o scroll do jogo.
O reteste usa um item visível para o clique real e captura outras espadas pela
posição normalizada do ScrollRect. Histórico da falha preservado; o runner
inicial retorna erro por essa tentativa, mesmo após os 82 métodos headless
passarem. O relatório final reúne o último resultado por método, sem ocultar
a tentativa reprovada.

## Segurança e limites

Guarda: 2 workers, BelowNormal, mínimo 4 GiB livres, máximo 80% comprometido /
5 GiB privados Unity. Nenhum limite relaxado, aplicativo do dono encerrado ou
build antigo removido. 532 amostras: mínimo 11485 MB livres, máximo
57% comprometido, Unity privado máximo 2708 MB. Não são métricas de FPS,
GC/draw calls/temperatura do executável; esses contadores não foram medidos.

Somente a captura pedida foi retomada, não a suíte gráfica global. Não realizado
playtest manual prolongado do player, Android/emulador ou iOS/Mac/aparelho:
**[não validado em dispositivo]**. Proporção de celular foi renderizada em Windows;
não certifica densidade física de toque/safe area do aparelho. EN aguarda revisão
humana em Docs/Localization/REVIEW-v0.88.0.csv. Ícones/modelos de equipamento
preexistentes não foram redesenhados ou aprovados como arte final.
