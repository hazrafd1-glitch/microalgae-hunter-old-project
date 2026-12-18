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
- Editor-only phytoplankton visual upgrade adds six microscopy-inspired 3D morphology styles (coccoid cell, colonial cells, helical filament, diatom-like frustule, flagellate-inspired form and cell chain) to existing collectible sample markers while preserving their root collection colliders. These are educational morphology illustrations, not confirmed species identifications; scene generation and visual quality still require Unity Editor inspection.
- Gameplay setup checks for actual CollectAlgae components rather than assuming every child under the sample root is a specimen, so decorative child objects do not prevent initial sample creation or shift profile assignment.
- PC movement, menu, pause, rescue and tool switching.
- Bottle/net sample collection, scanner-only observation and meter-only readout behaviour.
- Active field-tool HUD and aiming reticle for both generated and preconfigured equipment holders.
- Bio-scanner pulse behaviour is attached for both generated fallback kits and pre-authored equipment holders.
- Collection validation that only accepts the water-sampling bottle or plankton net; scanner feedback is paced to avoid repeated message spam.
- Unique expedition sample IDs and field journal records.
- Field Journal expedition records now persist locally through PlayerPrefs JSON: secured sample records, water-quality and bio-scanner observations, wildlife observations, river transects, and collected sample names are restored on a new scene/session. Previously collected named specimens are hidden again to prevent recollection. Save writes occur when records are added; source-level checks only, and storage migration, duplicate sample-name handling, app restart and scene-transition behaviour still require Unity runtime testing. River-transect station IDs are also restored so revisiting a station does not create duplicate transect records after a scene/session reload.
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


- BLACKWATER rescue interactions now use one active shared controller for the four researcher proxies: one camera lookup/raycast and one E-key check per frame, with prompt ownership handed to another active researcher if the current HUD owner is disabled. Rescue gating, unique researcher IDs and the four-person count remain intact. Source-level checks completed; Unity Play Mode validation is still required.


- GREEN LAB now provides a final BLACKWATER campaign closure step: after all four researchers are assisted, players must verify three evidence conclusions and explicitly file the final field debrief. The mission board distinguishes rescue completion from chapter closure and retains the unresolved-authorisation evidence standard. Source checks only; Unity UI/Play Mode validation remains pending.

- Added Mission 03, Tidal Frontier, as the next GREEN LAB deployment after the River Recovery report is filed. The generated Sarawak field scene now includes an optional Tidal Mangrove Reserve upgrade with a boardwalk, observation deck, mangrove-style vegetation, an intertidal mudflat and shallow tidal pool, a Collared Kingfisher (*Todiramphus chloris*) and a Mudskipper (*Periophthalmus argentilineatus*), plus an optional Little Egret (*Egretta garzetta*) field-guide encounter. The egret is not required to file the report. All three animals use the existing observation-only wildlife system; players must log each once from a respectful distance and submit the Tidal Frontier report from MISSIONS. This is a simulated training encounter, not a real wildlife census. The reserve can be added to an existing scene from the Environment menu. Source-level implementation only; scene appearance, species model quality, pathing and Play Mode progression remain unverified.
- Mission 03 report state currently lives in the active GREEN LAB component/session and is not saved across scene reloads. Persistent campaign save data remains a separate task.


## Scene-scoped demo preflight

- The structural demo validator now enumerates components only from the specific `Scene` being checked, including inactive child objects. Main Menu checks and Sarawak field checks can no longer accidentally pass because a matching object happens to exist in another additively loaded scene. Root-player lookup is also scoped to the field scene. This improves preflight accuracy when validating MainMenu and SarawakFieldScene together. Source-level inspection completed; Unity Editor compilation and validator execution remain unverified.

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

- Added a lightweight river research skiff and timber boarding jetty to newly generated Sarawak field scenes. The skiff uses a kinematic, low-cost movement controller constrained to the generated meandering river corridor, follows the local terrain-derived water surface, and supports third-person mouse-look. G boards at the jetty; WASD drives/steers; disembarking is only allowed near the fixed jetty landing point so the player is not dropped into open water. The boat is a blockout model, not a detailed vessel or water-physics simulation. Existing scenes can add it with `Microalgae Hunter/Gameplay/Add River Research Boat And Jetty`. The world map now tracks the skiff and labels the player marker YOU / SKIFF. Existing field sample, scanner, meter and wildlife-observation interactions continue to use the main camera position, so they can be tested from the boat when within their normal interaction ranges. PC controls guide updated. Unity compilation, river-boundary tuning, camera, boarding, docking, sample interaction and Play Mode tests remain pending.

- Transport usability refinement: the player controller now remains enabled while the 4x4 or research skiff is occupied, but suppresses on-foot movement and HUD hints. This keeps the existing Escape pause/menu interface available during both driving modes without allowing the on-foot controller to move the parked player rig. The skiff navigation path now uses the same Catmull-Rom samples as the visible river mesh rather than straight control-point chords, reducing corner-cutting. The expanded map includes a RIVER JETTY landmark and uses the full-size YOU marker for both transport modes. These changes are source-checked only; pause/resume, camera and river alignment still require Play Mode validation.


- Added four optional boat-based river transect stations along the generated river corridor: Upper Canopy Reach, Forest Bend, Peatland Transition and Lower Estuary Reach. When aboard the research skiff and within station range, press V to log a one-time station observation in the Field Journal. Entries describe habitat context and the observation method only; they do not fabricate water-quality readings, specimen collection or species identification. Stations use lightweight buoy markers and do not add physics colliders. The existing wildlife V observation remains available on foot and from the boat. Unity scene placement, station visibility, interaction range and input overlap require Play Mode verification.

- Input clarity refinement: boat transect stations now use B to log a habitat transect, leaving V dedicated to wildlife sightings. This prevents a single keypress near a buoy and wildlife agent from unintentionally creating two different records. Unity input backend and HUD prompt still require Play Mode verification.


- GREEN LAB river transect review: added a dedicated TRANSECTS panel to the microscope station. It summarises the four designed river reaches, displays the player's recorded station notes, and explains which comparisons are valid habitat context versus measurements that require calibrated instruments or laboratory methods. Empty-state guidance directs players back to the skiff buoys. The panel explicitly labels records as training observations, not real Sarawak monitoring data, and does not invent pH, salinity, species or toxin results. Source-level implementation only; Unity layout, input and runtime behaviour still require Play Mode verification.


- Expedition objective integration: GREEN LAB's MISSIONS panel now tracks the four optional river transect stations (0–4) alongside the three core research objectives. It directs players to board the skiff, press B at each buoy and review the notes in TRANSECTS. Transect completion is explicitly optional and does not alter the existing three-objective story unlock gate. Source-level change only; confirm the count, reset behaviour and panel layout in Unity Play Mode.


- Consolidated GREEN LAB Field Report: expanded REPORT to combine secured specimen metadata and simulated readings with the player's river transect notes and wildlife sightings. The report remains useful when no specimens have been collected, clearly separates specimen records, visual transects and wildlife observations, and explicitly states that scenario values are not real Sarawak measurements. Added a read-only wildlife journal accessor for this report. Source-level implementation only; verify scrolling, empty states and all record categories in Unity Play Mode.


- Consolidated GREEN LAB report extension: REPORT now includes the separate Field Observation journal category, with counts for water-quality meter readouts and preliminary bio-scanner screenings. These are distinct from collected specimens, transect stops and wildlife sightings. The report states that scanner screening is not species identification and all meter values are illustrative. Source-level only; verify report layout and record categories in Unity Play Mode.


- Optimised the ambient Sarawak wildlife field-guide prompts: player, main-camera and field-vehicle references are cached once per wildlife agent instead of repeatedly searching the scene during every GUI frame. The observation card now uses real line breaks between common name, scientific name, habitat note and the V observation instruction. Wildlife remains observation-only and uses the existing lightweight local roaming behaviour. Source-level change only; verify prompt placement, vehicle tracking, observation input and low-spec performance in Unity Play Mode.
- Aligned wildlife sighting validation with the visible observer position in the field 4x4: while driving, both the nearby observation prompt and the V-to-log distance check use the vehicle position rather than the offset third-person camera. On foot, the camera position remains the observation reference. This prevents a visible vehicle prompt from offering an observation that is then rejected solely because the chase camera sits farther away. Skiff-specific observer alignment still requires its own runtime check.

- Extended wildlife observer tracking to the river research skiff. Each wildlife agent now caches the skiff controller alongside the player camera and 4x4 controller; one shared observer-position method drives both the visible proximity card and V-key journal validation. While aboard the skiff it uses the skiff position, while driving the 4x4 it uses the vehicle position, and on foot it uses the player position (with camera fallback if the player transform is unavailable). This closes the source-level distance mismatch across all three modes; Unity Play Mode checks for skiff camera/UI behaviour and input still remain pending.

- Improved river transect station efficiency and range consistency. Each station now caches the skiff controller and main player camera once at startup instead of searching the scene during Update/OnGUI. Both the B-key validation and visible station prompt use the skiff's world position, avoiding false range failures caused by the offset chase camera. The station remains boat-only and keeps its existing one-time journal recording behaviour. Unity Play Mode verification is still required for all four buoy positions and camera/UI presentation.


- Optimised the Sarawak field map by caching the 4x4 and research-skiff references once at startup instead of searching the scene during every GUI draw. The live YOU marker continues to follow the occupied transport (`YOU / 4x4` or `YOU / SKIFF`) and returns to the player transform on foot. Source-level checks passed; map visibility, scene setup and runtime transport switching still require Unity Play Mode verification.


- Hardened the Sarawak world clock against invalid runtime duration/hour values by enforcing a safe minimum full-day duration and wrapping the starting hour. Cached the clock and weather-hint IMGUI styles so the environment HUD does not recreate those styles on every GUI event. Source-level checks passed; day/night visuals, weather switching and low-spec performance still require Unity Play Mode verification.


- Optimised the first-person controller's health-state checks by caching the optional `PlayerHealth` component once during `Awake`. Per-frame death checks and incapacitation recovery now reuse the cached reference rather than calling `GetComponent` repeatedly. The controller remains compatible with player rigs that do not have a `PlayerHealth` component. Source-level checks passed; Unity compilation and death/recovery Play Mode behaviour remain to be verified.


- Optimised the first-person controller's IMGUI by caching the title/menu heading, body text and gameplay help GUI styles. `OnGUI()` now ensures the styles exist once and reuses them across GUI events instead of constructing new GUIStyle instances during each draw. Style sizing remains responsive to the initial screen width; visual checks at multiple resolutions and after UI skin changes are still required in Unity.


- Optimised the sample collection HUD and Sarawak Field Journal IMGUI: cached the field-log panel/message, journal heading/body, habitat guide and fallback prompt/card GUI styles instead of allocating them on every `OnGUI` draw. Cached styles are rebuilt only when the active GUI skin or screen dimensions change, preserving responsive font sizing after a resolution change. Source-level checks confirm all ten style constructions are inside the one-time refresh method and draw methods reuse cached references. Unity compilation, visual layout and Profiler allocation checks remain outstanding.

- Removed another recurring HUD allocation: the objective progress label now reads the existing `collectedCount` field instead of creating a fresh sample-record array just to obtain its length on every GUI draw. The journal/report APIs still return record snapshots when callers explicitly request them.


- Transport interaction HUD optimisation: the field 4x4 and research skiff now calculate their nearby entry/boarding prompt state during `Update` and let `OnGUI` draw from that cached boolean, rather than repeating player-to-vehicle distance checks on every GUI event. The skiff's dock-range disembark hint is cached in the same way. The 4x4 also returns from its input update while `Time.timeScale` is zero, preventing vehicle entry/exit or driving input during a paused expedition; both entry prompts are hidden while paused. Player lookup remains lazy so a player spawned after the vehicle can still be found. Unity Play Mode checks for pause, boarding, disembarking and prompt range remain outstanding.


- BLACKWATER door and equipment HUD optimisation: `BlackwaterFacilityDoor` now caches the active main camera reference and refreshes it only if it becomes unavailable, and reuses a prompt GUI style that is rebuilt only when the GUI skin or screen dimensions change. `WeaponSwitch` similarly caches its field-kit HUD style rather than allocating a new `GUIStyle` for each `OnGUI` event. Door prompt wording, clearance checks, equipment selection and controls remain unchanged. Unity compile, scene-camera replacement, prompt layout and Profiler checks remain outstanding.


- GREEN LAB microscope UI optimisation: `MicroscopeStation` now caches the heading, body, dossier, investigation, transect, report, mission, reference, protocol, codex, review, answer, note and station-prompt GUI styles. The cache is refreshed only when the active GUI skin or Game view dimensions change, and is prepared before either the open-panel UI or station prompt is drawn. This removes repeated `GUIStyle` construction from the microscope `OnGUI` path while preserving the existing panels, text, navigation and evidence-review flow. Unity compilation, visual layout at supported resolutions, GUI-skin changes and Profiler checks remain outstanding.


- Field sample interaction optimisation: `CollectAlgae` now computes the nearest eligible sample at most once per rendered frame for a given player-camera transform, sharing the result across all sample components. Distance comparisons use squared magnitude rather than repeated square-root distance calculations. The cache is invalidated when samples register, are collected or are disabled. Prompt visibility is now explicitly refreshed for every sample so an old prompt cannot remain visible after the player approaches a different sample. Field interactions are blocked while gameplay is paused, except for closing the currently open sample card. Bottle/net collection, meter-only readings, scanner-only observations and journal recording remain unchanged. Unity Play Mode and Profiler checks remain outstanding.


