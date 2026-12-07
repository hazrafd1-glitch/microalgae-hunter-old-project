# Microalgae Hunter — Windows Release Checklist

This checklist is the release gate for a standalone Windows build. A successful GitHub commit is not a playable build: complete the Unity checks below before sharing a public download.

## 1. Prepare the playable scene

1. Open the project in the Unity version recorded by the project (Unity 6.x).
2. Wait for package import and script compilation to finish. Resolve every Console error before continuing.
3. Run **Microalgae Hunter → Environment → Build Sarawak Field Scene**.
4. Open `Assets/Scenes/Sarawak/SarawakFieldScene.unity`.
5. Run **Microalgae Hunter → Gameplay → Setup Playable FPS + Field Samples**.
6. Save the scene. Confirm that the player, camera, four research tools, six field samples, GREEN LAB, river, bridge and BLACKWATER area are present.
7. Keep **MainMenu** as enabled Build Settings scene 0 and **SarawakFieldScene** as enabled scene 1. The title menu launches the field scene; preserve other enabled scenes after these two. Do not remove original sample scenes from the project.

## 2. Required Play Mode checks

- [ ] Main menu appears and the cursor is visible.
- [ ] Start Expedition captures the cursor; mouse look and WASD movement work.
- [ ] Escape opens the pause/menu state and restores the cursor.
- [ ] Space jumps; Shift sprints; R returns the player to safe ground.
- [ ] 1–4 select bottle, plankton net, scanner and water-quality meter; Q cycles tools.
- [ ] E opens nearby sample information. Bottle/net can secure a sample.
- [ ] Water-quality meter shows a readout but does not collect a sample.
- [ ] Bio-scanner pulse (left-click/F) reports a preliminary observation and does not collect a sample.
- [ ] J opens and closes the field journal. Long entries can be scrolled.
- [ ] GREEN LAB opens with E. Each slide can be reviewed once per expedition.
- [ ] Field report shows sample ID, habitat, collection tool, method and simulated readings.
- [ ] Research objectives update when samples and slide reviews are completed.
- [ ] BLACKWATER security door remains locked until all research prerequisites are met.
- [ ] Evidence terminal can recover and transmit the fictional field log.
- [ ] Taking damage displays feedback. Incapacitation stops movement and offers checkpoint recovery.
- [ ] No critical Console errors, missing references, invisible colliders or soft-locks remain.

## 3. Performance and compatibility

- Test at 1920×1080 and 1280×720.
- Test a low/medium graphics preset on the minimum intended PC.
- Check frame rate while looking across the river, vegetation and GREEN LAB.
- Check memory use after a 20-minute session and after entering/exiting lab panels.
- Confirm that the game remains usable at common Windows display scaling settings.
- The current control implementation is PC-first. Do not advertise mobile support until touch movement, look, interaction and tool selection are implemented and tested.

## 4. Windows build

1. Open **File → Build Profiles** (or **Build Settings**, depending on Unity version).
2. Select Windows, 64-bit.
3. Confirm the Sarawak field scene is enabled and first in the scene list.
4. Set product name to **Microalgae Hunter** and choose a version number.
5. Build to a clean output folder outside the Unity project.
6. Test the executable on a second Windows account or PC that does not have the Unity Editor installed.
7. Include a short README with controls, minimum requirements, known limitations and the educational/simulation disclaimer.
8. Zip the complete build folder; do not distribute only the executable.

## 5. Release sign-off

A release is ready only when the scene has been tested in Play Mode, a Windows build completes without errors, and the standalone build has been opened and played on a separate Windows environment. Record the Unity version, build date, version number and test machine with each release.

## Current status

The source scripts and Editor scene-generation tools are maintained in GitHub. The Sarawak scene is generated locally by the Editor menu and must be saved and tested in Unity. A Windows x64 build workflow is now provided under **Microalgae Hunter → Build → Build Windows x64 Release**. It has not yet been run in the user's Unity Editor; no standalone Windows executable is currently claimed.


## One-week demo target

Use [One_Week_Playable_Demo_Plan](One_Week_Playable_Demo_Plan.md) to time-box the first playable PC demo. Prioritise the menu-to-field transition, movement, distinct sampling tools, Field Journal and one GREEN LAB research loop. Production character models, voice acting, full combat progression and mobile support are not release blockers for this first prototype. A Unity Play Mode prototype must not be described as a standalone Windows release until a Windows build has been launched and tested outside the Editor.

## Expanded one-week demo smoke test

Run [Week_One_Demo_Runtime_Smoke_Test](Week_One_Demo_Runtime_Smoke_Test.md) before calling the vertical slice playable. It covers launch, movement/recovery, the three distinct research-tool behaviours, Field Journal, GREEN LAB and standalone Windows validation.

## BLACKWATER threat-resolution rules

- Human security: disrupt, approach and press E to capture; do not make killing a required objective.
- Security drones: disrupt, approach and press E to disable.
- Scientists: investigate or rescue; never classify coerced researchers as combat targets.
- Wildlife: observe from a respectful distance; never hunt or capture.

Assign `EnemyHealth.Threat Type` correctly in each scene. The source supports capture/disable interaction, but scene assignments and interaction range still require Play Mode verification.

The Sarawak scene builder now places a temporary human-security capture target and a patrol-drone disable target inside BLACKWATER. The builder assigns `HumanSecurity` and `SecurityDrone` threat types automatically. Confirm door gating, scanner raycast and E interaction in Play Mode; these are still placeholder meshes.

## Discovery and encounter HUD validation

The game direction now includes habitat exploration and scientific specimen collection, paired with non-lethal tactical BLACKWATER encounters. Validate the nearby threat integrity indicator, scanner ready/recharge message, and capture/disable prompt in Play Mode at the intended PC resolution. The Field Journal is the collection catalogue; organisms are not battle units.

## BLACKWATER line-of-sight and scanner timing
- The threat controller now gates pursuit and attacks on a line-of-sight raycast, and the scanner's default disruption window is three seconds.
- Verify that cover blocks detection and attacks, open sight restores pursuit, and the player can complete capture/disable before disruption expires.
- This is not NavMesh navigation; validate the generated level layout for narrow passages, obstacles and inaccessible threats.


## Automated Windows build workflow

The Editor command **Microalgae Hunter → Build → Build Windows x64 Release** checks that MainMenu and SarawakFieldScene are enabled at indices 0 and 1, switches to Windows x64 when needed, builds to the ignored Builds/Windows/ folder, reports the Unity build summary and writes a player README after a successful build. It does not replace the preflight validator or Play Mode testing. The generated folder must be tested outside the Editor and distributed as a complete folder/archive, not as the EXE alone.
