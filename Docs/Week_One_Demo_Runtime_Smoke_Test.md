# Week-One Demo Runtime Smoke Test

Run this checklist in the Unity Editor after importing the latest branch and running **Microalgae Hunter > Build > Build Complete Playable Demo**. These are runtime checks; source edits alone do not prove that a scene works.

## A. Project and launch
- [ ] Unity finishes importing and compiling with no red Console errors.
- [ ] Main Menu scene opens and displays ENTER FIELD, NEW EXPEDITION, CHOOSE RESEARCHER and HOW TO PLAY.
- [ ] HOW TO PLAY lists the actual PC controls and explains that the bio-scanner pulse is non-lethal.
- [ ] ENTER FIELD loads SarawakFieldScene; player spawns above walkable ground and the camera follows the player.


## Scene-scoped preflight regression

- [ ] Keep MainMenu active and run `Microalgae Hunter > Build > Validate Playable Demo Setup`; confirm field-object checks are performed against SarawakFieldScene only.
- [ ] Temporarily add a test Terrain, player-named object or sample component to a separate additive scene; confirm it does not satisfy missing field-scene requirements.
- [ ] Confirm inactive child components inside SarawakFieldScene are still included in structural checks.
- [ ] Confirm temporary additive field-scene validation closes only the scene it opened and leaves MainMenu active.

## B. Movement and recovery
- [ ] WASD movement, mouse look, Space jump and Shift sprint work.
- [ ] Escape pauses and resumes without leaving timeScale at zero.
- [ ] R returns the player to safe ground after a fall; recovery does not place the player inside terrain or water.
- [ ] Player can approach the coordinator, samples, transect points and GREEN LAB entrance without being blocked by invisible colliders.

## C. Field research loop
- [ ] Bottle and plankton net collect samples; scanner only records a screening observation; water-quality meter only records a reading.
- [ ] Collect three distinct field samples and verify they appear in Field Journal.
- [ ] Repeat scanner/meter observations and verify identical records are not duplicated.
- [ ] Wildlife observations remain optional and do not block the core sample objective.

## D. GREEN LAB progression
- [ ] Enter GREEN LAB and open the microscope station.
- [ ] Analyse the available secured samples and confirm the journal/sample records are readable.
- [ ] Incomplete evidence submissions show a clear reason and do not falsely mark a report complete.
- [ ] Complete the first required lab interaction and confirm the next objective updates.

## E. BLACKWATER threat conduct
- [ ] Bio-scanner pulse briefly disrupts a threat and does not behave like a firearm.
- [ ] A HumanSecurity threat shows PRESS E TO CAPTURE while disrupted and nearby; pressing E disables its colliders and logs a capture.
- [ ] A SecurityDrone threat shows PRESS E TO DISABLE while disrupted and nearby.
- [ ] Human-security NPCs and scientists are not destroyed as a required objective; scientist rescue interactions remain available.
- [ ] Confirm the correct Threat Type is assigned to each scene threat in the Inspector.

## F. Build and handoff
- [ ] Build a Windows 64-bit player from the validated scenes.
- [ ] Launch the executable outside the Unity Editor and repeat menu, movement, sampling and lab smoke tests.
- [ ] Record any remaining visual placeholders, missing assets, warnings and known issues before sharing the demo.

## Test record

- Unity version: 6000.6.8f1 (confirm installed editor version)
- Test date:
- Platform:
- Console errors:
- Blockers / notes:

**Release gate:** Do not call the demo playable or distribute it until sections A–F have been run on the target PC. The repository source and this checklist do not replace Play Mode or standalone-build testing.

- [ ] Generated BLACKWATER scene contains `BLACKWATER Security Officer - CAPTURE` and `BLACKWATER Patrol Drone - DISABLE` with the expected threat types.
- [ ] The security door gates entry until research prerequisites are complete; do not encounter the threats before the facility is accessible.

## Discovery / battle-feel feedback
- [ ] Bio-scanner HUD shows READY, then a visible recharge countdown after a pulse.
- [ ] Nearby threat shows its name and integrity bar without covering the crosshair or objective HUD.
- [ ] Threat status tells the player when to use the scanner and when E can capture/disable.
- [ ] The collection loop feels like discovering and cataloguing real specimens; no microalgae or wildlife are turned into combat pets.
- [ ] Test HUD at the intended PC resolution and a smaller window size for clipping/overlap.

## BLACKWATER structural preflight
- [ ] Run `Microalgae Hunter > Build > Validate Playable Demo Setup` while SarawakFieldScene is open.
- [ ] Confirm the preflight finds the security door, at least one human-security target, one security drone and the equipment-holder scanner controller.
- [ ] In Play Mode, test scanner line-of-sight, disruption duration, approach distance and E capture/disable for each threat type.
- [ ] Confirm the threat HUD integrity bar matches each configured resilience value and the status text changes from ACTIVE to DISRUPTED / INCAPACITATED.

## Species Discovery Codex
- [ ] Press K to open the Microalgae Discovery Codex and K/Esc to close it.
- [ ] Confirm cursor unlocks while open and returns to its previous state on close.
- [ ] Confirm Chlorella vulgaris reference is available initially.
- [ ] Review microscope slides and verify later profiles unlock at the stated milestones.
- [ ] Scroll each profile and open its scientific reference link.
- [ ] Confirm UI clearly says reference unlocks do not identify collected specimens.
- [ ] Check layout at intended PC resolution and smaller window sizes.

## BLACKWATER encounter checks
- [ ] A human guard or drone does not pursue or damage the player through solid walls/closed cover.
- [ ] Moving into clear sight allows the threat to detect and approach the player.
- [ ] Bio-scanner pulse visibly disrupts the threat and provides enough time to approach.
- [ ] Pressing E during the disruption window captures a human guard or disables a drone.
- [ ] Resolved threats stop moving and attacking; no lethal kill is required.
- [ ] Check that a threat can still be approached around obstacles; direct movement is not full NavMesh pathfinding.

## GREEN LAB archive and Codex progression
- [ ] Collect more samples than fit in the visible archive and scroll to both oldest and newest records.
- [ ] Confirm every secured sample is listed and clearly marked READY FOR REVIEW or SLIDE REVIEWED.
- [ ] Complete a slide review and confirm the Codex profile milestone unlock is saved without opening the Codex.
- [ ] Start a new expedition and confirm permanently earned Codex references remain unlocked while campaign progress resets as designed.
- [ ] Test at the target PC resolution and a smaller window size.

## BLACKWATER final director encounter
- [ ] Confirm the director prompt remains locked until the field log is transmitted, all four researchers are rescued and three-habitat lab research prerequisites are complete.
- [ ] Open the director review and check that three evidence questions appear in order.
- [ ] Select an unsupported conclusion; confirm the player can retry without losing progress or being locked out.
- [ ] Complete all three supported conclusions and confirm the non-lethal custody order becomes available.
- [ ] Secure the director and confirm the case file records a non-lethal resolution.
- [ ] Close/reopen the case file and relaunch the game to verify saved resolution.
- [ ] Start a New Expedition and confirm the director resolution resets with campaign progress.
- [ ] Verify the director blockout proxy is positioned on the facility floor, is reachable and does not overlap the door, tanks or player spawn.
- [ ] Verify ESC/E close restores the prior time scale and cursor state.


