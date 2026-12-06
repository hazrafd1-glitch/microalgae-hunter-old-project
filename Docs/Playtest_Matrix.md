# Microalgae Hunter — Playtest Matrix

Use this after significant code or scene changes. Record Pass/Fail, Unity version, device and notes for each run.

| Area | Test | Expected result |
|---|---|---|
| Startup | Enter Play Mode | Title menu visible; time paused; cursor visible |
| Character selection | Open CHOOSE RESEARCHER | Four choices appear with names, roles and concise descriptions; no origin/nationality labels |
| Character persistence | Select Dr. Ren, return to title and reopen selection | Dr. Ren remains selected after menu navigation and app restart |
| Avatar slot integration | Add a CharacterVisuals child with DrZ, DrRen, DrAya and DrSfiso child objects | Only the selected avatar child is active; absent slots do not break gameplay |
| Researcher HUD | Start an expedition after selecting each character | HUD shows the selected researcher name without origin or nationality labels |
| Default protagonist | Clear saved selection and launch | Dr. Z is the default selection and remains identified as the central story protagonist |
| Movement | Start and move with WASD | Player moves relative to facing direction |
| Camera | Move mouse | Camera pitch and player yaw respond; pitch remains clamped |
| Recovery | Press R near a fall or unsafe edge | Player returns to last safe ground or spawn |
| Pause | Press Escape during play | Menu opens, time pauses and cursor is released |
| Tools | Press 1, 2, 3, 4 and Q | Correct field tool is visible and active |
| Bottle | Inspect sample with bottle and confirm | Sample is secured and journal gets one unique record |
| Net | Inspect sample with net and confirm | Sample is secured and method is recorded as plankton-net collection |
| Meter | Inspect sample with meter | Readout closes without marking sample as collected |
| Scanner | Aim at sample and pulse | Preliminary observation appears; no collection occurs |
| Journal | Press J after collecting multiple samples | Entries show IDs, habitats, tools, methods and readings; content scrolls |
| Microscope | Open GREEN LAB and view a slide | Slide is marked reviewed and a cautious morphology checklist appears |
| Microscope reasoning check | Open an unreviewed slide and complete all three evidence questions | Incorrect answers give targeted corrective feedback; all three correct answers are required before the slide is recorded as analysed; habitat, visual bloom appearance and preliminary scanner screening are not treated as definitive identification |
| Repeat review | Select an already reviewed slide | It is not counted twice |
| Report | Open Field Report | Each sample is traceable by ID and collection metadata |
| Report traceability | Review a bottle and a plankton-net record in Field Report | Scenario elapsed time, equipment/method, sample-quality limitation and simulated readings appear for each specimen |
| Objectives | Complete survey, microscopy and habitat diversity | Three research objectives update correctly |
| Door | Try BLACKWATER door before prerequisites | Access remains locked with a clear explanation |
| Door | Complete prerequisites and interact | Door opens |
| Evidence | Recover and transmit the field log | Both evidence states update in sequence |
| Damage | Receive enemy damage | Health decreases and damage feedback appears |
| Incapacitation | Health reaches zero | Movement stops and recovery action appears |
| Recovery | Select Recover Expedition | Player returns to safe position and health is restored |
| UI scaling | Test at 1280×720 and 1920×1080 | Panels remain usable; long content can scroll |
| Performance | Explore full environment for 20 minutes | No persistent frame-rate collapse, runaway memory growth or repeated allocations visible in Profiler |

| Scientific references | Open SOURCES from GREEN LAB | UNESCO-IOC/IAEA, WHO, IOC-UNESCO HAB and WoRMS references are readable and scrollable |
| Application literature | Open SOURCES and review application bibliography | Peer-reviewed reviews, publication details, DOI/PMC links and strain/condition caveats are readable |
| Responsible field ethics | Read SOURCES guidance | Permission, protected-habitat, decontamination, non-release and harmful-bloom precautions are visible |

- BLACKWATER debrief closure: after rescuing all four researchers, open the dossier and complete all three evidence questions; confirm the final-debrief action remains unavailable until 3/3, file it once, return to missions and verify the campaign chapter is marked closed. Confirm the text does not claim the evidence proves Dr. Kade authorised the relay shutdown.

- BLACKWATER shared rescue controller: confirm only one owner performs the prompt raycast and E-key check; disable the current HUD-owner component during Play Mode and verify another active researcher takes over without losing rescue progress. Aim at each researcher, verify occlusion and interaction distance, and confirm one rescue per unique researcher after evidence transmission.

## Regression notes

- The scanner is an observation tool, not a collection tool.
- The meter is a readout tool, not a collection tool.
- The field journal and microscope analysis reset at the beginning of a new field survey.
- Research progression requires at least three secured samples, three reviewed samples and three distinct habitat labels.
- Blackwater story evidence is fictional narrative, separate from real scientific data.
- Do not mark a test as passed based only on source inspection. Run it in Unity Play Mode.

