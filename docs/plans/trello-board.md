# Trello — Incremental pachinko (znormalizowany eksport)

- **Źródło:** eksport tablicy Trello z 2025-06-18 (surowy plik JSON usunięty; to migawka historyczna)
- **Ostatnia aktywność tablicy w eksporcie:** 2025-06-18
- **Karty:** 14 (1 „Currently working on”, 1 „To Do”, 4 „Done”, 8 „Planning”)
- **Etykiety:** brak nazw (tylko kolory), więc nie niosą informacji.

> Ten plik jest wiernym odtworzeniem kart. Sekcja „Analiza” na końcu jest **moją interpretacją** i służy jako materiał do grillowania — nie jako ustalona decyzja.

> **Uwaga (2026-12-09):** eksport jest starszy niż ADR-0021, który zastąpił per-kolorowe pule EXP jedną globalną pulą 1:1 z Points. Karty poniżej są zapisem myślenia z 2025-06-18, nie aktualnym planem; źródłem prawdy są `docs/adr/` i `GLOSSARY.md`.

---

## Currently working on (1)

### Upgrades

Box upgrades (x1, x5, x25, x500)

- Increased multi x2 (Cost 10 * lvl * tier^2)
- -

Ball upgrades:

- Ball multi (x1, x1,1, x1,2...)
- More balls on screen (1, 2, 3...)
- -

Spawner upgrades:

- Increased Random spawn range (-1, 1), (-1.5, 1.5)...
- Auto spawn balls (10s base) x0.9
- -

**Checklisty:**

- Box upgrades
  - [x] Increased multiplier
- Ball upgrades
  - [x] Ball multi (x1, x2, x3...)
  - [ ] More balls on screen (1, 2, 3...)
- Spawner upgrades
  - [x] Increased Random spawn range (-1, 1), (-1.5, 1.5)...
  - [x] Auto spawn balls (10s base) x0.9

---

## To Do (1)

### Add ball limit

_(brak opisu)_

---

## Done (4)

- **Points gained UI indicator**
- **Add BigDouble class**
- **Fix decimal numbers**
- **Add number formatting**

---

## Planning (8)

### Prestige

Prestige system

Prestige upgrades:

- Points multi?
- Obstacle combo (Spend prestige points to choose an obstacle to make it able to start combo, eventually you can make all obstacles able to do combo)
- Combo multiplier (x2, x3...)
- Chance to duplicate ball on collision
- Chance to convert ball to a better ball on collision (x10 current ball multiplier). Gray ball, Green ball, Blue ball etc.
- Upgrade automation
- Prestige point gained multiplier

///////////////////////////////////////

New prestige layer will have new pachinko board (eg. 25k prestige points) and player will be able to get prestige points from this board

Each board will have different layout

### Lucky ball

Chance to spawn lucky ball (x777 multiplier)

### Counter box skill tree

Gdy piłka wpada do pudełka dodawany jest exp dla tego pudełka.

Exp = Ball multiplier

Po uzyskaniu odpowiedniej ilości dodawany jest skill point

- Ulepszenie 1: Gdy piłka wpada do zielonego pudełka istnieje szansa, że nowa piłka od razu się zespawni wraz ze zwiększonym spawn range'em (np. +1 spawn range, mniejsza szansa, że znowu wpadnie do tego samego pudełka). Ograniczenie do max spawn range.

### Manual ball spawning

When spawner spawns a ball and it hits counter, it despawns and goes to "Ball holder". Default Ball holder capacity is 5 (can be increased with an upgrade).

Player can then manually spawn a ball using balls stored in ball holder.

Possible additions:

- Colorful balls grant more balls that are added to ball holder (green +2, blue +3 etc.)

### BigDouble Variable

Dodanie do BigDouble variable enuma/SO enuma Type (Permanent, temporary)

Final value może zwracać wartość z permanentnymi ulepszeniami (wyświetlane w UI) lub oboma (zwracana wartość do obliczeń)

### UPGRADE — Increased colorful ball spawn range

Losowanie spawn position, np (-20, 20). Zamiast tego 2 losowania:

MIN(-20, -x), MAX(x, 20)

gdzie x to moc ulepszenia

### Rozwiązanie Auto spawna

Zamiana AutoSpawna na ręczne trzymanie spacji i spawnowanie kulek co x sekund.

Szybkie klikanie spacji ładuje boosta, który skraca bazowy spawn rate, np. z 10 sekund - 5 sekund.

Ulepszenie skraca spawn rate o 10% / level.

