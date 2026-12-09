# Active Context — Current Focus

_Last refreshed: 2026-12-09 (power-up design session — see `docs/plans/handoff-power-ups.md`)._

## State of the repo right now

- Branch **`dev`** at `355b4ea "Document Stock Board design and glossary terms"`.
  `origin/dev` is **9 commits behind** local `dev` (Unity 6.6 upgrade, HUD redesign, docs).
- Working tree: documentation changes from the 2026-12-09 session, plus a machine-written
  `ProjectSettings/ProjectAuditorSettings.asset` that Unity touches on open and should not be committed.
- Unity **6000.6.12f1**, **Built-in Render Pipeline**, **Gamma** color space. The migration to URP
  is decided but not started.
- The game is **playable end-to-end**: boot → spawn → score → upgrade → power-ups → prestige →
  save/load → hard reset. Economy and content are data-driven through ScriptableObjects under
  `Assets/Scriptable Objects/`.
- **No automated tests and no project asmdef on `dev`.** A test assembly cannot reference
  `Assembly-CSharp`, so nothing is testable until the `Utility` / `Domain` / `Tests.EditMode`
  trio lands. That trio already exists on `spec/stock-board` (commit `1d4e9b3`), not on `dev`.
- Long-lived branches: `spec/stock-board` (+32 commits) and `prototype/stock-board-sim` (+34).
  Both contain the asmdef seam.

## Recent changes (2026-12-09, documentation only)

| Artifact | Meaning |
| --- | --- |
| `docs/plans/handoff-power-ups.md` | New entry point for the power-up implementation |
| `GLOSSARY.md` §Power-Upy | Seven power-up terms incl. Power-Up Drop, Pickup Limit, Stacking |
| `docs/plans/future-grilling-topics.md` | Counter Skill Tree node model deferred to a future session |

## Correction to the previous version of this file

The 2026-12-01 entry claimed that `DisplayValue` and `FinalValue` returning the same value was
intentional. **That is wrong.** ADR-0005 requires `DisplayValue` = **Permanent Value** (base plus
permanent modifiers, no temporary ones) and `FinalValue` = **Effective Value**. `BigDoubleSO.cs:27-29`
returns one field for both — a live bug, not a decision. Do not treat the old note as a constraint.

## Where a new task most likely starts

1. **Power-up system (F1)** — start at `docs/plans/handoff-power-ups.md`: stat-backed drop chance,
   duration/strength multipliers, pickup limit, stacking behind a flag.
2. **URP migration** — decided, separate session with the `migrate-birp-to-urp` skill. Built-in has
   no Shader Graph and no bloom; there are 18 materials and zero custom shaders, so this is the
   cheapest moment to move. Linear colour space and bloom belong in the same commit.
3. **Balancing** — tune `UpgradeConfig` assets and `BigDoubleSO` base values; no code needed.
4. **New content** — add an `UpgradeConfig` asset + `BigDoubleSO` target + `UpgradeReceiver` in the scene.
5. **Save schema change** — bump the relevant `ISaveModule.Version` and implement `OnMigrate`.

## Active decisions & constraints to honour

- **One stat system.** Upgrades, power-ups and cards all express themselves as `StatModifier`s on a
  `BigDoubleSO`. Never add a second scaling mechanism.
- **Power-up upgrades have no owner yet.** Which Counter Skill Tree owns the nodes is an open
  question in `docs/plans/future-grilling-topics.md`. Do not call them "skill tree upgrades" in code.
- **Do not refactor the stat system on `dev`.** `spec/stock-board` rewrites `Assets/Scripts/Domain`
  (20 files) and 4 `BigDoubleSO` assets; merging would collide.
- **Power-up work is safe on `dev`.** `spec/stock-board` does not touch `Power Ups`,
  `BigDoubleSO.cs` or `Upgrades`.
- **`Upgrade` is not a MonoBehaviour.** It is owned by `UpgradeManager`; always `Dispose()`.
- **Data flows one way.** `DataController` owns `GameData`; mutate only through `AddPoints`,
  `SpendPoints`, `SpendPrestigePoints`, so `OnDataChanged` always fires.
- **Amounts are `BigDouble`, never `float`/`double`** for anything the player accumulates.
  Serialization goes through strings.
- **Pooling is mandatory** for balls and floating text; ball cap must stay ≤ pool `maxPoolSize` (1000).
- **No per-frame allocations in `Update`.** UI updates are event-driven.
- **WebGL first.** No file IO, no threads, `PlayerPrefs` only. Overdraw budget matters:
  `Active Ball Limit` can reach 1000, and bloom must stay cheap and disableable.
- **No new singletons.** `PersistentSingleton` already auto-creates GameObjects; avoid `.Instance`
  from UI without a guard.

## Known live issues / sharp edges

- `BigDoubleSO.DisplayValue` and `FinalValue` return the same field (`:27-29`) — violates ADR-0005.
- Power-up duration has **two owners**: the controller's cancellation token and `PowerUpUIElement`'s
  `Time.time`. They can drift.
- `PowerUpUIManager.OnEnable` subscribes only when `PowerUpController.HasInstance`; if the controller
  appears later, the HUD never updates.
- Power-up drop is triggered from `Counter.cs:24` on **any** `Flyweight` despawn, not only balls.
- `PowerUpPickup` lifetime is `const 30000` ms, unrelated to `PowerUpConfig.Duration`.
- `Transparent Green.mat` has `_EmissionColor` set but the `_EMISSION` keyword off — the material does
  not glow.
- `DataController.Update()` still contains the `A`-key cheat granting 1,000,000 points.
- `BuyXStrategy.GetCost` hard-casts `costFormula` to `ExponentialFormula`.
- `Spawner` uses the upgrade value as the auto-spawn interval and `_spawnInterval` only for hold-to-spawn.
- `ColorfulBalls.GetRandomBallFlyweightSettings` is order-dependent.
- `TooltipSystem.Show/Hide` throws without a `TooltipSystem` in the loaded scene.
- `Ball.Start()` mutates global `Physics.gravity`.
- `Assets/_Recovery/` holds crash-recovery scenes referenced nowhere.

## Next steps if asked to "continue the project"

1. Follow `docs/plans/handoff-power-ups.md` (F1) — ADR-0026 first, then stat-backed drop chance,
   duration/strength multipliers, pickup limit, a single duration owner, stacking behind a flag.
2. URP migration session, with Linear colour space and bloom in the same commit.
3. Then the pickup visual (quad + SDF in Shader Graph) and the HUD juice pass.
4. Keep `docs/plans/future-grilling-topics.md` items closed until their own grilling session.