## BLACKWATER threat search and obstacle response

- [ ] In clear sight, confirm the threat approaches and rotates toward the player smoothly.
- [ ] Move behind a solid obstacle; confirm the threat does not attack through cover.
- [ ] Break line of sight and move around a nearby obstacle; confirm the threat searches toward the last known position for a short time, then stops.
- [ ] Confirm nearby obstacle steering does not push the threat through walls, into water, through the facility floor or into the player.
- [ ] Test narrow doors, corners, stairs, multiple obstacles and two threats in the same area. Record any cases where steering oscillates or becomes stuck.
- [ ] Re-run the structural preflight and confirm the BLACKWATER obstacle/search configuration check passes.


## BLACKWATER idle patrol

- [ ] Before the player enters detection range, confirm human security and the drone move within their own local patrol areas and pause between destinations.
- [ ] Confirm patrol movement stays inside the facility encounter space and does not drift into the river, walls, rescue bay or player spawn.
- [ ] Confirm patrol switches to pursuit when the player is visible, then to last-known-position search when sight is broken.
- [ ] Confirm patrol resumes after the search window expires and stops when the threat is disrupted, incapacitated or resolved.

## River-to-estuary route progression

- [ ] Run the demo preflight and confirm all four transect stations are found with distinct IDs, distinct names and non-empty habitat notes.
- [ ] Board the research skiff and visit Upper Canopy Reach, Forest Bend, Peatland Transition and Lower Estuary Reach.
- [ ] Press B at each stop and confirm the Field Journal records each station once.
- [ ] Confirm the Mission 02/River-to-Estuary objectives count the four records and wildlife observations remain optional.
- [ ] Check that the boat can approach and leave each station without becoming stuck on riverbanks, bridge geometry or vegetation.

## BLACKWATER obstacle-probe regression checks

- [ ] Confirm obstacle steering ignores the guard/drone's own colliders and the player capsule instead of treating either as a wall.
- [ ] Test a guard moving toward the player in open ground, around a single obstacle and through a doorway; watch for oscillation or repeated side-switching.
- [ ] Repeat with two threats nearby and with the player standing close to a wall. Confirm no actor is pushed through geometry.

## Live objective tracker checks

- [ ] Confirm the on-screen expedition checklist appears after player setup and F1 hides/shows it.
- [ ] Collect samples in three habitat contexts and verify the sample, habitat and slide-review counters update.
- [ ] Complete BLACKWATER evidence transmission and all researcher rescues; confirm the objective changes to GREEN LAB debrief.
- [ ] File the debrief; confirm the objective changes to the non-lethal Dr. Viktor Kade encounter.
- [ ] Secure the director; confirm the tracker displays expedition completion.
- [ ] Start New Expedition and verify campaign objectives reset while permanent Field Journal history remains available.
- [ ] Check 1280x720, 1920x1080 and a smaller window for clipping or obstruction of interaction prompts.


## End-to-end scene/build preflight

- [ ] Open SarawakFieldScene and run `Microalgae Hunter > Build > Validate Playable Demo Setup`.
- [ ] Confirm the Main Menu scene can be inspected and contains MicroalgaeHunterMenuController, an enabled MainCamera-tagged camera and an AudioListener.
- [ ] Confirm Build Settings order is MainMenu at enabled build index 0 and SarawakFieldScene at enabled build index 1.
- [ ] Confirm the preflight reports zero missing script components in both the Main Menu and field scene.
- [ ] Confirm the player hierarchy includes its first-person camera, CharacterController, field controller, recovery component, Codex, objective tracker and research-equipment holder.
- [ ] After structural checks pass, press Play and test ENTER FIELD; a passing preflight does not prove runtime scene loading or menu interaction.


## PC controls and tool-learning checks

- [ ] Open HOW TO PLAY from the title menu and confirm movement, tools, Field Journal, Codex and objective checklist shortcuts are readable.
- [ ] Open the in-field pause menu and confirm the same controls are explained consistently.
- [ ] Select Water Bottle and Plankton Net; verify they collect field samples when the player interacts correctly.
- [ ] Select Bio-Scanner; verify it records a screening observation on a sample and its pulse only disrupts BLACKWATER threats without damage.
- [ ] Select Water-Quality Meter; verify it records a reading and does not collect a specimen.
- [ ] Test J, K, F1, R, G, M, T and V shortcuts and the Coordinator Nara interaction/contract shortcuts.
- [ ] Check title and pause help panels at 1920x1080, 1280x720 and a smaller window for clipped text or controls hidden below the screen.


## Researcher rescue and coordinator clarity regression

- [ ] Approach Nara and confirm the prompt and contract panel consistently identify her as Nara.
- [ ] Accept the optional wildlife and core sample contracts; verify wildlife remains optional and the sample contract is clearly presented as the core field activity.
- [ ] After transmitting the BLACKWATER field log, assist each of the four researchers. E advances dialogue; ESC closes without recording a rescue; completing the final line records exactly one rescue.
- [ ] Confirm the rescue counter advances from 0/4 to 4/4 and remains correct after a scene reload/application restart.
- [ ] At 4/4, confirm the HUD says the rescue objective is complete and directs the player to the final review; it must not claim the entire campaign is complete before the director is secured.
- [ ] Test prompt, dialogue and rescue confirmation panels at 1920x1080, 1280x720 and a smaller window for clipping, overlap and readable text.


## Campaign objective tracker regression

- [ ] Before GREEN LAB prerequisites are complete, confirm F1 lists field samples, habitat records, reviewed slides and transect archive progress.
- [ ] After GREEN LAB clearance, confirm F1 displays BLACKWATER log review/transmission and a live researcher rescue counter as distinct steps.
- [ ] Before transmission, confirm the tracker instructs the player to review all three fragments, recover the log and transmit it.
- [ ] After transmission but before all rescues, confirm the field-log step is complete and the researcher count remains accurate.
- [ ] After 4/4 rescues, confirm the tracker directs the player to the GREEN LAB dossier, three post-rescue conclusions and final debrief.
- [ ] After debrief, confirm the tracker directs the player to Dr. Viktor Kade for final accountability review; after custody, confirm campaign completion text.
- [ ] Test F1 panel text and responsive height at 1920x1080, 1280x720 and smaller window sizes; check that it does not extend beyond screen bounds.


## Standalone Windows x64 release pipeline

- [ ] Run the structural demo validator and resolve all errors.
- [ ] Confirm MainMenu is enabled at Build Settings index 0 and SarawakFieldScene at index 1.
- [ ] Run Build Windows x64 Release; if Unity switches target, wait for reimport and rerun.
- [ ] Confirm Builds/Windows/MicroalgaeHunter.exe and its _Data folder are created, along with README.txt.
- [ ] Launch the EXE outside the Unity Editor; test title menu, ENTER FIELD, pause, controls, sampling and a complete mission loop.
- [ ] Test on a second Windows account or PC without Unity installed. Record Unity version, build version, test PC and any errors before distributing.


