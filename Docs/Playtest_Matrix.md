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
