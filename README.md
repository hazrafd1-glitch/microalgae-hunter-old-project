# Microalgae Hunter

**Microalgae Hunter** is a PC-first, educational exploration game about aquatic microalgae, field sampling and laboratory observation, set in a tropical Sarawak-inspired environment.

The intended experience combines:
- Exploration of rainforest river, peat-swamp, estuary, mangrove and coastal habitats.
- Field tools: water sampling bottle, plankton net, bio-scanner and water-quality meter.
- A traceable field journal and GREEN LAB digital microscope exercises.
- A cautious species-and-benefits field codex.
- A fictional BLACKWATER research-facility mystery, clearly separated from real science.
- A standalone Windows release target.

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
| Escape | Pause/menu |

The game currently targets PC. Mobile controls are not yet implemented or advertised as supported.

## Scientific integrity

All in-game field measurements are illustrative scenario values, not real Sarawak environmental monitoring data. The scanner provides a preliminary observation only. It does not collect a sample or confirm species identity. The microscope exercise is a training simulation, not a real microscope image or taxonomic determination.

See:
- [Scientific Field Protocol](Docs/Scientific_Field_Protocol.md)
- [Playtest Matrix](Docs/Playtest_Matrix.md)
- [Windows Release Checklist](Docs/Windows_Release_Checklist.md)
- [Development Status](Docs/Development_Status.md)

## Build status

This repository contains Unity source assets and Editor scene-generation tools. A standalone Windows executable is not included or claimed here. Complete the Play Mode checks and Windows release checklist before publishing a build.
