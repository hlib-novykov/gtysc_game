# Story triggers

`StoryTrigger` checks its conditions while the player is in range, shows its visual cue and runs its actions when the player presses E. `AutoStoryTrigger` starts on player collider entry and supports an optional delay. Both can be marked `oneTimeOnly`. Use a unique `triggerID` for each independently tracked interaction.

## Scene setup

1. Add the trigger and a 2D trigger collider to the scene. Place the collider where it can overlap the player’s foot collider, including at spawn for arrival dialogue.
2. Choose whether the trigger starts enabled and whether it fires once. Assign the existing visual cue for an E interaction.
3. Add conditions and actions in the trigger Inspector. Actions execute in the order listed.
4. For `StartDialogueAction`, assign the compiled Ink JSON TextAsset. Keep the source and JSON together. The dialogue manager advances linear Ink and currently has no choice-selection UI.

The available conditions check one flag, the absence of a flag, all listed flags, or any listed flag. Actions start dialogue, set or clear a flag, request a scene transition, or enable or disable a registered interactive trigger. Scene transitions use a scene name and, when required, a named `Respawn` transform. Use the corresponding scene's existing wiring as a reference.

## First-day progression

| Event | State or interaction |
| --- | --- |
| Enter the day corridor for a new game | `day1_opening_monologue` fires at spawn |
| Talk to Paraska | `boss_talk` enables later kitchen and Gena interactions |
| Speak to Gena | `gena_talk1` enables his second conversation |
| Win a minigame | Sets `minigame_catch_completed`, `minigame_pipes_completed`, or `minigame_multiply_completed` |
| Return from Desktop after three wins | `office_night1_evening_gena` plays once at `FromDesktop` |
| Reach the final corridor trigger | `night1_final` starts the final Ink dialogue |

`StoryManager` is the runtime interface for flags and trigger state. `StoryState` stores active flags and fired IDs, and the platform save managers persist them with the player's progress. A new game resets both. The sample constants in `StoryFlags.cs` are separate from the live IDs authored in the scene data. Check the relevant scene and action before adding a new condition.