## Researcher save identity and rescue persistence

- [ ] Confirm the four rescue points have distinct IDs: bw_researcher_01 through bw_researcher_04.
- [ ] Rescue one researcher, close/reload the field scene, and confirm that researcher remains rescued.
- [ ] Change a researcher's display name in a test copy while retaining its stable ID; confirm the saved rescue state remains attached to the same researcher record.
- [ ] If testing a legacy save containing display-name IDs, confirm the ID migration retains the previous rescue state.
- [ ] Confirm cancelling dialogue with ESC does not mark a researcher as rescued.


## BLACKWATER director evidence-review save regression

- [ ] Answer the first director evidence question correctly, close the panel, reopen it and confirm the next question is shown.
- [ ] Correctly answer a question, quit and relaunch the application, then confirm the review resumes at the next unanswered record.
- [ ] Choose an unsupported answer and confirm it remains retryable without advancing or overwriting saved progress.
- [ ] Complete all three supported conclusions, issue the non-lethal custody order and confirm the case file remains available after relaunch.
- [ ] Start New Expedition and confirm both director custody and saved evidence-review progress reset to the beginning.


## GREEN LAB compact detail-panel layout regression

- [ ] Open the BLACKWATER story dossier and confirm the sample-count summary does not overlap its heading or scrollable text.
- [ ] Open post-rescue evidence review and confirm the three tabs, question, answer buttons and feedback are readable.
- [ ] Test all three evidence tabs at 1920x1080, 1280x720 and 800x480; confirm the final answer, feedback and debrief/back buttons remain inside the panel.
- [ ] Complete all three conclusions and confirm the short completion message does not overlap the debrief or back button.
- [ ] Check other GREEN LAB detail pages (missions, references, protocol, transects and field report) for summary-text overlap.


## BLACKWATER evidence terminal and threat HUD responsive-layout regression

- [ ] Open the evidence terminal at 1920x1080, 1280x720, 800x480 and a narrow window; confirm panel bounds, title, three evidence tabs, clue description, scrollable field log and bottom action remain visible.
- [ ] Review each evidence fragment, close/reopen the terminal and confirm review progress remains saved.
- [ ] Recover the field log, reopen the terminal and confirm the action changes to TRANSMIT TO GREEN LAB; transmit and confirm the mission prompt updates.
- [ ] Change game-window resolution while a threat is nearby; confirm its name/integrity display and HUD text refresh to the new size.
- [ ] Test active, disrupted, incapacitated, capture and disable prompts at 1920x1080, 1280x720 and 800x480; ensure prompts stay inside the screen and remain readable.
- [ ] Confirm the responsive HUD does not overlap the objective tracker, scanner HUD or crosshair during normal play.
- [ ] Repeat the complete sequence in Unity Play Mode; source-level checks are not a substitute for runtime verification.


## BLACKWATER line-of-sight capture and scanner HUD regression

- [ ] Disrupt a human guard in open ground, approach and press E; confirm CAPTURE succeeds.
- [ ] Disrupt a drone in open ground, approach and press E; confirm DISABLE succeeds.
- [ ] Disrupt a threat, stand within capture distance but behind a solid wall/corner, and press E; confirm it is not resolved.
- [ ] While close behind cover, confirm the HUD instructs the player to clear the obstruction; move into clear view and confirm the correct action prompt appears.
- [ ] Confirm a threat cannot be captured/disabled from beyond capture distance even if the scanner disruption is active.
- [ ] Select the bio-scanner and test READY/RECHARGING text at 1920x1080, 1280x720 and 800x480; resize the game window and confirm the HUD remains inside the screen.
- [ ] Re-run all checks in Unity Play Mode; source inspection alone does not validate physics line-of-sight or actual HUD placement.


## BLACKWATER patrol leash and awareness-state regression

- [ ] Before detection, confirm the HUD reports PATROLLING rather than claiming the player is behind cover.
- [ ] Enter clear sight and confirm the threat switches to active pursuit.
- [ ] Break line of sight and confirm it searches the last known position for the configured investigation duration.
- [ ] Allow the search window to expire and confirm the HUD reports the return-to-patrol state.
- [ ] Draw a threat far beyond its patrol radius; confirm it returns toward its original patrol point instead of wandering indefinitely away from its assigned area.
- [ ] Confirm the threat resumes local patrol after returning and still respects obstacles, doors, walls and the facility boundary.
- [ ] Repeat for both human security and the security drone; confirm scanner disruption, capture/disable and line-of-sight checks still work.
- [ ] Run the checks in Unity Play Mode. Source-level validation does not confirm runtime movement or collision behavior.


## BLACKWATER human guard versus security drone balance

- [ ] Confirm human security uses its configured baseline movement speed, attack damage and attack range.
- [ ] Confirm security drones move faster and patrol faster than human security.
- [ ] Confirm drone contact damage is lower and its attack reach is shorter than the human guard baseline.
- [ ] Confirm the human guard remains a CAPTURE objective and the drone remains a DISABLE objective.
- [ ] Test both archetypes in open ground, around obstacles and through facility doors; confirm neither passes through walls or leaves the patrol boundary.
- [ ] Adjust the exposed drone multipliers in the Inspector if encounter difficulty is too high or too low.
- [ ] Re-test scanner disruption, line-of-sight, attack cooldown and player recovery after taking damage.


## Specimen morphology guidance and sample-card regression

- [ ] Open each specimen information card and confirm the field morphology clue, GREEN LAB microscopy task and identification limitation are visible.
- [ ] On a short display, scroll the sample card from top to bottom; confirm the SECURE SAMPLE button remains visible and clickable.
- [ ] Scan an uncollected specimen and confirm its morphology clue is written to the Field Journal as a preliminary observation, not a species identification.
- [ ] Collect the same specimen with the water bottle and plankton net in separate expeditions; confirm the archived record includes tool/method limitations, morphology clue, microscopy task and identification caution.
- [ ] Confirm the simulated field readings remain labelled as scenario data and are not described as real sensor measurements.
- [ ] Close and reopen the Field Journal or restart the scene; confirm the expanded text record persists without a save-schema migration.
- [ ] Confirm an unverified field sample is not automatically assigned a species name by the scanner or collection flow.


## GREEN LAB microscope review regression checks

- [ ] Open a secured sample's VIEW SLIDE screen and confirm its own field morphology clue, microscopy task and identification limitation are displayed.
- [ ] Answer all three evidence questions using option B; confirm the slide review completes and the sample becomes SLIDE REVIEWED.
- [ ] On the toxin-screening question, choose the unsafe appearance-based option A; confirm it is rejected and does not complete that question.
- [ ] Retry after an incorrect answer; confirm no penalty and the current evidence question remains available.
- [ ] Reopen a previously reviewed sample; confirm it is no longer offered as READY FOR REVIEW.
- [ ] Restart the scene and confirm reviewed records remain saved for the current campaign.
- [ ] Confirm successful review is described as a simulated morphology exercise, not a confirmed species identification.
- [ ] Check the clue/task text and answer buttons at the smallest supported game window; confirm no overlap with the feedback or BACK TO SAMPLES control.

 
## Specimen evidence-context checklist regression

