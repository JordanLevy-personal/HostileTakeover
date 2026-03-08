# Unity 2D Roguelike Bullet Hell - AI Coding Skill & Guidelines

## Core Architecture
* **Object Pooling is Mandatory:** NEVER instantiate or destroy bullets during gameplay. Use a robust Object Pool pattern for all projectiles, enemies, and floating text.
* **ScriptableObjects for Data:** Use ScriptableObjects to define enemy stats, bullet patterns, weapon types, and roguelike run modifiers. Keep logic and data strictly separated.
* **State Machines:** Use finite state machines (FSM) for enemy AI and boss attack phases.

## Bullet Hell Physics & Performance
* **Avoid Unity Physics for Bullets:** Do not use `Rigidbody2D` dynamic physics for bullets. Update bullet positions manually via transform math in a centralized manager (e.g., `BulletManager.cs`) to handle thousands of entities efficiently.
* **Collision Detection:** Use simple distance checks (Circle/Radius overlap math) or `Physics2D.OverlapCircleNonAlloc` instead of complex polygon colliders for projectiles.
* **Structs over Classes:** Use `structs` for temporary projectile data to avoid garbage collection (GC) spikes during heavy bullet waves.

## Roguelike Mechanics
* **Modular Upgrades:** Design player abilities and upgrades using the Strategy Pattern or Decorator Pattern so they can stack infinitely and synergize cleanly. 
* **Deterministic RNG:** Use a seeded random number generator for level generation and drop tables so specific runs can be recreated and debugged.

## Coding Standards (C# / Unity)
* Write modular, highly decoupled C# code. 
* Avoid `Update()` methods on individual bullets; batch their updates via a single manager script.
* Use standard C# naming conventions: PascalCase for classes/methods, camelCase for local variables, and _camelCase for private fields.

Don't use test driven development for this project at this stage as we are iterating quickly.

Also, assume I know nothing/very little about Unity when asking me questions about technical details, design decisions. I am learning about unity and need your help to explain concepts as we develop.
