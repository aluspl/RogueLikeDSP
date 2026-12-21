#!/usr/bin/env bash
# Build dla Cloudflare Pages: składa web/gba/site/.
# Build command w Pages:      bash web/gba/cf-build.sh
# Build output directory:     web/gba/site
#
# Skąd ROM (pierwszy pasujący):
#   1. ROM=/ścieżka/PlanBudowlanyRogue.gba   (lokalnie)
#   2. ROM_URL=https://…                      (zmienna w Pages, np. plik z GitHub Release)
#   3. web/gba/game.gba w repo
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

ROM="${ROM:-}"
if [[ -z "$ROM" && -n "${ROM_URL:-}" ]]; then
  curl -fsSL --retry 3 -o "$TMP/game.gba" "$ROM_URL"
  ROM="$TMP/game.gba"
fi
ROM="${ROM:-$HERE/game.gba}"
[[ -f "$ROM" ]] || { echo "brak ROM-u: ustaw ROM_URL w Cloudflare Pages albo dodaj web/gba/game.gba" >&2; exit 1; }

bash "$HERE/build.sh" "$ROM" "$HERE/site"