- [ ] Secure a specimen and open its GREEN LAB slide review; confirm the context row reports habitat as logged.
- [ ] Scan that same specimen with the bio-scanner before reviewing; confirm Bio-scan changes to logged for that specimen only.
- [ ] Record a water-quality observation for that same specimen; confirm Water reading changes to logged.
- [ ] Scan a different specimen and confirm its context status does not inherit the first specimen's scanner or water-reading record.
- [ ] Leave scanner and water meter unused; confirm both remain not logged and slide review is still available.
- [ ] Confirm the context row says these records do not confirm species identity or toxin status.
- [ ] Place two different specimens with the same display name in a test scene; scan only one and confirm the other remains unscanned in GREEN LAB.
- [ ] Restart the same expedition and confirm its sample IDs remain consistent; begin a New Expedition and confirm the generation changes so old observations do not leak into the new expedition.
- [ ] Confirm the Codex reference profile list and species unlock thresholds are unchanged.
- [ ] Check the GREEN LAB review at 1920x1080, 1280x720 and 800x480; confirm clue/task, context row, answer buttons, feedback and BACK control remain readable and non-overlapping.
- [ ] Repeat in Unity Play Mode; source-level checks do not verify rendered layout or PlayerPrefs behavior.

## Field Journal research-stage tracking regression

- [ ] Open J after securing a sample; confirm it starts at FIELD RECORD ONLY with microscope slide pending.
- [ ] Scan only that sample; confirm its journal status advances to SUPPORTING FIELD CONTEXT.
- [ ] Record the water-quality meter observation for the same sample; confirm status advances to MULTI-SOURCE FIELD CONTEXT.
- [ ] Complete the GREEN LAB slide review; close and reopen J and confirm GREEN LAB REVIEW COMPLETE appears for that exact sample.
- [ ] Confirm an unscanned second sample retains its own status even if its display name matches the first sample.
- [ ] Confirm status changes do not duplicate, rewrite or remove the original Field Journal sample record.
- [ ] Confirm all stage labels state or preserve the caution that they do not establish species identity or toxin status.
- [ ] Restart the scene/application and confirm progress is restored from existing Field Journal and campaign saves.

- [ ] Confirm the Field Journal overview counts update after sample collection, scanner/meter observations and GREEN LAB review; close/reopen the journal and verify counts remain consistent.
- [ ] Confirm the new overview line does not overlap the scrollable record area or the close button at 1920x1080, 1280x720 and 800x480.

## Active-expedition research gate regression

- Start a fresh expedition with existing lifetime Field Journal records already present.
- Confirm the F1 tracker starts at zero for current-expedition samples and slide reviews, while the lifetime Journal archive remains readable.
- Collect three samples in three distinct habitat categories; confirm only these new records count toward the active expedition.
- Review two slides and confirm the GREEN LAB campaign gate remains closed; review the third and confirm it opens only when all three habitat records are distinct.
- Repeat with two samples from the same habitat and one from another habitat; confirm the distinct-habitat requirement remains incomplete.
- Confirm old sample records and permanent Species Codex unlocks are preserved across New Expedition.
- Include two specimens with the same display name but different stable sample IDs; confirm each sample's scanner and water-reading context remains attached only to its own record.


## Expedition-scoped river transect regression

- On an existing save with all four lifetime transects already logged, start a New Expedition and confirm current-expedition transect progress is reset while old Field Journal entries remain visible.
- Revisit all four boat-based transect stops and confirm each can be logged once in the new expedition.
- Confirm a second interaction at the same stop during one expedition does not create a duplicate.
- Confirm river recovery and river-to-estuary synthesis reports remain locked until four transects have been logged in the current expedition.
- Start another expedition without restarting the scene and confirm all four station prompts become available again.
- Confirm older save data without the new expedition transect list migrates without losing archived station IDs or records.


## Habitat-label normalization regression

- [ ] Create sample records with habitat labels `Freshwater`, `freshwater` and ` Freshwater `; confirm they count as one distinct habitat in the F1 tracker and GREEN LAB gate.
- [ ] Add records for two genuinely different habitat labels; confirm the total becomes two, not four or five.
- [ ] Confirm blank or whitespace-only habitat values do not count as a distinct habitat.
- [ ] Confirm GREEN LAB prerequisites, research progress summary, sample traceability and objective tracker agree on the same distinct-habitat total.
- [ ] Confirm Field Journal text remains unchanged and lifetime records remain available.
- [ ] Repeat in Unity Play Mode after loading an existing save and after starting a New Expedition.


## Current-expedition transect review regression

- [ ] With all four transects present in lifetime history, begin a New Expedition and confirm GREEN LAB's transect review reports 0 / 4 current records.
- [ ] Visit one station and confirm the review shows only that new expedition record, while the lifetime Field Journal still contains previous visits.
- [ ] Visit all four stations and confirm the review, field report, F1 tracker and mission gate agree at 4 / 4.
- [ ] Revisit a station during the same expedition and confirm no duplicate is added.
- [ ] Restart the application and confirm current-expedition review records persist.


## Optional wildlife expedition-scope regression

- [ ] Record a Collared Kingfisher, Mudskipper or Little Egret sighting in Expedition 1 and confirm the permanent Field Journal retains it.
- [ ] Start a New Expedition and confirm the optional Tidal Frontier checklist does not pre-complete from Expedition 1 sightings.
- [ ] Re-observe one of the listed species and confirm only the current expedition checklist updates.
- [ ] Repeat the same sighting during the same expedition and confirm it does not inflate the optional wildlife count.
- [ ] Confirm no wildlife sighting is required to complete core microalgae missions or the main campaign.


## Current-expedition scanner and water-reading regression

- [ ] Record scanner and water-quality observations against a sample in Expedition 1; confirm the Field Journal retains both.
- [ ] Start a New Expedition and confirm GREEN LAB current research progress does not count Expedition 1 observations.
- [ ] Record new scanner and water observations against a current sample and confirm the relevant GREEN LAB panels update.
- [ ] Confirm Field Report and habitat-discovery checks use only current-expedition observations.
- [ ] Confirm lifetime Field Journal observation history still contains records from both expeditions.
- [ ] Confirm sample evidence summaries match observations by exact expedition-scoped sample ID, including when specimen display names are duplicated.


## Campaign evidence must not inherit lifetime archive progress

- [ ] Complete sample collection and GREEN LAB reviews in Expedition 1; confirm mission objectives and the Field Report show those records.
- [ ] Start a New Expedition and confirm campaign sample, habitat and reviewed-slide objectives return to 0 while the permanent archive and Codex knowledge remain.
- [ ] Confirm Mission 10 requires three current-expedition samples and scanner observations across three habitats; archived Expedition 1 evidence must not satisfy it.
- [ ] Confirm Mission 11 shows only slides reviewed in the active expedition.
- [ ] Confirm Mission 12 traceability counts only current-expedition specimen records.
- [ ] Confirm the consolidated Field Report counts only current-expedition specimens, wildlife, scanner readings, water-quality observations and transects.
- [ ] Confirm the main secured-sample archive still displays historical records for reference.


