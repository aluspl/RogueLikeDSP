# Gra w przeglądarce (strona)

Statyczna strona z wersją GBA dla `rogue.planbudowlany.online`. `build.sh` składa katalog `site/` z:
- `index.html` i `pl.json` (strona i polskie napisy odtwarzacza),
- `game.gba` podanego jako argument,
- `data/` z EmulatorJS 4.2.3 (tylko rdzeń mGBA), pobranego z npm i sprawdzonego sumą SHA-256,
- `LICENSE-EmulatorJS.txt`.

## Budowanie i podgląd

    ROM=ścieżka/PlanBudowlanyRogue.gba bash web/gba/cf-build.sh
    python3 -m http.server 8791 --directory web/gba/site   # http://127.0.0.1:8791

Wystarczą `curl` i `tar`, 7z nie jest potrzebne.

## Cloudflare

Stronę wystawia projekt Workers `roguelikedsp`, podłączony do repo. Ustawienia są w `wrangler.jsonc` w korzeniu repo:
`npx wrangler deploy` sam uruchamia `web/gba/cf-build.sh` i wysyła `web/gba/site`. W panelu nie trzeba ustawiać
build command. ROM pochodzi z `web/gba/game.gba`, a zmienna `ROM_URL` w ustawieniach builda pozwala wziąć go z GitHub Release.

## Na co uważać w EmulatorJS 4.2.3
- Autostart to `EJS_startOnLoaded` (nie `EJS_startOnLoad`). Zostawiamy przycisk „Zagraj”: bez kliknięcia
  przeglądarka i tak blokuje dźwięk.
- `#game` dostaje wysokość 100%, dlatego proporcje trzyma ramka `#frame`.
- Procedura przy zamykaniu strony kasuje zapis gry po odświeżeniu. `index.html` ją wyłącza. Przy zmianie wersji
  trzeba sprawdzić: zagraj, odśwież stronę, gra nie powinna pytać o język.
- Nowy ROM jest rozpoznawany tylko po rozmiarze pliku, dlatego `EJS_CacheLimit = 0`.

## Licencja
EmulatorJS jest na licencji GPL-3.0. Strona zawiera jego licencję, źródła JS i link do repozytorium. Sama gra nie jest
z nim połączona. Repo nie ma pliku LICENSE – do ustalenia przez właściciela.
