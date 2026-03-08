# Hostile Takeover: Phases 1 and 2 Summary

## Overview

The project currently has a playable code-first prototype covering:

- Phase 1: movement, arena bounds, enemy pursuit, enemy spawning
- Phase 2: auto-shooting, enemy health, enemy death, capital drops, capital pickup collection

The implementation started as a minimal runtime bootstrap, then Phase 2 refactored the code toward a more Unity-friendly architecture based on ScriptableObjects, runtime models, and pooling.

## Phase 1 Summary

Phase 1 established the sandbox:

- A top-down 2D player that moves with `WASD` or arrow keys
- A fixed arena with boundaries
- Enemies that spawn outside the arena and move toward the player
- A runtime bootstrap that assembles the basic scene objects if they do not already exist

Key scripts:

- [GameplayBootstrapper.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Bootstrapping/GameplayBootstrapper.cs)
- [ArenaBounds.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/ArenaBounds.cs)
- [PlayerMover.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/PlayerMover.cs)
- [EnemySpawner.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/EnemySpawner.cs)

## Phase 2 Summary

Phase 2 added combat and the first economic loop:

- The player auto-targets the nearest enemy
- Projectiles are updated centrally instead of using Rigidbody bullets
- Enemies have health and die when damaged enough
- Dead enemies spawn capital pickups
- The player collects capital by touching those pickups

Key scripts:

- [PlayerShooter.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Combat/PlayerShooter.cs)
- [ProjectileManager.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Combat/ProjectileManager.cs)
- [EnemyActor.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/EnemyActor.cs)
- [CapitalDropSpawner.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Economy/CapitalDropSpawner.cs)
- [CapitalPickup.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Economy/CapitalPickup.cs)
- [PlayerCollector.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Economy/PlayerCollector.cs)

## Architecture Introduced in Phase 2

### ScriptableObjects

Gameplay tuning has been moved toward `ScriptableObject` definitions in:

- [GameplayDefinitions.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Definitions/GameplayDefinitions.cs)
- [GameplayDefinitionsProvider.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Definitions/GameplayDefinitionsProvider.cs)

These definitions hold reusable editable data like:

- arena sizing
- player movement stats
- enemy stats
- spawner settings
- weapon/projectile values
- capital pickup values

### Runtime Models

Plain C# runtime models hold live run state and rules:

- [CapitalWallet.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Runtime/CapitalWallet.cs)
- [PlayerCombatRuntime.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Runtime/PlayerCombatRuntime.cs)

These are not scene components. They are used by Unity components instead of being tied directly to GameObjects.

### Pooling

Reusable gameplay objects are now pooled:

- [ComponentPool.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/Pooling/ComponentPool.cs)

Current pooled object categories:

- enemies
- projectiles
- capital pickups

### Registry

Enemy targeting and projectile collision use a central enemy registry:

- [EnemyRegistry.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/EnemyRegistry.cs)

This avoids each projectile or shooter having to search the whole scene repeatedly.

## Current Limitations

The prototype is still intentionally simple. It does not yet include:

- wave timer / round loop
- shop UI
- next wave flow
- passive investment system
- visible capital UI counter
- player health / lose condition
- state machine for the run loop

## Recommended Next Step

Phase 3 should focus on the main game loop:

- wave timer
- wave cleanup
- pause/shop state
- visible UI for capital and timer
- transition into the next wave
