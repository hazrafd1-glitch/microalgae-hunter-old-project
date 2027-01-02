# BioVerse: Player-Owned Island & Microalgae Companion — Implementation Brief

## Non-negotiable design direction
BioVerse is a long-term exploration, collection, cultivation and island stewardship game. Each player owns and develops a personal island sanctuary. Microalgae are collectible living companions/pets, not disposable inventory icons. Every catalogued species must support growth and a species-appropriate evolution path, while the actual 3D model count can expand in data-driven waves.

## Player loop
Explore island → take field measurements and samples → identify/earn a strain → bring it to the lab → cultivate and care for it → grow/level/evolve companion → earn research credits → restore and decorate island → unlock new habitats, lab tools and expeditions → discover rarer strains.

## Microalgae companion rules
- Every species definition needs a growth profile, evolution chain, evolution requirements, preferred habitat/culture conditions, care needs, companion temperament/behaviour and a visual scale range.
- Growth is continuous/level-based (small juvenile → mature → evolved form); do not merely scale every species into a sphere. Preserve each taxon's characteristic morphology: coccoid, filamentous, colonial, diatom frustule, flagellate, etc.
- Species-specific evolution should be authored as data: next species/form ID, required level, care/bond threshold, research milestone and optional habitat condition. No species should be left with a blank evolution path; where real biology has no such life-stage transformation, label the game evolution as fictional gameplay progression and retain the real organism's morphology in the design.
- Care loop: feed/culture medium, light cycle, temperature/pH/salinity settings, clean vessel, prevent contamination, observe under microscope, play/enrichment. These are simplified game mechanics; never present game values as real husbandry instructions.
- Bond/happiness should reward consistent care, not punish absence with irreversible death. Companions become stressed or temporarily less productive, recover with care. Never delete a player's rare companion for missed logins.
- Collection UX: owned companion cards show name, growth stage, level, vitality, nutrition, culture condition, bond, habitat preference and next evolution requirements.

## Personal island stewardship
- Persistent individual island save per player; start with a small sanctuary and unlock/expand areas.
- Water stewardship: freshwater river, lagoon, estuary and marine zones each have separate fictional game-quality indicators. Player can test water, remove litter, restore vegetation/mangroves, manage runoff, install filtration/wetland treatment and monitor before/after trends.
- Biodiversity: native planting, habitat restoration, bird/invertebrate observation, ecological balance missions. No generic "clean water" button as the only activity.
- Lab customization: modular room themes, benches, microscopes, incubators, culture racks, photobioreactors, storage, lighting, floor/wall materials and functional equipment upgrades.
- Island decoration: paths, bridges, lighting, signs, gardens, seating, docks, research stations, viewing decks, solar panels and themed habitat zones. Keep decoration placement grid/snap and free placement options if supported.
- Facilities should be functional: culture rack capacity, lab analysis throughput, renewable energy, water treatment, storage and expedition preparation.
- Show a clear Island Dashboard with water quality, biodiversity, cleanliness, energy, restoration progress, lab tier and unlocked habitats. Clearly mark all values as game simulation indicators, not actual environmental data.

## Long-term engagement without exploitative chores
- Short goals: care a companion, scan a sample, complete a small restoration task.
- Medium goals: evolve a lineage, finish a habitat research set, upgrade one lab wing, restore a river segment.
- Long goals: complete regional field atlas, build a high-quality sanctuary, unlock rare expedition zones, complete multi-stage conservation projects and seasonal research festivals.
- Weekly rotating expeditions and community restoration goals; seasonal events should return on a predictable rotation. Avoid FOMO, pay-to-win, energy paywalls and mandatory daily login streaks.
- Social later: visit friends' islands, opt-in co-op restoration, specimen trading with provenance/anti-duplication, showcase gardens and friendly Bio-Duel. Single-player island progression must remain complete without multiplayer.

## Delivery priorities
1. Integrate data-driven growth/evolution for all catalog entries and preserve existing save data.
2. Implement companion care/bond and visible growth-stage changes.
3. Implement persistent island state and actual player-facing dashboard/actions.
4. Add real decoration placement and lab customization UI, saving placements.
5. Connect field research rewards to island upgrades and habitat unlocks.
6. Build and test one complete vertical slice with 3 lineages before scaling content, then author all 100+ catalog entries.
7. Integrate actual Unity scenes, prefabs, materials, models and animations. A Markdown plan or C# data file alone is not a completed feature.

## Acceptance criteria
- A new player can acquire, name, care for, grow and evolve a companion; evolution has visible model/animation feedback.
- All catalog entries have valid evolution paths and non-empty care/growth data; no dangling species IDs.
- Player can inspect water indicators, perform at least three restoration activities, and see saved changes after relaunch.
- Player can place, move and remove decorations in lab/island; layout persists.
- Lab upgrades unlock tangible functionality, not only text labels.
- No existing scenes, prefabs, save data or player controls are removed without review.
- Run Unity compilation and Play Mode tests; report actual test results and known gaps. Do not claim untested code is complete.
