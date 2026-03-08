# Hostile Takeover: Game Vision and Iteration Guide

## Purpose of This Document

This document is the carry-forward brief for future sessions. It captures:

- the soul of the game
- the fantasy and player tension we are trying to create
- the current MVP direction
- the longer-term design direction
- the way we want to iterate on the project

If a future session needs to understand what `Hostile Takeover` is trying to become, this is the first document to read.

## Core Identity

`Hostile Takeover` is a capitalism-themed action roguelike that blends:

- the immediate survival pressure and screen-filling combat rhythm of `Vampire Survivors`
- the economic snowball and long-term planning mindset of `Victoria 3`
- the build-shaping, compounding-choice feel of a roguelike deckbuilder

The player fantasy is not just "survive the wave." It is:

`survive while building an economy that eventually outgrows the danger`

This is the core emotional loop:

- early on, the player feels weak and under pressure
- every purchase hurts because capital is scarce
- survival upgrades help immediately but do not compound
- investment choices are dangerous because they leave the player exposed
- if the player survives the weak period, the economy begins to snowball
- later waves feel like the payoff for earlier risk

The game should feel like a hostile market simulation disguised as an arena survival game.

## The Soul of the Game

At its heart, `Hostile Takeover` is about the tension between:

- short-term survival
- long-term compounding value

That tradeoff matters more than any single weapon, enemy, or UI detail.

The most important design question in the project is:

`Do I spend now to stop dying, or do I invest now so I can dominate later?`

That is the game's thesis.

If a future feature is cool but does not strengthen that tension, it should be treated with skepticism.

## Thematic Direction

The game is explicitly capitalism themed.

This means the vocabulary, progression, and upgrade logic should reflect economic language and systems:

- capital
- investments
- bonds
- returns
- portfolios
- production
- dividends
- speculative bets
- leverage
- growth versus liquidity

The theme should not just be cosmetic. The systems should feel like financial strategy:

- choosing between immediate liquidity and future yield
- building a run around compounding
- accepting early weakness to create later dominance
- shaping a run through economic identity as much as combat identity

## What "Deckbuilder" Means Here

The project is not necessarily a literal card game in the MVP.

For now, "deckbuilder" means:

- the player is offered repeated meaningful choices
- those choices stack into a build
- synergies matter
- early picks shape later possibilities
- the run is defined by a growing portfolio of interacting systems

In other words, the game should have deckbuilder structure even if it does not yet have cards.

Possible future interpretations:

- actual card-like shop offerings
- a portfolio or policy board instead of cards
- upgrade drafting between waves
- investment instruments that function like deckbuilding archetypes

The important thing is not the visual metaphor. The important thing is the compounding choice architecture.

## MVP Gameplay Direction

The current MVP direction is a minimalist top-down arena survival game.

### Current high-level loop

- the player moves around a fixed 2D arena
- enemies continuously spawn and chase the player
- the player auto-fires at the nearest enemy
- enemies drop capital pickups when they die
- the player gathers capital by physically moving over drops
- waves run for a fixed duration
- at wave end, the game pauses for a shop/investment decision
- the player allocates capital between immediate power and long-term investments

### Why this MVP is correct

This structure tests the core thesis quickly:

- combat pressure creates scarcity
- scarcity makes spending decisions meaningful
- wave breaks create a clean choice cadence
- investments can visibly snowball from one wave to the next

It is intentionally simple so we can validate the economic tension before adding too much content.

## Core Design Pillars

Future features should support these pillars.

### 1. Economic Tension First

The central drama is economic, not purely mechanical. Combat exists to pressure the player into hard financial decisions.

### 2. Compounding Should Feel Real

Early investment choices should create noticeable later payoff. A successful investment strategy should feel like a genuine snowball, not a tiny background modifier.

### 3. Risk Must Be Felt Immediately

Investment decisions should be uncomfortable in the moment. If they are always obviously correct, the core tension disappears.

### 4. Builds Should Have Identity

Runs should feel different based on what the player prioritized:

- militarized early aggression
- debt-fueled greed
- steady compounding
- fragile speculative scaling
- defensive conservation into macro snowball

### 5. Clarity Over Complexity