- Character selection currently stores the selected researcher and displays their role. Portrait assets, 3D avatar swapping, and character-specific animation are not yet implemented; do not mark those tests as passed until connected and verified in Unity.

- The avatar-slot test is conditional on real character models being assigned. A successful name selection alone does not prove the correct 3D avatar, portrait, rig or animation is present.

- Story dossier personnel check: confirm the unlocked dossier identifies Dr. Liyana, Dr. Hafiz, Dr. Mei Lin, Dr. Arman and Dr. Viktor Kade with their narrative roles, and shows live rescue progress plus the debrief only after all four researchers are assisted.

- Evidence terminal investigation: confirm the three clue tabs can each be opened and marked reviewed; the recovery action remains unavailable until all three are reviewed; after recovery, transmission to GREEN LAB is available; transmitted state displays completion. Check narrow-window scrolling and button layout.

- Missing researcher interaction: after evidence transmission, aim at an NPC with `BlackwaterRescueScientist` and press E; verify the rescue message and count update once. Confirm the shared HUD shows one `0/4` progress display (not four overlapping copies), advances through `4/4`, and announces mission completion. Start a fresh Play Mode session and confirm progress resets to `0/4`. Before evidence transmission, verify interaction is locked and the NPC is not counted. Check duplicate E presses do not increment the same researcher twice. Attach the component to a test NPC with a collider before running this case.
- GREEN LAB rescue debrief: after field-log transmission, verify mission objectives show the correct rescue count; before 4/4 they direct the player to the lower-access holding bay, and at 4/4 they direct the player back to GREEN LAB for the debrief. Reopen the dossier and confirm the completed debrief discusses investigating the relay shutdown without presenting unverified accusations as established fact.
- Generated rescue bay: build a fresh Sarawak scene or run the Blackwater mission upgrade; confirm the lower-access holding bay contains four researcher capsule proxies with colliders and `BlackwaterRescueScientist` components. Verify each name/role prompt, evidence-transmission lock, one-time rescue count and no duplicate count. Confirm the proxies are visibly temporary blockout geometry and do not mark character art as complete.

- Witness debrief regression: complete all four rescues and reopen the GREEN LAB story dossier. Verify four separate statements appear (Liyana, Hafiz, Mei Lin and Arman), followed by the four evidence-comparison tasks. Confirm each statement is framed as testimony or a recorded observation, the relay audit is not treated as proof of who ordered the shutdown, and Dr. Viktor Kade is not declared guilty without corroboration. Before 4/4, verify the witness statements remain locked and only the rescue objective/count is shown.
- Dossier integrity: confirm the SCIENCE VS FICTION heading renders without malformed text, the rescue progress remains 0/4 through 4/4, and no stale text claims the implemented rescue gameplay is future content.

- Interactive evidence review: after 4/4 rescues, open the dossier and select OPEN EVIDENCE REVIEW. Confirm the three tabs cover the culture report, relay audit and lower-level message. For each question, choose an unsupported conclusion and verify corrective feedback without progress; then choose the supported conclusion and verify progress advances exactly once. Confirm 3/3 displays the unresolved-authorisation conclusion, BACK TO STORY DOSSIER returns correctly, and reopening the review retains completion while the GREEN LAB station remains active. Verify the review cannot be opened before all four rescues and check layout at 1280×720 and 1920×1080.

- Field 4x4 vehicle: build or regenerate SarawakFieldScene and verify one vehicle appears beside the research outpost. Approach and press G; confirm first-person movement stops and the third-person follow camera switches behind the vehicle. Move the mouse to orbit the camera independently of steering and verify pitch limits. Test W/S acceleration and reverse, A/D steering, SPACE braking, and G exit. Confirm the YOU map marker follows the moving vehicle and changes to YOU / 4x4 while occupied. On exit, confirm it follows the player again. Verify the player is placed beside the vehicle, first-person camera/control return, scanner F pulse still works on foot, and vehicle collision/terrain contact remain stable on slopes and near camp structures. Test both configured input backends where available and check the on-screen prompts at 1280×720 and 1920×1080.

- Sarawak world map: verify the compact map appears during active exploration and is hidden while paused. Press M to expand and M again to close. Confirm the player marker follows X/Z movement and landmarks are positioned as FIELD OUTPOST (0, 35), GREEN LAB (92, -105) and BLACKWATER (-145, 170). Check no overlap with the field HUD, vehicle prompt or journal at 1280×720 and 1920×1080; confirm the schematic is labelled as navigation aid rather than a GPS route.

