# Prompts de concept art — autômatos, Nexus e remake dos heróis
20/10/2026 · Documento de produção visual, sem alterações no jogo.

## O que foi conferido

- [validado por leitura] `WorldGenerationRules.BasicEnemyName`: Sentinela autômata, Construto de ferro e Drone rúnico. `EnemyVariant.SiegeAutomaton`: Autômato de cerco. Os nomes básicos não comprovam três modelos/IA distintos. O fluxo atual ainda usa fallback humanoide; não encontrei resolução Meshy específica para essa família.
- [validado por leitura] `Assets/Resources/Content/v1/buildings.json`: 28 registros = 22 visíveis ativos + Portão oculto do catálogo + 5 aposentados. Ativo aqui significa filtro de catálogo, não disponibilidade imediata em qualquer campanha.
- [validado por leitura] Heróis: 8 raças, 6 papéis; 2 bases anatômicas, 6 rostos, 10 cabelos, 12 tops, 6 inferiores e 3 botas embutidos; 3 shells de armadura.
- [validado por leitura] Cabelo e rosto externos por socket; roupa externa por esqueleto compartilhado. Índices esparsos preservam peças antigas; geração padrão não passa automaticamente a usar novidades.
- [parcial] Direção artística proposta. Nenhuma imagem foi gerada, nenhum teste visual novo foi executado e nenhuma compatibilidade 3D foi certificada por estes textos.
- [pendente] Aprovar conceitos, gerar malhas, conferir encaixe/material/rig, criar LODs e testar animações antes da integração.

## Como usar, em cinco passos

1. Comece por B01/B02 e dois looks H01/H05. Escolha e aprove UMA linguagem visual antes de gerar todo o catálogo.
2. Gere cada bloco abaixo separadamente: ele já é um prompt completo em inglês. Não peça uma prancha com várias alternativas na imagem destinada ao Meshy.
3. Nas variações, forneça a imagem aprovada como referência e preserve proporções, paleta, pose e câmera. Use uma imagem por vista, sem personagens duplicados.
4. Para heróis modulares, gere as peças C/F/T/P/S separadamente usando o corpo aprovado como referência. Não espere que um personagem completo venha desmontado em módulos.
5. Guarde a imagem original e os arquivos gerados. Antes de integrar, revisar escala, eixos, pivot, material, pesos, LODs e animações no projeto. Não substituir mestres nem sortear novos estilos automaticamente.

## Direção comum e limites

Adultos de fantasia anime/manhwa, anatomia convincente e silhuetas legíveis; sem chibi, armadura absurda ou detalhe fino que desaparece na câmera. Pele/tecido/couro foscos, metal legível, brilho rúnico só em áreas pequenas. Roupas práticas em todas as anatomias, não “bikini armor”. Identidade original, sem personagens, símbolos ou trajes copiados de obras.

Cores podem mudar no shader: priorize formas diferentes, não dezenas de modelos iguais com outra cor. Um concept não estabelece contagem de triângulos, topologia, pivot, rig ou bind poses. Pedir “game ready” na imagem não torna uma malha pronta.

Cabelo/rosto rígidos não resolvem expressão facial, fios longos ou tecido. Para roupas, a transferência geométrica de pesos já documentada não corrige proporção, topologia ruim, saias amplas, capas, material incompatível nem cria os morphs de porte. Refazer o corpo inteiro também não preserva automaticamente animações antigas: manter esqueleto e interfaces aprovados é prioridade.

Os prompts de look completo são referências de direção. Armas continuam assets separados. As sugestões arquitetônicas não autorizam novas instalações, efeitos de produção, interiores navegáveis ou mudanças nas regras.

## Navegação

1. Autômatos (4)
2. Nexus ativo (22)
3. Portão separado (1)
4. Nexus aposentado/opcional (5)
5. Corpos-base (2)
6. Looks/arquétipos (8)
7. Rostos (6)
8. Cabelos (10)
9. Tops (12)
10. Inferiores (6)
11. Botas (3)
12. Armaduras visuais (3)
13. Raças adicionais (7)

Total: 89 prompts individuais. Não é recomendação de gerar todos de uma vez.

## 1. Autômatos — quatro propostas visuais

Os três primeiros nomes existem na geração de nomes; não são três classes mecânicas independentes. O Autômato de cerco é uma variante real. Todos os desenhos abaixo são propostas de arte, não novos ataques. Alturas sugeridas não são medidas atuais do jogo. O Drone desta primeira leva é terrestre: não pressupõe voo, lasers ou projéteis novos.

### A01 — Sentinela autômata

```text
Original dark-fantasy mechanical creature for an anime/manhwa 3D strategy RPG. A disciplined bipedal rune-powered sentinel, about 1.8 meters tall as an art target, balanced human-like proportions, a narrow faceless visor, a protective chest shell and segmented forearms. Clear elbow and knee hinges, ordinary five-finger gripping hands, practical broad feet, restrained surface wear. No weapon fused to either hand. A single complete unarmed character, full body in a neutral low A-pose, both feet grounded, arms slightly separated from the torso, palms and mechanical thumbs correctly oriented, joints exposed enough to understand articulation. Ancient iron, restrained aged brass, ceramic inserts and a few cyan rune inlays; no modern electronics, no guns, no cannons, no wings. Clean cel shading, clear medium-scale forms, thin crisp contours, readable silhouette from an elevated combat camera, neutral even studio lighting, plain white background, three-quarter front view with minimal perspective, generous padding, nothing cropped, no labels or watermark.
```

### A02 — Construto de ferro

