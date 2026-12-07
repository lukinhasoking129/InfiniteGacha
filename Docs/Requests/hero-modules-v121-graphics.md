# Pedido técnico — corpo/armadura/material externo dos heróis / v0.121.0

Status: **autorização restrita concedida pelo dono nesta conversa em22/10/2026**:
"eu autorizo pode prosseguir", em resposta ao pedido dos três scripts abaixo.
Permite adequar somente esses três scripts protegidos ao contrato descrito.
Assets/Art, outros Assets/Scripts/Visuals, Tools/Blender/URP, shaders e materiais
protegidos continuam fora da autorização. Nenhum chat/agente externo acionado.

Atualização0.121.1: contrato implementado no fluxo existente e validado em
Unity (1.212asserções +505núcleo;707PlayMode no candidato). O bloqueio de API
descrito abaixo foi resolvido; não há novo pedido de autorização para esses três
scripts. Encaixe/deformação/admissão dos novos corpos/peças continuam gates
distintos e parciais. Provas e escopo em ../0.121.1/REVIEW.md.

O dono forneceu nove peças Meshy e dois corpos com rig. Colants são base, não
armadura equipada. Inspeção estática: feminino70ossos, masculino36, kit42; nenhuma
correspondência por nome. Nenhuma substituição entrou no jogo.

Atualização após liberação de memória: revisão nativa feminina e transferência
experimental de uma calça no doador Meshy70 executadas. Axila/tórax e joelhos
exigem revisão de deformação; encaixe da calça r03 reprovado por interseções.
Nada admitido emAssets/build. Provas: ../0.121.0/RIG_FEMININA.md.
O PASS numérico de pesos/roundtrip não resolve o contrato protegido abaixo.

### Escopo técnico a autorizar pelo responsável

- `Assets/Scripts/Visuals/ModularCharacterDefinition.cs`: contrato explícito por
  corpo-base compatível/material por peça, sem reordenar índices antigos.
- `Assets/Scripts/Visuals/ModularCharacterView.cs`: aplicar esse contrato no
  fluxo existente, sem impor kit.surface às peças PBR nem perder sockets/LODs.
- `Assets/Scripts/Visuals/CharacterVisualProfile.cs`: seleção explícita e estável
  de corpo/variante, se necessária; nenhuma mudança do sorteio/seed/save antigo.

Autorização posterior do dono registrada acima. Integração ainda depende do
contrato testado E de derivados com encaixe/deformação aprovados. Não editar FBXs mestres,
shaders, materiais protegidos ou clips novos como consequência desta solicitação.

## Limites confirmados na fonte

- `ModularCharacterView.Initialize` atribui `kit.surface` aos renderers do Model;
  `MakeSocketPiece` faz o mesmo com rosto/cabelo. `ModularSkinnedAttachments`
  também substitui todos os materiais por um único material do kit.
- `ModularCharacterDefinition` tem variantes de corpos e catálogos esparsos de
  roupa/rosto/cabelo; não fornece corpo/armadura arbitrária por attachment.
- O gate de bind e os ossos esperados são fundamentais; não serão relaxados para
  aceitar Bone_### ou ossos homônimos em poses incompatíveis.

## Capacidade solicitada, após revisão dos derivados

1. Forma aprovada de fornecer corpo-base derivado compatível com o rig/clips do
   kit, preservando acessórios/sockets, montaria e fallback por raça/gênero/porte.
2. Material por peça/submesh ou descrição equivalente explícita para PBR Meshy,
   sem contaminar arma/fonte/paleta global nem duplicar material por instância.
3. Armadura leve externa vinculada à família oficial, com cobertura do corpo e
   prioridade previsível sobre top/lining, sem nova regra de equipamento.
4. Inclusão das três listas reais deLOD no LODGroup existente, sem grupos concorrentes.
5. Seleção por dados com índices estáveis e fotografia persistente preservada;
   nenhuma expansão silenciosa do RNG de geração de heróis antigos/replays.

Enquanto o contrato é resolvido, inspeção/protótipos ficam em AssetSources e
Docs/0.121.0, não ativos na campanha. Não criar uma cópia divergente do sistema
protegido ou um override global apenas para obter uma captura.
