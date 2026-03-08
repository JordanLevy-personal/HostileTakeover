# Hostile Takeover: Phase 3 Plan

## Goal

Phase 3 should turn the sandbox plus combat prototype into an actual round-based game loop.

The target behavior from the spec is:

- each wave lasts 60 seconds
- enemies continuously spawn during the wave
- when the timer ends, all remaining enemies are cleared
- time pauses
- a shop UI opens
- the player can start the next wave

## Main Features

### 1. Game Loop State Machine

Introduce a formal run-state machine for the core game flow.

Initial states:

- `Boot`
- `WavePlaying`
- `WaveCleanup`
- `Shop`
- `GameOver` placeholder for later

Why this matters:

- it gives each system a clear answer to "should I be running right now?"
- it prevents combat, spawning, and shop logic from overlapping incorrectly
- it creates a stable place to add future features like events, boss waves, and transitions

## 2. Wave Timer

Add a `GameManager` or `RunStateController` that:

- tracks wave number
- tracks remaining wave time
- starts at 60 seconds
- decrements only during `WavePlaying`

At wave end:

- stop enemy spawning
- destroy or despawn all active enemies
- drop their capital
- transition into `Shop`

## 3. Simple UI

Add the first minimal UI layer with:

- current capital text
- current wave number text
- current timer text
- shop panel shown only during `Shop`
- next wave button

This does not need to be pretty yet. The main goal is clarity and reliable flow.

## 4. Capital Display Wiring

Connect the existing `CapitalWallet` runtime model to the UI so capital changes are visible without relying on console logs.

## 5. Shop Stub

Before the full economy/shop implementation in Phase 4, Phase 3 can introduce the shell:

- a panel that opens between waves
- a next wave button
- placeholder layout for armaments and investments

This keeps the phase focused while still preparing the scene and code structure for the real shop.

## Proposed Script Areas

Likely new scripts:

- `RunStateMachine` or `RunStateController`
- `WaveRuntime`
- `HudPresenter`
- `ShopPanelController`
- `CapitalCounterView`
- `WaveTimerView`

Likely reused scripts:

- [CapitalWallet.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Runtime/CapitalWallet.cs)
- [EnemySpawner.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/EnemySpawner.cs)
- [EnemyRegistry.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Gameplay/EnemyRegistry.cs)
- [GameplayBootstrapper.cs](/Users/jordanlevy/GitHub/personal/active/games/HostileTakeover/Assets/Scripts/Bootstrapping/GameplayBootstrapper.cs)

## Manual Testing Goals for Phase 3

When Phase 3 is implemented, manual testing should confirm:

1. Starting Play enters the wave state automatically.
2. The timer counts down from 60.
3. Enemies spawn only during the wave.
4. At 0 seconds, enemies are cleared and the shop opens.
5. Capital remains available between waves.
6. Clicking `Next Wave` restarts the timer and enemy spawning.

## Design Notes

- Keep the state machine small and explicit.
- Keep UI logic separate from economy logic.
- Keep runtime models as plain C# where possible.
- Let MonoBehaviours act as presenters and world-facing adapters.