## Mission 12 traceability ID regression

- [ ] Confirm generated sample IDs in the form `EXP-###-FIELD-###` are recognised as valid traceability IDs.
- [ ] Confirm Mission 12's list and final filing check use only samples from the active expedition.
- [ ] Confirm complete samples from an earlier expedition remain visible in the archive but do not satisfy Mission 12 after starting a new expedition.


## Optional contract reward persistence

- [ ] Earn research credits by completing and claiming one or both optional field contracts.
- [ ] Start a New Expedition and confirm contract acceptance, claimed flags and sample/wildlife progress reset.
- [ ] Confirm the previously earned research-credit balance remains unchanged after New Expedition and after restarting the game.
- [ ] Complete and claim another contract in the new expedition; confirm the new reward adds to the saved balance rather than replacing it.
- [ ] Confirm repeating the same sample or wildlife scan in one expedition does not duplicate contract progress or reward eligibility.


## Lifetime GREEN LAB history versus expedition mission progress

- [ ] Review at least one secured specimen in GREEN LAB and confirm its Field Journal entry shows the review milestone.
- [ ] Start a New Expedition and confirm the old specimen and its completed review remain in the lifetime archive.
- [ ] Confirm the Species Codex lifetime slide-review total and already unlocked profiles remain available across the new expedition.
- [ ] Confirm active campaign slide-review objectives return to zero until samples from the new expedition are reviewed.
- [ ] Review a new-expedition sample and confirm it increments both lifetime review history and current-expedition campaign progress.


## Expedition HUD and contract reward visibility

- [ ] Open the F1 expedition tracker with no contracts accepted; confirm the saved Research Credits balance is visible and optional wildlife is not presented as a main-campaign requirement.
- [ ] Accept the optional ecology contract at the coordinator, record one distinct wildlife sighting and confirm F1 shows 1/3 optional wildlife progress.
- [ ] Accept the microalgae baseline contract, secure one sample and confirm F1 shows 1/3 baseline progress.
- [ ] Complete each accepted contract and confirm the tracker changes to RETURN TO COORDINATOR TO CLAIM without awarding credits automatically.
- [ ] Claim the completed rewards at the coordinator; confirm the F1 balance increases once and each contract changes to REWARD CLAIMED.
- [ ] Close and reopen F1 and the coordinator panel; confirm the balance and reward states remain consistent.
- [ ] Start a New Expedition; confirm accepted contract progress resets, lifetime credits remain, and the tracker does not show stale contract progress.
- [ ] Confirm the tracker panel expands to fit the additional credit/contract lines at 1920x1080, 1280x720 and 800x480 without clipping.
- [ ] Repeat in Unity Play Mode and after application restart; source inspection alone does not validate PlayerPrefs or rendered layout.


## Legacy wildlife save migration and contract integrity

- [ ] Load a legacy Field Journal save that contains lifetime wildlife observations but has no `expeditionWildlifeObservationKeys` field.
- [ ] Confirm all historic wildlife entries remain visible in the lifetime Field Journal archive.
- [ ] Confirm historic entries do not appear as current-expedition wildlife progress and do not pre-complete the optional ecology contract.
- [ ] Record one new wildlife observation; confirm current-expedition progress increments once.
- [ ] Restart the game and confirm the migrated active-expedition key list remains saved and progress does not change unexpectedly.
- [ ] Start a New Expedition and confirm active wildlife progress resets while the lifetime archive remains intact.


## Wildlife observation input backend compatibility

- [ ] With the new Input System active (`ENABLE_INPUT_SYSTEM`), enter Play Mode, aim at a wildlife agent within observation range and press V; confirm one observation is added without console compile errors.
- [ ] With the legacy input backend active, repeat the same interaction and confirm `Input.GetKeyDown(KeyCode.V)` records the observation.
- [ ] Confirm the prompt changes to ALREADY LOGGED THIS EXPEDITION after a successful observation and that the animal remains unharmed and non-interactive as a combat target.
- [ ] Repeat after New Expedition; confirm the same persistent wildlife individual can be observed once in the new expedition while lifetime Field Journal history remains preserved.


## Wildlife observation identity preflight

- [ ] Run `Microalgae Hunter > Build > Validate Playable Demo Setup` with SarawakFieldScene open; confirm at least nine wildlife agents are present and every agent has a unique, non-empty persistent observation ID.
- [ ] If the check fails on an older generated scene, refresh the Sarawak wildlife section using the Editor wildlife-generation workflow, save the scene and rerun preflight.
- [ ] Rename one wildlife GameObject for a visual/editorial reason without changing its persistent observation ID; confirm the Field Journal continues to recognise the same individual rather than creating a second identity.


## New Expedition — BLACKWATER finale reset

- [ ] Complete all BLACKWATER prerequisites and finish the three-question director evidence review; confirm the director is secured.
- [ ] Start New Expedition and confirm the BLACKWATER field log, researcher rescue count, director secured state and director evidence-review step all reset.
- [ ] Open the director panel before starting New Expedition (where the menu flow permits); confirm the reset closes the panel and restores normal time scale and cursor state.
- [ ] Confirm the next expedition requires fresh field-log transmission, four rescues and current GREEN LAB review before the director can be secured again.
- [ ] Confirm lifetime GREEN LAB reviewed-specimen history, Field Journal archive and Research Credits remain intact.


## New Expedition — live terminal and rescue objects

- [ ] With the BLACKWATER evidence terminal panel open, start New Expedition through the supported menu flow; verify the panel closes and time scale/cursor control are restored.
- [ ] Reopen the terminal and verify all three clue-review indicators are cleared, the first clue is selected and no old transmission status remains.
- [ ] Rescue at least one researcher, start New Expedition, then verify all four researcher proxies can be assisted again without reloading SarawakFieldScene.
- [ ] If a researcher dialogue is active during reset, verify it closes without granting a rescue and player control is restored.
- [ ] Verify no old rescue prompt or rescued HUD count remains after reset; complete the four rescues again and confirm each is counted once.


## New Expedition — BLACKWATER door and identity validation

- [ ] Unlock and open the BLACKWATER security door, then start New Expedition without reloading the field scene.
- [ ] Confirm the door returns to its authored closed position, its opening animation stops, and the security clearance prompt reflects the new expedition's GREEN LAB prerequisites.
- [ ] Run `Microalgae Hunter > Build > Validate Playable Demo Setup` in SarawakFieldScene and confirm exactly four researcher rescue points are found.
- [ ] Confirm the four stable IDs are present exactly once: `bw_researcher_01`, `bw_researcher_02`, `bw_researcher_03`, `bw_researcher_04`.
- [ ] Temporarily duplicate or alter a researcher ID in a test copy and confirm the validator reports a missing or duplicate identity; restore the authored ID afterward.