```text
Original dark-fantasy mechanical creature for an anime/manhwa 3D strategy RPG. A stocky bipedal iron construct, about 2.1 meters tall as an art target, a broad rectangular chest, low center of gravity, thick articulated legs, overlapping blunt armor plates and large but functional gripping hands. Visibly heavier than the sentinel without spikes or oversized shoulder pads hiding its joints. No weapon fused to its body. A single complete unarmed character, full body in a neutral low A-pose, both feet grounded, arms slightly separated from the torso, palms and mechanical thumbs correctly oriented, joints exposed enough to understand articulation. Ancient iron, restrained aged brass, ceramic inserts and a few cyan rune inlays; no modern electronics, no guns, no cannons, no wings. Clean cel shading, clear medium-scale forms, thin crisp contours, readable silhouette from an elevated combat camera, neutral even studio lighting, plain white background, three-quarter front view with minimal perspective, generous padding, nothing cropped, no labels or watermark.
```

### A03 — Drone rúnico — terrestre

```text
Original dark-fantasy mechanical creature for an anime/manhwa 3D strategy RPG. A compact agile ground-based bipedal rune drone, about 1.4 meters tall as an art target, a small rounded armored torso, a recessed central optical slit, slim articulated arms and reverse-looking armor panels over normal forward-bending humanoid knees. Two stable feet and two functional five-finger hands; no floating, no rotors, no digitigrade skeleton, no separate orbiting parts. A single complete unarmed character, full body in a neutral low A-pose, both feet grounded, arms slightly separated from the torso, palms and mechanical thumbs correctly oriented, joints exposed enough to understand articulation. Ancient iron, restrained aged brass, ceramic inserts and a few cyan rune inlays; no modern electronics, no guns, no cannons, no wings. Clean cel shading, clear medium-scale forms, thin crisp contours, readable silhouette from an elevated combat camera, neutral even studio lighting, plain white background, three-quarter front view with minimal perspective, generous padding, nothing cropped, no labels or watermark.
```

### A04 — Autômato de cerco

```text
Original dark-fantasy mechanical creature for an anime/manhwa 3D strategy RPG. A heavy bipedal siege automaton, about 2.7 meters tall as an art target, a reinforced chest with a recessed rune core, broad shoulder armor, powerful articulated limbs and very stable feet. An intimidating compact silhouette with reinforced gripping hands suitable for separately equipped melee weapons, not built-in guns or a new ranged attack. Keep knees, elbows and wrists mechanically plausible. A single complete unarmed character, full body in a neutral low A-pose, both feet grounded, arms slightly separated from the torso, palms and mechanical thumbs correctly oriented, joints exposed enough to understand articulation. Ancient iron, restrained aged brass, ceramic inserts and a few cyan rune inlays; no modern electronics, no guns, no cannons, no wings. Clean cel shading, clear medium-scale forms, thin crisp contours, readable silhouette from an elevated combat camera, neutral even studio lighting, plain white background, three-quarter front view with minimal perspective, generous padding, nothing cropped, no labels or watermark.
```

## 2. Nexus — 22 entradas visíveis do catálogo

A base indicada é a ocupação da grade, não uma dimensão em metros. Cada prompt preserva sua proporção: 1x1 e 2x2 são quadrados; 2x1 é retangular; 3x3 é um complexo. O desenho é proposta visual; não implementa interiores visitáveis nem altera níveis. Gerar primeiro a versão inicial funcional. Anexos continuam peças separadas, salvo os dois complexos fundidos.

### N01 — Praça — NexusCore, grade 2x2

```text
An original fantasy Nexus settlement asset with a 2x2 proportional ground footprint. An open civic plaza, not a tower or castle: pale stone paving, a low central geometric rune medallion, four clear approaches, restrained brass edging and two small integrated seating alcoves. Low silhouette that leaves surrounding buildings readable. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N02 — Sala de Invocação — Altar, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact summoning pavilion with a clearly framed entrance, a circular ritual floor barely visible through the doorway, three short crystal pylons and a strong recognizable roof silhouette. A welcoming but mysterious arrival space, not a cathedral. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N03 — Câmara de Síntese — Temple, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact solemn ritual chamber with two matching inward-facing stone reliefs flanking a single central arch, balanced converging geometric motifs and a small recessed ritual chamber. No people, bodies, weapons, resurrection imagery or visible soul effects. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N04 — Salão do Avanço — AdvancementHall, grade 2x1

```text
An original fantasy Nexus settlement asset with a 2x1 proportional ground footprint. A broad ritual annex with a central sealed ceremonial doorway and a symmetrical row of small elemental stone recesses in its facade. More ceremonial than the synthesis chamber but visually related to it; no star icons or giant crystal tower. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N05 — Dormitório — Inn, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A modest inhabited dormitory building with a warm timber-framed facade, pale plaster, practical roof, several small windows and a clear front door. Compact level-one massing with obvious attachment points on its side walls for future annexes. No tavern signage. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N06 — Arsenal — Forge, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A secure equipment repository with a reinforced front door, broad shallow display niches containing a few simple weapon silhouettes, tidy storage shutters and solid masonry. No glowing furnace: it must read as an arsenal rather than the separate smithy. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N07 — Campo de Treino — TrainingGround, grade 2x1

