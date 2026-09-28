# Entrega — v0.59.0

Pacotes finais no diretório raiz:

- `InfiniteGacha-v0.59.0-Final-VisualSlice.zip` — projeto Unity, código,
  dados, ferramentas e documentação. Abrir com Unity 2022.3.62f3.
- `InfiniteGacha-v0.59.0-Final-Windows.zip` — executável Windows.

Os ZIPs de pré-fechamento sem o sufixo `-Final` foram preservados. Os finais
incorporam o checklist fechado, sem mudar o código/build já validado.
Não incluem Library, Temp, Logs, obj, builds temporários, pastas de símbolos
DoNotShip, save pessoal ou o DOCX privado de mecânicas.

## Provas

- `suite-results.json`: 65 execuções, todas com exit 0. Suíte histórica
  contém os 505 checks iniciais; novos testes têm relatórios próprios.
- `base-domain-checks.txt`: 136 checks de base/migração.
- `headless-results.txt`: 35 checks, andares 1–4 e quatro replays reais.
- `PC/checks.txt` e `TouchSim/checks.txt`: 20.779 checks cada e 193 PNGs
  por provedor, total 386. Matrizes de seis abas, três idiomas, dez resoluções.
- `build-result.txt`: 0 erros/0 avisos, BuildReport final.
- `../Economy/v0.59.0/result.json`: 57.349 checks históricos e hash
  determinístico preservado, sem certificação das novas curvas econômicas.
- `SAVE_SAFETY.md`: checkpoint, migração e SHA-256 do save/backup intactos.
- `REVIEW.html`: galeria navegável de capturas reais, não mockups.
- `FILES.md`: todos os arquivos/cena criados e modificados.

## Testar em cinco passos

1. Faça uma cópia da campanha antes de jogar. Abra o executável final ou
   `Assets/Scenes/GachaDemo.unity`. A base existente deve conservar construções,
   heróis, moedas, itens, equipes e replays. **Não grave o save migrado com
   uma versão anterior do jogo.**
2. Selecione Praça → Gestão. Melhore metade das instalações para nv.2 e
   a maioria para nv.3. Observe Praça, XP da conta e seção nova ao desbloquear.
3. Leve Dormitório ao nv.3: capacidade 45/dois pisos. Em Gestão, atribua
   moradores e compare concentração, camas/sofás e políticas de acesso.
4. Conecte Cafeteria, Banho e Saguão ao Dormitório ou a seus anexos.
   Após Oficina, escolha um cozinheiro por piso; use carne/trigo das diárias,
   altere os filtros e sirva a refeição. Abra gravações pelo Saguão.
5. Com Pesquisa de Performance 1, mova/gire o principal: anexos acompanham
   a prévia. Cancele, depois confirme em posição válida; teste colisão e
   visita à nova seção. A suíte pode ser repetida com
   `Tools/ValidateVisualSlice.ps1 -Version 0.59.0` em PowerShell.

## O que não está concluído

Câmara de Conversão depende do P05. Interiores/pisos não são visitáveis em
3D; móveis têm tipo/qualidade, sem posicionamento individual. Saguão não tem
encenação de moradores assistindo juntos. Novas seções/anexos usam geometria
provisória, sem aprovação artística; pastas gráficas protegidas ficaram intactas.

A validação espacial não prova toda porta alcançável em toda disposição:
se uma passagem for fechada, girar/reposicionar ainda é necessário.
Não há nova certificação de FPS nem playtest humano do equilíbrio. EN aguarda
revisão humana. Android/iOS: **não validado em dispositivo** (sem aparelhos,
emulador, Mac ou conta Apple disponíveis). `CHECKLIST.md` separa esses estados.
