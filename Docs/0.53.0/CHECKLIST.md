# P13 — impacto e legibilidade / v0.53.0

Status de trabalho. Só os relatórios desta pasta confirmam as verificações.

- [validado] Checkpoint da v0.52.0: `checkpoint/p13-before-impact-v052`; branch própria.
- [validado] `IPresentationTime` exclusivo da apresentação; hit-stop por família de arma,
  câmera lenta, interpolação/animação comandadas pelo relógio visual, sem alterar Time.timeScale.
- [parcial] Shake limitado, zoom dramático e flash via MaterialPropertyBlock; revisão em capturas.
- [parcial] Números TMP em pool: normal, crítico, vital, veneno, sangramento, cura e imunidade.
  Prefixos distinguem categorias sem depender exclusivamente de cores.
- [parcial] Arcos/trilhas por família de arma, poeira, faíscas, sangue estilizado e estilhaços.
  Não são trilhas amarradas aos sockets reais da lâmina; pedido ao dono dos gráficos registrado.
- [parcial] Nove famílias visuais de elementos, intensidade por rank. O evento SkillCast não
  contém skillId/elemento; o fallback usa afinidade, efeito do equipamento e função conhecidos.
- [validado] Aviso de habilidade nova no PlayMode; reconhecimento read-only de fusões.
  O exemplo de aviso nas capturas é um estímulo de QA, não uma skill adquirida no save.
- [parcial] Telegraph somente do windup já comprometido, maior para comandante; marca do objetivo protegido.
- [parcial] Quase-morte, morte, golpe final de chefe e Berserk usam drama limitado;
  o debuff após Berserk continua sendo a regra existente, não um novo efeito mecânico.
- [validado] PC: 768 vivas, 96 emitidas/quadro, 32 números. Perfil móvel: 256/32/16.
  Fila de eventos: 128. Uma malha compartilhada de partículas; culling e redução por distância.
- [validado] Configurações PT-BR/EN/pseudo-loc: efeitos, reduzir tremor/câmera lenta,
  reduzir flashes e sem sangue; preferências aditivas no formato 41.
- [validado] Suíte completa: 46/46 métodos; build Windows: zero erros e avisos.
- [validado] Domínio P13 final: 279 verificações; PlayMode: 628 (907 ao todo).
- [validado] APK e AAB Android IL2CPP ARM64: zero erros e avisos em ambos.
- [pendente] Execução Android em aparelho/emulador não disponível; build não certifica desempenho.
- [validado] Dois vídeos reais antes/depois, com a mesma sequência lógica gravada;
  300 quadros verificam que a apresentação não escreve no estado fornecido.
- [validado] 628 verificações de PlayMode; avanço/congelamento das poses e limites de pool.
- [validado] Save real e backup mantiveram seus hashes SHA-256 iniciais; formato 41.
- [validado] Fixture Valemural: 500 aliados/3.240 inimigos abstratos, 10 heróis/12 inimigos ativos.
- [validado] Golden P02 preservado; comparação independente on/off e replay no domínio.
- [pendente] Determinismo com navegação nativa sob cargas diferentes: cache legado por relógio real.
- [pendente] Certificação FPS/temperatura/memória em hardware-alvo e Android real.
- [pendente] iOS **[não validado em dispositivo]**; sem Mac/conta Apple Developer/aparelho.
- [pendente] Revisão artística final dos efeitos e trilhas pelo dono do projeto.

## Limites deliberados

Sem alteração de dano, cura, mortes, habilidades, comandos, seed ou RNG de campanha.
Veneno/imunidade têm categoria de apresentação preparada; não foi criada uma regra
de veneno/imunidade que não existia. Ferrugem continua na apresentação existente dos
equipamentos. Nenhum modelo/shader/fonte protegido foi editado.

O NavMesh legado expira cache usando Time.unscaledTime. Duas simulações nativas
separadas sob cargas diferentes não são uma prova de determinismo. O vídeo compara
reprodução dos mesmos estados/eventos; `determinism.csv` compara regras e replays
sem um NavMesh de cena, seguindo o golden P02. Essa dependência anterior está registrada
como risco, não escondida nem corrigida mudando regras fora deste escopo.