```text
An original fantasy Nexus settlement asset with a 2x1 proportional ground footprint. A compact open training courtyard with a low timber fence, a packed-earth practice area, one simple wooden practice dummy and one short target stand. Keep equipment large and sparse; no crowd, arena grandstands, trophy or magical experience fountain. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N08 — Cafeteria — Refectory, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A warm communal dining annex with a broad service window, a short covered entrance, a small bread-shaped relief and a compact kitchen chimney. Related to the dormitory through matching materials, recognizable without written signs; no outdoor banquet or loose food collection. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N09 — Forja — Smithy, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A sturdy metalworking annex with one clear brick chimney, a recessed orange forge opening, an anvil visible under a small attached canopy and restrained tool shapes. Heat remains contained inside the furnace, no smoke cloud or fire obscuring the roof. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N10 — Carpintaria — Carpentry, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact carpenter annex with a simple timber truss, broad work opening, one integrated workbench and a short neatly stacked lumber rack fixed against the wall. A bow-shaped wooden blank may be visible as a large silhouette. No sawmill machinery or scattered tools. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N11 — Instalação de Reforço — ReinforcementFacility, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact equipment stabilization annex with a sturdy masonry shell, a recessed vertical clamping station and three small controlled rune-metal rings incorporated into the work bay. Visually distinct from the hot smithy and ordinary storage arsenal; no laser beam or floating equipment. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N12 — Oficina de Equipamentos — EquipmentWorkshop, grade 3x3

```text
An original fantasy Nexus settlement asset with a 3x3 proportional ground footprint. One coherent integrated equipment workshop complex organized around a small service courtyard: an arsenal entrance, a forge chimney, a timber carpentry wing and a rune reinforcement bay. Shared roof language and connected massing; four readable functions within a single contiguous building, not four separate objects. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N13 — Laboratório de Pesquisa Mágica — MagicResearchLaboratory, grade 2x2

```text
An original fantasy Nexus settlement asset with a 2x2 proportional ground footprint. A square arcane research building with a compact polygonal roof lantern, a reinforced study window, etched stone panels and a small ring-shaped instrument attached to the roof. Clear scientific study identity, not an astronomical observatory or potion shop. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N14 — Laboratório de Alquimia — AlchemyLaboratory, grade 2x1

```text
An original fantasy Nexus settlement asset with a 2x1 proportional ground footprint. A low alchemy annex with two broad ventilation stacks, a sheltered glazed work bay and one large enclosed copper distillation coil visible through the opening. Restrained teal glass accents and coherent masonry; no clouds, spill puddles or dozens of tiny bottles. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N15 — Biblioteca — Library, grade 2x1

```text
An original fantasy Nexus settlement asset with a 2x1 proportional ground footprint. A quiet scholarly annex with a pitched roof, tall narrow windows, a broad inviting doorway and one simple open-book stone relief. Two built-in shelf silhouettes visible in the shaded entrance, no giant book used as the entire roof and no written text. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N16 — Salão Mágico — MagicHall, grade 3x3

```text
An original fantasy Nexus settlement asset with a 3x3 proportional ground footprint. One connected magical research complex combining a central research hall, a low alchemy wing with copper vents and a library wing with tall windows. A shared small courtyard and restrained roof lantern unify the building; no sprawling wizard castle or huge disconnected towers. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N17 — Sala de Táticas — TacticsRoom, grade 2x2

```text
An original fantasy Nexus settlement asset with a 2x2 proportional ground footprint. A disciplined command-planning hall with a broad entrance, a modest polygonal roof, shuttered map windows and a simple abstract formation relief above the door. A large wooden planning table barely visible inside, no holographic screens, weapon shop or new military barracks. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N18 — Observatório de Rotas — route-observatory, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact route-survey building with a low lookout balcony, a small attached brass sighting instrument, a sheltered map station and a practical materials-return hatch. Exploration and route mapping rather than astrology; no rocket telescope or giant planetarium dome. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N19 — Salão de Memórias — MemoryHall, grade 2x2

```text
An original fantasy Nexus settlement asset with a 2x2 proportional ground footprint. A dignified memorial hall with a quiet central arch, paired portrait niches with blank panels, stone benches and one restrained eternal lamp protected in a recess. Solemn ivory stone and dark wood; no graveyard, corpse, skull pile, resurrecting figure or magical return portal. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N20 — Casa de Banho — BathHouse, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A compact bathhouse annex with a low tiled roof, a privacy-screen entrance, a small enclosed water cistern and two broad ventilation openings. Warm clean materials matching the dormitory. No people, exposed bathers, outdoor pool complex or large steam cloud. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N21 — Saguão — Lounge, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A welcoming common-room annex with wide windows, a covered entrance, a built-in bench niche and a broad recessed blank viewing panel visible through the doorway. Warm timber and stone, quiet social space rather than a throne room, cinema or tavern. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### N22 — Câmara de Conversão — ConversionChamber, grade 1x1

```text
An original fantasy Nexus settlement asset with a 1x1 proportional ground footprint. A sober sealed ritual annex with a heavy central door, inward-pointing geometric reliefs and a small closed stone receptacle beneath a recessed rune emblem. Related to the synthesis chamber but clearly more austere. No people, torture devices, skulls, coins, resurrection imagery or visible magical effects. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

## 3. Portão — peça separada do catálogo visível

TowerGate existe, mas está catalogHidden=true. Serve ao acesso físico; não o tratar como mais um prédio livremente comprável.

### N23 — Portão do Espaço-Tempo — TowerGate, grade 2x1

```text
A wide freestanding fantasy space-time gateway, rectangular 2x1 proportional footprint, two solid limestone pylons joined by a restrained segmented brass arch, embedded teal rune channels and a clear unobstructed walk-through opening. Closed inactive state with the empty center fully visible; no opaque portal surface, vortex, particles or ground island. Preserve room for a separate runtime portal effect. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

## 4. Nexus — cinco entradas aposentadas, opcionais

Storage, Residence, Garden, Watchtower e CombatShop estão retired=true no JSON atual. Não gastar geração nelas antes das ativas. Estes prompts são reserva artística; não reativam as construções nem prometem defesa futura funcional.

### O01 — Armazém — aposentado

