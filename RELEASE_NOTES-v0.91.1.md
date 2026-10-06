# v0.91.1 — REMAKE 01 / revisão de hierarquia da coleção

06/10/2026. **Entrega parcial, não aprovação visual final.**
Branch `feat/hero-roster-polish-v0911`; segurança em `5aa9fcb` com tag
`checkpoint-before-hero-roster-polish-v0911`. Saves e checkpoints anteriores
não apagados nem substituídos; formato do save continua 46.

## Mudanças

- Coleção com prioridade de espaço; resumo limitado/recolhível e em drawer no
  toque/viewport pequeno. Preferência incluída nas visualizações nomeadas.
- Controles compactos e text-aware; tabs com indicador; escopo não duplicado
  como etiqueta; paginação no cabeçalho e scrollbar mouse discreta.
- Grid calcula altura disponível e metadados de texto; não esconde nome,
  estrelas/nível, classe, função/equipe dentro do rodapé da carta.
- Moldura metálica original simplificada, borda de seleção e medalhão vetorial
  fora do centro do rosto. Favorito separado; classes continuam identificadas
  por texto, sem confusão entre classe e função.
- Resumo com identidade pequena, atributos em células e ações contextuais
  reais. Ficha completa/3D próximas da identidade; funções/liderança preservadas.
- Fotografias fixas somente reenquadradas em UI, sem recaptura por filtro,
  tamanho ou equipamento. Um modelo selecionado sob demanda, nenhum por carta.
- Nome padrão de equipe não duplicado; nome personalizado nas seções/resumo.
- Rebind estável evita remedição/regeração de texto ao rolar; filtro não destrói
  a consulta/preview. Fontes/pseudo e mudança de input/escala recalculam layout.
- Nenhum pacote/asset externo, regra de gameplay, RNG ou código de arte protegido
  alterado. Request artístico separado, não declarado resolvido.

## Arquivos

Lista completa em `Docs/0.91.1/FILES.md`; detalhes de decisões em
`Docs/Decisions.md`. Textos novos PT/EN e revisão humana EN registrada.

## Testes / limitações

- Compilação gerenciada runtime/Editor: 0 erros/0 avisos (não build Windows).
- 3.845 checks leves de geometria/preferências reais + 727 estruturais.
- Novos V0911DomainChecks/PlayMode e runner para fonte final preparados.
- Unity abortado em 5,54 s pelo guard: memória 79%→81%, exit 125. Sem
  capturas pós-alteração, execução PlayMode/suite completa/P02 ou build.
- UI/GC/FPS/GPU/player NÃO medidos; testes leves não substituem certificação.
- Aparência/pose/material dos retratos segue com responsável gráfico. Não
  aprovar o remake apenas porque compila. Mobile [não validado em dispositivo].

Evidência/checklist/teste em cinco passos: `Docs/0.91.1/`.
