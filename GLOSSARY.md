# Incremental Pachinko

Wspólny język ekonomii, progresji i pętli spawnowania kul w Incremental Pachinko.

## Language

### Ekonomia i plansze

**Prestige**:
System progresji obejmujący **Layer Resets**, kolejne powiązane plansze i długoterminowe odblokowania; sama nazwa nie oznacza globalnego resetu wszystkich plansz.

**Layer Reset**:
Reset runu planszy N i wszystkich niższych, zachowujący Owned Balls, alokacje, trwałe inwestycje, piny, karty, skille i globalne odblokowania. Obecnie dostępny jest wyłącznie na **Base Board**, więc nie zmienia **Stock Board**, i daje PP oraz **Stock 2 Gain** bez nagród pośrednich.

**Prestige Points**:
Jeden globalny portfel waluty zdobywanej przez **Layer Reset**, używany zarówno na lokalne inwestycje **Base Board**, jak i globalne udogodnienia oraz automatyzację.

**Prestige Board**:
Plansza w łańcuchu **Prestige**, z lokalną progresją i unikatową mechaniką; wyższe warstwy przyspieszają i automatyzują niższe. Obecny zakres obejmuje wyłącznie **Base Board** i **Stock Board**.

**Base Board**:
Pierwsza plansza, ze swobodnym spawnem ograniczonym **Active Ball Limit**, bez Owned Balls i Layer Ball Stock. Jej lokalne zakupy korzystają wyłącznie z Points i **Prestige Points**, a globalne karty oraz skille działają na niej normalnie.

**Stock Board**:
Druga plansza, na której **Layer Ball Stock** zasila spawn oraz lokalne inwestycje i alokacje, a Points 2 kupuje Basic/Spawner upgrades. Nie ma obecnie **Layer Reset**, więc jej Basic/Spawner pozostają zachowane do czasu zaprojektowania własnego resetu.

**Layer Meta Currency**:
Waluta trwałych lokalnych inwestycji danej planszy: **Prestige Points** na **Base Board** lub **Layer Ball Stock** na **Stock Board**. PP pozostaje jednym globalnym portfelem, nie osobnym saldem Base Board.

**Points 2**:
Points zdobywane przez kulki na **Stock Board**, wydawane wyłącznie na lokalne Basic/Spawner upgrades; nie są tym samym zasobem co Stock 2.

**Points Multiplier**:
Lokalny meta-upgrade danej planszy mnożący Points zdobywane na tej planszy, kupowany za PP na Base Board lub Stock 2 na Stock Board; jest odrębny od Basic upgrades Ball Value i Counter Multipliers.

**Stock 2**:
Dostępna część **Layer Ball Stock** na **Stock Board**, będąca składnikiem Owned Balls; zwiększenie Stock 2 o N bez innych zmian zwiększa Owned Balls o N.

**Stock 2 Gain**:
Liczba kul przyznawana przez **Layer Reset** Base Board, równa `floor(sqrt(Total Points / 1e9) × Stock 2 Gain Multiplier)`; pierwsza nagroda ≥ 1 odblokowuje **Stock Board** bez dodatkowego zakupu.

**Stock 2 Gain Multiplier**:
Trwały lokalny upgrade **Stock Board** kupowany za Stock 2, zwiększający **Stock 2 Gain** z resetów Base Board, a więc także **Passive Stock Gain**.

**PP Multiplier**:
Globalny upgrade kupowany za **Prestige Points**, mnożący nagrodę `floor(sqrt(Total Points / 1e9)) × PP Multiplier` za **Layer Reset**.

**Passive Stock Gain**:
Pasywny zysk odblokowany jednorazowym upgradem za Stock 2, równy 20% aktualnego **Stock 2 Gain** na sekundę bez resetowania Base Board. Ułamkowy akumulator dodaje każdą pełną kulkę do Owned Balls i Stock 2, bez ułamkowych obiektów.

