# Array Game (Demonin) — analiza mechanik warstw A–D

**Data researchu:** 2026-12-04  
**Zakres:** mechaniki warstw A, B, C i D w grze *Array Game* autorstwa Demonina: zdobywanie walut, reset niższej warstwy, formuły konwersji, wpływ wyższych warstw na niższe, pasywne zyski i powtarzalność modelu.  
**Cel:** materiał opisowy do późniejszej dyskusji produktowej. Raport nie zawiera rekomendacji implementacyjnych dla *Incremental-pachinko*.

---

## 1. Źródła i ich status

Podstawą są **oficjalna gra i jej kod serwowany z oficjalnej domeny**, a nie wiki, streszczenia czy skrypty społeczności.

| Źródło | URL | Status | Wykorzystanie |
|---|---|---|---|
| Oficjalna gra (v0.4.2) | <https://demonin.com/games/arrayGame/> | primary, działa | teksty UI, przyciski, opis w stopce |
| Oficjalny skrypt gry | <https://demonin.com/games/arrayGame/script.js> | primary, działa | cała logika: produkcja, reset, mnożniki |
| Oficjalne stałe | <https://demonin.com/games/arrayGame/constantsv042.js> | primary, działa | bazy/eksponenty kosztów, progi milestone'ów |
| Oficjalny changelog | <https://demonin.com/games/arrayGame/changelog.txt> | primary, działa | wersja, endgame, historia zmian |
| Oficjalna lista gier | <https://demonin.com/games/> | primary | oficjalny opis „Expand your array…” |
| Repo GitHub autora | <https://github.com/DemoninCG/ArrayGame> | **404** na 2026-12-04 | nie da się użyć; repo usunięte lub prywatne |
| Galaxy.click (dystrybucja) | <https://galaxy.click/play/23> | secondary | tylko kontekst; metadane podają starszą wersję |
| Automator społeczności | <https://github.com/abramhindle/array-game-automation> | third-party | nieużyty do ustaleń mechanicznych |

**Uwaga o wersji:** stopka gry podaje `Array game v0.4.2`, a ostatni wpis changelogu to `v0.4.2 (15/05/23)`. Strona galaxy.click podaje jako „latest update” v0.4.0 i datę 2023/05/13 — jest to metadana dystrybutora, nie źródło prawdy o aktualnym buildzie. W raporcie używam wersji z oficjalnej strony.

**Uwaga o line numbers:** numery linii odnoszą się do plików pobranych 2026-12-04 z oficjalnych URL-i. Mogą się przesunąć, jeśli autor opublikuje nową wersję; nazwy funkcji i fragmenty kodu są stabilniejsze.

**Konwencja cytowania:** w dalszej części `script.js` = <https://demonin.com/games/arrayGame/script.js>, `constantsv042.js` = <https://demonin.com/games/arrayGame/constantsv042.js>, `arraygame.html` = <https://demonin.com/games/arrayGame/>, `changelog.txt` = <https://demonin.com/games/arrayGame/changelog.txt>.

---

## 2. Najważniejsze ustalenia (skrót)

1. **Warstwy A–D to „array items”**, nie oddzielne systemy punktów. A, B, C, D są walutami; każda ma własne generatory i własny zestaw ulepszeń/milestone'ów. Powyżej D istnieją jeszcze E i F („Array items II”), a G/H to placeholdery.
2. **Reset warstwy N resetuje wszystkie niższe warstwy**, nie tylko bezpośrednio poprzednią. Reset B resetuje A; reset C resetuje A i B; reset D resetuje A, B i C. Bieżąca warstwa (ta, dla której robisz reset) zostaje zachowana.
3. **Formuła konwersji jest identyczna dla B, C i D (oraz separatorów):**
   `G = floor((log10(X + 1) / 10)^2)` dla `X >= 1e10`, gdzie `X` to ilość natychmiast niższej waluty. Próg następnego punktu: `10^(10 * sqrt(G + 1))`.
4. **Pasywny zysk to 20% aktualnego „reset amount” na sekundę** (czyli `BToGet`/`CToGet`/`DToGet` — kwoty, jaką dałby reset), a nie 20% posiadanych punktów ani 20% produkcji. Odblokowuje się go na konkretnym progu danej warstwy: B — ulepszenie za 200 B, C — milestone 300 C, D — milestone 100 D. Separatory mają 100% na sekundę za 100 SP.
5. **Wyższe warstwy wpływają na niższe asymetrycznie.** B mnoży produkcję A-1; C mnoży produkcję A-1 i zysk B; D mnoży produkcję A-1 oraz zyski B i C; E mnoży produkcję A-1 i zysk D; F mnoży zysk separatorów/SP. Nie ma jednego uniwersalnego „× wszystko poniżej”.
6. **Model powtarza się najbardziej dla B/C/D**, ale nie jest identyczny: A ma inne koszty i tylko 3 ulepszenia; B ma 10 ulepszeń; C ma 14 milestone'ów; D ma 16 milestone'ów. E/F łamią schemat (po jednym generatorze, zdobywane za total SP), a G/H nie mają mechaniki.
7. **Wyświetlana wartość tablicy `{...}` jest kosmetyczna.** To uproszczona notacja w stylu Bird's Array Notation, nie waluta i nie wynik. Nie wpływa na produkcję.
8. **Oficjalne repo GitHub jest niedostępne** (404). Najmocniejszym dostępnym źródłem jest niezminifikowany `script.js` z oficjalnej strony.

---

## 3. Słownik: warstwy, waluty, „array value”

W UI warstwy nazywają się dokładnie:

- **Array item A** — waluta A, generatory A-1…A-5, ulepszenia A.
- **Array item B** — waluta B, generatory B-1…B-5, ulepszenia B, A-boostery/A-boosteratory.
- **Array item C** — waluta C, generatory C-1…C-5, milestone'y C.
- **Array item D** — waluta D, generatory D-1…D-5, milestone'y D, odblokowanie separatorów.
- **Array items II** — E i F; po jednym generatorze (E-1, F-1); G/H jako nagłówki-placeholdery.
- **Separators** — osobny system: licznik separatorów `[N]`, punkty SP, boosty SP-B/SP-D/SP-Ch i 6 ulepszeń separatorów.

