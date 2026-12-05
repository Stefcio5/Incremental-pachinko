# Layer Ball Stock jest zasobem wielokrotnego użytku

Base Board ma swobodny spawn bez Owned Balls, ograniczony Active Ball Limit. Stock Board korzysta z Owned Balls = Layer Ball Stock + Active Ball Count + Allocated Balls: spawn przenosi kulkę ze Stock do Active, a każdy Ball Despawn zwraca ją do Stock bez pamięci Ball Tier. Zwiększenie dostępnego Stock bez innych zmian zwiększa Owned o tę samą liczbę; reset poprzedniej warstwy zwiększa Owned i Stock, a duplikacja oraz skille nie zwiększają Owned.

Ball Despawn jest jednym zdarzeniem domenowym: Counter zawsze przyznaje wypłatę i kończy kulkę, Ground lub wyjście poza planszą kończy ją bez wypłaty, Layer Reset kończy kulki bez wypłaty wyłącznie na resetowanej planszy i niższych, a Hard Reset kończy wszystkie kulki. Każdy przypadek zwraca Stock i zmniejsza Active Ball Count, bez dodatkowego timeoutu życia. Przy Stock = 0 cooldown spawnu jest zerowany i wstrzymany do zwrotu kulki, po którym rozpoczyna się pełny Spawn Interval.

Owned Balls zwiększają równoległość tylko do nasycenia tempa spawnu lub Active Ball Limit. Nasycenie jest zamierzonym punktem opanowania warstwy, a nadmiarowy Stock jest zużywany przez inwestycje i alokacje z ADR-0017 zamiast losowego znikania kul.
