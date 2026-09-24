# Validação da revisão v0.44.1

Executada em 23/09/2026, Unity 2022.3.62f3, Blender 4.4.3, Intel UHD.
Todos os runners Unity usaram `-infiniteGachaValidation`.

| Verificação | Resultado |
|---|---|
| Compilação C# / importação de modelos e 12 clips | Passou |
| Regras existentes do jogo | 505 verificações passaram |
| Rig, UVs, LODs, orçamento e 50 identidades determinísticas | Passou |
| Regressão da fábrica de avatares legada | Passou |
| Transição, duração de ataque, socket após IK, cabo na palma e prioridade de morte | Passou |
| Abas / base / construção / mapa contínuo / NavMesh / câmera | Passou |
| Nexus / cartas / virar / troca de equipamento / combate / retorno | Passou |
| Windows x64 | Sucesso, 0 erros e 0 avisos |
| Renderização no executável | Captura 1920×1080 não vazia, inspecionada |
| Save e backup do jogador | Hashes preservados |
| Arte pronta para lançamento | **Não certificada** |
| Ausência de clipping em qualquer combinação | **Não certificada** |
| 1080p60 em GTX 1060/RX 580 | **Não testado nesse hardware** |

Sequência reprodutível: `Tools/ValidateVisualSlice.ps1 -Version 0.44.1`.
Ela escreve os logs em `Logs/` (não distribuídos), relatórios pequenos em
`Docs/Visual-v044/` e um build em `Builds/InfiniteGacha-v0.44.1-Windows/`.
Os ZIPs de entrega não incluem Library, Temp, Logs, obj, ReviewWork ou o
projeto de validação URP. O ZIP do jogo contém o executável e seus dados;
o ZIP do projeto contém fontes Blender/Python/FBX e os assets Unity.

## Evidência visual

- `REVIEW.html`: comparação v0.44.0/v0.44.1, detalhes e integração.
- `Refinement/Animation-review.mp4`: 300 frames reais do controlador de
  apresentação. Não é benchmark nem filmagem de uma missão inteira.
- `Captures/Windows-review.png`: dois personagens no player compilado.
- `Captures/*gameplay.png`: fluxo em PlayMode. UI, ambiente e inimigos legados
  visíveis nessas capturas não foram refeitos nesta revisão.

## Preservação

```text
v0.44.0-VisualSlice.zip
305FBF8DA1C9B8251C84EAD30D36A8F1AE6F02D024382B68E5BE388BDDB9314B
Save
0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4
Backup
9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24
```

Nenhuma regra de progressão, economia ou combate foi alterada. Seeds e os
retratos antigos permanecem preservados; novos retratos usam o modelo atual.
