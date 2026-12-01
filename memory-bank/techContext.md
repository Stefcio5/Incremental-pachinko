# Tech Context — Engine, Tooling, Constraints

## Engine & project identity

- **Unity `6000.2.6f2`** (Unity 6.2), revision `4a4dcaec6541` — see `ProjectSettings/ProjectVersion.txt`.
- Render/lighting: built-in pipeline assets only; `Assets/New Lighting Settings.lighting` plus
  generated lightmap data under `Assets/Counter/Main Scene/BootLoader/`.
- No assembly definitions for game code: everything compiles into **`Assembly-CSharp`**
  (`Assembly-CSharp.csproj` at repo root). Only the bundled third-party `PlayerPrefsEditor`
  package ships `.asmdef` files.

## Packages (`Packages/manifest.json`)

| Package | Version | Why it's here |
| --- | --- | --- |
| `com.cysharp.unitask` | git (UniTask repo) | All async init/delays; allocation-free, cancellable |
| `com.unity.inputsystem` | 1.14.2 | New Input System; `InputSystem_Actions` generated class |
| `com.unity.ugui` | 2.0.0 | uGUI + TextMesh Pro |
| `com.unity.timeline` | 1.8.9 | Present (no custom code found using it) |
| `com.unity.ai.navigation` / `com.unity.ai.inference` | 2.0.9 / 2.3.0 | Installed, unused by current scripts |
| `com.unity.test-framework` | 1.6.0 | Installed; **no tests exist yet** |
| `com.unity.memoryprofiler` / `project-auditor` | 1.1.9 / 1.0.1 | Profiling / audit tooling |
| `com.unity.ide.visualstudio`, `collab-proxy` | — | Editor integration |

Legacy modules are enabled for physics, particles, audio, JSON, UI, etc.

**Removed** in `baf3611 "Remove deprecated packages"`: `com.unity.ai.assistant` (1.0.0-pre.12) and
`com.unity.ai.generators` (1.0.0-pre.20). Do not re-add Unity AI preview packages casually — they
slow imports and pull large payloads.

## Third-party assets (in `Assets/`)

| Asset | Location | Usage |
| --- | --- | --- |
| **DOTween** (DEMIGIANT) | `Assets/Plugins/Demigiant/DOTween` (DLL + Modules + Editor DLL) | Every animation: punch scale, colour tweens, floating text, settings panel |
| **BreakInfinity.BigDouble** | `Assets/Scripts/Utility/BigDouble.cs` (vendored source, ~39 KB) | The entire economy numeric type + `BigMath` series helpers |
| **TextMesh Pro** | `Assets/TextMesh Pro` (+ Rubik SDF font) | All text, tooltips, floating numbers |
| **PlayerPrefsEditor** | `Assets/PlayerPrefsEditor` | Editor tool to inspect/delete save keys (`GameData`) |
| **Dark UI** | `Assets/Dark UI` | Art/UI kit source assets |

`BreakInfinity` namespace is provided by the vendored `BigDouble.cs` — there is no NuGet/UPM package.
Key members used: `BigDouble.Parse/SafeParseBigDouble`, `Pow`, `Sqrt`, `Floor`, `Min/Max`,
`.mantissa`/`.exponent`, `BigMath.SumGeometricSeries`, `BigMath.AffordGeometricSeries`.

## Scenes

| Scene | Path | In build settings |
| --- | --- | --- |
| `Main Scene` | `Assets/Counter/Main Scene.unity` | **Yes** (index 0) |
| `BootLoader` | `Assets/Counter/Main Scene/BootLoader.unity` | **No** (enabled: 0) |
| `SampleScene` | `Assets/Scenes/SampleScene.unity` | No |
| `DarkUI` | `Assets/Dark UI/DarkUI.unity` | No |
| `_Recovery/0.unity`, `_Recovery/1.unity` | `Assets/_Recovery` | No (Unity crash-recovery leftovers, ~2.3 MB) |

Entry point does **not** rely on the build settings order: `Bootstrapper.Execute()`
(`[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`) instantiates `Resources/Systems.prefab`,
and `GameBootstrapper` then loads `Main Scene` additively by name.

## Runtime resource loading (string keys — do not rename)

- `Resources/Systems.prefab` — container of `GameBootstrapper` + `Data Controller` + `Upgrade Manager` GameObjects.
- `Resources/FlyweightRuntimeSet.asset` — loaded by `Flyweight.Start()` via `Resources.Load`.
- `Resources/DOTweenSettings.asset` — DOTween config.

