# Checklist — v0.78.0

- [validado] Inventário de todos os quatro focos e caminhos solo/grupo,
  físico/pesos/instrutor/duelo; atividades especializadas separadas.
- [validado] Tabela antes/depois em `../Balance/TREINO.md`.
- [validado] 40.935 checks novos: tipos, atributos, famílias, habilidades
  mistas, fusões, mana/mentais, origens, parceiro, solo, custo/EXP e reload.
- [validado] Lotes com zero violações do currículo (`training-batch.csv`).
- [validado] Baseline anterior preservada, sem sobrescrever checkpoint.
- [validado] Comparação da mesma amostra posterior: Mobilidade passou de
  512/512 candidatos praticando arma para 0/512; zero avanços de arma/mental.
- [validado] 60 métodos headless: nenhum resultado final falhou. Gacha PASS
  505, calibração/treino anteriores aprovados, P21 PASS 57.552 e P02 idêntico.
- [validado] Build Windows Succeeded, 0 erros / 0 avisos; log e relatório
  em `HostChecks/20261004-205245-InfiniteGachaBuild-BuildWindowsBatch`.
- [validado] Save pessoal/backup: SHA256 antes/depois idêntico. Formato 46;
  ganhos antigos não removidos, jobs existentes retomam após reload.
- [validado] Nenhuma arte protegida, pacote ou arquivo de input preexistente editado.
- [pendente] Capturas e suíte gráfica geral: continuam suspensas pelo dono;
  este recorte não cria tela nova. Sem alegar aceite gráfico por testes de domínio.
- [pendente] Android/iOS [não validado em dispositivo]. Sem aparelho/Mac disponíveis.
- [parcial] Traduções EN adicionadas: revisão humana pendente no REVIEW.csv.

## Como testar em cinco passos

1. Abra um save de teste e o Campo. Focos: Físico, Guarda, Mobilidade, Armas.
2. Treine Mobilidade em um herói que também conhece espada/Compostura:
   só mobilidade pode avançar; prática de espada não aumenta.
3. Equipe espada+escudo. Guarda pratica escudo/defesa, Armas pratica ambos.
   Troque para arco: não deve refinar espada. Sem armas, deve orientar sem cobrar.
4. Treine em dupla compatível; confira refinamento/fusão apenas da disciplina
   escolhida. Skill nv.4+ não deve subir em treino solo.
5. Reinicie o save de teste e execute `Tools/ValidateTrainingMapping.ps1
   -FullSuite -BuildWindows`. Consulte `TESTES.md`; não use o save pessoal para QA.
