# Syntax Realm

An educational roguelike set inside a crashed JVM. You fight enemies named after Java errors, pick up memory fragments, read journal entries, take quizzes, and push through procedurally generated dungeon rooms. Death sends you back to the hub where you can talk to NPCs, swap weapons, practice minigames, and try again.

Built with Unity 6.

## Requirements

You need Unity 6 installed. This project was made on **6000.3.10f1**. Any recent Unity 6 editor in the 6000.x line should work. If Unity asks to upgrade the project, let it finish before you do anything else.

For editing scripts you can use **JetBrains Rider** or **Visual Studio Code**. Both work fine with this repo.

**Rider:** Install the Unity support plugin if Rider does not pick it up on its own. In Unity go to Edit → Preferences → External Tools and set Rider as the external script editor. Open `gamething.slnx` from the project root, or double click a script in Unity and Rider should launch.

**VS Code:** Install the [Unity extension](https://marketplace.visualstudio.com/items?itemName=visualstudiotoolsforunity.vstuc) (`visualstudiotoolsforunity.vstuc`). Open the project folder in VS Code. The repo already has `.vscode` settings that point at the solution file.

You do not need Rider or VS Code to play the game. Unity alone is enough for that.

## Getting the project

Clone the repo and open the folder in Unity Hub.

```
git clone <your-repo-url>
```

In Unity Hub click **Add** and select the project folder. Unity Hub should detect Unity 6 automatically. Open the project and wait for the first import to finish. The Library folder gets created locally and is not in git, so the first open can take a few minutes.

## How to play in the editor

1. Open the scene `Assets/Scenes/SampleScene.unity`.
2. Press the Play button at the top of the editor.
3. On the main menu click **BEGIN RUN**.
4. Watch the opening dialogue, then move around in the hub. Walk up to the gate and press **E** to enter the dungeon.

That is the full loop. Clear rooms, fight enemies, unlock journal and codex entries, and when you die you return to the hub with your meta progress intact.

### Controls

| Action | Key |
|--------|-----|
| Move | WASD |
| Sprint | Shift (hold) |
| Dash | Space |
| Aim | Mouse |
| Zoom | Scroll wheel |
| Attack | Left click |
| Heavy attack | Right click |
| Sidearm pistol | E (when no interact prompt is showing) |
| Switch weapon | Y (hub only) |
| Talk / interact / enter gate | E (when the prompt is visible) |
| Build overview | Tab |
| Journal | J |
| Codex | C |
| Pause | P or Esc |
| Advance dialogue | E, Space, or click |
| Previous dialogue line | Q or Left Arrow |
| Start quiz with Liskov | E |
| Skip quiz | Esc |

There is an in game controls reference you can open from the pause menu as well.

### Easy mode

The main menu has an **Easy Mode** toggle. Turn it on if you want less damage taken and more damage dealt.

### Running tests

Open **Window → General → Test Runner** in Unity. Edit Mode tests run without entering Play mode. Play Mode tests need the Play button running. The test assembly is `SyntaxRealm.Tests`.

## How to build a standalone game

The editor scene list is empty by default, so you need to add the scene once before building.

1. Open **File → Build Profiles** (or **File → Build Settings** on older Unity 6 layouts).
2. Add `Assets/Scenes/SampleScene.unity` to the scene list. Make sure it is enabled and at index 0.
3. Pick your target platform (Windows, macOS, or Linux).
4. Click **Build** and choose an output folder, or **Build And Run** to launch it right away.

Unity writes the executable and a `*_Data` folder next to it. Ship both together. On Windows you get a `.exe`. On macOS you get an `.app` bundle.

Build output is ignored by git. Put builds somewhere outside the project if you do not want Unity cluttering the repo.

### Build tips

If the build opens to a blank screen, double check that `SampleScene` is in the build list and enabled.

Player progress saves to your platform's persistent data path (same as in the editor, just in a different folder on disk). **Reset Progress** on the main menu clears saved fragments, upgrades, journal unlocks, and quiz progress.

## Project layout

```
Assets/
  Scenes/           Main scene (SampleScene.unity)
  Scripts/          Game code (combat, rooms, UI, bosses, etc.)
  StreamingAssets/  JSON data for dialogue, quizzes, journal entries
  Tests/            Edit Mode and Play Mode tests
  Prefabs/          Enemy and object prefabs
ProjectSettings/    Unity version and project config
Packages/           Package manifest (Input System, Cinemachine, etc.)
```

Most gameplay content lives under `Assets/Scripts`. Data files that ship with the build sit in `Assets/StreamingAssets/Data/`.

## License

Add your license here before publishing the repo.
