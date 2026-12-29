# Project onboarding

This is a Godot 4 C# game template with a main menu, settings, save data, audio management, overlays, scene transitions, and tutorials.

## Project setup

### Customize the template

Run this from Bash before renaming or restructuring the project:

```bash
./replace-godot-template.sh
```
## Project structure

| Path | Responsibility |
| --- | --- |
| `audio/` | Music players and audio-bus volume control. |
| `game/` | Gameplay scene, pause menu, saves, and tutorials. |
| `menu/` | Main menu, settings, overlay stack, and scene navigation. |
| `vfx/transition/` | Full-screen scene transition animation. |
| `assets/`, `audio/`, `theme/` | Art, audio, and shared visual resources. |
| `project.godot` | Godot project configuration and autoload registration. |
| `export_presets.cfg` | Windows, macOS, and Linux export presets. |

## Runtime architecture

These nodes are registered as autoloads in `project.godot`:

- `SettingsManager` persists settings and applies volume and fullscreen changes.
- `AudioPlayer` owns the title, gameplay, and death music players, and plays a default click SFX on `BaseButton` presses (opt out with the `NoDefaultClickSfx` group).
- `UiOverlayManager` maintains the stack of menus shown while the game is paused.
- `MenuManager` coordinates common menu actions.
- `SaveManager` persists save data, including completed tutorial identifiers.
- `SceneTransitionManager` owns the reusable full-screen transition effect.

Menus should use the managers for cross-scene behavior. Use `UiOverlayManager` for pause/settings overlays, `MenuManager` for common menu actions, `AudioPlayer` for music changes, and `SceneTransitionManager` for scene changes.

## Adding a tutorial

1. Add a member to `TutorialSceneType` in `game/tutorial/Tutorial.cs`.
2. Add a `Tutorial` node to the scene that owns the tutorial.
3. Set its `TutorialSceneType` and `ButtonsRelevantToTutorial` exports in the Inspector.
4. Add `TutorialEvent` children in the order they should be shown.
5. Configure each event's text, highlighted areas, buttons, and optional Continue button.
6. Connect the relevant gameplay/button signal to `OnTutorialCompletionEventReceived`.

Tutorial events run sequentially in scene-tree order. An event with no highlighted target still needs an external completion signal; otherwise the tutorial waits for that event indefinitely.

## Add a new setting

1. Add an exported field with a default value to `menu/settings/Settings.cs`.
2. Load, update, and expose the value through `SettingsManager.cs`.
3. Apply the setting immediately in its update method.
4. Add the matching control and signal connection to `SettingsMenu.tscn` and `SettingsMenu.cs`.
5. Persist changes through `SettingsManager`, not by modifying the resource directly from the UI.

Settings are stored in Godot's per-user `user://Settings.tres` file.

## Add new save data

1. Add an exported field with a default value to `game/save/SaveData.cs`.
2. Add manager methods for reading and changing the value in `SaveManager.cs`.
3. Save the resource after changes using `SaveSaveDataToFile()`.
4. Keep UI and gameplay code behind the manager API. `SaveManager.SaveData` returns a duplicate snapshot rather than the live resource.

Save data is stored in Godot's per-user `user://SaveData.tres` file.

## Add a new scene to transition to

1. Create the scene and attach its C# script.
2. Follow the existing pattern by adding a static `PackedScene` reference in the scene script.
3. Start navigation with `SceneTransitionManager.Instance.TransitionScene(...)`.
4. Use `MenuManager` and `UiOverlayManager` for menus instead of adding duplicate overlay or pause logic to the scene.
5. Add the scene as the main scene in `project.godot` only if it should become the application entry point.