- Sarawak day/night and ambience: regenerate the field scene or use `Microalgae Hunter/Environment/Add Day-Night Cycle to Current Scene` on an existing scene. Confirm the clock advances at the configured 20-minute full-day rate, sunlight and ambient brightness transition through dawn/day/dusk/night, and the HUD shows the correct clock and phase. Press T to switch clear/tropical mist and confirm fog density/colour respond without affecting the M world map, G vehicle entry or F scanner pulse. Check lighting readability in the forest, riverbank, GREEN LAB and BLACKWATER interiors/exteriors; pause and resume to verify the clock stops while paused. Inspect fog and exposure at 1280×720 and 1920×1080.

- Sarawak wildlife observation: build a fresh Sarawak field scene or use `Microalgae Hunter/Environment/Add Sarawak Wildlife to Current Scene` on an existing terrain scene. Confirm two proboscis monkey groups (`Nasalis larvatus`), two rhinoceros hornbills (`Buceros rhinoceros`) and two Asian water monitors (`Varanus salvator`) appear in the forest clearings. Verify each moves only within its local roaming radius, pauses naturally, stays on sampled terrain height and never attacks/chases the player. Approach on foot and in the 4x4 to confirm the observation prompt shows common name, scientific name, habitat note and `OBSERVE ONLY`; verify it disappears beyond observation range and is hidden while paused. Check that wildlife has no active colliders, does not block the player/vehicle, and does not obstruct river, sample clearings, buildings or field trails. Inspect scale and visibility at 1280×720 and 1920×1080.

- Wildlife journal recording: approach each animal within observation range and press V once. Confirm the HUD reports a logged sighting and J opens the SARAWAK FIELD JOURNAL with a dedicated WILDLIFE OBSERVATIONS section containing the common/scientific name, habitat note and no-specimen-collected statement. Press V again near the same animal and confirm no duplicate is added. Repeat while driving the 4x4; verify the main camera position is used. Confirm a fresh scene/session resets the wildlife observation list and that water-quality observations and collected sample entries remain intact.

- Field Coordinator Nara and contracts: build a new Sarawak scene or use `Microalgae Hunter/Gameplay/Add Field Coordinator And Contracts` on an existing terrain scene. Locate Nara at the outpost, aim at the NPC and press E. Confirm the two optional contracts and controls appear. Press 7 to accept Living River Survey, record three distinct wildlife sightings using V, return and press C; verify +30 credits and no repeat claim. Press 8 to accept Microalgae Baseline, collect three samples, return and press C; verify +25 credits. Accept both contracts and verify progress can advance concurrently. Confirm 1/2 equipment selection remains unaffected, 7/8 only accept contracts while the coordinator panel is open, E closes the panel, and the NPC collider does not obstruct the player. Verify contract progress, claims and credits reset on a fresh runtime session; inspect panel legibility at 1280×720 and 1920×1080.

- Nara responsive dialogue and attention: open the coordinator panel before accepting contracts and confirm the welcome briefing. Accept only the wildlife contract, then only the sample contract in a fresh session; verify each briefing names the active task and controls. Accept both and confirm the combined briefing. Complete each objective separately and verify the relevant completion/unclaimed-reward line; claim rewards and verify the completed/claimed line. Record field progress before accepting a contract and confirm existing records count. Move around Nara while keeping her in view and verify her head turns gently toward the player without jittering, excessive rotation or affecting the interaction raycast. Confirm pausing stops visible gameplay updates and test panel readability at 1280×720 and 1920×1080.

- River research skiff and jetty: build a fresh Sarawak field scene or run `Microalgae Hunter/Gameplay/Add River Research Boat And Jetty` on an existing terrain scene. Confirm the timber jetty, sign and skiff appear beside the river, the hull sits at the water surface, and the boarding prompt appears within range. Press G to board; verify first-person movement stops, the third-person camera follows the boat and mouse-look orbits independently. Test W/S forward/reverse and A/D steering at low and normal speed. Confirm the skiff remains inside the meandering river corridor, does not cut across the bank, and follows the changing terrain-derived water height. Check the M map marker follows the boat and reads YOU / SKIFF. Approach the jetty and press G; verify the player is placed on the fixed jetty platform, first-person camera/control return and the boat remains moored/controllable. While aboard, approach a field sample and confirm E opens the existing sample card; verify bottle/net collection, meter-only readings and scanner-only observations retain their existing rules. Approach wildlife and verify V logs an observation from the boat camera. Confirm G cannot disembark far from the jetty. Check no conflict with 4x4 entry, Nara interaction, pause menu or scanner F pulse. Test at 1280×720 and 1920×1080; run a 10-minute low-spec performance check. Do not mark any case passed without Unity Play Mode verification.

