# Progress — What Works, What's Left

## ✅ Working systems (verified by code reading)

### Boot & lifecycle
- `Bootstrapper` (`[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`) instantiates
  `Resources/Systems.prefab` irrespective of which scene the player starts in.
- `GameBootstrapper` runs `IGameSystem`s sequentially with progress aggregation, then additively loads
  `Main Scene`; cancellation via `CancellationTokenSource` in `OnDestroy`.
- `LoadingScreenUI` binds to `GameBootstrapper.InitializationProgress` / `OnInitializationComplete`.
- `PersistentSingleton<T>` resolves instances even when absent from the scene and resets statics on
  domain reload.

### Economy & scoring
- `Ball` physics: max linear velocity clamp, per-axis velocity clamps, extra downward gravity,
  per-ball `multiplier` × `BallValue` SO.
- `Counter.OnTriggerEnter`: awards `ball.GetUpgradeValue() × counter.upgradePower.FinalValue`, shows
  pooled floating text, rolls a power-up spawn, despawns pooled flyweights, decrements the ball counter.
- `BallSpawnCounterSO`: cap enforcement against `MaxCount` (a `BigDoubleSO`), `OnCountChanged`
  UnityEvent for UI, reset on prestige and on hard reset.
- `DataController`: add/spend points, spend prestige points, prestige
  (`floor(sqrt(total/1e9)) × multiplier`), points-to-next-prestige inverse, loaded-value validation,
  save/load, full reset.

### Upgrades
- `UpgradeManager` builds upgrades from `List<UpgradeConfig>`, restores levels from save, persists on
  change, groups by `UpgradeType`, supports prestige-only resets and full resets.
- `Upgrade` purchase pipeline: `BuyAmountStrategy` (Buy 1 / 10 / 100 SOs), geometric-series batch cost,
  affordability gates, max-level handling, step multipliers, `current → next` simulation.
- `UpgradeReceiver` base class: scene components (Ball, Spawner, Counter, SpawnRange, ColorfulBalls,
  AutoBuyer) wait for `UpgradeManager`, then bind to their `BigDoubleSO`.
- Editor: `UpgradeManagerEditor` for live level tweaking; `BigDoubleDrawer` for mantissa/exponent input.
- `UpgradeUI` / `UpgradeSystemUI`: rows generated per tab, live cost/level/preview refresh, DOTween punch.

### Power-ups
- Pin-midpoint spawn placement, 30 s self-destruct, ball-contact activation, timed modifiers with
  refresh-on-pickup, cleanup on game reset, UI rows with countdown fill.

### Physics / scene tooling
- `PinGenerator` builds staggered pin fields (two layouts) via context menu.
- `OnTriggerDestroy` returns any flyweight that passes a trigger back to the pool (floor / out of bounds).
- `SpawnRange` scales Z to the spawn-range stat, animates scale on change, flashes ball colour,
  punches scale by ball tier.

### Persistence
- Modular `ISaveModule` save system: backup key, read-back validation, in-memory cache with deep clone,
  version field (`CurrentVersion = 3`), migration hooks, compressor swap for WebGL.
- `AutoSaveHandler` (60 s default) and save-on-quit.

### Presentation
- Full big-number notation with extended prefixes.
- Tooltip system (follow-mouse or anchored), dynamic tooltip text on upgrade rows and ball chances.
- `TabsManager`, `SettingsUI`/`SettingsButtonUI` animations, `HardReset` in settings.

## 🚧 Not built / deliberately absent

| Item | Notes |
| --- | --- |
| Automated tests | Framework present, zero tests written |
| `README.md` content | File exists but is empty (one blank line) |
| Skill tree | Only the `SkillTreeSaveModule` example; not registered, no UI, no data |
| Cards / Achievements | `ModifierSource` enum slots exist; no implementation |
| Audio | No `AudioSource`/sound script usage found in game code |
| Localization | None; strings hardcoded in UI scripts |
| Offline progress | No "time away" calculation on load (idle accrual happens only while running) |
| Analytics / monetization | No SDK usage in scripts (module enabled, unused) |
| Multi-save slots | Single `PlayerPrefs` key `GameData` |
| Save-key versioning | Save key is a constant; no key-rotation strategy |


## ⚠️ Known issues & risks