```text
A compact square fantasy warehouse with a broad double door, one small loading awning and large reinforced storage shutters, built-in crate reliefs, simple robust roof and no forge chimney. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### O02 — Residência — aposentada

```text
A small square fantasy civilian residence with a modest pitched roof, a clear front entrance, two cozy windows and restrained domestic detail, distinct from the larger communal dormitory. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### O03 — Jardim de Éter — aposentado

```text
A small square enclosed fantasy garden asset with low stone edging, a single shaped shrub, a broad stone bench and a shallow dry ornamental rune basin. Sparse readable vegetation, no glowing mist, water simulation or floating plants. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### O04 — Torre de Vigia — aposentada

```text
A compact square fantasy watchtower with a solid stone base, timber upper lookout, broad open observation windows and a modest slate roof. Short practical height and stable proportions, no siege gun or new defensive weapon. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

### O05 — Loja de Combate — aposentada

```text
A compact square fantasy skill-book shop with a broad counter window, an attached cloth awning and one simple book relief, a few large shelf silhouettes behind the counter. No weapon racks, giant coins, written signs or magical vending machine. Shared Nexus architecture: pale limestone, warm dark timber, blue-gray slate roofs, restrained aged brass and small teal rune accents, original anime/manhwa 3D game style, clean cel shading and thin crisp outlines. Design for recognition at a distant elevated gameplay camera, not chibi and not a miniature toy. One complete self-contained architectural asset only, elevated orthographic three-quarter view, all roof and foundation edges visible, plain white background, neutral even lighting, no cast shadow baked into the design, no terrain island, surrounding city, people, text, labels, watermark, particles or cinematic effects. Generous padding, nothing cropped.
```

## 5. Heróis — corpos de referência, não substituição automática do rig

Duas anatomias-base suportam combinações de rosto, cabelo, roupa e equipamento. Gênero/identidade do herói não deve ficar preso a uma roupa ou função; o jogo tem também a identidade NãoBinário, enquanto o perfil visual atual só distingue duas bases por bool female. Os prompts são referências, não certificação de rig. Use depois imagens do corpo atual para compatibilidade real. A pose de repouso do kit é um A baixo, braços quase ao lado do tronco, NÃO T-pose nem A de 45°.

### B01 — Corpo humano — anatomia masculina

```text
An adult human male base character with balanced athletic proportions, natural shoulder width, a believable jaw and neck, practical hands and feet, no exaggerated bodybuilding. Bald head and no facial hair, wearing a plain opaque close-fitting neutral-gray reference undersuit with no armor, belt, boots, pockets or accessories. Preserve clear shoulder, elbow, wrist, hip, knee and ankle landmarks. Suggested concept height around 1.8 meters, not a scale requirement for the existing rig. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### B02 — Corpo humano — anatomia feminina

```text
An adult human female base character with balanced athletic proportions, strong believable limbs, natural torso proportions, practical hands and feet, no exaggerated sexual features. Bald head and no makeup, wearing a plain opaque close-fitting neutral-gray reference undersuit with no armor, belt, boots, pockets or accessories. Preserve clear shoulder, elbow, wrist, hip, knee and ankle landmarks. Suggested concept height around 1.75 meters, not a scale requirement for the existing rig. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

## 6. Heróis — oito looks completos para aprovar a direção

Os seis papéis atuais são Combatente (Vanguard), Vanguardeiro (Guardian), Duelista, Batedor, Arcanista e Apoiador. Acrescentei Novato e Artesão como propostas de aparência civil, não novas classes. Estes looks aprovam a direção; NÃO enviar o herói inteiro ao Meshy para depois esperar roupa/cabelo automaticamente separados. Cada função pode usar qualquer anatomia. As roupas não devem ser tratadas como estatística ou armadura equipada.

### H01 — Combatente — Vanguard

```text
An adult human male frontline combatant with short layered dark hair, a practical ivory linen shirt beneath a petrol-blue fitted doublet, reinforced charcoal trousers, a narrow leather belt and sturdy short boots. Determined mature face, balanced athletic build, modest expedition wear. A combat-ready person, not a heavily armored knight. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H02 — Vanguardeiro — Guardian

```text
An adult human female defensive vanguard with a compact braided hairstyle, a sturdy high-collar padded under-jacket, broad but mobile cloth shoulder shaping, reinforced fitted trousers and practical toe-capped boots. Calm alert expression and solid grounded build. No shield or permanently attached plate armor; protection will be equipped separately. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H03 — Duelista

```text
An adult human female duelist with a compact asymmetric bob, a fitted dark expedition doublet, a short split overskirt ending above the thighs, narrow cuffs, flexible fitted trousers and low practical boots. Agile poised silhouette without a dynamic fighting pose, open joints, no corset, exposed midriff or long dangling ribbons. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H04 — Batedor — Ranger

```text
An adult human male scout with a short swept-back haircut, a light travel jacket with a folded-down hood, close-fitting forearm cuffs, belted practical trousers and supple mid-height boots. One small flat belt pouch only, quiet forest-petrol accents and a watchful mature face. No bow, quiver, animal companion or sprawling cape. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H05 — Arcanista

```text
An adult human female arcanist with a compact high bun, an ivory fitted under-tunic and a dark indigo short split over-robe, tailored trousers, practical boots and minimal geometric brass trim. Clear scholarly silhouette, sleeves narrow at the wrists and hem above the knees, composed analytical expression. No staff, grimoire or floating spell. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H06 — Apoiador — Support

```text
An adult human male field supporter with soft short curls, a muted teal practical field coat ending at the upper thigh, a cream under-shirt, reinforced trousers, simple boots and one small clean supply pouch. Compassionate but capable mature face. Original secular expedition identity, no modern medical logos, clerical cross, glowing healing spell or fragile sandals. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H07 — Novato — aparência civil

