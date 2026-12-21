#!/usr/bin/env bash
# Build dla Cloudflare Pages: pobiera ROM z GitHub Release i składa web/gba/site/.
# Build command w Pages:      bash web/gba/cf-build.sh
# Build output directory:     web/gba/site
# Lokalnie można podać gotowy ROM: ROM=/ścieżka/PlanBudowlanyRogue.gba bash web/gba/cf-build.sh
set -euo pipefail

ROM_URL="${ROM_URL:-https://github.com/aluspl/RogueLikeDSP/releases/download/v0.23.0/PlanBudowlanyRogue-v0.23.0.gba}"
HERE="$(cd "$(dirname "$0")" && pwd)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

if [[ -z "${ROM:-}" ]]; then
  curl -fsSL -o "$TMP/game.gba" "$ROM_URL"
  ROM="$TMP/game.gba"
fi

if ! command -v 7z >/dev/null; then
  if command -v apt-get >/dev/null && [[ "$(id -u)" == 0 ]]; then
    apt-get update -qq && apt-get install -y -qq p7zip-full
  else
    echo "brak 7z i brak uprawnień do instalacji (potrzebny p7zip-full)" >&2
    exit 1
  fi
fi

ROM="$ROM" bash "$HERE/build.sh" "$ROM" "$HERE/site"
