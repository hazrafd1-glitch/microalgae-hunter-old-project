# BioVerse Companion and Collection Progression — Implementation

## Implemented in this branch
- Each collected individual receives its own instance ID, companion name, temperament, individual trait, potential rating, preferred habitat and care-session count.
- Duplicate individuals of the same species are allowed and independently saveable.
- Care sessions improve bond; bond is tracked per individual.
- Companions can be renamed through the collection API.
- The collection counts distinct species separately from total owned individuals.
- Evolution validates the next catalogue entry, level, bond and research-credit cost, then spends credits through the island economy.
- One-time milestones are defined at 5, 10, 20, 30, 50, 75 and 100 distinct species, with research-credit and decoration rewards.
- Island economy exposes safe research-credit spending.

## Integration limits
These scripts are gameplay data/backend. They do not automatically create UI, creature prefabs, island buildings, habitat visuals, animations or scene objects. Add BioVerseCollectionMilestoneSystem to a scene object and assign collection and island systems (or allow its Awake lookup to find them). Call CheckMilestones() after a successful collection event so rewards unlock immediately; Start() also checks once on scene start.

The 100-species catalogue builder still creates review-marked placeholder profiles. It must be run in Unity using the menu item Microalgae Hunter / BioVerse / Generate 100-Species Catalog. Scientific facts, evolution chains, strengths, weaknesses, abilities and art still require verified content and production integration.

## Design safeguards
- Fictional battle powers are labelled as game abilities inspired by biology, not real biological effects.
- Scientific applications should use careful language such as studied for or research into potential applications.
- Game rarity is not scientific rarity or conservation status.
- No companion is permanently lost because a player takes a break.
- Milestones are permanent one-time rewards and do not require daily login.

## Companion panel
A lightweight in-game companion roster and care panel is provided in Assets/BioVerseCompanionPanel.cs. Attach it to the same GameObject as BioVerseCreatureCollection (or another active scene object; it searches for the collection). It displays each owned individual, bond, level, personality and care stats, and exposes care, training and bond actions. This is a first functional IMGUI panel, not the final polished UI art direction.