- Bio-scanner and player vitality HUD optimisation: `GunShoot` now caches its parent `WeaponSwitch` and main camera rather than searching the component hierarchy and resolving `Camera.main` on every active frame. Missing references are retried safely, and the pulse cooldown is clamped to its declared minimum at runtime. `PlayerHealth` now caches its incapacitation text style and refreshes it only when the GUI skin or screen dimensions change; the health-bar fill is clamped to a valid 0–100% range and maximum health is guarded against zero. Scanner observation, non-lethal threat disruption, recovery interaction and health feedback are retained. Unity compilation, camera replacement, visual resolution and Profiler checks remain outstanding.


- First-person menu and HUD style refresh: `SarawakFirstPersonController` now tracks the active GUI skin and Game view width/height. Its three cached menu/help styles are rebuilt only when one of those values changes, so heading/body/help typography adapts after resolution or skin changes without per-event style allocation. Runtime layout and Profiler validation remain outstanding.


- Field transport prompt distance optimisation: the 4x4 entry prompt, research-skiff boarding prompt and dock-only disembark hint now compare squared distances against squared interaction radii. This avoids repeated square-root distance calculations in their per-frame proximity checks while preserving the configured ranges, prompt timing and G-key interactions. Unity Play Mode and Profiler validation remain outstanding.


- BLACKWATER evidence-terminal UI optimisation: `BlackwaterEvidenceTerminal` now caches its main-camera reference and four IMGUI styles, refreshing styles only when the active GUI skin or Game view dimensions change. The access prompt, evidence panel, clue review and recover-then-transmit progression are retained. Unity compilation, camera replacement, resolution/skin changes and Profiler validation remain outstanding.


- BLACKWATER door animation threshold optimisation: the final door-opening proximity-to-target check now uses squared magnitude instead of `Vector3.Distance`, preserving the 0.02-unit stopping tolerance without a square-root calculation. Door clearance, interaction range and opening speed are unchanged. Unity animation/Play Mode validation remains outstanding.


- BLACKWATER researcher-rescue interaction optimisation: the four rescue proxies now share a cached main-camera reference instead of each resolving `Camera.main` during Update/OnGUI. The rescue prompt checks the target researcher's configured interaction radius, while the actual E interaction still uses that researcher's raycast range. Evidence-transmission gating, unique researcher IDs, session reset and 0/4–4/4 progress remain intact. Unity camera replacement and Play Mode interaction tests remain outstanding.


- GREEN LAB story-to-rescue continuity and camera cache: the microscope station now caches its player camera for both E interaction and the station prompt, retrying when no valid MainCamera is available and clearing the cached reference when disabled. The story dossier still unlocks from the three research prerequisites; evidence transmission gates the four rescues; the post-rescue evidence review remains gated behind all four unique researcher assists. Unity scene-transition, camera replacement and end-to-end campaign tests remain outstanding.


- Sarawak field-coordinator optimisation: Nara's interaction and head-attention behaviour now share a lazily cached player-camera reference, which is cleared when the coordinator is disabled. The contracts panel caches its title, body and contract-heading GUI styles and rebuilds them only when the GUI skin or screen dimensions change. Contract acceptance, wildlife/sample progress, one-time reward claims and pause/cursor restoration are retained. Unity camera replacement, visual layout and Profiler checks remain outstanding.


- Sarawak wildlife observation hardening: wildlife agents now retry missing player, MainCamera, vehicle, skiff and terrain references on a two-second throttle instead of permanently accepting a missing reference after their first lookup. This supports scenes where gameplay objects are created after wildlife Start. Observation-range checks in both the floating field prompt and V-key logging now use squared distances, retaining the configured radius. Respectful-distance observation and journal logging remain unchanged. Unity late-spawn, transport switching and Play Mode validation remain outstanding.


- Research skiff resilience: terrain lookup now retries at a two-second throttle if the Terrain is created after the boat. The boat no longer refuses all FixedUpdate movement solely because a Terrain reference is temporarily unavailable; it can continue at its current water height until terrain data is found, then resume terrain-following height. River corridor clamping now uses a squared-distance threshold. Waterway constraints and jetty-only disembark behavior remain unchanged. Validate late terrain creation, river movement and waterline transitions in Unity Play Mode.


- Generated field-kit material lifecycle: the fallback equipment kit now tracks its four runtime-created materials and releases them when the WeaponSwitch component is destroyed, avoiding accumulation when the generated kit is repeatedly rebuilt across scene/session lifecycles. Shader selection now tries URP Lit, Standard and Unlit/Color in order; if none is available, it logs a clear error and safely skips assigning a missing material rather than constructing Material with a null shader. Existing tool creation, selection and scanner behavior are retained. Validate repeated scene reloads and supported render pipelines in Unity.

- Sarawak environment HUD correction: the day/night clock now uses an actual line break between the time and the DAY/NIGHT plus weather status, rather than rendering the literal `\n` characters. The weather toggle, clock timing, lighting and fog calculations are unchanged. Verify the two-line HUD visually in Unity at supported resolutions; source inspection is not a visual/runtime pass.

- Environment-builder material rebuild safety: `SarawakFieldSceneBuilder.SaveMaterialAsset` now updates an existing `.mat` asset in place instead of deleting and recreating it. This preserves its asset GUID and keeps existing scene/prefab references valid when generated river, trail, bridge, vehicle, skiff, coordinator, rescue-bay, transect and wildlife materials are refreshed. Builder call sites now retain the returned persistent material reference. Source checks passed; rebuild validation and visual/material-reference checks in Unity Editor remain pending.

- Terrain asset rebuild safety: `BuildTerrain` now updates the existing `SarawakTerrainData.asset` in place and preserves its GUID rather than deleting/recreating the asset. This avoids breaking references held by existing scenes when the field scene is regenerated. A temporary generated TerrainData is destroyed after its contents are copied into the persistent asset. Source checks passed; repeated scene-build and cross-scene reference validation in Unity Editor remain pending.

- Vegetation rebuild idempotency: `ScatterVegetation` now removes only existing root objects named with the `Borneo Tropical Vegetation` generator prefix in the active scene before creating a fresh scatter. Re-running the generator no longer accumulates overlapping generated vegetation roots; deterministic random state, terrain placement, river clearance and sample approach clearings are retained. Source checks passed; repeated generation and visual clearance checks remain pending in Unity Editor.

- Repeat-safe environment generation: river mesh, field outpost, GREEN LAB, directional sun and named area lights now replace their own previous generated objects before recreation. This prevents common duplicate roots/lights when builder methods are re-run, while leaving unrelated scene objects untouched. Source checks passed; inspect lighting and scene appearance after repeated generation in Unity.

- Procedural mesh cleanup: the river and riverbank trail generators now release transient meshes attached to their previous generated roots before replacement. Cleanup checks child MeshFilters and MeshColliders, deduplicates mesh references and skips meshes stored as project assets, preventing repeated editor upgrades from accumulating orphaned procedural mesh objects. Source checks passed; confirm mesh memory remains stable after repeated upgrades in Unity Editor.


## Field coordinator interaction-query optimisation
- Moved the coordinator's centre-screen interaction raycast from `OnGUI` into `Update`, evaluating it once per frame and caching the prompt-visible state for GUI rendering.
- The prompt cache is cleared while paused, while a contracts panel is open, when no player camera is available, and when the coordinator is disabled.
- The E interaction now uses the same cached hit result that drives the visible prompt, preventing prompt/interaction range disagreement caused by separate GUI-event raycasts.
- Source-level verification only; Unity Play Mode, camera replacement, collider/occlusion and visual checks remain outstanding.


## BLACKWATER and sample HUD interaction-query optimisation
- BLACKWATER security-door and evidence-terminal centre-screen raycasts now run once per `Update`; their `OnGUI` methods consume cached prompt visibility rather than issuing additional physics queries for each GUI event.
- Door prompt and E interaction now share the same four-metre hit test, matching the original interaction range. Terminal prompt and E interaction likewise share its four-metre hit test and retain the prerequisite that the security door is open.
- Cached prompt state is cleared while paused, when the panel is open, and when the component is disabled; terminal panel cleanup still restores time scale and cursor state.
- Sample fallback interaction prompt now reuses the nearest-sample squared-distance result, and the habitat guide uses squared distances for nearest-sample selection and its 6/18/40-metre hint bands.
- Source-level verification only. Unity Play Mode, collider/occlusion, UI rendering, multi-terminal scene setup and Profiler checks remain outstanding.


## First-person scene-reference resilience
- The first-person controller now retries missing or inactive camera references and missing field-vehicle/research-skiff controllers on a two-second unscaled-time interval, rather than relying exclusively on objects existing during player Awake.
- Reference checks remain throttled and are shared by the normal Update path and transport-state check; existing movement, look input, cursor, rescue and vehicle controls are unchanged.
- Source-level verification only. Unity Play Mode still needs checks for late camera creation/replacement, inactive cameras, late transport creation and transport entry/exit.


## Field coordinator camera recovery hardening
- The coordinator now retries MainCamera acquisition on a two-second unscaled-time interval, including when no camera exists at startup or a cached camera becomes inactive/destroyed.
- The same cached reference is shared by head-attention and interaction-prompt logic; disabling the coordinator clears the cache and retry deadline.
- This avoids repeated Camera.main lookups every frame while preserving late-camera recovery. Unity Play Mode checks for late creation, replacement and prompt/head tracking remain outstanding.


## Environment HUD responsive style refresh
- The Sarawak world-clock/weather HUD now rebuilds its cached IMGUI styles only when the active GUISkin or Game view dimensions change.
- Font sizes scale within small bounds for narrow and wide Game views; normal frames continue reusing the cached styles.
- Visual legibility across aspect ratios and runtime skin changes still requires Unity Play Mode validation.


## Wildlife field-guide HUD and reference recovery optimisation
- Wildlife agents now retry incomplete scene references on a two-second unscaled-time interval, so retry deadlines remain well-defined across pause/resume. A missing or inactive cached camera triggers reacquisition of the active MainCamera.
- Observation prompt distance checks, world-to-screen projection and prompt text/position are computed once per agent Update and cached; OnGUI now only draws the cached prompt, avoiding repeated projection and scene-reference work across IMGUI events.
- Wildlife remains observation-only; observation distance, V-key logging, species notes, local roaming and terrain-following behaviour are preserved. Unity Play Mode and Profiler checks remain outstanding.

### Vehicle reference retry optimization (2026-12-06)
- `FieldVehicleController` and `SarawakResearchBoatController` now retry resolving the `Sarawak Field Player` reference at a two-second interval while it is unavailable, rather than calling `GameObject.Find` every frame.
- Existing entry/boarding distance checks, vehicle controls, camera handling, river constraint and dock-only disembark behavior are unchanged.
- Source-level verification only; Unity Play Mode, physics, camera and performance profiling remain outstanding.

### Field sample and GREEN LAB interaction optimization (2026-12-06)
- `Collect Algae` now retries a missing/inactive main-camera reference at a two-second interval rather than resolving `Camera.main` every frame while unavailable.
- `MicroscopeStation` performs one center-screen interaction raycast per Update and reuses the result for its E prompt and panel interaction. `OnGUI` now only renders the cached prompt and performs no raycast.
- Sample collection requirements, scanner-only observation, water-meter readouts, journal records, simulated-data cautions, microscope analysis and research progression are unchanged.
- Source-level checks only; Unity Play Mode, UI layout and performance profiling remain outstanding.


## Latest source-maintenance pass

- Fixed the BLACKWATER evidence terminal scroll-view label to use its declared cached `bodyStyle`, removing an invalid style identifier in the source.
- Moved the shared four-researcher rescue HUD target raycast from `OnGUI` into the single HUD-owner `Update` path. `OnGUI` now draws cached prompt text only; the existing centre-ray occlusion, configured interaction-distance check, evidence-transmission gate and unique rescue tracking are retained.
- Source-level checks only. Unity compilation, Play Mode, scene-transition and visual validation remain outstanding.


## Camera recovery follow-up

- `BlackwaterFacilityDoor` and `MicroscopeStation` now retry missing or inactive MainCamera references at two-second intervals instead of repeatedly querying `Camera.main` each Update. Both clear the cached camera and reset the retry window when disabled; existing prompt, raycast, door-clearance and microscope progression behaviour is retained.
- Source-level verification only. Camera replacement, late-spawn, scene reload and interaction behaviour still require Unity Play Mode validation.

- Added post-BLACKWATER Mission 02, RIVER RECOVERY, unlocked only after the final evidence debrief is filed. It reuses the four existing river-transect stations and requires three logged wildlife sightings; existing records count, no extra specimen collection is required, and the GREEN LAB dossier and mission board distinguish simulated training records from real environmental findings.
- Added a gated report-submission step: the consolidated field report only offers submission after all four transects and three wildlife observations are recorded. Filing the report marks Mission 02 complete in the mission board and dossier. This state is session-level only; save persistence has not been added.
- Corrected source formatting in the earlier River Recovery dossier and mission insertion so line breaks are actual source newlines rather than escaped text outside C# expressions.


## Mission 04 — Canopy Watch (source implementation)

- Added campaign progression after the Mission 03 Tidal Frontier report is filed.
- Required records: Proboscis Monkey and Rhinoceros Hornbill; optional bonus: Asian Water Monitor.
- Uses the existing Sarawak Wildlife observation-only agents and Field Journal records. No additional scene geometry is generated for this mission.
- GREEN LAB enables one-time session report filing only after both required sightings are present. Dossier briefing and mission board show the deployment and completion state.
- Report flags remain session/component state; no persistent save-system behaviour is claimed. Unity Play Mode, scene availability, observation reachability and visual validation remain outstanding.


