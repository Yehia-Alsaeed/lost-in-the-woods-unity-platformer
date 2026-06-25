# Lost In The Woods

Lost In The Woods is a Unity 2D action-adventure platformer set in a corrupted forest. The player controls Scott, navigates multi-stage platforming levels, survives traps and enemies, collects support items, follows Emma's guidance, and progresses toward a final confrontation with Grim.

The project is built as a complete Unity game prototype with scenes, prefabs, sprites, audio, UI, character controllers, enemy behavior, pickups, traps, checkpoints, and boss combat.

## Features

- Multi-scene Unity 2D platformer with a main menu and level progression.
- Player movement with keyboard controls, jumping, climbing, directional facing, and shooting.
- Health, lives, damage immunity, respawn, and game-over handling.
- Checkpoint system for level recovery.
- Enemy systems for patrol enemies, villains, projectiles, arrow traps, fire traps, spikes, and a Grim boss encounter.
- Collectible power crystals that temporarily boost movement speed and jump height.
- Medkits that restore player health.
- Dialogue system using TextMesh Pro UI, speaker names, portraits, and trigger-based conversations.
- Camera follow and zoom helpers.
- Pause, resume, restart, quit, and main-menu navigation.
- Audio manager for music and one-shot sound effects.

## Controls

| Action | Input |
| --- | --- |
| Move left/right | Arrow keys or `A` / `D` |
| Jump | `Space` |
| Climb ladder | `E` or `Up Arrow` near a ladder |
| Shoot | `Enter` |
| Pause / resume | `Escape` |

Some controls are configured through Unity Inspector fields and the project input settings.

## Project Structure

```text
Assets/
  Audio/              music and sound effects
  Firetrap/           trap animations and controllers
  Fonts/              custom UI font assets
  Material/           Unity materials
  Prefabs/            reusable gameplay objects
  Scenes/             main menu and gameplay levels
  Scripts/            gameplay, UI, enemy, trap, and player logic
  Sprites/            characters, enemies, environment, UI, and item art
  TextMesh Pro/       TextMesh Pro runtime resources used by UI/dialogue
Packages/
  manifest.json       Unity package dependencies
ProjectSettings/
  ProjectVersion.txt  Unity editor version and project settings
```

## Key Scripts

- `PlayerController.cs`: movement, jumping, ladder climbing, facing direction, and shooting.
- `PlayerStats.cs`: health, lives, immunity frames, respawn, healing, and game over.
- `levelmanager.cs`: checkpoint-based respawning.
- `UIManager.cs`: game-over UI, pause menu, restart, main menu, and quit actions.
- `SceneController.cs`: async scene progression and named scene loading.
- `Dialogue.cs`: trigger-based dialogue UI with speakers, portraits, and dialogue lines.
- `EmmaFollow.cs`: companion-follow behavior synced to the player direction.
- `Villain.cs`, `WalkingEnemy.cs`, `EnemyProjectile.cs`, `ArrowTrap.cs`, `Firetrap.cs`: enemy and hazard behavior.
- `GrimBoss.cs`: boss movement, attack cooldown, projectile firing, damage, and defeat behavior.
- `PowerUpCrystal.cs` and `Medkit.cs`: player support pickups.

## Requirements

- Unity `2021.3.10f1`
- 2D Unity workflow
- TextMesh Pro package

The project was created with Unity `2021.3.10f1`. Opening it with the same LTS version is recommended to avoid asset reimport or package upgrade changes.

## How To Run

1. Clone the repository.
2. Open the folder in Unity Hub with Unity `2021.3.10f1`.
3. Let Unity restore packages from `Packages/manifest.json`.
4. Open `Assets/Scenes/Main Menu.unity`.
5. Press Play.

The enabled build scenes are:

```text
Assets/Scenes/Main Menu.unity
Assets/Scenes/SampleScene.unity
Assets/Scenes/Level 3.unity
Assets/Scenes/Level 4.unity
```

## Repository Notes

Unity-generated folders such as `Library/`, `Logs/`, `Temp/`, and `UserSettings/` are intentionally excluded. Unity recreates them when the project is opened locally.
