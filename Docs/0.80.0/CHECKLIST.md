# v0.80.0 — Repetição por moeda e organização da equipe

- [validado] Checkpoint `checkpoint-pre-v080-repeat-preparation` da v0.79.0,
  branch `feat/repeat-gems-preparation`; alterações preexistentes preservadas.
- [validado] Leitura das diretrizes, documento de mecânicas e auditoria;
  linha de base Gacha PASS 505 antes das mudanças.
- [validado] Política central: repetir com ouro é direto; gemas abrem confirmação
  com preço exato. Cancelar não gasta; saldo/capacidade são revalidados.
- [validado] Preparar tem Alterar Função, Definir Líder e Sugestão do Líder,
  usando PartyManager/HeroRelationshipRules existentes, só na equipe selecionada.
- [validado] Causa raiz rastreada até commit 8f4efe5 (v0.69.0): o atalho
  Montar Equipe passou de Party para Heroes, retirando o acesso aos controles
  do painel antigo. A política de repetição não causou isso. Ver DIAGNOSTICO.md.
- [validado] Domínio PASS 198, PlayMode headless PASS 214, gráfico PASS 658;
  64 métodos headless distintos, zero falhas finais, P02/replays idênticos;
  P21 PASS 57.552, hash inalterado. Build Windows 0 erros / 0 avisos.
- [validado] 52 capturas reais verificadas no recorte em quatro tamanhos,
  com inspeção visual amostral;
  não retoma a suíte gráfica global, P03 ou sessões longas após a tela azul.
- [parcial] Oito chaves novas PT/EN; tradução EN aguarda revisão humana.
- [validado] Formato 46 mantido; reload/migração anterior, save/backup pessoais
  intactos. Nenhuma dependência, arte protegida ou taxa/regra de combate alterada.
  Resultados finais em TESTES.md; arquivos em FILES.md, galeria REVIEW.html.
- [validado] Recursão antiga em Pistol/Chakram corrigida e todas as 57 descrições
  terminam. Isel/Ajustes não cobrem Pular tudo dos itens; recusa por ouro visível.
- [pendente] Android/iOS [não validado em dispositivo]; sem hardware disponível.

## Como testar em cinco passos

1. Invoque herói comum e toque Invocar novamente: repete imediatamente com ouro.
2. Faça o mesmo no altar de equipamentos; quantidade e preço devem ser os mesmos.
3. Invoque herói Avançado/Premium, repita e confira o preço em gemas; cancelar
   conserva saldo, confirmar realiza exatamente uma invocação.
4. Em Preparar, escolha equipe/herói que não seja o líder: Alterar Função percorre as sete funções;
   Definir Líder coloca o selecionado na liderança, marcada na lista.
5. Abra Sugestão do Líder, feche e troque de equipe. O conselho e os controles
   devem corresponder à equipe atual; equipe vazia não permite essas ações.

QA isolado: `Tools/ValidateRepeatPreparation.ps1 -FullSuite -CaptureUI -BuildWindows`.
Não utiliza o save pessoal; watchdog mantém a reserva de memória do host.