## Build & deploy

- **Local**: `File > Build Settings > WebGL`, output folder `build/` (already contains a WebGL build:
  `build/Build/build.data|.wasm|.framework.js`, `build/index.html`, `build/TemplateData`).
- **CI**: `.github/workflows/main.yml` — on push to `main`: `game-ci/unity-builder@v4`
  (`targetPlatform: WebGL`, `allowDirtyBuild: true`), uploads artifact `WebGLBuild`, then
  `peaceiris/actions-gh-pages@v4` publishes to the `gh-pages` branch (GitHub Pages).
  Secrets required: `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`. `Library` is cached by content hash.
- Note: CI publishes only from `main`; day-to-day work happens on `dev`.

## Git

- Branches: `main` (deploy), `dev` (active), `feature/UniTask`; remote `origin`.
- Commit style is short and imperative ("Fix save error", "Fix powerUp UI position").
- `Library/`, `Temp/`, `obj/`, `Logs/`, `UserSettings/`, `.vs/` are generated; `build/` is committed.
- Two solution files exist at root (`Incremental pachinko.sln`, `Incremental-pachinko.sln`) — the
  one with the space is the Unity-generated legacy name.

## Shell / tooling conventions in this environment

- Windows + PowerShell 7 (`pwsh`). **`ls`, `dir`, `Get-ChildItem` are not on PATH** as bare binaries —
  the working command form is `rtk pwsh -NoProfile -Command "<cmdlet ...>"` (prefix `rtk` per repo rules).
- `cmd /c` works for simple paths; **paths with spaces** (e.g. `Assets/Scriptable Objects`)
  must go through `pwsh` with single-quoted literals.
- Git pager hangs on long logs — always use `git --no-pager`.
- Directory listing shortcuts that work: `rtk pwsh -NoProfile -Command "Get-ChildItem <path> -Force | Select-Object Name"`.

## Constraints to respect

- **WebGL**: no threads, no `System.IO` file access at runtime, `PlayerPrefs` only. This is why
  `PlatformSaveConfiguration` swaps in `GZipCompressor` on WebGL (`!UNITY_EDITOR`) and calls
  `PlayerPrefs.Save()` on every other platform.
- **BigDouble serialization**: `JsonUtility` cannot serialize `BigDouble`, so all persisted values
  are `BigDouble.ToString()` strings parsed back with `BigDouble.SafeParseBigDouble()`.
- **Flyweight pools**: `maxPoolSize = 1000` — the ball cap must stay ≤ pool size to avoid
  `Instantiate` storms.
- **No `Update`-loop allocations**: notation (`Notate`) allocates strings, so UI refresh is driven by
  events (`OnDataChanged`, `onValueChanged`), never per-frame polling.

## Editor tooling in this repo

- `Assets/Scripts/Editor/BigDoubleEditor.cs` — custom property drawer: mantissa / `e` / exponent.
- `Assets/Scripts/Editor/UpgradeManagerEditor.cs` — in-inspector live level editing + "Reset All Upgrades"
  button (edits levels at edit time; TODO comment about accepting `BigDouble` input).
- `Assets/Scripts/Game/PinGenerator.cs` — `[ContextMenu]` pin field generator (two layouts:
  "Generate Pins" and "Alternative Generate Pins") + "Clear Pins".
- `Assets/Scripts/Game/PowerUpSpawnPositionFinder.cs` — `[ContextMenu]` spawn-point midpoint lookup.
- `Assets/Scripts/Core/DataController.cs` — `[ContextMenu]` "Reset Game Data On Prestige".
- `Assets/Scripts/Game/GameSettings.cs` — `HardReset()` wired to the Settings menu.

## Coding conventions (from `.github/instructions/csharp.instructions.md`)

- PascalCase types/methods/events; camelCase private fields; `[SerializeField] private` over public fields.
- Prefix interfaces with `I`, suffix ScriptableObjects with `SO`.
- Newline before opening braces of blocks; final `return` on its own line.
- `OnEnable` subscribe / `OnDisable` unsubscribe; cache `GetComponent` in `Awake`; prefer `TryGetComponent`.
- Prefer UniTask over coroutines for async/delays; coroutines only for simple sequences.
- Prefer `is null` / `is not null`; avoid throwing from hot paths.
- Do **not** add markdown summaries documenting source changes (this Memory Bank is the exception:
  it is the assistant's persistent memory, requested explicitly).
