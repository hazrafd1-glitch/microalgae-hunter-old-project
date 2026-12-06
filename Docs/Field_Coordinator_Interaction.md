# Field Coordinator Interaction

## Implemented in source

The optional Sarawak Field Coordinator contract panel now pauses the expedition while it is open. Opening the panel stores the current time scale and cursor state, pauses gameplay, and releases the cursor. Pressing E closes the panel and restores the previous time scale, cursor lock mode and cursor visibility.

The panel remains visible while gameplay is paused. The nearby interaction prompt is hidden during other paused states. If the coordinator component is disabled or removed while its panel owns the interaction, cleanup closes the panel and restores the saved game/cursor state.

Contract acceptance and reward controls remain keyboard-driven:
- E — open/close the coordinator panel
- 7 — accept Living River Survey
- 8 — accept Microalgae Baseline
- C — claim completed rewards

This is a source-level interaction improvement. It does not add mouse-clickable contract buttons, voice acting, final NPC art or a persistent economy.

## Unity Play Mode regression checks

1. Approach Nara, press E, and verify the expedition clock and wildlife movement pause while the contract panel remains visible.
2. Press 7 or 8 while paused and verify the selected contract is accepted without unpausing gameplay.
3. Press C after completing a contract and verify its reward can be claimed while the panel is open.
4. Press E to close; verify the previous time scale and cursor lock/visibility are restored.
5. Repeat with the cursor initially visible/unlocked and confirm the original state is restored.
6. Disable or destroy the coordinator while its panel is open; verify the panel closes and gameplay/cursor state is restored.
7. Verify the nearby E prompt is hidden while another pause screen is active and reappears during normal exploration.
8. Check panel layout at 1280×720 and 1920×1080.

Do not mark these tests passed based on source inspection alone; run them in Unity Play Mode.
