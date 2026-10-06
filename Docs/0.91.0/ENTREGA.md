# v0.91.0 — REMAKE 01 integrado, aceite parcial

Implementação: coleção como foco, resumo do selecionado, ações fora das
cartas, filtros diretos e preferências persistentes. Reutiliza PartyManager,
HeroPreviewPanel, HeroDemandText, HeroCardPortraitService, PreviewRenderer,
tema e moldura. Não modifica regras de combate/progressão/síntese/raridade.

O que ficou parcial: interação e layout finais, PNGs/prévia no gameplay,
tradução EN e melhoria visual percebida. O que ficou pendente: compilação dos
últimos ajustes, PlayMode, suíte inteira/P02/P21, capturas, build e performance.
Nenhum arquivo de imagem foi usado como substituto de uma captura real.

## Como testar em cinco passos

1. Com memória abaixo do guard e sem outra sessão Unity, abrir GachaDemo em um
   **save de QA isolado**; acessar Heróis. Conferir vivos/capacidade e seções com
   número/nome das equipes + Sem equipe. Não usar Novo Jogo no save pessoal.
2. Buscar `alvaro` numa fixture com `Álvaro`; combinar equipe/favoritos/estrelas/
   função/raça/classe/arma/condição. Remover etiquetas e limpar; conferir vazios.
3. Selecionar, rolar, abrir/fechar ficha e virar para 3D. Conferir seleção/scroll,
   retrato fixo e somente uma prévia ativa. Consultar a exigência atual/alvo/ação.
4. Trocar equipe ativa, favoritar, alterar função e líder; abrir sugestão. Remover
   e verificar equipamentos conforme regra existente, sem apagar o herói.
5. Alternar Cartas/Lista/tamanho/grupo/campos; salvar visualização, reiniciar QA e
   recarregar. Testar PT/EN/pseudo, fonte 80–150%, mouse/teclado e toque simulado.

Automação e comandos: TESTES.md. Capturas, quando executadas, irão para pastas
timestampadas `UI-*/Captures/`. Não existe ainda aprovação visual desta versão.
Android/iOS [não validado em dispositivo]. Não elevar guard para concluir.