- Transport pause/resume regression: while seated in the 4x4 and separately while aboard the research skiff, press ESC and verify the normal pause menu opens, time stops and the cursor is released. Select RESUME EXPEDITION and confirm time resumes, cursor recaptures and vehicle input works without on-foot movement. Verify the player's on-foot HUD does not overlap the transport-specific prompt while driving. Confirm the menu can still be opened after opening/closing the Field Journal or a sample card.


- River transect stations: generate a fresh Sarawak scene or run the river research boat/jetty scene upgrade. Board the skiff and approach each of the four buoy stations. Confirm the prompt names Upper Canopy Reach, Forest Bend, Peatland Transition and Lower Estuary Reach and instructs V to log a transect. Press B once at each station and verify exactly one corresponding entry appears under RIVER TRANSECT OBSERVATIONS in the Field Journal (J). Press B again at the same station and confirm no duplicate. Confirm station records explicitly say no specimen was collected and do not present simulated habitat notes as real pH, salinity, turbidity or species identification. Verify V still logs wildlife observations, the player cannot activate boat transects while on foot, and station buoys do not obstruct the skiff. Check all four station placements against the visible waterway and inspect at 1280×720 and 1920×1080.

- Input separation regression: while aboard the skiff and near a transect buoy, press V and confirm only wildlife observation logic is eligible; press B and confirm only the transect record is added. Repeat near an animal and verify V logs wildlife while B does not create a transect unless the boat is within a station's range. Confirm the station prompt displays B.


- GREEN LAB river transect review: after recording zero, one and all four transect stations, open the microscope station and select TRANSECTS. Confirm the empty state points players to the skiff buoys; each recorded station appears once with its habitat note and no-specimen statement; the four reach descriptions are readable and distinguish habitat context from instrument/laboratory measurements. Confirm the panel explicitly says the observations are training data, does not claim pH/salinity/species/toxin results, scrolls on a 1280×720 display, and BACK TO LAB returns to the sample list. Check that opening CODEX, SOURCES, REPORT and MISSIONS remains functional after the footer is resized to six buttons.


- Optional river transect objective: open GREEN LAB MISSIONS before recording stations and verify 0/4; record each of the four distinct buoy stations and reopen MISSIONS to confirm progress advances to 4/4 exactly once per station. Verify the objective is marked OPTIONAL until all four are recorded, then COMPLETE; confirm the three core objectives and BLACKWATER story unlock are unchanged and transects are not required to unlock the story. Start a fresh runtime session and confirm the transect count resets with the Field Journal. Check scrolling and readability at 1280×720 and 1920×1080.


- Consolidated GREEN LAB Field Report: test with no records, samples only, transects only, wildlife only and all three record categories. Confirm the summary counts update, every sample retains its ID/equipment/method/quality note/readings, each transect and wildlife entry appears once, and the report remains readable and scrollable at 1280×720 and 1920×1080. Confirm an empty specimen list does not hide transect or wildlife observations. Verify training-data disclaimers distinguish simulated sample readings, visual transect notes and wildlife sightings; no real Sarawak measurements, water chemistry, species identification or toxin status are implied.


- GREEN LAB consolidated report extension: test no observations, meter-only, scanner-only, mixed meter/scanner, and all report categories. Confirm water-quality and scanner counts classify entries by their record prefixes; observations appear separately from specimens, transects and wildlife; empty sections show useful instructions; and the report clearly labels simulated values and screening-only results. Confirm scroll behaviour at 1280×720 and 1920×1080.


- Wildlife prompt performance and formatting: enter Play Mode with the generated Sarawak wildlife groups. Confirm each nearby card displays the common name, scientific name, habitat note and V instruction on separate readable lines. Walk around the animal and verify the prompt follows the player/vehicle observation distance without flicker; board the 4x4 and skiff where supported and confirm observer tracking remains correct. Use the Profiler to compare scene-search activity with multiple wildlife agents present; confirm the prompt path does not call GameObject.Find or FindFirstObjectByType on every OnGUI frame. Press V and verify one journal record per animal. Check 1280×720 and 1920×1080; do not mark performance as passed without an actual low-spec Play Mode run.
- Wildlife observation range consistency: approach an animal on foot and verify V logs only within the configured observation distance. Repeat while driving the 4x4 with its third-person camera offset; confirm the prompt and V logging use the vehicle position, so an animal shown as in range can be recorded. Confirm an animal beyond range cannot be logged even if the camera angle points toward it. Check the skiff separately and record any difference; do not assume the 4x4-specific adjustment covers the skiff.

- Wildlife observer consistency across transports: approach a wildlife agent on foot, aboard the research skiff and in the field 4x4. In each mode confirm the visible proximity card and V-key journal acceptance use the same observer position: player transform on foot, skiff transform while aboard, and 4x4 transform while occupied. At the range boundary, verify a displayed prompt can be logged and an animal outside range cannot be logged even when the camera is offset. While aboard the skiff, confirm the card is projected by the active player camera, remains legible and does not flicker as the boat moves; confirm V creates one record per animal. Repeat with both input backends where available. Source changes alone do not count as a passed runtime test.

