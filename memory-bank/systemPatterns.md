# System Patterns — Architecture & Relationships

## Layered overview

```
  Boot (BeforeSceneLoad)  Bootstrapper (static)
        Resources.Load("Systems") ──▶ Instantiate Systems.prefab
                        │
        GameBootstrapper (DontDestroyOnLoad)
          foreach _gameSystems: await InitializeAsync()
          then LoadSceneAsync("Main Scene", Additive)
                        │
   ┌────────────────────┼─────────────────────────┐
 DataController     UpgradeManager          (scene objects)
 IGameDataManager   IGameSystem             Spawner, Counter,
 owns GameData      owns Upgrade map        UI, PowerUpController
   │ SaveSystem          │ creates
 PlayerPrefsDataRepo     │ Upgrade (plain C#) ──registers──▶ StatModifier → BigDoubleSO
```

## Initialization contract (IGameSystem / IManager)

`IGameSystem` — `SystemName`, `IsInitialized`,
`UniTask InitializeAsync(IProgress<float>, CancellationToken)`, `event Action OnSystemInitialized`.

`IManager : IGameSystem` — adds `Shutdown()`, `Reset()`, `event OnShutdown`, `event OnReset`.

`GameBootstrapper` walks a serialized `List<MonoBehaviour> _gameSystems` (populated in
`Resources/Systems.prefab` with **Data Controller** and **Upgrade Manager**), validates each
implements `IGameSystem`, awaits sequentially, aggregates `InitializationProgress`, then additively
loads `_mainSceneName` (`"Main Scene"`). `OnInitializationComplete` drives `LoadingScreenUI`.

**Ordering rules baked into code:**

- `DataController` must load first — `PlayerPrefsDataRepository.Load()` dereferences
  `DataController.Instance` while deserializing modules.
- `UpgradeManager.InitializeAsync` explicitly `UniTask.WaitUntil(() => DataController.Instance != null
  && IsInitialized)` — dependency expressed in code, not via list order.
- Scene objects needing upgrades extend **`UpgradeReceiver`**, which subscribes to
  `UpgradeManager.OnSystemInitialized` and retries from `OnEnable`/`Start` until ready
  (`TryInitialize` + `_isInitialized` guard). This is the "scene object waits for systems" pattern.

## Pattern: BigDoubleSO — the central stat node

`BigDoubleSO` (ScriptableObject) is a *single stat* that many systems write into and many read from.

```
result = baseValue
  + Σ Additive runtime modifiers          (StatModifier.Type == Additive)
  × Π SO modifier chain (inspector-wired) (_soModifiers[].DisplayValue, skipped when 0)
  × Π Multiplicative runtime modifiers
  ^ Exponential runtime modifiers         (applied last via BigDouble.Pow)
  = _displayValue  →  DisplayValue / FinalValue (identical by design)
```

- `AddModifier`/`RemoveModifier` mutate `_runtimeModifiers` and immediately recalculate.
- `Recalculate()` forces re-evaluation of dynamic delegates (called after level changes).
- `SimulateFinalValue(StatModifier, value)` and the `Dictionary<StatModifier, BigDouble>` overload run
  the same pipeline **without mutating** — used for `current → next` previews in `Upgrade.GetNextPower`.
- `onValueChanged` is the broadcast used by UI, spawn-range animation, tooltips and ball counters.

**Modifier sources** (`ModifierSource`): `Upgrade`, `PowerUp`, `Card`, `Skill`, `Achievement`
(only Upgrade and PowerUp are implemented; the rest are reserved for future systems).

**`StatModifier`** carries either a static `BigDouble` or a `Func<BigDouble>`. Dynamic delegates are how
a single registration reflects an upgrade's *current level* forever.

## Pattern: Upgrade (plain C# class, not a MonoBehaviour)

`UpgradeManager` builds one `Upgrade` per `UpgradeConfig` at init:

- `CurrentLevel` loaded from `GameData.upgradeLevels[config.upgradeName]`, defaulting to `StartingLevel`.
- `PurchaseLevel = CurrentLevel - StartingLevel` (cost curve anchored at the start level).
- `CurrentCost` delegates to the active `BuyAmountStrategy.GetCost(this)`.
- `Purchase()` → strategy charges → `IncreaseLevel(buyAmount)` → `OnLevelChanged` → `RecalculateAllTargets`.
- `OnLevelChanged` is wired by `UpgradeManager` to persist the level into `GameData.upgradeLevels`.
- `IDisposable`: un-registers every `StatModifier` and unsubscribes the static buy-amount event.
  `UpgradeManager.Initialize` disposes the previous map before rebuilding — **always call `Dispose`**.
