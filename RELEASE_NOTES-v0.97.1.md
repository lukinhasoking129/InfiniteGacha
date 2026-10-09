# v0.97.1 — refino visual e de navegação da Loja de Combate

Catálogo, destinatário e compra ganharam uma hierarquia mais direta, sem
alterar os 11 livros, oito presentes, preços, efeitos, chances ou save46.

- Cabeçalho único local com saldo, ajuda, configurações e retorno à Base.
  A loja ocupa o espaço antes perdido pelo cabeçalho/menu redundantes.
- Destinatário destacado com retrato persistente maior, nome, metadados,
  Trocar herói e Ver ficha. Contagem junto às abas; busca e ferramentas enxutas.
- 19 ilustrações vetoriais originais, uma por produto. Livros identificam a
  disciplina; presentes têm silhuetas próprias. Sem asset externo/pacote ou
  edição de caminhos protegidos. Não são pinturas finais individuais.
- Cartas com ícone central, nome antes da categoria, custo/estado e acento de
  seleção. Limpar filtros aparece somente quando necessário; ordenação indica
  o critério atual. Rodapé vazio recolhido no desktop.
- Consulta organizada em identidade, efeito, situação do herói e custo.
  Explicação secundária recolhível; risco de recusa paga nunca escondido.
  Sem botão de expandir vazio nos presentes ou capacidade sem destinatário.
- Confirmação compacta associa produto e herói, preserva a proporção das
  imagens, apresenta gasto/saldo exatos e um único Cancelar com foco seguro.
  Comprar e ensinar/oferecer mostra o custo, mas continua abrindo revisão.
- Ficha do destinatário acessível dentro do modal de consulta no toque;
  fechar a ficha preserva a consulta. Nenhum clique atravessa o modal.

Reutilizados sessão/projeção/comandos oficiais, save, retratos, localização,
tema, popups e help/settings compartilhados. Sem nova construção, mecânica,
histórico comercial ou antecipação da aceitação. Nenhuma captura de retrato
pela navegação da loja, modelo/RenderTexture por produto ou laço de polimento.

## Validação

Resultados finais, falhas preservadas e limitações: Docs/0.97.1/TESTES.md e
CHECKLIST.md. Galeria antes/depois: REVIEW.html. Não usar testes anteriores
como certificação desta fonte. O runner mantém os guardas80%/4GiB/5GiB.

Fonte final:domínio3.015, refino1.408/base505/golden idêntico, fluxos232 e
matriz gráfica7.568/72 PNGs em nove proporções, PT/EN/pseudo e fonte150%.
Economia57.551/98,82s, sem mudança do hash determinístico. Rodada histórica
113/113 executada,112 PASS:única falha no botão Ajustes legado do HUD da
Base em1366×768/pseudo/fonte150%. FTUE novo PC/toque passou nessa rodada.
Ela antecede duas limpezas finais da consulta da loja; testes específicos,
compilação e economia foram repetidos, sem declarar toda a suíte aprovada.
Build Windows final gerado:0 erros/avisos no BuildReport, gate econômico
atualizado, em Builds/InfiniteGacha-v0.97.1-Windows/InfiniteGacha.exe.
Capturas reais em1280×720 a3840×2160,21:9 e proporções móveis. Não certifica
aparelhos, desempenho no player ou uma sessão longa.

Compilação, domínio, fluxos de compra e capturas são verificados separadamente
do build, da suíte histórica completa e do desempenho no player. Métricas de
chamadas do Editor não representam FPS/GPU/GC por frame. Baseline de performance
controlada e sessão longa continuam necessárias. Android/iOS [não validado em
dispositivo]. Revisão humana EN e aprovação estética do dono permanecem abertas.

Seis livros anteriores sem consumidor mecânico contextual encontrado seguem
sinalizados; inventar seus efeitos está fora deste refino. Traduções legadas
da ficha compartilhada não estão totalmente migradas neste escopo.

## Entrega

Branch feat/combat-shop-polish-v0971; checkpoint anterior
checkpoint-before-combat-shop-polish-v0971. Arquivos em Docs/0.97.1/ARQUIVOS.md;
cinco passos em TESTAR.md. Runner:

`Tools/ValidateCombatShopRemake.ps1 -Version 0.97.1 -FullSuite -CaptureUI -BuildWindows`

`-ContinueFunctionalFailures` opcional registra uma falha funcional e executa
as verificações seguintes; o resultado global continua falho. Não permite
seguir após erro de compilação, memória, disco, timeout ou preflight. Não
repete testes interrompidos nem flexibiliza guardas.
