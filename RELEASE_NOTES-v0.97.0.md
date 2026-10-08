# v0.97.0 — REMAKE 06: Loja de Combate

Loja integrada com abas Livros/Presentes, destinatário explícito por ID,
seleção direta de vivos, busca sem acentos, filtros removíveis e consulta
antes da compra. Grade/lista, tamanho, categoria, ordem e scroll separados
por aba. Catálogo reutilizado; seletor de destinatários virtualizado.

Confirmação de gemas com custo e saldo antes/depois; oferta deixa explícita
a recusa sem restituição. Revisão vinculada, revalidação e execução única
pelas regras oficiais. Resultado mostra aprendizado final ou oferta
aceita/recusada, débito e mudanças reais. Salvar antes da apresentação.

Consultas normalizam cópias, não o save; preferências aditivas no formato 46.
Não há novo altar/produto, moeda paga, construção, desconto, regra comercial,
histórico permanente ou previsão da próxima aceitação. 11 livros/oito
presentes, preços e efeitos preservados. Sem pacote/arte externa ou edição
de caminhos protegidos. Glifos originais em código; acabamento ilustrado é
pedido opcional ao responsável por arte.

Reflow por escala, largura e toque; células medem texto, não best-fit minúsculo.
Popups na camada compartilhada; CanvasRenderer explícito nos gráficos.
PT-BR/EN/pseudo; traduções novas em REVIEW.csv aguardam revisão humana.

## Validação e limitações

Estado final por evidência em Docs/0.97.0/CHECKLIST.md e TESTES.md. Logs de
tentativas falhas ficam preservados. Não extrapolar métricas de chamadas do
Editor para GC/frame, FPS, GPU ou certificação P03. Sem baseline gráfico
anterior atual (primeira tentativa interrompida por segurança).

Fonte final:3.015 checks de domínio,203 funcionais headless e compilação
managed runtime/Editor sem erros/avisos. Rodada gráfica intermediária:5.383
checks; a final parou em81% de memória comprometida (limite80%), com três
capturas atuais. As outras capturas estão identificadas como intermediárias.
Suíte histórica:110 métodos passaram; método111/114 falhou por corte de
InGameSettings no HUD anterior em pseudo/fonte150%. FTUE do zero final não
executado. Não há certificação integral da entrega.

Build sem gráficos bloqueado pelo gate de economia desatualizado:2 erros,
0 avisos. Economia intermediária57.551 checks aprovada, preservada, não
certifica fonte final; nova rodada interrompida pelo guarda81%. Sem bypass
ou retentativa da carga interrompida. Não há executável novo certificado.

Seis livros antigos sem consumidor mecânico específico encontrado continuam
ensinando a habilidade oficial, mas a UI avisa a lacuna; backlog separado.
Ficha compartilhada pode conter traduções legadas ainda incompletas. Aprovação
visual do dono, revisão EN, matriz completa de hardware/safe area e sessão
longa no player permanecem separadas. Android/iOS [não validado em dispositivo].

## Arquivos e teste

Lista de arquivos em Docs/0.97.0/ARQUIVOS.md; cinco passos em TESTAR.md;
referências e capturas em REVIEW.html. Runner protegido:
Tools/ValidateCombatShopRemake.ps1 -FullSuite -CaptureUI -BuildWindows.
Branch feat/combat-shop-remake-v0970; checkpoint anterior
checkpoint-before-combat-shop-v0970. Saves/ZIPs/checkpoints antigos não resetados.
