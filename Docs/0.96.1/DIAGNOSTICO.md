# Refino do HUD — v0.96.1

Entrada: captura do dono de 08/10/2026, não uma captura nova do runner.
Checkpoint: `checkpoint-before-base-hud-v0961` (36ba20f), branch
`feat/base-hud-polish-v0961`. Fontes v0.96.0 preservadas.

## Causas verificadas

- BuildCamera criava um RT fixo 1024×640, ampliado pelo RawImage para qualquer
  formato de tela. Além da perda de nitidez, o aspecto fixo distorcia a projeção.
- ResidentLabel e rótulos de construção usavam TextMesh inclinado em 35°, com
  caracteres pequenos dentro do mesmo RT. Os residentes tinham texto sempre
  visível, independentemente da preferência de rótulos das construções.
- WorldStoryDock era um Canvas separado com botão grande sem integração ao HUD.
- Câmera tinha quatro ações permanentes com peso semelhante à navegação principal.
- Recursos, ajuda e identidade eram dois blocos independentes; objetivos usavam
  uma frase técnica sem entrada clara para preparar a equipe.

## Mudanças de apresentação

- Um cabeçalho com identidade, níveis distintos, moedas com glifos e utilidades.
  Fonte ampliada/viewport estreito recebe segunda linha de utilidades.
- Histórias integra Mais e preserva os predicados anteriores de acesso. Sem
  histórico/contador de notificação inventado. O dock antigo é incorporado.
- Câmera abre os handlers atuais de movimento/zoom/giro/centralização. Dois
  controles periféricos: Câmera e Ocultar/Mostrar HUD.
- Próximo especial nomeado, consulta das três metas oficiais e atalho Preparar.
- RT acompanha aspecto físico do viewport, com limites PC/mobile por qualidade.
  Recriação apenas quando as dimensões efetivas mudam, verificação a cada 0,5 s.
- Rótulos horizontais com fundo e contraste; selecionado primeiro, opcionais
  limitados a 12 e suprimidos quando se sobrepõem. Nenhum texto sobre todos os
  residentes por padrão. TextMesh legado continua como dado de atividade, oculto.
- Acentos seletivos, botões secundários discretos, glifos originais de moeda e
  histórias; retrato único da assistente existente, fotografado e liberado.

Não foram modificados modelos, terreno, shaders protegidos, rotinas, NavMesh,
economia ou regras. A imagem ainda pode revelar limitações da arte preexistente.

## Preservação inicial

Save e backup pessoais: SHA256
`589B1B0AE596F8DB02C8ACFEA2F8C8DD7AF4DE10A912989185AC27E10CDB7501`.
Golden histórico: `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Esse save difere do hash da entrega anterior; é o estado encontrado no início
desta tarefa e não foi restaurado nem sobrescrito. Envelope permanece 46.

Compilação inicial e intermediária managed: ambas assemblies, sem diagnósticos.
Aceite gráfico/build e desempenho exigem provas separadas no CHECKLIST.
