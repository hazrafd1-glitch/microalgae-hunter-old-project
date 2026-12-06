# Development Status

This page distinguishes source-level implementation from features that still require scene setup or runtime validation.

## Implemented in source

- Separate Sarawak-inspired field-scene generator and gameplay setup menu.
- Procedural river valley, rainforest terrain styling, research camp and lab/facility environment blockout, plus an automatically generated winding riverbank expedition trail on first scene creation.
- Generated tropical vegetation leaves clear approach space around all six field-sample locations so foliage is less likely to hide specimens or obstruct sampling.
- Vegetation placement is weighted by river distance: grasses and shrubs are more common along the water margins, while palms are more common in the forest interior. The editor's random state is restored after deterministic placement.
- The expedition trail offset now follows the river's widening profile, keeping the lower-estuary path on the bank instead of overlapping the water mesh.
- Collected specimen records now include scenario elapsed time, bottle/net-specific sampling limitations, and practical sample labelling, handling and cross-contamination reminders. These are field-workflow teaching notes; all generated readings remain explicitly simulated.
- Generated field specimens now receive a slim emissive ground halo using the existing shared marker material. The halo has no collider or runtime animation, improving visibility with minimal gameplay overhead.
- Optional editor-applied tropical daylight atmosphere preset with canopy-toned ambient light and inexpensive distance haze; no runtime foliage, particles or post-processing overhead.
- Editor setup for a first-person player, camera, field kit and six habitat samples.
- Gameplay setup checks for actual CollectAlgae components rather than assuming every child under the sample root is a specimen, so decorative child objects do not prevent initial sample creation or shift profile assignment.
- PC movement, menu, pause, rescue and tool switching.
- Bottle/net sample collection, scanner-only observation and meter-only readout behaviour.
- Active field-tool HUD and aiming reticle for both generated and preconfigured equipment holders.
- Bio-scanner pulse behaviour is attached for both generated fallback kits and pre-authored equipment holders.
- Collection validation that only accepts the water-sampling bottle or plankton net; scanner feedback is paced to avoid repeated message spam.
- Unique expedition sample IDs and field journal records.
- GREEN LAB slide-review progression, field report, codex, sampling protocol and research objectives.
- Bio-scanner pulse is a cooldown-limited, non-lethal defensive disruption; it does not damage or kill threats.
- Sample interaction prompt changes by selected equipment: bottle/net collect, bio-scanner observes, water-quality meter reads simulated conditions.
- BLACKWATER access prerequisites and fictional evidence recovery/transmission.
- Live GREEN LAB clearance progress at the BLACKWATER security door (samples, slide reviews and habitat diversity), with timed feedback when access is denied or granted.
- Persistent field HUD advances the current objective through sample collection, GREEN LAB slide/habitat requirements, BLACKWATER door access, evidence recovery/transmission and the four-person lower-access rescue objective.
- Exploration field guide gives tiered proximity hints and tool-specific interaction guidance while preserving clue-led navigation without exact GPS markers.
- BLACKWATER campaign status tracking for door access, field-log recovery and evidence transmission; evidence state resets for a new expedition. The lower-access holding bay and four researcher rescue interactions are represented in the generated scene as temporary blockout content; final character art and Unity runtime validation remain pending.
- Scrollable BLACKWATER evidence terminal text for longer story records and mission updates; terminal objective wording matches the playable recover-and-transmit sequence.
- Scrollable field journal and long GREEN LAB research panels.
- Field journal now records both portable water-quality meter readings and preliminary bio-scanner observations separately from collected specimens; these entries are clearly labelled as simulated or screening-only and do not count as secured samples. Scanner observation entries use readable line breaks in the journal.
- Player incapacitation feedback and recovery at the last safe position.
- Field codex and scientific protocol now include *Scenedesmus obliquus* morphology context and *Microcystis aeruginosa* harmful-bloom safety guidance, explicitly noting that toxin production is strain-dependent and cannot be diagnosed visually.
- Scientific and release documentation.

## Must still be verified in Unity

- Open and save the generated Sarawak scene.
- Confirm all generated geometry, terrain, colliders, lighting and player spawn work as intended.
- Confirm the gameplay setup menu can be run more than once without duplicating samples or player objects.
- Test every control and objective in Play Mode.
- Confirm the full mission path from first field sample through GREEN LAB and BLACKWATER evidence.
- Check UI readability at multiple resolutions.
- Profile CPU, GPU and memory on a modest Windows PC.
- Resolve any Console warnings/errors or missing asset references.

## Not yet claimed as complete

- A polished final art pass with production-quality tropical vegetation, water, architecture and character animation.
- A complete audio and music pass.
- Full enemy navigation, encounter balancing and a complete combat progression loop.
- Mobile/touch support.
- Automated build pipeline and signed installer.
- Public standalone Windows download.

## Release principle

