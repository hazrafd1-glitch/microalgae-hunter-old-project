# BioVerse — Master Game Design Direction

## Product vision
BioVerse is a science-inspired 3D open-world microalgae discovery, cultivation, collection and battle game. Players explore diverse aquatic and terrestrial island biomes, collect verified microalgae specimens, cultivate living cultures in their own research-island laboratory, train a team of microalgae-inspired companions, and battle through strategic encounters. The long-term world supports visiting other players' islands, cooperative expeditions and specimen trading.

## Core gameplay loop
EXPLORE → INVESTIGATE → SAMPLE → IDENTIFY → COLLECT → CULTIVATE → TRAIN → BATTLE → EARN REWARDS → UPGRADE ISLAND → EXPLORE FURTHER.

## First playable vertical slice (priority)
1. One polished tropical island with a clear route between research base, freshwater river, estuary and coast.
2. First-person or third-person exploration (retain the existing project's working controller and camera; do not replace without audit).
3. Field sampling interaction with a sampling bottle / plankton net and a clear scan/identify result.
4. Three starter species: Chlorella vulgaris, Arthrospira (Limnospira) platensis, and Haematococcus pluvialis.
5. Collection catalogue with scientific name, morphology, habitat, real-world applications and culture notes.
6. Personal island laboratory with microplate starter culture and a simple visible growth/progression loop.
7. A small team-based turn-based Bio-Duel battle prototype with readable abilities, type/trait advantages, status effects and rewards.
8. A reward/progression loop: research points, credits/materials, experience, specimen unlocks and cosmetic/base upgrade rewards.
9. Save/load player collection, team, research progress and island upgrades.

## Exploration and discovery
- Biomes: freshwater lake/river, estuary/mangrove, coastal/marine and later wetlands/caves/open sea.
- Discovery variety: time-of-day and weather conditions, water-quality readings, habitat clues, hidden sampling points, field research tasks and rare strain events.
- Field tools: sampling bottle, plankton net, portable microscope/scanner and water-quality probe.
- Do not make real species distribution or biology claims without verification. Gameplay rarity is fictional and must not be presented as scientific status.

## Personal research island
Each player owns a personal island sanctuary. Start with a compact lab and basic utilities, then expand:
- Laboratory and specimen storage.
- Culture room: microplates → culture flasks → larger cultivation vessels / photobioreactors.
- Water treatment and contamination prevention.
- Renewable energy and resource management.
- Research centre, greenhouse and decoration/building upgrades.
- Island health indicators: water quality, waste handling, habitat condition and culture contamination risk.

The microplate is a small-volume culture vessel, not a statement that the organism itself is microscopic or at an early life stage. Culture growth represents population expansion under suitable conditions.

## Cultivation progression
- Starter: microplate screening and isolation.
- Intermediate: flask cultures with simplified light, temperature, pH, salinity and nutrient controls.
- Advanced: larger vessels / photobioreactors, harvesting and research projects.
- Use species-appropriate media only. Examples include BG-11, BBM, Zarrouk and f/2 where scientifically suitable; do not assign one medium to all species.
- Keep the first release's simulation lightweight and understandable; deeper parameters can be added later.

## Creature collection and team battles
- Every creature is based on a real microalgae / cyanobacteria taxon or clearly labelled fictional strain-inspired design.
- Preserve recognisable morphology and structures while using a cohesive premium 3D art direction.
- Each species profile includes scientific identity, habitat, morphology, real-world benefits/applications, culture requirements and game abilities.
- Battles are fictional strategic simulations inspired by organism traits, not claims that microalgae naturally fight.
- First battle prototype: 3v3 turn-based encounter, 3–4 abilities per creature, trait-based advantages, energy/cooldown management, a small set of status effects and clear win/lose feedback.
- Rewards: creature XP, player research XP, BioCredits, cultivation materials, research tokens, cosmetic items and occasional new specimen/strain unlocks.
- Balance rewards so exploration, cultivation, quests and battles all provide useful progression; avoid making battles the only viable path.

## Long-term collection scale
Build a data-driven species catalogue so hundreds of entries can be added without rewriting core systems. Do not attempt to create hundreds of unique 3D models before the first playable release. Prioritise a reusable creature framework, then add species in batches with verified profiles and distinct silhouettes/materials.

## Social and multiplayer expansion (later)
- Visit another player's island and view their lab / collection displays.
- Optional co-op expeditions and environmental restoration events.
- Secure specimen/strain trading with provenance and balancing safeguards.
- Community challenges and seasonal research events.
Do not block the single-player vertical slice on multiplayer infrastructure.

## Development principles
- Audit and preserve the existing Unity project, scenes, scripts and assets before editing.
- Work on the existing feature branch; do not merge into main without explicit approval.
- Prefer small, testable, reversible commits.
- Fix compilation and scene-loading problems before adding large features.
- Keep the project playable after each milestone.
- Use placeholder art only temporarily; establish a consistent premium visual direction for final assets.
- Clearly separate scientifically supported information from fictional game mechanics.

## Immediate implementation order
1. Audit current Unity branch, scene files, script inventory, missing .meta files and compile/runtime issues.
2. Identify the actual active island scene and current player/controller/interaction systems.
3. Stabilise scene loading, camera and one field-sampling interaction.
4. Implement the three-species data catalogue and collection persistence.
5. Add the microplate culture prototype and personal lab presentation.
6. Add a compact 3v3 Bio-Duel battle and reward loop.
7. Polish island environment, UI, sound and tutorial flow.