**AutoBuyer**:
Automatyzacja kupująca upgrade po sprawdzeniu, że gracz ma co najmniej wymaganą liczbę punktów, ale niezmniejszająca ich salda.

### Upgrady i modyfikatory

**Basic Upgrades**:
Lokalne upgrady Ball Value, **Active Ball Limit**, Counter Multipliers, **Colorful Balls**, **Spawn Range** i **Colorful Edge Bias**. Na Base Board kupuje się je za Points, a na Stock Board za Points 2.

**Spawner Upgrades**:
Lokalne upgrady tempa spawnu obejmujące **Spawn Interval** i przyszłe efekty spawnera; nie kupuje się ich za Stock.

**Starting Level**:
Konfiguracyjny poziom upgrade przed jego zakupionymi poziomami, a nie poziom osiągnięty na początku runu lub po **Rebuild Retention**.

**Permanent Modifier**:
Efekt bez własnego czasu wygaśnięcia; przetrwanie restartu lub **Layer Reset** jest osobną cechą jego źródła.
_Avoid_: Persistent Modifier

**Temporary Modifier**:
Efekt aktywny przez ograniczony czas, niezależnie od zasad zapisu jego źródła.

**Permanent Value**:
Wartość statystyki obejmująca jej bazę i **Permanent Modifiers**, bez **Temporary Modifiers**.

**Effective Value**:
Wartość statystyki używana do obliczeń, obejmująca **Permanent Value** oraz aktywne **Temporary Modifiers**.

### Kulki i spawnowanie

**Owned Balls**:
Wszystkie kulki posiadane wyłącznie przez **Stock Board**, równe **Layer Ball Stock + Active Ball Count + Allocated Balls**. Base Board nie używa Owned Balls.

**Layer Ball Stock**:
Generyczne kulki **Stock Board** dostępne do spawnu, bez pamięci **Ball Tier**; spawn zmienia Stock −1 i Active Ball Count +1, a każdy **Ball Despawn** zwraca Stock +1 i zmniejsza Active Ball Count.

**Ball Despawn**:
Pojedyncze zdarzenie końca życia kulki, rozstrzygające wypłatę, zwrot Stock i zmniejszenie Active Ball Count. Counter zawsze daje wypłatę, Ground i wyjście poza planszą nie dają jej, **Layer Reset** kończy kulki bez wypłaty wyłącznie na resetowanej planszy i niższych, a Hard Reset kończy wszystkie kulki; nie ma dodatkowego timeoutu życia.

**Ball Investment**:
Trwałe wydanie dostępnej **Layer Ball Stock** na lokalny meta-upgrade **Stock Board**, zmniejszające Stock i Owned Balls bez zmiany Active Ball Count.

**Allocated Balls**:
Kulki trwale przeniesione z **Layer Ball Stock** do **Base Protocols** lub automatyzacji; nie mogą być spawnowane, ale pozostają częścią Owned Balls i wykonują przypisaną pracę.

**Base Protocol**:
Trwała ścieżka alokacji Stock 2, automatyzująca lub zmieniająca zasady gry na Base Board bez bezpośredniego generowania Points. Pierwszą ścieżką jest **Rebuild Protocol**, a Overclock i Auto-Prestige są późniejszymi odblokowaniami.

**Rebuild Protocol**:
**Base Protocol** z osobnymi alokacjami Basic Rebuild i Spawner Rebuild, zwiększającymi **Rebuild Retention** o stały procent za kulkę, maksymalnie do 100%.

**Rebuild Retention**:
Dwie niezależne wartości: Basic Retention i Spawner Retention, rozwijane przez odpowiadające im alokacje. Każdy upgrade zachowuje `floor((Current Level − Starting Level) × Retention swojej kategorii)` poziomów ponad **Starting Level**, bez wykonywania zakupów, pobierania waluty lub uruchamiania AutoBuyera.