Tablica wyświetlana w nagłówku ma postać `{A, B, C, D [separator] E, F}` (fragmenty pojawiają się wraz z odblokowaniem). Wartość po znaku `=` jest obliczana tylko w `updateVisuals()` (`script.js`, linie 389–406):

- dla samego A: `{A} = A`,
- dla A i B: `{A, B} = A^B`,
- dla wyższych odblokowań: uproszczone `A^B` albo `A tetrate B`, a przy bardzo dużych wartościach display może być pusty.

To **nie jest** mechanika gry: `arrayValue` nie jest używane w `updateVariables()` ani w żadnej formule produkcji. Stopka gry mówi „Notation and analysis are based on Bird's Array Notation”, a opis na galaxy.click (platforma dystrybucyjna) nazywa grę „loosely based on Bird's Array Notation”. Traktuję to jako warstwę prezentacyjną, nie jako źródło zasad.

---

## 4. Jak działa pojedyncza warstwa (A–D)

### 4.1 Generatory

A, B, C i D mają po **5 generatorów** w łańcuchu:

- A-1 produkuje A; A-2 produkuje A-1; A-3 produkuje A-2; A-4 produkuje A-3; A-5 produkuje A-4.
- B-1 produkuje **A-5**; B-2 produkuje B-1; B-3 produkuje B-2; B-4 produkuje B-3; B-5 produkuje B-4.
- C-1 produkuje **B-5**; C-2…C-5 produkują odpowiednio C-1…C-4.
- D-1 produkuje **C-5**; D-2…D-5 produkują odpowiednio D-1…D-4.

To ważny wzorzec: **pierwszy generator wyższej warstwy zasila piąty generator niższej warstwy**, który kaskadowo schodzi w dół łańcucha. Dzięki temu wyższa warstwa może odbudować niższą bez pełnego resetu — np. B-1 dodaje A-5, A-5 dodaje A-4, itd. aż do A-1 i A.

Produkcja pojedynczego generatora (`updateVariables()`, odpowiednio linie 641–675 dla A, 698–719 dla B, 756–775 dla C, 803–817 dla D):

- pierwszy generator w łańcuchu produkuje `count` jednostek na sekundę,
- każdy kolejny produkuje `count / 10` jednostek poprzedniego tieru na sekundę.

Koszty są geometryczne:

`cost_i = floor(base_i * exponent_i^bought_i)`

Stałe (`constantsv042.js`, linie 3–16):

| Warstwa | Bazy kosztów | Eksponenty |
|---|---|---|
| A | `[10, 100, 1000, 100000, 1e7]` | `[1.2, 1.3, 1.4, 1.5, 1.6]` |
| B | `[10, 100, 1000, 10000, 100000]` | `[1.2, 1.3, 1.4, 1.5, 1.6]` |
| C | `[10, 100, 1000, 10000, 100000]` | `[1.2, 1.3, 1.4, 1.5, 1.6]` |
| D | `[10, 100, 1000, 10000, 100000]` | `[1.2, 1.3, 1.4, 1.5, 1.6]` |

Czyli A ma droższe wysokie tiery (A-4 od 100 000, A-5 od 10 mln), a B/C/D mają identyczne bazy. To jedna z pierwszych różnic, które łamią „identyczność warstw”.

**Po 20 kupionych** generatorach każdy kolejny daje mnożnik produkcji tego generatora:

`production *= (bought - 19)^p`

Domyślnie `p = 0.2`. Wyjątki:

- A: `p = 0.6` po B upgrade #2 (50 B); `p = 2` po D milestone 2 D (D milestone nadpisuje B upgrade).
- B: `p = 2` po C milestone 30 000 C; domyślnie 0.2.
- C: `p = 2` po D milestone 200 000 D; domyślnie 0.2.
- D: zawsze 0.2 — D nie ma ulepszenia tego mnożnika.

Przykład: przy 21 kupionych A-1 mnożnik wynosi `(21-19)^0.2 = 2^0.2 ≈ 1.149`; przy 30 kupionych `11^0.2 ≈ 1.615`. To nie jest „+X% za każdy kolejny”, tylko coraz słabszy przyrost.

### 4.2 Ulepszenia i milestone'y

**A — 3 ulepszenia** (`arraygame.html`, linie 66–68; `script.js`, linie 1049–1099):

| # | Nazwa | Koszt | Efekt |
|---|---|---|---|
| 1 | Double A-1 production | `1e6 * 10^level` A | produkcja A-1 `* 2^level` |
| 2 | Double A-2 production | `1e8 * 100^level` A | produkcja A-2 `* 2^level` |
| 3 | Triple B gain | `1e80 * (1e10)^level` A | `BToGet * 3^level`; odblokowywane przez B upgrade #5 |

Uwaga: A upgrade #3 jest odblokowywane dopiero po kupieniu B upgrade #5 za 15 000 B. To przykład, gdzie **warstwa B odblokowuje ulepszenie w A**, a nie tylko mnoży jego produkcję.

**B — 10 ulepszeń** (`arraygame.html`, linie 113–122; `script.js`, linie 1100–1166):

| # | Koszt | Nazwa / efekt |
|---|---|---|
| 1 | 20 B (nie odejmuje B) | Unlock buy max for A upgrades |
| 2 | 50 B | poprawia formułę mnożnika „po 20” dla A: 0.2 → 0.6 |
| 3 | 200 B | automatycznie 20% B reset amount na sekundę |
| 4 | 2 000 B | B-1s bought mnożą produkcję A-boosteratorów (A-booster gain) |
| 5 | 15 000 B | odblokowuje A upgrade #3 (Triple B gain) |
| 6 | 500 000 B | B generators bought mnożą odpowiadający generator A |
| 7 | 5 000 000 B | produkcja A-boosteratorów silniejsza (baza 11 → 21, dzielnik 10 → 20) |
| 8 | 100 000 000 B | produkcja generatorów B `* 100` |
| 9 | `1e80 * (1e10)^level` B | Triple C gain: `CToGet * 3^level` |
| 10 | `1e200 * (1e100)^level` B | Triple D gain: `DToGet * 3^level` |

