# BioVerse growth forms: concept review (v2)

**Status: awaiting your approval. Nothing here is in Unity's `Assets` folder.**

Growth stages are a game progression system. Real cells do not grow into these forms.

## Chlorella vulgaris: "the little guardian who becomes a mother of blooms"
Palette: leaf green, mint glow, gold core. Personality: curious, then protective.

| Form | Design idea | Movement |
|---|---|---|
| Chlorip (Micro) | Hatchling wearing a piece of the mother cell wall as a hat | Bouncy paddling |
| Chloruff (Developing) | Its cup-shaped chloroplast opens into a leafy collar | Breathing collar |
| Chlorward (Mature) | Petal shields, with four young autospores in its care | Shields flex, young float |
| Chlorarch (Legendary) | The torn mother wall becomes wings; a halo of eight autospores | Slow wingbeat, turning halo |

Abilities: Cellular Renewal (heal), Cup Shield (block), Autospore Swarm (several hits), legendary: Sovereign Bloom (team recovery).
Science anchors: round non-motile cell, cup chloroplast, pyrenoid, autospores. Fiction: petals, wings, crown.

## Arthrospira (Limnospira) platensis: "the ribbon that becomes a sky serpent"
Palette: teal and cyan; indigo and violet when legendary. Personality: wiggly and playful, then calm and wise.

| Form | Design idea | Movement |
|---|---|---|
| Spiri (Micro) | One curl and a big head | Gentle wriggle |
| Spiralo (Developing) | Taller coil, glowing gas-vesicle dots, first fins | Travelling wave |
| Spiragon (Mature) | Coiled serpent with rearing neck, crest and gill fans | Slow ripple |
| Helixarch (Legendary) | Indigo serpent with long horns, aurora fins and orbiting lights | Ripple and turning constellation |

Abilities: Phycocyanin Pulse (energise), Coil Bind (slow), Buoyant Rise (evade), legendary: Helix Aurora (area effect).
Science anchors: single unbranched helical filament, cross-walls, gas vesicles, blue-green colour. Fiction: head, fins, horns.

## Haematococcus pluvialis: "the green swimmer reborn as a crimson phoenix"
Palette: green to crimson and gold. Personality: energetic, then stoic, then fierce.

| Form | Design idea | Movement |
|---|---|---|
| Haemi (Micro) | Droplet swimmer with two flagella and an eyespot | Quick flagella beat |
| Haemarin (Developing) | Gelatinous envelope and strands; red pigment starting to collect | Slow beat |
| Haemagard (Mature) | Red cyst whose wall is worn as gold-edged armour | Heavy float, drifting droplets |
| Pyrehaem (Legendary) | Germination as a phoenix: shell wings, flame tail, returning flagella | Wingbeat, streaming tail |

Abilities: Flagella Dash (speed, early forms), Astaxanthin Guard (defence), Cyst Fortress (endure), legendary: Crimson Germination (comeback).
Science anchors: two equal flagella, gelatinous wall, red cyst, germination. Fiction: armour, wings, flames.

## Framework for more species
- `framework/bvkit.py` holds shared parts: layered eyes with blinking, petals/wings/fins, tubes, crystals, animation, mesh merging and export.
- Each species is one file in `framework/species/` with four stage functions. Add a file, then run `python build.py <out> --render <previews>`.
- To reach hundreds, design families (round cells, filaments, flagellates, diatoms, colonies, dinoflagellates) and vary them,
  reserving hand-crafted legendary forms for flagship species. Family templates are not built yet.
- Proposed for Unity after approval (not implemented): a list of stages (prefab, level needed, form name) on the existing
  species definition, so no second creature system is created.

## Not done yet
Unity import and materials, attack/hurt animations, level-of-detail meshes, phone performance test, expert science review.
