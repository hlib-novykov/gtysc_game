# Зубна фея на мілині

A Ukrainian-language 2D pixel-art adventure. Zinaida, a tooth fairy posing as a social worker, visits the Zubenko household with a quota of one hundred teeth before dawn.

[Play the WebGL release](https://hlib-novykov.github.io/gtysc_game/)

## Play

Choose **Нова гра** to start or **Продовжити** to load an available save.

| Control | Action |
| --- | --- |
| WASD or arrow keys | Move |
| E | Interact when the prompt appears |
| Space or Enter | Advance dialogue |
| Esc | Pause during room exploration |
| Mouse | Double-click Desktop apps and use minigame controls |

The first day starts in the corridor. Follow the opening monologue into the kitchen, talk to Lida and Paraska, return to the kitchen for Lida and Sofiika, then find Gena beside the living-room TV. The TV has its own dialogue. The computer opens the Desktop hub, where three minigames are available.

- **Catch the cat** (`Catch the virus` scene) — block hexes to cut off every escape route. The board resets if the target escapes.
- **Pipes** — rotate sections to connect the endpoints and start the flow. A failed connection generates another board.
- **Count the teeth** (`Multiply` scene) — pair numbers so the sum of their products matches the displayed target.

A win returns to the Desktop and records a story flag. The evening dialogue requires all three wins and triggers on return to the living room. The script then leads into the nighttime rooms, the pursuing grandmother and the final corridor dialogue.

## Current release and verification

The Pages release was verified against the merge of [playtest PR #2](https://github.com/hlib-novykov/gtysc_game/pull/2), commit `13f5eb9`. The published build was played through the opening, the daytime conversations, all 14 authored Paraska lines, the TV interaction and all three minigame wins.

Two issues were reproduced in that build. A hint that closes the cat's last escape route can require another action to register the win. The Desktop return icon is clipped at the left edge and did not respond in the walkthrough. That stopped verification before the evening dialogue, night chase and final corridor. Follow-up source fixes are pending runtime verification and are outside the published release.

The images under [docs/redesign-screenshots](docs/redesign-screenshots/) are historical art previews from the redesign.

## Project layout

The Unity project is [Src/gtysc](Src/gtysc/). Its editor version is **6000.0.58f2**. The project uses URP 2D, Cinemachine, Unity Input System, TextMesh Pro, Ink and VContainer. Package versions are pinned in the [Unity package manifest](Src/gtysc/Packages/manifest.json) and lockfile.

| Path under `Src/gtysc/Assets` | Contents |
| --- | --- |
| `Scenes/Core` | Bootstrap and main menu |
| `Scenes/Levels/Day1` | Day and night versions of the playable rooms |
| `Scenes/Levels/Test`, `Scenes/Levels/Template` | Test and authoring scenes |
| `Scenes/MiniGames` | Desktop and the three minigames |
| `Scripts/Core`, `Scripts/Systems`, `Scripts/Features` | Dependency injection, shared game services and gameplay |
| `Data/Dialogue` | Ink sources and the compiled JSON played by Unity |
| `Art`, `Audio`, `Prefabs` | Visual and audio assets and reusable scene objects |
| `WebGLTemplates/Responsive` | Browser wrapper and responsive 16:9 player layout |

Start Unity play sessions from `Assets/Scenes/Core/Bootstrap.unity` so the global services are initialized. The normal scene order and included scenes are recorded in [EditorBuildSettings.asset](Src/gtysc/ProjectSettings/EditorBuildSettings.asset).

The global VContainer scope provides shared services. Scene scopes inject the scene components, and level changes are coordinated through `GameEvents.Level`. WebGL saves use PlayerPrefs. The standalone save manager writes JSON under Unity's persistent data path. Both include story flags and fired trigger IDs. See the [story trigger guide](Src/gtysc/Assets/Scripts/Features/Story/README.md) for dialogue and progression wiring.

## CI and release

The [WebGL workflow](.github/workflows/unity-build-webgl.yml) runs for pushes and pull requests targeting `main` and uploads the `WebGL-Build` artifact. Its Unity test runner step is currently disabled. The [deployment workflow](.github/workflows/unity-deploy-webgl.yml) publishes the artifact from successful `main` push builds to `gh-pages`.

For dialogue changes, keep each `.ink` source and its matching compiled `.json` together. Preserve Unity `.meta` files when editing or moving assets so references resolve. The repository is licensed under the [MIT License](LICENSE).