## Mission 05 — Waterway Pulse (source implementation)

- Added campaign progression after the Mission 04 Canopy Watch report is filed.
- Requires two WATER-QUALITY OBSERVATION entries, two BIO-SCANNER SCREENING entries and at least two distinct habitat labels across the observation records.
- Uses existing portable meter and bio-scanner actions. Existing records count; no new scene geometry or collection components are added.
- GREEN LAB displays objective progress and enables one-time session report filing only when all requirements are satisfied. Dossier briefing and mission board show the next deployment.
- Report state remains component/session state, not persistent save data. Unity Play Mode, real scene interaction, UI layout at target resolutions and Windows build remain unverified.

## Mission 06 — River-to-Estuary Synthesis (source implementation)

- Added campaign progression after the Mission 05 Waterway Pulse report is filed.
- Requires all four existing river transect records and the initial microscopy research prerequisites: at least three analysed sample slides across at least three habitat types.
- Uses existing Field Journal and microscope records; no new sample collection, scene geometry or fabricated laboratory results are introduced.
- GREEN LAB shows progress and enables one-time session report filing only when both evidence groups are complete. Mission text keeps visual transects distinct from microscope morphology exercises.
- Report state remains component/session state, not persistent save data. Unity Play Mode, UI layout, scene availability and Windows build remain unverified.

## Mission 07 — Bloom Response Readiness (source implementation)

- Added after Mission 06 River-to-Estuary Synthesis report filing.
- A three-question interactive drill teaches precaution around suspected harmful algal blooms, preliminary-screening limitations and responsible, permission-based sampling.
- Incorrect choices can be retried. Correct answers advance the drill; a separate report action records completion. The completed drill remains resumable until its report is filed.
- No field sampling or contact with a suspected bloom is requested. Scanner outputs are not treated as toxin confirmation or species identification.
- Progress/report flags are component-session state, not persistent save data. Unity Play Mode, UI layout, keyboard/mouse flow and Windows build remain unverified.

## Mission 08 — Microscope Morphology Calibration

Unlocks only after Mission 07 Bloom Response Readiness has been filed. The player completes three retryable interpretation decisions: describe a chain-like cell arrangement without naming a species; recognise that a rigid patterned wall may be consistent with a silica-containing diatom frustule without claiming toxicity or habitat; and record uncertainty while consulting diagnostic references when basic microscopy is inconclusive. The three correct decisions unlock a one-time report filing action. This is a simulated learning exercise, not a real species identification or laboratory result.

## Player accessibility — science for everyone

Microalgae Hunter is designed for curious players, not only science students. Mission 09 introduces microalgae in plain language, explains unfamiliar words through everyday comparisons, offers optional hints and allows retries without penalties. Players should be able to follow the expedition through observation, exploration and story even if they have never studied biology. Accuracy remains essential: simple visual clues never become unsupported claims about exact species, toxins or water safety. A non-science-background playtest is required before calling this experience accessible.


## Mission 10 — Microalgae Field Discovery (source implementation)

- Added after Mission 09 has been filed. This is an exploration-first field task, not another quiz.
- Requires at least three secured sample records across three habitat types, plus three preliminary bio-scanner observations across three habitat types. Existing valid records count, so players can continue without repeating completed work.
- The GREEN LAB panel explains the three steps in plain language, displays sample/scanner progress and links the work to the Field Journal (J). The report action is enabled only when both evidence groups meet the thresholds.
- Scanner output remains preliminary and cannot establish species identity, toxin presence or water safety. Sample and scanner records remain simulated training data.
- Report state is component/session state. Unity Play Mode, accessibility, UI layout, save persistence and Windows build remain unverified.


## Mission 11 — Microscope Evidence Review

- Unlocks after Mission 10 Field Discovery is filed. Players connect field sample context with microscope slide observations in a plain-language GREEN LAB review panel.
- Requires at least three analysed slides and sample records representing at least three habitat types. Existing analysed records count; no additional collection is required.
- The panel lists reviewed sample/habitat pairs, shows progress and explains the difference between collection context and visible microscope structure. It explicitly avoids claiming exact species identification from a clue.
- The report is a one-time campaign milestone stored in local PlayerPrefs. Unity Play Mode, UI layout and accessibility remain unverified.


## Mission 12 — Sample Traceability & Care

- Unlocks after Mission 11 is filed. Players review Field Journal sample records rather than collecting additional specimens.
- A complete record must include a sample ID, habitat, scenario time, collection equipment, method note and sample-quality note. At least three complete records from three different habitats are required to file the report.
- The panel marks records for review and explains why traceable metadata, method limitations, labelling, preservation guidance and rinsing equipment between sites matter. It states that records are simulated and real sampling requires permission and approved protocols.
- Report state is stored in local campaign PlayerPrefs. Unity Play Mode, UI layout and accessibility remain unverified.


## Campaign Save Progress — PlayerPrefs v1

- `MicroscopeStation` now restores and saves the campaign report milestones, the three GREEN LAB evidence-investigation answers, completed training-drill flags and analysed sample record references using Unity PlayerPrefs.
- Progress is written immediately when a supported milestone changes and explicitly flushed with `PlayerPrefs.Save()`. Analysed record strings are stored as a JSON payload and restored only when the corresponding field sample still exists in `CollectAlgae`.
- `ClearSavedCampaignProgress()` is an explicit reset hook for a future settings/new-game flow; it is not called automatically.
- The Field Journal now separately persists collected samples, field observations, wildlife sightings and river transect records in local PlayerPrefs. It is intentionally independent from campaign progress. Active quiz question positions and cloud/account saves are not implemented. A fresh installation or cleared PlayerPrefs will reset local data. Test scene reload, application restart, and reset behaviour in Unity before release.

- Specimen collection persistence now supports an optional stable `persistentSampleId` per placed specimen. Saves store stable keys separately from display names; older saves migrate their collected sample names into legacy keys so existing progress is retained. Specimens without an assigned ID continue using the legacy sample-name identity. Assign unique IDs to duplicate-name specimens before release; Unity scene setup and save-migration behaviour still require runtime verification.

- Field Journal persistence now includes a save-schema marker and defensive JSON parsing. If the local journal payload is malformed, loading falls back to an empty in-memory journal and logs a warning while leaving the original stored value untouched for diagnosis; this is source-level fault handling and still needs a corrupted-save test in Unity.

- Campaign reset now synchronizes saved mission flags, slide-review cache and any live GREEN LAB microscope panel. It also clears the optional Sarawak field-contract acceptance/reward state and research credits. The persistent Field Journal and secured specimen history are intentionally preserved. Field-contract acceptance, reward claims and credit totals now persist locally across app restarts; source-level verification only, with app-restart and reset-retention checks still pending in Unity.
- Campaign slide-review loading now clears its in-memory cache before rebuilding from the current saved records and catches malformed JSON without deleting the original PlayerPrefs value. This prevents stale slide-review entries from surviving a reset or contaminating a later load in the same app session.


## New Expedition and per-expedition field contracts

- Added the explicit `MicroscopeStation.BeginNewExpedition()` entry point. It resets campaign milestones, evidence-review state, optional field-contract acceptance/rewards, research credits and current expedition counters while preserving the permanent Field Journal, collected specimen history, wildlife observations and river transect archive.
- GREEN LAB campaign reset and New Expedition share the same reset implementation. A future main-menu confirmation should call `BeginNewExpedition()` only after the player confirms; no menu button is wired by this source change.
- Optional GREEN LAB outpost contracts now count samples and wildlife sightings recorded during the current expedition, not lifetime Field Journal totals. Their counters are saved separately in PlayerPrefs and reset with the campaign. Permanent journal entries remain available for later review and research.
- Source-level checks only. Unity scene reload, app restart, reward de-duplication and New Expedition confirmation flow remain to be tested in Play Mode.

- New Expedition now clears only the current expedition's specimen collection locks and refreshes active scene specimens, allowing them to be sampled again. Lifetime specimen keys and all previous Field Journal sample records remain archived. Field Journal schema v3 adds `expeditionCollectedSampleKeys`; older saves migrate their previous collected keys into the first active expedition and preserve transect IDs and all other journal sections during migration. Repeated collections are retained as separate historical sample entries, while the lifetime unique-name count remains a distinct statistic. Source-level checks only; scene reload and repeat-collection behaviour require Unity Play Mode verification.


## Main menu, New Expedition confirmation and pause flow

- Added `MicroalgaeHunterMenuController`, a lightweight keyboard/mouse IMGUI menu and pause overlay. It provides Enter Field, New Expedition, How to Play, Quit Game, Resume, Controls and Return to Main Menu actions. The menu controller persists across scene transitions and updates its mode when scenes load.
- New Expedition requires a visible confirmation explaining that campaign and optional contract progress reset while permanent Field Journal and specimen history remain. Confirmation calls `MicroscopeStation.BeginNewExpedition()` before loading the field scene.
- Added `MicroalgaeHunterMenuSceneBuilder` under the Unity Editor menu `Microalgae Hunter > Build > Create Main Menu Scene`. Running it creates `Assets/Scenes/MainMenu.unity`, places it first in Build Settings, and adds the Sarawak field scene when its generated scene asset already exists. The original TerminalScene and other enabled scenes are retained.
- The menu expects `SarawakFieldScene` to be in Build Settings. Build it using `Microalgae Hunter > Environment > Build Sarawak Field Scene`, then open it and run `Microalgae Hunter > Gameplay > Setup Playable FPS + Field Samples` before entering the field. The scene builder does not claim to have run in this source-only session.
- Main menu and pause controls are source implementation only. Unity Editor scene generation, scene transitions, UI scaling, keyboard input, cursor restoration, Windows standalone and quit behaviour require manual Play Mode/build testing.


## Main-menu researcher selection integration

- Added a scrollable four-researcher selection panel to the title menu: Dr. Z, Dr. Ren, Dr. Aya and Dr. Sfiso. Each has a concise role/description; no ethnicity, nationality or origin labels are displayed.
- Selection is saved through the same `MicroalgaeHunter.SelectedCharacter` PlayerPrefs key already read by `SarawakFirstPersonController`, so title-menu choice and the in-field HUD/optional visual-rig activation use one selection value.
- All four choices use the same movement, health and tool systems. The UI explicitly communicates equal abilities; no character-specific gameplay bonuses are applied.
- Enter Field and confirmed New Expedition now set a one-time launch flag. The first-person controller consumes it on scene load and starts gameplay directly, avoiding the second legacy start menu appearing immediately after the title menu. Launching the field scene directly without the title menu still retains the legacy in-scene start menu.
- The main-menu controller no longer listens for ESC in the field, avoiding two competing pause overlays. The established first-person controller remains the single owner of in-field pause behaviour.
- Character portrait/3D body assets are not yet present or wired. The selection and save/load flow is implemented; the existing optional `CharacterVisuals` root can activate matching DrZ/DrRen/DrAya/DrSfiso child rigs when suitable models are added.
- Source changes are committed; Unity scene launch order, PlayerPrefs persistence, cursor state, scroll layout and character rig activation still require Play Mode verification.


## Wildlife sightings across expeditions

- Field Journal schema v4 now stores a separate `expeditionWildlifeObservationKeys` set alongside the permanent wildlife observation archive. A valid sighting is added to the lifetime journal only once, while the same sighting can count once again in a later expedition.
- Repeated scans of the same wildlife entry during one expedition do not inflate the optional wildlife contract. Starting a New Expedition clears only the expedition wildlife de-duplication set; permanent wildlife records remain intact. A persisted expedition-generation counter also lets each placed wildlife agent re-arm its one-observation-per-expedition interaction even when New Expedition is confirmed from the title menu before the field scene loads.
- Older saves without the new set seed it from their existing wildlife records, preventing previously archived sightings from being counted as fresh progress immediately after migration. Source-level implementation only; schema migration, repeat-sighting and app-restart behaviour still require Unity Play Mode testing.


## BLACKWATER researcher conversations and realistic character asset pipeline

- The four rescue researchers now have distinct, role-specific three-line conversations. Their dialogue introduces evidence relevant to phycology, environmental monitoring, biotechnology and ecology in accessible language before the rescue is confirmed.
- Rescue remains evidence-gated: players must transmit the field log before a conversation can be completed. The shared interaction owner displays the conversation and advances it with E; rescue count updates after the final line.
- The scene builder now supports optional human character prefabs at `Assets/Characters/Researchers/DrLiyana.prefab`, `DrHafiz.prefab`, `DrMeiLin.prefab` and `DrArman.prefab`. When present, those prefabs are instantiated in the holding bay and receive the rescue interaction component if needed.
- The current repository does not contain these four finished human character prefabs or realistic human face/body assets. Until suitable models are created or licensed and imported, the builder deliberately retains clearly named temporary capsule placeholders. No photorealistic character model, facial likeness, skin texture, clothing mesh or animation is claimed as complete.
- Character art direction should follow the supplied concept reference: Dr. Liyana with tied-back dark hair and glasses; Dr. Hafiz with short dark hair and practical field-worn presentation; Dr. Mei Lin with neat dark hair and a focused, composed look; Dr. Arman as an older silver-haired, bearded ecologist. Build distinct facial proportions, age cues, hair, skin materials and clothing from approved references rather than using ethnicity as a one-size-fits-all face preset. Keep player-facing bios free of nationality/ethnicity labels.
- Realistic character production remains an asset task: create or license original humanoid meshes, high-quality PBR skin/hair/fabric textures, properly fitted lab/field clothing, humanoid rigs, facial blendshapes and idle/talk animations; optimize texture sizes, LODs and materials for the target PC.
- Source-level checks only. Dialogue progression, raycast interaction on imported prefab colliders, prefab positioning, facial animation, scene appearance and Play Mode behaviour still require Unity verification.

