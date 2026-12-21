#!/usr/bin/env bash
# Build dla Cloudflare Pages: składa web/gba/site/ z web/gba/game.gba (ROM v0.23.2).
# Build command w Pages:      bash web/gba/cf-build.sh
# Build output directory:     web/gba/site
# Lokalnie można podać gotowy ROM: ROM=/ścieżka/PlanBudowlanyRogue.gba bash web/gba/cf-build.sh
set -euo pipefail

ROM_URL="${ROM_URL:-}"
DEFAULT_ROM="$(cd "$(dirname "$0")" && pwd)/game.gba"   # ROM v0.23.2 z artefaktu CI (dev/0.23 @9050bd7b)
HERE="$(cd "$(dirname "$0")" && pwd)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

if [[ -z "${ROM:-}" ]]; then
  if [[ -n "$ROM_URL" ]]; then
    curl -fsSL -o "$TMP/game.gba" "$ROM_URL"
    ROM="$TMP/game.gba"
  else
    ROM="$DEFAULT_ROM"
  fi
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
