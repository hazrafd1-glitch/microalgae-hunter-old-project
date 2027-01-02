# BioVerse Progression and Evolution Prototype Setup

## New systems
- BioVerseEvolutionSystem.cs: data-driven evolution rules and eligibility checks.
- BioVerseCreatureSystem.cs: TryEvolveCreature updates the owned creature's species ID and saves the collection.
- BioVersePlayerProgression.cs: persistent Research Rank, Research XP and BioCredits.
- BioVerseBattleDemoController.cs: awards battle rewards and displays the result screen.

## Evolution setup
1. In Unity, create an asset via Assets > Create > Microalgae Hunter > BioVerse Evolution Catalog.
2. Add rules using exact species IDs from the assigned BioVerseCreatureCatalog.
3. Set fromSpeciesId, toSpeciesId, requiredLevel and requiredCopies.
4. The destination species ID must exist in the creature catalogue.
5. Call BioVerseEvolutionSystem.CanEvolve to display whether a creature qualifies.
6. Call BioVerseEvolutionSystem.TryEvolve with the owned creature instanceId to perform and save the evolution.

The evolution system does not invent missing evolution forms. It only changes to a destination ID that exists in the assigned catalogue. No rules are prefilled because the exact mapping between the existing 12 art forms and the catalogue species IDs must be verified first.

## Player progression setup
1. Add BioVersePlayerProgression to an active persistent scene object.
2. The battle demo attempts to find it automatically; it can also be assigned in the Inspector.
3. A completed battle awards:
   - Win: 100 Research XP and 50 BioCredits.
   - Draw: 50 Research XP and 20 BioCredits.
   - Loss: 35 Research XP and 15 BioCredits.
4. Research Rank increases when the current XP threshold is reached. Values persist using PlayerPrefs.

## Important
These systems are committed but have not yet been compiled or tested in Unity. Test in a copy of the active scene first. The battle demo still uses temporary OnGUI controls and automatic first-three team selection. Evolution rules need catalogue IDs to be configured before evolution can happen.