- River transect station range and performance: with all four stations active, board the research skiff and approach each buoy. Confirm the B prompt appears when the skiff hull is within the configured interaction distance, even though the third-person camera is offset; press B and verify exactly one station record is added. Move beyond range and confirm the prompt disappears and B does not record. Confirm stations do not activate on foot or from the 4x4. Use the Unity Profiler or source inspection to verify station scene lookups occur once at startup rather than on every Update/OnGUI frame. Test 1280×720 and 1920×1080, paused state, both input backends where available, and all four unique station IDs. Do not mark as passed without Play Mode testing.


- Field-map lookup/performance regression: confirm the map resolves the field 4x4 and research skiff once at startup, with no `FindFirstObjectByType` calls in `OnGUI`. Walk on foot, board the skiff, disembark, enter the 4x4 and exit; verify the YOU marker follows the active observer and labels each occupied transport correctly. Confirm missing optional transport objects do not prevent the on-foot map from drawing. Profile a scene with the map visible to ensure repeated GUI draws do not trigger scene-wide lookups. Test compact/expanded map at 1280×720 and 1920×1080; source inspection is not a substitute for Play Mode validation.


- Environment clock/HUD regression: set the full-day duration to its minimum and test a runtime value below 60 seconds; confirm the clock remains finite and advances without jumping to invalid values. Test starting-hour values at and beyond the 0–24 boundary and confirm wrapping. Pause/resume and verify the clock stops while paused. Toggle T repeatedly and confirm clear/mist fog and HUD state remain synchronised. Use the Profiler or source inspection to confirm clock and hint GUI styles are cached rather than recreated on each OnGUI event. Check HUD readability at 1280×720 and 1920×1080; source inspection alone does not pass visual/runtime tests.


- First-person controller health-reference regression: inspect that `PlayerHealth` is looked up once during `Awake`, then reused by the per-frame incapacitation check and recovery action. Test with and without a `PlayerHealth` component; movement should continue normally when absent, while a dead player remains unable to move and recovery restores health when present. Verify no null-reference errors after scene reload/disable and test both input backends. Do not count source inspection as a Play Mode pass.


- First-person menu/HUD GUI allocation regression: verify menu heading, body and gameplay-help styles are initialised once and reused across repeated `OnGUI` events. Confirm title menu, character selection, controls panel and in-game help render correctly at 1280×720 and 1920×1080. Check style readability after the UI theme is applied and after a screen-resolution change; if the help font size does not adapt, refresh the cached style on resolution change. Use the Unity Profiler to compare GUI allocations during repeated menu/HUD draws. Source inspection is not a visual or profiler pass.


- Field Journal and sample HUD GUI allocation regression: verify the field-log panel/message, habitat clue guide, journal heading/body and fallback interaction/info-card styles are initialised once and reused during repeated `OnGUI` events. Confirm the cache refreshes when the GUI skin or screen dimensions change; inspect 1280×720 and 1920×1080 layouts, including a live resolution change while the journal or fallback card is open. Test both assigned scene UI references and fallback IMGUI paths, check journal scrolling and sample-card buttons, and use the Unity Profiler to compare GUI allocations. Source inspection is not a compile, visual or profiler pass.

- Field HUD progress allocation check: confirm the displayed secured-sample objective count tracks `collectedCount` correctly after each collection and no longer calls `GetCollectedSampleRecords()` merely to read the array length during `OnGUI`. Verify journal/report snapshot methods still return the complete collected records.


- Transport prompt/pause regression: approach the 4x4 and skiff from outside and inside their configured interaction ranges; confirm entry/boarding prompts appear and disappear at the correct boundaries and remain hidden while paused. Verify the 4x4 cannot enter, exit or accept driving input at `Time.timeScale == 0`; resume and confirm G works normally. Confirm prompt state follows the player after walking away and is cleared on boarding. Check skiff boarding, dock-only disembark and occupied HUD, plus pause/resume while aboard each transport. Use Profiler/source inspection to confirm GUI drawing reads cached entry/boarding and skiff dock-range hint booleans rather than recomputing distance each `OnGUI` event. Do not mark runtime cases passed without Unity Play Mode.


- BLACKWATER door/equipment HUD regression: approach the security door with and without research clearance; verify the same prompt, status feedback and E interaction still work. Confirm the door uses the current MainCamera after scene startup and safely handles a temporarily missing camera. Resize the Game view and change GUI skin to verify cached door and equipment styles refresh; test multiple resolutions. Cycle all four research tools with number keys and Q, confirm active tool labels and crosshair remain correct, and inspect Profiler allocations during repeated GUI draws. Runtime and visual checks require Unity Play Mode.


