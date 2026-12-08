# Microalgae Hunter — Character Art Direction

## Visual target

Use grounded, high-quality realistic human characters suitable for a contemporary science-adventure game. The supplied character-sheet image is the visual reference for the overall tone: cinematic laboratory lighting, believable adult proportions, professional clothing, restrained colour grading and clear differences between individuals.

Do not present a nationality or ethnicity label in the player-facing character selection or rescue UI. Cultural identity is a design consideration for an individual character, not a face preset or a set of exaggerated features.

## Main playable researchers

- **Dr. Z:** central protagonist and default playable researcher. Southeast Asian/Sarawak-inspired adult woman; soft, natural facial proportions and expressive upper eyelids; maroon hijab neatly covering hair and neck and tucked modestly into a clean white lab coat; no glasses. Keep the chest and neckline fully modest.
- **Dr. Ren:** adult male researcher with a Chinese-inspired visual direction; neat dark hair, thoughtful expression, understated professional styling and a white lab coat.
- **Dr. Aya:** adult female researcher with the approved tan/olive complexion and West Asian/South Asian-inspired visual direction; dark hair styled neatly for laboratory work, composed expression and white lab coat.
- **Dr. Sfiso:** adult Black male researcher; short natural hair, professional understated styling and white lab coat.

All four have equal gameplay abilities. Avoid caricature, exaggerated features or stereotyped costume cues.

## BLACKWATER rescued researchers

Use the supplied reference image as the appearance guide:

- **Dr. Liyana — Phycologist:** adult woman, dark hair tied back, glasses, alert and analytical expression. Her visual presentation should suggest a specialist who has been held in a restricted facility, without making her look injured for shock value.
- **Dr. Hafiz — Environmental Scientist:** adult man, short dark hair, practical field-researcher presentation and a tired but observant expression.
- **Dr. Mei Lin — Biotechnologist:** adult woman, neat dark hair, composed and focused expression; distinguish her face silhouette and hairstyle from Dr. Liyana.
- **Dr. Arman — Veteran Ecologist:** older adult man, silver/grey hair and beard, visible age lines and a calm, experienced expression.

Their clothing should communicate their current situation: practical research clothing or a lab layer that has become worn during confinement. Do not put every rescued character in an identical pristine lab coat.

## Antagonist

- **Dr. Viktor Kade:** adult male chief director; dark tailored clothing, controlled posture, close-trimmed beard and glasses as shown in the concept. His menace comes from restrained acting, dialogue, environmental storytelling and unethical decisions, not a monstrous face.

## Realistic asset requirements

The final implementation requires original or properly licensed humanoid character meshes, individual head/face geometry, PBR skin and fabric materials, hair meshes/cards, fitted clothing, humanoid rigs, facial blendshapes and suitable idle/talking/rescue animations. Add colliders appropriate to interaction raycasts and LODs for performance.

Recommended project layout:

- `Assets/Characters/Researchers/DrLiyana.prefab`
- `Assets/Characters/Researchers/DrHafiz.prefab`
- `Assets/Characters/Researchers/DrMeiLin.prefab`
- `Assets/Characters/Researchers/DrArman.prefab`

The rescue-bay scene builder supports these optional prefab paths. If a prefab is absent, it currently creates an explicitly named temporary capsule placeholder. That fallback is not the final visual quality target and must not be described as a realistic character model.

## Quality gate

Before calling a character finished, verify in Unity that the face reads clearly at normal gameplay distance, skin and hair do not look plastic, clothing fits the rig, facial features remain distinct under the scene lighting, animation does not clip through clothing, and the model performs acceptably on the target PC.