A feature is not considered complete merely because its C# source exists. It must be attached to the correct scene objects, tested in Play Mode and included in a working standalone build before being described as release-ready.
- Added an in-game scientific reference note and a traceable source-policy section citing UNESCO-IOC microalgae monitoring guidance, WHO cyanobacteria guidance and the IOC-UNESCO/WoRMS harmful-microalgae taxonomy reference. Species claims and simulated readings remain explicitly distinguished.
- Added a dedicated GREEN LAB SOURCES screen, separate from the species codex, with traceable UNESCO-IOC/IAEA, WHO, IOC-UNESCO HAB and WoRMS references plus responsible field-research and biosecurity guidance. Added source-menu and ethics regression checks; Unity UI verification remains pending.
- Expanded the dedicated GREEN LAB SOURCES screen and scientific bibliography with three peer-reviewed microalgae application reviews (Applied Phycology 2020, Journal of the Science of Food and Agriculture 2023, and Marine Drugs 2016), including DOI/PMC links and explicit strain, condition, safety and non-medical-claim caveats. Added a regression test for bibliography visibility.
- Added an interactive GREEN LAB microscope reasoning check: players must reject the claim that habitat alone identifies a microalgae species before a slide is counted as reviewed. Incorrect answers receive corrective feedback; correct answers advance analysis progress. Playtest regression coverage added; Unity runtime/UI validation remains pending.
- Expanded the GREEN LAB microscope reasoning check into three sequential evidence questions covering habitat limits, cyanobacterial toxin uncertainty, and preliminary bio-scanner screening. Each question provides targeted corrective feedback; a sample only counts as analysed after all three are answered correctly. Playtest coverage updated; Unity runtime/UI validation remains pending.

- Added a persistent four-character selection panel to the title menu: Dr. Z (default and central protagonist), Dr. Ren, Dr. Aya and Dr. Sfiso. The selected name and role are shown in the menu; selection is saved locally with PlayerPrefs. Character descriptions avoid ethnicity, nationality and origin labels. Portraits and production 3D model swapping are not yet connected and remain an art/integration task.

- Extended the four-character selection: optional avatar slots can now be connected under a player child named `CharacterVisuals`, with child names `DrZ`, `DrRen`, `DrAya` and `DrSfiso`. The controller activates the selected slot when one exists, retains Dr. Z as the default, and displays the selected researcher name in the field HUD. No production meshes or portrait textures are included yet; without assigned visual slots the existing player presentation remains unchanged.

- Expanded the unlocked BLACKWATER story dossier with fictional personnel files for Dr. Liyana (Phycologist), Dr. Hafiz (Environmental Scientist), Dr. Mei Lin (Biotechnologist), Dr. Arman (Veteran Ecologist), and person of interest Dr. Viktor Kade. The dossier reads live rescue progress and, at 4/4, unlocks four distinct witness accounts plus a structured evidence-comparison task list. Statements distinguish observation from inference and do not present Dr. Viktor Kade's guilt or relay authorisation as proven.

- Expanded the BLACKWATER evidence terminal into a three-fragment investigation. Players must open the Culture Vessel Report, Power Relay Audit and Lower-Level Message tabs before the field-log recovery action becomes available. Each fragment has a reviewed indicator; recovery and transmission remain sequential. Clue text distinguishes recorded observations from unconfirmed identity, toxin status, authorisation and personnel condition.

- GREEN LAB mission objectives and the story dossier now read live BLACKWATER rescue progress: the lower-access holding bay is identified as implemented scene-generator content, the four-person rescue objective advances dynamically, and a completed rescue unlocks a debrief lead to investigate the relay shutdown and management decisions.
- Added `BlackwaterRescueScientist.cs`, a reusable non-combat NPC interaction component for missing BLACKWATER researchers. The shared HUD reports rescue progress from 0/4 to 4/4, announces completion, draws only once for the group rather than stacking four copies, and resets rescue progress cleanly for a new play session. Attach it to a researcher NPC root with a collider; set the display name, role and rescue message in the Inspector. By default, E interaction is locked until the field log has been transmitted to GREEN LAB. Successful interactions record the researcher once and show a short rescue confirmation. NPC placement, character models, animations, voice and a dedicated rescue level are not included yet.
- Extended the Sarawak scene builder to generate a BLACKWATER lower-access personnel holding bay with four named researcher interaction placeholders (Dr. Liyana, Dr. Hafiz, Dr. Mei Lin and Dr. Arman). Each capsule proxy has a collider and the evidence-gated rescue component, so the rescue interaction is represented in the generated scene rather than existing only as an unattached script. These are simple capsule blockout proxies, not final human models, rigs, animation or voice; the generated scene still needs to be rebuilt/upgraded and tested in Unity.

