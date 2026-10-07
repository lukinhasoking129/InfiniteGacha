# v0.95.0 — REMAKE 04 / checklist honesto

**Candidato integrado com validação PARCIAL autorizada pelo dono. Não é aceite
visual final nem aprovação da compilação.** 07/10/2026.

## Segurança e evidência disponível

- [validado] Branch própria e tag anterior `checkpoint-before-synthesis-remake-v0950`.
- [validado] 270 checks de **fonte/JSON**, em `source-result.json`; não são domínio/PlayMode.
- [validado] Mesmas chaves PT/EN e argumentos nomeados; metadados dos novos scripts.
- [validado] Comparação estática de todo NexusRules com extração de EXP revertida.
- [validado] Arquivo principal do save pessoal conserva SHA-256 observado no início.
- [validado] Nenhuma edição de paths protegidos, pacotes novos, exclusão ou asset externo.
- [validado] Baseline histórico de golden não foi alterado.
- [parcial] Backup pessoal não foi escrito; SHA registrado nesta etapa, sem baseline
  independente de backup capturado no início. Não confundir isso com migração testada.
- [pendente] Compilação inicial/final, Editor e build Windows; não iniciados com commit
  de memória observado em 81–82%, acima de 80%. Sem aumentar limites ou retry de carga.

## Seleção e prévia

- [parcial] Dois papéis explícitos, retratos persistentes, estrela/nível/classe/equipe/função.
- [parcial] Seletor direto com busca sem acentos, filtros de estrelas/classe/função/raça
  e equipe/livres/favoritos; ordenação de nome/nível/estrelas e direção.
- [parcial] Grade/lista e tamanho, células recicladas; nenhuma captura/modelo por candidato.
- [parcial] Indisponíveis explicam favorito, equipe ativa, missão, tutorial e construção.
- [parcial] Garantidos/chances/consequências separados; deltas, EXP e limite do potencial.
- [parcial] Consulta usa clones; chance não pré-sorteia resultado. Testes de não mutação
  e RNG foram escritos, mas ainda precisam ser executados nativamente.
- [parcial] Ficha/modelo apenas sob demanda, read-only durante síntese, sem perder seleção.
- [pendente] Validação real do scroll, filtros, retorno da ficha e legibilidade das cartas.

## Confirmação, operação e resultado

- [parcial] Modal separado com cancelamento como foco; armamento após soltar gesto.
- [parcial] Revalidação/snapshot, execução única, sem sacrifício automático; caminhos
  antigos de execução pela interface removidos.
- [parcial] Animação breve de fade/transferência, rápida ou pulável; áudio usa UiConfirm
  e SkillAwakened existentes. Sem cue novo dedicado à síntese nesta entrega.
- [parcial] Resultado real estruturado: atributos/XP/nível/potencial revelado, habilidades
  finais e componentes, traços revelados, estresse/trauma/opinião/estado mental.
- [parcial] Recibo único pendente salvo antes da animação, foto temporária do consumido;
  reabertura não ressuscita nem repete a operação. Nova síntese limpa o material.
- [parcial] Campanha protegida não confirma; falha de gravação sinalizada pelo save
  oficial conserva recibo no reconhecimento. Injeção de erro de disco ainda não executada.
- [parcial] Preferências aditivas no save 46; snapshot de material só no recibo, não nas preferências.
- [parcial] Conversão, avanço, pedras, fabricação e regras de equipamentos preservados.
- [pendente] Determinismo executado sobre 60 seeds, goldens históricos, cancelamento,
  dupla confirmação, tutorial, migração/retomada e resultado com/sem skill/novo nível.
- [pendente] Retomada com encerramento real do player/OS durante apresentação.
- [pendente] Acabamento visual aprovado, vídeo/GIF e comparação atual antes/depois.

## UI, idiomas, desempenho e plataformas

- [parcial] Layouts medidos por grupos/âncoras e safe area; alvo mínimo definido no tema.
- [parcial] PT-BR/EN/pseudo-loc; EN novo marcado revisão humana pendente.
- [parcial] Subficha compartilhada e descrições procedurais antigas ainda podem conter
  textos PT sem tradução completa. Não afirmamos localização integral dessa subficha.
- [pendente] Capturas 1366×768, 1920×1080, 2520×1080, 2340×1080, 2556×1179 e 2360×1640;
  runner preparado, nenhum frame novo desta versão produzido.
- [pendente] Testes de truncamento, overlap, clipping/reciclagem e mouse/toque simulados.
- [pendente] Medição de 10/50/200/500: abertura, filtro e scroll. Runner mede chamadas
  no Editor e estimativa de heap/objetos; não certifica GC/frame, FPS, GPU ou player.
- [pendente] Benchmark antes/depois controlado e sessão longa. Não há porcentagem de ganho.
- [pendente] Android/iOS [não validado em dispositivo]. Proporções no Windows não
  simulam notch real, não são Device Simulator e não certificam nenhum aparelho.

Riscos conhecidos: item pessoal vinculado ao consumido pode continuar indisponível;
limitações registradas no diagnóstico/backlog, sem mudança de gameplay para ocultá-las.

Runner: `Tools/ValidateSynthesisRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.
Somente quando o guarda permitir. [Como testar em cinco passos](TESTAR.md).
