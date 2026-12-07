# Character Visual Production Guide

## Visual target

Microalgae Hunter uses grounded, contemporary scientific-adventure realism. Researchers should look like credible field scientists and laboratory staff, not fantasy heroes, cartoon NPCs or generic low-detail mannequins.

The current repository contains interaction proxies and optional rig integration hooks. It does **not** contain finished human character meshes, facial textures, hair/hijab assets, clothing meshes, motion-capture clips or voice recordings. Do not describe the characters as photorealistic until production assets have been imported and checked in Unity.

## Character identity and casting direction

Use the approved character references as visual direction. Preserve each character's distinct facial structure, skin tone, hair/headwear, age impression and overall presentation without turning ancestry into a player-facing label or relying on caricatures.

- **Dr. Z:** Southeast Asian-inspired woman; warm, gentle expression; large expressive eyes; maroon hijab fully covering hair and neck and neatly tucked into a modest white lab coat. No glasses. The coat must remain properly closed and provide full chest coverage.
- **Dr. Ren:** Chinese-inspired male facial direction; composed, observant expression; neat professional grooming; white field/lab coat.
- **Dr. Aya:** tan/olive complexion; West Asian/South Asian-inspired facial direction; confident, thoughtful expression; neat professional grooming; white lab coat.
- **Dr. Sfiso:** dark-skinned male facial direction; calm, capable expression; neat professional grooming; white field/lab coat.

These are art-direction notes for consistency, not demographic labels for character selection UI. All four playable researchers have equal gameplay abilities. Dr. Z remains the central story protagonist.

## Supporting BLACKWATER researchers

Keep the rescued scientists visually distinct from one another through facial silhouette, hairstyle/headwear, age, posture and restrained wardrobe variation while maintaining a shared institutional identity.

- Dr. Liyana — Phycologist.
- Dr. Hafiz — Environmental Scientist.
- Dr. Mei Lin — Biotechnologist.
- Dr. Arman — Veteran Ecologist.
- Dr. Viktor Kade — BLACKWATER Chief Director; credible senior administrator/scientist, not a supernatural villain.

Do not infer or invent a person's ethnicity from their name. Confirm each supporting character's intended appearance against the approved visual references before producing final models.

## Realism checklist for each production model

1. Use a rigged humanoid model with believable human proportions, clean topology and facial deformation suitable for dialogue.
2. Use a high-quality face texture with natural skin roughness, subtle colour variation and restrained subsurface scattering where the render pipeline supports it.
3. Avoid plastic-looking skin, oversized eyes, exaggerated jawlines, perfectly smooth faces and identical face presets across NPCs.
4. Use physically plausible cloth materials: cotton/polyester lab-coat fabric, visible seams, natural folds, buttons, pockets and modest wear from fieldwork.
5. Give each scientist appropriate practical equipment: ID badge, notebook, gloves or field kit only where the scene calls for it.
6. Use restrained idle, breathing, blinking, listening, speaking, looking and rescue animations. Avoid looping large gestures while standing still.
7. Use recorded or licensed voice assets with subtitles. Never rely on accent as a shortcut for identity.
8. Keep facial expressions subtle and context-sensitive: fatigue, concern, concentration and relief.
9. Use consistent scale, foot placement, grounded shadows and scene lighting. Check the model under outdoor daylight, shaded forest canopy and cool laboratory lighting.
10. Test LODs, texture sizes, skinned-mesh performance and animation cost on a modest Windows PC.

## Unity integration

For each rescued scientist, use a root object with:
- BlackwaterRescueScientist for the existing evidence-gated E-key rescue interaction.
- BlackwaterResearcherPresentation for optional presentation behaviour.
- A production humanoid model as a child, with its Animator assigned to characterAnimator.
- The rig's head bone assigned to headBone only after verifying its local forward/up axes.
- The rescue component assigned to rescueInteraction.

The presentation component can gently turn a supplied head bone toward the player and drive optional Animator parameters:
- Bool: IsRescued
- Trigger: Rescue

If those parameters do not exist, the component safely skips them. Use an Animator Controller with real authored clips; this script does not generate animation or a human model. Keep head tracking subtle and disable it for rigs whose bone axes are not calibrated.

## Environment realism

Prioritise coherent scale and material response over expensive effects:
- Natural meandering river with shoreline transition, shallow margins and consistent water height.
- Layered tropical vegetation with varied silhouettes and clear navigation sightlines.
- Research camp and GREEN LAB with believable doors, windows, work surfaces, equipment, signage and practical lighting.
- BLACKWATER facility with restrained institutional architecture, wear, emergency lighting and environmental storytelling.
- Realistic contact shadows, ambient occlusion and reflections only where supported by the target render pipeline.
- Avoid excessive bloom, neon outlines, floating props, oversized UI and repeated identical vegetation meshes.

## Approval and validation

Final character likeness, cultural accuracy and realism require review against the user's approved reference images. Generated blockout proxies are not substitutes for approved character art. Validate every model in the actual Unity scene and in a Windows build before calling it production-ready.


## Dr. Z facial likeness refinement

Apply this refinement to Dr. Z's approved face reference and all later model, portrait and close-up work:

- **Eye shape is the defining feature:** naturally upturned, almond-shaped "cat-eye" eyes, with the outer corners gently higher than the inner corners. Keep the upper eyelid shape and expressive gaze; do not enlarge the eyes into an anime or doll-like proportion, and do not make the tilt severe or predatory.
- **Overall facial proportions:** recognisably Southeast Asian-inspired and naturally balanced, with an attractive, gentle, believable human appearance. Avoid an overly Westernised or generic fashion-model face. Use the user's approved reference image for the exact likeness rather than treating this description as a substitute.
- **Complexion:** fair/light skin, while retaining natural skin colour variation, texture and realistic lighting response. Do not make the skin look porcelain, airbrushed or plastic.
- **Nose:** small-to-medium and proportionate to the face; natural bridge and tip; nostril openings of moderate, ordinary size (neither conspicuously large nor unnaturally tiny).
- **Lips:** medium, naturally proportioned lips with a soft, balanced outline; avoid exaggerated fullness or an artificially narrow shape.
- **Headwear and clothing remain unchanged:** neat maroon hijab fully covering hair and neck, tucked modestly into a properly closed white lab coat; no glasses.

The reference to an eye shape the user associates with some Sarawak people is a personal art-direction cue, not a claim that all Sarawak people share one eye shape. Do not generalise the feature to other characters or NPCs. Keep Dr. Z's face distinctive without caricature.
