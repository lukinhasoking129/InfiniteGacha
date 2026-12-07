# v0.103.0 — Ambiente Meshy no Nexus

Duas árvores, muralha, pedras e poço fornecidos pelo dono integrados à
apresentação do Nexus. Materiais PBR2K/URP, pivot na base, escala métrica,
quinze meshes LOD e cinco prefabs compartilhados. Muro preserva portas;
poço decorativo, sem produção, construção nova, collider ou NavMesh.

O planejamento usa hash de apresentação, sem RNG da campanha. Batches por
seção/material, fallback para índices16 e liberação das meshes temporárias.
Nenhum objeto/câmera/RenderTexture por prop. Arte e integrações em caminhos
provisórios permitidos; pedido ao agente gráfico registrado.

Branch feat/meshy-environment-integration. Envelope46 inalterado; fontes,
ZIPs e save pessoal preservados por SHA256. Não houve chamadas Meshy pagas
nem pacote Unity novo. game-dev1.5.0 instalado localmente fora do projeto,
artefato oficial verificado e licença registrada.

## Validação atual

Pacotes canônicos e bytes copiados verificados; domínio261 verificações.
PlayMode gráfico e headless específicos:23 verificações cada, cinco proporções,
galeria individual e visão geral. Retornos repetidos sem câmeras novas,
rebuild/refresh sem mutação. Retorno à Base preserva a atualização oficial
dos timestamps offline, explicitamente separada do teste de pureza visual.
Compilação gerenciada final aprovada; build Windows0 erros/0 avisos,
409.244.055 bytes. Regressão completa:140/140 métodos executados,128 PASS/
12 FAIL, com as mesmas doze assinaturas de falha da versão0.102.1. A suíte
não está integralmente aprovada. Relatórios anteriores disponíveis nesta
rodada foram restaurados; save pessoal e dois ZIPs preservados por SHA256.
Detalhes em Docs/0.103.0/VALIDACAO.md e validation-summary.json.

Tentativas intermediárias preservadas: uma inicialização de API nativa em
field initializer causava exceção e foi corrigida para criação sob demanda;
um teste usava nome de material em vez da referência; outro ignorava o
timestamp de produção oficial. O material recebeu fill texturizado baixo
para o Nexus sem ambient probes. Não são falhas de gameplay ocultadas.

Onze capturas finais inspecionadas. Na fixture de dez residentes: cinco
renderers/meshes do ambiente, três câmeras;231.496 triângulos em High,
106.289 em Medium e33.003 em Low. Nenhum crescimento nos oito retornos.
Mais triângulos que a geometria anterior; nenhuma promessa de FPS ou ganho
percentual. Dispositivos Android/iOS, campanhas avançadas e condições4K
pendentes de validação específica. Smoke interativo do player e gestos
físicos não certificados. Licença do conteúdo baseada na declaração
Meshy Pro; login/direitos de imagens-fonte não auditados.

Arquivos: Docs/0.103.0/FILES.md. Comparação: COMPARACAO.md. Cinco passos:
Docs/0.103.0/TESTAR.md. Capturas e recibos dentro de Docs/0.103.0.
