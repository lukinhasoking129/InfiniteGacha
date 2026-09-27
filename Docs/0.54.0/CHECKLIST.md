# P14 — v0.54.0 / Primeiro contato

Evidências finais de 27/09/2026. Teste automatizado não equivale a aprovação
artística, playtest humano ou certificação de aparelho.

- [validado] Checkpoint recuperável `checkpoint/p14-before-ftue-v053`; branch `feat/ftue-demo-p14`.
- [validado] Diagnóstico inicial: domínio P13 279 verificações; sem erro/aviso C#.
- [validado] Domínio P14 final: 434 verificações de dados, etapas, consentimento, migração e regras da demo.
- [validado] Abertura com duas cenas estáticas, arte original existente, cerimônia P11 e dois acompanhantes reais; sem manipular raridade/garantia.
- [validado] Construção com custo/posição/rotação, equipe/funções, briefing e combate reais no percurso dos bots.
- [validado] Síntese com dupla confirmação ou recusa; treino com recursos/chance real e aviso da habilidade descoberta.
- [parcial] Primeiro sinal social informa a confiança real; não força uma recusa ou relação artificial para cumprir o roteiro.
- [validado] Gancho antes do andar 5, Códice de Ajuda reabrível, skip e retomada sem reiniciar progresso.
- [parcial] Métricas locais opt-in; metas de tempo só certificáveis com pessoas reais.
- [validado] Bots PlayMode: PC 1.057 verificações; toque simulado 1.061. Raycast confirma acesso aos botões; mundo usa posicionamento real.
- [validado] 140 capturas P14 (14 passos × cinco proporções × dois modos), auditoria dos controles novos e inspeção manual de amostras. Ver REVIEW.html.
- [parcial] A auditoria nova não certifica todas as telas antigas. Arte herdada e arma cobrindo retratos têm pedido em Docs/Requests/p14-portrait-review.md.
- [validado] Bot headless: 35 verificações, missões 1–4 e quatro replays; fixture 810.
- [validado] Golden P02 de domínio/replays mantém hashes anteriores; não certifica NavMesh nativo sob carga.
- [validado] Suíte completa: 50 execuções aprovadas em suite-results.json; após o último refinamento, oito execuções afetadas aprovadas em final-checks.json.
- [validado] Build Windows normal e DEMO: zero erros e zero avisos nos dois relatórios.
- [validado] Smoke no executável DEMO: define compilado, pasta de save própria, bloqueio real do andar 11 e criação do CTA final. Não é um playthrough humano dos dez andares.
- [validado] Save anterior migrado apenas em memória; recursos, heróis, itens, equipes, construções, registros e replays preservados. Formato 41; contas antigas não recebem o FTUE automaticamente.
- [validado] SHA-256 do save real e backup conferidos sem alteração; ver save-integrity.txt.
- [validado] APK Android IL2CPP ARM64 compilado: zero erros/avisos, android-apk-result.txt. Isto não valida execução em aparelho.
- [pendente] Página real para lista de desejos/CTA — não fornecida.
- [pendente] Aprovação artística e playtest humano de 15 minutos.
- [pendente] Certificação de percurso sem bloqueios em estratégias/perdas/seeds além da fixture de gameplay 810; vinte seeds adicionais cobrem domínio, não playthrough completo.
- [pendente] Android em aparelho/emulador; iOS **[não validado em dispositivo]**.

Sem edição dos caminhos de arte protegidos, pacotes novos ou serviços online.
O cache legado de NavMesh ainda usa relógio real: ver diagnóstico P13; não foi
refatorado nesta tarefa e não é certificado como determinístico sob carga.