- `CanPurchaseWithoutCost()` checks affordability at single-unit cost; auto-buyers use it so they
  never drain the player's currency.

### Purchase strategy (strategy pattern)

`IUpgradePurchaseStrategy` + `UpgradePurchaseStrategyFactory.Create(UpgradeType)`:
`Prestige → PrestigePointsUpgradeStrategy` (charges prestige points), else →
`PointsUpgradeStrategy` (charges points). **This one mapping is what makes a tree "prestige-only";**
there is no separate class per tab.

### Formulas (strategy pattern; SO subclasses of `UpgradeFormula`)

| Asset | `Calculate(baseValue, level)` |
| --- | --- |
| `LinearFormula` | `base × level × multiplier` |
| `AdditiveLinearFormula` | `base + level × multiplier` |
| `BasePlusLinearFormula` | `base × (1 + level × multiplier)` |
| `ExponentialFormula` | `BaseToExponent`: `base × exponent^level`; `LevelToExponent`: `base × level^exponent` (optional `levelOffset`) |

`ExponentialFormula.Exponent` is public-read; `BuyXStrategy.GetCost` casts `costFormula as
ExponentialFormula` to price a batch with the geometric series. **A non-exponential cost formula will
throw there.**

### Step multiplier (tiered power spikes)

Optional per config: every `multiplierInterval` levels, multiply the stat by `multiplierBase`.
Implemented as a **second** `StatModifier` of type `Multiplicative` on the same target
(label `"{name} (step)"`), so it scales the whole stat rather than the formula output. UI shows
progress toward the next step via `Upgrade.GetCurrentStepValue()` → `_upgradeLevelImage.fillAmount`.
`BallConfig` ships with step multiplier ON (interval 50, base 2).


## Pattern: Flyweight object pool (`FlyweightFactory`)

- `FlyweightSettings` (SO) declares `type`, `prefab`, `despawnTime` and the pool callbacks
  `Create/OnGet/OnRelease/OnDestroyPoolObject`.
- `FlyweightFactory` (PersistentSingleton) holds `Dictionary<FlyweightType, IObjectPool<Flyweight>>`
  with `defaultCapacity = 100`, `maxPoolSize = 1000`, `collectionCheck = true`.
- Static API: `Spawn(settings)`, `ReturnToPool(flyweight)`, `ClearAllPools()`, `ClearPool(type)`.
- `Flyweight.Start()` self-registers into `Resources/FlyweightRuntimeSet.asset`
  (`FlyweightRuntimeSetSO : RuntimeSetSO<Flyweight>`), enabling `ReturnAllFlyweightsToPool()`
  on prestige/hard-reset and `GetActiveBallCount()`.
- Subclasses: `BallFlyweight` (applies material + `Ball.Init(settings)`), `FloatingTextFlyweight`
  (DOTween sequence; resets position/scale on disable).
- `BallFlyweightSettings.Create()` adds the `BallFlyweight` component at runtime to the spawned prefab.
- `Flyweight.Despawn()` runs a coroutine on `settings.despawnTime` before returning to the pool;
  `FloatingTextFlyweight.Despawn()` overrides it to return immediately (its DOTween sequence already
  timed the animation).

## Pattern: Modular save system

```
DataController.SaveData()
   └─ SaveSystem → PlayerPrefsDataRepository.Save(GameData)
        ├─ SaveBackupManager.CreateBackup()          ("GameData" → "GameData_Backup")
        ├─ SaveModuleCoordinator.SerializeModules()  (each ISaveModule → ModuleSaveData)
        ├─ ISaveSerializer.Serialize(SaveContainer)  (JsonUtility)
        ├─ ISaveCompressor.Compress(json)            (NoOp on desktop/editor, GZip on WebGL)
        ├─ PlayerPrefs.SetString("GameData", payload)
        ├─ SaveDataValidator.ValidateSave()          (read-back comparison)
        └─ SaveDataCache.Set(data) + PlayerPrefs.Save()
```

- `ISaveModule { ModuleName, Version, Serialize(), Deserialize(string), OnMigrate(from,to) }`.
  Registered: `CoreGameDataModule` (points/totalPoints/prestigePoints as strings) and
  `UpgradeSaveModule` (upgrade id → level strings). `SkillTreeSaveModule` exists as an extension
  example but is **not** registered.
