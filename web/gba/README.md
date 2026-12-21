# Wersja GBA w przeglądarce (strona)

`build.sh` składa statyczny katalog `site/` z:
- `index.html` (EmulatorJS 4.2.3, rdzeń mGBA),
- `game.gba` podany jako argument,
- `data/` z EmulatorJS (tylko rdzeń mGBA).

Użycie:

    web/gba/build.sh path/to/PlanBudowlanyRogue.gba
    # wynik: web/gba/site/ → deploy na Cloudflare Pages

Ustaw `EJS_SHA256` (sha256 archiwum z release EmulatorJS), żeby zweryfikować pobranie.

## Licencja
EmulatorJS jest na licencji GPL-3.0. Strona zawiera jego pliki, więc przy publikacji trzeba
dołączyć licencję EmulatorJS i link do jego źródeł. Sama gra nie jest z nim połączona. Repo nie ma
pliku LICENSE – do ustalenia przez właściciela.