**Active Ball Count**:
Liczba kul aktualnie obecnych na planszy, pokazywana jako `Balls: aktualna / maksymalna`; rośnie przy spawnie, a maleje przy każdym **Ball Despawn** lub **Layer Reset** właściciela planszy. Na Stock Board są to Owned Balls przeniesione ze Stock.
_Avoid_: Ball Holder, Ball Holder Capacity, zużywalny ekwipunek kul

**Active Ball Limit**:
Twardy limit wszystkich aktywnych kul na planszy, niezależny od ich źródła; bazowo wynosi 2 na **Base Board**, a każda **Prestige Board** ma własną wartość bazową; lokalny Basic upgrade dodaje +1 za poziom, maksymalnie do technicznego limitu 1000. Poziomy podlegają **Layer Reset** właściciela planszy z możliwością zachowania przez **Rebuild Retention**.
_Avoid_: Ball limit, maxPoolSize

**Layer Spawn Cooldown**:
Cooldown spawnu **Stock Board** rozpoczynający się wyłącznie przy **Layer Ball Stock** ≥ 1; spawn ostatniej kulki zeruje go i wstrzymuje do zwrotu jakiejś kulki, po którym rozpoczyna się pełny **Spawn Interval**.

**Manual Spawning**:
Podstawowy sposób spawnowania przez gracza: trzymanie wejścia powtarza spawn według **Spawn Interval**, a nowe kliknięcia ładują **Spawn Boost** bez natychmiastowego spawnu. Przy limicie aktywnych kul czeka gotowy i spawnowuje natychmiast po **Ball Despawn**.

**Spawn Boost**:
Ograniczona premia ładowana wyłącznie nowymi kliknięciami, także przy pełnym **Active Ball Limit**, i opadająca bez klikania; skraca **Spawn Interval** Manual Spawning i Auto Spawn.

**Spawn Interval**:
Wspólna bazowa statystyka tempa Manual Spawning i Auto Spawn na planszy; każdy tryb ma niezależny timer.

**Auto Spawn**:
Automatyczny spawn odblokowywany jednorazowym globalnym upgradem za **Prestige Points**, przetrwający **Layer Reset** i działający równolegle z Manual Spawning. Przy limicie aktywnych kul czeka gotowy i spawnowuje natychmiast po **Ball Despawn**.

**Spawn Priority**:
Zasada przyznająca **Manual Spawning** pierwszeństwo przed **Auto Spawn**, gdy oba tryby są gotowe, a pod limit zwolniło się tylko jedno miejsce.

### Ball Tiery i pozycja spawnu

**Ball Tier**:
Rodzaj kulki określający jej tożsamość i bazowy mnożnik wartości.

**Colorful Balls**:
Basic upgrade zwiększający konfigurowane szanse kolorowych Ball Tierów o ich indywidualne przyrosty; White otrzymuje pozostałe prawdopodobieństwo.

**Tier Spawn Chance**:
Rzeczywiste prawdopodobieństwo wylosowania danego **Ball Tier**, niezależne od kolejności konfiguracji; White otrzymuje resztę do 100%. Gdy kolorowe szanse przekraczają łącznie 100%, są proporcjonalnie skalowane do 100%, a White spada do 0%.

**Lucky Ball**:
Bardzo rzadki i wysoko dochodowy **Ball Tier** zastępujący Gold Ball, o początkowym mnożniku ×777, dostępny wyłącznie przez **Lucky Roll** przy spawnie. Nie może być wynikiem **Ball Conversion**.
_Avoid_: Gold Ball

**Lucky Roll**:
Bardzo rzadki wynik losowania spawnu, którego rezultatem jest **Lucky Ball** zamiast zwykłego Ball Tier; jego szansa rośnie przez **Colorful Balls**, a dodatkowe upgrady lub powiązania ze skill tree są tematem późniejszej sesji grillowania.

**Spawn Range**:
Dopuszczalny obszar losowania pozycji spawnu kulki.

**Current Spawn Range**:
Aktualna **Effective Value** Spawn Range przed jednorazowym **Skill Range Bonus**.