The game can eventually become deep, but the player should understand why they won or lost a run. Economic systems should be legible enough to support experimentation.

### 6. Every New System Should Create Better Decisions

We are not adding systems for volume. We are adding systems when they produce more interesting tradeoffs.

## Core Player Questions

The run should repeatedly force the player to answer questions like:

- Should I buy damage now or income later?
- Should I restore health or double down on greed?
- Am I trying to survive this wave, or build a better next wave?
- Is this the time to stabilize, or the time to speculate?
- Did I over-invest and leave myself too weak?
- Did I play too safe and fail to scale?

If the game keeps producing these questions, it is on the right path.

## Reference Blend

### Vampire Survivors side

What we want from this influence:

- constant pressure
- readable enemy floods
- auto-attacking focus on movement and positioning
- strong "one more run" arcade loop

### Victoria 3 side

What we want from this influence:

- compounding returns
- macro-level planning
- early decisions with large downstream consequences
- the pleasure of seeing an economy start to run itself

### Deckbuilder side

What we want from this influence:

- runs built from sequential choices
- build-defining synergies
- tension between immediate value and setup value
- strategic identity for each run

## What We Are Building Right Now

The current implementation is proving the core action and economy foundation in phases.

### Phase 1

- movement
- arena
- enemy pursuit
- enemy spawning

### Phase 2

- auto-shooting
- enemy health and death
- capital drops
- capital pickup collection

### Phase 3

- wave timer
- wave cleanup
- state machine for the run loop
- visible HUD
- shop shell

### Phase 4

- economy/shop choices
- immediate armament upgrades
- investment instruments like bonds
- visible return-on-investment snowball

## Long-Term Expansion Direction

Once the MVP loop proves itself, future iterations may include:

- richer investment instruments
- multiple economic archetypes
- modifiers that change the shape of returns
- branching shop pools
- enemy types that pressure different strategies
- bosses that punish over-greedy play
- deckbuilder-style offering systems
- market events or crisis waves
- deterministic run seeds for debugging and sharing runs

## Non-Goals for the Near Term

To stay focused, we should avoid prematurely expanding into:

- large narrative scope
- complicated maps or terrain
- many weapon types before the economy loop is fun
- deep meta-progression before the run-level economy works
- cosmetic complexity that hides whether the core decisions are interesting

## Iteration Philosophy

We are intentionally iterating in a fast, learning-oriented way.

### How we want to work

- build in focused phases
- keep each phase small enough to manually test
- do not move on until the current phase is reasonably stable
- explain architecture decisions in plain language
- prefer systems that are easy to tweak and reason about
- document what changed so future sessions inherit context

### What we value during iteration

- clarity over premature optimization, except where bullet-hell performance requires care
- flexible architecture for rapid experimentation
- manual playtesting over heavy test infrastructure at this stage
- visible design rationale, not just code changes

### Architecture principles for iteration

- use `ScriptableObjects` for editable game data
- use plain C# runtime models for live run state and rules
- use `MonoBehaviours` as scene-facing adapters
- use pooling for frequently spawned gameplay objects
- use state machines where game phases or behaviors need explicit control

## Current Technical Direction

The codebase is moving toward:

- `ScriptableObject` definitions for gameplay data
- pooled enemies, projectiles, and pickups
- centralized projectile updates
- runtime models for economy and combat modifiers
- a future formal run-state machine

This is the technical shape we want to continue reinforcing.

## Questions Future Sessions Should Preserve

When making design or implementation changes, keep checking:

- Does this strengthen the short-term versus long-term tension?
- Does this create a better run identity?
- Does this produce more interesting investment decisions?
- Does this make the economy snowball feel more satisfying?
- Does this feature make the game clearer or just busier?
- Are we still building a capitalism-themed action roguelike, or drifting away from the core idea?

## Session Handoff Summary

If another session needs the shortest possible version of the project:

`Hostile Takeover` is a capitalism-themed action roguelike inspired by `Victoria 3` and `Vampire Survivors`, with deckbuilder-style compounding choice structure. The core tension is choosing between immediate survival power and long-term economic investments that snowball later. The MVP is a wave-based arena survival game with auto-fire, capital drops, and between-wave shop decisions. The project should iterate in small manual-testable phases while preserving that economic thesis.