B #9 i #10 to ulepszenia skalujące się bez górnego limitu (każdy poziom coraz droższy), a nie jednorazowe flagi. B #9 jest widoczne od 1 000 000 C (albo po resecie D), a jego efekt tam też się aktywuje. B #10 jest widoczne od 100 000 C (albo po odblokowaniu separatorów), ale jego efekt działa dopiero od 50 000 D (albo od odblokowania separatorów) — to niespójność opisana w sekcji 9.

**C — 14 milestone'ów** (`arraygame.html`, linie 162–175; `constantsv042.js`, linia 13):

| C | Efekt |
|---|---|
| 1 | Unlock Ch-A1 |
| 3 | Keep B upgrades 2 and 3 on C reset |
| 5 | C amount multiplies B generator production |
| 8 | Keep all B upgrades permanently |
| 10 | Unlock Ch-A2 |
| 20 | Automatically buy A upgrades |
| 30 | A-boosterators multiply A generator production |
| 50 | Automatically buy A generators (outside Ch-A1) |
| 100 | Unlock Ch-A3 |
| 300 | Automatically gain 20% of C reset amount per second |
| 10 000 | Unlock Ch-A4 |
| 30 000 | Formula for the B generator amount boost is improved |
| 100 000 | C-4s bought multiply C gain |
| 1 000 000 | Unlock a new B upgrade |

**D — 16 milestone'ów** (`arraygame.html`, linie 253–269; `constantsv042.js`, linia 16):

| D | Efekt |
|---|---|
| 1 | Unlock Ch-B1 |
| 2 | A generator amount boost formula is improved again |
| 4 | Keep C milestones on D reset |
| 7 | Keep A challenges on B-D resets |
| 10 | Unlock Ch-B2 |
| 30 | Automatically buy B upgrades and A-boosterators |
| 60 | Automatically buy B generators |
| 100 | Automatically gain 20% of D reset amount per second |
| 400 | D-1s bought multiply C gain |
| 1 000 | Unlock Ch-B3 |
| 2 000 | D gain is squared |
| 20 000 | C generators multiply their corresponding B generator's production |
| 50 000 | Unlock a new B upgrade |
| 200 000 | Formula for the C generator amount boost is improved |
| 2 500 000 | Unlock Ch-B4 |
| 75 000 000 | D-5 amount multiplies C generator production |

Uwaga: Ch-A1 i Ch-B1 są w HTML widoczne od razu po odblokowaniu swojej sekcji challenge'ów; milestone'y „1 C — Unlock Ch-A1” i „1 D — Unlock Ch-B1” są w praktyce formalnością.

Wiele z tych milestone'ów to **automatyzacja niższej warstwy**: C 20/50 automatyzuje A, D 30/60 automatyzuje B. To inny rodzaj wpływu niż mnożnik — gracz nie musi już klikać, ale nadal musi mieć odpowiednie zasoby, bo automaty kupują „buy max” bez wydawania waluty (funkcje `buyUpgrade(1,5)` i `buyMaxGenerators(1,7)` w `updateVariables()`; analogicznie dla B).

---

## 5. Reset i konwersja

### 5.1 Wzór konwersji

Dla B, C i D (oraz separatorów) obowiązuje ten sam wzór (`script.js`):

```js
// BToGet — linie 678–692
if (game.array[0].gte(1e10)) {
  game.BToGet = game.array[0].add(1).log10().div(10).pow(2).floor()
} else {
  game.BToGet = new Decimal(0)
}
```

Analogicznie:

- `CToGet` z `game.array[1]` (B), linie 735–748,
- `DToGet` z `game.array[2]` (C), linie 784–796,
- `separatorsToGet` z `game.array[3]` (D), linie 836–843.

Czyli:

`G = floor((log10(X + 1) / 10)^2)` dla `X >= 1e10`, w przeciwnym razie `0`.

Próg następnego punktu pokazywany w UI:

`X_next = 10^(10 * sqrt(G + 1))`

To wynika z odwrócenia wzoru; UI używa `BToGet + 1` (analogicznie `CToGet + 1`, `DToGet + 1`), a nie aktualnie posiadanej waluty.

**Ważne:** konwersja zależy tylko od **natychmiast niższej** waluty (A → B, B → C, C → D, D → separatory). Ilość posiadanego B nie zwiększa bezpośrednio `BToGet`; zwiększa ją pośrednio, bo B mnoży produkcję A-1, co zwiększa A. To łańcuch, nie suma całej tablicy.

### 5.2 Które warstwy resetuje reset

`prestige(x)` (`script.js`, linie 1196–1341) ma kumulujące się bloki `if (x >= 1)`, `if (x >= 2)`, `if (x >= 3)`, `if (x >= 4)`. Dlatego:

