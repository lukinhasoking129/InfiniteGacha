# Loja de Combate — refino v0.97.1

## Antes, comprovado na captura v0.97.0

`../0.97.0/Captures/Books-PC-1920x1080.png` é a evidência anterior existente,
não uma baseline reexecutada nesta etapa. Ela mostra cabeçalho global e título
local repetidos, uma faixa de instrução permanente, contagem em outra faixa,
retrato muito pequeno, glifos abstratos e consulta repetindo nome/preço/estado.
A confirmação anterior também repete Cancelar no cabeçalho e no rodapé.

## Mudanças

| Problema | Aplicação integrada |
|---|---|
| Catálogo começa baixo | Cabeçalho único local; saldo, ajuda e configurações preservados. Contagem junto às abas, sem faixa instrutiva permanente. |
| Destinatário pouco evidente | Bloco próprio, retrato maior, nome separado dos metadados e ações Trocar/Ver ficha. Seleção continua por ID. |
| Ícones abstratos/repetidos | 19 desenhos vetoriais originais por produto: livros por disciplina e presentes com silhuetas próprias. Estojo e ferramentas não compartilham o mesmo desenho. |
| Cartas sem hierarquia | Ilustração central, nome antes da categoria, preço/estado separados e seleção com acento discreto. |
| Controles concorrentes | Visualização junto à busca; ordenação mostra o critério atual; Limpar só aparece com filtros. |
| Consulta repetitiva | Identidade → efeito → situação do destinatário → custo. Explicação secundária recolhível. Recusa paga sempre visível. |
| Confirmação como formulário | Produto e destinatário associados visualmente, custo exato e saldo antes/depois; um Cancelar, foco seguro e atraso existentes. |
| Ação vaga | Comprar e ensinar/oferecer com custo; ainda abre revisão, nunca compra por seleção. |

O menu compartilhado antigo é coberto somente enquanto a loja está aberta.
Seus serviços continuam sendo chamados; nenhuma tela externa foi redesenhada.
Os controles compartilhados da assistente são temporariamente incorporados à
loja pelo mecanismo já usado pela Base, restaurados ao sair.

## Preservação

11 livros e oito presentes oficiais. Nenhuma alteração em CombatShopRules,
CombatShopProjection, CombatShopSession, preço, efeito, chance, geração ou save46.
Previews permanecem read-only; nenhum retrato é recapturado pela loja. Ícones
não criam modelos, câmeras nem RenderTextures. Malha vetorial só reconstrói
quando o Graphic fica dirty, não num laço periódico.

Seis livros com efeito contextual ainda não identificado permanecem avisados;
este refino não inventa gameplay para eles. Nenhum asset de terceiros ou pacote.
Nenhum caminho protegido de arte foi alterado. Acabamento ilustrado não é
declarado: são ícones originais vetoriais, não pinturas finais individuais.

As imagens móveis do runner são proporções em Windows, não aparelhos.
Estado final das provas em CHECKLIST.md e TESTES.md; aprovação visual cabe ao dono.
