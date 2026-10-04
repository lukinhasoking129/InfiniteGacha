# v0.75.1 — Pesquisa sem fechar o painel

04/10/2026. Branch `feat/research-panel-refresh`.
Segurança: `checkpoint-pre-v0751-research-panel`, commit 9c02142.

## Mudanças

- Reproduzido o fechamento no primeiro ponto antes de corrigir: compra
  notificava mudança de roster, reconstruía o Nexus e reemitia seleção,
  cujo callback fechava a pesquisa. Ver Docs/0.75.1/REPRODUCAO.md.
- Pesquisa/estudo salvam e atualizam moedas, recursos, abas e números
  nos controles existentes. Sem recriar painel/botões/base a cada ponto.
- Custos, bônus de eficiência, regras, RNG e formato 46 preservados.
  Nenhuma arte, pacote ou mecânica nova; save pessoal não é saída de teste.

## Arquivos

- Modificados: Assets/Scripts/NexusResearchUI.cs, Assets/Scripts/GachaUI.cs,
  ProjectSettings/ProjectSettings.asset, README.md, Docs/Decisions.md,
  Docs/Visual-v044/CHECKLIST.md.
- Criados: Assets/Editor/V0751PlayModeChecks.cs (+ meta),
  Tools/ValidateResearchPanel.ps1, RELEASE_NOTES-v0.75.1.md,
  Docs/0.75.1/ (reprodução, resultados, checklist e capturas quando executadas).

## Validação e limites

PlayMode sem GPU PASS 429 e gráfico PASS 511. O teste executa 45 compras
consecutivas (cinco em cada trilha/instalação), verifica o saldo/pontos/fração
e que não há OnDisable nem reconstrução. Inclui falta de gemas, passagem de
nível, estudo individual e fechamento explícito; três capturas reais em REVIEW.
Regressão: 49 métodos distintos aprovados; 48 headless + gráfico específico,
incluindo 505 básicos e P21 57.552. Goldens P02/P21 e save/backup preservados.
Build Windows com renderer: Succeeded, 0 erros / 0 avisos, gate estrito
aprovado. Não se silenciaram avisos nem alteraram shaders. Sem certificação
de FPS/soak do executável; métricas de host e resultados em TESTES.md.

Resultados finais em Docs/0.75.1/CHECKLIST.md. Runner:
`Tools/ValidateResearchPanel.ps1 -FullSuite -CaptureUI -BuildWindows`.
Acrescente -GraphicsBuild para compilar com renderer; gate de zero avisos
continua obrigatório, nenhum diagnóstico é suprimido.
Captura restrita à tela solicitada, com watchdog/margem de memória;
isso não certifica a suíte gráfica inteira, desempenho ou aparelhos.
Android/iOS [não validado em dispositivo].