- GREEN LAB microscope GUI cache regression: open and close the station prompt, then inspect every panel (samples, slide review, codex, sampling protocol, sources, field report, missions, transects, story dossier and post-rescue evidence review). Confirm navigation, scroll positions, text colours, button states and research progression are unchanged. Resize the Game view and change the active GUI skin; verify the cached styles refresh and text remains readable. Repeated GUI events should not construct new GUIStyle objects outside the cache initializer. Check Profiler allocations and test at low and high resolutions in Unity Play Mode.


- Field sample interaction regression: place multiple samples within overlapping interaction ranges and approach each one in turn. Only the nearest eligible sample should show its prompt; verify the previous sample prompt disappears immediately when the nearest target changes. Test overlapping and non-overlapping ranges, collection/removal/disable of a sample, scene start with several samples, and camera/player transform changes. While paused by another panel, sample prompts and collection input should remain inactive; the open sample card must still close with E. Verify bottle/net collection, water-meter observation-only logging and scanner observation-only logging remain distinct. Use Profiler to confirm the nearest-sample list scan runs once per frame rather than once per sample component.


- Bio-scanner/vitality regression: equip each tool and verify only the scanner activates a pulse; test left click, F and Enter, cooldown timing, pause lockout, camera-centred raycast, sample preliminary observation and non-lethal enemy disruption. Confirm no firearm damage is introduced. Test a missing camera at startup followed by camera availability, and a camera replacement during a scene. For PlayerHealth, test full/partial/low health, damage flash, incapacitation, recovery, maxHealth edge values and Game view resizing/GUI skin refresh. Verify the cached incapacitation style does not allocate repeatedly during the death screen and the health bar remains within its background bounds. Unity Play Mode and Profiler required.


- First-person menu/HUD style refresh regression: inspect the title menu, researcher selection, controls page and in-game help at 1280×720 and 1920×1080. Change Game view dimensions while the menu is open and confirm heading/body/help styles rebuild with readable sizing; change the active GUI skin and confirm the cached styles adopt it. Repeated OnGUI events at an unchanged skin/resolution should reuse all three styles. Confirm menu navigation, selected character, pause/resume and transport HUD visibility remain unchanged. Use Unity Play Mode and Profiler; source inspection alone is not a runtime pass.


- Field transport proximity regression: verify the 4x4 entry prompt appears/disappears at the configured interaction radius, the skiff boarding prompt uses its configured radius, and the dock-only disembark hint respects the configured dock radius. Test just inside, exactly at and just outside each boundary, while paused/resumed, and verify G interactions are unchanged. Confirm source uses squared-distance comparisons and use Unity Play Mode/Profiler for runtime validation; do not mark runtime cases passed from source inspection alone.


- BLACKWATER evidence-terminal cache regression: open the terminal repeatedly and confirm the main camera is cached rather than resolved through `Camera.main` on every Update/OnGUI event. Verify the prompt, title, body and clue styles are reused at a stable GUI skin/resolution, then refreshed after changing the skin or Game view dimensions. Review all three clue tabs, confirm recovery remains disabled until all are reviewed, recover the field log, transmit it to GREEN LAB and close the panel. Confirm time scale and cursor state restore correctly on E-close and object disable. Test 1280×720 and 1920×1080 and use the Profiler; source inspection is not a Unity runtime or visual pass.


- BLACKWATER door animation regression: unlock the door with all GREEN LAB prerequisites complete and confirm it moves to the same raised target, stops within the original 0.02-unit tolerance and does not oscillate. Confirm locked-door feedback, E interaction, camera targeting and pause behaviour remain unchanged. Source inspection confirms the threshold uses squared magnitude; verify the animation in Unity Play Mode before marking it passed.


- BLACKWATER four-researcher rescue regression: after transmitting the field log, approach each holding-bay proxy and confirm the centre-screen prompt appears only within that researcher's configured interaction radius and is blocked by intervening colliders. Press E once per researcher and verify the shared counter advances exactly once per unique name to 4/4; repeat E and confirm no duplicate rescue or counter increase. Before transmission, verify E displays the locked message and does not mark anyone rescued. Confirm the HUD is drawn once, the shared camera cache safely retries if no MainCamera exists at startup, and a new runtime session resets progress. Test 1280×720 and 1920×1080; verify camera replacement and Play Mode behaviour in Unity rather than treating source inspection as a pass.


- GREEN LAB / BLACKWATER campaign continuity regression: complete the three research prerequisites and verify the story dossier unlocks; open the facility door; review all three terminal clues, recover and transmit the field log; verify the holding-bay rescues remain locked before transmission; assist all four unique researchers and return to GREEN LAB. Confirm the dossier shows the four witness debriefs and enables the post-rescue evidence review only at 4/4. Complete all three evidence questions and verify the completion count reaches 3/3 without presenting the unresolved authorisation chain as proven. Also test the microscope prompt and E interaction after camera creation/replacement and after disabling/re-enabling the station. Unity Play Mode and scene-transition validation required.


