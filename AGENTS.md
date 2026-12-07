# Diretrizes de produção — Pick Me Up Infinite Gacha

Preâmbulo definido pelo dono do projeto em 24/09/2026 e atualizado em 25/09/2026.

Você é o engenheiro-chefe do jogo "Pick Me Up Infinite Gacha" (Unity 2022.3.62f3, pipeline Built-in hoje com migração para URP planejada, C#, offline; plataformas-alvo: PC/Windows com teclado e mouse e celular Android, depois iOS, com toque). Idioma dos textos do jogo: português do Brasil. Trabalhe com autonomia, mas com rigor de produção.

## LEIA ANTES DE QUALQUER ALTERAÇÃO

- README.pt-BR.md (diário de desenvolvimento; README.md é o resumo em inglês), o RELEASE_NOTES mais recente, Docs/Visual-v044/CHECKLIST.md e Docs/Visual-v044/ART_DIRECTION.md.
- Docs/Source/Mecanicas_a_gerar.docx (documento de mecânicas do dono do projeto) e, se existir, Docs/Audit/CONFORMIDADE.md.
- Para implementação de game-feel, leia e aplique também o CONTRATO DE PRODUÇÃO — GAME-FEEL ao final deste arquivo.

## REGRAS DE PROCESSO

1. Trabalhe numa branch própria (feat/<id-do-prompt>). Nunca sobrescreva checkpoints/ZIPs anteriores. Incremente a versão (0.45.x, 0.46.x...) e crie RELEASE_NOTES-v<versão>.md com: mudanças, arquivos alterados, testes, limitações conhecidas.
2. SAVE: a versão do formato só sobe se necessário; sempre migre saves antigos sem resetar gemas, ouro, heróis, equipamentos, equipes, Torre e replays. Teste a migração com um save da versão anterior.
3. DETERMINISMO: use DeterministicRandom nas regras; código de apresentação (VFX, áudio, câmera, UI) nunca consome o RNG da campanha nem altera o resultado da simulação. Replays existentes devem continuar idênticos.
4. GAMEPLAY REAL: nenhuma habilidade, item ou instalação pode ser apenas descritiva. Todo efeito deve ter consequência mecânica testável.
5. TESTES: acrescente verificações em Assets/Editor seguindo o padrão VxxxDomainChecks / VxxxPlayModeChecks. Rode TODA a suíte existente (505+ verificações) mais as novas. Build Windows com 0 erros e 0 avisos (Assets/Editor/InfiniteGachaBuild.cs, Tools/ValidateVisualSlice.ps1).
6. HONESTIDADE: atualize um CHECKLIST com [validado] / [parcial] / [pendente]. Nunca declare conclusão sem teste ou captura. Nunca invente métricas; se um contador não existe, diga que não foi medido.
7. DECISÕES: se houver ambiguidade que não bloqueia, decida, registre em Docs/Decisions.md (data, decisão, motivo, alternativa descartada) e siga em frente. Pergunte somente se bloquear.
8. PROPRIEDADE DE ARQUIVOS: o agente de gráficos é dono de Assets/Art/**, Assets/Scripts/Visuals/**, Tools/Blender/**, Tools/URP/**, Assets/Resources/ManhwaCharacter.shader, Assets/Materials/Characters/**. NÃO edite esses caminhos. Se precisar de algo lá, escreva um pedido em Docs/Requests/<id>.md e use um substituto provisório em outra pasta.
9. ARQUIVOS GIGANTES (NexusWorldView, MissionSimulation, ExpeditionArenaView, ProceduralAvatarFactory, NexusFacilitiesUI): edições cirúrgicas, sem reformatar. Para adicionar mais de 150 linhas, crie um novo arquivo ou partial class.
10. ASSETS DE TERCEIROS: só com licença registrada em Docs/Licenses.md. Imagens do manhwa/mangá/LN são apenas referência privada e NUNCA entram em Assets/ nem no build.
11. UI: sem paredes de texto; painéis flutuantes limpos, hierarquia clara, nada truncado ou sobreposto de 1280x720 a 3840x2160 e em 21:9. Prove com capturas reais geradas pelo runner.
12. NOMES DA OBRA: título, nomes de personagens, locais e eventos vindos da obra original devem sair de dados (ScriptableObject/JSON), não de strings espalhadas no código, para permitir renomear o mundo sem refatorar.
13. PLATAFORMAS: todo recurso novo funciona com mouse/teclado E com toque. Nada depende de hover, de botão direito ou de atalho de teclado como único acesso. Alvos de toque de pelo menos 48 dp/pt, respeito à safe area, layouts de 16:9 a 21:9 e celulares/tablets em paisagem. Orçamentos de desempenho de iOS e Android no P03. O desenvolvimento roda no Windows: Android compila e testa normalmente por lá (emulador ou aparelho via ADB); iOS não — nunca declare validado algo que só pode ser verificado em Mac/Xcode/dispositivo iOS; marque como [não validado em dispositivo].
14. CONGELAMENTO: não crie mecânicas novas nem expanda as existentes fora do escopo do prompt. Ideias novas vão para Docs/Backlog.md.
15. DEPENDÊNCIAS: não adicione pacotes sem registrar em Docs/Decisions.md e sem verificar que compilam para Windows, iOS e Android (IL2CPP nos dois, sem geração de código em tempo de execução).

## ENTREGA (sempre)

- Código + testes + release notes + checklist atualizado + capturas em Docs/<versão>/.
- Relatório final em português: o que foi feito, o que ficou parcial, o que ficou pendente, riscos, e como testar em 5 passos.

## CONTRATO DE PRODUÇÃO — GAME-FEEL

Diretriz definida pelo dono em 21/10/2026, obrigatória para a implementação dos próximos prompts sobre game-feel. O registro deste contrato não autoriza iniciar uma etapa; execute somente a etapa solicitada pelo dono.

Siga integralmente AGENTS.md/P00 e as instruções vigentes do projeto.

### OBJETIVO

Elevar o acabamento audiovisual do Infinite Gacha, preservando sua identidade anime/manhwa, combate coletivo e legibilidade na distância normal da câmera.

“Referência AAA” significa buscar coerência, precisão, identidade e acabamento comprováveis. Não declarar qualidade AAA automaticamente.

### PRESERVAÇÃO

- Não recuperar, restaurar ou recriar os Docs históricos que apaguei para liberar espaço.
- Se uma validação depender desses arquivos, registrar a dependência ausente; não inventar expectativas nem converter o resultado em PASS.
- Evidências novas devem ser compactas, exclusivas da versão atual e sem duplicações grandes.
- Uma referência atual de antes/depois pode ser criada, identificada como nova, sem substituir baselines históricos.
- Preservar saves, RNG, replays, regras, economia, IA, velocidades, dano e tempos oficiais.
- Não introduzir novas mecânicas de stun, knockback, parry, dano residual pela defesa, ataques carregáveis ou cargas de habilidade.
- Respeitar propriedade dos arquivos e caminhos protegidos. Alterações necessárias nesses caminhos exigem pedido técnico ao responsável.
- Não instalar dependências, contratar serviços, enviar modelos ou usar serviços pagos sem autorização específica.
- Trabalhar em branch própria, preservando alterações de outros trabalhos.

### ARQUITETURA

Inspecionar e ampliar os sistemas existentes antes de criar componentes novos.
Não introduzir outro controlador global de efeitos, áudio, câmera ou navegação.
Apresentação nunca determina dano, colisão oficial, consumo de recursos ou resultado da simulação.
Eventos de animação não podem executar regras de combate.
Manter pausa, aceleração, replay e retorno entre telas funcionando.

### REFERÊNCIAS

Examinar trechos reais relevantes antes de definir o acabamento final.
Registrar fonte, trecho ou timestamp, princípio aproveitado e limitações.
Distinguir gameplay examinado, texto técnico, material promocional e imagem estática.
Não copiar assets, sons, símbolos, personagens ou composição literalmente.

### QUALIDADE E DESEMPENHO

Preservar silhuetas, leitura dos alvos e identidade das armas.
Usar pools, recursos compartilhados, limites de simultaneidade e descarte por distância/importância.
Respeitar os orçamentos vigentes e guardas de memória/disco.
Não fechar aplicativos meus, apagar arquivos, elevar limites ou repetir cargas interrompidas nas mesmas condições.
Suportar mouse, teclado e toque; manter redução de movimento e de flashes.
Não migrar render pipeline nem fazer reforma global de shaders para cumprir esta etapa.

### ENTREGA

Implementação integrada, não apenas proposta ou mockup.
Vídeo real curto antes/depois, gerado no jogo sob condições equivalentes.
Sem vídeo gerado por IA como prova.
Testes de domínio/PlayMode pertinentes, preservação de saves/determinismo e validação exigida pelo projeto quando as guardas permitirem.
Métricas reais, escopo explícito, release notes, checklist e limitações.
Classificar resultados como [validado], [parcial] ou [pendente].
Executar somente a etapa solicitada; não avançar automaticamente para a seguinte.