```text
An adult human female new arrival with an ordinary short layered haircut, a simple cream shirt, a modest charcoal waistcoat, plain trousers and repaired ankle boots. Practical believable proportions, uncertain but attentive expression and subtle everyday wear. Not a child, hero celebrity or luxurious noble outfit. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### H08 — Artesão — aparência civil

```text
An adult human male expedition artisan with a tidy short haircut, rolled-but-fixed shirt sleeves, a close-fitting split leather work apron above the knees, plain reinforced trousers and sturdy toe-capped boots. The apron is practical and flexible, no loose hammer or tools fused to the hands. Mature competent face, original design rather than a new gameplay class. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

## 7. Rostos — seis formatos atuais

Use a cabeça/corpo aprovado como referência de imagem. Gere a mesma variante também na outra anatomia quando necessário; formato de rosto não define gênero nem raça. A peça rígida precisa encaixar no crânio/pescoço do kit; a imagem não cria o pivot nem garante esse encaixe. Nada de cabelo nesta etapa.

### F00 — Rosto oval

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. An oval face with a gently tapering jaw, balanced cheekbones and a rounded but defined chin. Mature features, not a childlike oversized cranium. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

### F01 — Rosto estreito

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. A narrow face with a slightly longer midface, slim jaw, subtle cheek planes and a restrained narrow chin. Avoid a skeletal or starved appearance. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

### F02 — Rosto quadrado

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. A square face with a broad defined jaw, balanced forehead and strong but believable chin. Avoid exaggerated block-like caricature. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

### F03 — Rosto de maçãs largas

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. A face with broad pronounced cheekbones, a balanced lower jaw and a slightly narrower forehead. Distinct side planes visible without cartoon swelling. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

### F04 — Rosto anguloso

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. An angular face with crisp brow and cheek planes, a defined jaw taper and a controlled pointed chin. Mature elegant anatomy, not needle-shaped features. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

### F05 — Rosto arredondado

```text
A single bald adult human head design for a modular anime/manhwa 3D RPG character. A rounded adult face with fuller cheek volume, a soft jaw contour and a short rounded chin. Clearly adult facial proportions, not chibi or infant features. Neutral relaxed closed-mouth expression, forward-facing level gaze, natural visible ears, practical nose, readable lips and brows, no hair, beard, jewelry, helmet or torso. Complete cranium, both eyes and a short clean neck interface visible, three-quarter view with minimal perspective. Preserve the proportions of the supplied approved base head rather than inventing a different head size. Sculpted planes, clean cel shading, thin crisp contours, neutral even lighting, plain white background, centered with padding, no text, no extra views.
```

## 8. Cabelos — dez estilos atuais, peças independentes

Cor é parametrizada no jogo: não gerar oito modelos iguais para oito cores. Os prompts usam cinza-carvão para mostrar forma. Cada cabelo precisa ser uma peça completa ao redor do couro cabeludo, sem cabeça incorporada. Caudas/tranças ficam curtas e compactas para o socket rígido. Hair9 abaixo é uma interpretação compacta; comprimento abaixo dos ombros requer outro tratamento/deformação e não fica garantido pelo socket.

### C00 — Hair0 — curto em mechas

```text
One standalone adult humanoid hairstyle mesh concept, short layered locks with a clear side part, a few broad forehead shapes and a tidy close-fitting nape. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C01 — Hair1 — médio assimétrico / até os ombros

```text
One standalone adult humanoid hairstyle mesh concept, a medium asymmetric layered cut, one side slightly longer, with tips stopping above the shoulders and no fringe covering either eye. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C02 — Hair2 — topete lateral

```text
One standalone adult humanoid hairstyle mesh concept, a short side-swept quiff with a strong curved crest and neatly tapered sides, volume concentrated above the forehead. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C03 — Hair3 — médio volumoso

```text
One standalone adult humanoid hairstyle mesh concept, a rounded medium-length voluminous cut formed by broad layered locks, compact side volume and a clean nape. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C04 — Hair4 — cauda presa

```text
One standalone adult humanoid hairstyle mesh concept, a swept-back hairstyle tied into one short thick compact ponytail high on the rear of the head, ending well above the shoulders. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C05 — Hair5 — coque alto

```text
One standalone adult humanoid hairstyle mesh concept, a tidy swept-back hairstyle gathered into one compact high bun, strong coherent bun volume and no dangling tendrils. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C06 — Hair6 — trança lateral

```text
One standalone adult humanoid hairstyle mesh concept, a side-parted hairstyle with one thick short side braid tucked beside the ear, braid ending near the jaw rather than hanging onto the chest. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C07 — Hair7 — duas caudas curtas

```text
One standalone adult humanoid hairstyle mesh concept, a hairstyle with two short thick low side tails close to the head, balanced readable silhouette, practical mature design rather than childlike ribbons. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C08 — Hair8 — curto arrepiado

```text
One standalone adult humanoid hairstyle mesh concept, a short upward textured hairstyle made from a few sturdy broad spikes, irregular but controlled silhouette, no needle-like strands. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

### C09 — Hair9 — camadas longas, versão compacta

```text
One standalone adult humanoid hairstyle mesh concept, a long-layered visual impression through overlapping rear locks, with the longest tips ending just above the shoulders, clear nape clearance and no sheet of hair resting on the back. A complete volumetric hair cap fitted to the supplied bald reference head, with a clear hollow scalp underside and a consistent scalp-base interface; head, face, ears and body must not appear in the output. Sculpted broad layered locks, solid readable volume, matte charcoal-gray hair without changing the design through color. Compact shape that leaves the eyes and ear clearance readable, suitable for a rigid head attachment, no floating strands, ribbons, ornaments, individual hair fibers or long thin tips. Anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with padding, no text or extra views.
```

## 9. Tops — doze estilos originais para o remake

Top0–5 são o grupo civil; Top6–11 o grupo usado como roupa de combate. Não confundir com armadura equipada. Gerar variante por anatomia usando o respectivo corpo de referência. Roupas devem ficar próximas da superfície para facilitar a transferência de peso. O pipeline automatiza pesos de peças alinhadas, não ajuste universal nem capas físicas.

### T00 — Top0 — camisa e colete

```text
A modular upper-body garment consisting of a cream long-sleeved linen shirt and a close-fitting petrol waistcoat, one coherent clothing asset, simple buttons, slim cuffs and a tidy hip-length hem. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T01 — Top1 — túnica partida