- Field-coordinator regression: verify Nara's E prompt and interaction still work when the MainCamera is created after the coordinator, and after camera replacement/re-enable. Open the contracts panel, accept either/both assignments, verify existing wildlife/sample progress counts, claim each reward once, and confirm credits do not duplicate on repeated C presses. Check title/body/contract heading styles are reused at stable skin/resolution and rebuilt after resolution or skin changes. Confirm E-close and object disable restore time scale and cursor state. Validate in Unity Play Mode at 1280×720 and 1920×1080; source inspection is not a runtime/visual pass.


- Wildlife late-reference regression: start a scene with wildlife before the player/MainCamera and verify agents recover their references after those objects spawn; repeat with vehicle, skiff and terrain created later. Confirm missing-reference retries are throttled rather than run every OnGUI event. Check the field prompt and V-key journal logging just inside, exactly at and just outside observationDistance, on foot, in the 4x4 and aboard the skiff. Confirm each animal logs only once and no specimen is collected. Verify roaming/terrain height remains stable and use Unity Play Mode/Profiler; source checks are not runtime validation.


- Research skiff late-terrain regression: start the skiff before the Terrain exists, board it, and confirm it remains controllable at its current height instead of freezing. Create/enable the Terrain and confirm the controller reacquires it within the retry interval and follows sampled terrain height plus water offset. Check river corridor limits at the centre and both banks, including waypoint segment boundaries. Confirm G only disembarks within the configured dock radius, and test normal terrain-present startup. Use Play Mode to inspect waterline jitter, Rigidbody interpolation and collisions; source checks do not establish runtime behavior.


- Field-kit material lifecycle regression: force the fallback kit to generate, verify all four tools render with URP Lit, Standard or Unlit/Color as available, then destroy/reload the holder repeatedly and inspect the Memory Profiler for stale generated materials. Simulate a missing shader in a controlled test and confirm a clear error is logged without a null-shader Material construction exception. Confirm tool switching, scanner pulse, and material appearance remain correct in Play Mode.

- Sarawak environment HUD regression: enter the field scene and verify the clock renders on the first line and DAY/NIGHT plus CLEAR/TROPICAL MIST on the second line, with no visible literal `\\n` text. Toggle weather with T and confirm the HUD updates; advance through day/night and check the clock and lighting remain synchronized. Inspect at 1280×720 and 1920×1080. Unity visual/Play Mode validation required.

- Environment material rebuild regression: run the river, forest/trail, bridge, wildlife and relevant gameplay-upgrade commands twice. Confirm each generated renderer still references a valid `.mat` asset, existing scene/prefab material references do not become Missing, material colours/shaders remain correct, and the Project window does not gain duplicate material assets. Confirm existing scene objects outside the selected upgrade remain unchanged. This must be verified in Unity Editor; source inspection alone is not a pass.

- Terrain asset rebuild regression: build SarawakFieldScene when `SarawakTerrainData.asset` already exists and is referenced by another test scene. Confirm the builder updates the existing asset without changing its GUID, both scenes retain valid TerrainData references, terrain height/size and river cut are correct, and no duplicate or Missing TerrainData asset appears. Repeat the build once more; verify the same result. Do not mark passed without Unity Editor validation.

- Vegetation repeat-generation regression: run the vegetation/forest upgrade twice in the same scene. Confirm exactly one `Borneo Tropical Vegetation (...)` root remains, generated plants do not double in density, river/camp/GREEN LAB/BLACKWATER/sample clearings remain open, and the forest trail is present only once. Confirm unrelated scene roots are not deleted. Validate visually in Unity Editor.

- Environment regeneration regression: invoke scene builder/upgrades repeatedly. Confirm one river mesh, one field outpost, one GREEN LAB, one directional sun and one instance per named area light. Confirm unrelated scene roots and gameplay state are preserved; inspect shadows, fog, lighting intensity and lab interactions in Unity.

- Procedural mesh lifecycle regression: rebuild the river and forest trail repeatedly. Confirm previous transient MeshFilter/MeshCollider meshes are released, asset-backed meshes remain intact, river and trail render correctly after replacement, and no missing mesh references appear. Compare Editor memory before and after repeated rebuilds.


- Field coordinator interaction-query regression: with the coordinator collider visible and occluded, move the centre reticle into and out of the configured interaction distance. Confirm the prompt is evaluated once per Update and remains consistent with E interaction; verify no prompt while paused, while another contracts panel owns the interaction, or after the coordinator is disabled. Test camera absent at startup then created/replaced, child colliders resolving through `GetComponentInParent`, and multiple IMGUI events per frame. Confirm the panel still opens/closes, contract acceptance and one-time rewards remain unchanged. Use Unity Play Mode and Profiler; source inspection is not a runtime or visual pass.


