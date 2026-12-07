# v0.102.1 — refinamento do HUD e encerramento

HUD com rótulos de ordens mais legíveis, pictogramas originais, marcador da ordem vigente e cinco participantes inteiros no layout padrão capturado. Consulta rápida não modal; detalhes completos explícitos. Ordens/formações mantêm os serviços oficiais e posições estáveis, sem cooldown artificial ou pausa automática.

Encerramento recolhe controles incompatíveis e substitui lastEvent acumulado por um cartão curto. O mesmo botão oficial conclui o retorno e a liquidação; a apresentação não concede recompensas nem promete crédito antecipado.

Relatório compactado: retrato persistente quando disponível, desenvolvimento separado de condições/perdas, ficha atual e descrições expansíveis. Recibo estruturado preservado, sem inventar deltas não registrados ou esconder trauma/estresse.

Arquivos: Docs/0.102.1/FILES.md. Branch feat/remake11-combat-polish; formato46 sem migração nova. Fontes anteriores e capturas do usuário preservadas.

## Validação

Compilação gerenciada e PlayMode finais PC/toque passaram. Domínio V102: 289 verificações; V056 econômico/golden renovado: 57.551, mesmo hash determinístico. Sete ordens/repetições deliberadas mantêm estado e replay idênticos ao controlador no mesmo tick. Alvos mínimos corrigidos para DPI/Canvas. Todos os 137 métodos registrados executados, incluindo retakes: 125 PASS/12 FAIL. As doze falhas também constavam em 0.102.0 e não foram escondidas. Build Windows final: 0 erros/0 avisos, 321.351.703 bytes; player sem smoke humano. Não há aprovação integral. Detalhamento em Docs/0.102.1/VALIDATION.md, CHECKLIST.md e regression-final.json. Capturas e vídeos reais em Docs/0.102.1.

Uma tentativa de toque falhou na pureza do recibo e a repetição diagnóstica passou sem correção adicional de runtime: causa intermitente ainda não estabelecida. Save pessoal com SHA256 idêntico ao inicial. O usuário apagou o backup temporário de relatórios antigos para liberar espaço; sua restauração original não pode ser certificada. Novos backups ficam dentro do projeto com conferência de hash. O backup novo não recupera a evidência anterior perdida.

Referências e comparação qualitativa registradas. Sem baseline controlado de GC/área/latência física ou certificação Android/iOS. Tradução EN requer revisão humana. Arte/renderer não foram modificados.

## Testar em cinco passos

1. Em campanha de teste, abra missão e confira cinco participantes, alvo, controle e ordem vigente.
2. Mova/ataque enquanto envia ordens distintas e repete deliberadamente uma ordem; confira resposta e motivo das bloqueadas.
3. Toque num participante: consulta rápida mantém ação; Mais detalhes abre a consulta modal existente. Pause voluntariamente para leitura longa.
4. Termine a missão: confira comandos recolhidos, título único e retorno para o relatório oficial. Consulte mudanças e expanda uma habilidade sem duplicar recompensas.
5. Refaça com toque simulado, replay, EN/pseudo e fonte150; verifique scroll, retorno de foco e impossibilidade de comandar no replay. Isso não substitui testes físicos.