- Added an optional rig-aware BLACKWATER researcher presentation component. When attached beside the existing rescue interaction and assigned a real humanoid Animator/head bone, it provides restrained player-facing head tracking and can drive optional IsRescued and Rescue Animator parameters. The rescue component exposes read-only rescue state for this integration. No human meshes, face textures, animation clips or voice assets are included; this is an integration hook, not finished character art. Head-bone axis calibration and Unity runtime testing remain required.
- Added a character visual production guide covering the approved four-character art direction, supporting scientist distinctions, realistic skin/cloth/material standards, environment realism, performance targets and Unity rig integration. Ethnicity/origin is kept out of player-facing character labels. Production character likeness and realism remain subject to review against the approved reference images.
- Updated the BLACKWATER holding-bay scene builder to attach the optional researcher presentation component to each scientist root. When a named character prefab exists and contains a Humanoid Animator, the builder automatically assigns the Animator and its Head bone; capsule placeholders remain explicitly temporary and do not pretend to be finished human characters. Imported prefabs still need visual review and Play Mode validation.

## BLACKWATER researcher prefab validation

- Added the Unity Editor command `Microalgae Hunter > Characters > Validate BLACKWATER Researcher Prefabs`.
- The validator checks the four expected supporting-scientist prefab paths for a Humanoid Animator, mapped Head bone, SkinnedMeshRenderer, assigned mesh and assigned material.
- Missing prefabs and incomplete structures are reported in the Unity Console and summary dialog. The validator does not generate placeholder models or claim that a structurally valid prefab looks realistic.
- Passing the checks does not verify facial quality, clothing fit, animation quality, scale, lighting, interaction reachability or frame rate. Each imported researcher still requires visual review and Play Mode testing.
- The validation command has been committed but has not been run in Unity during this source-only session.

## Sarawak environment lighting refinement

- The field-scene builder now configures a soft-shadow directional sun, a procedural sky when the active Unity installation provides the shader, and a restrained three-part ambient-light setup for sky, horizon and ground bounce.
- The day/night controller now shifts those ambient sky/equator/ground colours with daylight, helping vegetation, terrain and structures retain more natural separation at different times of day.
- The scene setup keeps a fallback when the procedural sky shader is unavailable; it does not require an external lighting plugin or large sky texture.
- Original ambient colours, intensity, reflection intensity and skybox are restored when the environment controller is destroyed.
- These are source-level scene-generation improvements. The generated scene still needs to be rebuilt/opened in Unity and visually reviewed under the project's actual render pipeline; shadow cost and sky shader compatibility have not been runtime-tested here.

## Shallow river surface material refinement

- The Sarawak river builder now configures supported URP Lit and Built-in Standard water materials for restrained alpha transparency, with a high-opacity teal tint and high smoothness. Where supported, the shallow river surface can retain a subtle view of the riverbed rather than appearing as a fully opaque painted strip.
- The setup is shader-property guarded and keeps the existing compatible-shader fallback. It does not add a water simulation, reflection system, custom shader dependency or external plugin.
- This is a material-level improvement only. Transparency sorting, visual clarity over the generated terrain, reflection behaviour and performance must still be reviewed in the project's actual render pipeline in Unity.

## Sarawak environment structural audit

- Added the Unity Editor command `Microalgae Hunter > Environment > Validate Sarawak Environment`.
- The audit checks for the generated terrain and painted texture layers, winding river mesh/material, riverbank rocks, bridge, forest trail, field outpost, GREEN LAB, BLACKWATER facility, mangrove reserve, wildlife group, vegetation instances, directional sun, skybox and day/night controller.
- Results are reported in the Unity Console and a compact summary dialog. Missing required scene elements are reported as failures; optional environment dependencies are warnings.
- This is a structural and reference audit only. It cannot assess realism, material appearance, scene access, collider/navigation correctness, shader compatibility or frame rate. It has been added to the repository but has not yet been run in Unity.


## Sarawak terrain biome ground blending

- Replaced the single full-map rainforest paint with three reusable terrain layers: rainforest floor, darker damp riverbank sediment and compacted earth for the meandering forest trail and research clearings.
- The paint weights are generated from world-space distance to the same river path used by the water and trail builders, with softer transitions around the river and the field outpost, GREEN LAB and BLACKWATER clearing areas.
- Each layer uses a small procedural 256 × 256 ground texture and independent tiling scale; the terrain remains a single lightweight Unity Terrain rather than adding extra ground meshes.
- Existing terrain texture/layer assets are reused when present. The upgrade remains available through `Microalgae Hunter > Environment > Upgrade Sarawak Terrain Appearance`, and new field-scene generation applies the same paint automatically.
- Source structure and delimiters were checked after the change. The Unity scene has not been regenerated or visually tested, so texture import, blending appearance, terrain shader compatibility and frame cost still require Editor review.


## Beginner-friendly habitat field guide

- Expanded the in-field habitat guide with short plain-language explanations for freshwater, brackish water, marine water and peat-swamp water.
- The guide now separates the habitat meaning from the actual field clue, keeps the proximity hint and selected-tool instruction visible, and reminds players that habitat clues do not prove a species identity.
- The panel uses a screen-relative height with a larger reading area, while keeping the existing clue-led navigation and avoiding exact GPS markers.
- Source structure was checked after the edit. The updated layout and text wrapping still need review at the target PC resolutions in Unity.


## Researcher dialogue control refinement

- Added an Escape-key option to close an active BLACKWATER researcher conversation without completing the rescue.
- The player can resume the conversation later; only advancing through the final dialogue line marks the researcher as rescued.
- Added a visible dialogue line counter and a screen-relative dialogue panel, with a safe fallback line if a dialogue array is missing or empty.
- Both Unity Input System and legacy input paths are supported for the Escape action.
- Source structure was checked after the edit. Actual input behaviour, layout and dialogue flow still require Unity Play Mode testing.


## BLACKWATER researcher conversation pause behaviour

- Starting a rescue conversation now pauses gameplay and unlocks/shows the cursor, preventing the player from walking or looking around while reading dialogue.
- Pressing Escape closes the conversation without completing the rescue, then restores the previous time scale and cursor state.
- Completing the final dialogue line also restores the exact previous gameplay and cursor state before recording the rescue.
- If the dialogue-owning component is disabled during a conversation, it restores the saved control state to avoid leaving the game paused.
- The dialogue panel remains visible while gameplay is paused. This change uses the existing Unity input paths and does not add a plugin or external dependency.
- Source-level checks were completed after editing. Pause/resume behaviour, UI visibility and interaction input still require Unity Play Mode testing.


## BLACKWATER researcher rescue records in the Field Journal

- Each completed rescue now writes a dedicated permanent story record to the Field Journal, including the researcher name, role, rescue status and configured rescue note.
- Rescue records are de-duplicated by the researcher identity and saved separately from specimen, water-quality, wildlife and river-transect entries. They remain available across New Expedition resets.
- The journal save schema is upgraded from version 4 to version 5 with backward-compatible optional fields; existing sample and observation records are retained.
- The record explicitly labels the rescue as a fictional campaign event, not a real-world personnel or incident report. Source-level checks only; Unity compilation, journal UI layout, save migration and end-to-end rescue tests remain pending.
- Fixed BLACKWATER researcher-rescue Field Journal formatting: rescue records and their section heading now use actual line breaks instead of displaying literal `\n` characters. This improves readability without changing rescue gating, evidence, or saved-record structure. Source-level string checks completed; verify the rendered journal in Unity Play Mode.
- Revised the four BLACKWATER researcher conversations for players outside science: Dr. Liyana explains microalgae cultures and sample tracking; Dr. Hafiz explains upstream versus estuary comparisons; Dr. Mei Lin clarifies why usefulness does not automatically mean safety; Dr. Arman explains why habitat impact needs multiple observations. The dialogue preserves evidence-first wording and avoids presenting uncertain causes as established facts. Source-level checks only; review text wrapping and progression in Unity Play Mode.


## Dr. Z facial likeness art-direction update

- Refined the character production guide with the user's clarified Dr. Z facial direction: naturally upturned almond/cat-shaped eyes with gently raised outer corners, fair/light complexion, balanced Southeast Asian-inspired facial proportions, a small-to-medium natural nose with moderate nostril size, and medium proportionate lips.
- Preserved the approved maroon hijab coverage (hair and neck fully covered), neat white lab coat and no-glasses direction. The approved user reference remains the authority for likeness; the written description is not a replacement for a production face asset.
- Clarified that the eye-shape cue is a personal design reference and must not be generalised to all Sarawak people or copied onto other characters.
- Documentation update only. No face mesh, texture, portrait or 3D model was generated or imported; visual likeness still requires an approved production asset and Unity review.


- BLACKWATER evidence terminal can now be closed with either E or Escape while its panel is open. Closing by either key restores the previous time scale and cursor state through the existing close routine; it does not mark a clue reviewed, recover the field log or transmit evidence. Both the new Input System and legacy input paths are supported. Source-level inspection only; verify keyboard focus and pause restoration in Unity Play Mode.


- BLACKWATER evidence progress now persists through PlayerPrefs: the three reviewed clue flags, field-log recovery and transmission status are restored when the scene or application is reopened. Selecting the explicitly confirmed New Expedition option clears these evidence-save keys alongside the other campaign progress; permanent Field Journal records remain untouched. Both clue review and recovery/transmission actions save immediately. Source-level checks only; verify save/restart behaviour and New Expedition reset in Unity Play Mode and a standalone build.

- BLACKWATER researcher rescue campaign state now persists separately from the permanent Field Journal: rescued researcher IDs are restored on scene/application restart, so rescued NPCs remain unavailable for repeat interaction and the 4-person HUD count remains consistent. Explicit New Expedition clears only the campaign rescue-state key so the four researchers can be assisted again; the permanent de-duplicated rescue archive in Field Journal is retained. Source-level checks only; verify scene reload, application restart and New Expedition behaviour in Unity Play Mode/standalone.

- BLACKWATER final debrief now has a defensive completion gate: all three post-rescue evidence conclusions, successful field-log transmission and all four researcher rescues must still be true when the player files the debrief. The UI displays a locked explanation if the evidence/rescue state is incomplete, and the conditions are rechecked at the moment the save is committed. Source-level verification only; confirm the complete mission route in Unity Play Mode.

- Field mission report submission now revalidates its underlying journal records at the moment of filing for River Recovery, Tidal Frontier, Canopy Watch, Waterway Pulse and River-to-Estuary Synthesis. The visible GUI enabled state is no longer the only guard: current transect, wildlife, meter, scanner and habitat records are re-read before each campaign completion flag is saved. Source-level checks only; verify each report interaction in Unity Play Mode.


- Extended defensive click-time validation to the remaining research training and evidence reports. Missions 07–09 now verify that all three safety, morphology or beginner-identification decisions are complete before archiving the report. Mission 10 re-reads sample and scanner records across three habitats; Mission 11 rechecks three analysed slides represented across three habitats; Mission 12 rechecks three complete traceability records across three habitats. Invalid or stale submissions now remain unfiled and show a clear explanation. Source-level checks completed, including balanced braces and newline parsing; Unity compilation, GUI interaction and full campaign progression still require Play Mode validation.


- Fixed interrupted research-lesson progress: the current question index for the bloom-response, microscope-morphology and beginner taxonomy lessons is now saved after each correct answer, restored on scene/application reload, and cleared by an explicit New Expedition. Older saves remain compatible: if a legacy completion flag exists without an index, the corresponding lesson is restored as complete. This prevents players from having to repeat already completed questions after restarting. Source-level checks completed; verify interrupted lessons, legacy-save fallback and New Expedition reset in Unity Play Mode.


- Hardened Field Journal read paths so sample, wildlife, field-observation and transect getters load persisted records before returning data; public record-count properties now do the same. This avoids an empty or stale in-memory view when campaign systems query the journal before a scene component has initialized. Bio-scanner observations now explicitly avoid writing duplicate identical screening records and display an "already recorded" message on repeat scans. Scanner and sample-card interactions also ensure the journal has loaded before changing it. Source-level brace and method checks passed; restart persistence, scan UI feedback and scene ordering still require Unity Play Mode verification.


## Field Journal sample identity and repeat-observation safeguards

- Added a safe display-name fallback for specimens whose sample name is blank or null, preventing the persistent sample-key path and collection archive from throwing a null-reference error. Existing named samples retain their legacy `name:` identity, and explicitly configured persistent IDs remain preferred.
- Water-quality training observations now use the same exact-record de-duplication safeguard as bio-scanner observations. Reopening the same measurement-only sample with unchanged scenario readings no longer fills the permanent Field Journal with duplicate entries; the player receives a clear already-logged message. Changed readings still produce a distinct record.
- Collection records and feedback use the safe display name, keeping incomplete Inspector data from producing blank archive headings.
- Source-level checks only. Confirm Unity compilation, blank-name fallback, repeat measurement interactions, and save/reload behaviour in Play Mode.


## Field coordinator contract interaction accessibility

- Added clickable GUI controls to accept the Living River Survey and Microalgae Baseline contracts, claim completed rewards, and close the coordinator panel. Existing keyboard shortcuts (7, 8, C, E) remain available.
- Acceptance buttons change to an accepted state and cannot accept the same contract twice. The claim button invokes the existing guarded reward-claim routine before closing the panel; incomplete contracts remain unclaimed.
- Source-level checks only. Verify button sizing and mouse interaction at supported resolutions and confirm pause/cursor restoration in Unity Play Mode.


