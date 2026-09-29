# v0.60.0 — Progressão, Conversão e treinamento

## Mudanças

- Câmara de Conversão anexa à Síntese, com proteção de favoritos/equipes/itens
  e confirmação explícita. Consome definitivamente o herói em Espírito básica.
- Pedra de Evolução Intermediária: Avanço Menor + Espírito básica, necessária
  em ★2→★3. Salão conectado obrigatório; nível não reseta.
- Três candidatas de classe baseadas no histórico/armas/atributos/habilidades.
  Adiamento persistido e mudança determinística após dias; classes ≠ funções.
  Escolha influencia crescimento/combate, não apenas descrição.
- Curvas em JSON, caps 10/20/99, EXP crescente por estrela. Referências ★1
  nv.9 e ★2 forte nv.15 reproduzidas por subidas reais; progressão já obtida
  não é reduzida na migração. Síntese: atributos /2, cap dois; EXP residual
  uma por estrela do material, relevância de herança/self-skill preservada.
- Campo: seleção de alunos por botões, treino de armas/guarda/mobilidade por
  recursos sem EXP, físico solo de 120 s, pesos, vagas ocupadas por timers,
  excesso de força com perda de INT. Instrutor/duelo no nv.3; sem cura acelerada
  dos alunos no Campo. Compatibilidade de pares/high-level skills preservada.
- Avisos de nova habilidade/combinação dirigidos por GameEventBus.
- Save 43→44 protege novos tipos de materiais contra binários antigos.
  Migração conserva campanhas/equipes/itens/replays; coorte de progressão 1
  não é instalada nos snapshots históricos. Nenhum pacote novo.

## Arquivos e validação

Novos: `Assets/Scripts/Progression/*`, `NexusFacilitiesUI.Progression.cs`,
catálogo `Content/v1/progression.json`, tabelas `Localization/Progression`,
`V060DomainChecks*`, `V060PlayModeChecks*`, `V060ContentBuildGate`.
Integrações cirúrgicas nos saves, treino, classe, síntese, eventos e base.
Manifesto: `Docs/0.60.0/FILES.md`. Checklist e provas: `Docs/0.60.0/`.

Validação em 29/09/2026:

- Suíte inteira: 69 execuções, nenhuma falha, incluindo as 505 verificações
  históricas. P02: hashes/trilhas/replays dos andares 1/2/5/10/20 idênticos.
- P05: 201 checks de domínio. UI: 8.718 checks por provedor (mouse/toque
  simulado), 272 capturas reais, dez resoluções, PT/EN/pseudo-loc.
- Bot FTUE da nova coorte: 35 checks, 1.481 ticks, quatro missões reais.
- Migração somente-leitura e hashes do save/backup pessoal preservados.
- Gate econômico histórico renovado: 57.349 checks. Não certifica a economia
  da nova coorte até o andar 100.
- Windows final: sucesso, zero erros/avisos, 129.389.511 bytes. P02 e domínio
  repetidos após restaurar fins de linha; build intermediário rejeitado pelo
  gate de frescor, depois renovado sem mudar limites/goldens. Relatório em
  `Docs/0.60.0/VALIDATION.md`.

## Limitações

Acabamento gráfico da nova Câmara/campo/instrutor está em pedido separado;
pastas protegidas não foram alteradas. Distribuição de sete habilidades da
referência é fixture autorada, não garantia de gacha. Atributos/classes antigos
são preservados; podem estar fora da curva nova. Economia/mortalidade 1–100
nova não certificada. Loop de preguiça/medo da síntese ainda pendente.
EN por IA/revisão humana pendente; nomes procedurais preexistentes parcialmente
em PT-BR. Timer UTC não é proteção completa contra adulteração do relógio.
Android/iOS [não validado em dispositivo]; nenhum aparelho disponível.
Benchmark curto do Editor ainda caro; GPU indisponível no contador, 60 FPS
no executável/hardware mínimo não certificado. Nenhuma sessão de uma hora
foi realizada nesta versão. Rolagem dos testes de UI é programática, não
validação de gesto/DPI real. A aprovação artística permanece separada.

## Como testar em cinco passos

1. Carregue cópia v0.59.0 e confira moedas/níveis/equipes/itens/replays.
2. Conecte Conversão à Síntese, escolha herói livre/não favorito/desequipado
   e confirme o consumo permanente em Pedra do Espírito.
3. No Salão conectado, fabrique Avanço Menor e Intermediária. Avance ★2 nv.20.
4. Escolha classe ou adie; nível não reseta, função não muda, opções podem
   mudar após dias. Confira descrição e atributo favorecido.
5. No Campo nv.3 designe instrutor, treine armas em grupo, físico solo com
   pesos e teste duelo consentido. Runner isolado `Tools/ValidateVisualSlice.ps1`.
