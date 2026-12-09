# Handoff: Power-Upy — od grilla do kodu

Ten plik jest wejściem do nowej sesji. Zawiera wszystko, co zostało ustalone w sesji projektowej,
żeby nie trzeba było jej powtarzać. Data: 2026-12-09, branch: `dev`.

## Co przeczytać najpierw

1. `GLOSSARY.md` — sekcja **„Power-Upy"** (Power-Up, Power-Up Pickup, Power-Up Drop,
   Power-Up Pickup Limit, Power-Up Duration, Power-Up Strength, Power-Up Stacking) oraz wpisy
   **Ball Despawn**, **Temporary Modifier**, **Effective Value**, **Permanent Value**.
2. `GLOSSARY.md` — sekcja **„Counter Skill Trees i karty"**: **Counter Skill Tree** (`:236`),
   **Global Skill Points** (`:240`), **Global Counter EXP** (`:234`).
3. `docs/adr/0007`, `docs/adr/0021` — ekonomia skill tree: EXP 1:1 z Points, jedna pula punktów,
   próg `Base XP × Growth^Earned`, przetrwanie Layer Reset.
4. `docs/plans/future-grilling-topics.md` — sekcja **„Counter Skill Tree — model drzewka"**.
   Właściciel węzłów power-upów jest **nierozstrzygnięty** i nie wolno go zgadywać w kodzie.
5. `docs/adr/0005` — Permanent vs Effective Value. W kodzie **złamany** (`DisplayValue` i
   `FinalValue` zwracają to samo pole), ale to nie jest temat tej sesji.

## Stan wyjściowy

- Unity **6000.6.12f1**, **Built-in Render Pipeline**, **Gamma** color space.
- **Brak testów i brak asmdefa na `dev`.** Test assembly nie może odwołać się do `Assembly-CSharp`,
  więc F1 jest weryfikowane playtestem, nie testem. Asmdef istnieje, ale na `spec/stock-board`
  (commit `1d4e9b3`, `Utility` + `Domain` + `Tests.EditMode` + `BigDoubleEditModeTests`).
- System power-upów **działa end-to-end**: kulka wpada do Countera → losowanie → pickup na planszy
  → zebranie → modyfikator → UI z timerem.
- **Nie wolno refactorować statów na `dev`.** `spec/stock-board` (+32 commity) zmienia
  `Assets/Scripts/Domain` (20 plików) i 4 assety `BigDoubleSO`. Power-upy, `BigDoubleSO.cs`
  i `Upgrades` ta gałąź **nie dotyka** — ten obszar jest bezpieczny.
- `Assets/Plugins/Demigiant` (DOTween) i `com.cysharp.unitask` są w projekcie. Brak paczki
  post-processingu. Zero własnych shaderów w repo.

## Decyzje zatwierdzone (nie otwierać ponownie)

| Temat | Decyzja |
|---|---|
| Trigger dropu | losowanie przy **Ball Despawn**, nie timer i nie „na sekundę" |
| Szansa | osobna statystyka, upgrade'owalna — nie pole w inspektorze |
| Re-pickup domyślnie | **odświeżenie Duration do pełnej wartości** (bez stackowania) |
| Wydłużanie przy re-pickupie | osobne odblokowanie z własnym limitem |
| Stackowanie siły | osobne odblokowanie z własnym limitem |
| Pokrętła | Power-Up Drop, Duration, Strength, Stacking |
| Stacking w kodzie | za flagą, **domyślnie off** = obecne zachowanie |
| Power-Up Pickup Limit | config (bezpiecznik), **nie** upgrade na razie |
| Cooldown dropu | **odłożony** do playtestu |
| Numeracja ADR | nowy ADR na `dev` = **0026** (`0025` zajęte na `spec/stock-board`) |
| Właściciel węzłów | **otwarte** → `future-grilling-topics.md` |
| Kółko na planszy | quad + kształt liczony w shaderze (SDF) |
| Shadery | Shader Graph jako główne narzędzie, HLSL jako custom nodes |
| Render | migracja na URP osobną sesją; Linear i Bloom w tym samym commicie |
| WebGL | budżet overdraw obowiązuje; bloom musi być tani i wyłączalny |

