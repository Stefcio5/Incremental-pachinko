# Global Counter EXP jest równy faktycznej wypłacie Points

Wszystkie trafienia zasilają jeden Global Counter EXP w relacji 1:1 z faktycznie przyznanymi Points, łącznie z Counter Multiplier, kartami, power-upami i Global Combo; wydawanie Points nie zmniejsza EXP. Wszystkie Counter Skill Trees korzystają z jednej puli Global Skill Points, gdzie Available = Earned − Spent, zamiast odrębnych walut EXP przypisanych kolorom pudełek. Absolutny próg Total Global Counter EXP dla kolejnego punktu wynosi `Base XP × Growth^Skill Points Earned`, a jedno zdarzenie może przekroczyć kilka progów.

Model zamienia kolorowe drzewka w specjalizacje efektów i milestone’ów zamiast farm własnych walut. Rozgałęzione odblokowania, lokalne loadouty i milestone’y ograniczają jednoczesne uruchamianie całej mocy, a Base Board jest świadomie akceptowaną główną farmą EXP. Wpływ Global Combo na tempo zdobywania skill points wymaga późniejszej walidacji; dopiero osobna decyzja może wyłączyć combo lub Temporary Modifiers z EXP.

## Considered Options

Wcześniejsza decyzja przypisywała EXP i skill points do osobnych pul kolorów. Została zastąpiona jedną globalną pulą, ponieważ centralny pojedynczy Green Counter i Positioning zwiększające rozpiętość spawnu mogłyby zmniejszać tempo zdobywania własnego EXP. Drzewka pozostają rozdzielone per kolor jako specjalizacje efektów, a nie jako osobne waluty ani osobne drzewka fizycznych instancji lub plansz.
