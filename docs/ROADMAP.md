# Roadmapa i pomysły – Plan Budowlany: Roguelike

Stan na 2026-12-24. Jedno miejsce na to, co zrobione, co następne i jakie są pomysły. Szczegóły, historia i numery
(#N) są w [`TODO.md`](../TODO.md), zmiany w wersjach w [`GBA/CHANGELOG.md`](../GBA/CHANGELOG.md).

Legenda: ✅ zrobione · 🔄 w toku · ⬜ do zrobienia · 💡 pomysł bez decyzji

## 1. Gdzie jesteśmy

| Wersja | Zawartość | Stan |
|---|---|---|
| 0.21 | Drzewko Szkoleń, mapa kariery, poziom inspektora, mistrzostwo zawodów, PL/EN, filtry i tryby dla daltonistów | ✅ wydana |
| 0.22 | UX telefonu, rozmowa z Markiem między budowami, wybór zawodu, nowy widok drzewka | ✅ wydana (0.22.1) |
| 0.23.0 | 45 broni, typy ciosów, rzadkość, Patent, pas z kaburą, artefakty i Gablota, Kawka | ✅ wydana 2026-11-08 |
| 0.23.1 | Mniej kawy, drzwi magazynu z kłódką, nowe pęknięcie ściany | ✅ wydana w 0.23.2 |
| **0.23.2** | Plecak, Skup i PSZOK, pauza i ekran Postać, czytelna czcionka na telefonie | ✅ GBA i strona wydane 2026-12-21; aplikacja mobilna w testach |
| 0.24 / 0.3 | Pierwsza wersja w repo organizacji | ⬜ planowana |

Publiczne repo (decyzja 2026-12-24): GBA, strona z grą i **Godot zamrożony na v0.23.2** jako demo open source.
Dalszy rozwój Godota tylko w prywatnym repo organizacji.

**Podział repozytoriów:** publiczne repo jest zamrożone na serii 0.23 i dostaje tylko poprawki balansu i rażących błędów
(plecak był wyjątkiem). Nowe funkcje powstają w repo organizacji. Godot ma priorytet, GBA dostaje minimum.

## 2. Do domknięcia: v0.23.2

- ✅ Krój czytelnej czcionki: Atkinson Hyperlegible Next.
- ✅ Przegląd ekranów w pionie z nową czcionką (poprawione odstępy w Usterkach).
- ✅ Decyzja (2026-12-21): Glazurnik tylko z bronią domyślną, etap 5 – 20,6% porażek jest w porządku, limit testu 22%.
  Geodeta, etap 6: limit 15%.
- ✅ CHANGELOG: czcionkę, zakładkę Zespół i „Recycle” zamiast „Scrap”.
- ✅ Build testowy iOS w TestFlight.
- ✅ Build testowy Android w Google Play (testy wewnętrzne, 230203).
- ⬜ Gra na telefonie, potem sklepy.
- ✅ Przewodnik PDF: plecak, pauza, ekran Postać.
- ✅ Pełny zestaw testów, GitHub Release i Drive (2026-12-21).

## 3. Następna wersja: 0.24 / 0.3 (repo organizacji)

### Rozgrywka – uzgodnione z uwag po graniu
| Zadanie | Opis |
|---|---|
| ⬜ Karta broni z atakami | Przy podniesieniu: Cios i Patent z wzorem pól, obrażeniami, zasięgiem i odnowieniem. Trzy wybory są już w 0.23.2 |
| ⬜ Porównanie broni | Stara i nowa obok siebie, różnice +/− |
| ⬜ Boss areny | Schody w miejscu śmierci bossa, mapa zostaje otwarta do zwiedzania |
| ⬜ Synergie broni | Łańcuchy efektów (mokre + prąd, zaprawa + młot), lista w pomocy, ogłoszenie „Synergia!”, kombinacje ręka + kabura |

### Technika
- ⬜ Xcode Cloud do TestFlight: `./dev.sh` eksportuje projekt Xcode z Godota na osobną gałąź, Xcode Cloud z niej buduje,
  podpisuje i wysyła (decyzja 2026-12-24: eksport lokalny, bo Xcode Cloud nie ma Godota, a pobieranie go za każdym
  razem zjada limit ~25 h/mies.). Workflow w App Store Connect zakłada właściciel. Android dalej `./dev.sh deploy android play`.

### Platformy: Game Center i Google Play Games (decyzja 2026-12-24)
- ⬜ Osiągnięcia: pierwszy dom, wygrana każdym zawodem, Trudny, sekret Zaplecza, odznaki z gry.
- ⬜ Rankingi: najlepszy wynik, najszybsza budowa, ranking codziennej budowy (wszyscy grają ten sam seed).
- ⬜ Wtyczki Godot 4 (iOS Game Center, Android Play Games Services) wołane z C#; na desktopie i w GBA nic nie robią.
- ⬜ Konsole: Game Center i osiągnięcia w App Store Connect; Play Games Services w Play Console (projekt Google Cloud,
  OAuth); aktualizacja formularza bezpieczeństwa danych i polityki prywatności.
- Bez zapisu w chmurze: ten przejmie konto PlanBudowlany (sekcja 6).
- ⬜ Wspólne źródło danych gry dla GBA i Godota po podziale repozytoriów (dziś `GBA/data/game.json`).

## 4. Pomysły na zawartość

### 💡 „Dom Kevina” (pomysł właściciela, 2026-12-21)
**Pomysł:** budowa w śnieżnym motywie. Na każdym poziomie biega mały szczyl, który z ukrycia pomaga pokonać wrogów
jako sojusznik.

**Propozycja do rozpisania (nieuzgodniona):**
- **Forma:** kontrakt na mapie kariery, jak Domek letniskowy czy Kamienica, z własnymi etapami, wyglądem i bossem.
  Ewentualnie dostępny też sezonowo w grudniu.
- **Śnieg:** zaspy spowalniają, lód powoduje poślizg, ślady na śniegu. Problemy zimowe: zamarznięta rura, sople,
  oblodzone rusztowanie, awaria ogrzewania.
- **Mały pomocnik:** chowa się poza zasięgiem i co kilka tur robi psikusa: rozsypane gwoździe, wiadro farby na lince,
  śliska podłoga, śnieżka. Problem dostaje obrażenia, traci turę albo się potyka.
- **Zasady:** nie da się go trafić ani zablokować nim przejścia (jak Kawka). Ruch i losowość na osobnym strumieniu, żeby
  zwykłe budowy zostały bez zmian. Bot musi go uwzględniać w pomiarze, cel kontraktu to 25–40%.
- **Nagroda:** odznaka, tytuł i czapka z pomponem zamiast kasku.

**Do decyzji:**
- Nazwa: „Dom Kevina” jako robocza czy docelowa? Kojarzy się ze znanym filmem, a zasada projektu to brak cudzych marek,
  więc własna postać, imię i psikusy, bez scen i tytułu z filmu.
- Kontrakt na stałe czy wydarzenie sezonowe?
- Czy pomocnik pomaga sam, czy gracz może go zawołać?

### Pozostałe
| # | Pomysł | Stan |
|---|---|---|
| 79 | „Zaplecze”: sekretne drzwi do labiryntu jednakowych żółtawych pokoi, nagroda za wyjście | ⬜ |
| 80 | Humor: własne postacie, np. sąsiad z działki w SMS-ach | ⬜ |
| 81 | Nowe zawody | ⬜ |
| 82 | Nowi bossowie (problemy budowy, nie ludzie) | ⬜ |
| 83 | Przegląd 12 mocy zawodów pod system broni | ⬜ |
| 18 | Nowe jednorazowe: apteczka, energetyk, taśma, plan awaryjny; potem start z przedmiotem | ⬜ |
| 73 | Trudność wg gracza: człowiek wygrywa łatwiej niż bot, podpowiedź „Spróbuj Trudnego” | ⬜ |
| 72 | Ekran „Co dalej” po wygranej: brakuje zakupu Respektu i zadań dnia | 🔄 |
| – | Więcej kontraktów i odblokowań, jednorazowy przecinak do pękniętych ścian | 💡 |
| – | „Wezwij pomoc” z telefonu | 💡 |
| – | Zadania etapu jako cele poboczne | ⬜ |

## 5. Grafika, dźwięk, telefon

| # | Pomysł | Stan |
|---|---|---|
| 12 | Ulewa na etapie Dach: deszcz, kałuże, poślizg | ⬜ |
| 64 | Tryb izometryczny (najpierw prototyp jednego aktu) | 💡 |
| 63 | Osobne kafle do widoku 3/4 zamiast ściśniętych | ⬜ |
| – | Mapy tematyczne etapów: szalunki, okna, krokwie, piwnica, światło z góry na dachu | ⬜ |
| – | Animacje ataku i trafień | ⬜ |
| – | Muzyka w Godot bez przerwy w pętli (MP3 → OGG) | ⬜ |
| 7 | Powiadomienie „Nowa codzienna budowa” | ⬜ |
| 8 | Widżet / Live Activity | 💡 |
| 9 | Udostępnianie wyniku obrazkiem z linkiem | ⬜ |
| 10 | Osiągnięcia i tabela wyników w Game Center / Google Play Games – rozpisane w sekcji 3 | ⬜ |

## 6. Połączenie z aplikacją PlanBudowlany

Zasada: **żadnej przewagi w walce**, tylko wygląd, wygoda, fabuła i statystyki. Bez konta gra działa w pełni.
Wymaga uzgodnienia API z zespołem PB.

| # | Pomysł |
|---|---|
| 55 | Opcjonalne logowanie kontem PlanBudowlany – następne po Game Center / Play Games; najpierw przegląd API dev-api `/scalar` i plan |
| 16, 58 | Zapis w chmurze: profil i budowa w toku, scalanie dwóch urządzeń, tryb offline |
| 56, 57 | Kosmetyka dla posiadaczy konta i subskrypcji |
| 59 | „Twój dom z gry” jako przykładowy harmonogram w aplikacji |
| 60 | Postęp prawdziwej budowy odblokowuje ozdobę Osiedla |
| 61 | Porównanie budowy w grze z prawdziwą |
| – | ProfileAssets: zasoby gry przypięte do konta, korzyści w obie strony |
| – | Zgłoszenia z gry (wsparcie) i sklepy za walutę z gry, bez płatności |
| – | Wersja w przeglądarce: najpierw próba, bo Godot z C# nie ma oficjalnego eksportu na web |

## 7. GBA (niski priorytet)

- ⬜ Grafika broni i sprzętu na postaci, ekran Gabloty (#86, #88, #92).
- ⬜ Nowy widok drzewka i harmonogramu domu (#70, #71), czytelność schodów (#67).
- ⬜ Test ręczny na Miyoo i dźwięk.
- Uwaga: stos i limit sprite'ów są blisko granicy, każda nowa funkcja wymaga pomiaru.

## 8. Poza kodem

- ⬜ Strony polityki prywatności i wsparcia na planbudowlany.online.
- ⬜ Formularze Play Console: ocena treści, bezpieczeństwo danych.
- ⬜ Filmik reklamowy: pion 9:16 i poziom 16:9.

## 9. Proponowana kolejność

1. Sprawdzić 0.23.2 na telefonie i wysłać do sklepów.
2. 0.24: karta i porównanie broni, boss areny, synergie. Równolegle Xcode Cloud do TestFlight.
3. Game Center i Google Play Games: osiągnięcia i rankingi.
4. Pakiet zawartości: „Dom Kevina” jako nowy kontrakt, Zaplecze, sąsiad z działki.
5. Konto PlanBudowlany i zapis w chmurze, po uzgodnieniu API.
6. Nowe zawody i bossowie, przegląd mocy, trudność wg gracza.

Kolejność 2–6 to propozycja, decyduje właściciel.
