# v0.91.1 — revisão da coleção / entrega parcial

Data: 06/10/2026. Branch `feat/hero-roster-polish-v0911`.
Tag de segurança: `checkpoint-before-hero-roster-polish-v0911`, commit `5aa9fcb`.
Não declarar aprovação visual sem capturas reais. O guard interrompeu o Unity.

## Implementado no código

- [parcial] Coleção ocupa espaço principal; resumo ~27%, limitado, recolhível
  e persistente; drawer no toque/telas estreitas. Geometria pura testada, layout
  real ainda não certificado.
- [parcial] Barra mais enxuta, tabs com indicador, filtros ativos sem duplicar
  escopo; setas de etiquetas apenas no overflow; paginação no cabeçalho.
- [parcial] Cartas com moldura original leve, seleção clara, medalhão no canto
  sem quadrado N/C sobre testa, favorito separado, nome/estrelas/nível/classe/
  função/equipe. Metadados medidos antes do grid para não ocultar rodapé.
- [parcial] Fotografias existentes preservadas, novo enquadramento 2D alinhado
  ao topo. Não há modelo/RenderTexture por carta. Modelo atual único sob demanda.
- [parcial] Resumo com identidade compacta, atributos em células, equipamentos
  e condição; ficha e 3D próximos; ações em “Gerenciar herói e equipe”.
  Função, líder, sugestão, favorito e equipe usam os serviços atuais.
- [parcial] Nome personalizado nas seções; padrão “Equipe 1 — Equipe 1” removido.
  Cartas usam número compacto; nome completo permanece no cabeçalho/resumo.
- [parcial] Texto ampliado/pseudo adaptam alturas; mouse/toque têm sizing por
  escala e barras apropriadas. Não certificado zero truncamento/sobreposição.
- [parcial] Scroll/seleção mantidos; filtros não recriam a prévia. Bind estável
  não remede/regenera texto durante scroll. Sem métricas de GC/FPS real.
- [validado] Preferência de recolher salva/carregada em visualização nomeada,
  restore/copy no código real em runner leve. Envelope continua 46/schema 1.
  Round-trip via JsonUtility e migração de save antigo ainda pendentes no Unity.
- [validado] 3.845 checks leves do código real de geometria/preferências.
- [validado] 727 checks estruturais, 112 chaves PT/EN com argumentos iguais,
  incluindo hashes de preservação pessoal desta rodada.
- [validado] Compilação gerenciada runtime/Editor: 0 erros/0 avisos. NÃO é build.
- [validado] Hashes de save, backup e golden histórico mantidos; sem alteração
  de regras/arte protegida/pacotes. Alterações alheias não revertidas.

## Não concluído

- [pendente] V0911DomainChecks, V091PlayModeChecks, suite 505+ e P02/replays
  executados na revisão final: Unity abortou antes dos testes, exit 125.
- [pendente] Capturas reais pós-alteração e comparação visual antes/depois,
  em 1366×768, 1080p, 1440p, 21:9 e proporções móveis/tablet, PT/EN/pseudo.
- [pendente] Validação de mouse/teclado/toque por raycast, troca de funções/líder,
  scroll ao fechar ficha, favoritos/proteções e persistência no jogo.
- [pendente] Build Windows e benchmarks de abertura/scroll/filtros/GC/memória
  10/50/200/500. Não usar testes de geometria como perfil de desempenho.
- [pendente] Acabamento artístico dos retratos/poses/materiais/traços raciais:
  pedido ao responsável em ../Requests/hero-roster-portraits-v0911.md.
- [pendente] Revisão humana EN. Android/iOS: [não validado em dispositivo].

Runner completo: `Tools/ValidateHeroRosterPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.
Evidência exata e bloqueio: TESTES.md. Teste manual em cinco passos: TESTAR.md.
