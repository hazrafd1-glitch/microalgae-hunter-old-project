# Large-scale demo preparation batch

This batch adds a read-only Editor preflight at **Microalgae Hunter > Build > Validate Playable Demo Setup**.

## Recommended one-pass sequence

1. Open the repository project in the recorded Unity editor version and wait for asset import and script compilation.
2. Run **Microalgae Hunter > Build > Build Complete Playable Demo** once. Confirm each generator prompt.
3. When the builder finishes, open the generated **SarawakFieldScene** and run **Microalgae Hunter > Build > Validate Playable Demo Setup**.
4. Read the complete preflight report in the Unity Console. Fix every structural error before starting Play Mode.
5. Run Play Mode and test the short demo route: menu → field → collect three samples → Field Journal → GREEN LAB → microscope review.
6. Only after that route works, make a Windows 64-bit build and test the executable outside the Editor.

## What the validator checks

- Both generated scene assets and their enabled Build Settings entries.
- Sarawak terrain, player, CharacterController, first-person controller, PlayerHealth and active Main Camera.
- At least three CollectAlgae specimens.
- GREEN LAB microscope station and Field Coordinator.
- River transect station, BLACKWATER evidence terminal and researcher rescue interaction.

The validator is read-only. It does not auto-create missing objects, and it does not prove runtime functionality, input handling, collision quality, UI readability, mission completion, graphics quality, performance or a successful Windows build. Its full report is written to the Unity Console.

## Scope discipline

The first demo is a vertical slice, not the full game. Prioritise a reliable field research loop and defer optional side content, production character models, facial animation, voice acting and later story chapters until the loop is verified.
