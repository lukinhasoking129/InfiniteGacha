# v0.116.0 — GAME-FEEL 01: peso e precisão dos impactos

Branch feat/gamefeel-01-impacts. Implementação integrada; aceite parcial.

## Mudanças

- Cinco perfis visuais de contato e fallback neutro, sobre a malha/pool existente.
- Brilho breve localizado sem trocar materiais ou iluminar todo o corpo.
- Zero não é mais chamado de imunidade sem informação oficial.
- Hit-stop global somente excepcional, breve e limitado; comuns não congelam todos.
- Orçamento favorece fatos importantes; crítico não duplica número/evento.
- Tremor direcional discreto, sem auto-aim ou acúmulo; restauração respeita jogador.
- Pausa conserva fila; efeitos OFF não reativam slash antigo; consulta de opções pura.
- Sem alteração de combate, economia, IA, RNG, equipamentos, animações ou save46.

## Verificação

[validado] Compilação do runtime;228 checks novos de domínio;362 checks na
captura PlayMode. Efeitos ON/OFF preservam estado/trace/replay dos andares1/2/5/20.
Auditoria:1.227 hashes inventariados intactos, inclusive saves pessoais.
MP4 real12s/720p decodificado, mesmos120 estados/eventos antes/depois.

[parcial] HUD/cenário encobrem contatos; sem áudio gravado. Não certificar cada
perfil, crítico ou qualidade artística pelo trecho. Referências técnicas oficiais
consultadas, mas vídeos não assistidos por falha de ferramenta. Não declarar AAA.

[pendente] Save/mobile adicional interrompido na inicialização pela guarda82%.
Recompilação final dos entrypoints adicionais não iniciada sem margem.
Suíte histórica/golden/build dependem de Docs removidos e não restaurados.
Resoluções maiores, taxa/FPS/GC por impacto, toque e aparelhos Android/iOS pendentes.

## Evidências e arquivos

- Docs/0.116.0/REVIEW.md: vídeo, limites e teste em cinco passos.
- CHECKLIST.md, DIAGNOSTICO.md, REFERENCIAS.md e METRICAS.md nessa mesma pasta.
- ARQUIVOS.md lista alterações novas versus estado compartilhado.
- HostChecks, Domain, ManagedCompile, Comparison e Preservation guardam resultados reais.

Sem novas dependências, serviços pagos, recuperação de Docs históricos ou
alteração em caminhos do agente gráfico. Tentativas falhas não apagadas nem
transformadas em PASS. O trabalho não avança para GAME-FEEL02 automaticamente.
