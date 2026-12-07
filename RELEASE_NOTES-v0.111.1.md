# v0.111.1 — refinamento do REMAKE12

Implementação integrada; validação parcial após interrupção intencional. Não é aprovação integral do projeto.

## Mudanças

- Ficha com fundo local opaco, identidade separando rank/modificador de melhoria, números alinhados e textos explicativos consultáveis sob demanda.
- Composição horizontal de identidade no toque, com dados abaixo; desktop conserva a coluna de identificação. Modelo3D maior, explícito e no serviço existente.
- Comparação identifica atual/candidato em colunas iguais; bônus do item e totais do herói continuam separados. Confirmação fixa fora da rolagem.
- Revisões de melhoria/manutenção/ascensão juntam estoque e consumo, resultado oficial e consequências. Redução de bônus recebe aviso, sem criar avaliação universal de equipamento.
- Preferências compactas, com estado explícito, três tamanhos e restauração. Superfícies de leitura opacas não deixam textos da origem atravessar o painel.
- Nenhuma fórmula, regra, asset protegido, RNG, economia ou formato46 alterado.

## Arquivos do refinamento

Assets/Scripts: EquipmentDetailsUI, EquipmentDetailsView e partials Sections/Dialogs/Comparison/Model; novos partials Layout/DialogLayout/OperationReview; EquipmentDetailsProjection (estoque do catalisador consumido na cópia); GachaUI (versão).
Assets/Resources/Localization/EquipmentDetails: PT-BR e EN. EN automático com revisão humana pendente.
Assets/Editor: V111DomainChecks/V111PlayModeChecks (destinos versionados e verificações extras sem apagar expectativas), novos V1111DomainChecks/V1111PlayModeChecks; InfiniteGachaBuild reconhece patches0.111.
Tools: ValidateTeamPreparationRemake registra0.111.1 e teste novo; RecordEquipmentDetailsPreservation aceita destino versionado; novo ConsolidateEquipmentDetailsRefinement para consolidação sem apagar tentativas. Documentação0.111.1, README e Decisions. Metas geradas pelo Unity.

## Testes e limites

Compilação nativa passou. Domínio334 e refinamento38 PASS. Rodada visual final2900 PASS: seções, revisão/cancelamento, duplicação, permissões, alinhamento numérico, comparação, prévia e ciclo, resoluções/idiomas/fontes existentes na matriz. Captures/20261015-142041. Integração GachaDemo191 passou antes do último ajuste de alinhamento/idioma; reteste final ainda pendente.
Golden atual PASS5 andares/replays,10 entradas,188 golpes; economia57.551 PASS com hash determinístico preservado. Suíte geral interrompida após69 resultados completos (60 PASS/9 FAIL) de169 planejados; método70 começou sem resultado final. Build/smoke0.111.1 pendentes. Não há runner Unity ativo. Histórico0.111.0 tinha15 falhas, não convertidas em aprovação desta versão.
Auditoria pós-interrupção726 hashes iguais, saves pessoais incluídos. O finally da suíte não certificou a restauração dos relatórios antigos; backups compartilhado e complementar continuam existentes, conforme INTERRUPCAO.md. Não confundir essa limitação com a preservação SHA das fontes/regras/saves já verificada.

Abertura medida é mais cara que0.111.0; detalhes em Docs/0.111.1/METRICAS.md. Sem garantia de desempenho universal. Capturas e toque simulado Windows não certificam Android/iOS. Snapshot de save especificamente0.110, fluxos completos de memorial/portador, controles físicos e métricas de todas as operações continuam sem certificação.

Evidências, checklist e instruções em cinco passos: Docs/0.111.1/.
