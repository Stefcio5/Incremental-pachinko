# Progresja plansz korzysta z powiązanych warstw

Prestige Boards tworzą łańcuch warstw z lokalną progresją: Layer Reset planszy N wytwarza zasób kul dla planszy N+1, a rozwój wyższych warstw ma przyspieszać niższe i docelowo odblokowywać pasywne zdobywanie zasobu bez dalszych ręcznych resetów. Model jest inspirowany powiązaniami warstw w Array Game i zastępuje kupowanie niezależnych plansz za 25k PP, wspólne poziomy wszystkich prestige upgrades oraz stałe Cross-Board Bonuses ×2.

Layer Reset kumulatywnie czyści Points, Total Points i Basic/Spawner upgrades na planszy N i niższych, z możliwością zastosowania Rebuild Retention, ale zachowuje Owned Balls, Stock, alokacje, trwałe inwestycje, piny, karty, skille i globalne odblokowania. Daje wyłącznie nagrodę docelową oraz PP. Obecnie reset istnieje tylko na Base Board, więc nie wpływa na Stock Board; Stock Board nie ma końca runu ani resetu w bieżącym zakresie.

## Considered Options

Poprzedni model traktował plansze jako niezależne runy kupowane za wspólną walutę PP i nagradzał wcześniejsze plansze stałymi mnożnikami ×2. Został porzucony, ponieważ nie tworzył powtarzalnej pętli, w której nowa warstwa systematycznie przyspiesza i automatyzuje poprzednią.