**Maximum Spawn Range**:
Twardy limit konfiguracji ograniczający `Current Spawn Range + Skill Range Bonus` przy **Green Respawn**, niezależny od bieżącego poziomu upgradu Spawn Range.

**Colorful Edge Bias**:
Rozkład spawnu kul nie-White wybierający stronę z szansą 50/50 i pozycję równomiernie między wewnętrznym progiem a skrajem **Current Spawn Range**, bez powiększania zakresu; White korzysta z pełnego, symetrycznego zakresu.
_Avoid_: Increased colorful ball spawn range

**Colorful Edge Bias Strength**:
Parametr `p ∈ [0,1]` rozwijanego Basic upgradu, wyznaczający wewnętrzny próg `p × Current Spawn Range`; p=0 daje pełny zakres, a p=1 skraj planszy.

### Stock Board: wieża i sloty

**Tulip**:
Element fizyczny **Stock Board** przy bocznej ścianie; trafienie nim otwiera **Gate** po swojej stronie natychmiast i wydłuża jej okno otwarcia. Nie punktuje i nie kończy kulki.

**Gate**:
Wejście do **Spiral Gutter** otwierane cyklicznym rytmem oraz natychmiast przez **Tulip**; zamknięta zawraca kulę na skos dachu, więc wejście w spiralę jest rzadkie i zależne od timingu.

**Spiral Gutter**:
Rynna o przekroju U prowadząca kulę spiralnie do **Pass-Through Slot**; jedyna droga do slotów. Kula nie wypada z rynny w normalnym locie, a przejazd trwa kilka sekund.

**Pass-Through Slot**:
Element **Stock Board**, w którym kula otrzymuje efekt i leci dalej; nie jest **Counterem**, nie kończy kulki i sam nie wypłaca Points.

**Gold Ball State**:
Tymczasowy stan kulki nadany przez slot złoty, mnożący jej wartość do końca spadania; nie zmienia **Ball Tier** i nigdy nie tworzy **Lucky Ball**.

**Jackpot Counter**:
**Counter** na **Stock Board** wypłacający jednorazowy duży burst Points 2; nie ma własnego **Counter Skill Tree**.

**Track Gap**:
Przerwa w torze **Stock Board**, którą szybka kula przeskakuje, a wolna wpada; nie kończy kulki, tylko kieruje ją na słabszą trasę.

**Mill**:
Wirująca przeszkoda kinematyczna **Stock Board**, nadająca kulce prędkość poziomą; nie punktuje, nie kończy kulki i stoi zawsze nad **Track Gap**, nigdy na podejściu do niej.

### Piny, combo i efekty kolizji

**Obstacle**:
Pin na planszy, z którym zderzenie kulki może uruchamiać combo, duplikację lub konwersję; **Counter** ani inna kulka nie są Obstacle.

**Obstacle Combo Unlock**:
Trwałe odblokowanie dowolnego fizycznego pinu na konkretnej **Prestige Board**, kupowane za jej **Layer Meta Currency** według kosztu zależnego od liczby już odblokowanych pinów. Dopiero pierwsze odblokowanie udostępnia **Global Combo**, a wszystkie odblokowania przetrwają **Layer Reset**.

**Global Combo**:
Wspólny stan combo danej **Prestige Board**, aktywowany i zwiększany wyłącznie przez zderzenia kul z pinami objętymi **Obstacle Combo Unlock**, także ponowne z tym samym pinem. Wszystkie wypłaty podczas jego trwania korzystają z premii bez resetowania przy pojedynczym Counterze.

**Combo Count**:
Liczba zderzeń z ulepszonymi pinami podczas aktualnego **Global Combo**, obejmująca zderzenie rozpoczynające, ograniczona przez **Combo Count Limit** i resetowana przy wygaśnięciu.

**Combo Count Limit**:
Maksymalna wartość **Combo Count**, złożona z konfigurowanej wartości bazowej do balansu i ograniczonego maksymalnym poziomem upgradu za **Layer Meta Currency**. Po osiągnięciu limitu kolejne zderzenia wyłącznie odnawiają **Combo Timer**.