## Expedition contract anti-duplication safeguards

- Field Coordinator progress now records stable sample identities and wildlife observation record IDs, rather than blindly incrementing counters for every incoming callback. Repeated submissions of the same ID during an expedition cannot inflate contract progress.
- The identity sets are persisted with the existing contract save data and cleared only when New Expedition resets optional contract progress. Existing saves remain compatible: their saved numeric counters are retained, while new identity tracking starts empty.
- Sample collection passes its persistent specimen key; wildlife journaling passes the exact observation record. The Field Journal's existing per-expedition de-duplication remains in place as an additional guard.
- Source-level verification only. Confirm repeat interaction behaviour, legacy-save migration, New Expedition reset, and PlayerPrefs round trips in Unity Play Mode.


## Individual wildlife observation identity

- Wildlife journal records now include a stable individual-observation ID, using an optional Inspector identity or the animal GameObject name as a fallback. Two animals of the same species can therefore be logged separately, while repeatedly scanning the same animal during one expedition remains de-duplicated.
- The existing expedition-generation reset allows that same individual to be observed again on a later expedition without erasing its lifetime journal history.
- Source-level verification only. Confirm generated animal names are unique and stable, repeat scans do not increase contract progress, and a new expedition allows a fresh observation in Unity Play Mode.


## Wildlife observation targeting and interaction

- Wildlife observation prompts now appear only when the player is within the configured observation range and the centre of the camera is aimed at that animal. Pressing V uses the same target check, so a nearby animal cannot be logged accidentally while the player is looking elsewhere.
- Generated wildlife roots now receive a dedicated capsule collider because the decorative body-part colliders are intentionally removed. This gives the observation ray a reliable target without adding colliders to every visual part. The smaller mudskipper receives a shorter collider and a closer observation range.
- After a sighting is logged, the prompt changes to an already-recorded state for the rest of that expedition. A new expedition still permits a fresh observation under the existing generation-reset logic.
- Source-level checks only. Rebuild or reopen the generated wildlife scene in Unity to apply the new root colliders, then verify camera targeting, V interaction, mudskipper targeting, and vehicle/boat camera behaviour in Play Mode.


## Microalgae campaign focus and optional wildlife field guides

- Rebalanced Mission 02 River Recovery so its report requires the four river transect records, not a minimum number of wildlife sightings. Wildlife notes remain optional supporting habitat context.
- Reframed the Tidal Frontier and Canopy Watch content as optional Field Journal activities. Players can close either field guide and continue the main research campaign without recording animals.
- Updated the story dossier, mission board text and report actions to state clearly that wildlife observation is optional. The main campaign remains centred on microalgae sampling, field instruments, transects, microscopy and evidence review.
- Existing wildlife observation systems, species notes and permanent Field Journal entries are preserved for players who enjoy ecological exploration. Source-level changes only; verify the mission UI, button layout and save progression in Unity Play Mode.


## Wildlife observations: ecological context only

- Updated wildlife observation prompts and Field Journal entries to state explicitly that sightings provide habitat/biodiversity context only; they do not identify microalgae, establish water quality or prove contamination.
- Renamed the Field Coordinator wildlife assignment as an optional ecology side contract and clarified that the microalgae sample baseline is the core research activity.
- Wildlife remains observation-only and optional. This is a source-level content/UX refinement; check prompt sizing and contract layout in Unity Play Mode.


## Fast demo setup shortcut

- Added an Editor menu shortcut, `Microalgae Hunter > Build > Build Complete Playable Demo`, to run the existing Sarawak scene generator, first-person/sample setup and title-menu builder in the correct order.
- The shortcut creates/saves the generated field scene, opens it for gameplay setup, then creates the MainMenu scene and adds both scenes to Build Settings. It reuses existing generation tools and does not create a prebuilt executable.
- Requires Unity Editor to finish compiling/importing and the user to confirm the existing generator dialogs. First Play Mode launch, controls, scene references, UI and performance still require actual Unity testing.

## Non-lethal BLACKWATER threat resolution

- BLACKWATER human-security threats can be briefly disrupted by the bio-scanner, then captured at close range with E; their threat colliders are disabled and the actor remains for narrative continuity.
- Security drones use the same close-range interaction but are classified as disabled rather than captured. Set `Threat Type` to `SecurityDrone` in the Inspector; human security remains the default.
- Legacy calls to `EnemyHealth.TakeDamage` now incapacitate rather than destroy the actor. No living target is removed by this component.
- The capture/disable prompt appears only while the target is disrupted or incapacitated and the player is within interaction range.
- Source-level implementation only. Assign the correct threat type to scene objects and validate scanner hit detection, E interaction, collider disabling and prompt placement in Unity Play Mode.

## BLACKWATER encounter blockout added to scene builder

- Fresh Sarawak scene generation and the BLACKWATER mission upgrade now create a small security encounter: one human-security placeholder configured for non-lethal capture and one patrol-drone placeholder configured for disablement.
- Both use the shared EnemyHealth behaviour and the bio-scanner disruption flow. The scene builder sets their threat types and readable target labels automatically.
- The primitive guard/drone meshes are temporary gameplay placeholders, not realistic final character or drone assets. The encounter is deliberately small for the first playable demo.
- Validate that the door unlocks before entry, both threats are reachable, scanner raycasts hit them, E resolves them, and their disabled colliders do not block movement in Unity Play Mode.

## Discovery-adventure identity and encounter HUD

- Defined an original creature-discovery-adventure feel: explore habitats, find specimens, build the Field Journal collection, analyse samples and unlock new research. This is broad genre inspiration only; do not copy Pokémon-specific creatures, names, presentation or assets.
- Clarified that microalgae are scientific specimens, not battle pets. Wildlife remains observation-only.
- Added a nearby BLACKWATER threat indicator with target label and integrity bar, plus context-sensitive instructions for scanner disruption and non-lethal capture/disable.
- Added bio-scanner pulse readiness/recharge HUD while the scanner is selected.
- Added `Docs/Discovery_And_Encounter_Gameplay_Direction.md` as the design baseline.
- Static source checks only; verify HUD positions, readability, scanner cooldown and encounter flow in Play Mode.

## Encounter preflight coverage

- Extended `Microalgae Hunter/Build/Validate Playable Demo Setup` to check the BLACKWATER clearance door, at least one human-security threat, at least one security drone, and the bio-scanner pulse controller on the research-equipment holder.
- Improved threat HUD integrity normalization so different configured threat resilience values display correctly.
- Added explicit status feedback while a threat is active, scanner-disrupted, or incapacitated, including the correct capture/disable action.
- The validator remains a structural Editor check; it does not prove scanner line-of-sight, AI pathing, UI layout or a successful mission run.

## Unlockable Species Discovery Codex

- Added `Assets/MicroalgaeSpeciesCodex.cs` and Unity metadata.
- The player can open the reference catalogue with **K** and close it with **K** or **Esc**.
- Five literature-backed reference profiles are included: `Chlorella vulgaris`, `Dunaliella salina`, `Haematococcus pluvialis`, `Nannochloropsis oceanica` and `Phaeodactylum tricornutum`.
- Profiles unlock through microscope analysis milestones (0–4 reviewed slides). Unlocking expands the learning reference library; it does not identify any collected field specimen.
- Each profile includes broad habitat context, morphology clues, research value, identification cautions and a literature/DOI link.
- Attached the codex to the field player in the playable scene setup and added a structural preflight check.
- Source checks only; test the K/Esc controls, cursor restoration, scrolling and panel layout in Unity Play Mode.

## BLACKWATER encounter navigation and non-lethal timing

- Security pursuit now checks line of sight before moving or attacking. Solid cover should interrupt pursuit and prevent attacks through walls.
- Threat HUD reports when cover blocks visibility.
- Bio-scanner disruption default increased to 3 seconds to give players a more practical window to approach and complete the required non-lethal capture/disable interaction.
- This remains a lightweight direct-movement prototype, not NavMesh pathfinding. Complex obstacle navigation, patrol routes, animations and Play Mode behaviour still require Unity testing.

- Codex profile unlocks are now stored separately in PlayerPrefs, so earned research-reference knowledge persists across a New Expedition while campaign slide-review progress can reset. The Codex explicitly distinguishes permanent reference unlocks from specimen identification.

## GREEN LAB archive usability and automatic knowledge progression

- The secured-sample archive now uses a scroll view, so every collected record remains reachable instead of showing only the most recent visible rows.
- Samples display explicit `READY FOR REVIEW` or `SLIDE REVIEWED` states, and an empty archive explains the next field action.
- The player Codex now watches lab-analysis count changes and persists newly earned literature-profile unlocks immediately, even if the player does not open the Codex before starting a new expedition.
- Source-level verification only. Test scrolling, long sample names, large archives, milestone unlock timing and new-expedition persistence in Unity Play Mode.

## BLACKWATER director finale — evidence-led non-lethal resolution

- Added `BlackwaterDirectorEncounter`, a final interaction for Dr. Viktor Kade that becomes available only after the field log is transmitted, all four researchers are rescued, and the three-habitat GREEN LAB research prerequisites are complete.
- The encounter asks the player to interpret three fictional records carefully: abnormal culture growth, a manual power-relay shutdown, and a partial access message. Each question can be retried; incorrect answers do not punish or lock the player out.
- Correctly reviewing all three records enables a non-lethal custody order. The director is not killed, and the UI explicitly distinguishes evidence from unproven assumptions.
- The resolution is saved across sessions and reset when the player starts a New Expedition.
- The scene builder places a capsule blockout proxy for the director inside the facility. This is not a final realistic character model.
- The demo validator now checks for the finale component. Static source checks only; actual interaction, scene placement, prerequisites, pause/cursor restoration and persistence still require Unity Play Mode testing.


## BLACKWATER threat search and obstacle steering

- Improved the lightweight threat controller with sphere-cast obstacle probes and side-clearance checks. When a visible player is approached, a threat can steer around nearby obstacles instead of relying only on a straight-line MoveTowards path.
- When the player breaks line of sight, the threat can investigate the last known position for a short, configurable window. It cannot attack while the player is not visible.
- The scene builder assigns slightly different probe/search tuning to human security and the patrol drone. The demo preflight checks that every configured threat has positive obstacle-probe and investigation settings.
- This is local steering, not NavMesh or full navigation: complex corridors, stairs, doorways, crowds and uneven terrain still require Play Mode testing and may need authored NavMesh paths.
- Source-level checks only; no Unity runtime or Windows build test has been run.


## BLACKWATER patrol behaviour

- Added restrained local patrol movement when no player is visible and no last-known-position search is active. Each threat chooses patrol destinations within a configurable radius around its generated starting point, pauses between movements and uses the same obstacle-steering helper.
- Human security and the patrol drone use different patrol radius, speed and pause values so their movement is not identical.
- The structural preflight now also checks patrol settings alongside obstacle probes and investigation duration.
- Patrol is intentionally limited to the local encounter area. It is not a full route graph or NavMesh system; test for boundary drift, blocked corners and interaction with doors in Unity.
- Source-level verification only; no runtime test has been performed.

## River-to-estuary progression preflight

- Expanded the read-only demo validator to count the four generated river transect stops, confirm their stable IDs and habitat names are distinct, and ensure each stop has a habitat-context note.
- This guards against a field scene that contains a transect component but is missing part of the intended upper-river, forest-bend, peatland-transition and lower-estuary survey route.
- This is a structural scene check only. It does not prove the skiff can reach every stop, that B interaction works, or that the route is enjoyable; those still require Unity Play Mode testing.

## BLACKWATER steering collision filtering

- Refined the threat obstacle-probe helper to ignore colliders belonging to the threat itself and the player capsule before selecting the nearest environmental obstruction. This reduces false steering caused by actor colliders being mistaken for walls.
- The controller still uses local sphere-cast steering rather than NavMesh; test narrow corridors, stacked colliders, doorframes and multiple threats in Play Mode.
- Source-level change only; no Unity runtime test has been run.

## Live expedition objective tracker

- Added `MicroalgaeHunterObjectiveTracker`, a compact on-screen checklist with plain-language guidance for field collection, habitat coverage, microscope review, BLACKWATER evidence transmission/rescue, debrief and the non-lethal director finale.
- The panel is visible by default and can be hidden/shown with F1. It reads existing campaign systems only; it does not award progress or replace the detailed GREEN LAB mission board.
- The player setup command attaches the tracker, and the demo validator checks that it is present. Mission counts are drawn from the persistent Field Journal / campaign state where appropriate; wildlife remains optional.
- This is a code integration. It still needs Play Mode checks for layout at common resolutions, objective transitions and New Expedition reset behaviour.


## End-to-end demo scene preflight

- Expanded `Microalgae Hunter > Build > Validate Playable Demo Setup` to inspect the Main Menu scene additively without replacing the currently open field scene.
- The preflight now checks that Main Menu contains its menu controller, an enabled MainCamera-tagged camera and an AudioListener; it also scans both the menu and active field scene for missing script components.
- Build Settings validation now checks the enabled scene order: Main Menu at build index 0 and SarawakFieldScene at build index 1, matching the menu's ENTER FIELD scene-load flow.
- Field-scene checks additionally confirm the player hierarchy contains a first-person camera and research-equipment holder.
- This is still an Editor structural preflight, not a test of button clicks, scene loading at runtime, controls, collisions, performance or standalone Windows launch. Run it with SarawakFieldScene open for the complete field-object report.