Ulepszenie (za punkty? prestige?), automatycznie spawnuje kulki co spawn rate

### Collectible cards

Karty do kolekcjonowania, które dają pasywny efekt (np. white ball card x1.01 do wartości kulki, green ball card etc.)

Zdobywane przy różnych aktywnościach (np. mała szansa gdy kulka wpada do pojemnika)

Karty można zdobywać wielokrotnie i można zwiększać ich poziom poprzez konwersję (1 poziom - 3 karty, 2 poziom 9 kart etc.)

Początkowo są znaki zapytania ???, po zdobyciu karty pokazuje się całe info o karcie i metodzie jej zdobycia

---

## Analiza (agent — do weryfikacji w grillu)

### Co wynika z kodu, a czego nie ma w kartach

Eksport jest **starszy niż kod** (ostatnia aktywność tablicy: 2025-06-18). W repo część rzeczy już działa:

- **Prestige jest zaimplementowany** (`DataController.PrestigeGame`, `GameHeaderUI`, `UpgradeType.Prestige`) — karta „Prestige” w „Planning” opisuje więc raczej **rozbudowę** prestiżu, nie dodanie go od zera.
- **BigDouble i formatowanie liczb** są zrobione (`BigDouble`, `BigDoubleSO`, `Notate()`); karta „BigDouble Variable” dotyczy czegoś węższego: rozdzielenia wartości **permanent vs temporary**.
- **Cap na liczbę kul** istnieje (`MaxBallAmount`, `maxPoolSize`), więc „Add ball limit” trzeba doprecyzować: limit kul w ogóle, czy limit **holderów** z karty „Manual ball spawning”?
- **SkillTree** istnieje tylko jako przykładowy `SkillTreeSaveModule` (niezarejestrowany).
- **Brak**: ball holdera, lucky balla, collectible cards — te karty są rzeczywiście nowe.

### Klastry funkcji

| Klaster | Karty | Rola |
|---|---|---|
| **Fundament ekonomii** | BigDouble Variable, Add ball limit | Wspólny mianownik dla prestiżu, kart i skill tree |
| **Pętla spawnu** | Manual ball spawning, Rozwiązanie Auto spawna, UPGRADE colorful spawn range, (Upgrades: more balls on screen) | Wszystkie dotykają `Spawner`/`Ball` — muszą być projektowane razem |
| **Rozbudowa progresji** | Prestige (rozbudowa), Lucky ball, Counter box skill tree, Collectible cards | Nowe źródła mnożników i nowe waluty/poziomy |
| **Porządki** | Add ball limit, znane sharp edge'y z `memory-bank/activeContext.md` | Mogą blokować powyższe |

### Prawdopodobne zależności (do potwierdzenia)

```
BigDouble Variable (permanent/temporary)
   ├── Prestige: nowe prestige upgrade'y
   ├── Collectible cards: pasywne mnożniki
   └── Counter box skill tree: bonusy per box

Manual ball spawning ── Rozwiązanie Auto spawna   (wspólny model spawnu)
        └── Add ball limit / holder capacity

Counter box skill tree ── Prestige (obstacle combo, combo multiplier)
```

### Wniosek dla sposobu implementacji

`/implement-spec` ma sens, ale **nie jako pełna równoległość**. Feature'y dotykają tych samych plików (`BigDoubleSO`, `StatModifier`, `Spawner`, `UpgradeManager`, save schema) i prefabów/scen. Bezpieczniej:

1. **Fala 0 (serializowana):** fundament — BigDouble Variable + decyzja o save schema + ball limit/holder.
2. **Fala 1 (może równolegle):** feature'y czysto kod + SO, każdy na osobnym wycinku.
3. **Fala 2 (serializowana):** wiring w scenach/prefabach — robiony ręcznie albo przez jednego agenta na raz.

### Pytania, które grill powinien rozstrzygnąć najpierw

1. Czy „Prestige” to rozbudowa istniejącego systemu, czy nowa warstwa (nowa plansza)?
2. Co dokładnie znaczy „Add ball limit” wobec istniejącego `MaxBallAmount`?
3. Czy manual spawning **zastępuje** auto-spawn, czy jest alternatywnym trybem?
4. Czy collectible cards i skill tree to osobne systemy progresji, czy warianty jednego „modifier source”?
5. Czy nowe mnożniki są permanentne, temporary, czy oba — i co pokazuje UI?
6. Ile z tego ma być w WebGL buildzie od razu, a ile jest „później”?
