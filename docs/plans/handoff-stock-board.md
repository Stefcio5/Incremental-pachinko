# Handoff: Stock Board — od projektu do kodu

Ten plik jest wejściem do nowej sesji. Zawiera wszystko, co zostało ustalone w sesji projektowej
(grill + schematy), żeby nie trzeba było jej powtarzać.

## Co przeczytać najpierw

1. `GLOSSARY.md` — zwłaszcza sekcja **„Stock Board: wieża i sloty"** (Tulip, Gate, Spiral Gutter,
   Pass-Through Slot, Gold Ball State, Jackpot Counter, Track Gap, Mill) oraz wpisy
   **Active Ball Limit**, **Layer Ball Stock**, **Ball Despawn**, **Basic Upgrades**.
2. `docs/adr/0015`, `0016`, `0018`, `0020`, `0023` — ekonomia warstw, Stock, alokacje, waluty.
3. `docs/plans/stock-board-v5.html` — **źródło prawdy dla geometrii**. Rysunek 240 × 420 px,
   skala 1:1, wszystkie elementy mają współrzędne w kodzie.
4. `docs/plans/tower-scale-check.html` — dlaczego wieża nie mieści się w obecnym kadrze.
5. `docs/plans/refs/pachinko-tower-v4.html` — oryginalny schemat użytkownika (kontekst decyzji).
6. `memory-bank/activeContext.md` — ograniczenia techniczne repo i znane sharp edge'y.

## Stan wyjściowy

- **Stock Board nie istnieje w kodzie.** `grep -r "Stock" Assets` → 0 trafień. Istnieje wyłącznie
  w dokumentacji.
- Gra jest grywalna end-to-end na Base Board: `Assets/Counter/Main Scene.unity` (jedyna scena w buildzie).
- Unity **6000.6.12f1**, w projekcie jest **`com.unity.pipeline` 1.0.1** — Editorem da się sterować
  z linii komend (kompilacja, uruchomienie, zrzuty).
- Brak testów. `com.unity.test-framework` jest zainstalowany.

## Decyzje zatwierdzone (nie otwierać ponownie)

| Temat | Decyzja |
|---|---|
| Sylwetka | pionowa wieża **40 × 70 j.**, 3 kolumny, 2 zwoje rynien |
| Kamera | przewijana (scroll / drag myszką); Base Board na osobnym piętrze, obie plansze symulują zawsze |
| Bramki | rytm **3 s otwarte / 5 s zamknięte** + Tulip otwiera natychmiast i dodaje +50% czasu |
| Środek | bez bramki, wąski otwór, zawsze otwarty — najrzadsza ścieżka |
| Winda przy prawej ścianie | **wycięta** (kula, która nie despawnuje, nigdy nie wraca do Stock) |
| Rynny | **prawdziwa fizyka**: rynna o przekroju U, jeden proceduralny mesh + MeshCollider, nie skryptowy transport |
| Sloty | osiągalne **wyłącznie przez rynnę**; kula w slocie dostaje efekt i leci dalej |
| Slot złoty | **Gold Ball State ×2** do końca spadania — nie zmienia Ball Tier, nie tworzy Lucky Ball (ADR-0024 zostaje) |
| Dolny złoty counter | **Jackpot Counter** — burst Points 2 |
| Dno | 9 counterów × 3,0 j. + 8 szczelin × 1,5 j. = ~70% pokrycia |
| Tory | routing, nie wypłata; przerwa testuje prędkość, w sekcji torów **nie ma kołków** |
| Młynki | 3, pod slotami, zawsze **nad** testem prędkości |
| Waluty | Points 2 = „jak często trafiasz"; Stock 2 = „co dostajesz, gdy trafisz"; PP = automatyzacja |
| Active Ball Limit | **per plansza**; Base Board = 2 (stan faktyczny), Stock Board = 5 (propozycja) |
| Skill tree | nic — drzewka są per kolor countera i globalne, sloty nie mają koloru |

## Geometria: przeliczenie px → jednostki

Rysunek ma 240 × 420 px. **1 px = 1/6 j. = 0,1667 j.**

```
z (poziomo) = (px_x - 120) / 6
y (pionowo, do góry) = (420 - px_y) / 6
```

| Sekcja | py | y [j.] | uwagi |
|---|---|---|---|
| Pasek spawnu | 6 | 69 | 16,7 j. szerokości, ±8,3 j. |
| Pole kołków 1 | 22–58 | 66,3–60,3 | 6 rzędów co 2 j., rozstaw 4 j., x 16–224 px |
| Tulipany | 88–102 | 55,3–53 | z = ±14,3 j. |
| Dach Λ / otwór | 123–129 | 49,5–48,5 | otwór 1,67 j. = 2,1 średnicy kulki |
| Rynny U | 132–186 | 48–39 | promień 2,17 j., 2 zwoje, 28 j. drogi |
| Sloty | 192–204 | 38–36 | 5,67 j. szerokości, środki z = −11,7 / 0 / +11,7 |
| Młynki | 214 | 34,3 | r = 1,33 j. |
| Tory | 224–290 | 32,7–21,7 | rampy, przerwy przy z = −8,3 / +8,3 |
| Gęste kołki | 306–362 | 19–9,7 | x 16–208 px |
| Countery | 388–402 | 5,33–3 | 9 × 3,0 j. + 8 szczelin × 1,5 j., wys. 2,33 j. |

