# Microalgae Hunter — BioVerse Cross-Platform Implementation Roadmap

**Decision:** PC + mobile; PvE + PvP; stylized 3D presentation.
**Working branch:** `feature/bioverse-cross-platform-roadmap`
**Safety rule:** This roadmap is additive. It does not replace scenes, assets, existing controllers, project settings, or local work.

## 1. Product definition

Microalgae Hunter is a stylized 3D science-adventure game built around exploration, specimen discovery, collection, team building, and tactical battles. Learning is embedded in discovery, equipment use, species profiles, mission choices, and post-battle debriefs. A quiz is never forced as the default activity when a player approaches a world object.

### Player fantasy
Explore a living tropical research island, discover unusual microalgae in distinct habitats, collect and study specimens, assemble a team, and compete or cooperate with classmates in fictional research simulations.

### Platform experience
- **PC:** keyboard/mouse; full exploration and battle UI.
- **Mobile:** touch joystick, camera drag, context interaction button, large battle controls, safe-area-aware UI, quality presets.
- **Shared game rules and save IDs:** do not fork gameplay logic by platform. Platform-specific input and presentation are adapters around shared systems.

## 2. Core gameplay loop

1. Choose a scientist avatar and enter the field.
2. Follow an optional mission marker to a habitat.
3. Observe environmental clues and use a scanner.
4. Collect a specimen with a field tool; show a short discovery moment, not a pop-up quiz.
5. Add the specimen to the collection and reveal a concise field note.
6. Return to the laboratory to inspect the sample and unlock the reviewed Codex record.
7. Build a three-specimen team.
8. Play a short PvE encounter, then optional class PvP or cooperative research event.
9. Earn research reputation and unlock new habitats, equipment cosmetics, and missions.

## 3. Battle design

Bio-Duel is a fictional tactical simulation inspired by documented biological traits. Microalgae do not physically fight. Battle stats are explicitly labelled **game simulation values**, never real biological measurements.

### First battle prototype
- Three selectable specimen profiles: *Arthrospira* (Spirulina), *Chlorella vulgaris*, and *Haematococcus pluvialis*.
- Three-specimen team with distinct game roles (defence, support, adaptation/utility) that are presented as fictional balancing choices.
- Short turn-based 1v1 PvE battle against a readable AI opponent.
- Each turn: choose an action, see an animation/effect, receive a short evidence note, and continue.
- Clear win/loss/draw screen and rematch.
- No forced multiple-choice quiz. Optional “Research insight” appears after a turn or in the Codex.

### Multiplayer sequence
1. Local battle rules and deterministic turn resolution.
2. Private room code and lobby.
3. 1v1 PvP.
4. 3v3 class teams and teacher-hosted tournament.
5. Cooperative class research raid.

PvP is not a first-sprint dependency. Do not add networking packages or cloud services until the offline loop and device target are verified. Select and test a networking stack only after Unity version, hosting, privacy, cost and mobile constraints are reviewed.

## 4. Visual direction

### Art target
Stylized-realistic tropical science adventure: rich readable silhouettes, lush layered vegetation, clean water/shore transitions, attractive scientist characters, expressive specimen models, polished menus, and restrained cinematic lighting. Avoid primitive placeholder cylinders as final interactables.

### Art production priorities
1. Player avatar and readable third-person/over-shoulder camera.
2. Three distinct microalgae specimen models with clear silhouettes and controlled glow.
3. Field collection tool, sample capsule and scanner.
4. Tropical river/estuary landmark route and research outpost.
5. Battle arena with clear team staging and simple VFX.
6. UI iconography, buttons, collection cards, map markers and mobile touch controls.

AI-generated or stylized models are visual teaching aids, not taxonomic identification evidence. Codex facts must come from reviewed references.

## 5. Existing project assets to preserve and reuse

The current project already contains useful systems. Extend them; do not duplicate them without a reason.

- `Assets/SarawakFirstPersonController.cs` — current first-person controller, menu and character selection. Audit and adapt; do not replace blindly.
- `Assets/Collect Algae.cs` — existing sample/field record system. Audit before creating a new collection system.
- `Assets/MicroalgaeSpeciesCodex.cs` — existing species information.
- `Assets/MicroalgaeHunterObjectiveTracker.cs` — existing objectives.
- `Assets/MicroalgaeBioDuelStation.cs` and `Assets/Editor/MicroalgaeBioDuelSetup.cs` — current Bio-Duel station prototype. Keep it optional; redesign interaction so it does not surprise the player with a quiz.
- `Assets/Editor/SarawakGameplaySetup.cs` — current gameplay setup; do not rerun automatically because it can reposition player/camera and add objects.
- `Assets/Editor/SarawakFieldSceneBuilder.cs` — scene/environment tooling; do not run destructive Build Scene or mass vegetation generation without a scene backup.
- Existing Sarawak scenes, prefabs, character assets, and field/lab props remain source material.

