# BioVerse — Player vs Player (PvP) and Long-Term Game Foundation

Status: implementation specification for the existing Unity project. This document defines the intended multiplayer experience; it does not claim that online networking is already implemented.

## Core answer: yes, one real player can battle another real player

BioVerse is designed to support **1 player vs 1 player online**. Each player controls a team of three owned microalgae-inspired creatures. This is not a scientist avatar fighting another scientist with guns: the scientists explore, research and command their creature teams.

### Match modes
1. **Friendly Duel (1v1):** invite a friend, no rating loss, optional rematch.
2. **Ranked Bio-Duel (1v1):** matchmaking, seasonal tiers, rating, fair team rules.
3. **Research Challenge:** asynchronous challenge against another player's saved team (a later, lower-network-cost mode).
4. **Co-op Expedition (later):** two players explore a biome and investigate rare strains together.
5. **Tournament / Guild League (later):** scheduled brackets and team-based community competition.

## Battle rules

- Each player enters with 3 creatures and chooses their lead creature.
- Turn-based, simultaneous planning is preferred: both players choose one action within a short decision window, then actions resolve using speed and priority. This reduces latency advantage and makes battles tactical.
- Each creature has health, energy, speed, defence, research-derived traits and up to 4 abilities.
- Each turn: use an ability, switch creature, or use a limited tactical item. Switching costs the turn unless a specific ability permits a free switch.
- A creature is defeated at zero health. The match ends when all 3 creatures on one side are defeated.
- No pay-to-win stats. Ranked mode uses normalized competitive stats or tightly capped level bands; collection rarity must not guarantee victory.
- Disconnect handling: short reconnect window, then forfeit; never silently award a win during a temporary network interruption.
- Server/host validates actions, turn order, match result and ranked rating. The client must not be trusted to award itself wins or currency.

## Make species matter

The real organism inspires the design, but game abilities are explicitly fictional. Examples:
- **Chlorella-inspired:** resilient support, recovery and protective biofilm-style shield.
- **Arthrospira/Limnospira-inspired:** flexible control, momentum and multi-hit spiral attacks.
- **Haematococcus-inspired:** stress-response burst, antioxidant-themed protection and a dramatic red-pigment ultimate.

Do not state that fictional combat abilities are real biological effects. Keep scientific facts in the Codex separate from battle mechanics.

## The long-term player loop

EXPLORE island → scan water → collect samples → identify species → unlock a creature → cultivate and care for it → train and evolve it → build a 3-creature team → duel other players → earn research rewards → upgrade the lab/sanctuary → access new biomes and expeditions.

### Long-term progression
- **Research Rank:** unlocks new survey tools, biomes and research facilities.
- **Creature Bond:** grows through care and use; unlocks cosmetic expressions and alternate ability choices, not overpowering stats.
- **Evolution:** species-specific forms with distinct silhouettes and abilities. Evolution must not be just a scale increase or recolour.
- **Sanctuary / Lab:** upgrade culture stations, storage, microscope, photobioreactors and habitat facilities.
- **Collection mastery:** discover strains, complete habitat sets and research milestones.
- **Seasons:** themed expeditions, cosmetic rewards and rotating challenges. Core species and essential progression must not be permanently missable.
- **Social play:** friend list, friendly duels, team showcases, trading only after anti-scam and duplication safeguards exist.

## Build order — large vision, playable milestones

### Foundation (first playable release)
- Stable island exploration and scientist controller.
- Working scan / sample / identify / collect loop.
- Persistent creature collection and save/load.
- Three fully usable starter species with distinct combat roles.
- Local 3v3 battle prototype against AI.
- Lab cultivation and meaningful research progression.
- Clear main menu, Codex, team screen and battle results.

### Online PvP release
- Choose and integrate a maintained Unity networking solution.
- Account identity, lobby, friend invite and matchmaking.
- Server-authoritative match state, reconnect and anti-cheat checks.
- Friendly 1v1 first, then ranked 1v1 after match stability and balance testing.
- Cross-platform support only after input, performance and account flows are validated.

### Live world expansion
- Add species through data-driven catalogues; do not require a unique custom model for every species immediately.
- Add biomes, expeditions, seasonal challenges, tournaments and co-op.
- Expand creature families and evolution lines while preserving recognisable microalgae morphology.

## Technical guardrails for the current project

- Extend the existing BioVerse creature catalog/collection system rather than creating a parallel incompatible inventory.
- Keep single-player playable when online services are unavailable.
- Keep authoritative battle rules separate from UI and animation.
- Save player collection, creature progression, research rank and sanctuary upgrades with versioned data migration.
- Never store account secrets or trust client-side currency / rating changes.
- Do not claim online PvP is live until two separate Unity clients can connect, complete a match, reconnect appropriately and receive the same validated result.

## Definition of a successful PvP test

Two different player clients join one lobby, each selects three owned creatures, complete a full match with consistent turn order and health on both clients, disconnect/reconnect is handled, and both clients receive the same result. A local AI match is not evidence of online PvP.
