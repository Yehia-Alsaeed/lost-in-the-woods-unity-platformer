# Lost In The Woods

A fully functional Unity 2D action-adventure platformer set in a corrupted forest. The player controls Scott through a compact, story-driven adventure built around platforming, combat, traps, pickups, checkpoints, dialogue, and seamless scene progression.

Across the game, Scott follows his companion Emma's guidance, survives corrupted enemies, collects crystals and medkits, and pushes through the forest toward a final boss confrontation with Grim. The project utilizes a robust object-oriented architecture with reusable prefabs, dynamic character controllers, scalable enemy behaviors, and state-driven UI.

## Tech Stack & Core Skills

- **Engine:** Unity 2D (2021 LTS)
- **Language:** C#
- **Game Engineering:** Object-Oriented Game Architecture, Component-Based Design, Prefab Reusability, Async Scene Management
- **Gameplay Systems:** Collision Detection, Custom Physics/Controllers, State Management, Trigger-Based Dialogue, Boss AI
- **UI & Tools:** TextMesh Pro, Unity Audio Manager

## Architecture & Game Mechanics

<img src="docs/assets/architecture.svg" alt="Lost In The Woods Unity gameplay architecture diagram" width="900">

**Core Systems & Key Scripts:**
- **Player Controller (`PlayerController.cs`):** Handles physics-based movement, jumping, ladder climbing, directional facing, and projectile shooting.
- **State Management (`PlayerStats.cs`, `levelmanager.cs`):** Manages health, lives, immunity frames (i-frames), healing, game-over states, and checkpoint-based respawning across levels.
- **Enemy & Hazard AI:** Employs polymorphic or modular behaviors for hazards. Includes `Villain.cs`, `WalkingEnemy.cs`, `EnemyProjectile.cs`, `ArrowTrap.cs`, and `Firetrap.cs`.
- **Boss Fight Logic (`GrimBoss.cs`):** Complex multi-state AI handling boss movement, attack cooldowns, projectile firing, damage receiving, and defeat sequences.
- **Dialogue & UI (`Dialogue.cs`, `UIManager.cs`):** Trigger-based dialogue system using TextMesh Pro for speakers, portraits, and text. UI Manager handles pause menus, restarts, and game-over screens.
- **Scene Progression (`SceneController.cs`):** Handles asynchronous scene transitions and level loading.
- **Companion AI (`EmmaFollow.cs`):** Companion-follow behavior synced to the player's movement direction.

## Controls & Gameplay

For a highly detailed breakdown of level flow, player mechanics, enemies, traps, pickups, UI, and scene progression, see the [Gameplay System Breakdown](docs/gameplay.md).

| Action | Input |
| --- | --- |
| Move left/right | Arrow keys or `A` / `D` |
| Jump | `Space` |
| Climb ladder | `E` or `Up Arrow` near a ladder |
| Shoot | `Enter` |
| Pause / resume | `Escape` |

## Project Structure

```text
Assets/
  Audio/              Music and sound effects
  Firetrap/           Trap animations and controllers
  Fonts/              Custom UI font assets
  Material/           Unity physics/rendering materials
  Prefabs/            Reusable gameplay objects (enemies, hazards, UI)
  Scenes/             Main menu and gameplay levels
  Scripts/            Gameplay, UI, enemy, trap, and player C# logic
  Sprites/            Characters, enemies, environment, UI, and item art
docs/
  gameplay.md         Gameplay guide and system breakdown
  assets/             Architecture diagram and documentation assets
```

## Requirements & Build

If you wish to build or play the project locally:
- **Requirements:** Unity `2021.3.10f1` (LTS) with the 2D workflow and TextMesh Pro package installed.
- Clone the repository and open the folder in Unity Hub to automatically restore packages from `manifest.json`.
- Open `Assets/Scenes/Main Menu.unity` and press Play. The build scenes include the Main Menu, SampleScene, Level 3, and Level 4.
