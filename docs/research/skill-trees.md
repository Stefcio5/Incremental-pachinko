# Counter Skill Trees w Incremental-pachinko

Stan na 10 grudnia 2026 r. Proponuję zacząć od zielonego drzewka. Pierwszy zakup ma dać efekt widoczny na planszy, a pierwszy wybór pokazać koszt specjalizacji. Gracz z dwoma wolnymi punktami może kupić drugi poziom Green Respawn albo zachować punkty na inny kolor. Do przetestowania rozgałęzienia potrzebny będzie jeszcze drugi użyteczny kierunek rozwoju. Dotychczas opisano Green Respawn i jego Skill Range Bonus. [Słownik projektu](../../GLOSSARY.md#counter-skill-trees-i-karty) · [Otwarte pytania projektowe](../plans/future-grilling-topics.md)

## Jakie wybory dają drzewka w innych grach

| Gra | Co robi gracz | Wniosek dla pachinko |
|---|---|---|
| Path of Exile | Wydaje punkty na połączone umiejętności. Większe ikony Notable pokazują specjalizację grupy, a Keystone potrafi zmienić regułę gry kosztem innej korzyści. [Opis twórców](https://www.pathofexile.com/passive-skill-tree) | Pokaż cel gałęzi przed pierwszym zakupem. Gracz powinien móc rozpoznać, czy gałąź zmienia szansę na kolejną kulkę, czy miejsce jej pojawienia się. |
| Antimatter Dimensions | Time Studies oferują m.in. ścieżki Active, Passive i Idle. Kod sprawdza poprzedniki i osobno ograniczenia łączenia ścieżek. Wybrane późniejsze odblokowania pozwalają ominąć część ograniczeń. [Kod Time Studies](https://raw.githubusercontent.com/IvarK/AntimatterDimensionsSourceCode/master/src/core/time-studies/normal-time-study.js) | Specjalizacja może wynikać ze sposobu gry. Jeśli dwie gałęzie mają się wykluczać, pokaż tę regułę przed zakupem. Sam rozwidlony łącznik równie dobrze może oznaczać, że oba zakupy są dozwolone. |
| World of Warcraft: Dragonflight | Gracz zapisuje zestawy talentów i przełącza je poza określonymi aktywnościami. Cofnięcie talentu może usunąć zależne wybory. [Przewodnik Blizzarda z premiery systemu](https://worldofwarcraft.blizzard.com/en-us/news/23865972/let-your-new-talents-shine-in-dragonflight) | Rozdziel zakup poziomu, aktywację zakupionego efektu i zwrot wydanych punktów. Przed zwrotem pokaż zależne węzły oraz łączną liczbę odzyskanych punktów. |

## Ekonomia ustalona w projekcie

- Jedno trafienie przyznaje tyle Global Counter EXP, ile faktycznie wypłacił Counter po zastosowaniu mnożników. Wydanie Points nie odbiera EXP. Wszystkie kolory korzystają ze wspólnej puli. Drzewko koloru, EXP i umiejętności przeżywają restart oraz Layer Reset. Starszy opis z Trello przypisywał EXP pudełku. Aktualną regułę definiuje ADR-0021. [ADR-0021](../adr/0021-global-counter-exp-uses-awarded-points.md) · [ADR-0007](../adr/0007-meta-progression-survives-prestige.md) · [Trello](../plans/trello-board.md)
- Próg następnego punktu to absolutna wartość `Base XP × Growth^Earned`. Przykładowo przy bazie 100, wzroście 2 i 90 EXP wypłata 320 podnosi sumę do 410. Gracz przekracza progi 100, 200 i 400, zdobywa trzy punkty i ma następny próg przy 800. Zakup Green Respawn na poziomy 1 i 2 kosztuje razem trzy punkty. Po zakupie `Earned = 3`, `Spent = 3`, `Available = 0`, a próg pozostaje przy 800. Parametry przykładu służą wyłącznie ilustracji. [ADR-0021](../adr/0021-global-counter-exp-uses-awarded-points.md) · [Green Respawn](../../GLOSSARY.md#counter-skill-trees-i-karty)
- Green Respawn daje ograniczoną do 100% szansę na natychmiastowy spawn po trafieniu Green Countera. Skill Range Bonus dotyczy miejsca tego spawnu i respektuje Maximum Spawn Range. Na Base Board nie potrzeba Stock, natomiast na Stock Board dodatkowy spawn zużywa Stock i zachowuje Owned Balls. Burst Counter nie ma własnego drzewka. [Słownik projektu](../../GLOSSARY.md) · [Ekonomie plansz](../adr/0018-first-two-boards-have-distinct-economies.md)

## Proponowany przebieg interakcji

1. Po przekroczeniu progu nagłówek zakładki pokazuje liczbę dostępnych punktów. Po otwarciu widnieją tam też całkowity EXP i kolejny próg. Przy zmianie koloru liczby pozostają wspólne.
2. Gracz wybiera węzeł, także zablokowany. Panel pokazuje nazwę, efekt obecny i po zakupie, koszt kolejnego poziomu oraz dokładny warunek blokady. Dla próby zakupu drugiego poziomu Green Respawn przy jednym punkcie komunikat brzmi „Potrzebujesz jeszcze 1 punktu”. Samo obejrzenie węzła jest bezpłatne.
3. Przycisk „Kup poziom” rozlicza zakup i odświeża saldo oraz dostępność następców. Po osiągnięciu limitu panel pokazuje „Maksymalny poziom”. Jeśli projekt przyjmie loadouty, osobna akcja „Aktywuj” pokazuje, który efekt zajmie slot. Stan aktywacji musi być widoczny także po powrocie do zakładki.
4. W małej zakładce wystarczą pionowe poziomy drzewa i przewijanie. Węzły wymagają etykiety, obrysu zaznaczenia i dostępu do szczegółów po kliknięciu lub wyborze klawiaturą. Kolor ułatwia rozpoznanie specjalizacji, a ikona oraz nazwa pozwalają ją rozpoznać również bez rozróżniania barw.

## Integracja z istniejącym kodem

**Wypłata i zakup.** Obecnie `Counter.OnTriggerEnter` oblicza `finalValue` i przekazuje go do `DataController.AddPoints`. Ta druga metoda obsługuje również testowe dodawanie punktów. Proponuję jedno wywołanie rozliczające trafienie z tą samą kwotą dla portfela i EXP. Dzięki temu zakup, debugowe zasilenie i wczytanie salda nie naliczają EXP. Reguła zakupu powinna sprawdzić w jednym miejscu wymaganych poprzedników, limit poziomu i wspólne saldo, a następnie zapisać nowy poziom i wydatek w jednej operacji. Ten sam wynik walidacji może dostarczyć tekst blokady dla UI. [Counter](../../Assets/Scripts/Game/Upgrade%20Receivers/Counter.cs) · [DataController](../../Assets/Scripts/Core/DataController.cs)

**Dane drzewa i zapis.** Proponuję definicje węzłów ze stałym ID, kolorem Countera, poprzednikami, kosztem kolejnego poziomu i opisem efektu. Współrzędne widoku można zmieniać bez wpływu na zapis. Przed użyciem definicji należy wykryć powtórzone ID, brak poprzednika i cykl. W stanie gracza potrzebne są łączny EXP, zdobyte punkty, poziomy według ID i rozliczone wydatki. Zapamiętanie rzeczywiście wydanych punktów pozwoli zmienić przyszłe ceny bez przeliczania historycznych zakupów. Aktywne wybory wymagają osobnego zapisu po ustaleniu zakresu loadoutu. W repozytorium istnieje przykładowy moduł z poziomami i saldem, a repozytorium zapisu rejestruje obecnie moduły Core i Upgrade. Przy wdrożeniu należy zarejestrować właściwy moduł i otworzyć starszy zapis bez sekcji drzewa z zerowym postępem tej funkcji. [SkillTreeSaveModule](../../Assets/Scripts/Data/Save%20System/SkillTreeSaveModule.cs) · [PlayerPrefsDataRepository](../../Assets/Scripts/Data/Save%20System/PlayerPrefsDataRepository.cs)

**Ekran w UI Toolkit.** Projekt używa Unity 6000.6.12f1. Proponuję jeden ekran runtime z UXML dla salda, wyboru koloru i szczegółów zakupu. USS określa wygląd węzłów dostępnych, zaznaczonych, zablokowanych i ukończonych. Kontroler przekazuje ID klikniętego węzła do modelu zakupów. Wariant A potrzebuje wspólnego kontenera węzłów i połączeń w obrębie ScrollView. Warstwa pod przyciskami może rysować krawędzie przez generateVisualContent i Painter2D, z pickingMode ustawionym na Ignore. Po zmianie geometrii trzeba przeliczyć środki przycisków i odświeżyć linie. Dla B wystarczą sekcje z wierszami przycisków. C dodatkowo wymaga wyliczenia brakujących przodków bez podwójnego liczenia wspólnego korzenia. [Wersja projektu](../../ProjectSettings/ProjectVersion.txt) · [Unity 6.6, Generate 2D visual content](https://docs.unity3d.com/6000.6/Documentation/Manual/UIE-generate-2d-visual-content.html)

**Przejście z uGUI.** Przycisk w obecnym HUD otwiera ekran drzewa, zapamiętuje element wywołujący i przekazuje fokus do pierwszego węzła. Przy zamknięciu przywraca fokus przyciskowi. Oba interfejsy powinny korzystać z jednego EventSystem z modułem wejścia zgodnym z konfiguracją sceny. Ustalić kolejność panelu względem Canvas i sprawdzić, czy zakup lub zamknięcie nie wywołuje jednocześnie spawnu kulki pod wskaźnikiem. W Play Mode sprawdzić mysz, Tab, zatwierdzenie i powrót, także po zmianie rozdzielczości. [TabsManager](../../Assets/Scripts/UI/TabsManager.cs) · [Unity 6.6, Runtime UI event system and input handling](https://docs.unity3d.com/6000.6/Documentation/Manual/UIE-Runtime-Event-System.html)

**Podłączenie efektów.** Ranga Power-Up Stacking może ustawiać odblokowanie odczytywane przez PowerUpController. Kontroler już obsługuje odświeżanie i limit stacków, więc przy wdrożeniu trzeba też ustawić limit większy od jednego. Premia do istniejącego Ball Value powinna wpływać na wartość statystyki przy zachowaniu poziomu kupionego w sklepie. Ułatwia to późniejszą zmianę loadoutu lub zwrot punktów. [PowerUpController](../../Assets/Scripts/Game/Power%20Ups/PowerUpController.cs) · [ADR-0005](../adr/0005-separate-permanent-and-effective-stat-values.md) · [ADR-0025](../adr/0025-power-up-drop-rolls-on-ball-despawn.md)

## Co sprawdzić w trzech prototypach

W każdym widoku gracz zaczyna z 8 SP. Pierwsza ranga Green Respawn i pierwsze odblokowanie stackowania na niebieskiej ścieżce mieszczą się razem w tej puli. Zakup trzech rang Green Respawn pochłania już 6 SP. Przełączniki A/B/C zachowują zakupy, więc można ocenić koszt wyboru w każdym układzie. [Otwórz prototyp](../plans/skill-tree-prototype.html)

| Wariant | Zadanie dla gracza | Co obserwować |
|---|---|---|
| A · Mapa pinów | Wskaż obie odnogi potrzebne do stackowania przed wydaniem punktów. | Czy krawędzie wystarczą do rozpoznania zależności? Przy większym drzewie część ścieżki może wypaść poza ekran. |
| B · Katalog ulepszeń | Mając 2 SP, porównaj drugi poziom Green Respawn z zakupem w Blue Counter. | Czy koszt i efekt są czytelne bez przełączania koloru? Przy wielu połączeniach trzeba częściej zaglądać do szczegółów. |
| C · Droga do celu | Wybierz Power-Up Stacking, oszacuj brakujące SP i kup ścieżkę. | Czy gracz rozumie łączny koszt i nadal zauważa opcjonalne rangi? |

Na pierwszy playtest proponuję A. Kształt planszy pasuje do pachinko, a obie odnogi i ich wspólny cel mieszczą się na ekranie. Jeżeli gracze poprawnie wskażą zależności, lecz pomylą cenę samego odblokowania z kosztem dotarcia do niego, warto dołączyć do panelu szczegółów wyliczenie z C.

## Decyzje do podjęcia i próba pierwszej wersji

| Decyzja | Co rozstrzygnie wybór |
|---|---|
| Zależności i milestone’y | Rozrysować Green Respawn oraz dwie konkurujące inwestycje. Określić osobno wymagany poziom rodzica, warunek „jeden z” lub „wszystkie” i nagrodę za milestone. Jeśli każdy gracz zawsze kupuje w tej samej kolejności, obecny układ daje sekwencję ulepszeń. |
| Zakres loadoutu i zwrot | Ustalić, czy wybór aktywnych efektów należy do koloru, planszy czy runu, ile jest slotów i kiedy wolno zmieniać wybór. Porównać koszt decyzji dla gracza, który wydał ostatnie punkty w sąsiednim drzewku. Wybrać regułę ponownej alokacji przed utrwaleniem pierwszych zakupów. |
| Power-upy i Lucky Roll | Wskazać właściciela każdego efektu i planszę, na której działa. Wzrost szansy na pojawienie się przedmiotu, czasu trwania i siły mają różne momenty zastosowania. Przynależność do koloru oraz wpływ na trwające efekty wymagają osobnej decyzji. |
| Tempo i sprzężenie z EXP | Zmierzyć czas do pierwszego wyboru i kolejnego zakupu z Global Combo i bez niego. Sprawdzić, czy Green Respawn przez kolejne trafienia przyspiesza zdobywanie punktów na tyle, że staje się obowiązkowym pierwszym wyborem. |

Próba odbiorowa powinna objąć jedną dużą wypłatę przekraczającą kilka progów, zakup w jednym kolorze zmniejszający saldo drugiego, dwukrotne kliknięcie przy środkach na jeden zakup, restart i Layer Reset, wczytanie starszego zapisu oraz działanie Green Respawn przy pustym Stock. Te przypadki sprawdzają, czy obietnica na ekranie odpowiada temu, co gracz widzi na planszy i po wznowieniu gry. [ADR-0021](../adr/0021-global-counter-exp-uses-awarded-points.md) · [ADR-0007](../adr/0007-meta-progression-survives-prestige.md) · [Tematy do dalszych ustaleń](../plans/future-grilling-topics.md)

