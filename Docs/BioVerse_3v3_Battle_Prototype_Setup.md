# BioVerse 3v3 Battle Prototype — Unity Setup

## What is included
- `BioVerseBattleEngine`: deterministic 3v3 turn resolution, fighter stats, energy, guard, switching and knockout handling.
- `BioVerseBattleAI`: local tactical opponent.
- `BioVerseBattleTeamBuilder`: converts three owned creature IDs into a validated team.
- `BioVerseBattleDemoController`: temporary OnGUI battle screen for testing the loop in an existing scene.

This is a local prototype. It is not online PvP, matchmaking, or a polished final battle interface.

## Unity setup
1. Fetch/pull the latest `feature/bioverse-cross-platform-roadmap` branch in GitHub Desktop.
2. Open the project in Unity and wait for script compilation to finish. Check Console for errors.
3. Open the scene that already contains the player's `BioVerseCreatureCollection` component.
4. Select an existing active GameObject (or create an empty GameObject named `BioVerseBattlePrototype`).
5. Add component `BioVerseBattleDemoController`.
6. Drag the scene's `BioVerseCreatureCollection` component into the controller's Collection field. If left empty, the script attempts to find one at runtime.
7. Confirm the collection has an assigned catalogue and at least three owned creatures. The catalogue must contain at least three valid definitions.
8. Enter Play Mode. Click START 3v3 VS AI, then use the attack, guard and switch controls.

## Prototype limitations
- The first three owned creatures are selected automatically; there is no polished team-selection screen yet.
- The AI team is generated from the first three catalogue entries for local testing.
- Move labels are placeholder archetypes; species-specific abilities, status effects, animations, VFX, audio and rewards are not yet integrated.
- No player-vs-player networking or server authority is implemented.
- This component uses Unity's immediate-mode GUI as a temporary test surface, not the final game UI.
- Test in a disposable scene copy first if the active scene is important. Do not replace or delete existing scenes.
