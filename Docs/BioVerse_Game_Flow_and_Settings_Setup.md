# BioVerse Game Flow and Settings Foundation

## Added

`Assets/BioVerseGameFlow.cs` is a reusable Unity runtime component that provides:

- Main-menu overlay with Play/Continue, Settings and Quit.
- Escape-key pause overlay with Resume, Settings and Return to Main Menu.
- Persistent master, music and SFX volume preferences.
- Graphics quality, fullscreen, VSync and display resolution settings.
- Mouse sensitivity and invert-Y preferences exposed through `BioVerseGameFlow.MouseSensitivity` and `BioVerseGameFlow.InvertMouseY`.
- A short controls guide and save-on-application-pause/quit.

Preferences are saved with PlayerPrefs. Unity documents PlayerPrefs as local preference storage, not encrypted secure storage; do not put account credentials or sensitive data in it. AudioMixer routing is not auto-created: assign music and SFX AudioSources in the Inspector, or later route them through dedicated AudioMixer groups for richer mixing.

## Unity integration required

1. Let Unity sync the latest branch and compile the script.
2. In the intended startup scene, create an empty GameObject named `BioVerseGameFlow` and add the `BioVerseGameFlow` component.
3. Assign the exact existing gameplay scene name to `gameplayScene` and the exact existing menu scene name to `mainMenuScene`. Do not create duplicate scenes just to match the example defaults.
4. For a startup menu overlay, enable `showMainMenuOnStart`. If the project already has a working main menu, leave this disabled and use the component for pause/settings only.
5. Assign the existing background-music AudioSource and SFX AudioSource if available. If left blank, master volume still works, but separate music/SFX sliders will not affect any source until one is assigned.
6. Ensure the startup and destination scenes are included in File > Build Profiles / Build Settings scene list.
7. Test Play, Escape pause/resume, settings persistence after stopping and restarting Play Mode, scene transitions, and display changes.

## Important limitations

- This is a reusable runtime foundation, not a finished art-directed main-menu scene. The OnGUI screen is a functional fallback; replace it later with the project's polished Canvas/UI Toolkit design.
- The controls guide is a default keyboard guide. Update it if the actual player input bindings differ.
- Mouse sensitivity is exposed as a shared static setting but is not automatically wired into every existing camera controller. The active look controller must read `BioVerseGameFlow.MouseSensitivity` and `BioVerseGameFlow.InvertMouseY`.
- Audio sliders need real assigned AudioSources. No copyrighted music or sound assets are bundled.
- Main menu/gameplay scene names must be checked against the actual project. The component does not create or rename scenes.
- The script has been committed but has not yet been compiled or play-tested in the user's Unity project.

## Next full-game systems

The remaining production checklist includes: final art-directed menu and HUD, camera/input integration, complete save slots and backup-safe progression, quest/missions, research/codex verification, cultivation simulation, creature ability/status-effect data, battle animations/VFX, accessibility, localization, controller support, audio design and mixing, performance/LOD, QA, build profiles, credits and legal notices. Online PvP, cloud saves and live events require separate backend/security work and are not implied by this component.