- BLACKWATER door/terminal prompt regression: confirm prompts only appear when the centre ray hits the correct object within four metres; E opens the door only after all three research prerequisites and opens the terminal only after the door is open. Check locked/accepted/transmitted messages, pause behaviour, occlusion, child colliders, camera absent/replaced, and that multiple IMGUI events do not cause repeated physics queries. Confirm disabling the terminal while its panel is open restores prior time scale and cursor state.
- Sample HUD distance regression: verify fallback E prompt agrees with the nearest-sample selection and configured interaction range; verify habitat guide nearest target and 6/18/40-metre text bands at their boundaries. Compare against a reference build and use Profiler to confirm distance calculations no longer call `Vector3.Distance` in these HUD paths.


- First-person reference recovery regression: start the player before the MainCamera and/or transport controllers exist, then create them and confirm look input and occupied-transport detection recover within the retry interval. Disable or destroy the active camera and replace it; verify the controller reacquires an active MainCamera. Confirm normal mouse look, WASD, sprint, jump, rescue, 4x4/skiff boarding and disembarking remain functional. Profile to ensure scene searches are throttled rather than performed every frame.


- Field coordinator camera recovery regression: create the coordinator before MainCamera, then create the camera and verify head attention and the centre-ray interaction prompt recover without repeated per-frame lookups. Destroy or deactivate the cached camera and create a replacement; verify reacquisition within the two-second retry interval. Confirm pause, panel ownership, prompt range and contract/reward progression remain unchanged.


- Environment HUD layout regression: inspect the world clock and weather hint at 16:9, 16:10, 4:3 and narrow Game view sizes. Change the active GUISkin and resolution while running; verify text remains legible, styles refresh once after each change and are reused on steady-state frames. Confirm time, day/night, weather toggle and fog transitions remain unchanged.


- Wildlife field-guide HUD regression: approach and leave several animals at the configured observation range; verify species labels, notes, V-key logging and respectful-distance wording remain correct. Check animals behind the camera, near screen edges, and during pause/resume. Confirm each agent computes its projected prompt once per Update, OnGUI only draws cached state, and no stale prompt remains after leaving range or pausing. Test late MainCamera creation/replacement and terrain/vehicle/skiff references; profile scenes with many wildlife agents.

### Vehicle reference recovery
- [ ] Start a scene before `Sarawak Field Player` exists; confirm the 4x4 and research skiff recover the player reference after it spawns.
- [ ] Confirm missing-player lookup is retried at roughly two-second intervals, not every frame.
- [ ] Verify 4x4 entry/exit, WASD steering, braking and camera look.
- [ ] Verify skiff boarding, river-corridor constraint, camera look and dock-only disembark.
- [ ] Repeat after respawn or scene reload and check for stale player references.

### Field sample camera recovery and GREEN LAB prompt
- [ ] Start before the player camera exists; confirm field samples recover the main camera after it becomes active.
- [ ] Confirm missing/inactive camera lookup is throttled to approximately two-second intervals.
- [ ] Verify nearest-sample prompt, bottle/net collection, scanner observation and water-meter readout.
- [ ] Verify journal records and sample collection progression remain intact.
- [ ] Approach GREEN LAB microscope; confirm prompt appears only while the center ray hits the station within 4 metres.
- [ ] Press E and confirm microscope opens; move aim away and confirm prompt disappears without duplicate raycasts from GUI rendering.
- [ ] Verify pause, close, cursor restoration and analysis progression.


- BLACKWATER terminal compile/HUD regression: compile the project and confirm the recovered field-log scroll view renders using the cached body style without missing-identifier errors. Open/close the panel, resize the Game view and change GUISkin; verify text layout, scrolling, clue review and recover/transmit progression remain correct.
- BLACKWATER rescue prompt allocation regression: with several rescue NPCs active, confirm only the shared HUD owner performs one centre-raycast per Update and `OnGUI` only draws the cached prompt. Verify occlusion, per-target interaction range, evidence-transmission lock, pause, rescue completion, camera startup/replacement and multiple IMGUI events. Validate with Unity Play Mode and Profiler; source inspection is not a runtime pass.


- Door and microscope camera recovery regression: create each interaction component before the player MainCamera, then spawn/enable the camera and confirm prompts and E interactions recover within the two-second retry interval. Disable/destroy the cached camera and replace it; verify the active replacement is reacquired, retries are throttled, and no stale-camera exceptions occur. Confirm door clearance, terminal access, microscope panels, pause/cursor restoration and scene disable/re-enable remain correct. Validate in Unity Play Mode; source inspection is not a runtime pass.
