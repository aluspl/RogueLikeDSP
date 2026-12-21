#!/usr/bin/env bash
# Buduje statyczną stronę z grą w przeglądarce (EmulatorJS + mGBA) do katalogu site/.
# Użycie: web/gba/build.sh <ścieżka do PlanBudowlanyRogue.gba> [katalog_wyjściowy]
# Wymaga: curl, tar, sha256sum albo shasum. EmulatorJS jest na licencji GPL-3.0 – patrz web/gba/README.md.
set -euo pipefail

# Oficjalne paczki npm EmulatorJS: te same pliki co w wydaniu na GitHubie, ale ~5 MB zamiast ~300 MB i bez 7z.
# Przy zmianie wersji trzeba podmienić obie sumy SHA-256.
EJS_VERSION="4.2.3"
NPM="https://registry.npmjs.org/@emulatorjs"
EJS_SHA256="8033a18a3398cae5efd7a4c12a633b10672435977290959633d671365b589639"
CORE_SHA256="9ea664b4f998f6304a49c31a427206e2c12a3c1aa3652765ec5aa6db42cad529"

ROM="${1:?podaj ścieżkę do .gba}"
HERE="$(cd "$(dirname "$0")" && pwd)"
OUT="${2:-$HERE/site}"
[[ -f "$ROM" ]] || { echo "brak ROM: $ROM" >&2; exit 1; }

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

sha256() {
  if command -v sha256sum >/dev/null; then sha256sum "$1"; else shasum -a 256 "$1"; fi | cut -d' ' -f1
}

# fetch <url> <sha256> <katalog>: pobiera paczkę, sprawdza sumę i rozpakowuje
fetch() {
  local sum
  mkdir -p "$3"
  curl -fsSL --retry 3 -o "$3.tgz" "$1"
  sum="$(sha256 "$3.tgz")"
  [[ "$sum" == "$2" ]] || { echo "zła suma SHA-256: $1 ($sum)" >&2; exit 1; }
  tar -xzf "$3.tgz" -C "$3" --strip-components=1
}

fetch "$NPM/emulatorjs/-/emulatorjs-$EJS_VERSION.tgz" "$EJS_SHA256" "$TMP/ejs"
fetch "$NPM/core-mgba/-/core-mgba-$EJS_VERSION.tgz" "$CORE_SHA256" "$TMP/core"

rm -rf "$OUT"
mkdir -p "$OUT/data/cores/reports"
cp -R "$TMP/ejs/data/." "$OUT/data/"
rm -f "$OUT/data/cores/package.json" "$OUT/data/cores/README.md"
cp "$TMP/core/"*.data "$OUT/data/cores/"
cp "$TMP/core/reports/mgba.json" "$OUT/data/cores/reports/"

# Paczka npm nie ma plików .min, a loader szuka ich najpierw. Sklejamy źródła w kolejności z loader.js.
for f in emulator nipplejs shaders storage gamepad GameManager socket.io.min compression; do
  cat "$OUT/data/src/$f.js"
  echo ";"
done > "$OUT/data/emulator.min.js"
cp "$OUT/data/emulator.css" "$OUT/data/emulator.min.css"

cp "$TMP/ejs/LICENSE" "$OUT/LICENSE-EmulatorJS.txt"
cp "$HERE/index.html" "$HERE/pl.json" "$OUT/"
cp "$ROM" "$OUT/game.gba"

echo "OK: $OUT ($(du -sh "$OUT" | cut -f1), $(find "$OUT" -type f | wc -l | tr -d ' ') plików)"