| Reset | Wymóg | Dodaje | Resetuje | Zachowuje |
|---|---|---|---|---|
| **B** (`prestige(1)`) | A ≥ 1e10 | `B += BToGet` | A: amount = 10, generatory, bought, koszty, produkcja; A upgrade #1 i #2 | B, generatory B, ulepszenia B; **A upgrade #3**; C/D |
| **C** (`prestige(2)`) | B ≥ 1e10 | `C += CToGet` | A (jak wyżej, plus A upgrade #3); B: amount = 1, generatory B, A-boostery, A-boosteratory; warunkowo ulepszenia B | C, generatory C, milestone'y C; D |
| **D** (`prestige(3)`) | C ≥ 1e10 | `D += DToGet` | A, B (jak wyżej); C: amount = 1, generatory C; warunkowo milestone'y C, challenge'e A, B upgrade #9 | D, generatory D, milestone'y D |
| **Separator** (`prestige(4)`) | D ≥ 1e10 | `separators += separatorsToGet`; `SP += separatorsToGet` | A, B, C, D (kumulatywnie); generatory D; warunkowo C/D amount i milestone'y, ulepszenia B, challenge'e | separators, SP, ulepszenia/boosty separatorów |

Kluczowe konsekwencje:

- **Reset C nie daje B z resetu A.** `prestige(2)` najpierw wykonuje blok B (dolicza `BToGet`), a potem ustawia `array[1] = 1`. Czyli B z resetu A jest nadpisywane. Analogicznie reset D ustawia `array[2] = 1`, gubiąc C z resetu B. Dostajesz tylko walutę docelową.
- **Reset jest kumulatywny, nie „tylko poprzednia warstwa”.** Reset D resetuje A, B i C. Etykiety UI są z tym zgodne: „Reset all A-B content for C”, „Reset all A-C content for D”, „Reset all A-D content…”.
- **Bieżąca warstwa zostaje.** Reset B nie zeruje B; reset C nie zeruje C; reset D nie zeruje D. To klasyczny model „poświęcasz niższe warstwy, zachowujesz obecną”.
- **Waluty mają dolny floor 1.** Kod wymusza `if (array[N] < 1) array[N] = 1` dla odblokowanych warstw (linie 696, 754, 801, 845). UI mówi wprost: „If your B/C/D is ever reduced to 0, it will automatically increase to 1”.

### 5.3 Co jest zachowywane (wyjątki od „reset all”)

To nie jest czysty reset wszystkiego. Najważniejsze wyjątki:

- **A upgrade #3 (Triple B gain) przetrwa reset B.** `prestige(1)` zeruje tylko `AUpgradesBought[0]` i `[1]`; `[2]` zostaje. Dopiero reset C (`prestige(2)`) zeruje `AUpgradesBought[2]`. To sprzeczne z etykietą „Reset all A content”, ale zgodne z kodem.
- **B upgrade #2 i #3** zostają na reset C, jeśli po doliczeniu C osiągniesz co najmniej 3 C (`CMilestonesReached >= 2`). Inaczej są zerowane — chyba że masz już odblokowane D (`unlocks >= 3`) lub separator upgrade #4, bo wtedy warunek resetu jest wyłączony.
- **B upgrade #4, #6, #7 i #8 (indeksy 3, 5, 6, 7)** zostają na reset C, jeśli osiągniesz co najmniej 8 C (`CMilestonesReached >= 4`). To realizuje milestone „Keep all B upgrades permanently”. Ta sama furtka (`unlocks >= 3` lub separator upgrade #4) chroni je niezależnie od C.
- **C milestone'y** zostają na reset D, jeśli masz co najmniej 4 D (`DMilestonesReached >= 3`). Inaczej `CMilestonesReached` jest ustawiane na 1.
- **Challenge'e A** są zachowywane na reset B i C zawsze; na reset D zostają, jeśli masz co najmniej 7 D (`DMilestonesReached >= 4`). Inaczej challenge'e 1–4 są zerowane.
- **B upgrade #9 (Triple C gain)** jest zerowany na reset D (a więc także na reset separatora, który wywołuje `prestige(3)`), chyba że masz separator upgrade #4 („Keep B upgrades on separator reset”).
- **B upgrade #10 (Triple D gain)** jest zerowany na reset separatora, chyba że masz separator upgrade #4.
- Uwaga: milestone „Keep all B upgrades permanently” z 8 C dotyczy resetów C; reset D i separatora mają własne wyjątki (m.in. B #9 i #10).
- **Ulepszenia separatorów** mogą zachować challenge'e (#1), C i milestone'y C (#2), D i milestone'y D (#3; UI mówi „Keep 1 D and C milestones”, ale kod zachowuje D i milestone'y D, nie C) oraz ulepszenia B (#4).

### 5.4 Przykłady liczbowe

Dla `G = floor((log10(A + 1) / 10)^2)`:

| A | B (wynik resetu) | Próg następnego B |
|---|---|---|
| `1e10` | 1 | `~1.387e14` A |
| `1e14` | 1 | `~1.387e14` A |
| `~1.387e14` | 2 | `~2.092e17` A |
| `1e20` | 4 | `~2.294e22` A |
| `1e30` | 9 | `~4.195e31` A |
| `1e100` | 100 | `~3.153e100` A |

To pokazuje, że każdy kolejny punkt warstwy wymaga **wykładniczo** większej ilości niższej waluty; wzrost jest kwadratowy względem logarytmu, czyli bardzo „miękki” na początku i coraz bardziej wymagający później.

---

## 6. Pasywne zyski

Pasywny zysk nie jest „procentem posiadanych punktów”. To **procent aktualnego reset amount** danej warstwy, liczony co tick:

```js
// B — po kupieniu B upgrade #3 (200 B), linia 697
if (game.BUpgradesBought[2].eq(1)) {
  game.array[1] = game.array[1].add(game.BToGet.div(5).div(timeDivider))
}
```

`BToGet / 5` to 20% `BToGet` na sekundę. Analogicznie:

- **C:** milestone 300 C → `array[2] += CToGet / 5` (linia 755).
- **D:** milestone 100 D → `array[3] += DToGet / 5` (linia 802).
- **Separatory:** separator upgrade #5 za 100 SP → `separators[0] += separatorsToGet` oraz `separatorPoints += separatorsToGet` (linie 832–835). To 100%, nie 20%.

UI pokazuje to jako:

- B: „You are gaining X B per second”, gdzie `X = BToGet / 5`,
- C: „You are gaining X C per second”, gdzie `X = CToGet / 5`,
- D: „You are gaining X D per second”, gdzie `X = DToGet / 5`,
- separatory: „Your separator and SP are increasing by X per second”.

**Kiedy się odblokowuje:**

| Warstwa | Próg | Typ | Efekt |
|---|---|---|---|
| B | 200 B | B upgrade #3 (jednorazowy) | 20% `BToGet`/s |
| C | 300 C | C milestone at 300 C | 20% `CToGet`/s |
| D | 100 D | D milestone at 100 D | 20% `DToGet`/s |
| Separatory | 100 SP | separator upgrade #5 | 100% `separatorsToGet`/s |

**Ważne niuanse:**

- Pasywny zysk jest funkcją **aktualnego** `XToGet`, a nie historycznego. Jeśli przestaniesz rozwijać niższą warstwę, `XToGet` przestanie rosnąć, a pasywny zysk zwolni.
- Pasywny zysk nie zastępuje resetu: reset daje natychmiast `XToGet` (floor), ale zeruje niższe warstwy; pasywny zysk daje tę samą kwotę rozłożoną w czasie (20% na sekundę), bez resetowania czegokolwiek i bez natychmiastowego skoku. To równoległe źródło, nie alternatywa.
- Pasywny zysk B działa także w challenge'ach (kod nie wyłącza go w `currentChallenge`), o ile `BToGet > 0`. To może być istotne dla tempa challenge'ów.
- Pasywne C/D zależą od milestone'ów, które mogą zostać wyzerowane przy wyższym resecie (C milestone'y na D reset bez 4 D; D milestone'y na separator reset bez upgrade #3). Czyli pasywny zysk nie jest „wieczny” bez retention.

---

## 7. Wpływ wyższej warstwy na niższą

### 7.1 Mnożniki od ilości waluty

To najprostszy, ale asymetryczny mechanizm. W `updateVariables()`:

| Źródło | Mnożnik | Co dokładnie mnoży |
|---|---|---|
| B | `B^0.4 * 0.6 + 1` | produkcję **A-1** (linia 661) |
| C | `C^0.6 * 3 + 1` | produkcję **A-1** (linia 662) oraz `BToGet` (linia 686) |
| D | `D^0.8 * 3 + 1` | produkcję **A-1** (linia 664), `BToGet` (linia 687), `CToGet` (linia 742) |
| E | `E^0.8 * 3 + 1` | produkcję **A-1** (linia 665), `DToGet` (linia 794) |
| F | `F^0.8 * 2 + 1` | `separatorsToGet` (linia 842) |

Przykłady przy walucie = 1: B daje ×1.6, C ×4, D ×4, E ×4, F ×3. Przy walucie = 10: B ×2.507, C ×12.94, D ×19.93. To nie są te same krzywe — wykładniki i współczynniki są różne.

**Uwaga terminologiczna:** UI mówi „multiplying A gain”, ale w kodzie mnożnik trafia do produkcji **A-1**, nie do wszystkich generatorów A. Dopiero kaskada A-1 → A sprawia, że cała warstwa A przyspiesza. Podobnie „B gain” i „C gain” to mnożniki formuły resetu (`BToGet`, `CToGet`), a nie produkcji generatorów B/C — z wyjątkiem osobnych milestone'ów, które mnożą produkcję generatorów.

### 7.2 Konkretne ulepszenia i milestone'y

Najważniejsze efekty między warstwami — głównie „wyższa → niższa”, ale też kilka „wstecznych” (A → B, B → C/D):

**B → A:**

- A-boostery (produkowane przez A-boosteratory kupowane za B; koszt A-boosteratora to `3 * 2^licznik` B) mnożą produkcję **wszystkich** generatorów A przez `ABoosters^0.5/10 + 1` (linia 653). To jeden z niewielu mnożników działających na całą warstwę A, a nie tylko na A-1.
- B upgrade #2 (50 B): poprawia mnożnik „po 20” dla A z 0.2 do 0.6.
- B upgrade #4 (2 000 B): `B-1s bought` mnożą produkcję A-boosteratorów (A-booster gain).
- B upgrade #5 (15 000 B): odblokowuje A upgrade #3 „Triple B gain”.
- B upgrade #6 (500 000 B): `B generators bought` mnożą odpowiadający generator A (`AGeneratorProduction[i] *= BGeneratorsBought[i] + 1`).
- B upgrade #7 (5 000 000 B): produkcja A-boosteratorów silniejsza (baza 11 → 21, dzielnik 10 → 20).
- B upgrade #8 (100 000 000 B): produkcja generatorów B ×100 — pośrednio przez B-1 → A-5.
- B-1 bezpośrednio produkuje A-5.

**C — efekty na A/B (oraz C):**

- C milestone 3 (5 C): ilość C mnoży produkcję generatorów B (`BGeneratorProduction[i] *= C`).
- C milestone 7 (30 C): A-boosteratory mnożą produkcję generatorów A (`*= ABoosterators + 1`).
- C milestone 8 (50 C): automatyczne kupowanie generatorów A (poza Ch-A1).
- C milestone 6 (20 C): automatyczne kupowanie ulepszeń A.
- C milestone 11 (10 000 C): produkcja A-4 mnożona przez efekt Ch-A4 (`1e30^(challengesBeaten[3]^1.2)`).
- C milestone 12 (30 000 C): mnożnik „po 20” dla B z 0.2 do 2.
- C milestone 13 (100 000 C): `C-4s bought` mnożą `CToGet`.
- C-1 bezpośrednio produkuje B-5.

**D — efekty na A/B/C (oraz D):**

- D milestone 2 (2 D): mnożnik „po 20” dla A ustawiony na 2 (nadpisuje B upgrade #2).
- D milestone 3 (4 D): zachowuje milestone'y C na reset D.
- D milestone 4 (7 D): zachowuje challenge'e A na reset D (na reset B/C i tak nie są zerowane).
- D milestone 6 (30 D): automatyczne kupowanie A-boosteratorów oraz B upgrade #9 (Triple C gain); kod `buyMaxABoosterators(2)` i `buyUpgrade(2,10)`, linie 729–732. UI mówi ogólnie „Automatically buy B upgrades”, ale w praktyce automatyzuje ten jeden skalowany upgrade.
- D milestone 7 (60 D): automatyczne kupowanie generatorów B.
- D milestone 9 (400 D): `D-1s bought` mnożą `CToGet`.
- D milestone 11 (2 000 D): `DToGet = DToGet^2`.
- D milestone 12 (20 000 D): generatory C mnożą odpowiadający generator B (`BGeneratorProduction[i] *= CGenerators[i] + 1`).
- D milestone 13 (50 000 D): odblokowuje i automatycznie kupuje B upgrade #10 (Triple D gain) — `buyUpgrade(2,12)`, linia 733.
- D milestone 14 (200 000 D): mnożnik „po 20” dla C z 0.2 do 2.
- D milestone 16 (75 000 000 D): ilość D-5 mnoży produkcję generatorów C.
- D-1 bezpośrednio produkuje C-5.

**A → B:**

- A upgrade #3 „Triple B gain” (odblokowywane przez B #5): `BToGet *= 3^level`. To jedyny bezpośredni „wsteczny” efekt ulepszenia A na B; sama ilość A i tak napędza `BToGet` przez formułę bazową.

**B → C/D:**

- B upgrade #9: `CToGet *= 3^level`.
- B upgrade #10: `DToGet *= 3^level`.

To pokazuje, że relacje nie są ściśle hierarchiczne: A wpływa na B, B wpływa na C i D, C wpływa na A i B, D wpływa na A, B i C. To sieć, nie drzewo.

### 7.3 Łańcuch generatorów jako mechanizm odbudowy

Najciekawszy mechanizm: **B-1 → A-5, C-1 → B-5, D-1 → C-5, E-1 → D-5, F-1 → E-1.**

Gdy resetujesz A (przy resecie B), A-1…A-5 znikają. Ale jeśli masz B-1, zaczyna ona produkować A-5, która produkuje A-4, itd. Dzięki temu B warstwa „odbudowuje” A od góry łańcucha, bez ręcznego kupowania A-1. Analogicznie C-1 odbudowuje B przez B-5, D-1 odbudowuje C przez C-5.

To ma dwie konsekwencje:

1. **Wyższa warstwa jest częściową automatyzacją niższej** — nie tylko mnożnikiem, ale źródłem produkcji w łańcuchu.
2. **Produkcja wyższej warstwy przechodzi przez mnożniki niższej** — np. B-1 produkuje A-5, a A-5 → A-4 → … → A-1 → A, więc mnożniki A-1 (B/C/D/E boost, A upgrade) wzmacniają cały wkład B-1. To sprzężenie zwrotne.

---

## 8. Czy model się powtarza?

### 8.1 A–D: powtarzalny szkielet

| Cecha | A | B | C | D |
|---|---|---|---|---|
| Typ | array item | array item | array item | array item |
| Generatory | 5 | 5 | 5 | 5 |
| Bazy kosztów | `[10,100,1000,1e5,1e7]` | `[10,100,1000,1e4,1e5]` | jak B | jak B |
| Reset z | — (baza) | A | B | C |
| Waluta resetu | A | B | C | D |
| Pasywny zysk | brak | 20%/s po B #3 (200 B) | 20%/s po 300 C | 20%/s po 100 D |
| Ulepszenia / milestone'y | 3 | 10 | 14 milestone'ów | 16 milestone'ów |
| Mnożnik „po 20” | 0.2 → 0.6 (B #2) → 2 (D 2) | 0.2 → 2 (C 30k) | 0.2 → 2 (D 200k) | zawsze 0.2 |
| Wpływ na inne warstwy | B gain (A #3) | A-1 production | A-1 + B gain | A-1 + B + C gain |

Czyli **B, C i D mają ten sam szkielet**: 5 generatorów, identyczne bazy kosztów, ta sama formuła resetu, ten sam typ progresji (progi, mnożniki, automatyzacja). A jest inne (droższe wysokie tiery, tylko 3 ulepszenia, brak resetu). D jest „najgrubsze” (16 milestone'ów), bo domyka pierwszą część gry i odblokowuje separatory.

### 8.2 E/F: model się zmienia

- **E** to „Array item E”; ma **jeden** generator E-1, który produkuje D-5 w tempie `100 * EGenerators` na sekundę (po 20 kupionych mnożnik `(bought - 19)^0.5`). Koszt E-1 to `10 * 1.2^bought` E. E zdobywa się nie resetem, tylko przez **total SP**: przycisk „Gain 1 E” wymaga `1.3^E` total SP i **nie wydaje SP** (`gainArray(1)`, linie 1489–1496). E mnoży A-1 i `DToGet` przez `E^0.8*3+1`.
- **F** to „Array item F”; ma **jeden** generator F-1, który produkuje E-1 w tempie `100 * FGenerators` na sekundę (po 20 kupionych mnożnik `(bought - 19)^0.5`). Koszt F-1 to `10 * 1.2^bought` F. F zdobywa się przez total SP: `1.4^F * 10000` i nie wydaje SP. F mnoży `separatorsToGet` przez `F^0.8*2+1`.
- **G/H** to tylko nagłówki „You have 0 G/H” — brak generatorów, przycisków i logiki.

To ważne: **model „5 generatorów + reset” kończy się na D**. E/F to już inny, prostszy schemat oparty na total SP, a G/H to placeholdery. Nie można mówić, że gra „powtarza ten sam model w nieskończoność”.

### 8.3 Endgame

Oficjalny changelog (`changelog.txt`, linie 14 i 23):

- v0.4.1: „Endgame: 1,000,000 total SP (Array Value ~{10, 10^6 [1, 2] 10})”.
- v0.4.0: „Endgame: 10 E (Array Value ~{10, 10 [12] 10})”.

Czyli zakres v0.4.2 to 1 000 000 total SP. To nie jest „nieskończona” gra; autor jasno określił endgame.

---

## 9. Rozbieżności, pułapki i rzeczy do sprawdzenia

To sekcja celowo krytyczna: UI i kod nie zawsze mówią to samo.

1. **A upgrade #3 przetrwa reset B, mimo etykiety „Reset all A content”.**  
   `prestige(1)` zeruje `AUpgradesBought[0]` i `[1]`, ale nie `[2]`. Dopiero `prestige(2)` zeruje `[2]`. Jeśli ufasz etykiecie, przeszacujesz stratę przy resecie B.

2. **B upgrade #10 ma rozjazd między widocznością a działaniem.**  
   Widoczność: `CMilestonesReached >= 13` (100 000 C) albo separator unlock (`script.js`, linia 482). Działanie: `DMilestonesReached >= 13` (50 000 D) albo separator unlock (linia 792). Jeśli nie masz jeszcze separatorów, możesz zobaczyć i kupić ulepszenie za 1e200 B, zanim jego efekt zacznie działać. UI milestone „50 000 D — Unlock a new B upgrade” sugeruje, że intencją był próg D, a nie C. To prawdopodobny bug, ale nie mam potwierdzenia autora.

3. **SP-Ch: opis efektu challenge'a zaniża rzeczywisty wpływ.**  
   UI boostu mówi „Boosting Ch-A1 and Ch-B1 effect by ^X” z `X = log10(SP + 1) * 2 + 1` (`script.js`, linia 597). Właściwe zastosowanie do produkcji A-1 i C-1 również używa `*2 + 1` (linie 663 i 769). Natomiast teksty efektów challenge'ów (`.challengeEffect` eq(0) i eq(4), linie 533 i 538) używają tylko `log10(SP + 1) + 1`. Czyli **display efektu challenge'a zaniża rzeczywisty wpływ**; to rozjazd prezentacji, nie samego działania. Wciąż warto go oznaczyć, bo pokazuje, że opisy nie nadążają za kodem.

4. **„Array value” nie jest wynikiem.**  
   `arrayValue` jest liczone tylko w `updateVisuals()` i nie uczestniczy w produkcji. Nie należy traktować `{A, B}` jako „punktów” ani jako mnożnika. To googologiczna ozdoba.

5. **Galaxy.click podaje starszą wersję.**  
   Strona galaxy ma „latest update v0.4.0” i datę 2023/05/13, podczas gdy oficjalna strona to v0.4.2. Nie używałem galaxy do ustaleń mechanicznych; tylko do oficjalnego opisu „loosely based on Bird's Array Notation”.

6. **Repo GitHub autora jest niedostępne.**  
   `https://github.com/DemoninCG/ArrayGame` zwraca 404 (sprawdzone przez GitHub API 2026-12-04). Autor ma publiczne repo m.in. `DodecaDragons`, ale nie `ArrayGame`. Być może repo zostało usunięte lub sprywatyzowane. Trzecie źródło (automator) linkuje do niego, ale to nie jest dowód mechaniki.

7. **Brak testu starych save'ów.**  
   Nie sprawdzałem, jak zachowują się save'y z v0.4.0/v0.4.1 przy imporcie do v0.4.2. Kod `loadGame()` kopiuje klucze i konwertuje stringi na `Decimal`, ale nie ma pełnej migracji schematu. To poza zakresem, ale warto oznaczyć jako niezweryfikowane.

8. **Separator upgrade #3 ma prawdopodobnie literówkę w UI.**  
   Tekst mówi „Keep 1 D and C milestones on separator reset”, ale kod (linie 1297–1303) zachowuje D i `DMilestonesReached`; nie zachowuje `CMilestonesReached`. To prawdopodobnie miało być „D milestones”, a nie „C milestones”. Kolejny przykład, że etykiety nie są w pełni wiarygodne.

---

## 10. Fakty potwierdzone / wnioski / niezweryfikowane

### 10.1 Fakty potwierdzone (kod lub oficjalny tekst)

- Gra to *Array Game* Demonina, wersja **v0.4.2**, ostatni changelog **15/05/23**; stopka gry i changelog są zgodne.
- Gra opiera notację i analizę na Bird's Array Notation (stopka gry); opis na galaxy.click nazywa ją „loosely based on Bird's Array Notation”. Wyświetlana wartość tablicy jest kosmetyczna i nie wpływa na produkcję.
- Warstwy A–D to **array items**; każda z A–D ma 5 generatorów. B/C/D mają identyczne bazy kosztów `[10,100,1000,10000,100000]` i eksponenty `[1.2,1.3,1.4,1.5,1.6]`; A ma inne bazy `[10,100,1000,100000,1e7]`.
- Reset B wymaga A ≥ 1e10, reset C — B ≥ 1e10, reset D — C ≥ 1e10, reset separatora — D ≥ 1e10.
- Formuła konwersji B/C/D (i separatorów): `floor((log10(X+1)/10)^2)`; próg następnego: `10^(10*sqrt(G+1))`.
- Reset jest kumulatywny: reset C resetuje A i B; reset D resetuje A, B i C; reset separatora resetuje A–D. Bieżąca warstwa zostaje.
- Pasywne zyski: B #3 za 200 B, C milestone 300 C, D milestone 100 D → 20% reset amount/s; separator upgrade #5 za 100 SP → 100%/s.
- Mnożniki: B `B^0.4*0.6+1` (A-1), C `C^0.6*3+1` (A-1 i B gain), D `D^0.8*3+1` (A-1, B gain, C gain), E `E^0.8*3+1` (A-1 i D gain), F `F^0.8*2+1` (separator/SP gain).
- Łańcuch generatorów: B-1 → A-5, C-1 → B-5, D-1 → C-5, E-1 → D-5, F-1 → E-1.
- B/C/D mają tę samą formułę resetu; E/F mają po 1 generatorze i są zdobywane za total SP; G/H to placeholdery. Endgame wg changelogu: 1 000 000 total SP.
- Oficjalne repo GitHub `DemoninCG/ArrayGame` jest niedostępne (404) na 2026-12-04.

### 10.2 Wnioski (interpretacja, nie fakt)

- Formuła log-kwadratowa tworzy bardzo „miękki” początek i coraz większy mur w miarę wzrostu; każdy kolejny punkt warstwy wymaga wykładniczo większej ilości niższej waluty.
- Pasywny zysk jest sprzężony z aktualnym reset amount, więc jest zależny od stanu niższej warstwy. To nie jest stały „income”; to race pomiędzy rozwojem niższej warstwy a tempem jej resetowania.
- Asymetryczne mnożniki i „wsteczne” ulepszenia (A → B, B → C/D) tworzą sieć zależności. To utrudnia proste modelowanie „jedna waluta rządzi wszystkimi” i sprawia, że kolejność ulepszeń ma znaczenie.
- Kumulatywny reset + retention milestone'y to mechanizm miękkiego postępu: gracz traci niższe warstwy, ale część ulepszeń/milestone'ów zostaje, więc powrót jest szybszy.
- Łańcuch generatorów (wyższy tier 1 → niższy tier 5) jest eleganckim sposobem na częściową automatyzację i odbudowę bez pełnego resetu; zmniejsza to koszt odbudowy niższej warstwy po resecie.
- Model „5 generatorów + reset” powtarza się dla B/C/D, ale nie dla A/E/F; gra nie powtarza tego samego schematu w nieskończoność.
- Rozjazdy UI/kod (A #3, B #10, SP-Ch) sugerują, że gra była rozwijana iteracyjnie i część tekstów nie została zaktualizowana. Do dyskusji produktowej lepiej opierać się na kodzie niż na etykietach.

### 10.3 Niezweryfikowane / otwarte

- **Intencja autora** co do rozjazdów: czy A #3 ma przetrwać reset B, czy B #10 ma być widoczne od 100k C, czy SP-Ch ma mieć mnożnik 2 również w opisie efektu challenge'a. Nie ma oficjalnego wyjaśnienia; repo zniknęło.
- **Zawartość usuniętego repo GitHub** i ewentualne notatki projektowe/README. Nie udało się ich odzyskać.
- **Czy build galaxy.click jest identyczny** z oficjalnym v0.4.2. Galaxy podaje v0.4.0; nie porównywałem plików.
- **Zachowanie starych save'ów** i migracje między v0.4.0/v0.4.1/v0.4.2. Nie testowałem.
- **Dokładna zgodność „array value” z Bird's Array Notation.** Opis gry mówi „loosely based”; nie weryfikowałem matematycznej poprawności, bo to nie mechanika.
- **Czy pasywny B działa w każdym challenge'u** — kod sugeruje, że tak (brak wyłączenia), ale nie testowałem w grze.
- **Czy „20% reset amount” jest liczone od aktualnego `BToGet` z uwzględnieniem wszystkich mnożników** — tak wynika z kolejności w `updateVariables()` (mnożniki są aplikowane przed pasywnym zyskiem), ale nie robiłem testu w przeglądarce.

---

## 11. Załącznik: kluczowe fragmenty kodu

### 11.1 Formuła B (A → B)

```js
// script.js, linie 678–692
if (game.array[0].gte(1e10)) {
  game.BToGet = game.array[0].add(1).log10().div(10).pow(2).floor()
} else {
  game.BToGet = new Decimal(0)
}
$("#nextB").html(format(new Decimal(10).pow(game.BToGet.add(1).pow(0.5).mul(10))))
if (game.BUpgradesBought[4].eq(1)) game.BToGet = game.BToGet.mul(new Decimal(3).pow(game.AUpgradesBought[2]))
if (game.unlocks >= 2) game.BToGet = game.BToGet.mul(game.array[2].pow(0.6).mul(3).add(1))
if (game.unlocks >= 3) game.BToGet = game.BToGet.mul(game.array[3].pow(0.8).mul(3).add(1))
if (game.CMilestonesReached >= 5 || game.separatorUnlocks >= 1) game.BToGet = game.BToGet.mul(game.BGenerators[4].add(1).pow(game.challengesBeaten[1] / 1.5))
if (game.DMilestonesReached >= 15 || game.separatorUnlocks >= 1) game.BToGet = game.BToGet.mul(new Decimal(1e50).pow(game.challengesBeaten[7]))
if (game.separatorUnlocks >= 1) game.BToGet = game.BToGet.pow(Decimal.min(game.separatorBoosts[0].add(1).log10().add(1), 3))
game.BToGet = game.BToGet.floor()
```

### 11.2 Reset B (fragment)

```js
// script.js, linie 1196–1212
function prestige(x) {
  if (x >= 1) {
    if (game.unlocks < 1) {
      game.unlocks = 1
      $(".tabButton").eq(1).css("display", "inline-block")
    }
    game.array[1] = game.array[1].add(game.BToGet)
    game.array[0] = new Decimal(10)
    game.AGenerators = [new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0)]
    game.AGeneratorsBought = [new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0)]
    game.AGeneratorCosts = [new Decimal(10), new Decimal(100), new Decimal(1000), new Decimal(100000), new Decimal(1e7)]
    game.AGeneratorProduction = [new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0), new Decimal(0)]
    game.AUpgradesBought[0] = new Decimal(0)
    game.AUpgradesBought[1] = new Decimal(0)
    game.AUpgradeCosts[0] = new Decimal(1e6)
    game.AUpgradeCosts[1] = new Decimal(1e8)
  }
  // ...
}
```

Zwróć uwagę, że `AUpgradesBought[2]` (A upgrade #3) nie jest zerowane w tym bloku.

### 11.3 Pasywny B

```js
// script.js, linie 695–697
if (game.unlocks >= 1) {
  if (game.array[1].lt(1)) game.array[1] = new Decimal(1)
  if (game.BUpgradesBought[2].eq(1)) game.array[1] = game.array[1].add(game.BToGet.div(5).div(timeDivider))
```

`BToGet.div(5)` = 20% na sekundę; `timeDivider` przelicza na tick.

### 11.4 Mnożniki A-1

```js
// script.js, linie 661–665
if (game.unlocks >= 1) game.AGeneratorProduction[0] = game.AGeneratorProduction[0].mul(game.array[1].pow(0.4).mul(0.6).add(1))
if (game.unlocks >= 2) game.AGeneratorProduction[0] = game.AGeneratorProduction[0].mul(game.array[2].pow(0.6).mul(3).add(1))
if (game.unlocks >= 2 || game.separatorUnlocks >= 1) game.AGeneratorProduction[0] = game.AGeneratorProduction[0].mul(new Decimal(100000).pow(game.challengesBeaten[0] ** 0.5).pow(game.separatorBoosts[2].add(1).log10().mul(2).add(1)))
if (game.unlocks >= 3) game.AGeneratorProduction[0] = game.AGeneratorProduction[0].mul(game.array[3].pow(0.8).mul(3).add(1))
if (game.separatorUnlocks >= 1) game.AGeneratorProduction[0] = game.AGeneratorProduction[0].mul(game.array[4].pow(0.8).mul(3).add(1))
```

Tu widać, że mnożniki B/C/D/E trafiają wyłącznie do `AGeneratorProduction[0]` (A-1), a nie do wszystkich generatorów A.

---

## 12. Jednozdaniowe podsumowanie

*Array Game* to gra o warstwach-walutach A–F, w której reset warstwy N poświęca wszystkie niższe warstwy na rzecz waluty N (a reset separatora — na rzecz separatorów i SP), konwersja jest log-kwadratowa i identyczna dla B/C/D, pasywne zyski to 20% aktualnego reset amount na sekundę (100% dla separatorów), a wyższe warstwy oddziałują na niższe poprzez asymetryczną sieć mnożników, milestone'ów automatyzacji i łańcuch generatorów (B-1 → A-5, C-1 → B-5, D-1 → C-5); model powtarza się dla B/C/D, ale nie jest identyczny i kończy się na D, z E/F jako innym schematem i G/H jako placeholderami.
