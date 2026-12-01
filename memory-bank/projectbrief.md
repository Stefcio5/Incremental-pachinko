# Project Brief — Incremental Pachinko

## One-line summary

A Unity 6 incremental/idle game where balls drop through a pachinko pin field into value
multiplier boxes; players spend the points on upgrades and prestige for permanent multipliers.
Ships as a WebGL build.

## Core identity

| Aspect | Value |
| --- | --- |
| Genre | Incremental / idle (clicker-adjacent), physics toy |
| Engine | Unity 6.2 — `6000.2.6f2` |
| Language | C# (Assembly-CSharp, no asmdefs for game code) |
| Primary target | WebGL (itch.io / GitHub Pages) |
| Secondary target | Windows desktop for iteration |
| Repo | `Incremental-pachinko`, branch `dev` is active, `main` deploys |
| Genre reference | "Pachinko-style" incremental (Plinko drop + upgrade economy) |

## What the game must do (requirements)

1. **Spawn balls** — automatically over time and on player input (hold to spray).
2. **Physics drop** — balls fall through a generated pin field with tuned gravity/velocity clamps.
3. **Score** — each ball that lands in a scoring box (Counter) awards `ball value × box multiplier`
   into the points economy, with floating `+N` text feedback.
4. **Upgrade economy** — buy permanent upgrades that raise ball value, box multipliers, spawn rate,
   spawn spread, max concurrent balls, spawn chances of higher-tier (colored) balls, and auto-buyers.
5. **Prestige** — reset run progress for prestige points; prestige points fund a separate prestige
   upgrade tree that survives prestige loops.
6. **Temporary power-ups** — pickups that spawn in the pin field and apply timed stat modifiers.
7. **Persistence** — save/load all economy + upgrade state locally, survive refresh and app restart.
8. **Big numbers** — arbitrary-scale economy via `BreakInfinity.BigDouble` (values far past `double`).
9. **Playable on web** — 60 FPS budget, pooled balls/texts, no per-frame allocations in hot paths.

## Explicit non-goals / out of scope (current state)

- No multiplayer, no accounts, no server-authoritative state.
- No monetization, no analytics SDK usage in scripts (the `unityanalytics` module is enabled but
  `AnalyticsService`/`Unity.Services`/`Advertisement` appear nowhere in `Assets/Scripts`).
- No skill tree (`SkillTreeSaveModule` exists only as an extension example and is never registered).
- No audio playback code yet (the audio module is enabled, no script creates an `AudioSource`).
- The Unity AI preview packages (`com.unity.ai.assistant`, `com.unity.ai.generators`) were removed in
  `baf3611`; `ai.inference` and `ai.navigation` remain installed but unused by current scripts.


## Success criteria

- Idle run keeps producing without input; offline/leave-and-return is safe because state is saved.
- Progression pacing is data-driven — balancing happens in ScriptableObject assets, not code.
- `WebGL` build size and memory stay within browser-budget; pool sizes bounded (`maxPoolSize = 1000`).

## Scope of the Memory Bank

Everything needed to continue work without re-reading the whole codebase: bootstrap flow,
upgrade/modifier pipeline, save system, pooling, UI wiring, live issues list.
