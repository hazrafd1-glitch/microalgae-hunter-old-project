# Microalgae Hunter — Sarawak Research & Biohazard Mission

## Creative direction

The Sarawak field region is a tropical research-and-exploration environment inspired by Borneo rainforest landscapes. The player is a field researcher investigating microalgae samples and an illegal research operation.

The contrast between the two laboratories is central to the story:

- **GREEN LAB — Sarawak Eco Research Centre:** a modern, sustainable research hub. Its visual language is daylight, glass, planted roofs, solar power, clean water, and green/teal lighting.
- **BLACKWATER — Restricted Bio-Experiment Facility:** a hostile, concealed facility. Its visual language is dark concrete, warning signage, restricted doors, containment vessels, emergency red lighting, and hidden underground access.

## Proposed mission sequence

1. **Field briefing — GREEN LAB**
   - Receive a survey assignment.
   - Learn to use the Microalgae Scanner.
   - Review the field-log objective.

2. **Rainforest survey**
   - Explore the Sarawak-inspired forest and river corridor.
   - Secure field samples and record their locations.
   - Avoid or defend against hostile mutated specimens.

3. **Anomaly discovery**
   - Find unusual algae traces near the restricted facility.
   - Scan evidence and identify the BLACKWATER site.
   - Return to GREEN LAB or proceed when the mission allows.

4. **BLACKWATER infiltration**
   - Enter the restricted research compound.
   - Investigate containment rooms and experimental records.
   - Discover evidence that the organisms were deliberately altered and misused.

5. **Containment and extraction**
   - Survive the facility encounter.
   - Secure the research evidence and leave the site.
   - Return to GREEN LAB to complete the investigation.

## Gameplay and production requirements

The current Editor scene builder creates an environment blockout only. Before these locations are treated as playable mission spaces, the project still needs:

- A player spawn and working first-person camera in the Sarawak scene.
- Navigation and collision checked on the terrain, river edges, structures, and vegetation.
- Actual interiors, doors, readable terminals, and interaction prompts.
- Mission-state logic connecting sample collection, evidence scanning, and return objectives.
- Enemy spawn points and balanced encounter spaces.
- Audio, environmental effects, lighting polish, and performance checks.

## Important scope and safety of changes

The Sarawak scene is generated separately at `Assets/Scenes/Sarawak/SarawakFieldScene.unity`. The existing `TerminalScene` remains the current gameplay scene and is not replaced by the generator. Test the new scene in Unity before changing build settings or merging the pull request.


## Implemented campaign progression — source status

The current branch has progressed beyond the original proposal above. The implemented story now includes the BLACKWATER evidence investigation and researcher rescue, a GREEN LAB debrief, Mission 02 River Recovery (four river transect records, at least three wildlife observations, and a filed report), and Mission 03 Tidal Frontier.

### Mission 03 — Tidal Frontier

- Unlocks only after the River Recovery report has been filed.
- The generated field scene includes a mangrove boardwalk, observation deck, mangrove-style trees with visible prop roots, an intertidal mudflat, and a shallow tidal pool.
- Required wildlife records: Collared Kingfisher (*Todiramphus chloris*) and Mudskipper (*Periophthalmus argentilineatus*).
- Optional wildlife record: Little Egret (*Egretta garzetta*) near the tidal pool. This is a bonus Field Journal encounter and is not required for report submission.
- The player records sightings with V from a respectful distance. No animal is collected, handled, attacked or chased.
- The report becomes available after both required records are in the Field Journal. The report is a simulated training record, not a real wildlife census or environmental assessment.
- The reserve can be generated with the new Sarawak field scene or added to an existing terrain scene through the Environment menu. The upgrade replaces its own generated root to avoid duplicate reserve geometry.

### Remaining validation and production work

The source implementation is not equivalent to a verified playable build. Unity Editor generation, Play Mode progression, terrain fit, animal navigation, camera prompts, UI scaling, scene reload behaviour, frame-time cost and Windows standalone build still require hands-on testing. Campaign report flags are currently component/session state and are not persistent across scene reloads. The Sarawak field scene is still generated separately; do not assume it is the configured startup/build scene.


### Mission 04 — Canopy Watch

- Unlocks only after the Mission 03 Tidal Frontier report is filed.
- Uses the existing observation-only Sarawak rainforest wildlife clearings and river-edge habitat; no new scene or animal handling is required.
- Required Field Journal records: Proboscis Monkey (*Nasalis larvatus*) and Rhinoceros Hornbill (*Buceros rhinoceros*).
- Optional bonus record: Asian Water Monitor (*Varanus salvator*).
- The player records each sighting with V from a respectful distance. Do not feed wildlife, approach nests or handle animals.
- The report is enabled only after both required records exist and can be filed once per session. It is a simulated training record, not a real wildlife census.


### Mission 05 — Waterway Pulse