```text
A practical fitted long-sleeved tunic with a short split lower hem, shallow collar and a narrow reinforced center seam. The split panels end at the upper thigh and stay close to the hips. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T02 — Top2 — sobreveste civil

```text
A plain civilian over-tunic over a close-fitting under-shirt, short restrained side panels, modest neckline and simple functional tailoring, no armor or ceremonial decoration. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T03 — Top3 — avental de linho

```text
A sturdy cream linen work apron worn over a fitted shirt, broad simple shoulder straps and a split apron skirt ending above the knees. Keep the apron close to the torso and hips, no loose tools. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T04 — Top4 — avental de couro

```text
A dark brown practical leather work apron over a close-fitting charcoal shirt, broad reinforced front panel, simple straps and a short split hem above the knees. No hammer, glowing metal or dangling tool belt. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T05 — Top5 — gola de viajante

```text
A practical traveler shirt with a broad folded fabric collar framing the neck, close-fitting shoulders, narrow sleeves and a short layered hem. No scarf tail or long cape. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T06 — Top6 — gibão de batedor

```text
A fitted scout doublet with reinforced cloth panels at shoulders and elbows, subtle diagonal seam structure, narrow cuffs and a short split hem. Flexible clothing, not leather armor. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T07 — Top7 — túnica com manto

```text
A fitted expedition tunic with an attached short shoulder mantle lying close to the upper back and chest, mantle ending above the elbows. No free-hanging long cape or cloth touching the hands. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T08 — Top8 — sobreveste militar

```text
A disciplined military-style over-tunic with a clean vertical front, restrained contrasting piping, fitted sleeves and short split tabs at the hips. No insignia copied from a real army and no plate armor. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T09 — Top9 — gibão com capuz recolhido

```text
A tailored expedition doublet with a compact folded-down hood resting close around the back of the neck, slim sleeves and a practical high front opening. Hood not worn over the head. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T10 — Top10 — casaco de expedição

```text
A practical fitted expedition coat ending at the upper thigh, front and back movement slits, broad functional seams and slim wrist cuffs. No oversized pockets, dangling straps or long tails. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

### T11 — Top11 — sobreveste com manto

```text
A formal but practical battle over-tunic with a short split front and a close-fitting asymmetric shoulder mantle ending at the upper arm. Layered silhouette distinct from the ordinary tunic, no floor-length fabric. One garment only, fitted to the proportions and exact neutral low A-pose of the supplied approved adult base-body reference; the invisible fitting body must not appear. Both sleeves remain naturally open, cloth thickness and the neck, wrist and waist interfaces clearly defined. No head, skin, hands, trousers, boots, weapon or mannequin in the output. Restrained cream, charcoal and petrol fabric panels with clean recolorable regions, believable broad folds, no tiny printed patterns, loose cape or hanging chains. Original anime/manhwa 3D game style, clean cel shading and thin crisp contours, three-quarter front view, plain white background, neutral even lighting, complete object with generous padding, no text or extra views.
```

## 10. Inferiores — seis estilos atuais

Uma peça com duas pernas; manter separação geométrica. Não gerar botas junto. Usar as proporções e a pose do corpo aprovado. Cintos aqui são parte da roupa visual, não novos slots de equipamento.

### P00 — Bottom0 — calças ajustadas

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: plain fitted expedition trousers with a tidy waist, flexible knees and narrow ankle openings suitable for wearing inside boots. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

### P01 — Bottom1 — calças com cintas

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: fitted practical trousers with a few broad flat reinforcement straps sewn close to the thighs, no loose hanging ends or oversized belt loops. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

### P02 — Bottom2 — calças com joelheiras

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: fitted trousers with compact padded fabric knee patches shaped for flexion, not metal armor plates, narrow ankle openings. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

### P03 — Bottom3 — calções amplos

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: loose but controlled knee-length expedition shorts, broad upper-thigh folds and tidy hems, two separate leg openings, no exposed mannequin legs. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

### P04 — Bottom4 — calções com cintas

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: structured knee-length shorts with close-fitting broad side straps, reinforced seat panels and clean separated hems, no hanging pouches. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

### P05 — Bottom5 — calças reforçadas

```text
One standalone modular lower-body clothing garment for an adult anime/manhwa RPG character: durable full-length work trousers with doubled seat, knee and inner-leg panels, sturdy visible seams and flexible fitted ankles. Fit the supplied approved base-body reference in its exact neutral pose, waist-to-ankle length unless the design specifies shorts, both legs clearly separated with open waist and leg interfaces. The fitting body is invisible; no skin, torso, hands, shoes, weapon or mannequin. Controlled charcoal and muted petrol panels, broad believable folds, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, complete object centered with padding, no text or extra views.
```

## 11. Botas — três estilos atuais

Gere uma bota direita por imagem para conversão 3D, depois a esquerda usando referência coerente. Não pedir um par se a ferramenta fundir as duas. Espelhar é opção só quando a peça for realmente simétrica; fechos e ornamentos precisam conferir. Este prompt não garante peso no tornozelo/dedos.

