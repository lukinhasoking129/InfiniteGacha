# v0.44.1 — Character vertical slice refinement

Status: production in progress; visual acceptance is pending. No gameplay expansion.

Refinement checkpoint: `InfiniteGacha-v0.44.0-VisualSlice.zip`, SHA256
`305FBF8DA1C9B8251C84EAD30D36A8F1AE6F02D024382B68E5BE388BDDB9314B`.
Original ZIP and player saves remain preserved.

v0.44.1 revises the two authored bodies/faces, volumetric hair locks, continuous
wrist mesh, phalanges, handle centers, material responses and animation curves.
Leather uses diffuse grain and broad low gloss; metal uses a cool reflection
band and tight highlight; cloth stays matte. Built-in deliberately uses a fixed
artistic key direction plus received shadows, not full additional-light/PBR
parity. The URP probe is still isolated and does not certify the whole game.

## Direction

Original adult dark-fantasy anime characters, 7.5–8 heads tall, practical hands/feet, shaped noses/jaws, layered hair locks and readable clothed silhouettes. Civilian: linen, petrol waistcoat, charcoal trousers, working boots. Veteran: midnight undercoat, ivory steel, restrained brass edges, split tabard. Reference principles: painted materials and silhouettes (Relink); facial lighting and hair grouping (Star Rail); modular layering (Code Vein); sharp combat readability (Scarlet Nexus). No copied characters, insignia or outfits.

The two concept-sheet characters are art targets, not screenshots or a guarantee of identical procedural output. `CharacterConcept.png` and the material atlas were generated with the built-in image tool. The atlas was corrected to remove an unwanted dark patch. Only the corrected atlas is used by the game.

## Production rules

- Blender-authored ring/surface topology, UVs, weights, armature and FBX; no Unity primitive bodies in the new kit.
- Shared skeleton with hips/spine/chest/neck/head, shoulders, upper/lower arms, hands, fingers, thighs/calves/feet/toes. Mesh modules bind to the same bones.
- Facial geometry, layered tapered hair meshes, cloth folds, panel seams, articulated armour and separate equipment sockets.
- One vertex-palette toon material plus a generated surface atlas. Palette variation uses MaterialPropertyBlock; no per-character material duplication.
- Seed controls identity. Equipment controls only currently worn parts; snapshots of old cards stay unchanged until advancement.
- Three LODs. Slice validator budget: under 15k active triangles at LOD0 and at most 14 renderers. LOD1/2 are decimated variants; facial silhouette still needs review. Renderer count does not equal draw calls; actual whole-game/player counts are in the profiling reports.
- Texture atlas 2048 maximum; eye details remain geometry. Thin outlines, cool shadows, restrained rim. Emission only for small runic details.
- Clothing covers hidden body parts. Visible body is anatomically differentiated, not scaled copies with different colors.

## Scope gate

Produce two bodies, three outfits, five weapon families (blade, bow, crossbow, staff, shield), one full armour, pouch/flask and basic clips before expanding the full catalog. Approval is required only after tangible captures/build, before catalog expansion. Legacy monsters remain outside this character slice.

## Safety and validation

Checkpoint: `../Checkpoints/InfiniteGacha-v0.43.0-before-v044-20260922-153923.zip`
SHA256: `6AD462B2501D76E29C91D3AE9F8AC2085423687A5A37A6C717CA6B410A337B2C`.

Initial save SHA256: `0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4`.
Backup SHA256: `9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24`.
Baseline: Unity 2022.3.62f3, 505 domain checks passed, no C# errors/warnings in baseline log.

All automated sessions must use `-infiniteGachaValidation`. URP 14 is evaluated in an isolated project. Main project remains Built-in until visual acceptance. Official dependencies necessary for the expressly requested URP probe are the only package downloads authorized here.

Local GPU: Intel UHD Graphics. Minimum GTX1060/RX580 targets are targets, not measurements; report local results separately and never certify hardware not tested.

## Image-generation prompt record

Concept: two original adult 7.7-head anime heroes, male civilian carpenter (cream linen/petrol waistcoat/brown pouch/charcoal trousers), female veteran knight (slate bob, indigo undercoat, ivory steel/brass, split tabard), six orthographic views and closeups, neutral background, no copied designs.
Atlas: four neutral-gray quadrants, upper-left linen, upper-right leather, lower-left brushed steel, lower-right subtle diamond/branch brocade, flat light, no text, tintable. Edit: remove dark patch and make all quadrants evenly lit/opaque. Atlas is used as restrained detail, not baked lighting.