## New Expedition — live BLACKWATER threat restoration
- [ ] Resolve one human guard through CAPTURE and one security drone through DISABLE; confirm their colliders and threat behaviours are inactive after resolution.
- [ ] Start New Expedition without reloading SarawakFieldScene; confirm both threats return to their authored positions and rotations.
- [ ] Confirm both threat components are enabled, health bars return to full, original collider enabled states are restored and threat colours return to their authored appearance.
- [ ] Confirm the guard again requires scanner disruption/incapacitation followed by CAPTURE, while the drone again requires DISABLE.
- [ ] Confirm patrol, last-known-position search, line-of-sight and attack cooldown begin in a clean state; verify the resolved-threat count starts at zero.
- [ ] Confirm resetting an encounter does not alter the player's permanent Field Journal, Codex unlocks or lifetime Research Credits.
- [ ] Repeat in Unity Play Mode and inspect the Console; source-level checks do not verify collision restoration, AI movement or runtime input.

## New Expedition — destination preflight and progress preservation
- [ ] With `SarawakFieldScene` temporarily absent from Build Settings, confirm New Expedition; verify a clear warning appears and no campaign, evidence, rescue, contract or director progress is erased.
- [ ] Restore `SarawakFieldScene` to Build Settings, confirm New Expedition again and verify the field scene loads with a clean campaign.
- [ ] Confirm the reset is executed once through `MicroscopeStation.BeginNewExpedition()` and permanent Field Journal, specimen history and lifetime Research Credits remain intact.
- [ ] Verify the menu remains usable after cancelling the confirmation and after the unavailable-scene warning.


## Field contract save integrity

- [ ] Accept the optional sample contract and record three distinct sample IDs; confirm the tracker reports 3/3 and the reward can be claimed only once.
- [ ] Repeat with wildlife observations; confirm duplicate observation IDs do not increase progress or award extra credits.
- [ ] Close and reopen the application; verify accepted contracts, unique-ID progress and lifetime Research Credits restore consistently.
- [ ] In a disposable test profile only, replace the saved sampleIds JSON with invalid text; relaunch and confirm the field scene remains usable, a warning is logged, and the sample contract restarts at 0/3 rather than showing phantom progress.
- [ ] Repeat the invalid-save test for wildlifeIds; confirm valid future observations can be recorded after recovery.
- [ ] Start New Expedition after earning Research Credits; verify active contracts and expedition counters reset while the lifetime credit balance remains unchanged.

## BLACKWATER rescue identity and story-gate integrity

- [ ] Rescue each of the four authored researchers and verify the HUD advances exactly once per stable ID to 4/4.
- [ ] Reload the field scene and verify all four rescued states restore without duplicate counts.
- [ ] In a disposable test profile, add an unknown researcher ID to the rescue save; verify it does not increase the verified rescue count or unlock the director.
- [ ] In a disposable legacy-save test, use an old display-name rescue entry and verify the matching scene researcher migrates it to the stable ID without losing legitimate progress.
- [ ] Temporarily clear one required scene researcher ID in a test copy; verify that interaction does not count as a rescue and shows a clear setup warning.
- [ ] Confirm the director remains locked until the field log is transmitted, all four verified researchers are rescued, and current-expedition GREEN LAB prerequisites are complete.

## Playable demo builder cancellation and overwrite safety

- [ ] Run Build Complete Playable Demo and cancel the field-scene confirmation; verify the workflow stops and does not open or reuse an older SarawakFieldScene as a successful build.
- [ ] In a disposable project copy with an existing SarawakFieldScene, run the field builder and verify the replacement warning appears before the old scene is replaced.
- [ ] Continue the quick-start workflow, then cancel the gameplay setup confirmation; verify MainMenu is not generated as though setup succeeded.
- [ ] Continue again and cancel the Main Menu replacement confirmation; verify the workflow reports that setup is incomplete and does not show the final success message.
- [ ] Complete all confirmations and verify both scenes are saved and MainMenu is first in Build Settings.

## Menu-first structural preflight
- After running Build Complete Playable Demo, MainMenu remains the active scene. Run Validate Playable Demo Setup directly from that state; the validator checks the loaded MainMenu and temporarily loads SarawakFieldScene additively for field-object checks.
- If SarawakFieldScene is already active, the validator reuses it. It does not load a duplicate copy of the active scene, and any temporary validation scene is closed after the checks.
- Confirm the Unity Console report includes both Main Menu checks and field checks before starting the manual Play Mode tests below.
- Structural preflight does not replace manual checks for movement, camera look, sample collection, microscope analysis, vehicle boarding, door access, BLACKWATER encounters, researcher rescue, final review, pause/recovery, or Windows player launch.

## Four-tool research kit check
- In the Unity Console preflight, confirm the equipment holder reports all four tools: Water_Sampling_Bottle, Plankton_Net, Microalgae_Scanner and Water_Quality_Meter.
- Confirm the Bio-scanner pulse controller is attached to the same player equipment holder. If this check fails, fix the authored holder before running the field interaction tests.

## Centre-reticle sample interaction

- Aim the centre reticle at a visible field specimen from within its interaction range.
- Confirm the sample prompt appears only while that specimen is targeted.
- Press E and confirm its information card opens; close it and confirm movement/cursor state returns correctly.
- Stand near a specimen while aiming at a BLACKWATER door, researcher or GREEN LAB station. Press E and confirm the sample does not open instead of the targeted interaction.
- Repeat with the water bottle, plankton net, bio-scanner and water-quality meter selected; confirm the existing tool-specific rules remain intact.

## Trigger-collider interaction compatibility

- In a test copy, set the GREEN LAB station, one sample, one BLACKWATER door, the evidence terminal, a researcher, the field coordinator and the director interaction collider to `Is Trigger` one at a time.
- Aim the centre reticle at each target and verify its correct prompt and E interaction still work, independent of the project's global Queries Hit Triggers setting.
- Restore the intended collider settings after testing. Confirm nearby trigger volumes do not block a target behind them and that the player can still reach each interaction within its configured range.

## Field Journal damaged-save recovery

- In a disposable test profile, back up the existing PlayerPrefs first, then replace `MicroalgaeHunter.FieldJournal.v1` with malformed JSON.
- Launch the field scene and confirm it remains usable, a recovery warning is logged, and a backup is preserved under `MicroalgaeHunter.FieldJournal.v1.recovery_backup`.
- Record a new sample and restart the application; confirm the new Field Journal loads normally and the recovery backup remains unchanged.
- Repeat with a valid JSON object containing empty/legacy fields to confirm ordinary schema migration is not mistaken for corruption.

## Bio-scanner trigger-collider targeting

- In a disposable test scene, set a BLACKWATER threat collider to `Is Trigger`, select the Bio-Scanner, aim at the threat and pulse. Confirm the threat is disrupted and remains non-lethally recoverable.
- Repeat with a non-trigger threat collider and with a field specimen target; confirm the scanner observation still appears where appropriate.
- Place a separate trigger volume between the camera and the intended target; verify whether it intercepts the pulse and adjust scene collider layers/order if necessary.

## Modal close and pause-menu ownership

