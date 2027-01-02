# BioVerse Missions and Battle Status Effects

## New systems

- `BioVerseMissionSystem.cs`: data-driven mission definitions, saved progress and one-time reward claims.
- `BioVerseMissionBoard.cs`: temporary in-game mission board; press `J` to open/close.
- `Assets/Editor/BioVerseMissionCatalogBuilder.cs`: Unity menu command that generates eight starter missions.
- `BioVerseBattleEngine.cs`: Poisoned, Slowed and Burning effects. Toxin Burst applies poison, Photon Lance applies slow, and Bloom Overdrive applies burn when the target is not guarding. Effects tick at the beginning of a turn while the affected creature is active.
- `BioVerseBattleDemoController.cs`: shows status and records successful Bio-Duel wins for missions.
- `BioVerseCreatureSystem.cs`: creature collection records CollectCreature progress.

## Unity setup

1. Pull the latest `feature/bioverse-cross-platform-roadmap` branch and allow Unity to compile.
2. In Unity, run `Microalgae Hunter > BioVerse > Generate Starter Research Missions`.
3. Confirm `Assets/Resources/BioVerseMissionCatalog.asset` appears. This asset is generated locally by the editor command; committing the builder does not itself create the asset.
4. Add `BioVerseMissionSystem` to the persistent game systems object. Assign the generated mission catalog and the existing `BioVersePlayerProgression` component.
5. Add `BioVerseMissionBoard` to an active scene object and assign the same mission system. Press `J` during Play Mode.
6. Ensure there is only one active mission system and one persistent player progression object.

## Objective event integration

`CollectCreature` and `WinBattle` are connected in the current code. Other objective types are exposed for future game systems; call the mission component when the real event succeeds:

- `Record(BioVerseMissionObjective.ScanSample, sampleId)` after a sample has actually been scanned and analysed.
- `Record(BioVerseMissionObjective.ExploreZone, zoneId)` once when a new survey zone is discovered.
- `Record(BioVerseMissionObjective.UpgradeLab, upgradeId)` only after a lab upgrade is purchased and applied.
- `Record(BioVerseMissionObjective.CultivateHarvest, cultureId)` only after a successful culture harvest.

Do not increment these from button clicks that merely open a screen or from failed actions.

## Status effect rules

- Toxin Burst: poison damage for two active turns.
- Photon Lance: reduces speed for two active turns.
- Bloom Overdrive: burn damage for two active turns.
- A guarding target resists the status application.
- Status effects are prototype balance values and should be play-tested and tuned.

## Verification status

These files have been committed to GitHub. They have not yet been compiled or play-tested in the Unity project. The mission catalog asset must be generated in Unity, and the mission board/system must be attached and assigned in the Inspector before they appear in-game. The current OnGUI mission board is a functional prototype, not the final polished UI.