- Corrected the GREEN LAB story dossier's malformed science/fiction heading and removed stale claims that rescue gameplay is not implemented. The post-rescue debrief now presents the four researchers' fictional statements, maps them to the three recovered facility evidence fragments, and explicitly identifies what remains unverified. Source-level delimiter checks passed; Unity compilation, UI layout and Play Mode behaviour have not been tested.
- Updated the BLACKWATER evidence terminal's next-story lead to point to the now-playable holding-bay rescue after field-log transmission; removed stale future-content wording and reiterated that the three fragments do not identify who authorised the relay shutdown. Source-level delimiter checks passed; Unity compilation and Play Mode validation remain pending.
- Added an interactive post-rescue GREEN LAB evidence review with three reasoning checks linking Liyana's microscopy concern to the culture-vessel report, Hafiz's outage record to the relay audit, and Arman's access recollection to the incomplete lower-level message. Each question accepts only the conclusion supported by the available record, provides corrective feedback for over-interpretation, tracks 0/3 to 3/3, and ends by stating that the authorisation chain remains unresolved. This is session-local UI progress; Unity compilation, navigation, screen-size layout and Play Mode tests remain pending.
- Open-world transport prototype: generated Sarawak field scenes now place a drivable forest-green research 4x4 beside the outpost. `FieldVehicleController` supports enter/exit with G, arcade Rigidbody acceleration/reverse/steering, speed limiting, braking and a vehicle-follow camera; the player FPS controller is paused while driving and restored on exit. PC controls help and the in-vehicle prompt explain the controls. This is a lightweight blockout vehicle, not a finished vehicle model or traffic system; Unity compile, physics, terrain slope, camera and Play Mode tests remain pending.
- Added a lightweight Sarawak world map to the generated player rig. A compact map marks the field outpost, GREEN LAB and BLACKWATER; M expands it to a larger schematic map with the player's live position. PC help/HUD now list the map shortcut. The map is intentionally schematic and not a GPS route or terrain-accurate minimap; Unity UI scaling and in-game positioning remain to be tested.
- Added a non-destructive editor upgrade command, `Microalgae Hunter/Gameplay/Add Field 4x4 to Current Scene`, so an existing open Sarawak scene can receive the vehicle without rebuilding the terrain, river, laboratories or rescue bay. The existing playable-setup command also adds the world-map component to the player when rerun.
- Improved the 4x4 driving view with a mouse-orbit third-person follow camera. The camera pivots from above the vehicle and the player can look around independently of steering; the camera is restored to the first-person rig when exiting. This remains a blockout camera and needs in-Unity collision/occlusion and sensitivity tuning.
- Added `SarawakEnvironmentDirector` to the generated Sarawak field scene. It drives a lightweight 20-minute day/night cycle using the existing directional sun, ambient light and fog, displays a live in-game clock and DAY/NIGHT state, and lets the player switch between clear and tropical-mist ambience with T. No weather particle simulation, rain physics or post-processing package is required. Existing scenes can use `Microalgae Hunter/Environment/Add Day-Night Cycle to Current Scene`. Runtime lighting, exposure, fog density and time progression still require Unity Play Mode tuning.
- World-map vehicle tracking refinement: while the player is seated in the 4x4, the YOU marker follows the vehicle's world position and is labelled `YOU / 4x4`; on foot it returns to the player transform. The environment controller now also restores the scene's previous ambient mode and sun settings when unloaded.
- Added a lightweight observation-only wildlife population to the generated Sarawak open-world scene: two proboscis monkey groups (`Nasalis larvatus`), two rhinoceros hornbills (`Buceros rhinoceros`) and two Asian water monitors (`Varanus salvator`). Animals are assembled from simple low-cost primitive meshes, roam within local radii without NavMesh or combat AI, and show nearby common/scientific names plus habitat notes. The prompt also follows the 4x4 when the player is driving. The editor menu `Microalgae Hunter/Environment/Add Sarawak Wildlife to Current Scene` upgrades an existing terrain scene without rebuilding the world. These are stylised blockout models, not final wildlife art or a population/ecology simulation; scale, placement, movement and GUI visibility require Unity Play Mode review.
- Wildlife sightings can now be logged with V when a player is close enough to an animal. Each animal can be recorded once per scene session; the record includes its common/scientific name, habitat note and a reminder that no specimen was collected. Entries appear in a dedicated WILDLIFE OBSERVATIONS section of the existing SARAWAK FIELD JOURNAL (J). The action works from the main camera, including while seated in the 4x4. PC controls help/HUD now list V.
- Added Field Coordinator Nara at the Sarawak research outpost. Aim at the NPC and press E to open two optional contracts: Living River Survey (record three wildlife sightings with V; reward 30 research credits) and Microalgae Baseline (collect three field samples; reward 25 research credits). Contracts are accepted with 7 and 8, and completed rewards are claimed with C. Both contracts can be accepted; progress reads the live wildlife-observation journal count and collected-sample count. Credits are a mission reward counter only; no equipment shop/economy is implied yet. NPC is a lightweight capsule-based visual blockout. An editor upgrade menu adds the coordinator to an existing terrain scene without rebuilding it.

- Improved Field Coordinator Nara with context-sensitive briefing text. Her dialogue now responds to whether the player has accepted either/both contracts, current wildlife/sample progress, completed-but-unclaimed rewards, and claimed rewards; existing field records can still count when a contract is accepted later. Added subtle head tracking toward the player camera for a more responsive NPC interaction. The wildlife contract wording now accurately states that V records are automatically added to the Field Journal. These are lightweight scripted presentation cues, not voice acting or a full dialogue tree. Unity compile, scene appearance and Play Mode behaviour remain unverified.
