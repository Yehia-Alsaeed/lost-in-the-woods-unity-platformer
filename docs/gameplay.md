# Gameplay Guide

Lost In The Woods is a compact 2D action-adventure platformer focused on forest traversal, enemy encounters, environmental hazards, support pickups, dialogue, checkpoints, and scene-based progression.

## Core Loop

1. Explore each forest scene and move through platforming sections.
2. Avoid traps and projectiles while managing health and lives.
3. Defeat enemies with shots, movement, and collision-based interactions.
4. Collect crystals and medkits to recover or gain temporary advantages.
5. Activate checkpoints and reach the finish point to progress to the next scene.
6. Survive the final encounter with Grim.

## Scene Flow

- `Main Menu`: starts the game, opens the credits panel, or exits the application.
- `SampleScene`: introduces the main player flow, including movement, support systems, checkpoints, enemies, pickups, and level completion.
- `Level 3`: expands the platforming and combat rhythm with additional hazards, enemy pressure, and pickups.
- `Level 4`: closes the game with the Grim boss encounter and final forest progression.

Scene transitions are handled by `FinishPoint.cs` and `SceneController.cs`. A finish point can either load the next enabled scene or load a named scene configured in the Unity Inspector.

## Player Mechanics

- `PlayerController.cs` handles horizontal movement, jumping, ladder climbing, directional facing, and shooting.
- The player can move with the arrow keys or `A` / `D`, jump with `Space`, climb ladders with `E` or `Up Arrow`, and shoot with `Enter`.
- `PlayerStats.cs` tracks health, max health, lives, immunity frames, hit reactions, healing, respawn, and game-over behavior.
- `HealthBar.cs` and related health bar behavior scripts keep the UI synchronized with the player's current health.
- `CameraFollow.cs` follows the player within configured scene bounds, while `CameraZoom.cs` supports a configurable zoom input.

## Combat

- Shooting spawns a bullet from the player fire point.
- Bullets destroy standard enemies tagged as `Enemy`.
- Bullets damage villains through the `Villain.cs` health system.
- Thorn Guardians resist bullets, but the player can defeat them by landing on their head trigger.
- Enemy and trap damage routes through `PlayerStats.TakeDamage`, which applies immunity frames, health loss, respawn, or game-over logic.

## Enemies And Bosses

- `WalkingEnemy.cs`: patrols horizontally, flips at walls or other enemies, and damages the player on contact.
- `Villain.cs`: detects the player within range, moves toward the player, attacks in close range, shows a health bar, and can be defeated after taking damage.
- `EnemyProjectile.cs`: moves active projectiles forward, damages the player through the shared enemy damage logic, then deactivates on collision or timeout.
- `GrimBoss.cs`: tracks the player, moves into attack range, fires projectiles on a cooldown, takes damage, and is destroyed when defeated.

## Traps And Hazards

- `Firetrap.cs` gives a visual warning by turning red, waits for its activation delay, then damages the player while active.
- `ArrowTrap.cs` reuses inactive arrow projectiles and fires them on a cooldown from a configured fire point.
- Spike, wall, and invisible wall objects define dangerous spaces, boundaries, or collision behavior across the scenes.
- Hazards are tuned with serialized Unity Inspector fields so timing, damage, projectile pools, and placement can be adjusted per scene.

## Pickups And Support Items

- `PowerUpCrystal.cs` temporarily increases the player's movement speed and jump height, plays a pickup sound, hides the crystal sprite, and removes the object after the boost window.
- `Medkit.cs` restores health only when the player is below maximum health, plays a healing sound, and removes the medkit after use.
- `CheckpointFlag.cs` records the latest checkpoint in `levelmanager.cs` so the player can respawn from the current recovery point after losing health.

## Dialogue, UI, And Audio

- `Dialogue.cs` displays trigger-based conversations with speaker names, dialogue text, and portrait images using TextMesh Pro UI.
- `EmmaFollow.cs` keeps Emma positioned near Scott and mirrors the player's facing direction.
- `UIManager.cs` controls the pause screen, game-over screen, restart flow, main-menu navigation, and quit behavior.
- `AudioManager.cs` provides shared music and sound-effect playback through scene-configured audio sources.

## Design Notes

The game is organized around small Unity MonoBehaviour components with Inspector-driven configuration. This keeps gameplay behavior modular: the player, UI, scene flow, enemies, traps, pickups, camera, dialogue, and audio systems can be tuned independently while still working together through Unity collisions, triggers, tags, scene loading, and serialized references.