## Accessible PC controls and research-tool onboarding

- Expanded the title-menu How to Play guide and the in-field pause-menu controls page so the same PC actions are explained before and during an expedition.
- Added plain-language distinctions between the four research tools: water bottle and plankton net collect samples; the bio-scanner records screening observations and provides a brief non-lethal security-disruption pulse only while selected; the water-quality meter records an illustrative reading and does not collect specimens.
- Added the Field Journal (J), Species Codex (K), objective checklist (F1), recovery (R), vehicle/boat (G), map (M), weather (T), wildlife observation (V) and Coordinator Nara contract shortcuts.
- Increased the in-field controls panel height to make the longer guide more readable. This remains source-level UI work; test at 1280x720 and smaller window sizes for clipping and overlap.


## Researcher rescue flow and coordinator identity polish

- The field-contract interface now identifies its coordinator as Nara in both the interaction prompt and panel heading, matching the character referenced in the briefing text and control guide.
- The BLACKWATER rescue HUD now distinguishes completion of the four-person rescue objective from completion of the whole campaign. Once all four researchers are safe, it directs the player back to the final evidence review instead of incorrectly announcing that the entire mission is complete.
- Rescue dialogue and interaction messages now use screen-width-aware panels to reduce clipping on smaller PC windows. The dialogue remains non-combat: E advances, ESC closes without granting a rescue, and the rescue is recorded only after the final line.
- Source-level verification only. Check all four rescue interactions, cancel/reopen behaviour, objective transition, and HUD/dialogue layout at 1920x1080, 1280x720 and a smaller window in Unity Play Mode.


## Staged campaign objective tracker polish

- The F1 objective tracker now shows the BLACKWATER field-log transmission state and live researcher rescue count as separate steps, rather than combining them into one vague instruction.
- After the four researchers are safe, the tracker directs players to the GREEN LAB story dossier, three post-rescue evidence conclusions and final field debrief.
- Tracker panel width and height now adapt to the current screen and measured wrapped text, reducing truncation risk when objective instructions become longer. This requires visual Play Mode checks on common and smaller resolutions.


## Standalone Windows x64 release pipeline

- Added Assets/Editor/MicroalgaeHunterWindowsBuild.cs with the Editor menu command **Microalgae Hunter → Build → Build Windows x64 Release**.
- The build workflow verifies the required enabled scene order (MainMenu first, SarawakFieldScene second), handles switching to Windows 64-bit by asking the developer to rerun after reimport, and builds to Builds/Windows/MicroalgaeHunter.exe.
- A successful build writes a README.txt beside the executable with PC controls, research-tool roles and the fictional/simulated-science disclaimer. The full EXE + _Data folder must remain together.
- This is an Editor-side build pipeline, not a completed game build. It has not been executed in Unity in this environment; Play Mode validation, target module availability, build success and a clean-machine launch remain outstanding.


## Persistent BLACKWATER researcher identities

- Added a stable `researcherRecordId` to each rescue interaction. The generated four researcher records use `bw_researcher_01` through `bw_researcher_04`, separate from their display names and job titles.
- Existing PlayerPrefs saves that stored display names are migrated to the stable ID on load, so later edits to a researcher's display name do not reset rescue completion.
- The demo preflight now checks that all four rescue interaction points exist and each has a unique, non-empty stable ID.
- Dialogue and rescue remain non-lethal; the stable ID changes save identity only, not mission rules.


## Persistent BLACKWATER director evidence review

- The final Dr. Viktor Kade encounter now saves the number of supported evidence conclusions after each correct answer, so leaving the panel or restarting the application does not force the player to repeat completed review steps.
- The encounter restores the saved review step on load and displays a short continuation message. Incorrect answers remain retryable and do not change saved progress.
- New Expedition deletes the saved review-step key together with the director custody state, keeping a fresh campaign clean.
- Source-level verification only. Confirm correct-answer save, application restart/reload, incorrect-answer retry, final custody, and New Expedition reset in Unity Play Mode.


## GREEN LAB detail-panel layout and evidence review accessibility

- GREEN LAB now suppresses the general sample-count summary while a dossier, mission, reference, protocol or other detail page is open. This removes the overlap between the summary and detail-page headings/content.
- The post-rescue evidence-review controls scale their vertical spacing for shorter game windows, keeping the three evidence choices, feedback and debrief action within the panel more reliably.
- The completion message has been shortened to keep the next action clear without crowding the final buttons.
- Source-level verification only. Test 1920x1080, 1280x720 and 800x480 in Unity Play Mode, including all three evidence tabs, wrong answers, completed tabs and debrief filing.


## BLACKWATER interaction HUD and evidence-terminal responsiveness

- The BLACKWATER evidence terminal now scales its panel spacing and control positions against the available window dimensions, rather than relying entirely on fixed 650x520 layout coordinates. Its evidence text remains scrollable.
- Threat interaction prompts now anchor near the lower screen edge and use a width constrained by the current window. HUD styles refresh after a resolution/window-size change so font sizing does not remain cached from the previous display size.
- Source-level verification only: confirm the evidence tabs, clue text, scroll area and recover/transmit action remain usable at 1920x1080, 1280x720, 800x480 and a narrow window. Confirm capture/disable prompts remain readable and do not cover the crosshair or objective tracker. No Unity Play Mode or build test has been run.


## BLACKWATER line-of-sight interaction and scanner HUD refinement

- Non-lethal capture/disable now requires the player to be within interaction distance and have a clear line of sight to the disrupted/incapacitated threat. Pressing E through a wall or solid obstruction no longer resolves the encounter.
- When the player is close but an obstruction blocks the interaction, the threat HUD explicitly asks the player to clear the obstruction before capture/disable.
- The bio-scanner recharge HUD now constrains its width to the available window and rebuilds its text style after a resolution change.
- Source-level checks only. Validate capture/disable from open ground, around corners, through doorframes and with a wall between player and target; also test scanner HUD at 1920x1080, 1280x720 and 800x480 in Unity Play Mode. No runtime test has been run.


## BLACKWATER patrol boundary and awareness feedback

- Added a configurable patrol leash. A threat that chases the player beyond its patrol radius returns toward its original patrol point before choosing another patrol destination.
- Threat HUD now distinguishes an unaware patrol from an active last-known-position search; it no longer reports cover detection before the player has ever been seen.
- Existing non-lethal capture/disable, line-of-sight, scanner disruption and obstacle steering behavior remain in place.
- Source-level checks only. Unity Play Mode testing is still required for patrol boundary behavior around walls, doorways, riverbanks and uneven terrain.


## BLACKWATER threat archetype tuning

- Security drones now use a distinct tactical profile: faster movement and patrol, lower contact damage, and a shorter attack reach than human security.
- Human security retains the configured baseline movement, damage and attack range, and remains a CAPTURE objective. Drones remain a DISABLE objective.
- The drone multipliers are exposed in the component Inspector so encounter difficulty can be tuned without changing code.
- Source-level checks only. Validate both archetypes in Unity Play Mode and tune against the actual scene scale and player movement speed.


## Field specimen morphology guidance and scrollable sample card

- Each CollectAlgae specimen can now be configured with a field morphology clue, a GREEN LAB microscopy task and an explicit identification limitation. Defaults are cautious and do not assign an unverified species name.
- The bio-scanner records the configured morphology clue as a preliminary observation, not a taxonomic identification.
- The secured sample archive records the morphology clue, suggested microscopy task, identification limitation and learning note alongside the existing simulated field readings and sampling-method cautions.
- The fallback specimen information card now uses a scroll view so the expanded educational content remains accessible on smaller displays.
- Existing PlayerPrefs Field Journal schema is unchanged because the additional information is stored in the existing text record. Runtime UI, scrolling and save/reload behavior still require Unity Play Mode testing.


## GREEN LAB specimen-specific microscope review

- Corrected the three-question microscope evidence review so the evidence-led answer is consistently option B. In particular, the toxin-screening question no longer treats visual appearance as evidence of toxin presence.
- The slide-review screen now reads the secured specimen's recorded field morphology clue, GREEN LAB microscopy task and identification limitation from its Field Journal record before presenting the evidence questions.
- The review remains a simulated learning exercise: successful completion records a slide review, not a verified species identification. Existing analysed-record persistence and campaign prerequisites remain unchanged.
- Source-level checks can confirm the correct-answer mapping, field extraction and UI layout, but the revised panel still requires Unity Play Mode testing at desktop and smaller window sizes.

## Specimen evidence-context progression

- Secured specimen reviews now show a per-sample context checklist: habitat record, bio-scanner screening and water-quality observation.
- Scanner and water-reading context is matched using the sample's expedition-scoped field ID, so two specimens with the same display name do not inherit one another's observations; absent observations are clearly shown as not logged.
- The review explicitly labels these as supporting field context only. They do not identify a species, establish toxin status or replace microscopy/expert confirmation.
- No new save schema or species auto-assignment was introduced. Existing Field Journal observations remain persistent, and Codex reference unlocks remain separate from specimen identification.
- Static source checks passed for exact sample-prefix matching, persisted observation lookup, cautious wording and compact review layout. Unity Play Mode, window resizing and visual legibility still require runtime testing.

## Field Journal research-stage tracking

- Each secured sample entry now displays a live research-progress summary in the Field Journal: field record only, supporting field context, multi-source field context, or GREEN LAB review complete.
- The progress summary checks the exact expedition-scoped sample ID for bio-scanner and water-quality observations and checks the exact saved sample record for its microscope review.
- Completing the GREEN LAB review updates the journal's displayed progress without rewriting or duplicating the original sample record.
- "GREEN LAB review complete" is explicitly a training milestone, not a confirmed taxonomic identification or toxin assessment. Species Codex references remain separate from specimen identification.
- Static checks cover exact-record review lookup, per-sample context matching, live journal status and non-identification wording. Unity Play Mode, PlayerPrefs reload and visual layout checks remain pending.

- Added a compact Field Journal overview showing total secured specimens, exact sample records with completed GREEN LAB reviews, and samples with multi-source field context. The counts are derived from saved records and live evidence status rather than separate counters, avoiding another save-state migration.


## Expedition-scoped research prerequisites and objective progress

- Added a read-only Field Journal query that returns specimen records belonging to the active expedition, using the expedition-scoped sample ID already stored with each secured sample. Lifetime records remain visible in the Journal.
- GREEN LAB campaign prerequisites now require three samples, three distinct habitats and three completed slide reviews from the current expedition. Earlier expedition records can no longer silently satisfy a fresh campaign's research gate.
- The F1 objective tracker and GREEN LAB progress summary now report current-expedition sample, habitat and slide-review progress. The permanent Species Codex unlock system continues to use lifetime analysis milestones.
- No save schema change or record deletion was introduced. Existing archived samples and permanent Codex unlocks are preserved.
- Static source verification only. Test a fresh expedition, a repeat expedition with old lifetime records, duplicate sample names with distinct IDs, three habitats, slide review persistence and the GREEN LAB gate in Unity Play Mode.


## Expedition-scoped river transect records

- Added a separate current-expedition river-transect ID set to the Field Journal save data (schema version 6), while retaining the lifetime transect archive and its legacy IDs.
- New Expeditions now reset only the active transect set. Existing saves migrate conservatively by treating their previously logged stations as completed for the first loaded expedition.
- The same four named transect stations can now be surveyed again on a later expedition; each visit is saved with an expedition number and stable station ID.
- River recovery and river-to-estuary synthesis mission requirements now read current-expedition transect progress rather than the lifetime archive count.
- Transect interaction components detect expedition-generation changes and become available again without requiring a scene reload.
- Unity Play Mode checks remain required for save migration, repeated expeditions, station prompt refresh and report-gating behavior.


## Normalized habitat evidence and mission consistency

- Centralized distinct-habitat counting in the Field Journal collection system so the objective tracker, GREEN LAB research gate, progress summary and sample-traceability review use consistent rules.
- Habitat labels are trimmed and compared without case sensitivity. Values such as `Freshwater`, `freshwater` and ` Freshwater ` therefore represent one habitat rather than three.
- Empty or missing habitat labels are ignored; archived records and saved campaign progress are not rewritten.
- This is a source-level consistency improvement only. Verify mixed-case and whitespace variants in Unity Play Mode before treating the gameplay gate as runtime-tested.


## Current-expedition transect review consistency

- Added a read-only Field Journal query for river transect entries recorded during the active expedition; the lifetime archive query remains available unchanged.
- GREEN LAB's transect review and field report now read current-expedition transects, matching the campaign gate and F1 objective progress rather than displaying older visits as current work.
- The review heading explicitly identifies the active expedition. Historical transects remain preserved in the lifetime journal archive.
- Verify that an existing save with four archived transects shows zero current transects after New Expedition, then increments only as the four stations are revisited.


## Expedition-scoped optional wildlife guide

- Added a current-expedition wildlife observation query alongside the permanent Field Journal archive query.
- The optional Tidal Frontier species checklist in GREEN LAB now reflects sightings made during the active expedition rather than marking entries complete solely because they were recorded in an earlier expedition.
- Wildlife remains optional, observation-only and never a prerequisite for the core microalgae research campaign.
- The lifetime wildlife archive remains unchanged and continues to preserve historical observations.


## Current-expedition field observation consistency

- Added a current-expedition query for bio-scanner and water-quality observations. It selects records by the expedition-scoped sample ID embedded in each observation.
- GREEN LAB research panels, habitat discovery checks and the Field Report now use current-expedition observations rather than mixing archived observations from earlier expeditions into live campaign progress.
- The permanent Field Journal observation archive remains unchanged and accessible through the lifetime getter.
- Observations without a valid current-expedition sample ID are intentionally excluded from current mission evidence; this prevents legacy or unrelated archive entries from satisfying active research checks.


