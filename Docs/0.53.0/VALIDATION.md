# Validação P13

## Reproduzir

1. `CombatFxProfileEditor.PrepareBatch` cria/valida o perfil original e material.
2. `V053DomainChecks.RunBatch`: golden P02, relógio visual, simulação on/off dos andares
   1/2/5/10/20, trilhas/replays, migração aditiva e saturação dos dois perfis.
3. `V053PlayModeChecks.RunBatch`: configurações em três idiomas/cinco resoluções,
   captura de 150 quadros antes e depois; hashes antes/depois da apresentação por quadro.
4. `Tools/EncodeCombatReview.py` pelo Blender background: dois MP4 de 5 s/30 FPS.
5. `Tools/ValidateVisualSlice.ps1 -Version 0.53.0`: toda a suíte e build Windows;
   `Tools/BuildAndroid.ps1 -Version 0.53.0 -Format APK` e `-Format AAB`.

Todos os processos Unity devem receber `-infiniteGachaValidation`; fixtures isolados,
sem tocar no save real. Nenhum ZIP/checkpoint anterior é substituído.

## Interpretação das provas

- `determinism.csv`: simulações independentes on/off com tick fixo; estado, trilha
  tática e reprodução do replay comparados. Não executa navegação nativa de cena.
- `video-state-Before/After.json`: mesmos estados lógicos gravados de uma simulação
  com NavMesh; o segundo vídeo reproduz esses estados e os fatos HeroHit/CriticalHit.
  Cada quadro também verifica que a apresentação não escreve no estado recebido.
- A amostra de sete categorias de números e o aviso de Compostura aos quadros 35/65
  são estímulos de QA de apresentação. Não são novas habilidades/dano de veneno no save.
- `valemural-fixture.csv`: contadores reais da missão especial e atores ativos.
  Os 500 guardas e 3.240 inimigos continuam simulados de forma abstrata, como antes.
- `vfx-budget-*.csv`: rajada adversarial de 3.740 pedidos por quadro durante 50 quadros.
  Demonstra limites de pool/emissão, não FPS de 3.740 modelos renderizados.
- Capturas de proporção móvel são renderizações Unity no Windows. Não são capturas
  de Android/iPhone/iPad reais. Não demonstram FPS, temperatura ou memória em aparelho.

## Diagnóstico observado

A primeira captura encontrou divergências de caminho entre duas execuções nativas:
`TacticalNavMeshRuntime` expira cache por relógio real. Por isso a comparação de arte
usa reprodução do mesmo estado gravado. Não foi alterada a navegação do jogo.
Uma inicialização de MaterialPropertyBlock no construtor foi movida para o uso no
main thread. Falhas originais ficam nos logs; não são filtradas da validação final.

A arena mantém o adapter ProceduralAvatarMotion/CharacterPresentationBudget do
P03 para não perder o LOD/cadência de personagens distantes. O fallback explícito
para módulos sem adapter usa o mesmo relógio. O budget agora reconhece rollback
do relógio visual (troca de opção/reinício), sem aguardar o prazo da sessão anterior.
Teste de PlayMode verifica avanço e congelamento real de PoseUpdates.

## Fechamento

Suíte completa: 46/46 métodos aprovados (suite-results.json). Build Windows:
Succeeded, zero erros/avisos (build-result.txt). O domínio P13 foi repetido em
`Logs/v0530-domain-seal.log` depois da última correção de relógio: 279 verificações,
com resultado atual em domain-results.txt. A captura final tem 628 verificações,
pico de 78 partículas / 27 emissões por quadro e 29 impactos reais apresentados.

APK e AAB Android IL2CPP ARM64: Succeeded, zero erros/avisos em ambos;
relatórios android-apk-result.txt/android-aab-result.txt. Nenhum deles foi
executado em aparelho ou emulador. iOS **[não validado em dispositivo]**.

ExecutableSmoke usa o runner anterior de jogo completo para conferir execução
e capturas do player. Não é certificação de FPS em hardware-alvo: GPU local
Intel UHD, teste curto/offscreen e processo de domínio Unity em paralelo no
início. Métricas desse smoke não devem ser usadas como baseline controlada.
