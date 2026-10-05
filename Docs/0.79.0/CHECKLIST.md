# v0.79.0 — Checklist de arma guardada

- [validado] Checkpoint v0.78.0 preservado; branch própria.
- [validado] Leitura do preâmbulo, README, notas, checklist/direção visual,
  DOCX completo e auditoria histórica.
- [validado] Compilação/linha de base Gacha PASS 505 antes das alterações.
- [validado] Revisão de todas as 57 entradas e diff restrito a Chakram/Grimório;
  motivos no CSV; 14 permitidas e 43 bloqueadas incluindo None.
- [validado] Domínio PASS 392: equipar, bloqueio sem mutação, filtro,
  empunhadura, vínculo pessoal e posse única; migração/reload isolados.
- [validado] Erro e orientação PT/EN com chakram, testes PT/EN/pseudo.
- [parcial] Tradução EN gerada por IA aguarda revisão humana.
- [validado] PlayMode percorre Preparar → Arma Guardada → Equipar → Confirmar;
  mouse/toque simulado PASS 17 headless / PASS 23 gráfico (com raycast).
- [validado] 62 métodos headless distintos aprovados; P02 idêntico; P21
  PASS 57.552 com hash histórico preservado. Testes antigos de porte mantidos.
- [validado] Duas capturas reais 1536×864 e inspeção visual do estado/slot;
  galeria REVIEW.html. Save e backup pessoais preservados.
- [parcial] Ícone legado do Chakram é genérico, não um disco; arte não foi
  redesenhada neste pedido. Débito registrado no Backlog, sem ocultá-lo.
- [validado] Build Windows Succeeded, 0 erros / 0 avisos; executável em
  Builds/InfiniteGacha-v0.79.0-Windows. Evidência em build-result.txt/HostChecks.
- [pendente] Android/iOS [não validado em dispositivo]; sem hardware disponível.

## Como testar em cinco passos

1. Abra `Assets/Scenes/GachaDemo.unity`, continue uma conta com um herói em equipe.
2. Tenha um Chakram no inventário e abra **Preparar** na equipe desse herói.
3. Toque/clique **ARMA GUARDADA**, escolha Chakram e confirme a prévia.
4. Veja o Chakram no rótulo do slot; reabra a lista e confira **EQUIPADO**.
5. Salve/reabra: o slot permanece. Arcos longos não aparecem na seleção;
   tentativa direta pelas regras falha com orientação de armas compactas.

Para QA sem mexer no save pessoal, use `Tools/ValidateStoredWeapons.ps1`.
`-CaptureUI` é opt-in; o watchdog não relaxa os limites de RAM/commit.