## Campaign objectives and reports use active-expedition specimen evidence

- GREEN LAB campaign objective totals now derive from active-expedition secured samples and active-expedition slide reviews. The permanent specimen archive and lifetime review totals remain available for the archive and Codex.
- Mission 10 field discovery and its click-time validation now require current-expedition samples across three habitats, matching the already expedition-scoped scanner observations.
- Mission 11 progress now displays current-expedition reviewed slides rather than the lifetime Codex analysis total.
- Mission 12 traceability checks inspect only active-expedition sample records.
- The consolidated Field Report now reports active-expedition specimens and wildlife observations alongside active-expedition scanner, water-quality and transect records.


## Mission 12 traceability ID and expedition isolation correction

- Corrected Mission 12's traceability sample-ID check to recognise the actual generated `EXP-###-FIELD-###` sample ID format; the former `FIELD-`-only prefix could leave valid records unrecognised.
- Both the Mission 12 traceability panel and its final filing-time revalidation now use current-expedition sample records only. Historical samples remain in the permanent Field Journal archive but cannot satisfy a new expedition's traceability objective.


## Lifetime research-credit wallet across expeditions

- New Expedition now resets optional contract acceptance, claimed-state flags, active sample/wildlife counters and their de-duplication IDs while preserving research credits already earned.
- The coordinator explicitly loads saved contract data before resetting it, so requesting a new expedition before the coordinator's `OnEnable` does not accidentally reset the lifetime credit balance to zero.
- Research credits are treated as a persistent reward balance; Field Journal archives remain persistent, while contract progress remains scoped to the active expedition.


## Lifetime GREEN LAB review history and permanent Codex progression

- New Expedition no longer deletes the saved set of reviewed specimen records. GREEN LAB reviews remain part of the lifetime research history, and the Species Codex can continue using the lifetime review total to unlock permanent reference profiles.
- Active campaign objectives still intersect reviewed records with `GetCurrentExpeditionSampleRecords()`. Therefore, a review from an earlier expedition remains visible in the Field Journal and lifetime Codex history but cannot count toward the new expedition's slide-review targets.


## Expedition HUD contract progression

- The F1 expedition tracker now includes the lifetime Research Credits balance from the field coordinator save.
- Accepted optional wildlife and microalgae baseline contracts display their active-expedition progress and reward state in the tracker.
- Wildlife remains optional and is labelled as an optional ecology activity; it is not a prerequisite for the main microalgae campaign.
- The tracker reads the coordinator's saved state and does not award credits or mutate contract progress.
- Contract reward claiming remains at the field coordinator, where acceptance and completion are checked before credits are added.


## Legacy wildlife observation migration integrity

- Older Field Journal saves may contain lifetime wildlife sightings without a trustworthy active-expedition boundary. Those sightings remain in the permanent archive but are no longer copied into the active-expedition wildlife set during migration.
- Missing `expeditionWildlifeObservationKeys` is now treated as an empty active-expedition set and immediately persisted, preventing the migration from being repeated on every launch or inflating optional contract progress with historical sightings.
- New wildlife observations recorded after migration can progress the current expedition normally; lifetime wildlife history remains intact.


## Wildlife observation input compatibility

- `SarawakWildlifeAgent` now conditionally imports `UnityEngine.InputSystem` when `ENABLE_INPUT_SYSTEM` is defined, matching its `Keyboard.current` V-key observation path.
- The legacy input path continues to use `Input.GetKeyDown(KeyCode.V)` when the new Input System define is absent.
- Wildlife remains observation-only; this change only restores compilation compatibility for the selected input backend and does not change encounter or animal behaviour.


## Stable wildlife observation identities

- The Sarawak field-scene generator now assigns every generated wildlife agent a deterministic `persistentObservationId` derived from its authored scene-object identity.
- The demo preflight checks that the field scene contains the expected forest and tidal-reserve wildlife agents and that each has a non-empty, unique observation ID.
- Stable IDs prevent a later display-name or scene-object rename from silently creating a duplicate lifetime Field Journal identity. Rebuild or refresh the generated wildlife section in the Editor for existing scenes to receive the new IDs.


## New Expedition — BLACKWATER finale reset integrity

- `MicroscopeStation.ClearSavedCampaignProgress()` now resets the director's secured state and saved evidence-review step alongside the BLACKWATER field-log and researcher-rescue progress.
- `BlackwaterDirectorEncounter.ResetCampaignProgress()` also synchronises any live encounter instances: an open review panel is closed safely, the in-memory question index returns to zero, and the prompt/feedback returns to a new-expedition state.
- This prevents a previously completed Viktor Kade evidence review from remaining complete in memory or save data after the player starts a fresh expedition. Lifetime GREEN LAB specimen reviews, Field Journal records and Research Credits remain preserved by their existing independent systems.


## New Expedition — live BLACKWATER terminal and rescue reset

- `BlackwaterEvidenceTerminal.ResetCampaignEvidence()` now clears clue-review flags, selected clue, scroll position and interaction prompt on every live terminal instance, and closes an open panel through its normal time-scale/cursor restoration path.
- `BlackwaterRescueScientist.ResetCampaignRescueProgress()` now resets each live researcher proxy's rescued flag and prompt state, and safely ends any active rescue dialogue before restoring control. All four scene rescue points are available again without requiring a scene reload.
- These runtime resets complement the saved-state reset; lifetime Field Journal records remain governed by their separate archive system.


## New Expedition — BLACKWATER door and researcher identity integrity

- `BlackwaterFacilityDoor.ResetCampaignDoorState()` closes the security door, cancels any opening animation, restores the authored closed local position and clears transient door messaging/prompts on all live door instances.
- `MicroscopeStation.ClearSavedCampaignProgress()` invokes the door reset as part of the same campaign reset sequence. A previously unlocked BLACKWATER route therefore cannot remain physically open when a fresh expedition begins in the loaded scene.
- The Editor demo validator now requires exactly four rescue researcher objects, unique non-empty stable IDs, and the four authored IDs `bw_researcher_01` through `bw_researcher_04`.


## New Expedition — BLACKWATER encounter restoration
- Added `EnemyHealth.ResetCampaignThreats()` to restore loaded BLACKWATER guards and drones when a New Expedition begins without a scene reload.
- Resolved threats are re-enabled, their originally enabled/disabled colliders are restored, health and visual state return to their authored baseline, and patrol/search/attack state is cleared.
- Threats return to their authored position and rotation; the resolved-threat session count resets to zero.
- Human security remains a CAPTURE objective and security drones remain DISABLE objectives. No lethal or destroy behavior was added.
- `MicroscopeStation.ClearSavedCampaignProgress()` now invokes this reset alongside evidence, rescue, director and door resets.
- Source-level verification only; Unity Play Mode and collision/navigation behavior still require runtime testing.

## New Expedition — preserve progress when the field scene is unavailable
- The main-menu confirmation now checks `Application.CanStreamedLevelBeLoaded(FieldSceneName)` before calling `MicroscopeStation.BeginNewExpedition()`.
- If `SarawakFieldScene` is missing from Build Settings, the menu reports that New Expedition was not started and leaves the current campaign progress untouched.
- Removed the redundant second `BlackwaterDirectorEncounter.ResetCampaignProgress()` call; the central New Expedition reset already handles the director, evidence, rescue, door and threat state.
- This protects saved progress from being erased by a configuration error before the field scene can launch. Source-level verification only; confirm both branches in Unity Play Mode.


## Field contract save recovery and progress reconciliation

- SarawakFieldCoordinator.LoadProgressIds() now catches malformed or incomplete JSON in the optional-contract ID lists instead of allowing a damaged save value to interrupt field-scene initialization.
- A damaged list is reset to a valid empty serialized list and logged as a warning, allowing the player to continue and record new field actions.
- The unique sample/wildlife ID sets are now the authoritative source for expedition contract counts. Saved counters are reconciled against the verified unique-ID totals, preventing stale values from creating phantom progress or duplicate rewards.
- Lifetime Research Credits are loaded and preserved independently when New Expedition clears active contracts.
- Source-level verification only; corrupt-save recovery and reward claiming still require runtime testing in Unity.

## BLACKWATER rescue identity and completion integrity

- The rescue campaign now counts only the four authored stable researcher IDs (`bw_researcher_01` through `bw_researcher_04`) toward the 4/4 objective and final director unlock.
- Legacy display-name save entries are retained for the existing migration path, but arbitrary or unknown IDs cannot inflate the verified rescue count.
- A live rescue interaction with a missing or invalid stable identity now fails closed with a clear setup message rather than recording unverified campaign progress.
- This hardens the evidence → transmission → four verified rescues → director review → final debrief progression. Source-level checks only; verify save migration and the complete chain in Unity Play Mode.

## Playable demo builder cancellation and overwrite safety

- The quick-start workflow now checks explicit completion flags from the field-scene builder, gameplay setup and Main Menu builder. Cancelling any nested confirmation stops the workflow instead of treating an older scene or existing player as proof that the step succeeded.
- Rebuilding an existing Sarawak field scene now displays an explicit replacement warning before generation begins.
- The builder completion flags are set only after each step saves its scene or updates Build Settings successfully. These are source-level safeguards; verify the confirmation paths and generated scenes in Unity Editor.

## Menu-first demo preflight

- The playable-demo validator now opens SarawakFieldScene additively when MainMenu is active, so the standard quick-start workflow checks both the menu and field scene without requiring a manual scene switch.
- Field camera validation is scoped to the player hierarchy, avoiding false results when the menu and field scenes are loaded together.
- The temporary field scene is closed after the structural check; this remains an Editor preflight, not a substitute for Play Mode testing.

## Four-tool equipment preflight
- The demo validator now checks the player-owned equipment holder for all four required tools: water-sampling bottle, plankton net, bio-scanner and water-quality meter. It also verifies the scanner pulse component is attached to that holder.
- This catches incomplete authored holders before Play Mode instead of relying only on the empty-holder runtime fallback.

## Targeted sample interaction

Field specimen interaction now uses a short centre-screen camera raycast rather than selecting whichever specimen happens to be nearest to the player. The E prompt and fallback prompt appear only when the reticle is on that specimen within its interaction range. This reduces accidental sample-card opening when the player is trying to use a nearby BLACKWATER door, rescue a researcher, or operate the GREEN LAB station. The other interactables retain their own targeted raycast checks. Source-level checks are recorded; Unity Play Mode still needs to confirm the authored sample colliders are raycastable.

## Trigger-aware interaction targeting

- The centre-reticle interaction raycasts for field specimens, GREEN LAB microscope, BLACKWATER security door and evidence terminal, researcher rescue, field coordinator and final director now explicitly use `QueryTriggerInteraction.Collide` with the default raycast layers.
- This removes dependence on the project's global Physics Queries Hit Triggers setting when an authored interaction target uses a trigger collider. It keeps the existing centre-reticle targeting and each object's own interaction distance checks.
- Source-level verification only. Confirm in Unity that each generated or prefab collider is hit correctly and that nearby trigger volumes do not intercept the reticle unexpectedly.

## Field Journal damaged-save recovery

- If the Field Journal JSON cannot be parsed or deserializes to a null object, the original raw value is first copied to `MicroalgaeHunter.FieldJournal.v1.recovery_backup` (without overwriting an earlier backup).
- The active Field Journal is then initialized as a clean, valid archive so the player can continue recording new work. This avoids repeatedly loading an unusable save while retaining the original value for manual recovery.
- Source-level verification only. Test with a disposable profile containing malformed JSON and confirm the backup exists before new journal writes replace the active key.

## Trigger-aware bio-scanner targeting

- The bio-scanner centre-screen pulse now uses `QueryTriggerInteraction.Collide` with the default raycast layers, matching the field interaction targeting policy.
- BLACKWATER threats and field specimens whose authored target collider is a trigger can therefore receive the scanner pulse without relying on the project's global Queries Hit Triggers setting. The scanner still uses its configured range and only disrupts `EnemyHealth` targets; it does not cause lethal damage.
- Source-level verification only. In Unity, test trigger and non-trigger threat/sample colliders, and check that nearby trigger volumes do not intercept the intended target.

## Modal close and pause-menu input ownership

- The first-person controller now leaves Escape to a paused gameplay modal instead of opening the main pause menu over it. The controller only toggles the gameplay pause menu when gameplay is not already paused by a modal.
- Field specimen information cards and the GREEN LAB microscope panel now close with either E or Escape. BLACKWATER evidence and researcher dialogue already support Escape and retain their existing close behavior.
- This prevents the common stacked-menu/time-scale conflict during ordinary interaction. Source-level verification only; confirm input ordering and cursor restoration in Unity Play Mode with both input backends where available.

### Field review cancellation semantics

- E (or the on-screen confirmation button) commits the field action: a sample is secured or a water-quality observation is recorded.
- Escape now cancels the open field review without collecting the specimen or saving a measurement. The panel explicitly labels Escape as a non-destructive cancel action, so players can inspect information before deciding.
- Source-level checks only; verify the sample remains available and no Field Journal entry or contract progress is added after cancellation in Unity Play Mode.

- GREEN LAB review-archive recovery now validates the deserialized record array, preserves the first damaged raw save under a dedicated recovery-backup key, and writes a clean active archive before continuing. Valid review records are still filtered against the secured specimen archive. Source-level checks completed; damaged PlayerPrefs recovery and restart behaviour still require Unity runtime testing.