- Open a field specimen information card, press Escape and confirm only the card closes, movement resumes, and the cursor returns to its previous state. Repeat using E.
- Open the GREEN LAB microscope panel, press Escape and confirm only the microscope panel closes and gameplay resumes. Repeat using E.
- Open the BLACKWATER evidence terminal and researcher dialogue; confirm Escape closes the active panel/dialogue without opening the main pause menu underneath.
- With no modal open, press Escape during normal gameplay and confirm the main pause menu still opens and resumes correctly.
- Open each modal after resuming from the main pause menu; confirm the modal does not inherit a stale paused time scale or unlocked cursor.

### Field review confirm versus cancel

- Aim at a specimen and press E to open its information card. Press Escape; verify the card closes, the specimen remains visible/collectable, and no Field Journal or contract progress is added.
- Reopen the same specimen and press the on-screen `SECURE SAMPLE` button (or E); verify exactly one sample record is added and the specimen becomes unavailable.
- Select the water-quality meter and repeat: Escape must cancel without recording a water-quality observation; E must save the readout once.

## GREEN LAB damaged review-save recovery

- [ ] In a disposable test profile, back up the current PlayerPrefs before replacing the GREEN LAB `analysedRecords` value with malformed JSON.
- [ ] Launch the field scene and confirm the GREEN LAB station remains usable, a recovery warning is logged, and the original raw value is preserved under `MicroalgaeHunter.Campaign.v1.analysedRecords.recovery_backup`.
- [ ] Confirm the active `analysedRecords` value is rewritten as a valid empty record list and new specimen reviews can be saved normally.
- [ ] Restart the application and confirm the clean review archive loads without another recovery warning; verify the original recovery backup remains unchanged.
- [ ] Repeat with a valid JSON object that omits the `records` array; confirm it is treated as damaged rather than silently accepted.
- [ ] Confirm ordinary valid review records still restore only when their exact specimen record exists in the Field Journal archive.

## Field sample diversity and learning-content preflight

- [ ] Run Validate Playable Demo Setup and confirm at least three distinct sample habitats are reported; the generated six-sample set should cover freshwater, peat swamp, brackish and marine environments.
- [ ] Confirm every field sample has a readable name, habitat clue, plain-language learning note, visible-morphology clue and microscopy task.
- [ ] In Play Mode, collect samples from three different habitats and confirm GREEN LAB progress reaches the three-habitat requirement without relying on wildlife observations.
- [ ] Temporarily duplicate one habitat label across all sample objects in a test copy; confirm structural preflight reports insufficient habitat diversity, then restore the authored values.

## HUD and Windows player control reference

- [ ] In Play Mode, confirm the persistent HUD labels E as Interact and R as Recover; neither label should imply that R rescues a character.
- [ ] Confirm the generated Windows `README.txt` lists research tools, Field Journal, Species Codex, objective checklist, recovery, 4x4/skiff boarding, world map, weather, wildlife observation and Nara's contract shortcuts.
- [ ] Verify the transport controls in the field: G boards/exits, W/S moves, A/D steers and Space brakes the 4x4; the river skiff uses G at the jetty and W/S plus A/D while aboard.
- [ ] Confirm the README is written only after a successful Windows build and remains alongside the EXE and its required data folder.

## Habitat-specific microscopy learning progression

- [ ] Run the complete demo builder and confirm six field specimens are created or refreshed with their habitat-specific learning content.
- [ ] Confirm the validator reports six specimens and four habitat categories: freshwater, peat swamp, brackish and marine.
- [ ] Read each sample's field card and confirm its morphology clue and GREEN LAB task differ by habitat and do not assert an unverified species identity.
- [ ] Collect the six specimens with both the water bottle and plankton net across separate test runs; confirm the Field Journal retains the matching habitat, method note, morphology clue, microscopy task and identification caution.
- [ ] Review the peat-swamp sample and confirm dark water is not automatically described as pollution; review the estuary and mangrove samples and confirm salinity/tide context is presented as variable.
- [ ] At GREEN LAB, compare at least three specimens and record uncertainty where the available evidence does not support species-level identification.



## GREEN LAB reviewed-habitat gate integrity

- The campaign-wide GREEN LAB prerequisite now requires at least three reviewed specimen records from at least three distinct, explicitly recorded habitat types. It no longer combines three reviewed slides from one habitat with unrelated, unreviewed samples from other habitats.
- Added a shared active-expedition reviewed-habitat count. It ignores unreviewed records and blank habitat labels, and is used by both the director-access prerequisite and Mission 11 report filing validation.
- Source-level verification only. In Unity, review three samples from one habitat and confirm the gate stays locked; then review one sample from each of three habitats and confirm it unlocks. Also verify that previous-expedition reviews do not count.

## Final director encounter progression gate

- [ ] Complete the three GREEN LAB evidence-investigation conclusions, transmit the BLACKWATER field log, assist all four required researchers and review at least three samples from three distinct habitats.
- [ ] Approach the director before filing the GREEN LAB final field debrief; confirm access remains locked and the prompt explicitly requests the debrief.
- [ ] File the final field debrief, return to the director and confirm the evidence-review encounter unlocks.
- [ ] Confirm the director can be secured non-lethally only after all three final evidence questions are answered correctly; incorrect answers remain retryable.
- [ ] Restart after filing the debrief and confirm the gate remains correctly unlocked. Start a New Expedition and confirm the director gate is locked again.

## One-click quick-start preflight

- [ ] Run `Microalgae Hunter > Build > Build Complete Playable Demo` and confirm the field scene, player, four tools, six samples and MainMenu generation steps complete.
- [ ] Confirm the quick-start automatically runs `Validate Playable Demo Setup` after MainMenu creation.
- [ ] Review the Unity Console report for PASS, ERRORS and WARNINGS. Resolve all structural errors before entering Play Mode.
- [ ] Confirm MainMenu remains the active scene after preflight and no duplicate menu camera or temporary field scene remains loaded.
- [ ] Press Play, choose ENTER FIELD, then continue with the full runtime smoke test below. A clean preflight is not a runtime pass.

## Movement, objective compass and live waypoint check

- Enter the field and confirm WASD moves the researcher, mouse movement rotates the camera, Shift sprints, Space jumps and R returns the player to safe ground.
- Confirm default walking and sprint speeds feel responsive without making narrow field interactions difficult.
- Confirm the compact map shows the player and a gold next-objective marker; M opens the larger map.
- Before three distinct habitats are documented, the gold waypoint should point to the nearest uncollected specimen. After three samples from three habitats, it should point to GREEN LAB for slide review.
- After the GREEN LAB prerequisites are complete, confirm the waypoint progresses to BLACKWATER evidence / the nearest unrescued researcher, then back to GREEN LAB for the final debrief, and finally to BLACKWATER for the director review.
- Check that the top-centre compass destination and distance update as the player moves and turns, and that it does not overlap the objective tracker or tool HUD.
- Confirm the selected researcher name and role are visible on the title screen and that the PC guide is grouped by movement, equipment, navigation and safety.
- The realistic 3D character faces/portraits and final environment art are not included in this source-only pass; do not mark those art milestones complete until real assets are integrated and visually reviewed.


## Play Mode guard and faster mouse-input regression check

