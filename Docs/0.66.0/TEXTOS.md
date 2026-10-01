# Texto de campanha e consentimento — v0.66.0

Os valores não são estimativas: mostram os mesmos predicados usados em
HeroDeploymentRules. Confiança significa `masterApproval`, não `leaderTrust`
nem `trust`. Descanso exige ambas as condições; a pressão inclui metade do
trauma com divisão inteira. Treino conta `trainingSessions` concluídas, não
tempo só selecionado. Rival é a regra de ausência viva, não mera separação.

## Emissores e leitores

`INVENTARIO-TEXTOS.csv` contém locais com arquivo/linha, chave, classificação
e suíte responsável. Regerar após mudanças com
`Tools/ExportCampaignTextInventory.ps1`. Inclui:

- Campanha: descanso, entrada, liquidação/vitória/derrota, consequências,
  revelação da base, pista do próximo andar e aniquilação.
- Nexus: achado, refeição, vínculo, discussão; prioridades/relatório de
  necessidades e preservação/reorganização das construções antigas.
- Missão: encontro/ondas, fases, objetivos, contato com líder, conflito,
  sangramento, quase-morte, ferimentos, habilidades, consumíveis, arma e
  montaria; diárias, contrato, exploração, retirada e carga não depositada.
- Torre: entradas de sala, decisões de relíquia/santuário/resgate,
  rotas/fases/resultado e log; tutorial: revelações e conclusão.
- P17/P18 preexistente: textos de mentalidade, mortalidade e andar 20 já
  possuem chaves; encaminhamentos não recebem um motor paralelo.
- Leitores: combate, resultado, Preparar/Torre e registro da base projetam
  `CampaignEventText.Present`; controller continua carregando fonte histórica.

Dados em `Assets/Resources/Localization/Campaign/{pt-BR,en}.json`, schema 1.
O mesmo resolver trata exigências e texto P17; conteúdo fonte histórico é
compatibilidade, não texto novo colocado no resultado visível. Tom explícito
por contexto: ACHADO, RECUPERAÇÃO, VÍNCULO, CONFLITO, VITÓRIA, DERROTA, LUTO.

## Compatibilidade e limites honestos

Checksum de replay inclui texto. `.source` reproduz a string antiga, com a
mesma pontuação/números; `.display` melhora o relato sem gravar no snapshot.
Goldens não devem ser regenerados por esta migração. A formatação não roda
RNG nem gera identidades. Cached args limitados a 128 registros recentes;
os saves antigos usam reconhecimento restrito dos templates conhecidos.
“X usou Y” antigo é ambíguo e recebe AÇÃO, não “poção” ou “habilidade”.

Fragmentos compostos de recompensa, opcionais, MVP, nomes de catálogo,
epitáfios, briefings/dossiês e mensagens de validação de comando não foram
todos extraídos nesta versão. O inventário os registra como legado,
encaminhamento ou dados existentes. Relatos sem marcador único preservam
o texto em vez de fabricar contexto. Não se promete EN integral para tais
fragmentos; novas traduções de apresentação constam em REVIEW.csv como
“revisão humana pendente”. Não se modifica o roteiro/cenas do P17.
