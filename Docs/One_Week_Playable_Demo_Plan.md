# Microalgae Hunter — 7-Day Playable PC Demo Target

## Goal

Prepare a small, honest, playable Windows/PC demo in seven focused workdays. This is a time-boxed target, not a promise that a polished full game or production-quality character art will be finished in one week.

The demo is successful when a player can launch the title menu, enter the Sarawak field, move and look around, use the core field tools, secure samples, read the Field Journal, and complete one short research loop without a blocker or critical error.

## Scope lock for the first demo

### Must work
- Main Menu opens and ENTER FIELD loads the generated Sarawak field scene.
- WASD movement, mouse look, jump, sprint, safe-ground recovery and pause work.
- Bottle/net collection is distinct from scanner-only observation and meter-only readout.
- At least three field samples can be collected and their records reviewed in the Field Journal.
- GREEN LAB can be reached and its first microscope/reasoning interaction can be completed.
- The player can understand the next objective without needing a science background.
- A Windows 64-bit build can be produced and opened on a PC after Play Mode checks pass.

### Explicitly deferred if time is short
- Final realistic 3D faces, character rigs, facial animation and voice acting.
- Full combat/AI navigation and every BLACKWATER story chapter.
- Mobile/touch support, multiplayer, installer/signing and advanced cinematic polish.
- Any claim that generated sample readings are real environmental monitoring data.

## Seven-day work plan

| Day | Focus | Exit condition |
|---|---|---|
| 1 | Open the exact Unity 6.6.8f1 project, allow import/compile, run the quick-start scene builder | MainMenu and Sarawak field scenes exist; no blocking compile errors |
| 2 | First Play Mode pass: menu, scene transition, spawn, movement, camera, pause and recovery | Player can enter and safely explore the field |
| 3 | Field tools and sample loop: bottle, net, scanner, meter, prompts and sample collection | Tools behave distinctly; at least three samples can be secured |
| 4 | Field Journal, GREEN LAB and first microscope reasoning sequence | Sample records are readable and one research loop can be completed |
| 5 | Fix blockers, UI layout, objective clarity and obvious collision/spawn issues | No known progression blocker in the short demo path |
| 6 | Windows 64-bit build and clean-machine/second-account launch test | Build starts outside the Unity Editor and reaches gameplay |
| 7 | Regression pass, performance spot-check, known-issues note and demo handoff | Shareable demo build or a precise blocker report |

## Stop/go rules

- Do not spend the first week expanding optional wildlife, extra chapters or decorative systems while the core playable loop is unverified.
- A source commit is not proof of a working Unity scene. Record actual Editor/Play Mode results.
- If Day 1 reveals project import, package or compile blockers, fix those before adding features; the seven-day target must move rather than hide the blocker.
- If a Windows build cannot be validated by Day 6, label the result a Unity Play Mode prototype, not a standalone release.

## Current starting point

The repository has an Editor quick-start command at Microalgae Hunter > Build > Build Complete Playable Demo. The project records Unity 6000.6.8f1. The command generates the field scene, adds the first-person player and six samples, then creates the title menu and Build Settings entries. It still requires Unity Editor execution and runtime verification on the development PC.

## Objective tracker integration

- The quick-start setup now attaches a live, plain-language objective checklist to the player. F1 toggles it without pausing gameplay.
- The tracker summarizes sample collection, habitat coverage, slide review and supporting river transects, then guides the player through BLACKWATER evidence/rescue, GREEN LAB debrief and the non-lethal director finale.
- It is a presentation layer over existing progression, not a new source of mission truth. Validate all stage changes in Play Mode before packaging a Windows build.
