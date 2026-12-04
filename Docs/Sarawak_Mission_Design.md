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