Kulka: promień **0,4 j.** (jak dziś). Counter z `Box.prefab` ma 4 j. wysokości — trzeba przeskalować
oś Y do ~0,58 albo zaprojektować własny prefab.

## Kolejność pracy

1. **ADR** — `docs/adr/` nowy plik (następny wolny numer): dlaczego Stock Board jest pionową wieżą
   przewijaną kamerą, dlaczego rynny to prawdziwa fizyka zamiast skryptowego transportu i dlaczego
   Active Ball Limit / licznik kul są per plansza. Trzy decyzje trudne do cofnięcia i zaskakujące
   bez kontekstu.
2. **`BallSpawnCounterSO` per plansza** — dziś istnieje **jeden globalny** asset
   (`Assets/Scriptable Objects/BallSpawnCounter.asset`), a `Counter.cs` robi `Remove(1)`,
   `Spawner.cs` `Add()`. Dwie plansze na jednym liczniku mieszają UI `Balls: x/y` i zwalniają
   miejsce na niewłaściwej planszy. To musi być pierwsze — bez tego wieży nie da się testować.
3. **Statyczna plansza w scenie** — ściany, countery, oba pola kołków (`PinGenerator` bez zmian),
   umieszczona nad Base Board. Bez ekonomii, bez slotów. Cel: zobaczyć wieżę w Editore.
4. **`SpiralGutter`** — generator meshu (profil U wyciągnięty po helisie) + `MeshCollider`,
   `[ContextMenu("Generate")]` w stylu `PinGenerator`. 3 sztuki, 2 zwoje.
5. **`Gate` + `Tulip`** — rytm + natychmiastowe otwarcie; sterowanie `Collider.enabled`.
6. **`PassThroughSlot` + `GoldBallState`** — ładuj / gold / klon; mnożnik w `Ball.GetUpgradeValue()`
   do despawnu.
7. **`Jackpot Counter`** — burst Points 2.

Ekonomia (`Layer Ball Stock`, `Points 2`, `Stock 2`) to osobny, większy projekt — **nie wchodzić w nią
przy okazji robienia planszy**.

## Ograniczenia repo, których nie wolno łamać

- **Jeden system statystyk.** Wszystko (upgrady, power-upy, karty) to `StatModifier` w `BigDoubleSO`.
  Nie dodawać drugiego mechanizmu skalowania.
- **`BigDouble`, nigdy `float`** dla wartości, które gracz akumuluje. Serializacja przez stringi.
- **`DataController` jest właścicielem `GameData`** — mutacja tylko przez `AddPoints` / `SpendPoints` /
  `SpendPrestigePoints`, inaczej `OnDataChanged` nie strzeli.
- **Pooling obowiązkowy** dla kul i floating textu; limit planszy ≤ `maxPoolSize` (1000).
- **Zero alokacji w `Update`**; UI event-driven.
- **WebGL first** — brak IO plików, brak wątków, tylko `PlayerPrefs`.
- **`Upgrade` to nie MonoBehaviour** — trzeba `Dispose()` przed porzuceniem, inaczej modyfikatory
  wyciekają na SO.

## Znane pułapki

- **`Upgrade` liczy efekt od `CurrentLevel`, nie od poziomu zakupionego** (`Upgrade.cs:176`).
  Dlatego `StartingLevel` **dodaje do statystyki**: `MaxBallAmount` = baza 1 + 1×1 = **2**.
  Gra faktycznie startuje z 2 kulami, nie z 5.
- `MaxBallAmountConfig.upgradeType = 1` (Spawner), a glossariusz klasyfikuje Active Ball Limit jako
  Basic. Na Stock Boardzie Points 2 kupuje oba typy, więc to nie blokuje — ale przy przenoszeniu
  konfiguracji trzeba o tym wiedzieć.
- `BuyXStrategy.GetCost` twardo rzutuje `costFormula` na `ExponentialFormula` — każdy config z inną
  formułą wywala się przy zakupie.
- `Ball.Start()` ustawia **globalną** `Physics.gravity = (0, −20, 0)` — działa na całą scenę.
- `Spawner` używa wartości upgradu jako interwału auto-spawnu, a `_spawnInterval` tylko dla hold.
- `DataController.Update()` zawiera cheat na klawisz `A` (1 000 000 punktów).
- `ColorfulBalls.GetRandomBallFlyweightSettings` jest zależny od kolejności na liście.
- Scena jest ręcznie wpieczona — **nie ma `BoardConfig`**; układ planszy to transformy w scenie.

## Otwarte liczby (balans, nie architektura)

| Parametr | Start | Uwaga |
|---|---|---|
| Active Ball Limit Stock Board | 5 | osobny SO; wieża ma 2× dłuższy przelot |
| Cykl bramki | 3 s / 5 s | punkt startowy |
| Gold Ball State | ×2 | do końca spadania |
| Jackpot Counter | ×50–×500 Red Boxa | do ustalenia |
| Przerwa w torze | 1,5–2,5 średnicy kulki | zależy od tarcia i clampów |
| Rozstaw kołków w wieży | 4 j. | Base Board ma 2 j. |

## Do zmierzenia przy pierwszym playteście

Przerwa w torze testuje tylko kule **toczące się po rampie**. Kula, która przegapiła spiralę, spada
między rampami i omija test. Jeżeli okaże się, że **mniej niż ~40% kul w ogóle wjeżdża na rampę**,
dokładamy skosy zbierające nad torami (dwie pochyłe ściany, ~godzina pracy). Nie projektować ich
na wyczucie — najpierw puścić 50 kul i policzyć.
