# Stock Board alokuje kulki do Base Protocols

Allocated Balls ze Stock Board nie generują bezpośrednio Points Base Board; zasilają trwałe Base Protocols, które automatyzują lub zmieniają zasady gry na niższej planszy. Pierwszą ścieżką jest Rebuild Protocol, zachowujący Basic/Spawner upgrades po Layer Reset zamiast odkupywać je, dzięki czemu kolejny zysk Stock 2 osiąga się szybciej bez abstrakcyjnego „DPS”.

Osobne alokacje Basic Rebuild i Spawner Rebuild zwiększają **dwie niezależne wartości Retention**, każdą o stały procent za kulkę i maksymalnie do 100%. Basic obejmuje Ball Value, Active Ball Limit (obecny Max Ball Amount), Counter Multipliers, Colorful Balls, Spawn Range i Colorful Edge Bias, a Spawner obejmuje Spawn Interval i przyszłe upgrady spawnera. Dla każdego upgradu `floor((Current Level − Starting Level) × Retention kategorii)` oznacza zachowane zakupione poziomy, gdzie Starting Level jest konfiguracyjnym poziomem przed zakupami. Retention nie wykonuje zakupów, nie pobiera waluty i nie uruchamia AutoBuyera.

Overclock i Auto-Prestige mogą później rozbudować tę automatyzację, ale wymagają osobnych decyzji i nie wchodzą jeszcze w zakres.
