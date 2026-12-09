# Tematy na późniejsze sesje grillowania

Poniższe punkty są celowo odroczone. Nazwy i przykłady są kandydatami do dyskusji, nie zatwierdzonymi decyzjami.

## Lucky Ball — rozwój mechaniki

- Czy Lucky Roll powinien być rozwijany przez osobny upgrade, węzły Counter Skill Tree, oba systemy, czy wyłącznie przez Colorful Balls?
- Które elementy można rozwijać: szansa, mnożnik, dodatkowy efekt, czas lub sposób komunikowania szczęśliwego trafienia?
- Jak zachować odczucie bardzo rzadkiego i wyjątkowo dochodowego rolla po odblokowaniu kolejnych progresji?
- Jak Lucky Roll współdziała z kartami, Global Combo, duplikacją i późniejszymi Ball Tierami bez tworzenia dominującej ścieżki ekonomii?

## Nowe rodzaje kul i motywy tierów

- Motywy inspirowane RPG: Magic, Rare, Epic, Legendary, Mythic albo własna hierarchia nazw.
- Tematy kosmiczne, np. Galaxy Ball, oraz inne motywy wizualne i fabularne.
- Czy nowe kulki zmieniają wyłącznie mnożnik, czy mają własne reguły i efekty specjalne?
- Jak nowe tiery wpisują się w spawn, Lucky Roll, karty, duplikację i zakończoną na Red konwersję?
- Które efekty są ciekawe mechanicznie, a nie tylko kolejnymi mnożnikami?

## Efekty wizualne i shadery

- Wyrazista identyfikacja tierów: materiały, cząsteczki, smugi, pulsowanie i efekty kosmiczne.
- Potencjalne efekty w Shader Graph, w tym wyjątkowa prezencja Galaxy Ball i Lucky Roll.
- Czytelność przy wielu jednoczesnych kulkach oraz przy Active Ball Limit.
- Koszt overdraw, cząsteczek i shaderów na WebGL; efekty muszą respektować budżet wydajności i pooling.
- Dostępność: odróżnianie tierów również kształtem, wzorem lub efektem, nie wyłącznie kolorem.

## Counter Skill Tree — model drzewka

ADR-0007 i ADR-0021 ustalają ekonomię: Global Counter EXP równy 1:1 faktycznie przyznanym Points, jedna wspólna pula Global Skill Points, próg `Base XP × Growth^Skill Points Earned` i przetrwanie Layer Reset. Otwarty pozostaje model samego drzewka.

- Który Counter Skill Tree jest właścicielem węzłów systemu power-upów — **Power-Up Drop**, **Power-Up Duration**, **Power-Up Strength**, **Power-Up Stacking**: drzewko konkretnego koloru, osobne drzewko globalne, czy osobny system progresji?
- Czy węzły power-upów są wspólne dla wszystkich plansz, skoro drzewka są globalne, a power-upy działają w obrębie planszy?
- Kształt węzłów: liniowe ścieżki czy graf z zależnościami; ile poziomów na węzeł; czy kosztują Global Skill Points, czy rozliczają się progami EXP.
- Loadouty: ile węzłów może być aktywnych jednocześnie, czy można je przełączać między runami, czy istnieje respec i jaki ma koszt.
- Milestone'y: co odblokowują i jak ograniczają jednoczesną moc — ADR-0021 wskazuje je jako mechanizm równoważący.
- Green Respawn i Skill Range Bonus to jedyne opisane węzły; czy drzewka pozostałych kolorów dostają własne odpowiedniki i czy power-upy z nich korzystają.
- Rozjazd źródeł: `docs/plans/trello-board.md:91-95` mówi „exp dla tego pudełka" i „Exp = Ball multiplier", a ADR-0021 to cofnął na rzecz jednej globalnej puli 1:1 z Points. Ustalić, czy trello przepisać, czy oznaczyć jako historyczne.
