# Microalgae Hunter — Production Completion Plan

## Production target

Deliver a stable, polished **PC vertical-slice adventure** that can be started from a title menu, played through a complete first expedition, and finished with a mission debrief. The approved identity remains a mature nature-led science adventure with exploration, specimen research, non-lethal tactical encounters and a fictional Bio-Duel training simulation.

This is a production plan and acceptance checklist, not a claim that the listed work is already complete.

## Story lock — preserve the approved campaign

1. **Expedition briefing:** Dr. Z leads a research expedition to investigate microalgae across tropical Malaysian aquatic habitats. Dr. Ren, Dr. Aya and Dr. Sfiso are selectable field researchers; Dr. Z remains the campaign's central protagonist.
2. **Field discovery:** explore rainforest streams, peat-swamp water, mangroves, estuary and coastal habitats; observe conditions and responsibly collect samples.
3. **GREEN LAB analysis:** compare samples, prepare microscope reviews, learn species context and distinguish observation from confirmed identification.
4. **BLACKWATER discovery:** uncover evidence that a private organisation is misusing microalgae research. The player investigates before judging researchers; some are coerced or held.
5. **Rescue and infiltration:** rescue four researchers, disable security systems, gather evidence and access the restricted facility using non-lethal methods.
6. **Final accountability:** confront Dr. Viktor Kade and capture him without lethal force.
7. **Research debrief:** file evidence and findings, protect the research, and unlock the next deployment.
8. **Bio-Duel:** optional laboratory training simulation unlocked by analysed specimens. It is fictional and must never be presented as real microalgae behaviour.

## World design — Malaysian tropical island

The island is a connected, navigable landmass inspired by the ecology and coastal character of Bako and wider Borneo, not a square arena or a copy of Okinawa/Hawaii.

- A varied coastline with coves, rocky headlands, beaches, tidal flats and offshore sea.
- An inland rainforest with layered canopy, understory, rock outcrops, ridges, shaded trails and clearings.
- A continuous river system: forested headwaters → meandering middle reach → wider lower river → tidal estuary → open sea.
- The river mouth must visibly meet the sea at a consistent water level. The riverbed must be below its water surface; the water mesh itself must not become a walkable floor.
- GREEN LAB is a modern, accessible research facility; BLACKWATER is a visually distinct restricted complex.
- Wildlife is observed, never attacked or used as a combat unit.
- World boundaries must be physical and readable. The player must not walk on water or leave the island unintentionally.

## Production gates

### Gate 1 — reliable playable foundation
- Resolve all compiler errors and missing references.
- Main menu starts reliably and loads the field scene.
- Character controller, camera, interaction targeting, pause/resume and safe-ground recovery work consistently.
- River, ocean, coast and terrain collisions are checked in Play Mode.
- No destructive rebuild command is required for an ordinary play session.

### Gate 2 — coherent island environment
- Terrain is not visibly square-edged from normal player viewpoints.
- River is traceable from headwaters to estuary and open sea.
- No flat, empty grassland dominates the playable route.
- Forest density, rock placement, trails, lighting and fog are visually reviewed at player height.
- Night is readable without destroying the night atmosphere.
- GREEN LAB and BLACKWATER have readable exteriors, entrances, interiors and working interaction points.

### Gate 3 — presentation and characters
- Replace the basic IMGUI title screen with a designed, responsive title menu.
- Build or integrate properly licensed, rigged human models for Dr. Z, Dr. Ren, Dr. Aya and Dr. Sfiso.
- Create a proper face/body preview, idle animation, lighting and consistent character-selection layout.
- Keep the player's selected researcher consistent between menu and field.
- No primitive capsule or text-only roster may be represented as a finished character presentation.

### Gate 4 — complete first expedition
- Briefing → explore → observe → collect → Field Journal → GREEN LAB microscope review → BLACKWATER clue → non-lethal encounter/rescue → evidence terminal → debrief.
- Objectives, waypoints and mission feedback must tell the player what to do and why.
- All four rescue records, evidence gates and final debrief prerequisites must be completable in one clean expedition.
- Bio-Duel unlocks only after the intended research progression.

### Gate 5 — release verification
- Complete a clean Unity Editor compile with zero errors.
- Complete the full first-expedition Play Mode smoke test.
- Test new expedition, continue, save/reload, pause/resume, scene transitions and failure recovery.
- Build a Windows PC player and test the packaged build on a clean launch.
- Record actual performance, download size, known issues and controls.
- Only then label the vertical slice complete.

## Current known limitations

- The repository contains procedural/editor-generated scene construction and gameplay scripts, but the field scene still looks like a prototype in the user's supplied Play Mode photos.
- The existing title screen is a basic IMGUI menu with a solid-colour camera background, not the intended cinematic island menu.
- The four researcher names and selection persistence exist, but finished human face/body models and portrait assets are not present.
- Some generated architecture uses primitive geometry and is not yet production-quality art.
- The user's screenshots show the game can enter the field scene, but also show obvious placeholder objects, sparse terrain and unfinished presentation.
- Unity Console previously showed a duplicate-member compiler error in `BlackwaterRescueScientist.cs` and a destroyed `GradientTexture` reference exception. Those errors must be rechecked in the current local Unity project; do not assume they are fixed without a clean compile.
- No current source edit can be claimed as Unity-tested until the project is compiled, run and visually inspected in the Editor.

## Immediate implementation batch

1. Improve the river channel and estuary so the river reaches the sea and the player is less likely to appear to walk on its surface.
2. Update existing field scenes safely through the dedicated environment refresh command.
3. Audit water/terrain collision and controller recovery separately; deeper terrain alone is not proof that water traversal is fixed.
4. Fix the compiler/runtime errors visible in the user's Console, using the exact current source and error output.
5. Replace the title menu and character selection only after the art/model path is chosen; do not fake finished human characters with primitives.
6. Run the complete vertical-slice checklist in Unity and close blockers before expanding the world.

## Definition of done

The first vertical slice is done only when a new player can launch the game, select a researcher, understand the briefing, explore the island, collect and analyse specimens, complete the BLACKWATER rescue/investigation, file the debrief, and return to a working menu — with no blocking compiler errors, broken scene transitions, water-walking, missing objectives or placeholder character claims.
