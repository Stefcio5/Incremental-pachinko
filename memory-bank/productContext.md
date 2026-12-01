# Product Context — Why and How It Plays

## Why the project exists

Classic idle games chain "click → number goes up → buy upgrade → number goes up faster".
This project replaces the *click* with a **watching/physics** moment: balls drop through a
pachinko/Plinko pin field and the player's upgrades change **what falls** and **what it's worth**,
not just a button's DPS. The pleasure is turning a passive, slightly-random physical cascade into
an increasingly absurd exponential economy.

Two design tensions shape everything:

1. **Determinism vs. luck** — pachinko is random, but players must feel progress. Solved with
   ball *tier spawn chances* (upgradeable) and multiplier boxes, so randomness is the flavour
   and upgrades are the control.
2. **Growth vs. legibility** — numbers explode. Solved with `BigDouble` + a custom
   short-scale notation (`1.23M`, `4.56Qa`, … `NNn`), so a size-40 exponent is still readable.

## Core loop

```
        ┌────────────────────────────────────────────────────────────┐
        │  Balls spawn (auto timer + hold-to-spawn)                   │
        │        ↓  fall through PinGenerator field                   │
        │  Land in a scoring box (Counter) → +ball×box to points      │
        │        ↓  occasionally spawn a PowerUp pickup in pins       │
        │  Spend points on Upgrades (tabs: Basic / Spawner)           │
        │        ↓  upgrades raise BigDoubleSO stats (modifier chain) │
        │  Points curve steepens → prestige becomes available         │
        │        ↓  Prestige: reset points+upgrades, keep Prestige    │
        │  Spend Prestige Points on the Prestige tab                  │
        └────────────────────────────────────────────────────────────┘
```

## Player-facing systems

### 1. Economy (three currencies)

| Currency | Earned by | Spent on | Survives prestige? |
| --- | --- | --- | --- |
| **Points** | balls landing in boxes | Basic + Spawner upgrades | No (reset to 0, `totalPoints` too) |
| **Total Points** | same events, never decreases | prestige formula only | No |
| **Prestige Points** | `floor(sqrt(totalPoints / 1e9)) × multiplier` | Prestige upgrades | **Yes** |

### 2. Ball tiers (flyweight-driven)

Each ball tier is a `BallFlyweightSettings` SO: `multiplier`, `spawnChance`,
`spawnChanceincrement`, `material`, `color`, `ID`. Tiers present as assets: White, Blue, Green,
Orange, Red, Gold. The *Colorful Balls* upgrade raises every tier's `spawnChance` by that tier's
`spawnChanceincrement × statValue`, so upgrading shifts the distribution toward rarer/higher-value
balls. A tooltip (generated as rich text) lists each tier's chance and its `+increment` preview.

### 3. Upgrade tabs

- **Basic** — Ball value, Max Ball Amount, Box multipliers (Blue/Green/Orange/Red), Colorful Balls, Spawn Range.
- **Spawner** — Auto Spawn (interval), Auto Buyers (Basic / Spawner).
- **Prestige** — Points Multiplier, Prestige Points Multiplier, both costing prestige points.

Each upgrade row shows: name, `current → next` value preview, level (with `level/max` if capped),
cost, `Buy N` label from the current buy-amount strategy, and a fill bar for step multipliers.

### 4. Buy amount strategy (global toggle)

A single button cycles **Buy 1 → Buy 10 → Buy 100** (SO per amount). Every `Upgrade` re-reads the
strategy on change; cost is the closed-form geometric series for the whole batch. Auto-buyers need
"affordable without spending" to avoid stealing the player's currency.

### 5. Power-ups (timed buffs)

Spawned randomly at pin midpoints when a ball is consumed. A pickup is a rotating tub; a ball
touching it activates a config (`Points PowerUp` ×2 for 5 s, `Spawn Interval PowerUp`). Active
power-ups show as UI rows with a countdown fill; re-triggering refreshes the duration. Every
power-up registers `StatModifier`s into the same pipeline upgrades use — one stat system, two
sources.

### 6. Prestige

`CalculatePrestige = floor(sqrt(totalPoints / 1e9)) × prestigeMultiplier`. Points to next prestige
is the inverse. The prestige button is only interactable when at least 1 point is claimable.
Prestige resets: points, totalPoints, all non-`Prestige`-type upgrades, ball pool, spawn counter.
It keeps: prestige points, `UpgradeType.Prestige` upgrade levels.

## User-experience goals

- **Immediate feedback** — floating `+value` text scaled by the ball's tier, box colour flash,
  spawn-range punch animation. Selling "the number went up" is the whole game.
- **Zero-friction startup** — one edit-mode scene (`BootLoader` is disabled in build settings);
  `Bootstrapper` spawns systems before the first scene, then the main scene loads additively.
- **No dead ends** — the auto-spawner and auto-buyers mean idle progression continues unattended.
- **Readable numbers at every scale** — notation with configurable decimals (`notationPrecision`).
- **Safe experimentation** — a Hard Reset in Settings wipes save + spawn counter.

## Tone / presentation

Dark UI kit, Rubik font, TextMesh Pro, DOTween-driven micro-animations (punch scale, colour
tweens, floating text arcs). Minimal text; the physics cascade is the visual.

## What "feels right" means here

1. Balls must *never* sit stuck on pins (velocity clamps + `OnTriggerDestroy` despawn on floor).
2. Spawn rate and ball cap must stay in balance — the cap (`MaxBallAmount`) is the throttle that
   protects framerate; `BallSpawnCounterSO.Add()` refuses beyond the cap.
3. Every stat change must be visible instantly in UI (SO `onValueChanged` → UI refresh).
