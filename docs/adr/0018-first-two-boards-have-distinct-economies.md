# Pierwsze dwie plansze mają różne ekonomie

Base Board ze swobodnym spawnem nie używa Owned Balls ani Stock, a jego lokalne zakupy korzystają wyłącznie z Points i Prestige Points; globalne karty i Counter Skill Trees nadal na nim działają. Stock Board używa zwracanego Layer Ball Stock do spawnu, trwałych inwestycji i alokacji, a Points 2 kupuje wyłącznie Basic/Spawner upgrades. Stock Board nie ma obecnie Layer Reset, więc te poziomy pozostają zachowane do czasu zaprojektowania jego własnego resetu.

PP jest jednym globalnym portfelem z dwoma rodzajami sinków: lokalnymi inwestycjami Base Board oraz globalnymi udogodnieniami i automatyzacją. Lokalna metaprogresja korzysta z PP na Base Board i Stock na Stock Board, zgodnie z podziałem z ADR-0023.

Reset Base Board przyznaje `floor(sqrt(Total Points / 1e9)) × PP Multiplier` oraz `floor(sqrt(Total Points / 1e9) × Stock 2 Gain Multiplier)`, a pierwsza nagroda Stock ≥ 1 odblokowuje Stock Board bez dodatkowego zakupu. Pasywny Stock Gain wynosi 20% aktualnej nagrody resetowej na sekundę i używa ułamkowego akumulatora, który dodaje pełne kulki do Owned i Stock.

Bieżący projekt obejmuje wyłącznie te dwie plansze. Reset Stock Board, Stock 3 i kolejne warstwy będą projektowane później z własnymi unikatowymi mechanikami, bez zakładania że powtarzają Stock Board.