Before editing any existing script, compare local working copy against the branch version and preserve uncommitted user changes. Prefer new additive scripts and prefabs for prototypes.

## 6. Implementation phases and acceptance criteria

### Phase A — Stabilize and protect (first)
- Confirm the active scene, current player object, camera, input backend and current compile state.
- Create a local backup/commit of the user's current work before applying remote changes.
- Verify the existing Bio-Duel station opens/closes correctly and does not trap the cursor.
- Verify WASD, mouse look, sprint, jump, interact, pause and recovery.
- Remove no existing assets and do not rebuild the scene.

**Done when:** Console has no compile errors; the player can start, move, look, interact, close the panel and continue play without losing control.

### Phase B — One polished field-to-collection loop
- Use the existing Sarawak field scene.
- Create one clearly marked specimen encounter with a non-destructive editor setup command.
- Use scanner/interaction to collect one of three specimen profiles.
- Persist collection using stable species IDs.
- Display a clean collection card and Codex link.
- Add a visible objective marker and clear return-to-lab prompt.

**Done when:** a new player can find, scan, collect and view a specimen in one uninterrupted session.

### Phase C — Offline creature strategy battle
- Add a separate battle scene or additive battle arena, leaving the field scene intact.
- Implement team selection, three specimen profiles, turn order, AI opponent, clear ability feedback and results.
- Connect battle unlocks to collection IDs, not display-name strings.
- Make research notes optional and contextual.

**Done when:** a player can build a team and complete a full PvE battle twice without errors.

### Phase D — Stylized presentation pass
- Establish a consistent palette, lighting, material response, vegetation density, water edge, landmark composition and UI scale.
- Replace the Bio-Duel cylinder with a designed holographic research console or arena terminal.
- Add polished specimen models and readable animations/VFX.
- Keep mobile quality scalable: fewer particles, simpler shadows, controlled draw calls.

**Done when:** field, lab, collection and battle screens share a coherent art direction and run at acceptable frame rate on a target phone and PC.

### Phase E — Cross-platform controls and build
- Add an input abstraction with keyboard/mouse and touch implementations.
- Add mobile joystick, camera drag, interaction, scanner and battle buttons.
- Support screen safe areas, scalable text and pause.
- Set up Android build profile and Windows build profile separately.
- Test on actual Android hardware; do not claim iPhone support until signing/build requirements are verified.

**Done when:** the same gameplay loop is playable on a Windows build and a tested Android device.

### Phase F — Classroom multiplayer
- Choose a supported networking architecture after testing requirements and cost.
- Implement room code, lobby, ready state, reconnect/timeout, match start and results.
- Add 1v1 PvP first, then 3v3 class battles and cooperative raid.
- Add teacher-created room and classroom-safe display names.
- Minimize personal data; do not require public chat for the first classroom release.

**Done when:** two separate devices can join the same private room and complete a synchronized battle reliably.

## 7. Engineering guardrails

- No destructive scene builder runs without a verified backup.
- No blind Pull, reset, discard, stash or branch switch while local changes are uncommitted.
- No mass replacement of existing controllers or sample systems before code review.
- No new paid assets/services as a prerequisite.
- No claim of multiplayer, mobile support, or visual completion until tested on real builds/devices.
- Keep scientific claims in reviewed Codex content; label game-only stats as simulation values.
- Use stable IDs for species, missions, items and save records.
- Maintain a lightweight performance budget for Android from the first vertical slice.

## 8. Immediate next work package

The next safe coding package should be **Phase A + a small Phase B prototype**:
1. Audit local-vs-remote differences in controller, sample and Codex scripts.
2. Fix Bio-Duel cursor ownership and interaction using the existing controller's modal conventions.
3. Add a non-destructive specimen encounter/collection prototype in a new script.
4. Add an editor menu command that creates only the prototype encounter in the active Sarawak scene and can be undone.
5. Test in Play Mode before adding networking, large environment changes or new packages.

This sequence produces a real playable loop before expanding into PvP and large-scale world content.
