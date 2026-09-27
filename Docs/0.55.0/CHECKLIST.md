# v0.55.0 — P17

Estado por evidência. Não confundir código implementado com aprovação artística.

- [validado] WorldSeed/perfil existente encontrado; reutilizado, não duplicado.
- [validado] Branch feat/world-identity-story-p17 e checkpoint recuperável
  checkpoint/p17-before-worlds-v054 (76d5ecc), sem sobrescrever entrega anterior.
- [validado] Decisão Trilha B registrada antes dos bancos; nomes/cenas originais.
- [validado] WorldIdentity schema 1, bancos versionados, culturas/temas/pesos,
  locais únicos e quatro tiers, amostragem de 200 seeds (V055DomainChecks).
- [validado] Migração da cópia real v41 preserva economia/heróis/itens/andares/
  replays. Hashes pessoais de principal e backup iguais aos iniciais.
- [validado] Cadência 5/10 e multiplicadores existentes; biomas por mundo;
  manter registros imutáveis, sem reroll ao rejogar.
- [validado] Doze templates ★3–6 em três mundos, nomes/raça/cultura resolvidos,
  classes/atributos/slots estáveis; IDs de prévia isolam caches entre mundos.
- [validado] Nove papéis ★3–5 integrados ao destaque de gacha dentro da raridade;
  taxa/garantia não alteradas. ★6 não invocável continua preservado.
- [pendente] Ligar os três templates ★6 ao avanço de heróis; não há nova taxa.
- [validado] Domínio das oito cenas: escolhas reais, log, pular, retomada e
  memorial sem ressurreição (24 casos / três mundos).
- [validado] Dados persistidos de pessoa/andar não mudam com locale PT/EN;
  facção/panteão originais no briefing, snapshot/checksum estáveis.
- [validado] Interface das oito cenas por mouse e toque simulado: 2.007
  verificações por provedor, 90 capturas por execução, três mundos. Raycasts
  reais, escolhas, velocidade, skip, log, evento de recusa e painel de taxas.
- [parcial] Proporções móveis no Windows não certificam toque/safe area/densidade
  em aparelho; alvos medidos no teste são unidades da referência do Canvas.
- [pendente] Dublagem e retratos exclusivos; slots/gancho P12 implementados.
- [pendente] Salão de Memórias; só registro/gancho e log, sem construir instalação
  fora deste escopo.
- [pendente] Ambientação completa P14 por paleta/tema e geometrias raciais novas;
  identidade sugerida + moldura de diálogo, kit atual/fallback preservado.
- [validado] Bíblia narrativa, regras do gerador, dificuldade, inspector e
  validador de conteúdo; validador executado no build.
- [validado] Golden master P02 idêntico: andares 1, 2, 5, 10 e 20, trilha e replays.
- [validado] Suíte completa: 53 execuções aprovadas, nenhuma falha.
- [validado] Build Windows: 0 erros/0 avisos, 129.157.978 bytes (build-result.txt).
- [validado] APK Android IL2CPP ARM64: 0 erros/0 avisos, 511.821.718 bytes.
- [validado] Executável Windows: runner legado de seis cenários concluído,
  capturas não vazias e CSV/JSON em Windows-smoke; não testa as cenas P17 no player.
- [parcial] Desempenho não certificado: Nexus-12 mediana 39,68 ms neste Intel
  UHD no executável/offscreen. Metas de hardware e dispositivos não comprovadas.
- [não validado em dispositivo] Android/iOS: sem aparelhos/Mac/conta Apple.
- [pendente] Aprovação narrativa/artística e revisão humana do EN.

História específica nova cobre andares 1–10. Os arcos legados 11–100 e o título
histórico do projeto não são uma revisão geral de propriedade intelectual;
publicação exige revisão própria desses elementos.
