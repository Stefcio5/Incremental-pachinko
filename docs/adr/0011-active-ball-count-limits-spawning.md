# Spawn jest ograniczony liczbą aktywnych kul

Manual Spawning i Auto Spawn korzystają z obecnego modelu Active Ball Count / Active Ball Limit: spawn zwiększa licznik, każdy despawn lub reset go zmniejsza, a UI pokazuje `Balls: aktualna / maksymalna`. Nie ma osobnego, zużywalnego Ball Holdera przechowującego Ball Tiery ani dodatkowych kopii za kolory. Po osiągnięciu limitu gotowy Manual lub Auto Spawn czeka na zmniejszenie licznika i spawnowuje natychmiast; gdy oba tryby są gotowe na jedno zwolnione miejsce, pierwszeństwo ma Manual Spawning.

## Considered Options

Odrzucony został zużywalny ekwipunek kul zasilany przez Counter oraz model z osobnym ekwipunkiem i limitem aktywnych kul. Pierwotna treść Trello opisywała taki ekwipunek, ale obecny model licznika aktywnych kul zostaje zachowany.
