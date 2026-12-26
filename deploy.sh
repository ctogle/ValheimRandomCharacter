#!/bin/bash
# Build and copy the DLL into a mod-manager profile. Machine paths come from local.env (gitignored), e.g.
#   DOTNET="/mnt/c/Program Files/dotnet/dotnet.exe"
#   PROFILES="/mnt/c/Users/<you>/AppData/Roaming/com.kesomannen.gale/valheim/profiles"
# Usage: ./deploy.sh [profile]
set -e
cd "$(dirname "$0")"
[ -f local.env ] && . ./local.env
: "${DOTNET:=dotnet}" "${PROFILES:?set PROFILES in local.env}"
PROFILE="${1:-${PROFILE:-Default}}"
SRC="bin/Release/netstandard2.1/RandomCharacter.dll"
DST="$PROFILES/$PROFILE/BepInEx/plugins/ctogle-RandomCharacter/RandomCharacter.dll"
"$DOTNET" build RandomCharacter.csproj -c Release
mkdir -p "$(dirname "$DST")"; cp "$SRC" "$DST"
cmp -s "$SRC" "$DST" && echo "Done ($PROFILE)." || { echo "ERROR: copy mismatch (game running?)" >&2; exit 1; }