### Correctness
1. **Debug cheat in production path** — `DataController.Update()` adds 1,000,000 points on `A`.
2. **`BuyXStrategy.GetCost` hard cast** — `upgrade.Config.costFormula as ExponentialFormula` is
   dereferenced without a null check; a non-exponential cost formula throws on purchase/UI refresh.
3. **Ball tier chance semantics** — `ColorfulBalls.ApplyUpgrade` sets each tier's `spawnChance`
   independently (`increment × statValue`) and selection is first-match over an ordered list, so once
   cumulative chances exceed 100 % later tiers become unreachable. The tooltip hides tiers above 100 %.
   There is no normalization step.
4. **Auto-buyers bypass cost** — `AutoBuyer` uses `PurchaseWithoutCost()` (affordability check, no
   charge). Confirm intent: it is a very strong free-progression path once enabled.
5. **`Spawner` interval semantics** — auto spawn uses `GetUpgradeValue()` directly as *seconds between
   spawns* (with `AutoSpawnConfig` capped at max level 45), while `_spawnInterval` (0.1 s) governs only
   hold-to-spawn. The effective cap is `MaxBallAmount`.
6. **Prestige recompute in UI** — `CalculatePrestige()` runs `sqrt` on every `OnDataChanged` refresh;
   cheap but called often.

### Robustness
7. **`TooltipSystem` has no instance guard** — `Show`/`Hide` dereference `_instance`; a scene without
   the tooltip prefab NREs on hover.
8. **`Ball.Start()` sets `Physics.gravity`** globally — a scene-wide side effect that will surprise
   any new physics object.
9. **Static event in `Upgrade`** (`BuyAmountController.OnBuyAmountStrategyChanged`) — a missed
   `Dispose()` leaks modifiers into SOs that outlive scene unload.
10. **`JsonUtility` limits** — `SaveContainer`/`ModuleSaveData` are flat; nested collections require
    manual array flattening (as `UpgradeSaveModule` does).
11. **`LegacyFormatHandler` is dead code** in the current load path — a legacy save falls through to
    backup/default instead of migrating.

### Repo hygiene
12. `Assets/_Recovery/` (~2.3 MB unreferenced crash scenes), `Assets/Scenes/SampleScene.unity`, and
    `Assets/Dark UI/DarkUI.unity` are not in the build and appear unused.
13. Two solution files (`Incremental pachinko.sln`, `Incremental-pachinko.sln`) plus a committed
    `build/` WebGL output.
14. `ExampleGameSystem` template ships in the runtime assembly (harmless noise).
15. `Assets/Scriptable Objects/Formulas/Exponential/` holds many near-duplicate assets
    (`ExponentialFormula 1.2 … 10`, `1.13 … 1.16`) — likely scratch balancing experiments.

## Evolution of decisions (from code + history)

- **`BigDoubleSO` naming**: `FinalValue` was aligned with `DisplayValue` (`14ac78c`); both are now
  identical by design — update both or remove one, never diverge.
- **Power-up UI** moved from manual element bookkeeping to activation/deactivation events (`7fb82c0`),
  and its anchoring/position was fixed (`a080a06`). The current `PowerUpUIManager` is the intended
  pattern: react to controller events, never poll.
- **Reset semantics** hardened over three commits (`5d0b896`, `6fc58db`): prestige must reset the ball
  counter; hard reset must also reset the counter and wipe `PlayerPrefs`.
- **Modifier architecture** converged on one ordered pipeline
  (additive → SO chain → multiplicative → exponential) with `SimulateFinalValue` for previews, so UI
  never re-implements the math.
- **`UpgradeManager.Initialize`** disposes the previous upgrade map before rebuilding — the pattern for
  any future rebuild/reload path.

## How to verify a change manually (no tests exist)

1. Enter Play mode from any scene — `Bootstrapper` must produce `Systems` + `Main Scene` additively.
2. Watch console for `[DataController] Initialization complete` and
   `[UpgradeManager] Initialized with N upgrades`.
3. Spawn balls (hold input) and confirm floating `+N` text and header points increase.
4. Buy one upgrade in each tab; confirm cost/level/preview update and that the stat's
   `onValueChanged` consumers (spawn range scale, tooltips, header) react.
5. Prestige; confirm points/upgrades reset, prestige points increase, ball counter resets, floating
   pool returns.
6. Settings → Hard Reset; confirm `PlayerPrefs` `GameData` is cleared and a fresh game starts.
