# BioVerse Creature Production Pipeline — Claude + Higgsfield + Unity

## Goal
Create a consistent, premium creature roster that is recognisably inspired by real microalgae morphology while remaining an original game design. The first 12 existing creature forms are a starting roster, not the limit.

## Canonical creature families
- Chlorella line: Chlorip → Chloruff → Chlorward → Chlorarch.
- Arthrospira line: Spiri → Spiralo → Spiragon → Helixarch.
- Haematococcus line: Haemi → Haemarin → Haemagard → Pyrehaem.

Do not rename these existing forms or overwrite their source files without checking the current repository first.

## Visual identity rules
1. Preserve the organism's recognisable biological inspiration: cell shape, colony/filament structure, flagella or other relevant structures where appropriate.
2. Every evolution stage must have a stronger silhouette, not just a larger version of the previous mesh.
3. Juvenile: compact, appealing, readable at small screen size, with a memorable face and one clear biological feature.
4. Mid-stage: more complex body silhouette, visible defensive/offensive structure and a distinctive movement style.
5. Advanced: layered anatomy, richer surface response, secondary structures and a signature ability visual.
6. Legendary: unmistakable silhouette, premium material treatment, controlled bioluminescence and a dramatic but biologically inspired signature feature.
7. Eye colour must harmonise with the body palette. Avoid generic black eyes on every creature.
8. Use a cohesive stylised-realistic 3D look: premium game materials, clean topology, soft subsurface/translucent response where appropriate, subtle micro-surface detail, controlled glow, no toy-plastic flat shading.
9. Do not add unrelated animals, dinosaurs, generic dragons or fantasy monsters. The creature must remain microalgae-inspired.
10. Keep anatomy and colour choices distinct between the three lineages.

## Higgsfield asset brief
Use Higgsfield image generation for concept exploration and 3D generation only after checking the currently available model, supported input/output formats and credit estimate. Do not submit paid jobs until the user has seen the exact credit cost and approved it.

Suggested concept prompt:
"Create a premium original creature design sheet for a microalgae-inspired game species. Preserve the biological identity of [SPECIES / LINEAGE]. Show four clearly distinct evolution stages from juvenile to legendary, each with a unique silhouette, readable face, harmonised eye colour, recognisable cell/filament anatomy and a coherent shared visual language. Stylised-realistic AAA game creature art, high-quality material definition, luminous but restrained accents, neutral studio background, full-body views, consistent scale reference. No text, no logos, no unrelated animals, no copied franchise designs."

For a single 3D asset, request a clean isolated full-body subject, neutral pose, readable anatomy, no floor clutter, no background objects, and a clear front/three-quarter view. Verify mesh format and rigging support before planning Unity integration.

## Claude implementation brief
Claude should inspect the current project before editing. Keep all work on feature/bioverse-cross-platform-roadmap. Do not rebuild the project or replace existing scenes. Do not edit the same files concurrently with ChatGPT.

Tasks:
- Audit all existing 12 source models and identify missing anatomy, silhouette and material differentiation.
- Upgrade the 12 existing forms as one consistent art pass, preserving their IDs and lineage names.
- Create additional original microalgae creature families only after the existing 12 are upgraded.
- Use reusable material palettes and shared shader conventions; avoid duplicating near-identical materials.
- Add LODs, sensible pivots, consistent scale, colliders and performance-conscious poly counts.
- Export Unity-ready assets with source files and .meta files. Prefer FBX or GLB only after confirming the chosen pipeline imports reliably.
- Create an asset manifest mapping each creature ID to its model, materials, textures, rig and animation clips.
- Add idle, locomotion, attack, hit, victory and evolution animations where the rig supports them.
- Do not claim completion until assets are committed and their import is verified in Unity.

## Unity integration checklist
- Model imports without errors.
- Materials and textures are assigned and not pink/missing.
- Scale and pivot are consistent across all stages.
- Colliders fit the creature and do not obstruct movement.
- LODs work at gameplay camera distance.
- Animator states and transitions are valid.
- Creature catalogue IDs match the model manifest.
- No species is identified solely from colour or fantasy appearance; scientific descriptions remain separately verified.

## Current code progression
- The 100-species catalogue builder creates candidate catalogue entries, not 100 finished 3D creatures or verified research profiles.
- The 3v3 battle engine, local AI, team builder and temporary demo UI are prototype foundations.
- The evolution system is data-driven: create a BioVerseEvolutionCatalog asset and add rules using exact species IDs already present in the assigned creature catalogue.
- Online PvP, final UI, species-specific moves, polished VFX, rewards and cross-platform controls remain future integration work.