**Combo Multiplier**:
Osobny, ograniczony stałym maksymalnym poziomem upgrade za **Layer Meta Currency**, o wartości `M = 2 + poziom`; każda wypłata podczas **Global Combo** jest mnożona przez `M^Combo Count`. Nie zwiększa Combo Count Limit, a jedynym upgradem tego limitu jest upgrade **Combo Count Limit**.

**Combo Timer**:
Czas **Global Combo** odnawiany przy zderzeniu z ulepszonym pinem do `W(n) = max(Wmin, 5 / (1 + α × (n - 1)))`, gdzie n to **Combo Count**. Brak kolejnego zderzenia do wygaśnięcia resetuje combo, a timer jest stanem runtime zatrzymywanym razem z symulacją.

**Duplication Chance**:
Niezależna szansa **Ball Duplication**, rozwijana osobnym upgradem za **Layer Meta Currency** od 0% na poziomie 0, addytywnie za poziom i ograniczona do 100%.

**Conversion Chance**:
Niezależna szansa **Ball Conversion**, rozwijana osobnym upgradem za **Layer Meta Currency** od 0% na poziomie 0, addytywnie za poziom i ograniczona do 100%.

**Ball Duplication**:
Efekt nowej kolizji z **Obstacle**, tworzący najwyżej jedną dodatkową, pełnoprawną kulkę tego samego **Ball Tier**. Na Stock Board wymaga Stock ≥ 1 i zużywa dostępną kulkę bez zwiększania Owned Balls; przy Stock = 0 lub pełnym Active Ball Limit duplikat nie powstaje i nie jest kolejkowany.

**Ball Conversion**:
Efekt nowej kolizji z **Obstacle**, zmieniający istniejącą kulkę na następny **Ball Tier**: White → Green → Blue → Orange → Red. Nie tworzy nowej kulki, może wystąpić wielokrotnie podczas lotu, ale Red nie konwertuje się dalej, a **Lucky Ball** nigdy nie jest wynikiem konwersji.

**Pin Collision Effect Order**:
Deterministyczna kolejność efektów nowej kolizji: combo, **Ball Duplication** z tieru sprzed konwersji, następnie **Ball Conversion** oryginału. Duplikacja i konwersja mają osobne losowania, każde najwyżej raz na nowe wejście w kontakt, i mogą obie wystąpić podczas tej samej kolizji.

### Counter Skill Trees i karty

**Counter**:
Pudełko punktujące, w którym każda kulka otrzymuje wypłatę i ulega **Ball Despawn**; jest też źródłem podstawowego dropu **Collectible Card**.

**Global Counter EXP**:
Jedna globalna pula EXP równa 1:1 faktycznie przyznanym Points, łącznie z Counter Multiplier, kartami, power-upami i **Global Combo**; wydawanie Points nie zmniejsza EXP. Nie jest przypisywana do koloru trafionego **Countera**.

**Counter Skill Tree**:
Globalne dla wszystkich plansz drzewko specjalizacji danego koloru **Countera**, korzystające ze wspólnych **Global Skill Points** i przetrwające restart oraz **Layer Reset**. Rozgałęzione odblokowania, lokalne loadouty i milestone’y zastępują farmienie osobnej waluty dla każdego koloru.
_Avoid_: Per-instance skill tree, per-board skill tree

**Global Skill Points**:
Wspólna pula punktów dla wszystkich **Counter Skill Trees**, gdzie Available = Earned − Spent we wszystkich drzewkach. Absolutny próg Total Global Counter EXP dla kolejnego punktu wynosi `Base XP × Growth^Skill Points Earned`, a jedno zdarzenie może przekroczyć kilka progów.

