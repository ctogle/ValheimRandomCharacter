#!/bin/bash
# Bumps the version, builds, and uploads to Thunderstore. Needs icon.png. DOTNET and TCLI can be set in local.env
# (gitignored); otherwise both are looked up on PATH.
# Usage: bash publish.sh <version> <thunderstore_token>
set -e
cd "$(dirname "$0")"
[ -f local.env ] && . ./local.env
: "${DOTNET:=dotnet}" "${TCLI:=tcli}"
VERSION=$1
TOKEN=$2
if [ -z "$VERSION" ] || [ -z "$TOKEN" ]; then
    echo "Usage: bash publish.sh <version> <thunderstore_token>"
    exit 1
fi
[ -f icon.png ] || { echo "icon.png missing (256x256)"; exit 1; }
sed -i "s/versionNumber = \".*\"/versionNumber = \"$VERSION\"/" thunderstore.toml
sed -i "s/BepInPlugin(\"com.ctogle.randomcharacter\", \"RandomCharacter\", \".*\")/BepInPlugin(\"com.ctogle.randomcharacter\", \"RandomCharacter\", \"$VERSION\")/" Plugin.cs
echo "Building $VERSION..."
"$DOTNET" build RandomCharacter.csproj -c Release -v quiet
echo "Publishing to Thunderstore..."
"$TCLI" publish --token "$TOKEN"
echo "Done. Tag when ready: git tag v$VERSION"
