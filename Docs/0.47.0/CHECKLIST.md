# Checklist — v0.47.0, localização e acessibilidade

Legenda: **[validado]** teste ou captura nesta versão; **[parcial]** funciona
apenas em parte do produto; **[pendente]** não entregue/demonstrado.

## Localização

- [validado] Tabelas JSON offline PT-BR e EN, chaves estáveis, argumentos
  nomeados, plural e fallback, com 676 verificações de Editor.
- [validado] Idioma salvo sem subir o formato 41; fixture de migração v41
  preserva gemas, ouro e andar alcançado.
- [validado] Idioma muda em runtime; tela inicial, Configurações, barra de
  navegação, títulos e ações principais de invocação usam chaves.
- [validado] Estrutura `es.json` e `ja.json` com fallback PT-BR; idiomas vazios
  não são apresentados como traduções prontas.
- [validado] Scanner de literais e sugestões de chaves em
  `Docs/Localization/CSharpStrings.csv`.
- [parcial] EN **não está completo**: scanner registrou 1.866 candidatos,
  inclusive 1.231 em áreas possivelmente visíveis. Missões, habilidades,
  descrições dinâmicas, tutorial e a maior parte das abas ainda têm PT-BR.
- [parcial] A adaptação literal cobre rótulos uGUI existentes que tenham
  entrada exata nas tabelas; frases interpoladas exigem migração para templates.
- [validado] Todas as 83 entradas EN iniciais marcadas para revisão humana em
  `Docs/Localization/REVIEW.csv`.
- [validado] Pseudo-loc expande a amostra automatizada em pelo menos 35%,
  preservando argumentos e tags.
- [parcial] Capturas em PT-BR, EN e pseudo de título, Configurações e oito
  abas, com alvo de render 16:9 e 21:9. O Canvas do Editor manteve letterbox
  em 21:9; o layout ultrawide/mobile **não foi comprovado**. O relatório
  automático ainda detecta 37 possíveis truncamentos fora de Configurações.
- [parcial] TMP padrão possui fallback latino dinâmico validado para `ç`, `Á`
  e `ñ`, mas a UI atual ainda usa uGUI `Text`; fonte CJK não incluída.

## Acessibilidade

- [validado] Escala de texto 80–150%, paletas alternativas, legendas (opção),
  redução de movimento (opção), tamanho mínimo de botões e remapeamento de
  movimento/ataque/habilidade/pausa no combate; valores persistem no save.
- [parcial] Redução de movimento afeta botões e slash da arena. Flash de hit,
  emissão de shaders e futuros tremores da câmera precisam integração visual;
  pedido em `Docs/Requests/v047-visual-accessibility.md`.
- [parcial] Paletas foram aplicadas às cores de UI, sem teste com usuários ou
  verificação formal de contraste em todas as telas.
- [parcial] Legendas são preferência persistida e contrato para áudio futuro;
  o jogo ainda não tem trilha de falas/legendas para validar.
- [parcial] Botões de toque têm mínimo solicitado no layout onde há grupo de
  layout. A interação por toque/gamepad e a safe area continuam no P20.

## Qualidade

- [validado] Compilação inicial antes da alteração: 237 verificações v0.46.0.
- [validado] Suíte completa da versão final: 32/32 execuções Unity passaram,
  incluindo golden master, testes de localização, conteúdo, Play Mode e
  captura. Build Windows: 0 erros, 0 avisos.
- [parcial] Perfil rápido do Editor executado, mas variou muito entre
  repetições; 60 FPS e desempenho do executável não foram demonstrados.
- [pendente] Verificação em Android/iOS e tradução humana.

**Não publicar v0.47.0 como localização EN final.** As capturas demonstram
explicitamente a mistura de idiomas nas abas ainda não migradas.