**Green Respawn**:
Bazowy skill globalnego Green Counter Skill Tree z ograniczonym poziomem i addytywną szansą do 100%, który po trafieniu Green **Countera** natychmiast spawnowuje normalnie wylosowany Ball Tier poza Spawn Interval. Osiągnięcie poziomu L kosztuje L **Global Skill Points** za ten poziom, czyli łącznie `L(L+1)/2`; na Base Board spawn jest swobodny, a na Stock Board zużywa Stock bez zwiększania Owned Balls.

**Skill Range Bonus**:
Jednorazowy bonus **Green Respawn** ograniczający pozycję do `min(Current Spawn Range + bonus, Maximum Spawn Range)`; nie zmienia trwałej statystyki i korzysta ze zwykłych reguł pozycji oraz Colorful Edge Bias.

**Collectible Card**:
Odkrywalna karta w jednej globalnej kolekcji wszystkich plansz, powiązana z jednym **Ball Tier**, której efekt, poziom i kopie przetrwają restart oraz **Layer Reset**. Jej efekt jest **Permanent Modifier** i działa na wszystkich planszach.

**Card Effect**:
Mnożnik wartości powiązanego **Ball Tier** wynoszący `1,01^(Card Level + 1)`, stosowany przed mnożnikiem **Countera** i niezmieniający pozostałych tierów; poziom 0 daje ×1,01.

**Card Discovery**:
Pierwsza kopia odkrywa nazwę, efekt i metodę zdobycia **Collectible Card** oraz daje poziom 0; przed odkryciem widoczne jest wyłącznie `???`, a kolejne kopie trafiają do magazynu konwersji.

**Card Drop**:
Jedno niezależne losowanie karty powiązanej z **Ball Tier** przy trafieniu tej kulki do **Countera**, z bazową szansą per karta i bez systemu pity w podstawowym zakresie.

**Card Level**:
Nieograniczony górnie poziom **Collectible Card** podnoszony ręcznie przez zużycie `3^N` dodatkowych kopii dla poziomu docelowego N; pierwsza kopia odkrywa kartę na poziomie 0 z bazowym efektem.

### Power-Upy

**Power-Up**:
Efekt czasowy nakładany na statystykę przez **Temporary Modifier** i wygasający po upływie **Power-Up Duration**; system odblokowywany w środku progresji, niezależny od **Basic Upgrades**, **Spawner Upgrades**, **PP Multiplier** i **Base Protocol**.
_Avoid_: Buff, bonus czasowy, skill tree upgrade

**Power-Up Pickup**:
Obiekt na planszy zbierany przez kulkę, który aktywuje **Power-Up**; znika po zebraniu albo po upływie czasu życia, a liczba jednocześnie istniejących obiektów jest ograniczona przez **Power-Up Pickup Limit**.

**Power-Up Drop**:
Jedno losowanie przy **Ball Despawn**, rozstrzygające czy na planszy pojawi się **Power-Up Pickup**; szansa jest osobną statystyką i nie zależy od **Spawn Interval**.
_Avoid_: Power-up spawn rate, spawn chance (sugerują tempo w czasie)

**Power-Up Pickup Limit**:
Maksymalna liczba jednocześnie istniejących **Power-Up Pickup** na planszy; bezpiecznik tempa, niezależny od **Power-Up Drop**.

**Power-Up Duration**:
Czas aktywności **Power-Up**; ponowne zebranie aktywnego power-upu domyślnie odświeża go do pełnej wartości, a wydłużanie kolejnymi zebraniami jest osobnym odblokowaniem z własnym limitem.

**Power-Up Strength**:
Wartość efektu **Power-Up** wynikająca z konfiguracji i **Permanent Modifiers**; zwiększanie siły przy ponownym zebraniu jest osobnym odblokowaniem (**Power-Up Stacking**) z własnym limitem.

**Power-Up Stacking**:
Reguła, w której ponowne zebranie aktywnego **Power-Up** zwiększa jego **Power-Up Strength** do limitu zamiast tylko odświeżać **Power-Up Duration**; bez odblokowania obowiązuje wyłącznie odświeżanie.
