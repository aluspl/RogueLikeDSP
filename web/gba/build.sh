#!/usr/bin/env bash
# Buduje statyczną stronę GBA w przeglądarce (EmulatorJS + mGBA) do katalogu site/.
# Użycie: web/gba/build.sh <ścieżka do PlanBudowlanyRogue.gba> [katalog_wyjściowy]
# Wymaga: curl, 7z (p7zip-full). EmulatorJS jest na licencji GPL-3.0 – patrz web/gba/README.md.
set -euo pipefail

EJS_VERSION="4.2.3"
EJS_URL="https://github.com/EmulatorJS/EmulatorJS/releases/download/v${EJS_VERSION}/${EJS_VERSION}.7z"
EJS_SHA256="${EJS_SHA256:-}"   # ustaw, żeby zweryfikować archiwum (sha256 z release)

ROM="${1:?podaj ścieżkę do .gba}"
OUT="${2:-$(dirname "$0")/site}"
[[ -f "$ROM" ]] || { echo "brak ROM: $ROM" >&2; exit 1; }
command -v 7z >/dev/null || { echo "brak 7z (apt install p7zip-full)" >&2; exit 1; }

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

curl -fsSL -o "$TMP/ejs.7z" "$EJS_URL"
if [[ -n "$EJS_SHA256" ]]; then
  echo "$EJS_SHA256  $TMP/ejs.7z" | sha256sum -c -
fi
7z x -y -o"$TMP/ejs" "$TMP/ejs.7z" >/dev/null

rm -rf "$OUT"
mkdir -p "$OUT/data"
cp -r "$TMP/ejs/data/." "$OUT/data/"
# Rdzeń: tylko mGBA (reszta rdzeni to ~290 MB i nie mieści się w limitach Pages).
find "$OUT/data/cores" -maxdepth 1 -type f ! -name 'mgba*' -delete
find "$OUT/data/cores" -maxdepth 1 -type d -name reports -prune -exec rm -rf {} + 2>/dev/null || true
cp "$(dirname "$0")/index.html" "$OUT/index.html"
cp "$ROM" "$OUT/game.gba"

echo "OK: $OUT ($(du -sh "$OUT" | cut -f1), $(find "$OUT" -type f | wc -l) plików)"
