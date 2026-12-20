# Microalgae Hunter — All-Ages Gameplay and Learning Design

## Product direction

Microalgae Hunter is a science-exploration game for a broad audience: school learners, university students, educators, researchers and scientists. It combines connected-area open-world exploration, specimen discovery and collection, laboratory analysis, a reference-rich Microalgae Codex, research missions, and a fictional Bio-Duel strategy simulator.

The game must remain welcoming to beginners without diluting the scientific depth available to advanced users. Difficulty changes the amount of guidance and the complexity of interpretation, not the truth of the underlying science.

## Core player loop

1. Explore a habitat and observe environmental clues.
2. Select an appropriate field tool and collect or record a sample.
3. Return to the laboratory and inspect the specimen.
4. Identify the organism using visible characteristics and supporting evidence.
5. Read the Codex entry: taxonomy, morphology, habitat, ecological role, applications, limitations and references.
6. Complete a research challenge or optional Bio-Duel scenario.
7. Earn research credits, unlock equipment, missions and additional habitats.

## Audience modes

### Explorer
For first-time and younger players. Use plain-language explanations, guided objectives, visual hints and short checks for understanding. Avoid time pressure by default.

### Student
For secondary and undergraduate learners. Add scientific vocabulary, species comparisons, habitat interpretation, simple datasets and evidence-based questions.

### Researcher
For advanced undergraduate, postgraduate and professional users. Add experimental-design scenarios, data interpretation, uncertainty, competing hypotheses, methodological limitations and primary literature links.

Modes must be selectable at any time. Do not gate essential scientific facts behind a paid tier or a difficult mode.

## Bio-Duel design

Bio-Duel is an explicitly fictional, turn-based educational simulation. It does not depict real microalgae physically fighting, and its game statistics must never be presented as measured biological facts.

Each scenario presents:
- an environmental context (for example, light, nutrient availability, salinity or temperature);
- a research objective;
- organism profiles supported by reviewed Codex data;
- player choices such as select, compare, allocate a simulated resource, or justify a hypothesis;
- an explanation after each decision, including why an answer is supported, uncertain or context-dependent.

A win is based on scenario reasoning and evidence, not on invented claims that one species universally defeats another. Use the label “simulation value” for any balancing numbers created solely for gameplay. Provide a non-competitive learning route with the same content.

## Scientific content rules

Every species entry should store:
- accepted scientific name and taxonomic authority/source;
- common or historical names where useful;
- morphology and identification limitations;
- habitat and environmental context;
- ecological role;
- researched applications and the evidence level for each;
- safety or harmful-bloom notes where relevant;
- references with DOI or stable URL and access date;
- reviewer/status field (draft, reviewed, updated).

Do not infer species identity from an AI-generated 3D model. Models are visual teaching aids; the Codex text and references are the scientific source of truth. Distinguish established findings, promising research, and speculative applications. Do not present simulated readings as real field measurements.

## Long-term content architecture

Keep species, missions, quiz questions, references and Bio-Duel scenario definitions in data assets (for example ScriptableObjects or validated JSON) rather than hard-coding every entry into gameplay scripts. This allows educators and researchers to add or review content without rewriting core mechanics.

Recommended content records:
- SpeciesProfile
- HabitatProfile
- ResearchMission
- LearningQuestion
- BioDuelScenario
- ScientificReference

Include schema/version fields so future content updates can be migrated safely. Preserve player saves when content is updated; use stable IDs rather than display names as save keys.

## Accessibility and usability

- Clear objectives, compass/minimap orientation and readable interaction prompts.
- Adjustable text size, subtitles and control sensitivity.
- Colour is never the only way to communicate specimen identity or status.
- Pause at any time; avoid mandatory timed tasks in Explorer mode.
- Keyboard remapping where practical.
- Plain-language summary alongside advanced scientific terminology.
- Explain losses and mistakes constructively; allow replay without penalty.

## First playable vertical slice

The first release target is intentionally limited and testable:
1. One polished field area with a visible route from research camp to river/estuary.
2. A working player, camera, map/compass and field-tool interaction.
3. Three reviewed specimen profiles with distinct placeholder or generated 3D visuals.
4. Collect/observe workflow and persistent field journal.
5. One laboratory analysis interaction and Codex entries.
6. One complete research mission.
7. One Bio-Duel scenario with at least three meaningful choices, feedback and a results explanation.
8. Explorer and Student difficulty settings; Researcher mode can initially expose a clearly labelled advanced challenge.
9. A Windows build that has been tested in Unity Play Mode and as a standalone build.

## Definition of done

Do not call the demo complete until a tester can start a new session, follow the objective, collect a sample, inspect its record, complete the laboratory task, play the Bio-Duel scenario, save progress, quit and relaunch without losing the expected progress. Record any known limitations honestly.
