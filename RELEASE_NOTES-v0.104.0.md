# v0.104.0 — Seis armas Meshy (validação parcial)

Espada, adaga, machado, lança, martelo e cajado do dono integrados ao pipeline
modular e ao fallback procedural. Mapas PBR 2K, materiais compartilhados URP/Lit,
três LODs por arma, escala em metros e origem na empunhadura. Não cria novos
equipamentos nem altera atributos, sorteios, preços, compatibilidade ou combate.
São seis tipos exatos; variantes culturais, outras espadas, maças, varinhas etc.
permanecem com seus visuais existentes. Martelo corresponde a Warhammer.

Observadores nos sockets acompanham a substituição oficial de equipamento sem
varredura periódica da cena, câmera ou RenderTexture adicional. Correção de
orientação mantém o referencial FBX usado pelo IK existente. Batcher legado
não combina alternativas de LOD numa única geometria. Representações emergenciais
de arma quebrada, enferrujada ou combate desarmado são preservadas.

Fontes extraídas e pacotes selados preservados; sem chamada paga nem pacote UPM.
Os ZIPs originais foram encontrados na Lixeira com os hashes registrados após
sua remoção de Downloads; não foram apagados nem restaurados pelo agente.
Após a limpeza externa, os ZIPs não foram mais localizados nesses caminhos.
Licença registrada
pela declaração Meshy Pro do dono, sem auditoria de sua conta ou imagens-fonte.
Produção/admissão local usou game-dev, planos e recibos verificados. Prefabs,
materiais e malhas nativos criados via AssetDatabase, não YAML manual.

## Validação até esta etapa

- Domínio específico: 377 verificações aprovadas.
- PlayMode gráfico isolado final: 142 verificações aprovadas e 38 PNGs.
- GachaDomainChecks: 505 verificações aprovadas.
- Golden: cinco andares/replays, dez entradas e 188 golpes, aprovado.
- Compilação gerenciada runtime/Editor: exit 0, sem diagnósticos.
- Save pessoal/backup: hashes preservados. 308 arquivos de propriedade gráfica
  e ambiente anterior idênticos ao baseline posterior à importação inicial.

Economia/migração ampliada: 57.551 verificações, 180 casos de save-fuzz,
migração de cópia read-only e golden inalterado. Regressão headless: 128 métodos,
118 PASS/10 FAIL; nove mensagens idênticas às falhas da 0.103.0, uma diferença
de preservação nos cinco FBX.meta do ambiente reimportados na importação inicial.
Os outros 103 arquivos do baseline antigo (excluído o material autorizado do
pinheiro) continuam idênticos. Os bytes antigos desses cinco metas não estão
disponíveis para certificar o diff semântico; não regravar o baseline para passar.
Onze métodos gráficos registrados excluídos explicitamente por orçamento de
backup. Relatórios anteriores restaurados e conferidos. Não é aprovação integral.

Primeiro build Windows: 0 erros/0 avisos, preservado em
`Builds/InfiniteGacha-v0.104.0-Windows-before-probe-fix`. Primeiro smoke abriu
Base/arena e produziu duas capturas, mas falhou na segunda arena: o probe legado
não confirmava o recibo obrigatório da missão anterior. Ajuste somente no
diagnóstico opt-in, usando o botão oficial Continuar, sem desativar bloqueios.
Compilação, domínio 377, PlayMode headless 66, golden e economia renovados após
essa correção. A suíte headless ampla foi executada antes desse ajuste do probe.
Build final também aprovado: 0 erros/0 avisos, 531.971.975 bytes; relatório em
`Docs/0.104.0/build-result.txt`. O resultado textual fixo é do build final;
log e pacote do primeiro build permanecem preservados.

Smoke final `PlayerSmoke/20261011-111822`: cinco cenários registrados e cinco
PNGs (Base, arena 2×4, duas arenas 10×20 e retorno à Base), três ciclos concluídos
com 12 s de simulação por amostra. O probe completo continua FAIL no trecho
legado de invocação x10 (`Ten-card summon reveal did not populate the UI`).
Esse trecho não foi alterado para aprovar o teste. Não afirmar smoke integral,
benchmark de invocação aprovado ou ganho de FPS. Nenhuma guarda disparada;
campanha pessoal/backup continuam com os hashes iniciais. Disco final 10,40 GiB.

Nenhum teste em aparelho Android/iOS; proporções móveis Windows não certificam
dispositivos. Smoke interativo e demonstração das seis armas dentro da missão/
Base continuam pendentes. Os 38 PNGs específicos mostram avatares reais em
cena isolada; capturas do probe de player não comprovam todos os seis tipos.

Primeira normalização do machado falhou; corrigida e preservada em staging separado.
Blender emitiu avisos do exportador glTF sobre sampler/texture nodes; inspeção dos
pacotes e mapas nativos passou. Primeiras capturas revelaram orientação inadequada
e recorte do machado na câmera de teste; corrigidos e testados novamente, sem
apagar as evidências intermediárias. Nenhum aviso é ocultado como aprovação total.

Arquivos, métricas, checklist, comparação e cinco passos: `Docs/0.104.0/`.
Branch `feat/meshy-weapons-v104`. Alterações anteriores do dono preservadas,
sem staging geral, commit ou edição de caminhos protegidos.