- Playable-demo preflight now verifies that the field scene contains at least three distinct sample habitats and that every sample has a name, habitat clue, plain-language learning note, visible-morphology clue and microscopy task. This catches scene setups that would otherwise make the three-habitat GREEN LAB gate impossible or leave specimens without usable educational context. Source-level checks completed; the generated scene still needs Unity preflight execution.
- The in-field HUD now labels E as target interaction and R as safe-ground recovery, matching the actual controller input. The generated Windows player README now documents transport, map, weather, wildlife-observation and coordinator contract shortcuts as well as core research controls. Source-level checks completed; rendered HUD layout and packaged README still require a Windows build/runtime check.

- The six generated field-sample profiles now include habitat-specific microscopy prompts, observation guidance and explicit identification cautions for freshwater, peat-swamp, estuary, coastal and mangrove contexts. The setup refresh path updates existing generated specimens as well as newly created ones. The structural validator now requires the full six-sample first-expedition set, four habitat categories (freshwater, peat swamp, brackish and marine), and non-generic morphology/microscopy guidance. This improves educational progression without assigning unsupported species identities. Source-level checks completed; generated-scene validation and Play Mode remain outstanding.


## GREEN LAB reviewed-habitat gate integrity

- The campaign-wide GREEN LAB prerequisite now requires at least three reviewed specimen records from at least three distinct, explicitly recorded habitat types. It no longer combines three reviewed slides from one habitat with unrelated, unreviewed samples from other habitats.
- Added a shared active-expedition reviewed-habitat count. It ignores unreviewed records and blank habitat labels, and is used by both the director-access prerequisite and Mission 11 report filing validation.
- Source-level verification only. In Unity, review three samples from one habitat and confirm the gate stays locked; then review one sample from each of three habitats and confirm it unlocks. Also verify that previous-expedition reviews do not count.

## Final director encounter story-gate integrity

- The BLACKWATER director encounter now requires the GREEN LAB final field debrief to be formally filed in addition to transmitted evidence, all four verified rescues, and the three-habitat reviewed-sample prerequisite. This prevents players from bypassing the investigation and debrief chapter before the final accountability encounter.
- The locked interaction prompt now names the debrief requirement. Source-level verification only; test both locked and unlocked states in Unity Play Mode, including save/restart and New Expedition.

## One-click playable demo preflight

- The `Build Complete Playable Demo` quick-start now invokes `Validate Playable Demo Setup` automatically after the field scene, player/tools/samples and MainMenu have been generated successfully.
- The validator temporarily opens the field scene additively while MainMenu is active, checks the menu and field structure, closes the temporary field scene, and writes its PASS / ERRORS / WARNINGS report to the Unity Console. MainMenu remains the intended Play Mode starting scene.
- This removes a separate manual preflight step from the first-run workflow. It is still a structural Editor check, not a substitute for entering Play Mode and completing the gameplay smoke test.

## First playable feedback — movement, navigation and interface pass

- Increased default walking speed to 6.5 and sprint speed to 11.5 while retaining the standard PC layout: WASD movement, mouse camera look, Shift sprint and Space jump.
- Reorganized the in-field PC guide into movement/camera, research equipment, navigation/field activities, and vehicle/safety sections so the instructions are easier to scan.
- The world map now shows a live next-objective label, a gold waypoint and a route line. The top-centre compass reports the current destination and distance; early specimen collection points toward the nearest uncollected sample, BLACKWATER stages point toward evidence or the nearest unrescued researcher, and the debrief/finale stages point back to GREEN LAB or BLACKWATER.
- The selected researcher name and role now remain visible on the title screen rather than appearing only inside character selection.
- Reduced the generated first-person research kit presentation scale to keep the tools from dominating the view.
- Source-level changes only. The updated map, movement feel, HUD overlap and tool framing must be checked in Unity Play Mode on the user's machine.
- Important art limitation: the current repository does not yet contain finished realistic 3D character models or portrait artwork for Dr. Z, Dr. Ren, Dr. Aya and Dr. Sfiso. The menu now exposes the selected identity, but realistic face previews and a cinematic environment rebuild remain separate art-production work; no placeholder is being represented as a finished character model.


## Play Mode-safe editor generation and faster mouse controls

- Added explicit Play Mode guards to the Sarawak field-scene generator, MainMenu scene builder and gameplay setup command. Direct use of these menu commands now stops with a clear dialog before calling Editor-only scene APIs, avoiding the `EditorSceneManager.NewScene` exception seen when generation is attempted while Play Mode is active.
- Increased default field movement speed from 6.5 to 8.0 and sprint speed from 11.5 to 14.5.
- Increased default mouse look sensitivity from 0.12 to 0.20.
- Right Mouse Button now also holds sprint, alongside Shift. Left Mouse Button remains the scanner pulse input.
- The character roster still has no authored 3D face/body models or portrait assets in this change. The current generated field scene remains a first-person prototype; this commit does not claim a third-person cinematic upgrade or finished visual environment.
- Static source checks passed 8/8 for the guards and input defaults. Unity compilation, Play Mode, camera feel, and frame-rate behaviour still require a local Editor test.


## Authored riverbank environment dressing

- The Sarawak field-scene generator now places the project's existing authored Oasis rock prefabs along both banks of the curved river spline. Rock placement samples the same terrain heightmap, varies rotation and scale deterministically, and groups generated instances under a dedicated root so a scene rebuild does not accumulate duplicates.
- This replaces some of the visual reliance on primitive riverbank rocks with textured mesh assets already included in the repository. It does not add an external package or paid dependency.
- Source-level verification only. Rebuild the field scene outside Play Mode and visually inspect rock contact with terrain, river clearance, collisions, sample approaches, and frame rate. Existing already-generated scenes are not retroactively changed until rebuilt.


## Rainforest terrain relief and cinematic lighting pass

- Increased broad terrain height variation, secondary noise and edge rise to create more readable rolling relief while retaining the existing river channel and terrain footprint.
- Tuned directional sunlight toward a warmer tropical morning, reduced ambient intensity slightly to retain shadow shape, increased reflection intensity and adjusted exponential mist density for more atmospheric depth.
- The terrain and lighting values are authored in the field-scene builder; existing generated scenes must be rebuilt outside Play Mode to receive the changes.
- Source checks confirm the intended values and that the river cut remains in the height calculation. Visual appearance, terrain walkability, facility clearings, shadows and performance still require Unity review.


- Navigation usability pass: the objective checklist now opens on demand with F1 instead of occupying the screen immediately, leaving the compact field map and live compass as the default navigation layer. World-map markers are clamped to the map frame and marked when their real position falls beyond the displayed boundary, preventing off-screen markers when the player moves outside the nominal map extent. Source-level change only; confirm readability and marker behaviour in Unity Play Mode.


- Updated the optional F1 expedition-intel panel to use player-facing mission language rather than implying that the Field Journal must be opened. Distinct habitats are described as field sites sampled; the main objective hint points to the map waypoint. The panel is visually separated from the persistent world clock, with a subdued dark field-ops treatment. The world map and compass now use a consistent dark, high-contrast treatment and clearer objective label. This is a lightweight IMGUI pass with no added packages or runtime assets. Source-level checks only; Unity layout, readability and visual appearance still require Play Mode verification.


- Improved live expedition waypoint selection: while the player is building the three-habitat baseline, navigation now prefers the nearest uncollected specimen from a habitat not yet represented in the current expedition records. Habitat comparisons ignore case and whitespace. If no new-habitat specimen is available, the map retains a nearest-field-site fallback. This fixes a gameplay-navigation issue where the nearest sample could repeatedly point toward an already-logged habitat. Requires Play Mode verification with the generated field scene.


- Added a lightweight BLACKWATER guard radio-alert response. When a human guard first spots the player, nearby human guards within their configured alert radius receive only the last known position and investigate it; they do not gain artificial line of sight or exact player tracking. Drones do not relay human radio alerts. The HUD distinguishes a radio-alert investigation from an ordinary search. Source-level implementation only; guard spacing, alert timing, navigation around scene geometry and encounter balance still require Unity Play Mode testing.


- Added three restrained expedition wayfinding boards along the generated riverbank trail, grounded to terrain height and labelled for river-edge sampling, upstream observation and estuary research. Added an Editor preview command that opens the existing SarawakFieldScene without rebuilding or overwriting it and frames the terrain in Scene view for inspection. Source-level implementation only; sign readability, orientation, terrain placement, scene appearance and Play Mode behaviour still require Unity Editor inspection.

- Added a direct Editor launch command, `Microalgae Hunter > Play > Launch Field Demo in Play Mode`, which opens the existing SarawakFieldScene without rebuilding it, checks for Terrain/player/controller/enabled player camera, then enters Play Mode. This bypasses the title menu and Build Settings for the first hands-on field test. Static source checks passed; Unity compilation and actual Play Mode remain unverified.


## One-click nature showcase refresh

- Added `Microalgae Hunter > Environment > Refresh Nature Showcase` for an already-open `SarawakFieldScene`. It refreshes the rainforest terrain appearance and generated nature layers: vegetation, riverbank rock prefabs, winding riverbank trail, expedition signage, tidal mangrove reserve, observation-only wildlife and tropical lighting.
- The command refuses to run during Play Mode, requires the intended field scene and a valid Terrain, asks for confirmation, and saves the active scene after the refresh.
- It replaces only the generated nature roots owned by these builder methods; it does not rebuild the field scene or intentionally replace the player, mission structures, research stations, sample objects or river spline.
- This provides a consolidated visual-refresh path without forcing a full scene rebuild. Source-level checks only: run the command in the user's Unity Editor, inspect generated placements and Console output, then launch the field demo. Unity compilation, visual quality, collision clearance and performance are not yet verified.

## Mature Sarawak island environment and night-visibility pass

- Expanded the generated island terrain footprint to 1,000 × 1,000 metres and moved the irregular coastline outward. The optional terrain-appearance refresh uses the same coastline mask so it no longer restores the earlier, smaller shoreline.
- Increased deterministic tropical vegetation placement from 520 to 1,650 attempts, extended placement across the island interior, and added the existing Sago Palm 04 and Palm-Bush Group prefabs to improve canopy and understory variety. Actual density depends on which prefabs are present and successfully instantiated in the local project.
- Removed the placeholder 4x4 from first-time field-scene generation. The river research skiff remains the designated transport with a clear sampling purpose.
- Replaced the single solid GREEN LAB hall block with a separated structural shell, side observation glazing, entrance framing and an indoor microscope station. Added exterior lighting at the research outpost and laboratory so night exploration has readable landmarks.
- Slowed default walking and sprinting to 4.6 and 7.2 metres per second respectively. Added a camera-mounted field headlamp that activates after dusk.
- Improved night ambient fill and minimum moonlight, reduced night fog density, and added a lightweight star field with occasional shooting stars. The full day/night cycle is now 30 minutes.
- Static source checks confirm balanced braces, matching expanded coastline masks, the new star/headlamp components, the larger vegetation pass, and removal of the 4x4 spawn call from initial field generation. Unity compilation, actual lighting, star rendering, lab navigation/collisions, terrain performance and Play Mode remain unverified. Rebuild the field scene outside Play Mode to see the new generated architecture and island footprint; the nature-refresh command updates an existing scene's vegetation/coast appearance but does not rebuild the laboratory or replace the scene terrain asset.


## Estuary connection and riverbed depth pass

- Extended the shared river spline beyond the island's coastline so the lower river continues out into the surrounding sea rather than stopping visibly inland.
- Increased the lower river width to form a broad estuary and blended the final water-mesh section toward the sea surface level.
- Deepened and widened the terrain river cut in both new-scene generation and the legacy-scene upgrade path. The channel marker is now version 3 so scenes with the previous v2 cut can receive the deeper bed once.
- The Nature Showcase refresh now upgrades the existing scene's river channel, water mesh, banks and bridge as well as its nature layers.
- This is a source-level geometry improvement only. It does not prove that the player can no longer appear to walk on water: verify terrain/water contact, river depth, shore transitions, bridge access, skiff access and recovery in Unity Play Mode. The water surface intentionally has no walkable collider.

## Production completion plan

- Added `Docs/Production_Completion_Plan.md` to lock the approved campaign story, Malaysian tropical-island world design, production gates, known limitations and vertical-slice definition of done.
- The plan explicitly records that the current IMGUI menu, missing finished human character models, placeholder geometry and earlier Console errors remain blockers until verified and addressed.
- No Unity compile, Play Mode or Windows build result is implied by this document.


- Corrected the field-player spawn and generated sample placement to use `Terrain.SampleHeight` as a world-space height. The previous setup added the Terrain object's Y origin a second time, which could place the player and specimens below the ground on the lowered island terrain. Also added an explicit per-attempt success flag to the one-command build-and-play pipeline so a cancelled/failed rebuild cannot inherit a previous successful menu-creation flag and continue into Play Mode. Source-level edits only; Unity compilation, scene generation and Play Mode still require local verification.

- Corrected all 15 duplicated Terrain Y-origin additions in the Sarawak procedural environment builder. Unity `Terrain.SampleHeight` is sampled using world positions and returns a world-space height, so adding `terrain.transform.position.y` again displaced water surfaces, riverbank trails, props, bridges, and other terrain-following objects when the Terrain origin was below zero. This is a source-level correction pending visual verification in Unity.
- Restored specimen colliders in `SarawakGameplaySetup`: the centre-screen collection raycast requires a collider, but generated sample spheres previously had their colliders removed. Existing generated samples now regain a SphereCollider during setup, and newly generated samples retain their primitive collider.