- Unlocks only after the Mission 04 Canopy Watch report is filed.
- Uses the existing portable water-quality meter and bio-scanner observation actions; no new sample or scene objects are required.
- Required records: at least two water-quality observations and two preliminary bio-scanner screenings.
- The combined observation set must represent at least two distinct habitat contexts. Existing field observations count toward the objectives.
- The report is enabled only when all three conditions are met and can be filed once per session.
- All readings and scanner outputs are simulated training data. A meter reading or preliminary scanner signal cannot identify a species, establish toxin presence or prove pollution.

### Mission 06 — River-to-Estuary Synthesis

- Unlocks only after the Mission 05 Waterway Pulse report is filed.
- Integrates the existing four river transect records with the initial microscopy research prerequisites.
- Requires all four visual transect records and at least three analysed sample slides representing at least three habitat types.
- The player compares field habitat notes with simulated microscope morphology exercises, keeping observations separate from interpretation.
- No additional specimen collection or new scene objects are required. The report is filed once per session.
- Transects are visual training records and microscope exercises are simulated morphology practice; neither confirms species identity, toxins, pollution or real Sarawak environmental conditions.

### Mission 07 — Bloom Response Readiness

- Unlocks after the Mission 06 River-to-Estuary Synthesis report is filed.
- A three-decision GREEN LAB training drill covers precautionary response to a suspected harmful algal bloom, limits of handheld screening, and responsible sampling practice.
- Correct decisions: keep people and animals away and do not touch or taste a suspected bloom; treat scanner output as preliminary screening rather than toxin confirmation; follow permissions, trained protocols, suitable PPE, clean labelled containers and competent laboratory/authority guidance.
- Incorrect answers can be retried. Completing the drill enables a separate report-filing action; the drill can be reopened to file the report if the player exits early.
- This is a safety and evidence-literacy exercise only. No bloom diagnosis, toxin result, field collection or new scene object is generated.

## Mission 08 — Microscope Morphology Calibration

Unlocks only after Mission 07 Bloom Response Readiness has been filed. The player completes three retryable interpretation decisions: describe a chain-like cell arrangement without naming a species; recognise that a rigid patterned wall may be consistent with a silica-containing diatom frustule without claiming toxicity or habitat; and record uncertainty while consulting diagnostic references when basic microscopy is inconclusive. The three correct decisions unlock a one-time report filing action. This is a simulated learning exercise, not a real species identification or laboratory result.

## Mission 09 — Microalgae Identification for Everyone

Mission 09 is a plain-language introduction intended for players with no science background. It starts with a short definition of microalgae and uses three retryable, optional-hint questions: green colour is a clue rather than a species identification; a patterned glass-like wall may indicate a diatom frustule; and cyanobacteria are photosynthetic bacteria, not true algae. Correct answers advance the lesson; wrong answers have no penalty. The player files a report only after completing all three. The lesson explicitly avoids claiming exact species, toxicity or water safety from colour or appearance.

### Accessibility and learning approach
- Explain unfamiliar terms in everyday language before expecting players to use them.
- Use short sentences, clear objectives and concrete observations instead of unexplained jargon.
- Provide optional hints and retryable choices without time pressure or score penalties.
- Let curiosity and exploration lead; no prior biology knowledge or memorisation should be required.
- Keep scientific accuracy: simple explanations must not turn a clue into a definitive species or safety claim.


## Mission 10 — Microalgae Field Discovery

Unlocked after the beginner-friendly Mission 09 report is filed. Players return to field exploration and compare evidence from three habitat types. The task requires three secured samples spanning three habitats and three preliminary bio-scanner observations spanning three habitats. Existing valid records count, avoiding unnecessary repetition. The GREEN LAB briefing uses plain language and directs players to the Field Journal (J) to compare habitat notes and collection/scanner records. The scanner is explicitly a preliminary clue, never a species, toxin or water-safety confirmation. This mission is designed as an exploration-and-observation activity rather than another quiz; its report flag is session-level until campaign save persistence is implemented.


## Mission 11 — Microscope Evidence Review

Unlocked after Mission 10 is filed. Players revisit GREEN LAB and compare at least three already analysed sample slides representing at least three habitat types. The panel lists reviewed sample/habitat pairs and explains in everyday language that a field sample records collection context while microscopy records visible structures. Existing slides count; no extra collection is required. The report remains a training milestone and does not assert definitive species identification. The report flag is session-level pending campaign save implementation.


## Mission 12 — Sample Traceability & Care

Unlocked after Mission 11. Players audit existing Field Journal records for sample ID, habitat, scenario time, collection equipment, method note and sample-quality note. Three complete records from three different habitats unlock the report. The exercise explains why traceability and careful handling matter to later laboratory interpretation, without requiring more collection. Real-world sampling still requires permission and approved protocols. The report flag is session-level pending campaign save implementation.


## Campaign save progress

GREEN LAB campaign milestones now use a versioned PlayerPrefs namespace. Filed mission reports, evidence-investigation answers, completed training drills and analysed sample references are restored when the microscope station is enabled. Analysed references are accepted only if their matching field sample still exists. The save does not yet cover the underlying Field Journal collection, wildlife sightings, transects, quiz question positions or cloud/account sync. It is a local prototype save and must be tested through scene changes and application restarts before release.
