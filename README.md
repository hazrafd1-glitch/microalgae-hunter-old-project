# Microalgae Hunter

**Microalgae Hunter** is a PC-first, educational exploration game about aquatic microalgae, field sampling and laboratory observation, set in a tropical Sarawak-inspired environment.

The intended experience combines:
- Exploration of rainforest river, peat-swamp, estuary, mangrove and coastal habitats.
- Field tools: water sampling bottle, plankton net, bio-scanner and water-quality meter.
- A traceable field journal and GREEN LAB digital microscope exercises.
- A cautious species-and-benefits field codex.
- A fictional BLACKWATER research-facility mystery, clearly separated from real science.
- A standalone Windows release target.

## Fastest route to a playable PC demo

If you want the quickest setup, open the project in Unity 6.6 (6000.6.8f1), wait for import to finish, then choose **Microalgae Hunter → Build → Build Complete Playable Demo**. The editor tool creates the Sarawak field scene, adds the first-person player and six field samples, creates the title menu, and places both scenes in Build Settings. Confirm the prompts and let Unity finish saving/importing.

When generation finishes, the quick-start tool automatically runs the structural demo preflight and writes its PASS / ERRORS / WARNINGS report to the Unity Console. MainMenu remains open. Press Play and choose **ENTER FIELD** to begin the first expedition. Fix preflight errors and Unity Console compile errors before playtesting; the preflight checks scene structure, not actual runtime behaviour.

This is an editor-assisted setup, not a prebuilt game download. The first successful Play Mode run is the milestone before making a Windows executable.

## Unity setup

1. Clone this repository and open it with the Unity 6.x version compatible with the project.
2. Wait for packages and scripts to finish importing.
3. From the Unity menu, choose **Microalgae Hunter → Environment → Build Sarawak Field Scene**.
4. Open `Assets/Scenes/Sarawak/SarawakFieldScene.unity`.
5. Choose **Microalgae Hunter → Gameplay → Setup Playable FPS + Field Samples**.
6. Save the scene. When ready to package the game, use **Microalgae Hunter → Build → Set Sarawak as Startup Scene** to place it first in Build Settings, then press Play.

The scene generator creates the environment as a separate scene. It does not overwrite the original Terminal, Oasis, Garden or Cockpit sample scenes.

## PC controls

| Input | Action |
|---|---|
| WASD | Move |
| Mouse | Look |
| Space | Jump |
| Shift | Sprint |
| 1 | Water sampling bottle |
| 2 | Plankton net |
| 3 | Bio-scanner |
| 4 | Water-quality meter |
| Q | Cycle tools |
| E | Interact / collect / use lab station |
| Left click or F | Bio-scanner pulse |
| J | Open/close field journal |
| R | Return to safe ground |
| M | Field map / objective waypoint |
| F1 | Objective checklist |
| G | Board / exit research 4x4 or river skiff |
| T | Weather panel |
| V | Observe nearby wildlife |
| Escape | Pause/menu |

The game currently targets PC. Mobile controls are not yet implemented or advertised as supported.

## Approved hybrid gameplay direction

The approved design combines field exploration and specimen collection with non-lethal tactical missions and a clearly fictional GREEN LAB Bio-Duel training simulation. Real specimen records and scientific notes remain separate from fictional gameplay effects. See [Hybrid Gameplay Design](Docs/Hybrid_Gameplay_Design.md) for the gameplay loop, boundaries and vertical-slice priorities.

## Scientific integrity

All in-game field measurements are illustrative scenario values, not real Sarawak environmental monitoring data. The scanner provides a preliminary observation only. It does not collect a sample or confirm species identity. The microscope exercise is a training simulation, not a real microscope image or taxonomic determination.

See:
- [Scientific Field Protocol](Docs/Scientific_Field_Protocol.md)
- [Playtest Matrix](Docs/Playtest_Matrix.md)
- [Windows Release Checklist](Docs/Windows_Release_Checklist.md)
- [Development Status](Docs/Development_Status.md)
- [Production Completion Plan](Docs/Production_Completion_Plan.md)

## Build status

This repository contains Unity source assets and Editor scene-generation tools. A standalone Windows executable is not included or claimed here. Complete the Play Mode checks and Windows release checklist before publishing a build.
