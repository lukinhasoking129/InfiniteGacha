# v0.59.0 — Praça, anexos e dormitórios

Regras e interfaces verificadas em 28/09/2026. A aprovação artística e testes
em aparelhos continuam separados. Resultados detalhados em `suite-results.json`.

- [validado] Branch `feat/base-plaza-v059`, checkpoint recuperável antes das
  mudanças. Compilação inicial/P02 e repetição intermediária passaram.
- [validado] Migração aditiva esquema de base 1, envelope 43, IDs preservados;
  `V059DomainChecks.Migration` passou, inclusive clones somente em memória
  do save pessoal/backup (6 heróis, 15 itens e 6 replays cada).
- [validado] Praça automática metade/maioria, XP da conta mais lento,
  limite de instalações Praça+1, ausência de ouro passivo.
- [validado] Seções físicas/ponte/navegação, câmera de visita, portão dimensional
  selado, visual do portão da Torre por nível. Capturas reais lv.1–10; teste
  de células e rota do residente quando a seção abre com Praça nível 2.
  Acabamento artístico não está aprovado (ver pendências abaixo).
- [validado] Casa de Banho e Saguão conectados, satisfação/estresse mecânicos
  com progressão por nível. Biblioteca de replays disponível no Saguão;
  encenação coletiva permanece parcial.
- [validado] Dormitório lv.3: 45 pessoas/dois pisos, inventário limitado,
  atribuição, desconforto por concentração, diferenças de conforto/móveis.
- [validado] Comida por piso, cozinheiro, Cafeteria conectada/qualidade por
  nível/ofício, ingredientes sem consumo indevido, básicos ilimitados.
- [validado] Política plebeu/nobre por origem, restrição por instalação/seção,
  impedimento de treino/trabalho/visita/refeição, protesto/esforço reais.
- [validado] Movimento e giro atômicos principal+anexos, ghost do conjunto,
  cancelamento, conservação de trabalhadores na Oficina.
- [validado] Pesquisa desbloqueia catálogo/customizador; posicionamento automático
  antes dela. Recomendação de trabalhadores reutilizada; ofício após Oficina.
- [validado] Materiais de construção +50% na nova coorte; trigo/carne novos
  somente nas diárias. Recompensas/goldens legados permanecem separados.
- [validado] Gestão em seis abas paginadas, PT/EN/pseudo, PC/TouchSim,
  dez resoluções 1280×720–3840×2160, incluindo 16:10/21:9 e proporções
  de telefone/tablet. 193 PNGs por provedor; 20.779 verificações de layout,
  raycast e rota por execução, sem truncamento/sobreposição detectados na gestão.
  Não é prova de todos os contextos antigos nem de notch em aparelho real.
- [validado] 136 verificações de regras novas; bot FTUE da nova coorte com
  35 checks, andares 1–4, 1.415 ticks e quatro replays reais. Golden P02
  e checksums de combate 1/5/10 idênticos. Referências não foram regravadas.
- [validado] Suíte completa: 65 execuções com código de saída 0, incluindo
  a base histórica de 505 checks. Depois dos ajustes finais, P02, regras,
  FTUE, PC/TouchSim, economia e build foram repetidos. Economia: 57.349
  verificações, hash histórico idêntico; não certifica as curvas novas.
- [validado] Build Windows final: sucesso, 0 erros, 0 avisos, 129.337.191 bytes,
  1 min 8,340 s segundo o BuildReport. Sem certificação de FPS desta base.
- [validado] ZIPs v0.59.0 gerados e inspecionados, sem Library/Temp/Logs/obj,
  builds temporários, save pessoal ou DOCX privado. Executável do ZIP igual
  ao build final por SHA-256. Manifesto em `FILES.md`, segurança em
  `SAVE_SAFETY.md`. Edição `-Final` incorpora esta documentação fechada;
  arquivos de pré-fechamento e versões anteriores não são sobrescritos.
- [pendente] Câmara de Conversão (P05); não encontrada implementação atual.
- [parcial] Mobiliário por tipo/qualidade, não posicionamento individual 3D.
  Pisos interiores não são visitáveis. Saguão sem cena coletiva dos heróis.
- [parcial] Validação de espaço cobre footprints/bordas/colisão/conectividade;
  não certifica a alcançabilidade de todas as portas para toda configuração
  possível. Reposicionar/girar continua necessário se uma passagem for fechada.
- [pendente] Aprovação artística das seções/novos anexos e avaliação humana
  das curvas/economia nova; nenhuma medição de FPS específica certificada.
- [pendente] Android/iOS em dispositivo: **não validado em dispositivo**.
  Não há aparelho, emulador, Mac ou conta Apple disponíveis.
- [parcial] Compatibilidade de save é para frente. Não abrir/gravar um save
  migrado com um executável antigo: ele desconhece os campos aditivos da base.