### S00 — Boots0 — bota curta

```text
One single right boot for an adult fantasy RPG character, a practical ankle-height adventurer boot, close-fitting upper, one simple fastening and a flexible ankle crease. Anatomically correct human right-foot shape with clearly readable toe, heel, outer side and open ankle interface, a practical broad sole and low heel. The foot inside is invisible; no skin, leg, other boot, mannequin or floor base. Fit the supplied approved body proportions. Matte dark brown leather, restrained stitching and broad readable construction, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, outer three-quarter front view, neutral even lighting, plain white background, entire boot centered with padding, no text or extra views.
```

### S01 — Boots1 — bota de cano alto

```text
One single right boot for an adult fantasy RPG character, a fitted mid-calf travel boot with a broad folded top edge and simple side fastening, no oversized flared cuff or high heel. Anatomically correct human right-foot shape with clearly readable toe, heel, outer side and open ankle interface, a practical broad sole and low heel. The foot inside is invisible; no skin, leg, other boot, mannequin or floor base. Fit the supplied approved body proportions. Matte dark brown leather, restrained stitching and broad readable construction, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, outer three-quarter front view, neutral even lighting, plain white background, entire boot centered with padding, no text or extra views.
```

### S02 — Boots2 — bota com biqueira

```text
One single right boot for an adult fantasy RPG character, a sturdy ankle boot with one modest dull-steel toe cap and reinforced heel leather, flexible ankle and no attached full-leg greave. Anatomically correct human right-foot shape with clearly readable toe, heel, outer side and open ankle interface, a practical broad sole and low heel. The foot inside is invisible; no skin, leg, other boot, mannequin or floor base. Fit the supplied approved body proportions. Matte dark brown leather, restrained stitching and broad readable construction, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, outer three-quarter front view, neutral even lighting, plain white background, entire boot centered with padding, no text or extra views.
```

## 12. Armaduras — três shells visuais existentes

O kit resolve famílias para ArmorLight, ArmorMedium e ArmorHeavy. Não são todas as taxonomias possíveis de armadura, mas os três shells atuais. Aprovar o look completo primeiro; geração/admissão de proteção que cobre várias articulações exige subdivisão/skin compatível. Sem inventar novas regras ou bônus.

### R01 — ArmorLight — couro / acolchoado

```text
A practical light armor torso shell made of fitted layered leather over a visible close-fitting padded lining, modest shoulder coverage and flexible segmented waist tabs. Slim joint-safe silhouette, no giant spikes or long coat. One armor assembly displayed fitted to an invisible adult human reference body in the exact low A-pose of the approved kit, full assembly visible with clear joint gaps and practical neck, wrist and waist interfaces. No head, skin, hands, weapon, shield, mannequin or floor base. Distinct readable leather, cloth and metal surfaces, restrained ivory, charcoal, petrol and aged brass palette, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, centered with generous padding, no text or extra views.
```

### R02 — ArmorMedium — lâminas e couro

```text
A practical medium armor shell with compact overlapping metal lamellae over dark leather, articulated waist sections, modest shoulder protection and clearly separated elbow clearance. Not a solid metal barrel, no long cape. One armor assembly displayed fitted to an invisible adult human reference body in the exact low A-pose of the approved kit, full assembly visible with clear joint gaps and practical neck, wrist and waist interfaces. No head, skin, hands, weapon, shield, mannequin or floor base. Distinct readable leather, cloth and metal surfaces, restrained ivory, charcoal, petrol and aged brass palette, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, centered with generous padding, no text or extra views.
```

### R03 — ArmorHeavy — placas

```text
A practical heavy armor look with a shaped ivory-steel breastplate, compact articulated pauldrons, segmented fauld and coordinated fitted leg protection with clear knee and ankle articulation. No exaggerated body width, wings, enormous shoulders or spikes. One armor assembly displayed fitted to an invisible adult human reference body in the exact low A-pose of the approved kit, full assembly visible with clear joint gaps and practical neck, wrist and waist interfaces. No head, skin, hands, weapon, shield, mannequin or floor base. Distinct readable leather, cloth and metal surfaces, restrained ivory, charcoal, petrol and aged brass palette, original anime/manhwa 3D game style, clean cel shading, thin crisp contours, three-quarter front view, neutral even lighting, plain white background, centered with generous padding, no text or extra views.
```

## 13. Sete raças além da humana — referências de identidade

Essas raças já existem; não são sete mecânicas novas. Use os corpos e roupas aprovados, não crie sete rigs incompatíveis. Asas/caudas abaixo já têm precedentes visuais na autoria do kit; o prompt não certifica física, voo ou novos ossos. Produzir os traços raciais separados só depois de aprovar o conjunto.

### E01 — Anão

```text
An adult dwarf adventurer with shorter stature, broad balanced torso, strong practical hands, compact limbs and a mature expressive face, wearing the approved simple expedition outfit. One tidy compact beard for this male version; no axe, huge belly or comic caricature. Preserve a clearly humanoid joint layout. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E02 — Silvano

```text
An adult sylvan adventurer with a slightly taller slender humanoid build, distinct long tapered ears, calm mature facial planes and the approved simple expedition outfit. No horns, antlers, bark skin or new animal limbs. Hair leaves the ear roots visible. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E03 — Feérico

```text
An adult fae adventurer with a slightly smaller slender humanoid build, mature proportions and two compact paired-lobe translucent-looking wings attached behind the upper torso, with clear sturdy visible wing outlines. Wear the approved practical expedition outfit. Both feet grounded; no hovering, dust particles or implication of a new flight ability. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E04 — Ferino

```text
An adult beastkin adventurer with mostly human face and body proportions, broad lynx-like ears, restrained cheek fur and one compact furry tail, wearing the approved practical expedition outfit. Human hands and human plantigrade feet for this compatible direction; no full wolf head or digitigrade legs. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E05 — Draconato