- `SaveModuleCoordinator.CurrentVersion = 3`; a per-module version mismatch triggers `OnMigrate`.
- Load path: cache → `PlayerPrefs` modular format → `SaveBackupManager.TryRestoreFromBackup()` →
  `new GameData()`. `LegacyFormatHandler` (legacy `SerializableGameData`) is implemented but **not**
  wired into `PlayerPrefsDataRepository.Load()`.
- `AutoSaveHandler` (scene MonoBehaviour) calls `DataController.SaveData()` every `_autoSaveInterval`
  (default 60 s). `DataController.OnApplicationQuit` → `Shutdown()` → `SaveData()`.
- `GameSettings.HardReset()` → `DataController.ResetAllData()` (`PlayerPrefs.DeleteAll()`, fresh
  `GameData`, reset all upgrades, clear save cache, return flyweights, fire `OnGameReset`) plus
  `BallSpawnCounterSO.ResetCount()`.

## Pattern: Power-ups = timed modifiers on the same stat pipeline

`PowerUpController` (PersistentSingleton) keeps
`Dictionary<PowerUpConfig, List<(BigDoubleSO target, StatModifier modifier)>>` plus a
`CancellationTokenSource` per config:

- `ActivatePowerUp(config)` — first time: builds one static `StatModifier` per effect
  (`ModifierSource.PowerUp`), adds it to the target, starts a UniTask duration task.
  Re-trigger: **refreshes** the duration only (the UI countdown restarts).
- `PowerUpDurationTask` awaits `UniTask.WaitForSeconds(config.Duration, token)` → `RemovePowerUp`.
- `TrySpawnPowerUpPrefab()` is rolled from `Counter.OnTriggerEnter` when a ball is consumed; the
  position comes from `PowerUpSpawnPositionFinder` (midpoint between a random pin and its nearest
  neighbour) so pickups land in gaps rather than inside geometry.
- `PowerUpPickup` self-destructs after `MillisecondsDelay = 30000` ms and activates on `Ball` contact.
- `HandleGameReset` clears active power-ups and destroys all pickups.

## Pattern: UI composition

- `UpgradeSystemUI` (one per tab) waits via coroutine until `UpgradeManager`/`DataController` exist,
  then instantiates `UpgradeUI` rows from the `UpgradeUI` prefab for `GetUpgrades(_upgradeType)`,
  reusing rows and deactivating surplus ones.
- `UpgradeUI` is event-driven: subscribes to `PrimaryTarget.onValueChanged`, `OnDataChanged`, and
  `BuyAmountController.OnBuyAmountStrategyChanged`; renders `current → next` from `GetNextPower()`.
- `GameHeaderUI` shows points, prestige points (+ pending gain), points to next prestige, ball count,
  and gates the prestige button on `CalculatePrestige() >= 1`.
- `TabsManager.SwitchToTab(int)` toggles `_tabs[i]` and swaps active/inactive sprites.
- `TooltipSystem` is a scene singleton (`Show/Hide/Refresh`); `TooltipTrigger`
  (IPointerEnter/Exit) can follow the mouse or anchor to a `RectTransform` (`targetOverride`), and
  `UpdateText()` live-refreshes while hovered.
- `PowerUpUIManager` creates one `PowerUpUIElement` per active config with a countdown fill.

## Pattern: Notation (`Methods.Notate`)

- `< 1e6` → plain `ToString("N{normalDigits}")`.
- Otherwise → `F3` mantissa + short-scale suffix (`K, M, B, T, Qa, Qt, Sx, Sp, Oc, No, Dc, …`),
  with a 3-axis prefix generator for exponents ≥ 303 (`GetAbbreviation`). Used everywhere in UI.

## Singleton & lifecycle conventions

- `PersistentSingleton<T>` — static `Instance` auto-creates a GameObject when absent
  (`FindAnyObjectByType` fallback), `TryGetInstance()`/`HasInstance` for safe probing,
  `DontDestroyOnLoad`, unparents in `Awake` (`AutoUnaprentOnAwake`), plus a
  `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]` static reset so domain-reload-disabled play
  sessions don't leak stale references. Users: `DataController`, `UpgradeManager`,
  `FlyweightFactory`, `PowerUpController`, `ExampleGameSystem` (template).
- `GameBootstrapper` and `TooltipSystem` implement their own lighter `Instance` singletons.
