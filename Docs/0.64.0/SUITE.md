# Provas v0.64.0 — 30/09/2026

## Resultados

- `guarded-suite-20260930-155229.json`: 30 métodos aprovados, 29 etapas de
  domínio/headless e um build. Não é a suíte gráfica integral.
- Revisão final repetida separadamente: V064 (99 verificações), V062 (299,
  todos os 30 feitos + 15 despertares), P02 (5 andares, 10 entradas, 188
  golpes, hashes históricos intactos), GachaDomainChecks (505).
- V064PlayModeChecks: 1.707 verificações na UI real isolada; três idiomas
  x três resoluções, nove capturas. Rastreio de bounds/alvos/clicks por
  ponteiros mouse e toque simulado. Não valida aparelho, notch real, toda a
  navegação do jogo, nem se presta a substituir a suíte gráfica integral.
- Counter da thread do Editor: 0 bytes gerenciados após warmup em 10.000
  avaliações de dano causado + 10.000 recebidas + 10.000 de movimento montado.
  Não mede GC/frame global, CPU/GPU ou FPS da aplicação.
- P21: 57.349 verificações em 115,764 s; goldens de economia e tempo intactos.
  Fonte/resultado em `../Economy/v0.64.0/result.json`, com hash de fonte
  `4F248FA615AF28587FDEAF871A576F33E64733A07A71E0FA0C00D1651D361C41`.
  Limites da coorte sem feitos e amostra de veteranos descritos no relatório
  `../Economy/TITULOS-PERMANENTES-v0.64.0.md`.
- Build Windows: sucesso, 0 erros/0 avisos, 306.801.015 bytes, 3:37,881.
  `Builds/InfiniteGacha-v0.64.0-Windows/InfiniteGacha.exe`; provas em
  `build-result.txt`. Não é certificação do executável em hardware-alvo/mobile.

As duas tentativas iniciais de registrar o golden falharam ao expor a
divergência do replay; a causa foi corrigida e repetida. Não são contadas
como aprovações. Os goldens inicial/final e o diagnóstico são conservados.
O teste final não sobrescreve automaticamente referências.

## Host e preservação

42 processos de verificação foram amostrados pelo watchdog nesta tarefa,
incluindo os dois diagnósticos com falha e os candidatos intermediários.
Pico de memória privada do processo Unity: **2.813 MB**; menor RAM disponível
do host: **4.934 MB**; maior memória comprometida: **77%**. São métricas de
processo/host, não a memória de um player e não uma análise da causa da tela azul.
Limites: dois workers, Unity privado até 5.120 MB, reserva 4.096 MB e commit 80%.
Não houve concorrência Unity/Blender nem repetição automática ao falhar.

SHA256 do save pessoal e backup antes/depois:
`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
Os testes de migração usam cópia isolada com gravação/reload; não escrevem
na campanha do dono. A causa da tela azul anterior continua não identificada.

## O que não está validado

- Suíte gráfica integral, benchmark do player, FPS/temperatura em hardware-alvo.
- Curva longitudinal 1–100 com todos os títulos/skills maximizados.
- Android/iOS em aparelho, Mac/Xcode/assinatura. [não validado em dispositivo]
- Revisão humana das traduções novas EN; nomes de feitos existentes em PT-BR.

Para repetir com a guarda: `Tools/ValidatePermanentFeats.ps1`;
opções `-IncludeUI` e `-BuildWindows`. Sem geração automática de golden.
Evite o runner gráfico irrestrito enquanto a estabilidade do host não for
avaliada; mantenha as provas de falhas e limites explícitos.
