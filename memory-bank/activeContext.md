# Active Context — Current Focus

_Last refreshed: 2026-12-01 (Memory Bank initialization — first creation, no prior context existed)._

## State of the repo right now

- Branch **`dev`** at `baf3611 "Remove deprecated packages"`; `origin/dev` is one commit behind
  (`08227f1` squash merge). Working tree is **clean** (no uncommitted changes).
- The game is **playable end-to-end**: boot → spawn → score → upgrade → power-ups → prestige →
  save/load → hard reset. The economy and content are data-driven through ScriptableObjects under
  `Assets/Scriptable Objects/`.
- No automated tests exist. `com.unity.test-framework` is installed; nothing under `*Test*` folders.
- `README.md` is effectively empty — the Memory Bank is now the only project documentation.

## Recent changes (git history, newest first)

| Commit | Meaning |
| --- | --- |
| `baf3611` | Remove deprecated packages (manifest cleanup) — current HEAD on `dev` |
| `08227f1` | Squashed commit (merge of feature work into `dev`) |
| `6fc58db` | Fix Hard Reset (full wipe incl. spawn counter) |
| `a080a06` | Fix power-up UI position |
| `5d0b896` | Fix `currentCount` not resetting on prestige |
| `dfd076e` | Fix save error |
| `7fb82c0` | Refactor power-up UI activation |
| `14ac78c` | Change `finalValue` → `displayValue` in `BigDoubleSO` |

**Theme of recent work:** stabilising persistence and reset/prestige correctness, and making
power-up UI lifecycle-driven. The `BigDoubleSO` rename settled the "display vs final" ambiguity:
`DisplayValue` and `FinalValue` are intentionally the same value now.

## Where a new task most likely starts

1. **Balancing** — tune `UpgradeConfig` assets (costs/curves) and `BigDoubleSO` base values; no code needed.
2. **New content** — add an `UpgradeConfig` asset + `BigDoubleSO` target + wire a `UpgradeReceiver`
   in the scene, or add a `BallFlyweightSettings` tier.
3. **New stat source** — implement a modifier producer (Card/Skill/Achievement slots are already in
   `ModifierSource`) and register `StatModifier`s on a `BigDoubleSO`.
4. **Save schema change** — bump the relevant `ISaveModule.Version` and implement `OnMigrate`.
5. **UI work** — extend `UpgradeUI`/`GameHeaderUI`; keep everything event-driven.

## Active decisions & constraints to honour

- **One stat system.** Never add a second scaling mechanism — upgrades, power-ups, and future
  cards all express themselves as `StatModifier`s into `BigDoubleSO`.
- **`Upgrade` is not a MonoBehaviour.** It is created and owned by `UpgradeManager`; always
  `Dispose()` before discarding, or modifiers leak onto SOs that outlive the scene.
- **Data flows one way:** `DataController` owns `GameData`; nobody else mutates currency directly
  (they call `AddPoints`/`SpendPoints`/`SpendPrestigePoints`), so `OnDataChanged` always fires.
- **Amounts are `BigDouble`, never `float`/`double`** for anything the player accumulates.
- **Serialization must go through strings** (`BigDouble.ToString()` / `SafeParseBigDouble`) because
  `JsonUtility` cannot handle the struct.
- **Pooling is mandatory** for balls and floating text; ball cap (`BigDoubleSO MaxBallAmount`) is the
  framerate throttle and must stay ≤ pool `maxPoolSize` (1000).
- **No per-frame allocations in `Update`.** UI updates are event-driven; only timers run per frame.
- **Async = UniTask.** Coroutines remain only in `UpgradeSystemUI.InitializeWhenReady`,
  `Flyweight.Despawn`, `PowerUpUIElement` countdown, and `PowerUpPickup` has none (uses UniTask).
- **WebGL first.** No file IO, no threads, `PlayerPrefs` only.

## Known live issues / sharp edges (see `progress.md` for the full list)

- `DataController.Update()` still contains the `A`-key debug cheat granting 1,000,000 points.
- `BuyXStrategy.GetCost` hard-casts `costFormula` to `ExponentialFormula` — any config with another
  cost formula throws at purchase/UI refresh.
- `Spawner` uses the *upgrade value* as the auto-spawn interval in seconds and only uses the
  `_spawnInterval` field for hold-to-spawn — the two rates are independent by design but easy to confuse.
- `ColorfulBalls.GetRandomBallFlyweightSettings` is order-dependent: once cumulative chances reach
  100 %, later tiers in the list can never be chosen.
- `TooltipSystem.Show/Hide` NRE if no `TooltipSystem` exists in the loaded scene.
- `Ball.Start()` mutates global `Physics.gravity` (project-wide side effect).
- `Assets/_Recovery/` holds ~2.3 MB of crash-recovery scenes that are not referenced anywhere.

## Next steps if asked to "continue the project"

1. Remove or gate the debug points cheat behind a development-only flag.
2. Decide on `ColorfulBalls` chance semantics (normalize to percentages, or make cumulative explicit).
3. Add Edit Mode tests for formulas, `BigMath.SumGeometricSeries` pricing, prestige math, and save
   round-trip (framework is already installed).
4. Write a real `README.md` (controls, build/run, folder map) — currently empty.
5. Delete `Assets/_Recovery`, `Assets/Scenes/SampleScene.unity`, `Assets/Dark UI/DarkUI.unity` if unused.