## Co jest w kodzie dziś (fakty, nie wrażenia)

- **Drop:** `Counter.cs:24` w gałęzi `Flyweight` woła `PowerUpController.TrySpawnPowerUpPrefab()`.
  Czyli losowanie jest przyklejone do despawnu **dowolnego flyweightu**, nie konkretnie kulki.
- **Szansa:** `PowerUpController.cs:11` — `[SerializeField] float _spawnChance = 0.1f`, czytana w
  `TrySpawnPowerUpPrefab` (`:43-55`). Brak limitu, brak cooldownu, brak sprawdzenia ile pickupów
  już istnieje.
- **Aktywacja:** `ActivatePowerUp` (`:61-87`) — jeden `StatModifier` na każdy efekt (`:78-79`),
  czas przez `CancellationTokenSource` + `UniTask.WaitForSeconds` (`:89-93`). Re-pickup =
  `RefreshDuration` (`:132-135`).
- **Pickup:** `PowerUpPickup.cs:8` — `const int MillisecondsDelay = 30000` (czas życia obiektu),
  osobny od `PowerUpConfig.Duration` (czas efektu). Dwie różne liczby, łatwe do pomylenia.
- **Konfiguracja:** `PowerUpConfig` — `Name`, `Duration`, `List<PowerUpEffect>`; efekt to
  `BigDoubleSO Target` + `ModifierType` + `BigDouble Value`. Dwa assety: `PointsPowerUpConfig`
  (Ball Value) i `SpawnIntervalPowerUpConfig`.
- **UI:** `PowerUpUIManager` subskrybuje eventy controllera **tylko jeśli `HasInstance`** przy
  `OnEnable` (`:13-20`). `PowerUpUIElement` liczy własny timer z `Time.time` + coroutine
  (`:17-47`) — **drugi zegar** obok CTS w controllerze.
- **Prefab:** `PowerUp.prefab` — wbudowany mesh skalowany `(1,3,1)`, obrócony o 90°, materiał
  `Transparent Green` (Standard, `_Mode: 3`, `_ZWrite: 0`), `CapsuleCollider` trigger.
- **Emission jest martwy:** `_EmissionColor` ustawiony, ale keyword `_EMISSION` **nie jest
  włączony** (`.mat:14-16` ma tylko `_ALPHAPREMULTIPLY_ON`). Materiał nie świeci.
- **Pozycja:** `PowerUpSpawnPositionFinder` — `Start()` cache'uje transformy dzieci (`:9-20`),
  losuje pin i bierze środek do najbliższego pinu (`:23-42`).

## Kolejność pracy (F1 — sam kod, bez edytora)

1. **ADR-0026** — drop przy Ball Despawn, domyślne odświeżanie, cztery pokrętła, stacking za flagą.
   Numer 0026, bo 0025 istnieje na `spec/stock-board`.
2. **Staty jako assety `BigDoubleSO`:**
   - `PowerUp Drop Chance` — wartość **absolutna** (start 0.1, do obniżenia),
   - `PowerUp Duration` — **mnożnik** (start 1), bo `Duration` jest per config,
   - `PowerUp Strength` — **mnożnik** (start 1), bo wartość efektu jest per config,
   - `PowerUp Stacking` — bramka, poziom 0/1.
   Mnożnik vs wartość absolutna to nie kosmetyka: Duration i Strength muszą skalować istniejące
   `config.Duration` i `effect.Value`, inaczej tracisz zróżnicowanie power-upów.
3. **`PowerUpController`:** chance czytany ze statu, `_maxActivePickups` jako config,
   licznik istniejących pickupów. `_spawnChance` przestaje być polem.
4. **`Counter`:** przestaje wołać `TrySpawnPowerUpPrefab` z gałęzi Flyweight; woła jedno wejście
   w stylu `PowerUpController.OnBallDespawn()`. Decyzja o dropie ma jednego właściciela.
5. **Czas życia pickupu** z configu/prefabu zamiast `const 30000`.
6. **Jeden właściciel czasu trwania:** UI czyta pozostały czas z controllera (event albo model),
   nie liczy własnego `Time.time`.
