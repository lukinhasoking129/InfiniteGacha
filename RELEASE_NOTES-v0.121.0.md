# 0.121.0 — preparação dos heróis Meshy, sem integração ainda

22/10/2026. Branch feat/hero-modules-v121. [parcial]. O jogo executável continua
0.120.1; esta nota versiona a preparação solicitada e não declara assets ativados.

## Retomada após liberação explícita de memória

- Revisão feminina Blender4.4.3: dez diagnósticos iniciais e13casos/28renders
  detalhados CPU. Fontes/colants preservados; não são animações aprovadas.
- Deformação parcial: axila/tórax esticam e joelho perde volume na flexão;
  mãos/polegares não certificados com arma. Não declarar rig pronta para produção.
- Primeira transferência experimental da calça no doador Meshy70 intermediário:
 2.105vértices,0sem peso, até4influências. Script protegido existente sem edição.
- ReimportaçãoFBX passou8.574asserções numéricas; encaixe reprovado nas nove
  imagens nativas por colant atravessando quadril/perna. Fora deAssets/build.
- Guardas mantidas: máximo observado47%commit/453MBprivados em133amostras atuais.
  Nova auditoria preservou3.364arquivos anteriores,64fontes e3ZIPs.
- Falhas do teste de retorno r01 e do encaixe r01/r02 preservadas. Teste corrigido
  para o mesmo zero, sem tolerância maior; encaixe r03 ainda não aprovado.

Estado, imagens e cinco passos: [RIG_FEMININA.md](Docs/0.121.0/RIG_FEMININA.md).

## Registro da fase leve anterior

- Fontes dos nove modelos e dois corpos com rig preservadas em novos destinos.
- Auditoria estática feminina70ossos/masculina36, pesos, hierarquia e matrizes;
  comparação com o kit42. Diagrama de bind, não render de deformação.
- 57asserts leves PASS; sintaxe de quatro scriptsPython verificada. NãoUnity.
- Plano por peça para encaixe/transferência, respeitando colants como base.
- Pedido técnico ao dono dos caminhos gráficos para contrato de corpo/armadura/PBR.
- Preservação3364arquivos anteriores+64fontes+3ZIPs, sem discrepâncias;8mapasPBR
  do rig idênticos aos dos corpos anteriores.

## Arquivos novos

- Tools/AssetIntegration/StageHeroModulesV121.ps1
- Tools/AssetIntegration/StageHeroRigsV121.ps1
- Tools/AssetIntegration/InspectHeroRigBinaryV121.py
- Tools/AssetIntegration/AuditHeroRigLightV121.py
- Tools/AssetIntegration/TestHeroRigLightV121.py
- Tools/AssetIntegration/ReviewFemaleRigV121.py (executado na retomada)
- Tools/AssetIntegration/VerifyHeroModulesLightV121.ps1
- Tools/AssetIntegration/ReviewFemaleRigDetailV121.py
- Tools/AssetIntegration/PrepareFemalePantsV121.py
- Tools/AssetIntegration/ReviewFemalePantsV121.py
- Tools/AssetIntegration/CheckHeroPantsRoundtripV121.py
- Docs/0.121.0/** e Docs/Requests/hero-modules-v121-graphics.md
- Esta nota; adendos em Docs/Licenses.md e Docs/Decisions.md.

Nenhum Assets/Scripts/Visuals, Assets/Art, Tools/Blender/URP, shader ou material
protegido editado. Sem mudança de regra, RNG, save, retrato, prefab ou gameplay.
No começo houve inspeção geométricaBlender dos pacotes SEMrig. Durante a restrição
leve não houve Blender/Unity/compilador/transferência. Depois da liberação explícita,
houve revisão/transferência Blender conforme acima; nenhum Unity ou integração.

## Pendente

Correções de deformação/encaixe e adequação ao esqueleto42/API protegida antes de
admitir ou ampliar peças. Demais transferências, trêsLODs/morphs, PBR/sockets/armas,
integração e domínio/PlayMode/regressão/migração/replays/build/dispositivos pendentes.
Não recuperar Docs/goldens removidos nem afrouxar guardas.0.121.0 continua
preparação, não versão executável integrada. Histórico leve: REVIEW.md.