1. Enter Play Mode and invoke the Sarawak field-scene generator, MainMenu scene builder, or gameplay setup command. Each must show an "Exit Play Mode First" dialog and must not attempt to create or replace scenes.
2. Exit Play Mode. Run the normal complete-demo generation workflow and confirm it remains available.
3. In Play Mode, compare normal movement against the updated default speed (8.0) and sprint speed (14.5).
4. Hold either Shift or Right Mouse Button while moving. Both must activate sprint; releasing both must return to walk speed.
5. Move the mouse to check camera response at the updated default sensitivity (0.20). Left Mouse Button must remain available for the scanner pulse.
6. Confirm no new compile errors appear. These source-level changes have not yet been runtime-tested in Unity.


## Authored riverbank dressing check

- [ ] Outside Play Mode, run the complete demo builder and confirm the generated field scene contains a Sarawak Riverbank Rock Prefabs root.
- [ ] Confirm the riverbank instances use the existing Oasis rock mesh prefabs, sit on terrain rather than floating, and do not obstruct the waterway, trail, bridge, samples, research camp or laboratory entrances.
- [ ] Walk the riverbank in Play Mode and check collision behaviour and frame rate. Rebuilding the scene should replace the dedicated rock root rather than duplicate it.
- [ ] This is a source/editor-scene-generation change; visual quality and runtime performance are not verified until checked in Unity.


## Rainforest terrain relief and lighting visual check

- [ ] Rebuild SarawakFieldScene outside Play Mode and inspect the new rolling terrain silhouette from the starting area, river trail, GREEN LAB approach and distant viewpoints.
- [ ] Confirm the river channel remains continuous and walkable terrain does not develop steep or obstructive slopes around samples, camp, lab and BLACKWATER access.
- [ ] Check warm directional lighting, shadow readability, fog distance and sky horizon at the start of the day/night cycle.
- [ ] Test frame rate on the target laptop. These changes are not visually or performance verified until tested in Unity.


## Field map and objective navigation
- [ ] Confirm the compact field map and live compass appear during active play without opening the objective checklist.
- [ ] Press M to expand and close the map; confirm player, outpost, GREEN LAB, BLACKWATER, jetty and current objective markers are visible.
- [ ] Walk or drive toward the edge of the world-map extent; confirm markers remain within the map frame and out-of-range locations are indicated at the edge.
- [ ] Press F1 to open and close the objective checklist; confirm it does not cover the normal map/compass view when closed.


## Expedition HUD and optional journal check

- Start a new expedition and confirm the compact field map, compass and world clock do not overlap.
- Press F1 to open Expedition Intel; confirm it lists distinct habitats sampled and does not tell the player that opening the Field Journal is mandatory.
- Confirm the current objective and gold waypoint agree at each stage: specimen collection, GREEN LAB slide review, BLACKWATER evidence, researcher rescue, debrief and final encounter.
- Confirm J (Field Journal) and K (Species Codex) remain optional reference screens and are not required merely to navigate the main mission.
- Check the interface at 1280x720 and 1920x1080, including expanded map mode.


## Distinct-habitat waypoint routing

- Begin a fresh expedition and collect a specimen from one habitat.
- Confirm the gold waypoint prefers an uncollected specimen in a different habitat, even when a closer uncollected specimen exists in the already-recorded habitat.
- Repeat until three distinct habitats are represented; confirm the waypoint then switches to GREEN LAB for microscope review.
- Confirm habitat matching is case-insensitive and ignores surrounding whitespace in saved habitat labels.
- If no uncollected specimen exists in a new habitat, confirm the map still provides a sensible fallback field-site marker rather than hiding navigation entirely.


## BLACKWATER radio-alert behaviour

- [ ] Place two human security guards within 22 world units; confirm the second guard investigates the first guard's last known player position after detection.
- [ ] Confirm a guard outside its configured `radioAlertRadius` does not react to that alert.
- [ ] Confirm a receiver investigates the last known position and does not gain line of sight through walls or instantly track later player movement.
- [ ] Confirm security drones do not relay or receive human radio alerts.
- [ ] Confirm incapacitated, disrupted, resolved and freshly reset guards do not retain stale radio-alert state.
- [ ] Confirm the HUD shows `RADIO ALERT • INVESTIGATING LAST KNOWN POSITION` only while a received alert is being investigated.


## River-trail wayfinding and Editor preview

- [ ] After building SarawakFieldScene, run `Microalgae Hunter > Preview > Open Sarawak Field Scene`; confirm the existing scene opens without triggering a rebuild or replacement confirmation.
- [ ] Confirm the Scene view frames the terrain from an elevated oblique angle and the Terrain object is selected.
- [ ] Confirm the generated `Borneo Expedition Trail Signage` root contains three boards: FIELD SURVEY 01, FIELD SURVEY 02 and ESTUARY RESEARCH.
- [ ] Inspect each board from the riverbank trail; confirm lettering faces the approach, remains readable at normal gameplay distance and does not obstruct the trail or river.
- [ ] Rebuild the field scene twice; confirm the signage root is replaced rather than duplicated.
- [ ] Enter Play Mode and check that all posts and boards sit on the terrain, have no floating gaps and do not block the player's route.
- [ ] Confirm the signs are supplementary landmarks and do not replace or conflict with the live objective HUD and gold waypoint.


## Direct field-demo Play Mode launch

- [ ] After the complete demo builder succeeds, use `Microalgae Hunter > Play > Launch Field Demo in Play Mode` to open the existing SarawakFieldScene and enter Play Mode directly.
- [ ] Confirm the command does not rebuild or overwrite the scene and does not require MainMenu / Build Settings to launch the field test.
- [ ] Confirm it stops with a clear dialog if the field scene, Terrain, player, first-person controller or enabled player camera is missing.
- [ ] In Play Mode, test WASD, mouse look, sprint, jump, safe-ground recovery, the four research tools and the first three-habitat sampling objective.
- [ ] Stop Play Mode before using any scene-generation or gameplay-setup menu command.
- [ ] This launch shortcut does not prove the mission or visual quality is complete; record actual Unity Console errors and runtime behaviour during the test.


## Consolidated nature showcase refresh

- [ ] Open `Assets/Scenes/Sarawak/SarawakFieldScene.unity` and stop Play Mode.
- [ ] Run `Microalgae Hunter > Environment > Refresh Nature Showcase` and confirm the refresh.
- [ ] Confirm the command updates terrain appearance, vegetation, riverbank rocks, forest trail, trail signs, mangrove reserve, observation-only wildlife and tropical lighting.
- [ ] Confirm the existing player, research stations, samples, mission structures, river spline and gameplay objects remain present.
- [ ] Confirm the refreshed scene is saved and no duplicate generated nature roots accumulate after running the command twice.
- [ ] Inspect the Scene view for floating vegetation/rocks, blocked sample approaches, trail clearance, mangrove boardwalk placement and wildlife visibility.
- [ ] Check the Unity Console for errors and warnings, then run `Microalgae Hunter > Play > Launch Field Demo in Play Mode` and test movement, sampling, HUD and performance.
- [ ] Record actual runtime results; source-level checks do not count as a successful Unity test.
