# RogueLikeDSP – PlanBudowlany RogueLike (dawniej LifeLike)

> **Stan repozytorium:** to publiczne repo zostaje zamrożone na serii **0.23** jako demo open source
> i przykład wspólnej logiki C++/C#. Jest tu wersja GBA, strona z grą w przeglądarce i **wersja Godot
> zamrożona na v0.23.2**. Dalszy rozwój Godota (aplikacja mobilna) idzie w prywatnym repozytorium
> organizacji. Publiczne repo dostaje już tylko poprawki balansu i rażących błędów (wydania 0.23.x).

Roguelike o budowie domu: przechodzisz 10 etapów budowy w 3 aktach (Fundamenty → … → Wykończenie i odbiór; po
8. wygranej przed nimi Akt 0 „Papierologia” – pozwolenie i przyłącza, boss Decyzja odmowna), a
przeciwnikami są problemy budowy – każdy etap ma własne, z zachowaniami (Woda gruntowa się dzieli, Przeciekająca papa
strzela z dystansu, Pęknięty pustak wybucha, Poprawki na odbiorze wracają…) – i bossowie aktów (Zepsuta Betoniarka,
Nawałnica, Nieprzekraczalny Termin). Każdy akt ma swoją mechanikę: błoto, porywy wiatru, pył. Menu gry to smartfon bohatera z aplikacją [PlanBudowlany](https://planbudowlany.online).
Za ukończone etapy zbierasz Respekt na stałe ulepszenia, a każda wygrana odblokowuje nagrodę za odbiór (nowe zawody,
narzędzia, sprzęt, Akt 0). Przy pierwszym uruchomieniu Kierownik Marek oprowadza po menu (samouczek w dymkach).
Broń ma rozpiskę obrażeń jak w Baldur's Gate 3: cios od-do, kryt i wpływ statystyk, Szkoleń, Respektu i sprzętu
(wybór zawodu, telefon > Sprzęt, porównanie przy zmianie, karta problemu). Po każdym etapie wybierasz 1 z 3 premii
(rzadkość, znaczniki i synergie jak w Hadesie), część problemów to elity ze złotą ramką i cechą, a stany się łączą:
mokry + prąd = porażenie, pył + iskra = wybuch, zamróz + uderzenie = pęknięcie. Na placu czekają SMS-y z wyborem (ryzyko
albo zysk: pożyczona betoniarka, tańszy dostawca, nadgodziny), narzędzie ulepszasz w Hurtowni do „Kielnia+3” z cechą,
a za pękniętą ścianą albo drzwiami bywa ukryty magazyn ze skrzynią – klucz ma jeden z problemów. Po każdej budowie
podsumowanie mówi, co Cię zatrzymało, pokazuje oś czasu etapów i najbliższy cel; co tydzień czeka wyzwanie tygodnia
z własnymi zasadami (np. „Tylko Glazurnik, bez kawy”, „Mokry tydzień”) i osobnym wynikiem, a z kolejnymi budowami
odkrywasz historię w SMS-ach od Anny, Marka i sąsiadów, a Osiedle rośnie (ławka, latarnia, plac zabaw…).
Postęp ma wiele celów: Szkolenia z poziomami tworzą drzewko z wyborem węzłów (Fach, BHP, Logistyka), każda budowa podnosi
poziom inspektora (nagroda co poziom) i mistrzostwo zawodu, Katalog zbiera kolekcje (problemy aktów, karty bossów, album
Osiedla), a codziennie czekają 3 zadania dnia i 2 tygodnia, a seria dni z budową dnia daje pamiątkę, kask i tytuł.
Po wygranych otwiera się mapa kariery: kolejne budynki z własnymi etapami, wyglądem i bossem – Domek letniskowy z drewna
(krótki), Bliźniak (to, co zostawisz w lewej połowie, przejdzie przez wspólną ścianę na prawą), Dom z poddaszem (silniejszy
wiatr) i Kamienica do remontu (grzyb, stare instalacje, Pęknięty strop); pierwsza wygrana każdego daje Respekt, tytuł i kask.
Bronie (v0.23): 45 broni – domyślna każdego zawodu, 25 do znalezienia i z Hurtowni, 8 artefaktów. Każda ma typ ciosu
(obuch ogłusza, cięcie częściej trafia krytycznie, kłucie przebija OBR) kontra materiał i żywioł problemu, wzór pól,
rzadkość (Zwykła, Solidna, Markowa, Mistrzowska – widać ją w rękach bohatera), losowe profity i **Patent** – własny ruch
z odnowieniem (GBA: L+A). Pas monterski z kaburą nosi drugą broń do szybkiej zamiany (GBA: L+B), artefakty z mechaniką
„co N-ty cios” (np. Młot Gromowładny) trafiają do Gabloty, a legendarny Nóż majstra seniora daje sekretne zlecenie.
Filtry ekranu (v0.21.53): tryby dla daltonistów – Protanopia, Deuteranopia, Tritanopia i Wysoki kontrast – działają od
pierwszego uruchomienia (czerwone pola ciosu w paski, litery rzadkości), a postępem odblokowujesz Noir, Retro LCD, Neon
nocy i Kwas.
Gra jest po polsku i po angielsku (v0.21.53, *English*: the Unmissable Deadline, the Broken Concrete Mixer, Red Tape…):
GBA pyta o język przy pierwszym uruchomieniu (zmiana: telefon profilu > Zespół > SELECT), Godot bierze go z języka
systemu (zmiana: Ustawienia > Język / Language). Teksty: polskie w `GBA/data/game.json`, angielskie w `GBA/data/lang/en.json`.
Sterowanie w oknach jest wszędzie takie samo: A / „Wybierz” (zawsze po prawej) zatwierdza, B / „Wróć” (po lewej)
wraca, strzałka albo pierwsze dotknięcie tylko zaznacza, a świeżo otwarte okno przez chwilę ignoruje przyciski.

Projekt zaczął się w 2017 roku jako LifeLike (Unity, konkurs DSP2017), a w 2026 wrócił w dwóch nowych wersjach.

## Projekty w repozytorium

| Folder | Co to jest | Stan |
|---|---|---|
| [`GBA/`](GBA/README.md) | PlanBudowlany RogueLike na konsole GBA i emulatory (Butano, C++20) | grywalne, wydania ROM co wersję |
| [`GODOT/`](GODOT/README.md) | ta sama gra w Godot 4.8 + C#: logika 1:1 z GBA, bogatsza oprawa, telefon jako interfejs, wersja mobilna (iOS/Android) | w rozwoju |

Wspólne dane gry (zawody, przedmioty, wrogowie, etapy, odznaki, teksty) są w jednym pliku
[`GBA/data/game.json`](GBA/data/game.json) – GBA generuje z niego nagłówek C++, Godot czyta go bezpośrednio.

## Pobierz i zagraj

- **GBA:** ROM-y z changelogiem w [Releases](https://github.com/aluspl/RogueLikeDSP/releases) (np. mGBA, Miyoo;
  na Miyoo po wgraniu nowego ROM-u: lista gier → Y → Refresh). Zmiany: [`GBA/CHANGELOG.md`](GBA/CHANGELOG.md).
- **Godot (desktop):** `godot-mono --path GODOT/godot` (wymaga Godot 4.8 .NET i .NET SDK).
- **Godot (iPhone):** `GODOT/tools/ios_deploy.sh` – buduje, podpisuje i instaluje na podłączonym iPhonie
  (szczegóły w [`GODOT/README.md`](GODOT/README.md)).

## Budowanie i testy

| Co | Komenda |
|---|---|
| Dane GBA (walidacja fontu) | `python3 GBA/tools/gen_data.py --check` |
| ROM GBA | Docker `devkitpro/devkitarm:20241104`, patrz [`GBA/README.md`](GBA/README.md) |
| Testy rdzenia GBA (PC, boty balansu) | `GBA/tests/` |
| Test w emulatorze (zrzuty ekranu) | `GBA/tools/playtest/run.sh skrypt.txt katalog --fresh` |
| Testy rdzenia C# (w tym test złoty C++ ↔ C#) | `dotnet test GODOT/LifeLike.sln` |
| Test dymny Godota | `godot-mono --headless --path GODOT/godot -- --smoke` |
| Zrzuty ekranów Godota | `godot-mono --path GODOT/godot -- --screenshot out.png --scene title` |

CI (GitHub Actions): `gba-build` (ROM) i `core-tests` (testy C# + build projektu Godot).

## Zasady projektu

- Przeciwnicy to problemy budowy – nigdy zawody, ludzie ani urzędnicy.
- Bez znaków towarowych konsol w brandingu.
- Logika gry jest wspólna: zmiana w `GBA/include/core.h` / `meta.h` → ta sama zmiana w `GODOT/src/LifeLike.Core`
  i odświeżony test złoty.
- Wydania: wersja `v0.21.N` w `game.json`, sekcja w `GBA/CHANGELOG.md`, GitHub Release z ROM-em.

Plan dalszych prac: [`TODO.md`](TODO.md).

---

## Historia: LifeLike (Unity 2017)

Opis projektu na [Szymon Motyka](http://szymonmotyka.pl) i [DSP2017](http://szymonmotyka.pl/tag/dsp).
Kontakt: [Facebook](https://facebook.com/szymonmotykapl), twitter @AlusPL.

Pliki projektu Unity (Assets/, ProjectSettings/…) i wersje WebGL zostały usunięte z repozytorium w 2026 r.;
ostatni stan jest w historii gita (np. commit sprzed `GBA/` i `GODOT/` na branchu master).

Sterowanie (Unity): Tab – przełączanie przeciwników, F – światło, Spacja – atak, I – okno postaci, O – ekwipunek.