```text
An adult draconid adventurer with a sturdy taller humanoid build, muted green scaled skin accents, two compact backward-swept horns, a short restrained tail and human-like gripping hands, wearing the approved practical expedition outfit. Human-like face, no dragon muzzle, wings, extra arms or invented body plan. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E06 — Revenante

```text
An adult revenant adventurer with a slightly elongated humanoid silhouette, cool pale blue-gray skin, restrained cyan eyes, a small bone-brow ornament and short broken crown-like bone spurs. Wear the approved practical expedition outfit with very short close-fitting dark shoulder strips. No gore, exposed organs, floating limbs or resurrection effect. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

### E07 — Demonídeo

```text
An adult demonkin adventurer with a slightly taller strong humanoid build, muted red-violet skin, amber eyes, two compact curved dark horns and a slender short tail, wearing the approved practical expedition outfit. Restrained folded dark shoulder membranes, no gigantic spread wings, sexualized clothing or floating spell. Original adult dark-fantasy anime/manhwa 3D game character design, approximately 7.5 to 8 heads tall, grounded anatomy, expressive but not oversized eyes, sculpted facial planes, layered material shapes, readable at an elevated combat-camera distance. Clean cel shading, thin crisp contours, controlled ivory, charcoal, petrol blue and muted brass palette, neutral even lighting, plain white background, full body centered with generous padding, nothing cropped, three-quarter front view with minimal perspective. Standing in a neutral low A-pose, arms slightly separated from the torso, hands empty and fully visible, five fingers and anatomically correct opposing thumbs, both feet on the same ground plane. No chibi proportions, sexualized outfit, high heels, oversized pauldrons, giant cape, weapon, floating effect, text, logo or watermark.
```

## Vistas adicionais: sempre usar a imagem aprovada

Para frente, perfil e costas, repita com a imagem aprovada anexada. São três imagens separadas; NÃO uma prancha para conversão em 3D. Nenhum gerador garante consistência perfeita: conferir adornos, lados e costuras.

```text
Use the supplied approved concept as the exact design reference. Show the same single asset in a strict orthographic front view. Preserve proportions, garment cuts, material divisions, ornament placement and colors. Do not redesign, add accessories, change anatomy or duplicate the asset. Plain white background, neutral even lighting, full asset visible with generous padding, no text.
```

Para as outras vistas, troque apenas “front view” por “right side view” ou “rear view”. Para roupas mantenha a mesma pose de referência e interfaces. Para cabelos, peça a vista traseira para conferir se o volume cobre o crânio sem atravessar o pescoço. Use a vista três-quartos como imagem principal inicial; não misture várias vistas numa única entrada de conversão.

## Variações por nível do Nexus

Primeiro aprove um prédio inicial por ID. Só depois crie níveis representativos em imagens separadas. Não precisa gerar 10 malhas para cada construção antes de validar encaixe/escala/câmera. O Dormitório tem pisos específicos definidos em settlement.json; os outros níveis não devem receber capacidades ou setores inventados só porque a arte cresceu.

```text
Using the supplied approved building as the exact reference, create a more developed visual stage of the same facility. Preserve its footprint, entrance position, connection interfaces and recognizable silhouette. Improve masonry, roof finish, window construction and restrained ornament quality. Do not add new gameplay functions, annexes, extra floor area or unrelated towers. One building only, elevated orthographic three-quarter view, plain white background, neutral even lighting, full asset visible with padding, no text.
```

As novas quantidades de pisos do Dormitório devem ser pedidas explicitamente conforme o nível selecionado, mantendo footprint e anexos. Complexos fundidos N12/N16 já têm design próprio; não colar quatro imagens num único prompt e confiar em fusão coerente.

## Prioridade sugerida para evitar retrabalho

- Lote piloto de direção: B01, B02, H01, H05, A01, N02 e N05.
- Aprovada a direção: terminar os outros autômatos e looks, depois 6 rostos/10 cabelos.
- Só então os 12 tops/6 inferiores/3 botas e armaduras, testando uma peça real primeiro.
- Nexus: completar prédios e anexos, depois complexos N12/N16 e Portão N23.
- Raças: adaptar a direção humana aprovada; opcionais aposentados ficam por último.

Não fixar uma raça, gênero, cor de cabelo ou uniforme a uma função de combate. Preservar diversidade sem multiplicar rigs e meshes desnecessariamente.

## Evidência local e contrato de integração

- [Catálogo de construções](../../Assets/Resources/Content/v1/buildings.json)
- [Papéis/classes apresentados](../../Assets/Resources/Content/v1/hero-classes.json)
- [Raças e nomes de inimigos](../../Assets/Scripts/WorldGenerationRules.cs)
- [Variante de cerco](../../Assets/Scripts/MissionSimulation.Spawning.cs)
- [Definição modular e arrays externos](../../Assets/Scripts/Visuals/ModularCharacterDefinition.cs)
- [Estilos embutidos e cores](../../Assets/Scripts/Visuals/CharacterVisualProfile.cs)
- [Contrato dos sockets/attach](ModularAttachments-v108.md)
- [Pipeline de roupa e limitações](PIPELINE_ROUPA.md)
- [Direção artística anterior](../Visual-v044/ART_DIRECTION.md)
- Autoria racial inspecionada somente como leitura: `Tools/Blender/build_race_mount_slice.py`; asas/orelhas/caudas não são habilidades novas.
- O código/projeto/saves não foram alterados por esta entrega. Somente este documento foi criado. Não iniciou Unity/Blender nem usou API de imagem/serviço pago.

