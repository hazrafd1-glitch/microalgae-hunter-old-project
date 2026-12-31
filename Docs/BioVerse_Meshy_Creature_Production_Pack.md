# BioVerse — Meshy Creature Production Pack

This pack prepares the first four flagship creature models for Microalgae Hunter: BioVerse.

## Shared art direction
- Stylized 3D creature for a polished all-ages science adventure; appealing, expressive and not babyish.
- One complete character, centered, full body visible, clean silhouette and game-ready topology.
- Premium PBR materials with controlled bioluminescence.
- No text, labels, UI, pedestal, scenery, extra characters or watermark.
- The creatures are artistic interpretations inspired by broad organism morphology, not taxonomic identification models.

## 1. Chlorella vulgaris — Chloro
Role: Support. Ability: Cellular Renewal. Rarity: Common.

Meshy prompt:
A single charming but sophisticated stylized 3D microalgae creature inspired by Chlorella vulgaris, a tiny spherical green microalga. Compact perfectly readable spherical cell silhouette, translucent layered emerald cell envelope, rich green internal chloroplast-inspired folded structures visible through the translucent body, tiny subtle facial expression integrated into the cell surface, soft mint bioluminescent rim light, premium animated-feature game character quality, appealing to university students and all ages, polished PBR materials, clean topology, full body centered, neutral studio presentation, no text, no logo, no base, no environment, no extra objects.

## 2. Arthrospira platensis — Spira
Role: Support / Control. Ability: Phycocyanin Pulse. Rarity: Common.

Meshy prompt:
A single stylized 3D creature inspired by the coiled filament form of Arthrospira platensis, designed as a graceful living spiral ribbon. One continuous thick helical filament forms a compact expressive creature silhouette, layered deep teal, turquoise and subtle cobalt-blue bands inspired by phycocyanin, smooth organic surface with fine micro-texture, two small expressive eyes integrated naturally, flowing elegant pose, premium game creature design, controlled cyan glow, polished PBR materials, full body centered, clean topology, neutral studio presentation, no text, no logo, no pedestal, no environment, no extra objects.

## 3. Haematococcus pluvialis — Hema
Role: Defender. Ability: Astaxanthin Guard. Rarity: Rare.

Meshy prompt:
A single stylized 3D microalgae creature inspired by Haematococcus pluvialis. Rounded compact cell creature with a protective layered outer envelope, emerald green transitioning into vivid coral-red and warm crimson pigment accents inspired by astaxanthin accumulation, jewel-like internal pigment granules, sturdy friendly defender silhouette, subtle expressive face integrated into the cell, elegant biological micro-detail, premium polished game character, controlled warm glow, high-quality PBR materials, full body centered, clean topology, neutral studio presentation, no text, no logo, no base, no environment, no extra objects.

## 4. Dunaliella salina — Duna
Role: Agile / Adaptation. Ability: Saltwind Dash. Rarity: Rare.

Meshy prompt:
A single stylized 3D creature inspired by Dunaliella salina, an oval motile green microalga known from saline environments and carotenoid research. Sleek golden-orange oval cell body, two long fine graceful flagella clearly attached at the front, luminous amber and tangerine pigment gradients, delicate translucent surface, nimble floating pose, confident curious expression integrated subtly into the cell, premium animated game creature quality, polished PBR materials, full body centered, clean topology, neutral studio presentation, no text, no logo, no pedestal, no environment, no extra objects.

## Meshy to Unity workflow
1. Generate each creature separately, not as a four-character collage.
2. Review the silhouette first and keep the same art direction and approximate scale.
3. Export a Unity-friendly format offered by the current Meshy plan, such as FBX or GLB if available.
4. Import each model and its textures into Assets/BioVerse/Creatures/<species-id>/.
5. Check scale, pivot, material transparency, texture assignment and polygon count.
6. Add an Animator only when a model has a suitable rig. An unrigged model can have simple transform motion for an early preview, but should not be described as fully animated.
7. Keep scientific profile data separate from the visual model.

## First milestone
Produce and import these four models first. Once their visual language is approved, expand the roster. The code catalog includes additional starter species and can be extended without rewriting the collection system.