7. **Stacking za flagą** (osobny commit): model `config → stacks` zamiast `config → lista
   modyfikatorów`; flaga off = zachowanie identyczne jak dziś.

## Poza zakresem tej sesji

- Podpinanie węzłów do Counter Skill Tree i zapis skill points.
- Więcej niż dwa power-upy.
- Cooldown dropu (czeka na playtest).
- HUD, juice, shadery, audio.
- Migracja na URP (osobna sesja, skill `migrate-birp-to-urp`).
- Refactor statów / ADR-0005 (C1) — blokada: `spec/stock-board` zmienia ten obszar.

## Ograniczenia repo, których nie wolno łamać

- **Jeden system statystyk.** Wszystko (upgrady, power-upy, karty) to `StatModifier` w
  `BigDoubleSO`. Nie dodawać drugiego mechanizmu skalowania.
- **`BigDouble`, nigdy `float`** dla wartości akumulowanych przez gracza.
- **`DataController` jest właścicielem `GameData`** — mutacja tylko przez `AddPoints` /
  `SpendPoints` / `SpendPrestigePoints`.
- **Zero alokacji w `Update`; UI event-driven.**
- **WebGL first** — brak IO plików, brak wątków, tylko `PlayerPrefs`.
- **`Upgrade` to nie MonoBehaviour** — trzeba `Dispose()` przed porzuceniem.
- **Nie dodawać nowych singletonów.** `PowerUpController` już jest `PersistentSingleton`.

## Znane pułapki

- **`PowerUpUIManager` może nigdy nie zasubskrybować.** `OnEnable` sprawdza `HasInstance`
  (`:15-19`); jeśli controller powstanie później, UI zostaje martwe. Naprawić przy okazji F1.
- **Dwa zegary na jeden czas trwania** (`CTS` w controllerze, `Time.time` w UI). Rozjazd jest
  kwestią czasu, nie pytaniem „czy".
- **Drop jest przyklejony do `Flyweight`, nie do kulki.** Każdy inny flyweight z colliderem, który
  wejdzie w trigger Countera, też losuje drop.
- **`TrySpawnPowerUpPrefab` nie sprawdza, ile pickupów już jest** — przy wysokim spawn rate
  plansza się zadusi (pickup żyje 30 s).
- **`PowerUpPickup` sprawdza `Ball`, a `Counter` obsługuje `Ball` i `Flyweight` osobno** — przy
  zmianie prefabu kulki sprawdzić, który komponent faktycznie jest na obiekcie.
- **`PersistentSingleton.Instance` potrafi stworzyć GameObject** (`PersistentSingleton.cs:15-22`)
  z pustymi `SerializeField`. Nie wołać `.Instance` z UI bez guardu.
- **`Ball.Start()` ustawia globalną `Physics.gravity`** (`Ball.cs:39`) — nie dotyczy triggerów,
  ale każda nowa fizyka w scenie odziedziczy tę wartość.
- **Emission w materiale jest wyłączony** (`_EMISSION`), więc „świecenie" do tej pory nie działało.
  Nie diagnozować tego jako błędu shadera.

## Otwarte liczby (balans, nie architektura)

| Parametr | Start | Uwaga |
|---|---|---|
| Power-Up Drop Chance | 0.1 → niżej | system odblokowywany w mid-game, dużo kul; 0.1 było pod testy |
| Czas życia pickupu | 30 s | obecnie `const`; przenieść do configu |
| Power-Up Pickup Limit | 3 | bezpiecznik; sprawdzić, czy w ogóle wiąże |
| Duration mnożnik | 1 | |
| Strength mnożnik | 1 | |
| Max stacków | 1 | bez odblokowania |

## Do zmierzenia w pierwszym playteście

- Ile pickupów pojawia się na minutę przy 1, 5 i 20 kulach/s przy tej samej szansie.
- Czy limit 3 kiedykolwiek wiąże, czy jest martwy.
- Ile pickupów jest jednocześnie na planszy bez limitu (punkt wyjścia dla balansu).
- Czy gracz zauważa pickup, zanim zniknie (30 s przy pełnej planszy kul).
- Czy re-pickup zdarza się w ogóle, i czy odświeżenie jest odczuwalne.
